using System.Collections;
using UnityEngine;
using System;
using UnityEngine.Purchasing;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class ConsumableItem
{
    public string Name;
    public string Id;
    public string desc;
    public int amountToAdd;
    public int price;
}
[Serializable]
public class ConsumableItem2
{
    public string Name;
    public string Id;
    public string desc;
    public int amountToAdd;
    public int price;
}
[Serializable]
public class ConsumableItem3
{
    public string Name;
    public string Id;
    public string desc;
    public int amountToAdd;
    public int price;
}
[Serializable]
public class ConsumableItem4
{
    public string Name;
    public string Id;
    public string desc;
    public int amountToAdd;
    public int price;
}
[Serializable]
public class ConsumableItem5
{
    public string Name;
    public string Id;
    public string desc;
    public int amountToAdd;
    public int price;
}
[Serializable]
public class ConsumableItem6
{
    public string Name;
    public string Id;
    public string desc;
    public int amountToAdd;
    public int price;
}
[Serializable]
public class ConsumableItem7
{
    public string Name;
    public string Id;
    public string desc;
    public int amountToAdd;
    public int price;
}
[Serializable]
public class ConsumableItem8
{
    public string Name;
    public string Id;
    public string desc;
    public int price;
}
[Serializable]
public class NonConsumableItem
{
    public string Name;
    public string Id;
    public string desc;
    public int price;
}
[Serializable]
public class SubscriptionItem
{
    public string Name;
    public string Id;
    public string desc;
    public float price;
    public int timeDuration;// in Days
}
[Serializable]
public class ShopScript : MonoBehaviour, IStoreListener
{

    IStoreController m_StoreContoller;

    public ConsumableItem coins1;
    public ConsumableItem2 coins2;
    public ConsumableItem3 coins3;
    public ConsumableItem4 coins4;
    public ConsumableItem5 gems1;
    public ConsumableItem6 gems2;
    public ConsumableItem7 gems3;
    public ConsumableItem8 removeAds;
        
    public NonConsumableItem ncItem;
    public SubscriptionItem sItem;

    private void Start()
    {

        moneyTxt.text = CharacterSelectionSaveManager.instance.money.ToString();

        gemText.text = CharacterSelectionSaveManager.instance.gems.ToString();

        SetupBuilder();
    }
    private void Update()
    {

        moneyTxt.text = CharacterSelectionSaveManager.instance.money.ToString();

        gemText.text = CharacterSelectionSaveManager.instance.gems.ToString();
    }

    #region setup and initialize

