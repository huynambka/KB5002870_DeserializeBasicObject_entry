using System;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E7B RID: 11899
	internal class ManualIToolPaneControlPropertyRow : PropertySheetRow
	{
		// Token: 0x0601CCB4 RID: 117940 RVA: 0x009D3EC4 File Offset: 0x009D20C4
		public ManualIToolPaneControlPropertyRow(SPEditorPartStringProperty psp, WebControl editControl)
			: base(psp)
		{
			if (psp == null)
			{
				throw new ArgumentNullException();
			}
			if (editControl == null)
			{
				throw new ArgumentNullException();
			}
			this._editControl = editControl;
		}

		// Token: 0x0601CCB5 RID: 117941 RVA: 0x009D3EE6 File Offset: 0x009D20E6
		protected internal override void SetBuilderData(WebPart targetPart, ExtendedPropertyInfo propInfo)
		{
		}

		// Token: 0x17009565 RID: 38245
		// (get) Token: 0x0601CCB6 RID: 117942 RVA: 0x009D3EE8 File Offset: 0x009D20E8
		protected override bool HasBuilder
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601CCB7 RID: 117943 RVA: 0x009D3EEB File Offset: 0x009D20EB
		protected override WebControl CreateEditor()
		{
			return this._editControl;
		}

		// Token: 0x0601CCB8 RID: 117944 RVA: 0x009D3EF3 File Offset: 0x009D20F3
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			return new SPEditorPartStringPropertyApplyChangesEventArgs(((IToolPaneControl)this._editControl).Text);
		}

		// Token: 0x0601CCB9 RID: 117945 RVA: 0x009D3F0A File Offset: 0x009D210A
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			((IToolPaneControl)this._editControl).Text = (string)SPEditorPartPropertySyncChangesEventArgs.Value;
		}

		// Token: 0x04017FEF RID: 98287
		private const string _qualifier = "MSO_ManualIToolPaneControlPropertyRow";

		// Token: 0x04017FF0 RID: 98288
		private WebControl _editControl;
	}
}
