using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class XlateWfAssocPage : WrkAssocPage
{
	private const int LISTTEMPLATETYPE_XLATE = 1301;

	private const string XLATELIST_FEATUREID = "29D85C25-170C-4df9-A641-12DB0B9D4130";

	private const string XLATE_WORKFLOW_TEMPLATEID = "b4154df4-cc53-4c4f-adef-1ecf0b7417f6";

	private const string VIEWSTATE_TLISTURL = "TListUrl";

	private const string VIEWSTATE_NEXTPAGEURL = "NextPageUrl";

	private const string WORKFLOWPARAM_XLATELIST = "TranslatorsList";

	private const string WORKFLOWPARAM_DUEDATE = "DueDate";

	private const string WORKFLOWPARAM_DUEDATEDAYS = "DueDateDays";

	private const string WORKFLOWPARAM_TASKDESCRIPTION = "TaskDescription";

	private const string WORKFLOWPARAM_MANUALLYINITIATED = "ManuallyInitiated";

	private const string WORKFLOWPARAM_STOPONBASEDOCCHANGE = "StopOnBaseDocChange";

	protected InputFormRadioButton RadioButtonExisting;

	protected InputFormRadioButton RadioButtonNew;

	protected DropDownList DropDownExistingLists;

	protected TextBox TextBoxNewList;

	protected InputFormCustomValidator NewListValidator;

	protected InputFormCustomValidator XlateListRequiredValidator;

	protected CheckBox CheckBoxOpenTList;

	protected CheckBox CheckBoxDueDateSet;

	protected TextBox TextBoxDueDateDays;

	protected InputFormCustomValidator DueDateDaysValidator;

	protected CheckBox CheckBoxStopWfOnDocChange;

	protected override void OnLoad(EventArgs ea)
	{
		base.OnLoad(ea);
		AssociationOnLoad(ea);
		if (!m_autoStartCreate && !m_autoStartChange)
		{
			CheckBoxDueDateSet.Checked = false;
			CheckBoxDueDateSet.Enabled = false;
		}
		if (((Page)(object)this).Request.Params["IsPostBack"] == null)
		{
			InitDropDownExistingLists();
			if (m_assocTemplate != null)
			{
				string associationData = m_assocTemplate.AssociationData;
				XmlDocument xmlDocument = new XmlDocument();
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				using (StringReader input = new StringReader(associationData))
				{
					XmlTextReader xmlTextReader = new XmlTextReader(input);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				xmlNamespaceManager.AddNamespace("my", "http://schemas.microsoft.com/office/infopath/2003/myXSD");
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/my:myFields/my:TranslatorsList", xmlNamespaceManager);
				string innerText = xmlNode.InnerText;
				try
				{
					SPList val = ((UnsecuredLayoutsPageBase)this).Web.Lists[innerText];
					DropDownExistingLists.SelectedValue = val.Title;
				}
				catch (ArgumentException)
				{
					if (DropDownExistingLists.Items.Count > 0)
					{
						DropDownExistingLists.SelectedIndex = 0;
					}
				}
				if (m_autoStartCreate || m_autoStartChange)
				{
					XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/my:myFields/my:DueDateDays", xmlNamespaceManager);
					string innerText2 = xmlNode2.InnerText;
					if (!string.IsNullOrEmpty(innerText2))
					{
						TextBoxDueDateDays.Text = innerText2;
						CheckBoxDueDateSet.Checked = true;
					}
				}
				XmlNode xmlNode3 = xmlDocument.SelectSingleNode("/my:myFields/my:StopOnBaseDocChange", xmlNamespaceManager);
				string innerText3 = xmlNode3.InnerText;
				if (!string.IsNullOrEmpty(innerText3))
				{
					CheckBoxStopWfOnDocChange.Checked = innerText3 == "true";
				}
			}
		}
		PreservePostbackParameters();
	}

	private void InitDropDownExistingLists()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		DropDownExistingLists.Items.Clear();
		foreach (SPList item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.Lists)
		{
			SPList val = item;
			if ((int)val.BaseTemplate == 1301)
			{
				DropDownExistingLists.Items.Add(new ListItem(val.Title, val.Title));
			}
		}
		if (DropDownExistingLists.Items.Count == 0)
		{
			((CheckBox)(object)RadioButtonNew).Checked = true;
			((CheckBox)(object)RadioButtonExisting).Checked = false;
			((WebControl)(object)RadioButtonExisting).Enabled = false;
			DropDownExistingLists.Enabled = false;
			TextBoxNewList.Text = GetLocStringDlc("XlateWfAssocPage_XlateListDefaultName");
		}
	}

	protected void XlateList_OnValidate(object source, ServerValidateEventArgs args)
	{
		if (args != null && ((Page)(object)this).Request.Params["IsPostBack"] != null)
		{
			if (((CheckBox)(object)RadioButtonExisting).Checked)
			{
				args.IsValid = !string.IsNullOrEmpty(DropDownExistingLists.SelectedValue);
			}
			else
			{
				args.IsValid = !string.IsNullOrEmpty(TextBoxNewList.Text);
			}
		}
	}

	protected void DueDateDays_OnValidate(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (!CheckBoxDueDateSet.Checked)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(args.Value, CultureInfo.InvariantCulture);
			if (num < 1 || num > 999)
			{
				args.IsValid = false;
			}
		}
		catch (FormatException)
		{
			args.IsValid = false;
		}
		catch (OverflowException)
		{
			args.IsValid = false;
		}
	}

	protected void ButtonCancel_OnClick(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder("AddWrkfl.aspx");
		stringBuilder.Append(m_strQueryParams);
		if (m_assocTemplate != null)
		{
			stringBuilder.Append("&TemplateID=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(m_assocTemplate.Id.ToString(null, CultureInfo.InvariantCulture)));
		}
		else
		{
			stringBuilder.Append("&BaseTemplateID=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("b4154df4-cc53-4c4f-adef-1ecf0b7417f6"));
		}
		SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void ButtonSubmit_OnClick(object sender, EventArgs e)
	{
		//IL_00ba: Expected O, but got Unknown
		if (!((Page)(object)this).IsPostBack || !((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string text = null;
		if (((CheckBox)(object)RadioButtonExisting).Checked)
		{
			text = DropDownExistingLists.SelectedValue;
		}
		else
		{
			string text2 = TextBoxNewList.Text;
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					SPList val = ((UnsecuredLayoutsPageBase)this).Web.Lists[text2];
					((BaseValidator)(object)NewListValidator).IsValid = val == null;
					((BaseValidator)(object)NewListValidator).ErrorMessage = GetLocStringDlc("XlateWfAssocPage_XlateListAlreadyExists");
					return;
				}
				catch (ArgumentException)
				{
					try
					{
						((UnsecuredLayoutsPageBase)this).Web.Lists.Add(text2, GetLocStringDlc("XlateWfAssocPage_XlateListNewDescription"), (string)null, "29D85C25-170C-4df9-A641-12DB0B9D4130", 1301, (string)null);
						text = text2;
					}
					catch (SPException ex2)
					{
						SPException ex3 = ex2;
						((BaseValidator)(object)NewListValidator).IsValid = false;
						((BaseValidator)(object)NewListValidator).ErrorMessage = ((Exception)(object)ex3).Message;
						return;
					}
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			((BaseValidator)(object)XlateListRequiredValidator).IsValid = false;
			return;
		}
		SPList val2 = ((UnsecuredLayoutsPageBase)this).Web.Lists[text];
		string value = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(val2.RootFolder.ServerRelativeUrl);
		string strDueDateDays = "";
		if (CheckBoxDueDateSet.Checked)
		{
			strDueDateDays = TextBoxDueDateDays.Text;
		}
		m_formData = ConstructXmlInstantiationData(val2.Title, strDueDateDays, CheckBoxStopWfOnDocChange.Checked);
		PerformAssociation();
		string defaultViewUrl = ((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(((Page)(object)this).Request.QueryString["List"])].DefaultViewUrl;
		if (((CheckBox)(object)RadioButtonNew).Checked && CheckBoxOpenTList.Checked)
		{
			((Control)(object)this).ViewState["TListUrl"] = value;
			((Control)(object)this).ViewState["NextPageUrl"] = defaultViewUrl;
		}
		else
		{
			SPUtility.Redirect(defaultViewUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}

	private static string ConstructXmlInstantiationData(string strXlatorList, string strDueDateDays, bool bStopOnBaseDocChange)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using StringWriter w = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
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
		xmlTextWriter.WriteStartElement("DueDate", "http://schemas.microsoft.com/office/infopath/2003/myXSD");
		xmlTextWriter.WriteAttributeString("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteStartElement("DueDateDays", "http://schemas.microsoft.com/office/infopath/2003/myXSD");
		if (string.IsNullOrEmpty(strDueDateDays))
		{
			xmlTextWriter.WriteAttributeString("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
		}
		else
		{
			xmlTextWriter.WriteString(strDueDateDays);
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteElementString("TaskDescription", "http://schemas.microsoft.com/office/infopath/2003/myXSD", "");
		xmlTextWriter.WriteElementString("TranslatorsList", "http://schemas.microsoft.com/office/infopath/2003/myXSD", strXlatorList);
		xmlTextWriter.WriteElementString("ManuallyInitiated", "http://schemas.microsoft.com/office/infopath/2003/myXSD", "");
		xmlTextWriter.WriteElementString("StopOnBaseDocChange", "http://schemas.microsoft.com/office/infopath/2003/myXSD", bStopOnBaseDocChange ? "true" : "false");
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		return stringBuilder.ToString();
	}

	protected string GetLocStringDlc(string strName)
	{
		return (string)((TemplateControl)(object)this).GetGlobalResourceObject("dlc", strName);
	}
}
