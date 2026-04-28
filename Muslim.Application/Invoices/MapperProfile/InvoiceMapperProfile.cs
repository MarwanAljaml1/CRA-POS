using Muslim.Domain.IdName;
using Muslim.Domain.Invoices;
using Muslim.Domain.Invoices.Dtos;
using PointOfSale.Integration.Invoices;

namespace Muslim.Application.Invoices.MapperProfile;


public class InvoiceMapperProfile : Profile
{
    public InvoiceMapperProfile()
    {
        #region List
        CreateMap<Invoice, ListInvoiceDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BusinessInvoiceId))
            .ReverseMap();
        #endregion

        #region Create
        CreateMap<CreateInvoiceDto, Invoice>()
            .ForMember(dest => dest.BusinessInvoiceId, opt => opt.MapFrom(src => src.InvoiceId))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.InvoiceAmount.ToString()))

            .ForMember(dest => dest.Sync, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.IsResendEnabled, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Status.Pending))
            .ReverseMap()
            .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => src.BusinessInvoiceId))
            ;
        #endregion

        #region Send Invoice
        CreateMap<Invoice, SendInvoiceDto>()
            .ForMember(x => x.InvoiceId, opt => opt.MapFrom(src => src.BusinessInvoiceId))
            .ReverseMap();

        #endregion

        #region Update
        CreateMap<Invoice, UpdateInvoiceDto>().ReverseMap();
        #endregion

        CreateMap<Invoice, IdNameDto>().ReverseMap();
        CreateMap<Invoice, Invoice>().ReverseMap();
    }
}

