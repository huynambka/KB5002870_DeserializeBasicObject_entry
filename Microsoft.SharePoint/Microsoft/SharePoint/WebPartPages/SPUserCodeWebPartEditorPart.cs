using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F3A RID: 12090
	internal class SPUserCodeWebPartEditorPart : EditorPart, INamingContainer
	{
		// Token: 0x0601D53D RID: 120125 RVA: 0x00A0D044 File Offset: 0x00A0B244
		internal SPUserCodeWebPartEditorPart(SPUserCodeWebPart spUserCodeWebPart)
		{
			this.m_userCodeWebPart = spUserCodeWebPart;
		}

		// Token: 0x0601D53E RID: 120126 RVA: 0x00A0D053 File Offset: 0x00A0B253
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool ApplyChanges()
		{
			this.m_userCodeWebPart.ToolPaneApplyChanges();
			return true;
		}

		// Token: 0x0601D53F RID: 120127 RVA: 0x00A0D061 File Offset: 0x00A0B261
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void SyncChanges()
		{
			this.m_userCodeWebPart.EditorPartSyncChangesCalled = true;
		}

		// Token: 0x0601D540 RID: 120128 RVA: 0x00A0D06F File Offset: 0x00A0B26F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
		}

		// Token: 0x0601D541 RID: 120129 RVA: 0x00A0D071 File Offset: 0x00A0B271
		internal SPEditorChromeEditorPartSettings[] GetUserCodeEditorPartsSettings()
		{
			return this.m_userCodeWebPart.EditorPartsSettings;
		}

		// Token: 0x0601D542 RID: 120130 RVA: 0x00A0D07E File Offset: 0x00A0B27E
		internal SPEditorChromeEditorPartSettings GetUserCodeCustomPropertyGrid()
		{
			return this.m_userCodeWebPart.CustomPropertyEditorPartsSettings;
		}

		// Token: 0x0401892B RID: 100651
		private SPUserCodeWebPart m_userCodeWebPart;
	}
}
