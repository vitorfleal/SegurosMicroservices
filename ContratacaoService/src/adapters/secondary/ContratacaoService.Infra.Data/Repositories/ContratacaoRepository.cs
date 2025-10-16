using Microsoft.EntityFrameworkCore;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Ports.Repositories;
using ContratacaoService.Infra.Data.Contexts;

namespace ContratacaoService.Infra.Data.Repositories;

public class ContratacaoRepository : IContratacaoRepository
{
    private readonly ContratacaoDbContext _context;

    public ContratacaoRepository(ContratacaoDbContext context)
    {
        _context = context;
    }

    public async Task<Contratacao?> ObterPorIdAsync(Guid id)
    {
        return await _context.Contratacoes
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Contratacao?> ObterPorPropostaIdAsync(Guid propostaId)
    {
        return await _context.Contratacoes
            .FirstOrDefaultAsync(c => c.PropostaId == propostaId);
    }

    public async Task<IEnumerable<Contratacao>> ListarAsync()
    {
        return await _context.Contratacoes
            .OrderByDescending(c => c.DataContratacao)
            .ToListAsync();
    }

    public async Task<Contratacao> SalvarAsync(Contratacao contratacao)
    {
        _context.Contratacoes.Add(contratacao);
        await _context.SaveChangesAsync();
        return contratacao;
    }

    public async Task AtualizarAsync(Contratacao contratacao)
    {
        _context.Contratacoes.Update(contratacao);
        await _context.SaveChangesAsync();
    }
}
