using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HtmlMenuItemCollection : CollectionBase
{
	public int Add(HtmlMenuItem objItem)
	{
		return base.List.Add(objItem);
	}

	public bool Contains(HtmlMenuItem objItem)
	{
		return base.List.Contains(objItem);
	}

	public int IndexOf(HtmlMenuItem objItem)
	{
		return base.List.IndexOf(objItem);
	}

	public void Insert(int index, HtmlMenuItem objItem)
	{
		base.List.Insert(index, objItem);
	}

	public void Remove(HtmlMenuItem objItem)
	{
		base.List.Remove(objItem);
	}
}
