using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ET
{
    public class UIRechargeItemComponent: Entity, IAwake,IDestroy
    {

        public GameObject ImageIcon;
        public GameObject Text_ZuanShi;
        public GameObject Text_RMB;
        public GameObject ButtonCharge;
        public GameObject Text_give;
        public GameObject ZengSong;
     
        public int RechargeNumber;
        public Action<int> ClickHandler;
        public Action AptoidePriceChanged;
        public List<string> AssetPath = new List<string>();
    }


    public class UIRechargeItemComponentAwakeSystem : AwakeSystem<UIRechargeItemComponent>
    {

        public override void Awake(UIRechargeItemComponent self)
        {
            ReferenceCollector rc = self.GetParent<UI>().GameObject.GetComponent<ReferenceCollector>();

            self.Text_give = rc.Get<GameObject>("Text_give");
            self.ZengSong = rc.Get<GameObject>("ZengSong");
            self.Text_ZuanShi = rc.Get<GameObject>("Text_ZuanShi");
            self.Text_RMB = rc.Get<GameObject>("Text_RMB");
            self.ImageIcon = rc.Get<GameObject>("ImageIcon");

            self.ButtonCharge = rc.Get<GameObject>("ButtonCharge");
            self.ButtonCharge.GetComponent<Button>().onClick.AddListener(() => { self.OnImageButton(); });
        }
    }
    public class UIRechargeItemComponentDestroy: DestroySystem<UIRechargeItemComponent>
    {
        public override void Destroy(UIRechargeItemComponent self)
        {
            if (self.AptoidePriceChanged != null && AptoidePaymentManager.Instance != null)
                AptoidePaymentManager.Instance.ProductsChanged -= self.AptoidePriceChanged;
            for (int i = 0; i < self.AssetPath.Count; i++)
            {
                if (!string.IsNullOrEmpty(self.AssetPath[i]))
                {
                    ResourcesComponent.Instance.UnLoadAsset(self.AssetPath[i]);
                }
            }

            self.AssetPath = null;
        }
    }
    public static class UIRechargeItemComponentSystem
    {

        public static void OnInitData(this UIRechargeItemComponent self, int recharge, int giveNumber)
        {
            self.RechargeNumber = recharge;

            self.Text_give.GetComponent<Text>().text = GameSettingLanguge.LoadLocalization("赠送") + " " +giveNumber.ToString();
            self.ZengSong.SetActive(giveNumber > 0);
            string path = null;
            if (GlobalHelp.GetPlatform() == 7 || GlobalHelp.GetPlatform() == 10 || GameSettingLanguge.Language == 1)
            {
                self.Text_ZuanShi.GetComponent<Text>().text = ConfigHelper.RechargeToDiamond_EN[recharge].ToString();
                self.Text_RMB.GetComponent<Text>().text = "$" + recharge.ToString();
                path = ABPathHelper.GetAtlasPath_2(ABAtlasTypes.RechageIcon, "UI_Image_Recharge_EN_" + recharge.ToString());
            }
            else
            {
                self.Text_ZuanShi.GetComponent<Text>().text = (recharge * ConfigHelper.RechargeToDiamondRatio).ToString();
                self.Text_RMB.GetComponent<Text>().text = "￥" + recharge.ToString();
                path = ABPathHelper.GetAtlasPath_2(ABAtlasTypes.RechageIcon, "UI_Image_Recharge_" + recharge.ToString());   
            }

            Sprite sp = ResourcesComponent.Instance.LoadAsset<Sprite>(path);
            if (!self.AssetPath.Contains(path))
            {
                self.AssetPath.Add(path);
            }
            self.ImageIcon.GetComponent<Image>().sprite = sp;
            self.ImageIcon.GetComponent<Image>().SetNativeSize();
            self.ImageIcon.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
            if (GlobalHelp.GetPlatform() == 10)
            {
                if (self.AptoidePriceChanged == null)
                {
                    self.AptoidePriceChanged = () => self.RefreshAptoidePrice();
                    AptoidePaymentManager.GetOrCreate().ProductsChanged += self.AptoidePriceChanged;
                }
                self.RefreshAptoidePrice();
            }
        }

        public static void RefreshAptoidePrice(this UIRechargeItemComponent self)
        {
            string product = "pay_" + self.RechargeNumber;
            AptoidePaymentManager manager = AptoidePaymentManager.GetOrCreate();
            string price = manager.GetPrice(product);
            self.Text_RMB.GetComponent<Text>().text = string.IsNullOrEmpty(price) ? "Unavailable" : price;
            self.ButtonCharge.GetComponent<Button>().interactable = !string.IsNullOrEmpty(price);
        }

        public static void OnImageButton(this UIRechargeItemComponent self)
        {
            self.ClickHandler(self.RechargeNumber);
        }

        public static void SetClickHandler(this UIRechargeItemComponent self, Action<int> action)
        {
            self.ClickHandler = action;
        }
    }

}
