using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D73 RID: 11635
	internal class CharPropertyRow : PropertySheetRow
	{
		// Token: 0x0601C32C RID: 115500 RVA: 0x0099B18A File Offset: 0x0099938A
		public CharPropertyRow(SPEditorPartCharProperty psp)
			: base(psp)
		{
			this.m_SPEditorPartCharProperty = psp;
			base.PreRender += this.CharPropertyRowPreRender;
		}

		// Token: 0x0601C32D RID: 115501 RVA: 0x0099B1AC File Offset: 0x009993AC
		private void CharPropertyRowPreRender(object sender, EventArgs eventArgs)
		{
			this.m_Editor.MaxLength = 1;
		}

		// Token: 0x0601C32E RID: 115502 RVA: 0x0099B1BA File Offset: 0x009993BA
		protected override WebControl CreateEditor()
		{
			this.m_Editor = base.CreateTextBoxEditor();
			return this.m_Editor;
		}

		// Token: 0x0601C32F RID: 115503 RVA: 0x0099B1D0 File Offset: 0x009993D0
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			char c;
			if (this.m_Editor.Text.Length > 0)
			{
				c = this.m_Editor.Text[0];
			}
			else
			{
				c = '\0';
			}
			return new SPEditorPartCharPropertyApplyChangesEventArgs(c);
		}

		// Token: 0x0601C330 RID: 115504 RVA: 0x0099B20C File Offset: 0x0099940C
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			object value = SPEditorPartPropertySyncChangesEventArgs.Value;
			if (value != null)
			{
				this.m_Editor.Text = value.ToString();
				return;
			}
			this.m_Editor.Text = "";
		}

		// Token: 0x04017800 RID: 96256
		private SPEditorPartCharProperty m_SPEditorPartCharProperty;

		// Token: 0x04017801 RID: 96257
		private TextBox m_Editor;
	}
}
