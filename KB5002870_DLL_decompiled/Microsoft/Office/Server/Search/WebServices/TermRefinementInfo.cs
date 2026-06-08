using System.Security.Permissions;
using Microsoft.Office.Server.Search.RefinementUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class TermRefinementInfo
{
	public RefinementConfiguration RefinementConfiguration { get; set; }

	public InheritanceMode InheritanceMode { get; set; }

	public TermInfo ConfigurationSource { get; set; }
}
