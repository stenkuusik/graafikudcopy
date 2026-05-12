using Graafikud.Api.Models;

namespace Graafikud.Api.Interfaces;

public interface IScheduleGeneratorService
{
    /// <summary>
    /// Generates draft shifts for the given establishment and month.
    /// Skips days that already have shifts.
    /// Respects approved full-day availability exceptions.
    /// Balances load by assigning the employee with the fewest shifts first.
    /// </summary>
    Task<List<Shift>> GenerateAsync(int establishmentId, int year, int month, CancellationToken ct = default);
}
