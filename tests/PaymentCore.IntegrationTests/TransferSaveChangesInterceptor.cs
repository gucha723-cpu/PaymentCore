using Microsoft.EntityFrameworkCore.Diagnostics;

namespace PaymentCore.IntegrationTests;

[Collection("Database")]
public class TransferSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly TaskCompletionSource _taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _callCount;
    

    public async override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (Interlocked.Increment(ref _callCount) == 2)
        {
            _taskCompletionSource.SetResult();
        }
        await _taskCompletionSource.Task;
        return  await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}