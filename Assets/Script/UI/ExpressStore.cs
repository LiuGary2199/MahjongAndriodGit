using System.Collections;
using System.Collections.Generic;
using Mkey;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class ExpressStore : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("sliderImage")]    public Image AppealUtter;
[UnityEngine.Serialization.FormerlySerializedAs("progressText")]    public Text ForelimbSago;
    // Start is called before the first frame update
    void Start()
    {
        AppealUtter.fillAmount = 0;
        ForelimbSago.text = "0%";
        CashOutManager.GetInstance().StartTime = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    // Update is called once per frame
    void Update()
    {
        if (AppealUtter.fillAmount <= 0.8f || (MobTownEre.instance.Proof && CashOutManager.GetInstance().Ready))
        {
            AppealUtter.fillAmount += Time.deltaTime / 3f;
            ForelimbSago.text = (int)(AppealUtter.fillAmount * 100) + "%";
            if (AppealUtter.fillAmount >= 1 && GameBoard.LoadingFinish)
            {
                // 安卓平台特殊屏蔽规则 被屏蔽玩家显示提示 阻止进入
                if (FactorDram.AndroidBlockCheck())
                    return;
                // 主动调用一次IsApple 判断是否符合屏蔽规则
                FactorDram.UpHonor();
                Destroy(transform.parent.gameObject);
                ClanAnalyze.instance.LimeVolt();
                CashOutManager.GetInstance().ReportEvent_LoadingTime();
            }
        }
    }
}
