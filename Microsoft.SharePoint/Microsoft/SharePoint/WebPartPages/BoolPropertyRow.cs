using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D68 RID: 11624
	internal class BoolPropertyRow : PropertySheetRow
	{
		// Token: 0x0601C2E0 RID: 115424 RVA: 0x0099A69E File Offset: 0x0099889E
		public BoolPropertyRow(SPEditorPartBoolProperty psp)
			: base(psp)
		{
			this.m_SPEditorPartBoolProperty = psp;
			this.labelOnRight = true;
		}

		// Token: 0x0601C2E1 RID: 115425 RVA: 0x0099A6B5 File Offset: 0x009988B5
		protected override WebControl CreateEditor()
		{
			this.valueEdit = new CheckBox();
			return this.valueEdit;
		}

		// Token: 0x0601C2E2 RID: 115426 RVA: 0x0099A6C8 File Offset: 0x009988C8
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			return new SPEditorPartBoolPropertyApplyChangesEventArgs(this.valueEdit.Checked);
		}

		// Token: 0x0601C2E3 RID: 115427 RVA: 0x0099A6DA File Offset: 0x009988DA
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			this.valueEdit.Checked = (bool)SPEditorPartPropertySyncChangesEventArgs.Value;
		}

		// Token: 0x040177D8 RID: 96216
		private SPEditorPartBoolProperty m_SPEditorPartBoolProperty;

		// Token: 0x040177D9 RID: 96217
		private CheckBox valueEdit;
	}
}
