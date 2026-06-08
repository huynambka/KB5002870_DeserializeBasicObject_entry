using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ActionBar : UserControl
{
	protected Control LinkControls;

	protected Control LinkControlsV4;

	protected Label HeaderLabel;

	private ITemplate template_Links;

	public string HeaderText
	{
		get
		{
			object obj = ViewState["HeaderText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["HeaderText"] = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Links
	{
		get
		{
			return template_Links;
		}
		set
		{
			template_Links = value;
		}
	}

	public Control Links
	{
		get
		{
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion < 4)
			{
				return LinkControls;
			}
			return LinkControlsV4;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Links != null)
		{
			Links.Controls.Clear();
			Template_Links.InstantiateIn(Links);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (HeaderLabel != null)
		{
			HeaderLabel.Text = SPHttpUtility.HtmlEncode(HeaderText);
		}
	}
}
