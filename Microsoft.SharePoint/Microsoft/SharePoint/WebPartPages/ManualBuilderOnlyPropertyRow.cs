using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E7A RID: 11898
	internal class ManualBuilderOnlyPropertyRow : PropertySheetRow
	{
		// Token: 0x0601CCAC RID: 117932 RVA: 0x009D3DE8 File Offset: 0x009D1FE8
		public ManualBuilderOnlyPropertyRow(SPEditorPartStringProperty psp, WebControl editControl, string builderDialogFeatures)
			: base(psp)
		{
			this.m_SPEditorPartStringProperty = psp;
			this._editControl = editControl;
			this._editHiddenField = "MSO_ManualBuilderOnlyPropertyRow" + psp.Name;
			base.DialogFeatures = builderDialogFeatures;
		}

		// Token: 0x17009564 RID: 38244
		// (get) Token: 0x0601CCAD RID: 117933 RVA: 0x009D3E1C File Offset: 0x009D201C
		protected override bool HasBuilder
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601CCAE RID: 117934 RVA: 0x009D3E1F File Offset: 0x009D201F
		protected override void OnInit(EventArgs e)
		{
			this._editValue = SPRequestParameterUtility.GetValue<string>(this.Page.Request, this._editHiddenField, SPRequestParameterSource.Form);
			base.OnInit(e);
		}

		// Token: 0x0601CCAF RID: 117935 RVA: 0x009D3E45 File Offset: 0x009D2045
		protected override void OnPreRender(EventArgs e)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, this._editHiddenField, SPHttpUtility.NoEncode(this._editValue));
		}

		// Token: 0x0601CCB0 RID: 117936 RVA: 0x009D3E63 File Offset: 0x009D2063
		protected override WebControl CreateEditor()
		{
			this._editControl.Attributes["onclick"] = this.CustomBuilderFunctionCall();
			return this._editControl;
		}

		// Token: 0x0601CCB1 RID: 117937 RVA: 0x009D3E86 File Offset: 0x009D2086
		private string CustomBuilderFunctionCall()
		{
			return BuilderButton.GetBuilderFunctionCall(Utility.MakeLayoutsServerRelative(base.BuilderUrl), this._editHiddenField, base.DialogFeatures);
		}

		// Token: 0x0601CCB2 RID: 117938 RVA: 0x009D3EA4 File Offset: 0x009D20A4
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			return new SPEditorPartStringPropertyApplyChangesEventArgs(this._editValue);
		}

		// Token: 0x0601CCB3 RID: 117939 RVA: 0x009D3EB1 File Offset: 0x009D20B1
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			this._editValue = (string)SPEditorPartPropertySyncChangesEventArgs.Value;
		}

		// Token: 0x04017FEA RID: 98282
		private const string _qualifier = "MSO_ManualBuilderOnlyPropertyRow";

		// Token: 0x04017FEB RID: 98283
		private WebControl _editControl;

		// Token: 0x04017FEC RID: 98284
		private SPEditorPartStringProperty m_SPEditorPartStringProperty;

		// Token: 0x04017FED RID: 98285
		private string _editHiddenField;

		// Token: 0x04017FEE RID: 98286
		private string _editValue;
	}
}
