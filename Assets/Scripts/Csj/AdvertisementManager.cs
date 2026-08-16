using System.Collections.Generic;
using System.Threading;
using ByteDance.Union;
using ByteDance.Union.Mediation;
using UnityEngine;
using UnityEngine.UI;

public class AdvertisementManager : MonoBehaviour
{
    public NativeAd bannerAd;                    // 自渲染banner，仅支持csj。推荐使用ExpressBannerAd
    public ExpressBannerAd mExpressBannerAd;     // 模板banner，支持csj和融合
    public BUSplashAd splashAd;                  // 开屏广告，支持csj和融合
    public ExpressAd mExpressFeedad;             // 模板feed，仅支持csj
    public FeedAd feedAd;                        // 自渲染feed，支持csj和融合。在融合里模板和自渲染都支持。
    public DrawFeedAd drawFeedAd;                // drawFeed，仅支持融合
    public FullScreenVideoAd fullScreenVideoAd;  // 插全屏和新插屏，支持csj和融合
    public RewardVideoAd rewardAd;               // 激励视频，支持csj和融合

    // Unity 主线程ID:
    public static int MainThreadId;
    public static int MNowPlayAgainCount = 0;
    public static int MNextPlayAgainCount = 0;

    public static bool useMediation = true;


    private static AdvertisementManager _AdsManager;
    public static AdvertisementManager AdsManager
    {
        get {
            if (_AdsManager == null)
                _AdsManager = new AdvertisementManager();
            return _AdsManager;            
        }
    }

    private void Awake()
    {
        MainThreadId = Thread.CurrentThread.ManagedThreadId;
    }
    private void SdkInitCallback(bool success, string message)
    {
        // 注意：在初始化回调成功后再请求广告
        Debug.Log("CSJM_Unity " + "Example " + "sdk初始化结束：success: " + success + ", message: " + message);
        // 也可以调用sdk的函数，判断sdk是否初始化完成
        Debug.Log("CSJM_Unity " + "Example " + "sdk是否初始化成功, IsSdkReady: " + Pangle.IsSdkReady());
    }

    void Start()
    {
        // sdk初始化
        SDKConfiguration sdkConfiguration = new SDKConfiguration.Builder()
            .SetAppId(CSJMDAdPositionId.APP_ID)
            .SetAppName("APP测试媒体")
            .SetUseMediation(Example.useMediation) // 是否使用融合功能，置为false，可不初始化聚合广告相关模块
            .SetDebug(true) // debug日志开关，app发版时记得关闭
            .SetMediationConfig(GetMediationConfig())
            .SetPrivacyConfigurationn(GetPrivacyConfiguration())
            .SetAgeGroup(0)
            .SetPaid(false) // 是否是付费用户
            .SetTitleBarTheme(AdConst.TITLE_BAR_THEME_LIGHT) // 设置落地页主题
            .SetKeyWords("") // 设置用户画像关键词列表
            .Build();

        Pangle.Init(sdkConfiguration); // 合规要求，初始化分为2步，第一步先调用init
        Pangle.Start(SdkInitCallback); // 第二步再调用start。注意在初始化回调成功后再请求广告
    }

    /* 💖💖💖💖💖💖💖💖💖💖💖💖💖💖 ↓↓↓↓↓↓↓↓↓↓ 广告sdk初始化 及 其他设置相关 ↓↓↓↓↓↓↓↓↓↓ 💖💖💖💖💖💖💖💖💖💖💖💖💖💖 */

    /**
     * 初始化时进行隐私合规相关配置。不设置的将使用默认值
     */
    private PrivacyConfiguration GetPrivacyConfiguration()
    {
        // 这里仅展示了部分设置，开发者根据自己需要进行设置，不设置的将使用默认值，默认值可能不合规。
        PrivacyConfiguration privacyConfig = new PrivacyConfiguration();
        privacyConfig.CanUsePhoneState = false;
        privacyConfig.CanUseLocation = false;
        privacyConfig.Longitude = 115.7;
        privacyConfig.Latitude = 39.4;
        privacyConfig.IsCanUseMessage = true;
        //privacyConfig.CustomIdfa = "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx";
        Dictionary<string, System.Object> userPrivacyConfig = new Dictionary<string, System.Object>();
        userPrivacyConfig.Add("motion_info", "1");
        userPrivacyConfig.Add(AdConst.bum_limit_personal_cpus, "0");
        userPrivacyConfig.Add("installUninstallListen", "1"); // 是否允许gdt/baidu监听安装和卸载app
        privacyConfig.UserPrivacyConfig = userPrivacyConfig;


        // 融合相关配置示例
        privacyConfig.MediationPrivacyConfig = new MediationPrivacyConfig();
        privacyConfig.MediationPrivacyConfig.LimitPersonalAds = false;
        privacyConfig.MediationPrivacyConfig.ProgrammaticRecommend = false;
        privacyConfig.MediationPrivacyConfig.CanUseOaid = false;

        return privacyConfig;
    }

    /**
     * 使用融合功能时，初始化时进行相关配置
     */
    private MediationConfig GetMediationConfig()
    {
        MediationConfig mediationConfig = new MediationConfig();

        // 聚合配置json字符串（从gromore平台下载），用于首次安装时作为兜底配置使用。可选
        mediationConfig.CustomLocalConfig = MediationLocalConfig.CONFIG_JSON_STR;

        // 流量分组功能，可选
        MediationConfigUserInfoForSegment segment = new MediationConfigUserInfoForSegment();
        segment.Age = 18;
        segment.Gender = AdConst.GENDER_MALE;
        segment.Channel = "mediation-unity";
        segment.SubChannel = "mediation-sub-unity";
        segment.UserId = "mediation-userId-unity";
        segment.UserValueGroup = "mediation-user-value-unity";
        segment.CustomInfos = new Dictionary<string, string>
        {
            { "customKey", "customValue" }
        };
        mediationConfig.MediationConfigUserInfoForSegment = segment;

        return mediationConfig;
    }

    /* 💖💖💖💖💖💖💖💖💖💖💖💖💖💖 ↑↑↑↑↑↑↑↑↑↑ 广告sdk初始化 及 其他设置相关 ↑↑↑↑↑↑↑↑↑↑ 💖💖💖💖💖💖💖💖💖💖💖💖💖💖 */



    // Update is called once per frame
    void Update()
    {
        
    }
}
