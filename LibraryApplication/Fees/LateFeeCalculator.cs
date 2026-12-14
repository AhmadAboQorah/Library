using LibraryApplication.Exceptions;

namespace LibraryApplication.Fees;

public class LateFeeCalculator
{
    private const int GraceDays = 2;
    private const decimal DailyRate = 0.25m;
    private const decimal MaxFee = 10m;

    private readonly TimeProvider _time;

    public LateFeeCalculator(TimeProvider time) => _time = time;

    public decimal Calculate(DateTime loanDate, DateTime dueDate, DateTime? returnDate)
    {
        var endDate = (returnDate ?? _time.GetUtcNow().UtcDateTime).Date;

        if (endDate < loanDate.Date)
            throw new BusinessRuleException("Return date cannot be before the loan date.");

        var lateDays = (endDate - dueDate.Date).Days;

        if (lateDays <= GraceDays) return 0m;

        return Math.Min(lateDays * DailyRate, MaxFee);
    }
}