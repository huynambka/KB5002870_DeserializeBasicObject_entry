using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FormButton : SPLinkButton
{
	private string m_buttonID;

	private FormControlHelper m_helper;

	private SPWeb m_web;

	public virtual string ButtonID
	{
		get
		{
			return m_buttonID;
		}
		set
		{
			m_buttonID = value;
		}
	}

	public string Padding
	{
		get
		{
			if (ViewState["Padding"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Padding"] = value;
		}
	}

	public string RequiredQueryStringParametersToInclude
	{
		get
		{
			string text = (string)ViewState["RequiredQueryStringParametersToInclude"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["RequiredQueryStringParametersToInclude"] = value;
		}
	}

	public bool ToggleOn
	{
		get
		{
			object obj = ViewState["ToggleOn"];
			return obj != null && (bool)obj;
		}
		set
		{
			ViewState["ToggleOn"] = value;
		}
	}

	public override SPContext RenderContext
	{
		get
		{
			SPContext renderContext = base.RenderContext;
			if (renderContext == null)
			{
				return ItemContext;
			}
			return renderContext;
		}
		set
		{
			base.RenderContext = value;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(Context);
			}
			return m_web;
		}
	}

	public virtual SPControlMode ControlMode
	{
		get
		{
			return Helper.ControlMode;
		}
		set
		{
			Helper.ControlMode = value;
		}
	}

	public SPContext ItemContext
	{
		get
		{
			return Helper.ItemContext;
		}
		set
		{
			Helper.ItemContext = value;
		}
	}

	public Guid ListId
	{
		get
		{
			return Helper.ListId;
		}
		set
		{
			Helper.ListId = value;
		}
	}

	public int ItemId
	{
		get
		{
			return Helper.ItemId;
		}
		set
		{
			Helper.ItemId = value;
		}
	}

	public string RecurrenceID
	{
		get
		{
			return Helper.RecurrenceID;
		}
		set
		{
			Helper.RecurrenceID = value;
		}
	}

	private FormControlHelper Helper
	{
		get
		{
			if (m_helper == null)
			{
				m_helper = new FormControlHelper(this, Context);
			}
			return m_helper;
		}
	}

	public SPList List => ItemContext.List;

	public SPItem Item => ItemContext.Item;

	public SPListItem ListItem => ItemContext.ListItem;

	internal string ListIdForUrlKeyValue => ItemContext.ListIdForUrlKeyValue;

	public virtual string RedirectUrl
	{
		get
		{
			return ItemContext.FormContext.RedirectUrl;
		}
		set
		{
			ItemContext.FormContext.RedirectUrl = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!string.IsNullOrEmpty(RibbonCommand))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("if (typeof(_v_rg_spbutton) == 'undefined')\r\nvar _v_rg_spbutton = new Array(); \r\n_v_rg_spbutton['{0}'] = '{1}';", RibbonCommand, ClientID);
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPRibbonButton), ClientID, stringBuilder.ToString());
		}
	}

	private void RenderLinkBegin(HtmlTextWriter output, string encodedUrl, string extraAttribute)
	{
		output.Write("<a href=\"");
		output.Write(SPHttpUtility.HtmlEncode(encodedUrl));
		output.Write("\"");
		if (!string.IsNullOrEmpty(base.OnClientClick))
		{
			output.Write(" onclick=\"");
			output.Write(SPHttpUtility.HtmlEncode(base.OnClientClick));
			output.Write("\"");
		}
		if (!string.IsNullOrEmpty(AccessKey))
		{
			output.Write(" accesskey=\"");
			output.Write(SPHttpUtility.HtmlEncode(AccessKey));
			output.Write("\"");
		}
		if (TabIndex != 0)
		{
			output.Write(" tabindex=\"");
			output.Write(Convert.ToString(TabIndex, CultureInfo.InvariantCulture));
			output.Write("\"");
		}
		if (!string.IsNullOrEmpty(extraAttribute))
		{
			output.Write(" ");
			output.Write(extraAttribute);
		}
		output.Write(" class='ms-toolbar'");
		output.Write(">");
	}

	private void RenderLinkEnd(HtmlTextWriter output)
	{
		output.Write("</a>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!string.IsNullOrEmpty(ButtonID))
		{
			ID = ButtonID;
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (!base.ShouldRender)
		{
			return;
		}
		string[] array = RequiredQueryStringParametersToInclude.Split(';');
		foreach (string text in array)
		{
			if (text.Length > 0 && !SPRequestParameterUtility.HasParameter(Context.Request, text))
			{
				return;
			}
		}
		string text2 = GetEncodedNavigateUrl();
		if (!Enabled)
		{
			text2 = "javascript:void(0)";
		}
		output.Write("<table cellpadding='1' cellspacing='0'");
		if (ToggleOn)
		{
			output.Write(" class='ms-toolbar-togglebutton-on'");
		}
		output.Write("><tr>");
		if (!string.IsNullOrEmpty(base.ImageUrl))
		{
			output.Write("<td class='ms-toolbar' nowrap='nowrap'");
			if (!string.IsNullOrEmpty(Padding))
			{
				output.Write(" style=\"padding: ");
				output.Write(SPHttpUtility.HtmlEncode(Padding));
				output.Write("\"");
			}
			output.Write(">");
			string altText = (string.IsNullOrEmpty(ToolTip) ? base.Text : ToolTip);
			RenderImage(output, altText, "width='16' height='16'");
			output.Write("</td>");
		}
		output.Write("<td class='ms-toolbar' nowrap='nowrap'");
		if (!string.IsNullOrEmpty(Padding))
		{
			output.Write(" style=\"padding: ");
			output.Write(SPHttpUtility.HtmlEncode(Padding));
			output.Write("\"");
		}
		output.Write(">");
		output.Write("<a id=\"");
		output.Write(ClientID);
		output.Write("\" style=\"visibility:hidden;\" href=\"");
		output.Write(SPHttpUtility.HtmlEncode(text2));
		output.Write("\"");
		if (!string.IsNullOrEmpty(base.OnClientClick))
		{
			output.Write(" onclick=\"");
			output.Write(SPHttpUtility.HtmlEncode(base.OnClientClick));
			output.Write("\" ");
		}
		output.Write("></a>");
		string text3 = "id=\"" + ClientID + "_LinkText\"";
		if (!string.IsNullOrEmpty(ToolTip))
		{
			RenderLinkBegin(output, text2, text3 + " title=\"" + SPHttpUtility.HtmlEncode(ToolTip) + "\"");
		}
		else
		{
			RenderLinkBegin(output, text2, text3);
		}
		output.Write(SPHttpUtility.HtmlEncode(base.Text));
		RenderLinkEnd(output);
		output.Write("</td></tr></table>");
	}

	private string GetEncodedNavigateUrl()
	{
		_ = (EventHandler)base.Events[SPLinkButton.EventClick];
		if (string.IsNullOrEmpty(base.NavigateUrl))
		{
			return "javascript:" + Page.ClientScript.GetPostBackEventReference(this, string.Empty);
		}
		string requiredQueryStringParametersToInclude = RequiredQueryStringParametersToInclude;
		string queryStringParametersToInclude = base.QueryStringParametersToInclude;
		if (requiredQueryStringParametersToInclude.Length > 0 || queryStringParametersToInclude.Length > 0)
		{
			List<string> list = new List<string>();
			string[] array = requiredQueryStringParametersToInclude.Split(';');
			foreach (string text in array)
			{
				if (text.Length > 0 && !list.Contains(text))
				{
					list.Add(text);
				}
			}
			string[] array2 = queryStringParametersToInclude.Split(';');
			foreach (string text2 in array2)
			{
				if (text2.Length > 0 && !list.Contains(text2))
				{
					list.Add(text2);
				}
			}
			if (list.Count > 0)
			{
				return SPHttpUtility.HtmlEncode(SPUtilityInternal.AppendQueryParametersToUrl(base.NavigateUrl, list, Context.Request.QueryString));
			}
		}
		return base.NavigateUrl;
	}
}
