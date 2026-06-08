using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002315 RID: 8981
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPJewel : WebControl
	{
		// Token: 0x060160A6 RID: 90278 RVA: 0x0086CBFA File Offset: 0x0086ADFA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(SPJewel)] = this;
		}

		// Token: 0x060160A7 RID: 90279 RVA: 0x0086CC20 File Offset: 0x0086AE20
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Visible)
			{
				return;
			}
			ScriptLink.RegisterScriptAfterUI(this, this.Page, "CUI.js", false, true);
			string text = "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n    function _jewelInitFunc()\r\n    {{\r\n        var options = new CUI.JewelBuildOptions();\r\n        g_builder = new CUI.JewelBuilder('{0}', '{1}', '{2}', options, document.getElementById('{3}'), SP.Ribbon.PageManager.get_instance());                           \r\n        g_builder.buildJewel('{4}');\r\n    }}\r\n    ExecuteOrDelayUntilScriptLoaded(_jewelInitFunc, \"sp.ribbon.js\");\r\n//]]>\r\n</script>";
			text = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.DataUrl),
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.DataVersion.ToString(CultureInfo.InvariantCulture)),
				SPContext.Current.Web.Language,
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.GetJewelId()),
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.XmlNodeId)
			});
			ScriptManager.RegisterStartupScript(this, typeof(SPJewel), "Initialize", text, false);
		}

		// Token: 0x060160A8 RID: 90280 RVA: 0x0086CCE0 File Offset: 0x0086AEE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			string text = "\r\n<div id='{0}'></div>";
			writer.Write(string.Format(CultureInfo.InvariantCulture, text, new object[] { SPHttpUtility.HtmlEncode(this.GetJewelId()) }));
		}

		// Token: 0x060160A9 RID: 90281 RVA: 0x0086CD1A File Offset: 0x0086AF1A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPJewel GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPJewel)] as SPJewel;
		}

		// Token: 0x060160AA RID: 90282 RVA: 0x0086CD3B File Offset: 0x0086AF3B
		private string GetJewelId()
		{
			if (string.IsNullOrEmpty(this.PlaceholderElementId))
			{
				return this.ClientID;
			}
			return this.PlaceholderElementId;
		}

		// Token: 0x17006927 RID: 26919
		// (get) Token: 0x060160AB RID: 90283 RVA: 0x0086CD57 File Offset: 0x0086AF57
		// (set) Token: 0x060160AC RID: 90284 RVA: 0x0086CD5F File Offset: 0x0086AF5F
		public string DataUrl
		{
			get
			{
				return this.m_dataUrl;
			}
			set
			{
				this.m_dataUrl = value;
			}
		}

		// Token: 0x17006928 RID: 26920
		// (get) Token: 0x060160AD RID: 90285 RVA: 0x0086CD68 File Offset: 0x0086AF68
		// (set) Token: 0x060160AE RID: 90286 RVA: 0x0086CD70 File Offset: 0x0086AF70
		public int DataVersion
		{
			get
			{
				return this.m_dataVersion;
			}
			set
			{
				this.m_dataVersion = value;
			}
		}

		// Token: 0x17006929 RID: 26921
		// (get) Token: 0x060160AF RID: 90287 RVA: 0x0086CD79 File Offset: 0x0086AF79
		// (set) Token: 0x060160B0 RID: 90288 RVA: 0x0086CD81 File Offset: 0x0086AF81
		public string XmlNodeId
		{
			get
			{
				return this.m_xmlNodeId;
			}
			set
			{
				this.m_xmlNodeId = value;
			}
		}

		// Token: 0x1700692A RID: 26922
		// (get) Token: 0x060160B1 RID: 90289 RVA: 0x0086CD8A File Offset: 0x0086AF8A
		// (set) Token: 0x060160B2 RID: 90290 RVA: 0x0086CD92 File Offset: 0x0086AF92
		public string PlaceholderElementId
		{
			get
			{
				return this.m_placeholderElementId;
			}
			set
			{
				this.m_placeholderElementId = value;
			}
		}

		// Token: 0x0400E205 RID: 57861
		private string m_dataUrl = "";

		// Token: 0x0400E206 RID: 57862
		private int m_dataVersion = SPUtility.GetHashCodeForActiveFeatures(SPContext.Current.Web);

		// Token: 0x0400E207 RID: 57863
		private string m_xmlNodeId = "";

		// Token: 0x0400E208 RID: 57864
		private string m_placeholderElementId;
	}
}
