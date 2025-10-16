using System;
using System.Collections.Generic;

namespace BigSunWorldMachineTest.Models;

public partial class BorrowRecord
{
    public int BorrowId { get; set; }

    public DateTime? BorrowDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public bool IsReturned { get; set; }

    public int BookId { get; set; }

    public int MemberId { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;
}
