using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DE6 RID: 11750
	internal class EnumPropertyRow : PropertySheetRow
	{
		// Token: 0x0601C7A2 RID: 116642 RVA: 0x009BAD2C File Offset: 0x009B8F2C
		public EnumPropertyRow(SPEditorPartChoiceProperty psp)
			: this(psp, false)
		{
		}

		// Token: 0x0601C7A3 RID: 116643 RVA: 0x009BAD36 File Offset: 0x009B8F36
		internal EnumPropertyRow(SPEditorPartChoiceProperty psp, bool showAsRadioButtonList)
			: base(psp)
		{
			this._property = psp;
			this.m_showAsRadioButtonList = showAsRadioButtonList;
		}

		// Token: 0x0601C7A4 RID: 116644 RVA: 0x009BAD50 File Offset: 0x009B8F50
		protected override WebControl CreateEditor()
		{
			if (this.m_showAsRadioButtonList)
			{
				this.valueEdit = new RadioButtonList();
			}
			else
			{
				this.valueEdit = new DropDownList();
				this.valueEdit.CssClass = "UserSelect";
			}
			if (this._property.SPEditorPartChoicePropertyItems != null)
			{
				foreach (SPEditorPartChoicePropertyItem speditorPartChoicePropertyItem in this._property.SPEditorPartChoicePropertyItems)
				{
					ListItem listItem = new ListItem(speditorPartChoicePropertyItem.DisplayName, speditorPartChoicePropertyItem.Value);
					this.valueEdit.Items.Add(listItem);
				}
			}
			return this.valueEdit;
		}

		// Token: 0x0601C7A5 RID: 116645 RVA: 0x009BADE1 File Offset: 0x009B8FE1
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			return new SPEditorPartChoicePropertyApplyChangesEventArgs(this.valueEdit.SelectedIndex);
		}

		// Token: 0x0601C7A6 RID: 116646 RVA: 0x009BADF3 File Offset: 0x009B8FF3
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			this.valueEdit.SelectedIndex = (int)SPEditorPartPropertySyncChangesEventArgs.Value;
		}

		// Token: 0x04017BF3 RID: 97267
		private ListControl valueEdit;

		// Token: 0x04017BF4 RID: 97268
		private bool m_showAsRadioButtonList;

		// Token: 0x04017BF5 RID: 97269
		private SPEditorPartChoiceProperty _property;
	}
}
