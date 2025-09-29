using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploDomain.Interfaces
{
    public interface IStructureOperations
    {
        int? GetSupieriorRowOfEmployee(int employeeId, int superiorId);
    }
}
