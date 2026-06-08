using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Text")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MenuSeparatorTemplate : Control, IPreRenderOverride
{
	[Category("Appearance")]
	[DefaultValue(int.MaxValue)]
	public int MenuGroupId
	{
		get
		{
			if (ViewState["MenuGroupId"] == null)
			{
				return int.MaxValue;
			}
			return (int)ViewState["MenuGroupId"];
		}
		set
		{
			ViewState["MenuGroupId"] = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(int.MaxValue)]
	public int Sequence
	{
		get
		{
			if (ViewState["Sequence"] == null)
			{
				return int.MaxValue;
			}
			return (int)ViewState["Sequence"];
		}
		set
		{
			ViewState["Sequence"] = value;
		}
	}

	public override ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return new ControlCollection(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<ie:menuitem id=\"");
		output.Write(HttpUtility.HtmlEncode(ClientID));
		output.Write("\" type=\"separator\"");
		if (Page.IsCallback)
		{
			output.Write(" callbackitem=\"true\"");
		}
		output.Write("></ie:menuitem>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void OnPreRenderOverride(EventArgs arguments)
	{
		OnPreRender(arguments);
	}
}
