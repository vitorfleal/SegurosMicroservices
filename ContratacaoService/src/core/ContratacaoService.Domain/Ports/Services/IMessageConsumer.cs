namespace ContratacaoService.Domain.Ports.Services;

public interface IMessageConsumer
{
    void StartConsuming();
    void StopConsuming();
}
