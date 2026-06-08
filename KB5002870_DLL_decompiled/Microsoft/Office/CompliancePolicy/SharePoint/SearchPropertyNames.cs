using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal static class SearchPropertyNames
{
	public const string Path = "Path";

	public const string DocId = "DocId";

	public const string ClassificationConfidence = "SensitiveMatchConfidence";

	public const string ClassificationCount = "SensitiveMatchCount";

	public const string ClassificationType = "ClassificationType";

	public const string ClassificationLastScan = "ClassificationLastScan";

	public const string ComplianceTag = "ComplianceTag";

	public const string ViewableByExternalUsers = "ViewableByExternalUsers";

	public const string SiteId = "SiteID";

	public const string SiteGroup = "SiteGroup";

	public const string UniqueId = "UniqueId";

	public const string WebId = "WebId";

	public const string ListId = "ListID";

	public const string ContentClass = "ContentClass";

	public const string LastModifiedTime = "LastModifiedTime";

	public const string ClassificationContext = "ClassificationContext";

	public static HashSet<string> DefaultProperties = new HashSet<string> { "Path", "DocId", "SiteID", "SiteGroup", "ViewableByExternalUsers", "UniqueId", "WebId", "ListID", "ContentClass", "ClassificationContext" };

	public static HashSet<string> BasicProperties = new HashSet<string> { "Path", "DocId", "SiteID", "UniqueId", "WebId", "ListID", "ContentClass" };
}
