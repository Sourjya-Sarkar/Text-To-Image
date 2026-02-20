namespace BlogManagementSystem.Constants
{
    public static class ProjectConstants
    {
        public const string AdminRole = "Admin";
        public const string MemberRole = "Member";

        public static readonly Guid AdminRoleId = new Guid("6bba9ef1-2fec-44d9-87c2-556f1136bcfd");
        public static readonly Guid MemberRoleId = new Guid("c3c251d2-718b-4bfd-be31-445bcb84a991");
        public static readonly Guid AdminUserId = new Guid("c18365ae-e740-41fe-9c79-014c646815eb");
        public static readonly Guid SecondAdminUserId = new Guid("be46be6a-511b-46bc-ad06-0efd6ee72647");

        public const string AdminEmail = "admin@blog.com";
        public const string AdminPassword = "YourComplexPassword123!";

        public const string SecondAdminEmail = "admin2@blog.com";
        public const string SecondAdminPassword = "YourComplexPassword123!";
    }
}