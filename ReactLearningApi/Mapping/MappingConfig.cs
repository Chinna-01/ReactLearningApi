
using Domain.DTOs;
using Domain.Entities;
using Mapster;

namespace ReactLearningApi.Mapping
{
    public class MappingProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Employee, EmployeeDto>().TwoWays();
        }
    }
}
