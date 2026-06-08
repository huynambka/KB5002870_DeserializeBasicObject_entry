using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DD9 RID: 11737
	internal class DateTimePropertyRow : PropertySheetRow
	{
		// Token: 0x0601C78D RID: 116621 RVA: 0x009BA5C4 File Offset: 0x009B87C4
		public DateTimePropertyRow(SPEditorPartDateTimeProperty psp)
			: base(psp)
		{
			this.m_SPEditorPartDateTimeProperty = psp;
		}

		// Token: 0x0601C78E RID: 116622 RVA: 0x009BA5D4 File Offset: 0x009B87D4
		protected override WebControl CreateEditor()
		{
			this.m_Editor = base.CreateTextBoxEditor();
			return this.m_Editor;
		}

		// Token: 0x0601C78F RID: 116623 RVA: 0x009BA5E8 File Offset: 0x009B87E8
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			SPEditorPartPropertyApplyChangesEventArgs e;
			try
			{
				e = new SPEditorPartDateTimePropertyApplyChangesEventArgs(DateTime.Parse(this.m_Editor.Text));
			}
			catch (FormatException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyDateTimeFormatException"));
			}
			return e;
		}

		// Token: 0x0601C790 RID: 116624 RVA: 0x009BA630 File Offset: 0x009B8830
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			DateTime dateTime = (DateTime)SPEditorPartPropertySyncChangesEventArgs.Value;
			this.m_Editor.Text = dateTime.ToString("G");
		}

		// Token: 0x04017ACC RID: 96972
		private SPEditorPartDateTimeProperty m_SPEditorPartDateTimeProperty;

		// Token: 0x04017ACD RID: 96973
		private TextBox m_Editor;
	}
}
