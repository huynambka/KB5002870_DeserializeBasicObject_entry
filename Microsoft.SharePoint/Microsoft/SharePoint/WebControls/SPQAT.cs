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
	// Token: 0x02002314 RID: 8980
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPQAT : WebControl
	{
		// Token: 0x06016098 RID: 90264 RVA: 0x0086CA26 File Offset: 0x0086AC26
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(SPQAT)] = this;
		}

		// Token: 0x06016099 RID: 90265 RVA: 0x0086CA4C File Offset: 0x0086AC4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Visible)
			{
				return;
			}
			ScriptLink.RegisterScriptAfterUI(this, this.Page, "CUI.js", false, true);
			string text = "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n    function _qatInitFunc()\r\n    {{\r\n        var options = new CUI.QATBuildOptions();\r\n        g_builder = new CUI.QATBuilder('{0}', '{1}', '{2}', options, document.getElementById('{3}'), SP.Ribbon.PageManager.get_instance());                           \r\n        g_builder.buildQAT('{4}');\r\n    }}\r\n    ExecuteOrDelayUntilScriptLoaded(_qatInitFunc, \"sp.ribbon.js\");\r\n//]]>\r\n</script>";
			text = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.DataUrl),
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.DataVersion.ToString(CultureInfo.InvariantCulture)),
				SPContext.Current.Web.Language,
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.GetQATId()),
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.XmlNodeId)
			});
			ScriptManager.RegisterStartupScript(this, typeof(SPQAT), "Initialize", text, false);
		}

		// Token: 0x0601609A RID: 90266 RVA: 0x0086CB0C File Offset: 0x0086AD0C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			string text = "\r\n<div id='{0}'></div>";
			writer.Write(string.Format(CultureInfo.InvariantCulture, text, new object[] { SPHttpUtility.HtmlEncode(this.GetQATId()) }));
		}

		// Token: 0x0601609B RID: 90267 RVA: 0x0086CB46 File Offset: 0x0086AD46
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPQAT GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPQAT)] as SPQAT;
		}

		// Token: 0x0601609C RID: 90268 RVA: 0x0086CB67 File Offset: 0x0086AD67
		private string GetQATId()
		{
			if (string.IsNullOrEmpty(this.PlaceholderElementId))
			{
				return this.ClientID;
			}
			return this.PlaceholderElementId;
		}

		// Token: 0x17006923 RID: 26915
		// (get) Token: 0x0601609D RID: 90269 RVA: 0x0086CB83 File Offset: 0x0086AD83
		// (set) Token: 0x0601609E RID: 90270 RVA: 0x0086CB8B File Offset: 0x0086AD8B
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

		// Token: 0x17006924 RID: 26916
		// (get) Token: 0x0601609F RID: 90271 RVA: 0x0086CB94 File Offset: 0x0086AD94
		// (set) Token: 0x060160A0 RID: 90272 RVA: 0x0086CB9C File Offset: 0x0086AD9C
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

		// Token: 0x17006925 RID: 26917
		// (get) Token: 0x060160A1 RID: 90273 RVA: 0x0086CBA5 File Offset: 0x0086ADA5
		// (set) Token: 0x060160A2 RID: 90274 RVA: 0x0086CBAD File Offset: 0x0086ADAD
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

		// Token: 0x17006926 RID: 26918
		// (get) Token: 0x060160A3 RID: 90275 RVA: 0x0086CBB6 File Offset: 0x0086ADB6
		// (set) Token: 0x060160A4 RID: 90276 RVA: 0x0086CBBE File Offset: 0x0086ADBE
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

		// Token: 0x0400E201 RID: 57857
		private string m_dataUrl = "";

		// Token: 0x0400E202 RID: 57858
		private int m_dataVersion = SPUtility.GetHashCodeForActiveFeatures(SPContext.Current.Web);

		// Token: 0x0400E203 RID: 57859
		private string m_xmlNodeId = "";

		// Token: 0x0400E204 RID: 57860
		private string m_placeholderElementId;
	}
}
