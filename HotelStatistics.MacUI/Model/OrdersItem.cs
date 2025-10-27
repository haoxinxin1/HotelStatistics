using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelStatistics.MacUI.Model
{
    public  class Welcome<T>
    {
        [JsonPropertyName("code")]
        public long Code { get; set; }

        [JsonPropertyName("message")]
        public object Message { get; set; }

        [JsonPropertyName("data")]
        public T Data { get; set; }
    }

    public  class CheckOutData
    {
        [JsonPropertyName("orders")]
        public Order[] Orders { get; set; }

        [JsonPropertyName("total")]
        public long Total { get; set; }

        [JsonPropertyName("unConfirmedATOOrderCount")]
        public long UnConfirmedAtoOrderCount { get; set; }

        [JsonPropertyName("pageCount")]
        public long PageCount { get; set; }

        [JsonPropertyName("pageIndex")]
        public long PageIndex { get; set; }

        [JsonPropertyName("unBookingInvoiceCount")]
        public long UnBookingInvoiceCount { get; set; }

        [JsonPropertyName("otaOrderCount")]
        public long OtaOrderCount { get; set; }

        [JsonPropertyName("supplierOrderCount")]
        public long SupplierOrderCount { get; set; }

        [JsonPropertyName("ctOrderCount")]
        public long CtOrderCount { get; set; }

        [JsonPropertyName("officialOrderCount")]
        public long OfficialOrderCount { get; set; }

        [JsonPropertyName("targetUrl")]
        public string TargetUrl { get; set; }

        [JsonPropertyName("detail")]
        public object Detail { get; set; }

        [JsonPropertyName("logId")]
        public string LogId { get; set; }
    }

    public  class Order
    {
        [JsonPropertyName("merchantRoomName")]
        public object MerchantRoomName { get; set; }

        [JsonPropertyName("existOrderRemark")]
        public bool ExistOrderRemark { get; set; }

        [JsonPropertyName("orderRemark")]
        public object OrderRemark { get; set; }

        [JsonPropertyName("feeCanceled")]
        public object FeeCanceled { get; set; }

        [JsonPropertyName("masterOrderId")]
        public object MasterOrderId { get; set; }

        [JsonPropertyName("partHotelCount")]
        public object PartHotelCount { get; set; }

        [JsonPropertyName("competeState")]
        public object CompeteState { get; set; }

        [JsonPropertyName("leftSeconds")]
        public object LeftSeconds { get; set; }

        [JsonPropertyName("extFormType")]
        public object ExtFormType { get; set; }

        [JsonPropertyName("refOvertimeModifyStage")]
        public object RefOvertimeModifyStage { get; set; }

        [JsonPropertyName("orderRemarkInfo")]
        public object OrderRemarkInfo { get; set; }

        [JsonPropertyName("buttonListDisplay")]
        public object OrderButtonListDisplay { get; set; }

        [JsonPropertyName("sourceTypeDisplay")]
        public string OrderSourceTypeDisplay { get; set; }

        [JsonPropertyName("orderTypeDisplay")]
        public string OrderOrderTypeDisplay { get; set; }

        [JsonPropertyName("roomNameDisplay")]
        public string OrderRoomNameDisplay { get; set; }

        [JsonPropertyName("clientNameDisplay")]
        public string OrderClientNameDisplay { get; set; }

        [JsonPropertyName("clientNameDomestic")]
        public string OrderClientNameDomestic { get; set; }

        [JsonPropertyName("hotelNameDisplay")]
        public string OrderHotelNameDisplay { get; set; }

        [JsonPropertyName("hourRoom")]
        public bool HourRoom { get; set; }

        [JsonPropertyName("guaranteeTypeDisplay")]
        public object OrderGuaranteeTypeDisplay { get; set; }

        [JsonPropertyName("arrivalAndDepartureDomestic")]
        public string OrderArrivalAndDepartureDomestic { get; set; }

        [JsonPropertyName("showConnectGuestCurrentDay")]
        public bool ShowConnectGuestCurrentDay { get; set; }

        [JsonPropertyName("isShowConnectGuestCurrentDay")]
        public bool OrderIsShowConnectGuestCurrentDay { get; set; }

        [JsonPropertyName("orderStatusDisplay")]
        public string OrderOrderStatusDisplay { get; set; }

        [JsonPropertyName("arrivalAndDeparture")]
        public string OrderArrivalAndDeparture { get; set; }

        [JsonPropertyName("allicanceOrder")]
        public bool AllicanceOrder { get; set; }

        [JsonPropertyName("competeOrder")]
        public bool CompeteOrder { get; set; }

        [JsonPropertyName("confirmOtherWayType")]
        public object OrderConfirmOtherWayType { get; set; }

        [JsonPropertyName("currentOrderStatus")]
        public object OrderCurrentOrderStatus { get; set; }

        [JsonPropertyName("cancelTimeOut")]
        public bool CancelTimeOut { get; set; }

        [JsonPropertyName("remarks")]
        public object OrderRemarks { get; set; }

        [JsonPropertyName("freeRoomOrder")]
        public bool FreeRoomOrder { get; set; }

        [JsonPropertyName("roomTicketOrder")]
        public bool RoomTicketOrder { get; set; }

        [JsonPropertyName("bedRemarks")]
        public object OrderBedRemarks { get; set; }

        [JsonPropertyName("notifyType")]
        public object OrderNotifyType { get; set; }

        [JsonPropertyName("buttonList")]
        public object ButtonList { get; set; }

        [JsonPropertyName("childInfo")]
        public object ChildInfo { get; set; }

        [JsonPropertyName("otaCtOrder")]
        public bool OtaCtOrder { get; set; }

        [JsonPropertyName("childPriceOrder")]
        public bool ChildPriceOrder { get; set; }

        [JsonPropertyName("sourceType")]
        public string OrderSourceType { get; set; }

        [JsonPropertyName("showSalePrice")]
        public bool ShowSalePrice { get; set; }

        [JsonPropertyName("showCostPrice")]
        public bool ShowCostPrice { get; set; }

        [JsonPropertyName("totalCostPrice")]
        public string OrderTotalCostPrice { get; set; }

        [JsonPropertyName("autoConfirmed")]
        public object AutoConfirmed { get; set; }

        [JsonPropertyName("showGuidedPrice")]
        public bool OrderShowGuidedPrice { get; set; }

        [JsonPropertyName("allinanceName")]
        public string OrderAllinanceName { get; set; }

        [JsonPropertyName("promotionList")]
        public object OrderPromotionList { get; set; }

        [JsonPropertyName("ctripOrderSourceType")]
        public string OrderCtripOrderSourceType { get; set; }

        [JsonPropertyName("showPriceType")]
        public long OrderShowPriceType { get; set; }

        [JsonPropertyName("formID")]
        public long OrderFormId { get; set; }

        [JsonPropertyName("orderID")]
        public string OrderOrderId { get; set; }

        [JsonPropertyName("hotel")]
        public long OrderHotel { get; set; }

        [JsonPropertyName("token")]
        public string OrderToken { get; set; }

        [JsonPropertyName("clientName")]
        public string OrderClientName { get; set; }

        [JsonPropertyName("orderKey")]
        public object OrderOrderKey { get; set; }

        [JsonPropertyName("domestic")]
        public bool Domestic { get; set; }

        [JsonPropertyName("mainLand")]
        public bool MainLand { get; set; }

        [JsonPropertyName("pp")]
        public bool Pp { get; set; }

        [JsonPropertyName("hotelName")]
        public object OrderHotelName { get; set; }

        [JsonPropertyName("hotelEName")]
        public object OrderHotelEName { get; set; }

        [JsonPropertyName("orderStatus")]
        public long OrderOrderStatus { get; set; }

        [JsonPropertyName("orderType")]
        public string OrderOrderType { get; set; }

        [JsonPropertyName("amount")]
        public object OrderAmount { get; set; }

        [JsonPropertyName("roomID")]
        public object OrderRoomId { get; set; }

        [JsonPropertyName("roomName")]
        public string OrderRoomName { get; set; }

        [JsonPropertyName("quantity")]
        public long OrderQuantity { get; set; }

        [JsonPropertyName("con")]
        public bool Con { get; set; }

        [JsonPropertyName("guaranteeType")]
        public string OrderGuaranteeType { get; set; }

        [JsonPropertyName("holdRoom")]
        public bool HoldRoom { get; set; }

        [JsonPropertyName("urgent")]
        public bool Urgent { get; set; }

        [JsonPropertyName("guests")]
        public long OrderGuests { get; set; }

        [JsonPropertyName("arrival")]
        public DateTimeOffset OrderArrival { get; set; }

        [JsonPropertyName("departure")]
        public DateTimeOffset OrderDeparture { get; set; }

        [JsonPropertyName("roomEnName")]
        public string OrderRoomEnName { get; set; }

        [JsonPropertyName("formDate")]
        public string OrderFormDate { get; set; }

        [JsonPropertyName("liveDays")]
        public long OrderLiveDays { get; set; }

        [JsonPropertyName("creditOrder")]
        public bool CreditOrder { get; set; }

        [JsonPropertyName("guaranteed")]
        public bool Guaranteed { get; set; }

        [JsonPropertyName("freeSale")]
        public bool FreeSale { get; set; }

        [JsonPropertyName("riskyOrder")]
        public object RiskyOrder { get; set; }

        [JsonPropertyName("paymentType")]
        public object OrderPaymentType { get; set; }

        [JsonPropertyName("orderStatusType")]
        public string OrderOrderStatusType { get; set; }

        [JsonPropertyName("totalSalePrice")]
        public string OrderTotalSalePrice { get; set; }

        [JsonPropertyName("riskyType")]
        public object OrderRiskyType { get; set; }

        [JsonPropertyName("hourRom")]
        public bool HourRom { get; set; }

        [JsonPropertyName("childCount")]
        public long OrderChildCount { get; set; }

        [JsonPropertyName("currency")]
        public string OrderCurrency { get; set; }

        [JsonPropertyName("OrderID")]
        public string OrderId { get; set; }

        [JsonPropertyName("FormID")]
        public long FormId { get; set; }

        [JsonPropertyName("OrderKey")]
        public object OrderKey { get; set; }

        [JsonPropertyName("FormDate")]
        public string FormDate { get; set; }

        [JsonPropertyName("OrderDate")]
        public object OrderDate { get; set; }

        [JsonPropertyName("OrderCreateDate")]
        public object OrderCreateDate { get; set; }

        [JsonPropertyName("Token")]
        public string Token { get; set; }

        [JsonPropertyName("SourceType")]
        public string SourceType { get; set; }

        [JsonPropertyName("CtripOrderSourceType")]
        public string CtripOrderSourceType { get; set; }

        [JsonPropertyName("OrderType")]
        public string OrderType { get; set; }

        [JsonPropertyName("OrderStatus")]
        public long OrderStatus { get; set; }

        [JsonPropertyName("OrderStatusType")]
        public string OrderStatusType { get; set; }

        [JsonPropertyName("RoomName")]
        public string RoomName { get; set; }

        [JsonPropertyName("RoomEnName")]
        public string RoomEnName { get; set; }

        [JsonPropertyName("RoomID")]
        public object RoomId { get; set; }

        [JsonPropertyName("Hotel")]
        public long Hotel { get; set; }

        [JsonPropertyName("HotelName")]
        public object HotelName { get; set; }

        [JsonPropertyName("HotelEName")]
        public object HotelEName { get; set; }

        [JsonPropertyName("Quantity")]
        public long Quantity { get; set; }

        [JsonPropertyName("Arrival")]
        public DateTimeOffset Arrival { get; set; }

        [JsonPropertyName("Departure")]
        public DateTimeOffset Departure { get; set; }

        [JsonPropertyName("LiveDays")]
        public long LiveDays { get; set; }

        [JsonPropertyName("Guests")]
        public long Guests { get; set; }

        [JsonPropertyName("Currency")]
        public string Currency { get; set; }

        [JsonPropertyName("Amount")]
        public object Amount { get; set; }

        [JsonPropertyName("TotalCostPrice")]
        public string TotalCostPrice { get; set; }

        [JsonPropertyName("TotalSalePrice")]
        public string TotalSalePrice { get; set; }

        [JsonPropertyName("IsShowSalePrice")]
        public bool IsShowSalePrice { get; set; }

        [JsonPropertyName("IsShowCostPrice")]
        public bool IsShowCostPrice { get; set; }

        [JsonPropertyName("ShowGuidedPrice")]
        public bool ShowGuidedPrice { get; set; }

        [JsonPropertyName("ShowPriceType")]
        public long ShowPriceType { get; set; }

        [JsonPropertyName("PaymentType")]
        public object PaymentType { get; set; }

        [JsonPropertyName("PromotionList")]
        public object PromotionList { get; set; }

        [JsonPropertyName("ClientName")]
        public string ClientName { get; set; }

        [JsonPropertyName("IsHoldRoom")]
        public bool IsHoldRoom { get; set; }

        [JsonPropertyName("IsUrgent")]
        public bool IsUrgent { get; set; }

        [JsonPropertyName("IsFreeSale")]
        public bool IsFreeSale { get; set; }

        [JsonPropertyName("IsCreditOrder")]
        public bool IsCreditOrder { get; set; }

        [JsonPropertyName("IsGuaranteed")]
        public bool IsGuaranteed { get; set; }

        [JsonPropertyName("GuaranteeType")]
        public string GuaranteeType { get; set; }

        [JsonPropertyName("IsAutoConfirmed")]
        public object IsAutoConfirmed { get; set; }

        [JsonPropertyName("IsCON")]
        public bool IsCon { get; set; }

        [JsonPropertyName("IsPP")]
        public bool IsPp { get; set; }

        [JsonPropertyName("IsRiskyOrder")]
        public object IsRiskyOrder { get; set; }

        [JsonPropertyName("RiskyType")]
        public object RiskyType { get; set; }

        [JsonPropertyName("ChildCount")]
        public long ChildCount { get; set; }

        [JsonPropertyName("AllinanceName")]
        public string AllinanceName { get; set; }

        [JsonPropertyName("IsHourRoom")]
        public bool IsHourRoom { get; set; }

        [JsonPropertyName("HourRoomInfo")]
        public object HourRoomInfo { get; set; }

        [JsonPropertyName("clientNameNormalized")]
        public object ClientNameNormalized { get; set; }

        [JsonPropertyName("clientNameNormalizedCopy")]
        public object ClientNameNormalizedCopy { get; set; }

        [JsonPropertyName("NotifyType")]
        public object NotifyType { get; set; }

        [JsonPropertyName("BedRemarks")]
        public object BedRemarks { get; set; }

        [JsonPropertyName("Remarks")]
        public object Remarks { get; set; }

        [JsonPropertyName("ConfirmOtherWayType")]
        public object ConfirmOtherWayType { get; set; }

        [JsonPropertyName("CurrentOrderStatus")]
        public object CurrentOrderStatus { get; set; }

        [JsonPropertyName("RightsVMInfo")]
        public object RightsVmInfo { get; set; }

        [JsonPropertyName("IsRoomTicketOrder")]
        public bool IsRoomTicketOrder { get; set; }

        [JsonPropertyName("ComplainStatus")]
        public object ComplainStatus { get; set; }

        [JsonPropertyName("OrderFaqStatus")]
        public object OrderFaqStatus { get; set; }

        [JsonPropertyName("IsAllicanceOrder")]
        public bool IsAllicanceOrder { get; set; }

        [JsonPropertyName("HourStartTime")]
        public object HourStartTime { get; set; }

        [JsonPropertyName("HourEndTime")]
        public object HourEndTime { get; set; }

        [JsonPropertyName("IsCancelTimeOut")]
        public bool IsCancelTimeOut { get; set; }

        [JsonPropertyName("isCompeteOrder")]
        public bool IsCompeteOrder { get; set; }

        [JsonPropertyName("IsChildPriceOrder")]
        public bool IsChildPriceOrder { get; set; }

        [JsonPropertyName("GuestInputPersonCountDesc")]
        public object GuestInputPersonCountDesc { get; set; }

        [JsonPropertyName("isOvertimeModify")]
        public bool IsOvertimeModify { get; set; }

        [JsonPropertyName("refOrderID")]
        public long RefOrderId { get; set; }

        [JsonPropertyName("orderStatusDesc")]
        public object OrderStatusDesc { get; set; }

        [JsonPropertyName("isOtaCtOrder")]
        public bool IsOtaCtOrder { get; set; }

        [JsonPropertyName("SourceTypeDisplay")]
        public string SourceTypeDisplay { get; set; }

        [JsonPropertyName("OrderTypeDisplay")]
        public string OrderTypeDisplay { get; set; }

        [JsonPropertyName("OrderStatusDisplay")]
        public string OrderStatusDisplay { get; set; }

        [JsonPropertyName("RoomNameDisplay")]
        public string RoomNameDisplay { get; set; }

        [JsonPropertyName("ArrivalAndDeparture")]
        public string ArrivalAndDeparture { get; set; }

        [JsonPropertyName("ClientNameDisplay")]
        public string ClientNameDisplay { get; set; }

        [JsonPropertyName("GuaranteeTypeDisplay")]
        public object GuaranteeTypeDisplay { get; set; }

        [JsonPropertyName("ButtonListDisplay")]
        public object ButtonListDisplay { get; set; }

        [JsonPropertyName("IsShowConnectGuestCurrentDay")]
        public bool IsShowConnectGuestCurrentDay { get; set; }

        [JsonPropertyName("FormDateDomestic")]
        public string FormDateDomestic { get; set; }

        [JsonPropertyName("ClientNameDomestic")]
        public string ClientNameDomestic { get; set; }

        [JsonPropertyName("ArrivalAndDepartureDomestic")]
        public string ArrivalAndDepartureDomestic { get; set; }

        [JsonPropertyName("HotelNameDisplay")]
        public string HotelNameDisplay { get; set; }

        [JsonPropertyName("TargetURL")]
        public string TargetUrl { get; set; }

        [JsonPropertyName("EnableChooseSendSMS")]
        public bool EnableChooseSendSms { get; set; }

        [JsonPropertyName("DisableSendSMSReason")]
        public string DisableSendSmsReason { get; set; }

        [JsonPropertyName("EnableChooseSendIM")]
        public bool EnableChooseSendIm { get; set; }

        [JsonPropertyName("DisableSendIMReason")]
        public string DisableSendImReason { get; set; }
    }

    public class SumCountRepoonse
    {
        public SumCount SumCount { get; set; }
    }
    public class SumCount
    {
        [JsonPropertyName("ctripMap")]
        public int CtripMap { get; set; }
    }
}
