using LibraryApplication.DTOs.CategoryDtos;
using LibraryDomain.Entities;
using Mapster;

namespace LibraryApplication.Mapping;

public class CategoryMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {

        config.NewConfig<SaveCategoryDto, Category>()
            .Map(d => d.Name, s => s.Name.Trim());
    }
}