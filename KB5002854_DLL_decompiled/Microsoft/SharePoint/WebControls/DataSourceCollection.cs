using System.Collections;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DataSourceCollection : CollectionBase
{
	public IDataSource this[int index] => (IDataSource)base.List[index];

	public int Add(IDataSource item)
	{
		return base.List.Add(item);
	}
}
