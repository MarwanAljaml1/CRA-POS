using Muslim.Domain.IdName;
using Muslim.Domain.InvoiceLogs;
using PointOfSale.Integration.Invoices;

namespace Muslim.Application.InvoiceLogs.MapperProfile;


public class InvoiceLogMapperProfile : Profile
{
    public InvoiceLogMapperProfile()
    {

        CreateMap<SendInvoiceResponse, InvoiceLog>()
            .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.ErrorMessage))
            .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => GetInvoiceId(src.InvoiceId!)))
            .ReverseMap();

        CreateMap<InvoiceLog, IdNameDto>().ReverseMap();
        CreateMap<InvoiceLog, InvoiceLog>().ReverseMap();
    }

    private static int GetInvoiceId(string invoiceId)
    {
        IInvoiceRepository _invoiceRepository = null!;
        _invoiceRepository = _invoiceRepository.Inject();

        var id = _invoiceRepository.FirstOrDefault(x => x.BusinessInvoiceId == invoiceId, s => s.Id);
        return id;
    }
}

