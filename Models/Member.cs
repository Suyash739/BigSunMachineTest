using System;
using System.Collections.Generic;

namespace BigSunWorldMachineTest.Models;

public partial class Member
{
    public int MemberId { get; set; }

    public string Names { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateTime JoinDate { get; set; }

    public virtual ICollection<BorrowRecord> BorrowRecords { get; } = new List<BorrowRecord>();
}
