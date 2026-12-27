namespace LibraryApplication.Authorization;

public static class Policies
{
    public const string CanManageCatalog = "CanManageCatalog";   // المدير: كتب، مؤلفين، تصنيفات
    public const string CanManageLoans = "CanManageLoans";     // المدير: عرض الإعارات المتأخرة
    public const string CanBorrowBooks = "CanBorrowBooks";     // العضو: يستعير ويشوف إعاراته
    public const string CanReturnLoan = "CanReturnLoan";      // صاحب الإعارة أو المدير
}