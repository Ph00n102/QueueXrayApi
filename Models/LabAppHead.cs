using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class LabAppHead
{
    public int LabAppOrderNumber { get; set; }

    public string? DoctorCode { get; set; }

    public int? LabItemsGroupCode { get; set; }

    public string? Vn { get; set; }

    public string? LabHeadRemark { get; set; }

    public string? Hn { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? ReportDate { get; set; }

    public string? ReporterName { get; set; }

    public TimeOnly? ReportTime { get; set; }

    public string? ConfirmSpecimen { get; set; }

    public string? ConfirmReport { get; set; }

    public string? Department { get; set; }

    public string? FormName { get; set; }

    public string? SubGroupList { get; set; }

    public TimeOnly? OrderTime { get; set; }

    public DateOnly? ReceiveDate { get; set; }

    public TimeOnly? ReceiveTime { get; set; }

    public string? Ward { get; set; }

    public string? ResultNote { get; set; }

    public string? LockResult { get; set; }

    public string? ResultRtf { get; set; }

    public string? OrderNote { get; set; }

    public int? LabReceiveNumber { get; set; }

    public string? ApproveStaff { get; set; }

    public int? OappId { get; set; }

    public DateOnly? Nextdate { get; set; }

    public string? ConfirmOrder { get; set; }

    public string? OrderComputerName { get; set; }

    public string? OrderDepartment { get; set; }

    public string? HosGuid { get; set; }

    public int? LabPerformStatusId { get; set; }

    public string? ConfirmChargeMoney { get; set; }

    public string? FinanceLabConfirm { get; set; }

    public int? HospitalDepartmentId { get; set; }

    public int? LabPriorityId { get; set; }

    public string? LabReceive { get; set; }

    public string? FinanceLabClear { get; set; }

    public string? NotifyDepcode { get; set; }

    public DateTime? EntryDatetime { get; set; }

    public DateTime? UpdateDatetime { get; set; }

    public int? LinkLabOrderNumber { get; set; }

    public int? LabRequestTypeId { get; set; }

    public string? OrderStaff { get; set; }
}
