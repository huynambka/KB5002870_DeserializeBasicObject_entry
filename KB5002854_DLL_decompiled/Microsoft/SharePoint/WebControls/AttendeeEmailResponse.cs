using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AttendeeEmailResponse : FormComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack)
			{
				return false;
			}
			bool result = false;
			if (base.ControlMode == SPControlMode.Edit)
			{
				try
				{
					SPListItem listItem = ListItem;
					if (listItem == null || listItem.IsNew)
					{
						result = false;
					}
					else
					{
						bool flag = (bool)listItem["FromICal"];
						SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(Web, (string)listItem[SPBuiltInFieldId.Author]);
						SPFieldUserValue sPFieldUserValue2 = new SPFieldUserValue(Web, (string)listItem["AssignedTo"]);
						int iD = Web.CurrentUser.ID;
						if (flag && sPFieldUserValue2.LookupId == iD && sPFieldUserValue.LookupId != iD)
						{
							result = base.Visible;
						}
					}
				}
				catch (ArgumentException)
				{
					result = false;
				}
			}
			else
			{
				result = base.Visible;
			}
			return result;
		}
	}

	protected override string DefaultTemplateName => "AttendeeEmailResponse";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
		if (base.ControlMode != SPControlMode.Edit || ListItem == null || !Page.IsPostBack)
		{
			return;
		}
		CheckBox checkBox = (CheckBox)TemplateContainer.FindControl("cbSendEmail");
		if (checkBox == null || !checkBox.Checked)
		{
			return;
		}
		string[] array = new string[3] { "MtgAttendeeEmailSubjectPhrase", "MtgAttendeeEmailBodyPhrase", "OWS:Status:Dropdown" };
		ListItem.SetExtraInfo("send_mail", "on", "AttendeeEmail#");
		for (int i = 0; i < array.Length; i++)
		{
			string text = Page.Request.Params[array[i]];
			if (text != null)
			{
				ListItem.SetExtraInfo(array[i], text, "AttendeeEmail#");
			}
		}
		TextBox textBox = (TextBox)TemplateContainer.FindControl("txtEmailBody");
		if (textBox != null)
		{
			ListItem.SetExtraInfo("EmailBody", textBox.Text, "AttendeeEmail#");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.ControlMode == SPControlMode.Edit)
		{
			base.CreateChildControls();
			CheckBox checkBox = (CheckBox)TemplateContainer.FindControl("cbSendEmail");
			Label label = (Label)TemplateContainer.FindControl("lblSubjectTitle");
			Label label2 = (Label)TemplateContainer.FindControl("lblBodyTitle");
			if (checkBox != null && label != null && label2 != null)
			{
				checkBox.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("MtgAttendeeSendEmailReply"));
				label.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("MtgAttendeeEmailSubjectTitle"));
				label2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("MtgAttendeeEmailBodyTitle"));
			}
		}
	}

	private string GetResponseFieldClientID()
	{
		string result = string.Empty;
		foreach (Control item in base.FieldControlCollection)
		{
			if (item is BaseFieldControl)
			{
				BaseFieldControl baseFieldControl = (BaseFieldControl)item;
				if (baseFieldControl.Field != null && baseFieldControl.Field.InternalName == "Status")
				{
					result = baseFieldControl.ClientID + "_DropDownChoice";
					break;
				}
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
		Label label = (Label)TemplateContainer.FindControl("lblSubject");
		Label label2 = (Label)TemplateContainer.FindControl("lblBody");
		CheckBox checkBox = (CheckBox)TemplateContainer.FindControl("cbSendEmail");
		string text = SPResource.GetString("MtgAttendeeStatusNoResponse");
		string text2 = SPResource.GetString("MtgAttendeeStatusAccepted");
		string text3 = SPResource.GetString("MtgAttendeeStatusDeclined");
		string text4 = SPResource.GetString("MtgAttendeeStatusTentative");
		string title = Web.Title;
		string format = SPResource.GetString("MtgAttendeeEmailSubjectLine");
		string scriptLiteralToEncode = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text, title });
		string scriptLiteralToEncode2 = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text2, title });
		string scriptLiteralToEncode3 = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text3, title });
		string scriptLiteralToEncode4 = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text4, title });
		string name = Web.CurrentUser.Name;
		string scriptLiteralToEncode5 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseNoResponse"), new object[1] { name });
		string scriptLiteralToEncode6 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseAccepted"), new object[1] { name });
		string scriptLiteralToEncode7 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseDeclined"), new object[1] { name });
		string scriptLiteralToEncode8 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseTentative"), new object[1] { name });
		string responseFieldClientID = GetResponseFieldClientID();
		SPHttpUtility.NoEncode("<script type=\"text/javascript\">\n// <![CDATA[\nfunction OnMtgAttendeeStatusChangeWrapper(bInit)\n{\n    params = new OnMtgAttendeeStatusChangeParams();\n    params.respFieldClientID = \"" + responseFieldClientID + "\";\n    params.statusNoResponse = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "\";\n    params.statusAccepted = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "\";\n    params.statusDeclined = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "\";\n    params.statusTentative = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "\";\n    params.emailSubjectNoResponse = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "\";\n    params.emailSubjectAccepted = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2) + "\";\n    params.emailSubjectDeclined = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode3) + "\";\n    params.emailSubjectTentative = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode4) + "\";\n    params.emailBodyNoResponse = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode5) + "\";\n    params.emailBodyAccepted = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode6) + "\";\n    params.emailBodyDeclined = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode7) + "\";\n    params.emailBodyTentative = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode8) + "\";\n    params.lblSubjectId = \"" + label.ClientID + "\";\n    params.lblBodyId = \"" + label2.ClientID + "\";\n    params.cbSendEmailId = \"" + checkBox.ClientID + "\";\n    OnMtgAttendeeStatusChange(bInit, params);\n}\n\ndocument.getElementById(\"" + responseFieldClientID + "\").onchange = OnMtgAttendeeStatusChangeEvent;\nOnMtgAttendeeStatusChangeWrapper(true);\n// ]]>\n</script>\n", output);
	}
}
