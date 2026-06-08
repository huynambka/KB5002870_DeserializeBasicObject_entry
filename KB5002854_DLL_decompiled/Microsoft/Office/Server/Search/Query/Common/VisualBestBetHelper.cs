using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Common;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class VisualBestBetHelper
{
	public int Id { get; set; }

	public string Uri { get; set; }

	public string Teaser { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public string TeaserContentType { get; set; }

	public string KeywordTerm { get; set; }
}
