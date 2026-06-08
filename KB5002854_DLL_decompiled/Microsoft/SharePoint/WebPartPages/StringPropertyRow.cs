using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class StringPropertyRow : PropertySheetRow
{
	private SPEditorPartStringProperty m_SPEditorPartStringProperty;

	private TextBox m_Editor;

	private bool m_hasBuilder;

	protected override bool HasBuilder => m_hasBuilder;

	protected override WebControl CreateEditor()
	{
		m_Editor = CreateTextBoxEditor();
		return m_Editor;
	}

	public StringPropertyRow(SPEditorPartStringProperty psp)
		: base(psp)
	{
		m_SPEditorPartStringProperty = psp;
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		string value = m_Editor.Text;
		if (string.IsNullOrEmpty(value) && base.WasNull)
		{
			value = null;
		}
		return new SPEditorPartStringPropertyApplyChangesEventArgs(value);
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		if (SPEditorPartPropertySyncChangesEventArgs.Value == null)
		{
			base.WasNull = true;
			m_Editor.Text = null;
		}
		else
		{
			m_Editor.Text = (string)SPEditorPartPropertySyncChangesEventArgs.Value;
		}
	}

	protected internal override void SetBuilderData(System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo)
	{
		m_hasBuilder = false;
		if (!propInfo.CanWrite)
		{
			return;
		}
		base.DialogFeatures = propInfo.DialogFeatures;
		base.BuilderArguments = propInfo.BuilderArguments;
		base.BuilderType = propInfo.BuilderType;
		if (Utility.CheckForCustomToolpane(Page) && base.BuilderType.Length > 0)
		{
			m_hasBuilder = true;
			return;
		}
		base.BuilderUrl = PropertySheetProperty.GetBuilderUrl(targetPart, propInfo);
		if (base.BuilderUrl.Length > 0)
		{
			if (!(base.BuilderUrl == "MSO_NoBuilder"))
			{
				m_hasBuilder = true;
			}
		}
		else
		{
			base.BuilderUrl = SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("zoombldr.aspx"), allowHashParameter: true);
			m_hasBuilder = true;
		}
	}

	protected override string BuilderFunctionCall()
	{
		if (Utility.CheckForCustomToolpane(Page) && base.BuilderType.Length > 0)
		{
			return BuilderButton.GetFPBuilderFunctionCall(base.BuilderType, base.BuilderArguments, Editor.ClientID);
		}
		return base.BuilderFunctionCall();
	}
}
