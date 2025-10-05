using AutoMapper;
using BaoEmcommerce.Books;

namespace BaoEmcommerce;

public class BaoEmcommerceApplicationAutoMapperProfile : Profile
{
    public BaoEmcommerceApplicationAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
    }
}
