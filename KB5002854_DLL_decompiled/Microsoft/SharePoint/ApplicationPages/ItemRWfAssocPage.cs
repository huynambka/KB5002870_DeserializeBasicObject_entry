using System;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ItemRWfAssocPage : WrkAssocPage
{
	protected const int minChoiceOptions = 3;

	private const string STATUS_FIELD = "StatusField";

	private const string INITIAL_STATE = "InitialState";

	private const string MIDDLE_STATE = "MiddleState";

	private const string FINAL_STATE = "FinalState";

	private const string CUSTOM_MESSAGE_TEXT = "CustomMessageText";

	private const string CUSTOM_MESSAGE_TEXT2 = "CustomMessageText2";

	private const string CUSTOM_MESSAGE_FIELD = "CustomMessageField";

	private const string CUSTOM_MESSAGE_FIELD2 = "CustomMessageField2";

	private const string ADD_LF_CUSTOM_MESSAGE = "AddLFCustomMessage";

	private const string ADD_LF_CUSTOM_MESSAGE2 = "AddLFCustomMessage2";

	private const string ADD_LF_CUSTOM_MESSAGE_BODY = "AddLFCustomMessageBody";

	private const string ADD_LF_CUSTOM_MESSAGE_BODY2 = "AddLFCustomMessageBody2";

	private const string INSERT_LINK_TO_LIST_ITEM = "InsertLinkToListItem";

	private const string INSERT_LINK_TO_LIST_ITEM2 = "InsertLinkToListItem2";

	private const string CUSTOM_MESSAGE_BODY_FIELD = "CustomMessageBodyField";

	private const string CUSTOM_MESSAGE_BODY_FIELD2 = "CustomMessageBodyField2";

	private const string CUSTOM_MESSAGE_TEXT_BODY = "CustomMessageTextBody";

	private const string CUSTOM_MESSAGE_TEXT_BODY2 = "CustomMessageTextBody2";

	private const string TO_TEXT = "ToText";

	private const string TO_TEXT2 = "ToText2";

	private const string ADD_LF_DUE_DATE = "AddLFDueDate";

	private const string ADD_LF_DUE_DATE2 = "AddLFDueDate2";

	private const string DUE_DATE_FIELD = "DueDateField";

	private const string DUE_DATE_FIELD2 = "DueDateField2";

	private const string SEND_EMAIL_CHECK = "SendEmailCheck";

	private const string SEND_EMAIL_CHECK2 = "SendEmailCheck2";

	private const string TO_TEXT_CHECK = "ToTextCheck";

	private const string TO_TEXT_CHECK2 = "ToTextCheck2";

	private const string SUBJECT_TEXT_CHECK = "SubjectTextCheck";

	private const string SUBJECT_TEXT_CHECK2 = "SubjectTextCheck2";

	private const string SUBJECT_TEXT = "SubjectText";

	private const string SUBJECT_TEXT2 = "SubjectText2";

	private const string BODY_TEXT_CHECK = "BodyTextCheck";

	private const string BODY_TEXT_CHECK2 = "BodyTextCheck2";

	private const string BODY_TEXT = "BodyText";

	private const string BODY_TEXT2 = "BodyText2";

	private const string ADD_LF_AT = "AddLFAT";

	private const string ADD_LF_AT2 = "AddLFAT2";

	private const string ASSIGNED_TO_FIELD = "AssignedToField";

	private const string ASSIGNED_TO_FIELD2 = "AssignedToField2";

	private const string CUSTOM_ASSIGNED_TO = "CustomAssignedTo";

	private const string CUSTOM_ASSIGNED_TO2 = "CustomAssignedTo2";

	protected PeopleEditor CustomAssignedTo;

	protected PeopleEditor CustomAssignedTo2;

	protected Button BtnSubmit;

	protected SPFieldCollection fields;

	protected string StrStatusField;

	protected string StrInitialState;

	protected string StrMiddleState;

	protected string StrFinalState;

	protected string StrCustomMessageField;

	protected string StrCustomMessageField2;

	protected string StrCustomMessageBodyField;

	protected string StrCustomMessageBodyField2;

	protected string StrDueDateField;

	protected string StrDueDateField2;

	protected string StrAddLFAT;

	protected string StrAddLFAT2;

	protected string StrAssignedToField;

	protected string StrAssignedToField2;

	protected TextBox CustomMessageText;

	protected TextBox CustomMessageText2;

	protected TextBox CustomMessageTextBody;

	protected TextBox CustomMessageTextBody2;

	protected TextBox ToText;

	protected TextBox ToText2;

	protected TextBox SubjectText;

	protected TextBox SubjectText2;

	protected TextBox BodyText;

	protected TextBox BodyText2;

	protected CheckBox AddLFCustomMessage;

	protected CheckBox AddLFCustomMessage2;

	protected CheckBox AddLFCustomMessageBody;

	protected CheckBox AddLFCustomMessageBody2;

	protected CheckBox InsertLinkToListItem;

	protected CheckBox InsertLinkToListItem2;

	protected CheckBox AddLFDueDate;

	protected CheckBox AddLFDueDate2;

	protected CheckBox SendEmailCheck;

	protected CheckBox SendEmailCheck2;

	protected CheckBox ToTextCheck;

	protected CheckBox ToTextCheck2;

	protected CheckBox SubjectTextCheck;

	protected CheckBox SubjectTextCheck2;

	protected CheckBox BodyTextCheck;

	protected CheckBox BodyTextCheck2;

	protected override void OnLoad(EventArgs ea)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		if (string.Compare(((Page)(object)this).Request.RequestType, "POST", StringComparison.InvariantCultureIgnoreCase) != 0)
		{
			throw new SPException(SPResource.GetString("InvalidRequest", new object[0]));
		}
		base.OnLoad(ea);
		fields = ((List != null) ? List.Fields : m_ct.Fields);
		AssociationOnLoad(ea);
		if (((Page)(object)this).Request.Params["IsPostBack"] == null)
		{
			if (m_assocTemplate == null)
			{
				m_formData = (string)m_baseTemplate["Association_Data"];
			}
			else
			{
				m_formData = (string)m_assocTemplate["Instantiation_Data"];
			}
			if (string.IsNullOrEmpty(m_formData))
			{
				m_formData = null;
			}
			if (m_assocTemplate != null)
			{
				string associationData = m_assocTemplate.AssociationData;
				XmlDocument xmlDocument = new XmlDocument();
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				XmlNode xmlNode = null;
				string text = null;
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(associationData)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				xmlNamespaceManager.AddNamespace("my", "http://schemas.microsoft.com/office/infopath/2003/myXSD");
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:StatusField", xmlNamespaceManager);
				StrStatusField = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:InitialState", xmlNamespaceManager);
				StrInitialState = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:MiddleState", xmlNamespaceManager);
				StrMiddleState = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:FinalState", xmlNamespaceManager);
				StrFinalState = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageText", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					CustomMessageText.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageText2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					CustomMessageText2.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageTextBody", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					CustomMessageTextBody.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageTextBody2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					CustomMessageTextBody2.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageField", xmlNamespaceManager);
				StrCustomMessageField = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageField2", xmlNamespaceManager);
				StrCustomMessageField2 = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFCustomMessage", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					AddLFCustomMessage.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFCustomMessage2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					AddLFCustomMessage2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFCustomMessageBody", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					AddLFCustomMessageBody.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFCustomMessageBody2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					AddLFCustomMessageBody2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:InsertLinkToListItem", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					InsertLinkToListItem.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:InsertLinkToListItem2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					InsertLinkToListItem2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageBodyField", xmlNamespaceManager);
				StrCustomMessageBodyField = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomMessageBodyField2", xmlNamespaceManager);
				StrCustomMessageBodyField2 = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:ToText", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					ToText.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:ToText2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					ToText2.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFDueDate", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					AddLFDueDate.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFDueDate2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					AddLFDueDate2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:DueDateField", xmlNamespaceManager);
				StrDueDateField = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:DueDateField2", xmlNamespaceManager);
				StrDueDateField2 = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFAT", xmlNamespaceManager);
				StrAddLFAT = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AddLFAT2", xmlNamespaceManager);
				StrAddLFAT2 = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AssignedToField", xmlNamespaceManager);
				StrAssignedToField = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:AssignedToField2", xmlNamespaceManager);
				StrAssignedToField2 = xmlNode.InnerText;
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomAssignedTo", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					CustomAssignedTo.CommaSeparatedAccounts = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:CustomAssignedTo2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					CustomAssignedTo2.CommaSeparatedAccounts = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:SendEmailCheck", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					SendEmailCheck.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:SendEmailCheck2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					SendEmailCheck2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:ToTextCheck", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					ToTextCheck.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:ToTextCheck2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					ToTextCheck2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:SubjectTextCheck", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					SubjectTextCheck.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:SubjectTextCheck2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					SubjectTextCheck2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:BodyTextCheck", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					BodyTextCheck.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:BodyTextCheck2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					BodyTextCheck2.Checked = bool.TrueString.Equals(text);
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:SubjectText", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					SubjectText.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:SubjectText2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					SubjectText2.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:BodyText", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					BodyText.Text = text;
				}
				xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:BodyText2", xmlNamespaceManager);
				text = xmlNode.InnerText;
				if (!string.IsNullOrEmpty(text))
				{
					BodyText2.Text = text;
				}
			}
		}
		PreservePostbackParameters();
	}

	public void ButtonCancel_OnClick(object sender, EventArgs e)
	{
		((Page)(object)this).Response.Redirect(((UnsecuredLayoutsPageBase)this).Web.Lists[SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "List").Value].DefaultViewUrl);
	}

	public void ButtonSubmit_OnClick(object sender, EventArgs e)
	{
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Expected O, but got Unknown
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Expected O, but got Unknown
		if (((Page)(object)this).IsPostBack && ((Control)(object)this).Page.IsValid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			PickerEntity val = null;
			string value = null;
			string text = null;
			xmlTextWriter.WriteStartElement("my", "myFields", "http://schemas.microsoft.com/office/infopath/2003/myXSD");
			xmlTextWriter.WriteAttributeString("xmlns", "xhtml", null, "http://www.w3.org/1999/xhtml");
			xmlTextWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			xmlTextWriter.WriteAttributeString("xmlns", "aml", null, "http://schemas.microsoft.com/aml/2001/core");
			xmlTextWriter.WriteAttributeString("xmlns", "dt", null, "uuid:C2F41010-65B3-11d1-A29F-00AA00C14882");
			xmlTextWriter.WriteAttributeString("xmlns", "o", null, "urn:schemas-microsoft-com:office:office");
			xmlTextWriter.WriteAttributeString("xmlns", "o12", null, "http://schemas.microsoft.com/office/2004/7/core");
			xmlTextWriter.WriteAttributeString("xmlns", "w10", null, "urn:schemas-microsoft-com:office:word");
			xmlTextWriter.WriteAttributeString("xmlns", "v", null, "urn:schemas-microsoft-com:vml");
			xmlTextWriter.WriteAttributeString("xmlns", "w12", null, "http://schemas.microsoft.com/office/word/2004/6/wordml");
			xmlTextWriter.WriteAttributeString("xmlns", "wx", null, "http://schemas.microsoft.com/office/word/2003/auxHint");
			xmlTextWriter.WriteAttributeString("xmlns", "w", null, "http://schemas.microsoft.com/office/word/2003/wordml");
			xmlTextWriter.WriteAttributeString("xmlns", "sl", null, "http://schemas.microsoft.com/schemaLibrary/2003/core");
			xmlTextWriter.WriteAttributeString("xmlns", "dfs", null, "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
			xmlTextWriter.WriteAttributeString("xmlns", "tns", null, "http://schemas.microsoft.com/sharepoint/soap/workflow/");
			xmlTextWriter.WriteAttributeString("xmlns", "s1", null, "http://microsoft.com/wsdl/types/");
			xmlTextWriter.WriteAttributeString("xmlns", "z", null, "#RowsetSchema");
			xmlTextWriter.WriteAttributeString("xmlns", "xd", null, "http://schemas.microsoft.com/office/infopath/2003");
			xmlTextWriter.WriteElementString("ItemChangeStop", "http://schemas.microsoft.com/office/infopath/2003/myXSD", "false");
			xmlTextWriter.WriteElementString("StatusField", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["StatusField"]);
			xmlTextWriter.WriteElementString("InitialState", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["InitialState"]);
			xmlTextWriter.WriteElementString("MiddleState", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["MiddleState"]);
			xmlTextWriter.WriteElementString("FinalState", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["FinalState"]);
			xmlTextWriter.WriteElementString("CustomMessageText", "http://schemas.microsoft.com/office/infopath/2003/myXSD", CustomMessageText.Text);
			xmlTextWriter.WriteElementString("AddLFCustomMessage", "http://schemas.microsoft.com/office/infopath/2003/myXSD", AddLFCustomMessage.Checked.ToString());
			xmlTextWriter.WriteElementString("CustomMessageField", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["CustomMessageField"]);
			xmlTextWriter.WriteElementString("CustomMessageTextBody", "http://schemas.microsoft.com/office/infopath/2003/myXSD", CustomMessageTextBody.Text);
			xmlTextWriter.WriteElementString("AddLFCustomMessageBody", "http://schemas.microsoft.com/office/infopath/2003/myXSD", AddLFCustomMessageBody.Checked.ToString());
			xmlTextWriter.WriteElementString("CustomMessageBodyField", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["CustomMessageBodyField"]);
			xmlTextWriter.WriteElementString("InsertLinkToListItem", "http://schemas.microsoft.com/office/infopath/2003/myXSD", InsertLinkToListItem.Checked.ToString());
			xmlTextWriter.WriteElementString("AddLFDueDate", "http://schemas.microsoft.com/office/infopath/2003/myXSD", AddLFDueDate.Checked.ToString());
			xmlTextWriter.WriteElementString("DueDateField", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["DueDateField"]);
			xmlTextWriter.WriteElementString("AddLFAT", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["AddLFAT"]);
			xmlTextWriter.WriteElementString("AssignedToField", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["AssignedToField"]);
			if (((EntityEditor)CustomAssignedTo).ResolvedEntities.Count > 0)
			{
				val = (PickerEntity)((EntityEditor)CustomAssignedTo).ResolvedEntities[0];
				value = val.Key;
			}
			xmlTextWriter.WriteElementString("CustomAssignedTo", "http://schemas.microsoft.com/office/infopath/2003/myXSD", value);
			value = null;
			xmlTextWriter.WriteElementString("SendEmailCheck", "http://schemas.microsoft.com/office/infopath/2003/myXSD", SendEmailCheck.Checked.ToString());
			xmlTextWriter.WriteElementString("ToTextCheck", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ToTextCheck.Checked.ToString());
			xmlTextWriter.WriteElementString("ToText", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ToText.Text);
			xmlTextWriter.WriteElementString("SubjectTextCheck", "http://schemas.microsoft.com/office/infopath/2003/myXSD", SubjectTextCheck.Checked.ToString());
			xmlTextWriter.WriteElementString("SubjectText", "http://schemas.microsoft.com/office/infopath/2003/myXSD", SubjectText.Text);
			xmlTextWriter.WriteElementString("BodyTextCheck", "http://schemas.microsoft.com/office/infopath/2003/myXSD", BodyTextCheck.Checked.ToString());
			xmlTextWriter.WriteElementString("BodyText", "http://schemas.microsoft.com/office/infopath/2003/myXSD", BodyText.Text);
			xmlTextWriter.WriteElementString("CustomMessageText2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", CustomMessageText2.Text);
			xmlTextWriter.WriteElementString("AddLFCustomMessage2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", AddLFCustomMessage2.Checked.ToString());
			xmlTextWriter.WriteElementString("CustomMessageField2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["CustomMessageField2"]);
			xmlTextWriter.WriteElementString("CustomMessageTextBody2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", CustomMessageTextBody2.Text);
			xmlTextWriter.WriteElementString("AddLFCustomMessageBody2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", AddLFCustomMessageBody2.Checked.ToString());
			xmlTextWriter.WriteElementString("CustomMessageBodyField2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["CustomMessageBodyField2"]);
			xmlTextWriter.WriteElementString("InsertLinkToListItem2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", InsertLinkToListItem2.Checked.ToString());
			xmlTextWriter.WriteElementString("AddLFDueDate2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", AddLFDueDate2.Checked.ToString());
			xmlTextWriter.WriteElementString("DueDateField2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["DueDateField2"]);
			xmlTextWriter.WriteElementString("AddLFAT2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["AddLFAT2"]);
			xmlTextWriter.WriteElementString("AssignedToField2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ((Page)(object)this).Request.Params["AssignedToField2"]);
			if (((EntityEditor)CustomAssignedTo2).ResolvedEntities.Count > 0)
			{
				val = (PickerEntity)((EntityEditor)CustomAssignedTo2).ResolvedEntities[0];
				value = val.Key;
			}
			xmlTextWriter.WriteElementString("CustomAssignedTo2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", value);
			xmlTextWriter.WriteElementString("SendEmailCheck2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", SendEmailCheck2.Checked.ToString());
			xmlTextWriter.WriteElementString("ToTextCheck2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ToTextCheck2.Checked.ToString());
			xmlTextWriter.WriteElementString("ToText2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", ToText2.Text);
			xmlTextWriter.WriteElementString("SubjectTextCheck2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", SubjectTextCheck2.Checked.ToString());
			xmlTextWriter.WriteElementString("SubjectText2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", SubjectText2.Text);
			xmlTextWriter.WriteElementString("BodyTextCheck2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", BodyTextCheck2.Checked.ToString());
			xmlTextWriter.WriteElementString("BodyText2", "http://schemas.microsoft.com/office/infopath/2003/myXSD", BodyText2.Text);
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			m_formData = stringBuilder.ToString();
			PerformAssociation();
			text = ((List == null) ? ("ManageContentType.aspx" + m_strQueryParams) : ((UnsecuredLayoutsPageBase)this).Web.Lists[SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "List").Value].DefaultViewUrl);
			((Page)(object)this).Response.Redirect(text);
		}
	}
}
