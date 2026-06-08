using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPJewel : WebControl
{
	private string m_dataUrl = "";

	private int m_dataVersion = SPUtility.GetHashCodeForActiveFeatures(SPContext.Current.Web);

	private string m_xmlNodeId = "";

	private string m_placeholderElementId;

	public string DataUrl
	{
		get
		{
			return m_dataUrl;
		}
		set
		{
			m_dataUrl = value;
		}
	}

	public int DataVersion
	{
		get
		{
			return m_dataVersion;
		}
		set
		{
			m_dataVersion = value;
		}
	}

	public string XmlNodeId
	{
		get
		{
			return m_xmlNodeId;
		}
		set
		{
			m_xmlNodeId = value;
		}
	}

	public string PlaceholderElementId
	{
		get
		{
			return m_placeholderElementId;
		}
		set
		{
			m_placeholderElementId = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Items[typeof(SPJewel)] = this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Visible)
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "CUI.js", localizable: false, defer: true);
			string format = "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n    function _jewelInitFunc()\r\n    {{\r\n        var options = new CUI.JewelBuildOptions();\r\n        g_builder = new CUI.JewelBuilder('{0}', '{1}', '{2}', options, document.getElementById('{3}'), SP.Ribbon.PageManager.get_instance());                           \r\n        g_builder.buildJewel('{4}');\r\n    }}\r\n    ExecuteOrDelayUntilScriptLoaded(_jewelInitFunc, \"sp.ribbon.js\");\r\n//]]>\r\n</script>";
			format = string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(DataUrl), SPHttpUtility.EcmaScriptStringLiteralEncode(DataVersion.ToString(CultureInfo.InvariantCulture)), SPContext.Current.Web.Language, SPHttpUtility.EcmaScriptStringLiteralEncode(GetJewelId()), SPHttpUtility.EcmaScriptStringLiteralEncode(XmlNodeId));
			ScriptManager.RegisterStartupScript(this, typeof(SPJewel), "Initialize", format, addScriptTags: false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string format = "\r\n<div id='{0}'></div>";
		writer.Write(string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPHttpUtility.HtmlEncode(GetJewelId()) }));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SPJewel GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPJewel)] as SPJewel;
	}

	private string GetJewelId()
	{
		if (string.IsNullOrEmpty(PlaceholderElementId))
		{
			return ClientID;
		}
		return PlaceholderElementId;
	}
}
