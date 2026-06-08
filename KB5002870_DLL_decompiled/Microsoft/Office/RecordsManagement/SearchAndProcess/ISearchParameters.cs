using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchParameters
{
	string KeywordQuery { get; set; }

	string Scope { get; set; }

	string ContextualScopeUrl { get; set; }

	bool TrimDuplicates { get; set; }

	bool EnableStemming { get; set; }

	bool NoiseIgnored { get; set; }
}
