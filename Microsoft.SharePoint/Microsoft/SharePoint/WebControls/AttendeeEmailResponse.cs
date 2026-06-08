using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E3 RID: 8931
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AttendeeEmailResponse : FormComponent
	{
		// Token: 0x17006848 RID: 26696
		// (get) Token: 0x06015E34 RID: 89652 RVA: 0x00861424 File Offset: 0x0085F624
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (base.ItemContext.InSavePostBack)
				{
					return false;
				}
				bool flag = false;
				if (base.ControlMode == SPControlMode.Edit)
				{
					try
					{
						SPListItem listItem = this.ListItem;
						if (listItem == null || listItem.IsNew)
						{
							flag = false;
						}
						else
						{
							bool flag2 = (bool)listItem["FromICal"];
							SPFieldUserValue spfieldUserValue = new SPFieldUserValue(this.Web, (string)listItem[SPBuiltInFieldId.Author]);
							SPFieldUserValue spfieldUserValue2 = new SPFieldUserValue(this.Web, (string)listItem["AssignedTo"]);
							int id = this.Web.CurrentUser.ID;
							if (flag2 && spfieldUserValue2.LookupId == id && spfieldUserValue.LookupId != id)
							{
								flag = base.Visible;
							}
						}
						return flag;
					}
					catch (ArgumentException)
					{
						return false;
					}
				}
				flag = base.Visible;
				return flag;
			}
		}

		// Token: 0x17006849 RID: 26697
		// (get) Token: 0x06015E35 RID: 89653 RVA: 0x00861500 File Offset: 0x0085F700
		protected override string DefaultTemplateName
		{
			get
			{
				return "AttendeeEmailResponse";
			}
		}

		// Token: 0x06015E36 RID: 89654 RVA: 0x00861508 File Offset: 0x0085F708
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
			if (base.ControlMode != SPControlMode.Edit || this.ListItem == null)
			{
				return;
			}
			if (this.Page.IsPostBack)
			{
				CheckBox checkBox = (CheckBox)this.TemplateContainer.FindControl("cbSendEmail");
				if (checkBox != null && checkBox.Checked)
				{
					string[] array = new string[] { "MtgAttendeeEmailSubjectPhrase", "MtgAttendeeEmailBodyPhrase", "OWS:Status:Dropdown" };
					this.ListItem.SetExtraInfo("send_mail", "on", "AttendeeEmail#");
					for (int i = 0; i < array.Length; i++)
					{
						string text = this.Page.Request.Params[array[i]];
						if (text != null)
						{
							this.ListItem.SetExtraInfo(array[i], text, "AttendeeEmail#");
						}
					}
					TextBox textBox = (TextBox)this.TemplateContainer.FindControl("txtEmailBody");
					if (textBox != null)
					{
						this.ListItem.SetExtraInfo("EmailBody", textBox.Text, "AttendeeEmail#");
					}
				}
			}
		}

		// Token: 0x06015E37 RID: 89655 RVA: 0x00861620 File Offset: 0x0085F820
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.ControlMode != SPControlMode.Edit)
			{
				return;
			}
			base.CreateChildControls();
			CheckBox checkBox = (CheckBox)this.TemplateContainer.FindControl("cbSendEmail");
			Label label = (Label)this.TemplateContainer.FindControl("lblSubjectTitle");
			Label label2 = (Label)this.TemplateContainer.FindControl("lblBodyTitle");
			if (checkBox == null || label == null || label2 == null)
			{
				return;
			}
			checkBox.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("MtgAttendeeSendEmailReply", new object[0]));
			label.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("MtgAttendeeEmailSubjectTitle", new object[0]));
			label2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("MtgAttendeeEmailBodyTitle", new object[0]));
		}

		// Token: 0x06015E38 RID: 89656 RVA: 0x008616DC File Offset: 0x0085F8DC
		private string GetResponseFieldClientID()
		{
			string text = string.Empty;
			foreach (object obj in base.FieldControlCollection)
			{
				Control control = (Control)obj;
				if (control is BaseFieldControl)
				{
					BaseFieldControl baseFieldControl = (BaseFieldControl)control;
					if (baseFieldControl.Field != null && baseFieldControl.Field.InternalName == "Status")
					{
						text = baseFieldControl.ClientID + "_DropDownChoice";
						break;
					}
				}
			}
			return text;
		}

		// Token: 0x06015E39 RID: 89657 RVA: 0x0086177C File Offset: 0x0085F97C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			base.Render(output);
			Label label = (Label)this.TemplateContainer.FindControl("lblSubject");
			Label label2 = (Label)this.TemplateContainer.FindControl("lblBody");
			CheckBox checkBox = (CheckBox)this.TemplateContainer.FindControl("cbSendEmail");
			string @string = SPResource.GetString("MtgAttendeeStatusNoResponse", new object[0]);
			string string2 = SPResource.GetString("MtgAttendeeStatusAccepted", new object[0]);
			string string3 = SPResource.GetString("MtgAttendeeStatusDeclined", new object[0]);
			string string4 = SPResource.GetString("MtgAttendeeStatusTentative", new object[0]);
			string title = this.Web.Title;
			string string5 = SPResource.GetString("MtgAttendeeEmailSubjectLine", new object[0]);
			string text = string.Format(CultureInfo.InvariantCulture, string5, new object[] { @string, title });
			string text2 = string.Format(CultureInfo.InvariantCulture, string5, new object[] { string2, title });
			string text3 = string.Format(CultureInfo.InvariantCulture, string5, new object[] { string3, title });
			string text4 = string.Format(CultureInfo.InvariantCulture, string5, new object[] { string4, title });
			string name = this.Web.CurrentUser.Name;
			string text5 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseNoResponse", new object[0]), new object[] { name });
			string text6 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseAccepted", new object[0]), new object[] { name });
			string text7 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseDeclined", new object[0]), new object[] { name });
			string text8 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MtgAttendeeEmailBodyPhraseTentative", new object[0]), new object[] { name });
			string responseFieldClientID = this.GetResponseFieldClientID();
			SPHttpUtility.NoEncode(string.Concat(new string[]
			{
				"<script type=\"text/javascript\">\n// <![CDATA[\nfunction OnMtgAttendeeStatusChangeWrapper(bInit)\n{\n    params = new OnMtgAttendeeStatusChangeParams();\n    params.respFieldClientID = \"",
				responseFieldClientID,
				"\";\n    params.statusNoResponse = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(@string),
				"\";\n    params.statusAccepted = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(string2),
				"\";\n    params.statusDeclined = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(string3),
				"\";\n    params.statusTentative = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(string4),
				"\";\n    params.emailSubjectNoResponse = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text),
				"\";\n    params.emailSubjectAccepted = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
				"\";\n    params.emailSubjectDeclined = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
				"\";\n    params.emailSubjectTentative = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text4),
				"\";\n    params.emailBodyNoResponse = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text5),
				"\";\n    params.emailBodyAccepted = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text6),
				"\";\n    params.emailBodyDeclined = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text7),
				"\";\n    params.emailBodyTentative = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text8),
				"\";\n    params.lblSubjectId = \"",
				label.ClientID,
				"\";\n    params.lblBodyId = \"",
				label2.ClientID,
				"\";\n    params.cbSendEmailId = \"",
				checkBox.ClientID,
				"\";\n    OnMtgAttendeeStatusChange(bInit, params);\n}\n\ndocument.getElementById(\"",
				responseFieldClientID,
				"\").onchange = OnMtgAttendeeStatusChangeEvent;\nOnMtgAttendeeStatusChangeWrapper(true);\n// ]]>\n</script>\n"
			}), output);
		}
	}
}
