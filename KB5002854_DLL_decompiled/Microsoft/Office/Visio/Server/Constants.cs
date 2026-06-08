using System;
using System.Security.Principal;

namespace Microsoft.Office.Visio.Server;

internal class Constants
{
	public const long MaximumDiagramSize = 52428800L;

	public const int DefaultMaximumDiagramSize = 26214400;

	public const int MaximumCacheAge = 34560;

	public const int DefaultMaximumCacheAge = 60;

	public const int MinimumCacheAge = 0;

	public const int DefaultMinimumCacheAge = 5;

	public const int HealthMinimumCacheAge = 3;

	public const long MaximumCacheSize = 1024000L;

	public const long DefaultMaximumCacheSize = 5120L;

	public const long MinimumCacheSize = 100L;

	public const long MaximumCacheSizeHealth = 1024L;

	public const string ServerExtensionVdw = "VDW";

	public const string ServerExtensionVsdx = "VSDX";

	public const string ServerExtensionVsdm = "VSDM";

	public const int VwaCacheItemExpirationTime = 2;

	public const int DefaultMaxRecalcDuration = 60;

	public const int MaximumMaxRecalcDuration = 120;

	public const int MiniumMaxRecalcDuration = 10;

	public const int OneMegabyte = 1048576;

	public const string HelpCollectionName = "VGSEndUser";

	public const string WebAccessFeatureId = "9FEC40EA-A949-407d-BE09-6CBA26470A0C";

	public const string SPWorkerProcessGroupName = "WSS_WPG";

	public static readonly SecurityIdentifier AnonymousSecurityIndetifier = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null);

	public static readonly SecurityIdentifier FormsAuthSecurityIdentifier = new SecurityIdentifier(WellKnownSidType.NullSid, null);

	public static readonly TimeSpan AddonDataHandlerRequestTimeout = new TimeSpan(0, 2, 0);

	public static readonly TimeSpan DiagramResourceMaxAge = new TimeSpan(24, 0, 0);
}
