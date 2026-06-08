using System;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F55 RID: 12117
	internal class StringPropertyRow : PropertySheetRow
	{
		// Token: 0x0601D627 RID: 120359 RVA: 0x00A1B837 File Offset: 0x00A19A37
		protected override WebControl CreateEditor()
		{
			this.m_Editor = base.CreateTextBoxEditor();
			return this.m_Editor;
		}

		// Token: 0x0601D628 RID: 120360 RVA: 0x00A1B84B File Offset: 0x00A19A4B
		public StringPropertyRow(SPEditorPartStringProperty psp)
			: base(psp)
		{
			this.m_SPEditorPartStringProperty = psp;
		}

		// Token: 0x0601D629 RID: 120361 RVA: 0x00A1B85C File Offset: 0x00A19A5C
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			string text = this.m_Editor.Text;
			if (string.IsNullOrEmpty(text) && base.WasNull)
			{
				text = null;
			}
			return new SPEditorPartStringPropertyApplyChangesEventArgs(text);
		}

		// Token: 0x0601D62A RID: 120362 RVA: 0x00A1B88D File Offset: 0x00A19A8D
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			if (SPEditorPartPropertySyncChangesEventArgs.Value == null)
			{
				base.WasNull = true;
				this.m_Editor.Text = null;
				return;
			}
			this.m_Editor.Text = (string)SPEditorPartPropertySyncChangesEventArgs.Value;
		}

		// Token: 0x0601D62B RID: 120363 RVA: 0x00A1B8C4 File Offset: 0x00A19AC4
		protected internal override void SetBuilderData(WebPart targetPart, ExtendedPropertyInfo propInfo)
		{
			this.m_hasBuilder = false;
			if (!propInfo.CanWrite)
			{
				return;
			}
			base.DialogFeatures = propInfo.DialogFeatures;
			base.BuilderArguments = propInfo.BuilderArguments;
			base.BuilderType = propInfo.BuilderType;
			if (Utility.CheckForCustomToolpane(this.Page) && base.BuilderType.Length > 0)
			{
				this.m_hasBuilder = true;
				return;
			}
			base.BuilderUrl = PropertySheetProperty.GetBuilderUrl(targetPart, propInfo);
			if (base.BuilderUrl.Length <= 0)
			{
				base.BuilderUrl = SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), true);
				this.m_hasBuilder = true;
				return;
			}
			if (base.BuilderUrl == "MSO_NoBuilder")
			{
				return;
			}
			this.m_hasBuilder = true;
		}

		// Token: 0x0601D62C RID: 120364 RVA: 0x00A1B97B File Offset: 0x00A19B7B
		protected override string BuilderFunctionCall()
		{
			if (Utility.CheckForCustomToolpane(this.Page) && base.BuilderType.Length > 0)
			{
				return BuilderButton.GetFPBuilderFunctionCall(base.BuilderType, base.BuilderArguments, this.Editor.ClientID);
			}
			return base.BuilderFunctionCall();
		}

		// Token: 0x1700977A RID: 38778
		// (get) Token: 0x0601D62D RID: 120365 RVA: 0x00A1B9BB File Offset: 0x00A19BBB
		protected override bool HasBuilder
		{
			get
			{
				return this.m_hasBuilder;
			}
		}

		// Token: 0x04018A03 RID: 100867
		private SPEditorPartStringProperty m_SPEditorPartStringProperty;

		// Token: 0x04018A04 RID: 100868
		private TextBox m_Editor;

		// Token: 0x04018A05 RID: 100869
		private bool m_hasBuilder;
	}
}
