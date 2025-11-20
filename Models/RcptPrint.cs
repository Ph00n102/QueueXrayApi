using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class RcptPrint
{
    public string FinanceNumber { get; set; } = null!;

    public string? Rcpno { get; set; }

    public double? BillAmount { get; set; }

    public DateTime? BillDateTime { get; set; }

    public string? User { get; set; }

    public string? Hn { get; set; }

    public string? Vn { get; set; }

    public string? Status { get; set; }

    public string? Department { get; set; }

    public string? Pttype { get; set; }

    public double? RemainMoney { get; set; }

    public string? Computer { get; set; }

    public string? CreditCard { get; set; }

    public double? Discount { get; set; }

    public int? BookNumber { get; set; }

    public int? BillNumber { get; set; }

    public string? AccountConfirm { get; set; }

    public double? TotalAmount { get; set; }

    public double? ManualDiscount { get; set; }

    public int? FinancePayTypeId { get; set; }

    public double? CreditCardAmount { get; set; }

    public int? CreditCardId { get; set; }

    public string? CreditCardNo { get; set; }

    public string? CreditCardOwner { get; set; }

    public string? HosGuid { get; set; }

    public string? CreditTransfer { get; set; }

    public string? HosGuidExt { get; set; }

    public DateOnly? BillDate { get; set; }

    public string? BillStaff { get; set; }

    public double? CashAmount { get; set; }

    public double? DepositDebitAmount { get; set; }

    public double? ReceiveCashAmount { get; set; }

    public string? MoneyTransmit { get; set; }

    public int? OfficerId { get; set; }

    public int? RcptPrintTransHeadId { get; set; }

    public TimeOnly? BillTime { get; set; }

    public double? CouponAmount { get; set; }

    public string? CouponNo { get; set; }

    public double? SpecialDiscountAmount { get; set; }

    public string? KioskPay { get; set; }

    public string? KioskRefNo { get; set; }

    public double? ChangeMoney { get; set; }

    public int? HospitalDepartmentId { get; set; }

    public double? QrAmount { get; set; }

    public string? QrRefCode { get; set; }

    public int? RcptDepositTypeId { get; set; }

    public double? KtbHwAmount { get; set; }
}
