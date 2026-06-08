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
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SubMenuTemplate : Control, IPreRenderOverride
{
	private string text = string.Empty;

	private string description = string.Empty;

	private string imageUrl = string.Empty;

	[Category("Appearance")]
	[DefaultValue("")]
	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string ImageUrl
	{
		get
		{
			return imageUrl;
		}
		set
		{
			imageUrl = value;
		}
	}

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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<ie:menuitem id=\"");
		output.Write(HttpUtility.HtmlEncode(ClientID));
		output.Write("\" type=\"submenu\" text=\"");
		output.Write(HttpUtility.HtmlEncode(Text));
		output.Write('"');
		if (!string.IsNullOrEmpty(Description))
		{
			output.Write(" description=\"");
			output.Write(HttpUtility.HtmlEncode(Description));
			output.Write('"');
		}
		if (!string.IsNullOrEmpty(ImageUrl))
		{
			output.Write(" iconSrc=\"");
			output.Write(HttpUtility.HtmlEncode(ImageUrl));
			output.Write('"');
		}
		if (Page.IsCallback)
		{
			output.Write(" callbackitem=\"true\"");
		}
		output.Write('>');
		output.Write("<ie:menuitem id=\"");
		output.Write(HttpUtility.HtmlEncode(ClientID + "_Label"));
		output.Write("\" type=\"label\"");
		output.Write(" menuGroupId=\"");
		output.Write(MenuGroupId);
		output.Write("\"></ie:menuitem>");
		RenderChildren(output);
		output.Write("</ie:menuitem>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void OnPreRenderOverride(EventArgs arguments)
	{
		OnPreRender(arguments);
	}
}
