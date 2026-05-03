using Mapster;
using TaskManagement.Application.Common.DTOs;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Common.Mappings;

public sealed class TaskMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<TaskItem, TaskDto>();

        config.NewConfig<PagedResult<TaskItem>, PagedResultDto<TaskDto>>()
            .Map(dest => dest.Items, src => src.Items.Adapt<IReadOnlyList<TaskDto>>(config));
    }
}
