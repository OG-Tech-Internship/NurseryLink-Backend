namespace NurseryLink.Domain.Constants;

public static class PrivilegeNames
{
    public const string ManageTeachers = "ManageTeachers";
    public const string ManageStudents = "ManageStudents";
    public const string ManageParents = "ManageParents";
    public const string ViewReports = "ViewReports";
    public const string ManageAdmins = "ManageAdmins";

    public static readonly string[] All =
    {
        ManageTeachers,
        ManageStudents,
        ManageParents,
        ViewReports,
        ManageAdmins
    };

    public const string ClaimType = "privilege";
}
