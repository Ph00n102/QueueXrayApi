namespace QueueXrayApi.Data;

public class PatientVisit
{
    public string Cid { get; set; }
    public string Pname { get; set; }
    public string Fname { get; set; }
    public string Lname { get; set; }
    public string Sex { get; set; }
    public string Name { get; set; } // จาก pttype
    public DateOnly? Birthday { get; set; }
    public string Pttype { get; set; }
    public string PttypeCode { get; set; }
    public DateOnly? Vstdate { get; set; }
    public TimeOnly? Vsttime { get; set; }
}