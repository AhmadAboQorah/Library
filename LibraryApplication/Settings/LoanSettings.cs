namespace LibraryApplication.Settings;

public class LoanSettings
{
    public const string SectionName = "Loan";
    public int LoanDays { get; set; } = 14;
    public int MaxActiveLoans { get; set; } = 3;
}