    void SetupBuilder()
    {

        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        builder.AddProduct(coins1.Id, ProductType.Consumable);
        builder.AddProduct(coins2.Id, ProductType.Consumable);
        builder.AddProduct(coins3.Id, ProductType.Consumable);
        builder.AddProduct(coins4.Id, ProductType.Consumable);
        builder.AddProduct(gems1.Id, ProductType.Consumable);
        builder.AddProduct(gems2.Id, ProductType.Consumable);
        builder.AddProduct(gems3.Id, ProductType.Consumable);
        builder.AddProduct(removeAds.Id, ProductType.Consumable);

        builder.AddProduct(ncItem.Id, ProductType.NonConsumable);
        builder.AddProduct(sItem.Id, ProductType.Subscription);

        UnityPurchasing.Initialize(this, builder);
    }
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        print("Success");
        m_StoreContoller = controller;
        // CheckNonConsumable(ncItem.Id);
        // CheckSubscription(sItem.Id);
    }
    #endregion


    #region button clicks 
    public void Consumable_Btn_Pressed()
    {

        m_StoreContoller.InitiatePurchase(coins1.Id);
        CharacterSelectionSaveManager.instance.Save();
    }
    public void Consumable_Btn_Pressed2()
    {

        m_StoreContoller.InitiatePurchase(coins2.Id);
        CharacterSelectionSaveManager.instance.Save();
    }
    public void Consumable_Btn_Pressed3()
    {

        m_StoreContoller.InitiatePurchase(coins3.Id);
        CharacterSelectionSaveManager.instance.Save();
    }
    public void Consumable_Btn_Pressed4()
    {
        m_StoreContoller.InitiatePurchase(coins4.Id);
        CharacterSelectionSaveManager.instance.Save();


    }
    public void Consumable_Btn_Pressed5()
    {
        m_StoreContoller.InitiatePurchase(gems1.Id);
        CharacterSelectionSaveManager.instance.Save();
       


    }
    public void Consumable_Btn_Pressed6()
    {
        m_StoreContoller.InitiatePurchase(gems2.Id);
        CharacterSelectionSaveManager.instance.Save();

    }
    public void Consumable_Btn_Pressed7()
    {
        m_StoreContoller.InitiatePurchase(gems3.Id);
        CharacterSelectionSaveManager.instance.Save();

    }
    public void Consumable_Btn_Pressed8()
    {
        m_StoreContoller.InitiatePurchase(removeAds.Id);


    }


    public void NonConsumable_Btn_Pressed()
    {
        //RemoveAds();
        m_StoreContoller.InitiatePurchase(ncItem.Id);

    }

    public void Subscription_Btn_Pressed()
    {
        //ActivateElitePass();
        m_StoreContoller.InitiatePurchase(sItem.Id);
    }
    #endregion


    #region main
    //processing purchase
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        //Retrive the purchased product
        var product = purchaseEvent.purchasedProduct;

        print("Purchase Complete " + product.definition.id);

        if (product.definition.id == coins1.Id)//consumable item is pressed
        {
            //string receipt = product.receipt;
            //data = JsonUtility.FromJson<Data>(receipt);
            //payload = JsonUtility.FromJson<Payload>(data.Payload);
            //payloadData = JsonUtility.FromJson<PayloadData>(payload.json);

            //int quantity = payloadData.quantity;

            //for (int i = 0; i < quantity; i++)
            //{
            AddCoins(coins1.amountToAdd);
            //   }

        }
        if (product.definition.id == coins2.Id)//consumable item is pressed
        {

            AddCoins(coins2.amountToAdd);



        }
        if (product.definition.id == coins3.Id)//consumable item is pressed
        {
            AddCoins(coins3.amountToAdd);



        }
        if (product.definition.id == coins4.Id)//consumable item is pressed
        {
            AddCoins(coins4.amountToAdd);



        }

        if (product.definition.id == gems1.Id)//consumable item is pressed
        {

            AddGems(gems1.amountToAdd);


        }
        if (product.definition.id == gems2.Id)//consumable item is pressed
        {

            AddGems(gems2.amountToAdd);



        }
        if (product.definition.id == gems3.Id)//consumable item is pressed
        {

            AddGems(gems3.amountToAdd);


        }

        if (product.definition.id == removeAds.Id)//consumable item is pressed
        {

            PlayerPrefs.SetInt("RemoveAds", 1);


        }
        //else if (product.definition.id == ncItem.Id)//non consumable
        //{
        //    RemoveAds();
        //}
        //else if (product.definition.id == sItem.Id)//subscribed
        //{
        //    ActivateElitePass();
        //}

        return PurchaseProcessingResult.Complete;
    }
    #endregion




    //void CheckNonConsumable(string id)
    //{
    //    if (m_StoreContoller != null)
    //    {
    //        var product = m_StoreContoller.products.WithID(id);
    //        if (product != null)
    //        {
    //            if (product.hasReceipt)//purchased
    //            {
    //                RemoveAds();
    //            }
    //            else
    //            {
    //                ShowAds();
    //            }
    //        }
    //    }
    //}

    //void CheckSubscription(string id)
    //{

    //    var subProduct = m_StoreContoller.products.WithID(id);
    //    if (subProduct != null)
    //    {
    //        try
    //        {
    //            if (subProduct.hasReceipt)
    //            {
    //                var subManager = new SubscriptionManager(subProduct, null);
    //                var info = subManager.getSubscriptionInfo();
    //                /*print(info.getCancelDate());
    //                print(info.getExpireDate());
    //                print(info.getFreeTrialPeriod());
    //                print(info.getIntroductoryPrice());
    //                print(info.getProductId());
    //                print(info.getPurchaseDate());
    //                print(info.getRemainingTime());
    //                print(info.getSkuDetails());
    //                print(info.getSubscriptionPeriod());
    //                print(info.isAutoRenewing());
    //                print(info.isCancelled());
    //                print(info.isExpired());
    //                print(info.isFreeTrial());
    //                print(info.isSubscribed());*/


    //                if (info.isSubscribed() == Result.True)
    //                {
    //                    print("We are subscribed");
    //                    ActivateElitePass();
    //                }
    //                else
    //                {
    //                    print("Un subscribed");
    //                    DeActivateElitePass();
    //                }

    //            }
    //            else
    //            {
    //                print("receipt not found !!");
    //            }
    //        }
    //        catch (Exception)
    //        {

    //            print("It only work for Google store, app store, amazon store, you are using fake store!!");
    //        }
    //    }
    //    else
    //    {
    //        print("product not found !!");
    //    }
    //}


    #region error handeling
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        print("failed" + error);
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        print("initialize failed" + error + message);
    }



    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        print("purchase failed" + failureReason);
    }

    #endregion


    #region extra 

    [Header("Consumable")]
    public TextMeshProUGUI moneyTxt;
    public TextMeshProUGUI gemText;

    public void AddCoins(int num)
    {

        CharacterSelectionSaveManager.instance.money += num;


        StartCoroutine(startCoinShakeEffect(CharacterSelectionSaveManager.instance.money - num, CharacterSelectionSaveManager.instance.money, .5f, moneyTxt));

    }
    public void AddGems(int num)
    {

        CharacterSelectionSaveManager.instance.gems += num;
        StartCoroutine(startCoinShakeEffect(CharacterSelectionSaveManager.instance.gems - num, CharacterSelectionSaveManager.instance.gems, .5f, gemText));


    }

    public IEnumerator startCoinShakeEffect(int oldValue, int newValue, float animTime, TextMeshProUGUI textMeshProUGUI)
    {
        float val;
        float ct = 0;
        float nt;
        float tot = animTime;
        //  coinTxt.GetComponent<Animation>().Play("textShake");
        while (ct < tot)
        {
            ct += Time.deltaTime;
            nt = ct / tot;
            val = Mathf.Lerp(oldValue, newValue, nt);
            textMeshProUGUI.text = ((int)(val)).ToString();

            yield return null;
        }
        //    coinTxt.GetComponent<Animation>().Stop();

    }


}

