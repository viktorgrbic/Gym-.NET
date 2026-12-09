using Domain.Interfaces;
using MediatR;
using Application.DTOs;

namespace Application.Features.Treninzi.Queries
{
    public record PretraziTreningeQuery(string? Naziv, int? TrenerId, DateTime? DatumOd,
        DateTime? DatumDo, int? PosleSata, bool SamoSaSlobodnimMestima) : IRequest<List<TreningPretragaDto>>;

    public class PretraziTreningeHandler : IRequestHandler<PretraziTreningeQuery, List<TreningPretragaDto>>
    {
        private readonly IUnitOfWork _uow;

        public PretraziTreningeHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<TreningPretragaDto>> Handle(PretraziTreningeQuery request, CancellationToken cancellationToken)
        {
            // Ako "od" nije zadat, prikazujemo samo buduće treninge
            var od = request.DatumOd ?? DateTime.Now;

            var treninzi = await _uow.Treninzi.PretraziAsync(request.Naziv, request.TrenerId, od,
                request.DatumDo, request.PosleSata, request.SamoSaSlobodnimMestima);

            return treninzi.Select(t => t.UPretragaDto()).ToList();
        }
    }
}