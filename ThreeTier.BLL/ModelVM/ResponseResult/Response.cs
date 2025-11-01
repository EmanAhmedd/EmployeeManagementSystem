using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeTier.BLL.ModelVM.ResponseResult
{
    public record Response<T>(T result ,string? errorMessage,bool HasErrorOrNot);
    
}
