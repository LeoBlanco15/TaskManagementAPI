namespace TaskManagement.Core.Constants
{
    public static class ErrorMessages
    {
        // User errors
        public const string UserNotFound = "User not found";
        public const string EmailAlreadyExists = "Email already exists";
        public const string InvalidCredentials = "Invalid email or password";
        public const string UserNotActive = "User account is not active";
        public const string InvalidCurrentPassword = "Current password is incorrect";

        // Project errors
        public const string ProjectNotFound = "Project not found";
        public const string OwnerNotFound = "Project owner not found";

        // Task errors
        public const string TaskNotFound = "Task not found";
        public const string AssigneeNotFound = "Assignee not found";
        public const string CreatorNotFound = "Task creator not found";

        // Token errors
        public const string InvalidRefreshToken = "Invalid refresh token";
        public const string ExpiredRefreshToken = "Refresh token has expired";
        public const string RevokedRefreshToken = "Refresh token has been revoked";
    }
}