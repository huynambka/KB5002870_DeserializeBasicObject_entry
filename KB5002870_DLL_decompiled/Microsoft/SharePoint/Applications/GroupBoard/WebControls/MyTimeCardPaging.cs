using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MyTimeCardPaging : WebControl
{
	private ITemplate m_itemTemplate;

	[TemplateContainer(typeof(MyTimeCardPagingContainer))]
	public ITemplate Template
	{
		get
		{
			return m_itemTemplate;
		}
		set
		{
			m_itemTemplate = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		EnsureChildControls();
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		ITemplate template = Template;
		MyTimeCardPagingContainer myTimeCardPagingContainer = new MyTimeCardPagingContainer(SPAlternateUrl.ContextUri.AbsolutePath, new TimeCardContext(SPAlternateUrl.ContextUri.AbsolutePath, HttpContext.Current.Request.QueryString));
		Controls.Add(myTimeCardPagingContainer);
		template.InstantiateIn(myTimeCardPagingContainer);
	}
}
