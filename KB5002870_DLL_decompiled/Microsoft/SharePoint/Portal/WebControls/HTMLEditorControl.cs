using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class HTMLEditorControl : WebControl
{
	private HtmlGenericControl m_EditableRegion;

	private string m_strInitialValue;

	internal HTMLEditorControl(string strInitialValue)
	{
		m_strInitialValue = strInitialValue;
	}

	internal HTMLEditorControl()
		: this(null)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			SPRibbon current = SPRibbon.GetCurrent(Page);
			if (current != null)
			{
				((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
				((Ribbon)(object)current).MakeTabAvailable("Ribbon.EditingTools.CPEditTab");
				((Ribbon)(object)current).TrimById("Ribbon.EditingTools.CPEditTab.Layout");
				((Ribbon)(object)current).TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout");
				((Ribbon)(object)current).CommandUIVisible = true;
			}
			CssRegistration.Register("forms.css");
			ScriptLink.RegisterScriptAfterUI(Page, "sp.ui.rte.js", false);
			ScriptLink.RegisterScriptAfterUI(Page, "sp.js", false);
			ScriptLink.RegisterScriptAfterUI(Page, "sp.Runtime.js", false);
			SPPageContentManager.RegisterHiddenField(Page, ID + "_hiddenRTEField", m_strInitialValue);
			m_EditableRegion = new HtmlGenericControl();
			m_EditableRegion.TagName = "DIV";
			m_EditableRegion.ID = ID + "_editableRegion";
			m_EditableRegion.Attributes["class"] = "ms-rtestate-write ms-inputuserfield ms-long";
			m_EditableRegion.Attributes["contentEditable"] = "true";
			string text = ID + "_hiddenRTEField";
			m_EditableRegion.Attributes["InputFieldId"] = text;
			m_EditableRegion.Style.Add("height", "66px");
			m_EditableRegion.Style.Add("overflow", "scroll");
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				m_EditableRegion.Style.Add("background-color", "white");
			}
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), "PopulateEditableRegion"))
			{
				string text2 = "function PopulateEditableRegion(inputFieldId, initialValue) {var editableRegion = document.querySelector('[InputFieldId=' + inputFieldId + ']');if (editableRegion) editableRegion.innerHTML = initialValue;}";
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "PopulateEditableRegion", text2);
			}
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), ID + "_SetInitialValueScript"))
			{
				string text3 = "PopulateEditableRegion('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_strInitialValue) + "');";
				SPPageContentManager.RegisterStartupScript(Page, GetType(), ID + "_SetInitialValueScript", text3);
			}
			string text4 = ClientID.Replace(ID, m_EditableRegion.ID);
			string text5 = "RTE.RichTextEditor.transferContentsToInputField('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "');";
			SPPageContentManager.RegisterOnSubmitStatement(Page, GetType(), "transfer" + m_EditableRegion.ClientID, text5);
			Controls.Add(m_EditableRegion);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890498u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "HTMLEditorControl: Unhandled exception inside OnLoad: " + ex.ToString());
			throw;
		}
	}

	internal string GetHiddenFieldId()
	{
		return ID + "_hiddenRTEField";
	}

	internal static string GetEditableRegionId(string id)
	{
		return id + "_editableRegion";
	}
}
