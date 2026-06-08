using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal class SPXmlHierarchicalDataSourceView : UpdateableHierarchicalView
{
	private SPXmlDataSource _owner;

	private string _viewPath;

	internal SPXmlHierarchicalDataSourceView(SPXmlDataSource owner, string viewPath)
	{
		_owner = owner;
		_viewPath = viewPath;
	}

	public override IHierarchicalEnumerable Select()
	{
		return HierarchicalViewHelper.SelectInternal(_owner.GetXmlDocument(), _viewPath, _owner.XPath);
	}

	public override void Insert(IOrderedDictionary ide, XmlNamespaceManager manager)
	{
		_owner.Insert(ide, manager);
		OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
	}

	public override void Update(IOrderedDictionary ide, XmlNamespaceManager manager)
	{
		_owner.Update(ide, manager);
		OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
	}

	public override void Delete(IOrderedDictionary ide, XmlNamespaceManager manager)
	{
		_owner.Delete(ide, manager);
		OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
	}
}
