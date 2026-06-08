using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ViewSelectorMenuPage : LayoutsPageBase
{
	protected ViewSelectorMenu idVSMenu;

	protected DelegateControl ViewSelectorMenuDelegateControl;

	private bool m_firstitem = true;

	private SPList m_list;

	protected ViewSelectorMenu VSMenu
	{
		get
		{
			if (idVSMenu != null)
			{
				return idVSMenu;
			}
			if (ViewSelectorMenuDelegateControl != null && ((Control)(object)ViewSelectorMenuDelegateControl).Controls.Count == 1)
			{
				Control control = ((Control)(object)ViewSelectorMenuDelegateControl).Controls[0];
				return (ViewSelectorMenu)(object)((control is ViewSelectorMenu) ? control : null);
			}
			return null;
		}
	}

	private SPList List
	{
		get
		{
			if (m_list == null)
			{
				string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(((Control)(object)this).Context.Request, "List");
				Guid guid = new Guid(valueCheckType);
				m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListById(guid, true);
				if (m_list != null)
				{
					m_list.FullBlownView = true;
				}
			}
			return m_list;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(LayoutsPageBase.DefaultLayoutsRights & -131073);

	protected override bool RequireDefaultLayoutsRights => false;

	protected override void Render(HtmlTextWriter output)
	{
		MenuTemplate menuTemplateControl = ((ToolBarMenuButton)VSMenu).MenuTemplateControl;
		output.Write("{MenuItems:[");
		RenderMenuControl((Control)(object)menuTemplateControl, output);
		output.Write("]}");
	}

	protected override void OnInitComplete(EventArgs e)
	{
		((Page)this).OnInitComplete(e);
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "List")))
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)List;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		((Control)(object)this).Context.Response.ContentType = "application/json";
	}

	protected override void OnInit(EventArgs e)
	{
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null && !current.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase) && SPUtility.ContextCompatibilityLevel >= 15)
		{
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentCulture, "JsonOnGetNotAllowed", new object[0]));
		}
		((Control)(object)this).Context.Response.Cache.SetExpires(((Control)(object)this).Context.Timestamp.AddDays(-15.0));
		((Control)(object)this).Context.Response.Cache.SetMaxAge(TimeSpan.Zero);
	}

	private void RenderMenuControl(Control c, TextWriter output)
	{
		foreach (Control control in c.Controls)
		{
			if (control.Visible)
			{
				RenderMenuItem(control, output);
			}
		}
	}

	private void RenderMenuItem(Control c, TextWriter output)
	{
		if (c.Visible)
		{
			if (c is MenuItemTemplate)
			{
				RenderMenuItemTemplate(c, output);
			}
			else if (c is SubMenuTemplate)
			{
				RenderSubMenuTemplate(c, output);
			}
			else if (c is MenuSeparatorTemplate)
			{
				RenderMenuSeparatorTemplate(c, output);
			}
		}
	}

	private void RenderMenuItemTemplate(Control c, TextWriter output)
	{
		MenuItemTemplate val = (MenuItemTemplate)(object)((c is MenuItemTemplate) ? c : null);
		if (val != null)
		{
			if (!m_firstitem)
			{
				output.Write(",");
			}
			output.Write(string.Format("{{Text:\"{0}\", \r\nActionScriptText: \"{1}\",\r\nNavigateUrl:\"{2}\",\r\nImageSourceUrl:\"{3}\",\r\nDescription:\"{4}\",\r\nId:\"{5}\",\r\nSequence:{6},\r\nItemType:\"{7}\",\r\nGroupId:{8}}}", SPHttpUtility.EcmaScriptStringLiteralEncode(val.Text), SPHttpUtility.EcmaScriptStringLiteralEncode(val.ClientOnClickScript), SPHttpUtility.EcmaScriptStringLiteralEncode(val.ClientOnClickNavigateUrl), SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(val.ImageUrl, false)), SPHttpUtility.EcmaScriptStringLiteralEncode(val.Description), SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)val).ID), val.Sequence, "MenuItem", val.MenuGroupId));
			m_firstitem = false;
		}
	}

	private void RenderSubMenuTemplate(Control c, TextWriter output)
	{
		SubMenuTemplate val = (SubMenuTemplate)(object)((c is SubMenuTemplate) ? c : null);
		if (val != null)
		{
			if (!m_firstitem)
			{
				output.Write(",");
			}
			output.Write(string.Format("{{Text:\"{0}\", \r\nActionScriptText: \"{1}\", \r\nNavigateUrl:\"{2}\",\r\nImageSourceUrl:\"{3}\",\r\nDescription:\"{4}\",\r\nId:\"{5}\",\r\nSequence:{6},\r\nItemType:\"{7}\",\r\nGroupId:{8}}}", SPHttpUtility.EcmaScriptStringLiteralEncode(val.Text), string.Empty, string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(val.ImageUrl, false)), SPHttpUtility.EcmaScriptStringLiteralEncode(val.Description), SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)val).ID), val.Sequence, "SubMenu", 0));
			m_firstitem = false;
			RenderMenuControl(c, output);
			output.Write(",{Text:\"\", \r\nActionScriptText: \"\", \r\nNavigateUrl:\"\",\r\nImageSourceUrl:\"\",\r\nDescription:\"\",\r\nId:\"\",\r\nSequence:0,\r\nItemType:\"SubMenuEnd\",\r\nGroupId:0}");
		}
	}

	private void RenderMenuSeparatorTemplate(Control c, TextWriter output)
	{
		MenuSeparatorTemplate val = (MenuSeparatorTemplate)(object)((c is MenuSeparatorTemplate) ? c : null);
		if (val != null)
		{
			if (!m_firstitem)
			{
				output.Write(",");
			}
			output.Write($"{{Text:\"\", \r\nActionScriptText: \"\", \r\nNavigateUrl:\"\",\r\nImageSourceUrl:\"\",\r\nDescription:\"\",\r\nId:\"{SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)val).ID)}\",\r\nSequence:0,\r\nItemType:\"MenuSeparator\",\r\nGroupId:0}}");
			m_firstitem = false;
		}
	}
}
