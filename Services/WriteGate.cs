namespace VeterinaryClinic.Services;

// Tek uygulama sürecindeki randevu ve takvim yazımlarını birlikte sıraya alır.
public sealed class WriteGate
{
    public SemaphoreSlim Semaphore { get; } = new(1, 1);
}
