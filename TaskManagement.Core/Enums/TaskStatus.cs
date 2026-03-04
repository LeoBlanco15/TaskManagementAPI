using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Core.Enums
{
    public enum CurrentTaskStatus
    {
        Todo = 1,
        InProgress = 2,
        InReview = 3,
        Done = 4,
        Cancelled = 5
    }
}
