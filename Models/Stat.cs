using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTiemCatToc.Models;

public partial class Stat
{
    [Key]
    [Column("StatID")]
    public int StatId { get; set; }

    [StringLength(50)]
    public string? Month { get; set; }

    [Column("TopServiceID")]
    public int? TopServiceId { get; set; }

    [Column("TopStaffID")]
    public int? TopStaffId { get; set; }

    [ForeignKey("TopServiceId")]
    [InverseProperty("Stats")]
    public virtual Service? TopService { get; set; }

    [ForeignKey("TopStaffId")]
    [InverseProperty("Stats")]
    public virtual User? TopStaff { get; set; }
}