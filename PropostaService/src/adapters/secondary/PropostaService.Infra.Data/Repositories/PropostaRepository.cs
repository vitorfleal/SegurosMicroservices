using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Ports.Repositories;
using PropostaService.Infra.Data.Contexts;

namespace PropostaService.Infra.Data.Repositories;

public class PropostaRepository : IPropostaRepository
{
    private readonly PropostaDbContext _context;

    public PropostaRepository(PropostaDbContext context)
    {
        _context = context;
    }

    public async Task<Proposta?> ObterPorIdAsync(Guid id)
    {
        return await _context.Propostas
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Proposta?> ObterPorNumeroAsync(string numero)
    {
        return await _context.Propostas
            .FirstOrDefaultAsync(p => p.NumeroProposta.Valor == numero);
    }

    public async Task<IEnumerable<Proposta>> ListarAsync()
    {
        return await _context.Propostas
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();
    }

    public async Task<Proposta> SalvarAsync(Proposta proposta)
    {
        _context.Propostas.Add(proposta);
        await _context.SaveChangesAsync();
        return proposta;
    }

    public async Task AtualizarAsync(Proposta proposta)
    {
        _context.Propostas.Update(proposta);
        await _context.SaveChangesAsync();
    }
}

