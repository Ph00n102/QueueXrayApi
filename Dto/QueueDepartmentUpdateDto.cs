using System.ComponentModel.DataAnnotations;

namespace QueueXrayApi.Dto
{
    
    public class QueueDepartmentUpdateDto
    {
        [Required]
        public string Name { get; set; }
        
        // เพิ่ม properties อื่นๆ ตามต้องการ (หากมีมากกว่า 1 field)
        // public string Description { get; set; }
        // public bool IsActive { get; set; }
        // public int DepartmentCode { get; set; }
        // ฯลฯ
    }
}