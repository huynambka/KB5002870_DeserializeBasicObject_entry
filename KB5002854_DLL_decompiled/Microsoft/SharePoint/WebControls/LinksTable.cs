using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class LinksTable : UserControl
{
	private ITemplate _Template_Links;

	protected Control RptControls;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Links
	{
		get
		{
			return _Template_Links;
		}
		set
		{
			_Template_Links = value;
		}
	}

	public Control Links => RptControls;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Links != null)
		{
			Template_Links.InstantiateIn(RptControls);
		}
	}
}
