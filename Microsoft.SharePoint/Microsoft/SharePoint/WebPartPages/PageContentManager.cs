using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D1F RID: 11551
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PageContentManager
	{
		// Token: 0x0601BF4A RID: 114506 RVA: 0x0097F40F File Offset: 0x0097D60F
		internal PageContentManager(BaseXsltDataWebPart baseXsltDataWebPart)
		{
			this._baseXsltDataWebPart = baseXsltDataWebPart;
			this._script = new StringBuilder();
		}

		// Token: 0x0601BF4B RID: 114507 RVA: 0x0097F429 File Offset: 0x0097D629
		internal void Flush(string Id)
		{
			SPPageContentManager.RegisterStartupScript(this._baseXsltDataWebPart.Page, typeof(BaseXsltDataWebPart), Id, this._script.ToString());
			this._script = new StringBuilder();
		}

		// Token: 0x0601BF4C RID: 114508 RVA: 0x0097F45C File Offset: 0x0097D65C
		public void RegisterScriptLink(string script)
		{
			ScriptManager.RegisterClientScriptInclude(this._baseXsltDataWebPart, typeof(BaseXsltDataWebPart), this.GetUniqueKey(), script);
		}

		// Token: 0x0601BF4D RID: 114509 RVA: 0x0097F47A File Offset: 0x0097D67A
		public void RegisterLayoutsScriptLink(string script)
		{
			this.RegisterScriptLink(SPUtility.MakeBrowserCacheSafeLayoutsUrl(script, SPUtility.SideBySideToken, false));
		}

		// Token: 0x0601BF4E RID: 114510 RVA: 0x0097F48E File Offset: 0x0097D68E
		public void RegisterStyleSheetLink(string styleSheetName)
		{
			CssRegistration.Register(styleSheetName);
		}

		// Token: 0x0601BF4F RID: 114511 RVA: 0x0097F498 File Offset: 0x0097D698
		private string GetUniqueKey()
		{
			return typeof(BaseXsltDataWebPart).Name + "scriptLink" + this.counter++;
		}

		// Token: 0x0601BF50 RID: 114512 RVA: 0x0097F4D4 File Offset: 0x0097D6D4
		public void RegisterScriptBlock(string key, string javaScriptBlock)
		{
			this._script.Append(javaScriptBlock);
		}

		// Token: 0x040175E8 RID: 95720
		private BaseXsltDataWebPart _baseXsltDataWebPart;

		// Token: 0x040175E9 RID: 95721
		private StringBuilder _script;

		// Token: 0x040175EA RID: 95722
		private int counter;
	}
}
