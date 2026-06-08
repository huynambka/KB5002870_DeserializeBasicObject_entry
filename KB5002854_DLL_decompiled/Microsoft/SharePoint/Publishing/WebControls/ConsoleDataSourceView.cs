using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ConsoleDataSourceView : HierarchicalDataSourceView
{
	private ConsoleDataSource myOwner;

	private string myViewPath;

	internal ConsoleDataSourceView(ConsoleDataSource owner, string viewPath)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner", Resources.GetString("ErrorNeedNonNullConsoleDataSource"));
		}
		myOwner = owner;
		myViewPath = viewPath;
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		if (myOwner.RootNode != null)
		{
			return new ConsoleHierarchicalEnumerable(myOwner.RootNode.ChildConsoleNodes);
		}
		return new ConsoleHierarchicalEnumerable(null);
	}
}
