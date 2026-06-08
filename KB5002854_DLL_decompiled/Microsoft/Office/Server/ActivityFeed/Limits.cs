using System;

namespace Microsoft.Office.Server.ActivityFeed;

public class Limits
{
	public const int MAX_ActivitiesPerUserDisplayed = 100;

	public const int MAX_ActivitiesPerUserStored = 500;

	public const int MAX_BatchSizeRead = 200;

	public const int MAX_BatchSizeWrite = 1000;

	public const int MAX_DateYear = 9999;

	public const int MAX_DescriptionSize = 1000;

	public const int MAX_EventsPerBatch = 1000;

	public const int MAX_EventsPerFeedJobRun = 100000;

	public const int MAX_IconHeightPixels = 80;

	public const int MAX_IconWidthPixels = 120;

	public const int MAX_LinkSize = 1000;

	public const int MAX_NameSize = 256;

	public const int MAX_PictureHeightPixels = 360;

	public const int MAX_PictureWidthPixels = 480;

	public const int MAX_PropertyValueSizeInFeed = 200;

	public const int MAX_RollupSize = 20;

	public const int MAX_SecondsIntoPast = 1209600;

	public const int MAX_SecondsPerMonth = 2678400;

	public const int MAX_SecondsPerYear = 31622400;

	public const int MAX_TemplateSize = 2000;

	public const int MAX_TemplateVariableSize = 4000;

	public const int MAX_TextSize = 4000;

	public const int MAX_UsersPerGathererRun = 200;

	internal static TimeSpan MAX_WindowIntoPast;

	internal static TimeSpan MAX_WindowIntoPastDateReminder;

	public const int MIN_DateYear = 1753;

	public const int MIN_RollupSize = 5;

	public const int SecondsPerDay = 86400;

	public const int SecondsPerHour = 3600;

	public const int SecondsPerWeek = 604800;
}
