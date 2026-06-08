using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SuggestionsReturnObject
{
	private List<SuggestionGroupReturnObject> groups;

	public List<SuggestionGroupReturnObject> Groups => groups;

	public void ApplyGroups(List<SuggestionGroupReturnObject> value)
	{
		groups = value;
	}
}
