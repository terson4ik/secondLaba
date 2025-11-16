using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackLibrary
{
    public interface IStack
    {
        int Size { get; }
        double PeekTop();
    }
}
