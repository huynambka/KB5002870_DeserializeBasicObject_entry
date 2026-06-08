using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MatchesReturnObject
{
	private List<MatchReturnObject> matches;

	public List<MatchReturnObject> Matches => matches;

	public void ApplyMatches(List<MatchReturnObject> value)
	{
		matches = value;
	}
}
