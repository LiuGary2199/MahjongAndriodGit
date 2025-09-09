using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class FactorDram
{


    [HideInInspector] public static string Adjust_TrackerName; //归因渠道名称 由MobTownEre的CheckAdjustNetwork方法赋值
    static string Save_AP; //ApplePie的本地存档 存储第一次进入状态 未来不再受ApplePie开关影响
    static string NormalModeName = "pie"; //正常模式名称
    static string Distances; //距离黑名单位置的距离 打点用
    static string Reason; //进审理由 打点用
    [HideInInspector] public static string StepLog = ""; //判断流程 打点用

    public static bool UpHonor()
    {
        //测试
        // return true;

        if (PlayerPrefs.HasKey("Save_AP"))  //优先使用本地存档
            Save_AP = PlayerPrefs.GetString("Save_AP");
        if (string.IsNullOrEmpty(Save_AP)) //无本地存档 读取网络数据
            CheckOnlineData();

        if (Save_AP != "P")
            return true;
        else
            return false;
    }
    public static void CheckOnlineData() //读取网络数据 判断进入哪种游戏模式
    {
        string OtherChance = "NO"; //进审之后 是否还有可能变正常
        Save_AP = "P";
        if (MobTownEre.instance.FellowLoom.apple_pie != NormalModeName) //审模式 
        {
            OtherChance = "YES";
            Save_AP = "A";
            if (string.IsNullOrEmpty(Reason))
                Reason = "ApplePie";
        }
        StepLog = "0:" + Save_AP;
        //判断运营商信息
        if (MobTownEre.instance.TiltLoom != null && MobTownEre.instance.TiltLoom.IsHaveApple)
        {
            Save_AP = "A";
            if (string.IsNullOrEmpty(Reason))
                Reason = "HaveApple";
            StepLog += "1:" + Save_AP;
        }
        if (MobTownEre.instance.LightThin != null)
        {
            //判断经纬度
            LocationData[] LocationDatas = MobTownEre.instance.LightThin.LocationList;
            if (LocationDatas != null && LocationDatas.Length > 0 && MobTownEre.instance.TiltLoom != null && MobTownEre.instance.TiltLoom.lat != 0 && MobTownEre.instance.TiltLoom.lon != 0)
            {
                for (int i = 0; i < LocationDatas.Length; i++)
                {
                    float Distance = GetDistance((float)LocationDatas[i].X, (float)LocationDatas[i].Y,
                    (float)MobTownEre.instance.TiltLoom.lat, (float)MobTownEre.instance.TiltLoom.lon);
                    Distances += Distance.ToString() + ",";
                    if (Distance <= LocationDatas[i].Radius)
                    {
                        Save_AP = "A";
                        if (string.IsNullOrEmpty(Reason))
                            Reason = "Location";
                        break;
                    }
                }
            }
            StepLog += "2:" + Save_AP;
            //判断城市
            string[] HeiCityList = MobTownEre.instance.LightThin.CityList;
            if (!string.IsNullOrEmpty(MobTownEre.instance.TiltLoom.regionName) && HeiCityList != null && HeiCityList.Length > 0)
            {
                for (int i = 0; i < HeiCityList.Length; i++)
                {
                    if (HeiCityList[i] == MobTownEre.instance.TiltLoom.regionName
                    || HeiCityList[i] == MobTownEre.instance.TiltLoom.city)
                    {
                        Save_AP = "A";
                        if (string.IsNullOrEmpty(Reason))
                            Reason = "City";
                        break;
                    }
                }
            }
            StepLog += "3:" + Save_AP;
            //判断黑名单
            string[] HeiIPs = MobTownEre.instance.LightThin.IPList;
            if (HeiIPs != null && HeiIPs.Length > 0 && !string.IsNullOrEmpty(MobTownEre.instance.TiltLoom.query))
            {
                string[] IpNums = MobTownEre.instance.TiltLoom.query.Split('.');
                for (int i = 0; i < HeiIPs.Length; i++)
                {
                    string[] HeiIpNums = HeiIPs[i].Split('.');
                    bool isMatch = true;
                    for (int j = 0; j < HeiIpNums.Length; j++) //黑名单IP格式可能是任意位数 根据位数逐个比对
                    {
                        if (HeiIpNums[j] != IpNums[j])
                            isMatch = false;
                    }
                    if (isMatch)
                    {
                        Save_AP = "A";
                        if (string.IsNullOrEmpty(Reason))
                            Reason = "IP";
                        break;
                    }
                }
            }
            StepLog += "4:" + Save_AP;
        }
        //判断自然量
        if (!string.IsNullOrEmpty(MobTownEre.instance.LightThin.fall_down))
        {
            // if (MobTownEre.instance.LightThin.fall_down == "bottom") //仅判断Organic
            // {
            //     if (Adjust_TrackerName == "Organic") //打开自然量 且 归因渠道是Organic 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
            // else if (MobTownEre.instance.LightThin.fall_down == "down") //判断Organic + NoUserConsent
            // {
            //     if (Adjust_TrackerName == "Organic" || Adjust_TrackerName == "No User Consent") //打开自然量 且 归因渠道是Organic或NoUserConsent 审模式
            //     {
            //         Save_AP = "A";
            //         if (string.IsNullOrEmpty(Reason))
            //             Reason = "FallDown";
            //     }
            // }
        }
        StepLog += "5:" + Save_AP;

        //安卓平台特殊屏蔽策略
        if (Application.platform == RuntimePlatform.Android && MobTownEre.instance.LightThin != null)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");

            //判断是否使用VPN
            if (MobTownEre.instance.LightThin.BlockVPN)
            {
                bool isVpnConnected = p.CallStatic<bool>("isVpn");
                if (isVpnConnected)
                {
                    Save_AP = "A";
                    if (string.IsNullOrEmpty(Reason))
                        Reason = "VPN";
                }
            }
            StepLog += "6:" + Save_AP;

            //是否使用模拟器
            if (MobTownEre.instance.LightThin.BlockSimulator)
            {
                bool isSimulator = p.CallStatic<bool>("isSimulator");
                if (isSimulator)
                {
                    Save_AP = "A";
                    if (string.IsNullOrEmpty(Reason))
                        Reason = "Simulator";
                }
            }
            StepLog += "7:" + Save_AP;
            //是否root
            if (MobTownEre.instance.LightThin.BlockRoot)
            {
                bool isRoot = p.CallStatic<bool>("isRoot");
                if (isRoot)
                {
                    Save_AP = "A";
                    if (string.IsNullOrEmpty(Reason))
                        Reason = "Root";
                }
            }
            StepLog += "8:" + Save_AP;
            //是否使用开发者模式
            if (MobTownEre.instance.LightThin.BlockDeveloper)
            {
                bool isDeveloper = p.CallStatic<bool>("isDeveloper");
                if (isDeveloper)
                {
                    Save_AP = "A";
                    if (string.IsNullOrEmpty(Reason))
                        Reason = "Developer";
                }
            }
            StepLog += "9:" + Save_AP;

            //是否使用USB调试
            if (MobTownEre.instance.LightThin.BlockUsb)
            {
                bool isUsb = p.CallStatic<bool>("isUsb");
                if (isUsb)
                {
                    Save_AP = "A";
                    if (string.IsNullOrEmpty(Reason))
                        Reason = "UsbDebug";
                }
            }
            StepLog += "10:" + Save_AP;

            //是否使用sim卡
            if (MobTownEre.instance.LightThin.BlockSimCard)
            {
                bool isSimCard = p.CallStatic<bool>("isSimcard");
                if (!isSimCard)
                {
                    Save_AP = "A";
                    if (string.IsNullOrEmpty(Reason))
                        Reason = "SimCard";
                }
            }
            StepLog += "11:" + Save_AP;
        }
        PlayerPrefs.SetString("Save_AP", Save_AP);
        PlayerPrefs.SetString("OtherChance", OtherChance);

        //打点
        if (!string.IsNullOrEmpty(SameLoomAnalyze.OwnChange(CFellow.Dy_SullyOxygenAt)))
            SendEvent();
    }
    static float GetDistance(float lat1, float lon1, float lat2, float lon2)
    {
        const float R = 6371f; // 地球半径，单位：公里
        float latDistance = Mathf.Deg2Rad * (lat2 - lat1);
        float lonDistance = Mathf.Deg2Rad * (lon2 - lon1);
        float a = Mathf.Sin(latDistance / 2) * Mathf.Sin(latDistance / 2)
               + Mathf.Cos(Mathf.Deg2Rad * lat1) * Mathf.Cos(Mathf.Deg2Rad * lat2)
               * Mathf.Sin(lonDistance / 2) * Mathf.Sin(lonDistance / 2);
        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));
        return R * c * 1000; // 距离，单位：米
    }

    public static void SendEvent()
    {
        //打点
        if (MobTownEre.instance.TiltLoom != null)
        {
            string Info1 = "[" + (Save_AP == "A" ? "审" : "正常") + "] [" + Reason + "]";
            string Info2 = "[" + MobTownEre.instance.TiltLoom.lat + "," + MobTownEre.instance.TiltLoom.lon + "] [" + MobTownEre.instance.TiltLoom.regionName + "] [" + Distances + "]";
            string Info3 = "[" + MobTownEre.instance.TiltLoom.query + "] [Null]";  // [" + Adjust_TrackerName + "]";
            BaskTrialGerman.GetInstance().ArabTrial("3000", Info1, Info2, Info3);
        }
        else
            BaskTrialGerman.GetInstance().ArabTrial("3000", "No TiltLoom");
        BaskTrialGerman.GetInstance().ArabTrial("3001", (Save_AP == "A" ? "审" : "正常"), StepLog, MobTownEre.instance.LoomEach);
        PlayerPrefs.SetInt("SendedEvent", 1);
    }

    // 安卓平台特殊屏蔽规则 被屏蔽玩家显示提示 阻止进入
    public static bool AndroidBlockCheck()
    {
        if (Application.platform == RuntimePlatform.Android && MobTownEre.instance.LightThin != null)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            string Info = "";
            if (MobTownEre.instance.LightThin.BlockVPN)
            {
                bool isVpnConnected = p.CallStatic<bool>("isVpn");
                if (isVpnConnected)
                    Info = "Please turn off your VPN, restart the game and try again.";
            }
            if (MobTownEre.instance.LightThin.BlockSimulator)
            {
                bool isSimulator = p.CallStatic<bool>("isSimulator");
                if (isSimulator)
                    Info = "This game cannot be run on emulators.";
            }
            if (MobTownEre.instance.LightThin.BlockRoot)
            {
                bool isRoot = p.CallStatic<bool>("isRoot");
                if (isRoot)
                    Info = "This game cannot be played on rooted devices.";
            }
            if (MobTownEre.instance.LightThin.BlockDeveloper)
            {
                bool isDeveloper = p.CallStatic<bool>("isDeveloper");
                if (isDeveloper)
                    Info = "Please switch off Developer Option, restart the game and try again.";
            }
            if (MobTownEre.instance.LightThin.BlockUsb)
            {
                bool isUsb = p.CallStatic<bool>("isUsb");
                if (isUsb)
                    Info = "Please switch off USB debugging, restart the game and try again.";
            }
            if (MobTownEre.instance.LightThin.BlockSimCard)
            {
                bool isSimCard = p.CallStatic<bool>("isSimcard");
                if (!isSimCard)
                    Info = "Please check if the SIM card is inserted, then restart the game and try again.";
            }
            if (!string.IsNullOrEmpty(Info))
            {
                UIAnalyze.GetInstance().BeadUIFlank(nameof(BlockPanel)).GetComponent<BlockPanel>().ShowInfo(Info);
                return true;
            }
        }
        return false;
    }



    public static bool UpDegree()
    {
#if UNITY_EDITOR
        return true;
#else
        return false;
#endif
    }

    /// <summary>
    /// 是否为竖屏
    /// </summary>
    /// <returns></returns>
    public static bool UpIllusory()
    {
        return Screen.height > Screen.width;
    }

    /// <summary>
    /// UI的本地坐标转为屏幕坐标
    /// </summary>
    /// <param name="tf"></param>
    /// <returns></returns>
    public static Vector2 SullyStage2RejoinStage(RectTransform tf)
    {
        if (tf == null)
        {
            return Vector2.zero;
        }

        Vector2 fromPivotDerivedOffset = new Vector2(tf.rect.width * 0.5f + tf.rect.xMin, tf.rect.height * 0.5f + tf.rect.yMin);
        Vector2 screenP = RectTransformUtility.WorldToScreenPoint(null, tf.position);
        screenP += fromPivotDerivedOffset;
        return screenP;
    }


    /// <summary>
    /// UI的屏幕坐标，转为本地坐标
    /// </summary>
    /// <param name="tf"></param>
    /// <param name="startPos"></param>
    /// <returns></returns>
    public static Vector2 RejoinStage2SullyStage(RectTransform tf, Vector2 startPos)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(tf, startPos, null, out localPoint);
        Vector2 pivotDerivedOffset = new Vector2(tf.rect.width * 0.5f + tf.rect.xMin, tf.rect.height * 0.5f + tf.rect.yMin);
        return tf.anchoredPosition + localPoint - pivotDerivedOffset;
    }

    public static Vector2 OwnShadeTurnpikeOfFleeMeteoroid(RectTransform rectTransform)
    {
        // 从RectTransform开始，逐级向上遍历父级
        Vector2 worldPosition = rectTransform.anchoredPosition;
        for (RectTransform rt = rectTransform; rt != null; rt = rt.parent as RectTransform)
        {
            worldPosition += new Vector2(rt.localPosition.x, rt.localPosition.y);
            worldPosition += rt.pivot * rt.sizeDelta;

            // 考虑到UI元素的缩放
            worldPosition *= rt.localScale;

            // 如果父级不是Canvas，则停止遍历
            if (rt.parent != null && rt.parent.GetComponent<Canvas>() == null)
                break;
        }

        // 将结果从本地坐标系转换为世界坐标系
        return rectTransform.root.TransformPoint(worldPosition);
    }
}
