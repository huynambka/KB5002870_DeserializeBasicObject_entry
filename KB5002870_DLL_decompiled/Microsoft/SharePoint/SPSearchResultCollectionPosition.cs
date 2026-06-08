using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPSearchResultCollectionPosition
{
	private string m_strPagingArgs;

	public SPSearchResultCollectionPosition(string PagingPosition)
	{
		m_strPagingArgs = PagingPosition;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return m_strPagingArgs;
	}
}
