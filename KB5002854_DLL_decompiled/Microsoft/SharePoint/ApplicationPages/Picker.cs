using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class Picker : Page
{
	protected HtmlTableRow EditorRow;

	protected PlaceHolder PlaceHolderTitle;

	protected PlaceHolder PlaceHolderQueryControl;

	protected PlaceHolder PlaceHolderResultControl;

	protected PlaceHolder PlaceHolderEditorControl;

	protected PlaceHolder PlaceHolderDialogControl;

	protected PlaceHolder PlaceHolderError;

	protected PlaceHolder PlaceHolderHtmlMessage;

	protected HtmlInputButton AddSel;

	protected PickerDialog DialogControl;

	protected new Literal Title;

	protected Image onetidtpweb1;

	private static Type baseType = Utility.GetTypeFromAssembly(typeof(PickerDialog).AssemblyQualifiedName, true, false, true);

	public static string m_strJSONInitialData;

	public static string m_strPeoplePicker;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		bool flag = false;
		m_strPeoplePicker = "false";
		if (string.IsNullOrEmpty(m_strJSONInitialData))
		{
			m_strJSONInitialData = "{}";
		}
		Type typeFromAssembly = Utility.GetTypeFromAssembly(base.Request["PickerDialogType"], true, false, true);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		string text = null;
		if (!typeFromAssembly.IsSubclassOf(baseType) || !contextWeb.SafeControls.IsSafeControl(contextWeb.IsAppWeb, typeFromAssembly, ref text))
		{
			throw new SPInvalidPropertyException(SPResource.GetString("InvalidPropertyDialogControl", new object[0]), "PickerDialogType");
		}
		typeFromAssembly = Utility.GetTypeFromAssembly(base.Request["PickerDialogType"], true, false, false);
		DialogControl = (PickerDialog)Activator.CreateInstance(typeFromAssembly);
		if (DialogControl.PeoplePickingEnabled)
		{
			flag = true;
		}
		if (flag)
		{
			m_strPeoplePicker = "true";
		}
		DialogControl.CustomProperty = base.Request["CustomProperty"];
		((EntityEditor)DialogControl.EditorControl).CustomProperty = DialogControl.CustomProperty;
		string text2 = base.Request["EntitySeparator"];
		if (!string.IsNullOrEmpty(text2))
		{
			((EntityEditor)DialogControl.EditorControl).EntitySeparators = text2.ToCharArray();
		}
		string text3 = base.Request["MultiSelect"];
		if (text3 != null)
		{
			DialogControl.MultiSelect = bool.Parse(text3);
		}
		((EntityEditor)DialogControl.EditorControl).MultiSelect = DialogControl.MultiSelect;
		((EntityEditor)DialogControl.EditorControl).AllowTypeIn = false;
		DialogControl.QueryControl.QueryText = base.Request["DefaultSearch"];
		PlaceHolderDialogControl.Controls.Add((Control)(object)DialogControl);
		PlaceHolderEditorControl.Controls.Add((Control)(object)DialogControl.EditorControl);
		PlaceHolderResultControl.Controls.Add((Control)(object)DialogControl.ResultControl);
		PlaceHolderQueryControl.Controls.Add((Control)(object)DialogControl.QueryControl);
		((WebControl)(object)DialogControl.EditorControl).Width = Unit.Percentage(100.0);
		Title = new Literal();
		PlaceHolderTitle.Controls.Add(Title);
		PlaceHolderError.Controls.Add(DialogControl.ErrorLabel);
		PlaceHolderHtmlMessage.Controls.Add(DialogControl.HtmlMessageLabel);
		AddSel.Value = DialogControl.ButtonAddTitle;
		ScriptLink.RegisterScriptAfterUI((Control)this, Page, "PickerScriptResources.resx", false, true);
		ScriptLink.RegisterScriptAfterUI((Control)this, Page, "SP.Core.js", false);
		ScriptLink.RegisterScriptAfterUI((Control)this, Page, "SP.js", false);
		ScriptLink.RegisterScriptAfterUI((Control)this, Page, "PickerHierarchyControl.js", false);
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "PickerDialogUpdateAddSelectionButton", "function PickerDialogUpdateAddSelectionButton()\r\n{\r\n    var objAddSelButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(AddSel.ClientID) + "');\r\n    if (objAddSelButton != null)\r\n    {                    \r\n        objAddSelButton.disabled = (selected.length == 0);\r\n    }\r\n}\r\n");
		if (!DialogControl.MultiSelect)
		{
			EditorRow.Attributes.Add("style", "display: none;position: absolute; ");
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__ADDSELECTED__", "                function addSelected_Click()\r\n                {\r\n                    for(counter=0;counter<selected.length;counter++)\r\n                    {\r\n                        PickerResultsSingleSelectOnDblClick(selected[counter]);\r\n                    }\r\n                }\r\n");
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__ADDSELECTED__", "                function addSelected_Click()\r\n                {\r\n                    for(counter=0;counter<selected.length;counter++)\r\n                    {\r\n                        PickerResultsMultiSelectOnDblClick(selected[counter]);\r\n                    }\r\n                }\r\n");
		}
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__CheckData__", "if(EntityEditorHasData('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)DialogControl.EditorControl).ClientID) + "'))\r\n                    enableOK();\r\n                else\r\n                    disableOK();\r\n");
		if (flag)
		{
			m_strJSONInitialData = ((HierarchyResultControl)DialogControl.ResultControl).GetJSONPickerInitialData();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		string text = base.Request["DialogTitle"];
		if (string.IsNullOrEmpty(text))
		{
			Title.Text = SPHttpUtility.HtmlEncode(DialogControl.DialogTitle);
		}
		else
		{
			Title.Text = SPHttpUtility.HtmlEncode(text);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		((PickerDialogMaster)Page.Master).BtnOk.Click += btnOk_Click;
	}

	protected void btnOk_Click(object sender, EventArgs e)
	{
		((EntityEditor)DialogControl.EditorControl).Validate();
		if (Page.IsValid)
		{
			string text = "var ret ='" + SPHttpUtility.EcmaScriptStringLiteralEncode(((EntityEditor)DialogControl.EditorControl).GenerateCallbackData(((EntityEditor)DialogControl.EditorControl).Entities, ((EntityEditor)DialogControl.EditorControl).MultiSelect)) + "'; ";
			if (SPContext.Current.IsPopUI)
			{
				string text2 = "var frameElem = window.frameElement;\r\n                          if (frameElem != null && typeof frameElem.commitPopup == 'function')\r\n                              frameElem.commitPopup(ret); ";
				Context.Response.Write("<script type='text/javascript'>" + text + text2 + "</script>");
				Context.Response.Flush();
				Context.Response.End();
			}
			else
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "__SAVE__", text + "setModalDialogReturnValue(parent.window, ret); parent.window.close(); ");
			}
		}
		m_strJSONInitialData = "{}";
	}

	protected void btnCancel_Click(object sender, EventArgs e)
	{
		m_strJSONInitialData = "{}";
	}
}
