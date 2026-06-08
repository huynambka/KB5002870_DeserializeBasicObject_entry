using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.Vroom;

internal static class VroomSPConstants
{
	public static class Fields
	{
		public static class Client
		{
			public const string CreatedDateTime = "CreatedDateTime_Client";

			public const string LastModifiedDateTime = "LastModifiedDateTime_Client";
		}

		public const string Author = "Author";

		public const string Editor = "Editor";
	}

	public static class FirstPartyApplications
	{
		public static readonly HashSet<string> OneNote = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "a007be47-3eac-48db-b90f-9f1adb581217", "213974e3-9f0d-465c-9bc5-03a936c0a32d", "b483bb1b-8b72-418e-a3c8-64684af0d252", "27c25291-fc08-45a8-9429-c557ee9a20c0", "39cd23b6-3b00-4a00-a393-b4bca915aad6" };
	}

	public static class Headers
	{
		public static class Prefer
		{
			public const string AllowSchemaMismatch = "allowschemamismatch";

			public const string DeltaShowRemovedAsDeleted = "deltashowremovedasdeleted";

			public const string DeltaTraversePermissionGaps = "deltatraversepermissiongaps";

			public const string HonorNonIndexedQueriesWarningMayFailRandomly = "HonorNonIndexedQueriesWarningMayFailRandomly";
		}

		public const string X_AGS_RouteKey = "X-AGS-RouteKey";

		public const string X_AGSRESP_RouteKey = "X-AGSRESP-RouteKey";

		public const string X_AGS_RouteKeyApplicationEndpointList = "X-AGS-RouteKeyApplicationEndpointList";

		public const string X_AGSRESP_RouteKeyApplicationEndpointList = "X-AGSRESP-RouteKeyApplicationEndpointList";

		public const string X_AGSRESP_TransparentRedirect = "X-AGSRESP-TransparentRedirect";
	}

	public static class KillSwitches
	{
		public static readonly Guid AllowExpandWhenResultIsPending = Guid.Parse("8D5D199E-6085-47AA-B931-E5C53977CF9F");

		public static readonly Guid AllowProvision = Guid.Parse("7C33D393-D6C6-4800-A568-2FDD653ECD3C");

		public static readonly Guid ExtractAuthHeaderFromRequestKillSwitch = Guid.Parse("0BB26322-69F2-44FC-BA6F-256223A03B8F");

		public static readonly Guid ItemToItemKillSwitch = Guid.Parse("8C228F34-7122-47F6-9B88-395013A1F21C");

		public static readonly Guid ItemToItemLimitFanOutToFiveKillSwitch = Guid.Parse("C7D03CE7-04EE-41AD-8F20-9A38C6825652");

		public static readonly Guid ItemToItemLimitFanOutToOneKillSwitch = Guid.Parse("180B3280-D4D8-4D28-A026-4E71EDD37BFE");

		public static readonly Guid NewScopeForBypassSecurityTrimming = Guid.Parse("68ADC405-A4AC-4C3A-A589-1ACB32F8E3F7");

		public static readonly Guid ResolveUserIdForItemsKillSwitch = Guid.Parse("518eb899-5fee-48b1-9763-1aa57497c730");

		public static readonly Guid SameSizeFieldForFoldersAndFiles = Guid.Parse("A4B33B4A-4D97-4828-A428-F94B14CACDA0");

		public static readonly Guid SupportEmailInActivities = Guid.Parse("5DB2A16D-4C70-4006-8674-5CCDD6A3BD76");

		public static readonly Guid UseCultureInvariantRegexKillSwitch = Guid.Parse("83da7aac-e466-4422-9893-dc0b6d7abd3f");

		public static readonly Guid UseDistributedCache = Guid.Parse("EDD69E33-336E-4690-86A6-8C4AEA94785E");

		public static readonly Guid UseGroupIdForGroupDetection = Guid.Parse("163E769E-9EDA-4CB3-A094-6262D573ACDE");

		public static readonly Guid UseNewSPWrappersForSites = Guid.Parse("34BBF82B-2BF2-496C-AD39-58864E6804CF");

		public static readonly Guid UseSPResourcePathForUrls = Guid.Parse("b89d61fa-bfb9-4c7f-826e-48a54b0058e7");

		public static readonly Guid XAnchorMailboxKillSwitch = Guid.Parse("886F292D-629C-42DA-92E1-E26B3A42F3A2");

		public static readonly Guid SecurityCheckKillSwitch = Guid.Parse("E355A18A-8B55-4C26-AE92-9C9FF069C30F");

		public static readonly Guid IndividualItemPerfTuningKillSwitch = Guid.Parse("0ABDAD6F-39F8-4119-9E8B-7D18C94925DC");

		public static readonly Guid AuthZChecksKillSwitch = Guid.Parse("465A7716-40C6-45DE-B66A-8760D34005FA");
	}

	public static class ListTemplateNames
	{
		public const string CatalogPostfix = "Catalog";

		public const string DocumentLibrary = "documentLibrary";

		public const string GenericList = "genericList";
	}

	public static class OperationStatus
	{
		internal const string Cancelled = "cancelled";

		internal const string Completed = "completed";

		internal const string Failed = "failed";

		internal const string InProgress = "inProgress";

		internal const string NotStarted = "notStarted";
	}

	public static class PackageTypes
	{
		internal const string OneNote = "oneNote";
	}

	public static class PropertyNames
	{
		public const string Compliance = "compliance";

		public const string Fields = "fields";

		public const string MediaService = "mediaService";

		public const string MetaInfo = "metaInfo";

		public const string SharePointIds = "sharepointIds";
	}

	public static class QueryParameters
	{
		public const string Context = "c";

		public const string TargetResourceLocation = "trl";

		public const string Version = "v";

		public const string EarliestDeltaToken = "earliest";

		public const string LatestDeltaToken = "latest";
	}

	public static class RegexOptions
	{
		public const System.Text.RegularExpressions.RegexOptions CaseInsensitive = System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant;

		public const System.Text.RegularExpressions.RegexOptions CaseSensitive = System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.CultureInvariant;
	}

	public static class UrlSegments
	{
		public const string Api = "_api";

		public const string Drives = "drives";

		public const string Items = "items";

		public const string Streams = "streams";
	}

	public static class UrlTemplates
	{
		public static class Segments
		{
			public static string Operations = "{0}/operations/{1}";
		}

		public static string Drives = "{0}/_api/v2.1/drives/{1}";
	}

	public const uint DefaultRowLimit = 200u;

	public const uint DefaultSharePointMaxRowLimit = 5000u;

	public const int DefaultThrottlePeriod = 120;

	public static readonly Guid DefaultDocumentLibraryListId = new Guid("584E6DB9-C873-441C-8399-41E824826EF4");

	public static readonly Guid MySiteDefaultListId = new Guid("5DF9C7E9-E584-40F6-BC8E-8FF302A97D8B");

	public static string DocumentLibraryRestoreTypeString = "DocumentLibraryRestore";

	public static string RestoreToParameterKey = "restoreTo";

	public static readonly Guid RootFolderId = new Guid("EA8CC6BE-FFDB-43D7-976F-BC7DA445C639");

	public static readonly Guid RootSiteId = new Guid("6C757FEC-1ECB-469E-B710-D148AD16F4DD");

	public static readonly Guid RootWebId = new Guid("C0DB7F82-B16F-4FE5-9885-7E434B11E5B8");

	public static readonly ISet<string> SystemDocumentLibraryWebRelativePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"_catalogs/appfiles", "_catalogs/lt", "_catalogs/masterpage", "_catalogs/solutions", "_catalogs/theme", "_catalogs/wp", "_catalogs/wfpub", "FormServerTemplates", "IWConvertedForms", "SiteAssets",
		"SitePages", "Style Library"
	};

	public static readonly string RestoreResourceTemplate = "{0}/_api/v2.1/drives/{1}/operations/{2}";

	public static readonly ISet<string> SystemGenericListNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "TaxonomyHiddenList" };

	public static string DeltaRootFolderName = "rootfolder";
}
