namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IProfileUserData
{
	string FirstName { get; }

	string LastName { get; }

	string FullName { get; }

	string FriendlyName { get; }

	string PrimaryEmail { get; }

	string ThumbnailUrl { get; }

	string ThumbnailUrlSmall { get; }
}
