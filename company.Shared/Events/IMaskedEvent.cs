using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public interface IMaskedEvent
    {
        object MaskData();
    }
}