using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRememberScroll : Panel
{
	private string m_scrollTop;

	private string m_scrollLeft;

	private string RestoreFunction => "_spRestoreDivScrollBars";

	private string OnScroll => "javascript:" + OnScrollFunction + "(this);return false;";

	private string OnScrollFunction => "_spOnScroll";

	public string ScrollTop
	{
		get
		{
			if (m_scrollTop == null || m_scrollTop.Length == 0)
			{
				return "0";
			}
			return m_scrollTop;
		}
		set
		{
			int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (num < 0)
			{
				throw new ArgumentException();
			}
			m_scrollTop = value;
		}
	}

	public string ScrollLeft
	{
		get
		{
			if (m_scrollLeft == null || m_scrollLeft.Length == 0)
			{
				return "0";
			}
			return m_scrollLeft;
		}
		set
		{
			int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (num < 0)
			{
				throw new ArgumentException();
			}
			m_scrollLeft = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		SPPageContentManager.RegisterHiddenField(Page, ClientID + "ScrollTop", "0");
		SPPageContentManager.RegisterHiddenField(Page, ClientID + "ScrollLeft", "0");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible)
		{
			m_scrollTop = HttpContext.Current.Request.Params[ClientID + "ScrollTop"];
			m_scrollLeft = HttpContext.Current.Request.Params[ClientID + "ScrollLeft"];
			RegisterOnScrollFunction();
			RegisterRestoreScrollFunction();
			RegisterRestoreCall();
			if (m_scrollTop != null && m_scrollTop.Length != 0 && m_scrollLeft != null)
			{
				_ = m_scrollLeft.Length;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.Attributes["onscroll"] = OnScroll;
		base.AddAttributesToRender(writer);
	}

	private void RegisterOnScrollFunction()
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SPRememberScroll), "divonscroll"))
		{
			StringBuilder stringBuilder = new StringBuilder(2000);
			stringBuilder.Append("function ");
			stringBuilder.Append(OnScrollFunction);
			stringBuilder.Append("(div){\n");
			stringBuilder.Append("var form = document.forms.");
			stringBuilder.Append(Page.Form.ClientID);
			stringBuilder.Append(";\n");
			stringBuilder.Append("var name = div.id;\n");
			stringBuilder.Append("var scrollTop = form[name + 'ScrollTop'];\n");
			stringBuilder.Append("var scrollLeft = form[name + 'ScrollLeft'];\n");
			stringBuilder.Append("scrollTop.value = div.scrollTop;\n");
			stringBuilder.Append("scrollLeft.value = div.scrollLeft;\n");
			stringBuilder.Append("}");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPRememberScroll), "divonscroll", stringBuilder.ToString());
		}
	}

	private void RegisterRestoreScrollFunction()
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SPRememberScroll), "divrestorescroll"))
		{
			StringBuilder stringBuilder = new StringBuilder(300);
			stringBuilder.Append("function ");
			stringBuilder.Append(RestoreFunction);
			stringBuilder.Append("(div, scrollTop, scrollLeft){\n");
			stringBuilder.Append("div.scrollTop = scrollTop;\n");
			stringBuilder.Append("div.scrollLeft = scrollLeft;\n");
			stringBuilder.Append("}\n");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPRememberScroll), "divrestorescroll", stringBuilder.ToString());
		}
	}

	private void RegisterRestoreCall()
	{
		string key = ID + "callrestorescroll";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SPRememberScroll), key))
		{
			StringBuilder stringBuilder = new StringBuilder(400);
			stringBuilder.Append("function ");
			stringBuilder.Append("_spRestoreScrollForDiv_");
			stringBuilder.Append(ID);
			stringBuilder.Append("(){\n");
			if (!Page.IsPostBack)
			{
				stringBuilder.Append("return;");
			}
			stringBuilder.Append("var div = document.getElementById(\"");
			stringBuilder.Append(ClientID);
			stringBuilder.Append("\");");
			stringBuilder.Append(RestoreFunction);
			stringBuilder.Append("(div,");
			stringBuilder.Append(SPEncode.ScriptEncode(ScrollTop));
			stringBuilder.Append(",");
			stringBuilder.Append(SPEncode.ScriptEncode(ScrollLeft));
			stringBuilder.Append(");}");
			stringBuilder.Append("\n_spBodyOnLoadFunctionNames.push(\"");
			stringBuilder.Append("_spRestoreScrollForDiv_");
			stringBuilder.Append(ID);
			stringBuilder.Append("\");");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPRememberScroll), key, stringBuilder.ToString());
		}
	}
}
