using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThreeTier.BLL.ModelVM;
using ThreeTier.DAL.Entities;

namespace ThreeTier.BLL.Mapper
{
    public class DomianProfile :Profile
    {
        public DomianProfile()
        {
            CreateMap<Employee, EmployeeVM>().ReverseMap();


        }
    }
}