//    [Header("Non Consumable")]
//    public GameObject AdsPurchasedWindow;
//    public GameObject adsBanner;
//    void RemoveAds()
//    {
//        DisplayAds(false);
//    }
//    void ShowAds()
//    {
//        DisplayAds(true);

//    }
//    void DisplayAds(bool x)
//    {
//        if (!x)
//        {
//            AdsPurchasedWindow.SetActive(true);
//            adsBanner.SetActive(false);
//        }
//        else
//        {
//            AdsPurchasedWindow.SetActive(false);
//            adsBanner.SetActive(true);
//        }
//    }

//    [Header("Subscription")]
//    public GameObject subActivatedWindow;
//    public GameObject premiumBanner;

//    void ActivateElitePass()
//    {
//        setupElitePass(true);
//    }
//    void DeActivateElitePass()
//    {
//        setupElitePass(false);
//    }
//    void setupElitePass(bool x)
//    {
//        if (x)// active
//        {
//            subActivatedWindow.SetActive(true);
//            premiumBanner.SetActive(true);
//        }
//        else
//        {
//            subActivatedWindow.SetActive(false);
//            premiumBanner.SetActive(false);
//        }
//    }



//    #endregion

//}


//[Serializable]
//public class SkuDetails
//{
//    public string productId;
//    public string type;
//    public string title;
//    public string name;
//    public string iconUrl;
//    public string description;
//    public string price;
//    public long price_amount_micros;
//    public string price_currency_code;
//    public string skuDetailsToken;
//}

//[Serializable]
//public class PayloadData
//{
//    public string orderId;
//    public string packageName;
//    public string productId;
//    public long purchaseTime;
//    public int purchaseState;
//    public string purchaseToken;
//    public int quantity;
//    public bool acknowledged;
//}

//[Serializable]
//public class Payload
//{
//    public string json;
//    public string signature;
//    public List<SkuDetails> skuDetails;
//    public PayloadData payloadData;
//}

//[Serializable]
//public class Data
//{
//    public string Payload;
//    public string Store;
//    public string TransactionID;
//}
   #endregion