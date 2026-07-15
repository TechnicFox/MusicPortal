namespace MusicPortal.Repository
{
    public static class PermissionHelper
    {
        public static List<string> GetUserPermissions(this ISession session)
        {
            var permissionsStr = session.GetString("Permissions");
            if (string.IsNullOrEmpty(permissionsStr))
                return new List<string>();

            return permissionsStr
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .ToList();
        }
    }
}
