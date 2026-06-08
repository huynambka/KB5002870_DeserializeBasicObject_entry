using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocSetSettings : LayoutsPageBase
{
	private const int _maxNewDefaultDocs = 10;

	private const string strBreadcrumb = "<a href='{0}'>{1}</a>";

	protected Label lbTitle;

	protected Label lblBreadcrumb;

	protected GroupedItemPicker Picker;

	protected Repeater rptSharedFields;

	protected Repeater rptDefaultContent;

	protected Repeater rptNewDefaultContent;

	protected GroupedItemPicker FldsPicker;

	protected CheckBox chkAddSetName;

	protected InputFormSection idDefaultContent;

	protected InputFormSection idWelcomePageColumns;

	protected InputFormSection idWelcomePageView;

	protected DropDownList DropDownListViews;

	protected InputFormSection idWelcomePage;

	protected HyperLink lnkWelcomePage;

	protected Label lblWelcomePageWarning;

	protected Label lblWelcomePagePushdown;

	protected CheckBox chkPushdownWelcomepage;

	protected RadioButton RadPushDownYes;

	protected InputFormSection PushDownSection;

	private SPWeb m_web;

	private SPList m_list;

	private SPContentType m_ctype;

	private DocumentSetTemplate m_docsetTemplate;

	private AllowedContentTypeCollection allowedCTs;

	private WelcomePageFieldCollection welcomePageFields;

	private DataTable dtSharedFields;

	private DataTable dtDefaultContent;

	private DataTable dtNewDefaultContent;

	private static Guid s_guidUseSPResourcePath = new Guid("{90FE162B-71D7-46BE-9E0E-E0972FD39B7F}");

	public override string PageToRedirectOnCancel => PageToGoBackTo;

	internal string PageToGoBackTo
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ManageContentType.aspx?");
			string value = SPHttpUtility.UrlKeyValueEncode(((object)m_ctype.Id/*cast due to .constrained prefix*/).ToString());
			stringBuilder.Append("ctype=");
			stringBuilder.Append(value);
			if (m_list != null)
			{
				string value2 = SPHttpUtility.UrlKeyValueEncode(m_list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
				stringBuilder.Append("&List=");
				stringBuilder.Append(value2);
			}
			return stringBuilder.ToString();
		}
	}

	internal bool IsSiteCT
	{
		get
		{
			if (m_list != null)
			{
				return false;
			}
			return true;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		((SPSecurableObject)m_web).CheckPermissions((SPBasePermissions)4096);
		string text = ((Page)this).Request.QueryString["List"];
		if (!string.IsNullOrEmpty(text))
		{
			m_list = m_web.Lists[new Guid(text)];
		}
		string text2 = ((Page)this).Request.QueryString["ctype"];
		if (string.IsNullOrEmpty(text2))
		{
			throw new ArgumentNullException("ctype");
		}
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(text2);
		if (m_list == null)
		{
			((Control)(object)idWelcomePageView).Visible = false;
			((SPSecurableObject)m_web).CheckPermissions((SPBasePermissions)2048);
			m_ctype = m_web.ContentTypes[val];
		}
		else
		{
			((SPSecurableObject)m_list).CheckPermissions((SPBasePermissions)2048);
			m_ctype = m_list.ContentTypes[val];
			foreach (SPView item in (SPBaseCollection)m_list.Views)
			{
				SPView val2 = item;
				if (!val2.Hidden && val2.Type == "HTML" && !val2.PersonalView)
				{
					DropDownListViews.Items.Add(new ListItem(val2.Title, val2.ID.ToString()));
				}
			}
		}
		m_docsetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(m_ctype);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string defaultViewSelection = null;
			if (m_list != null)
			{
				defaultViewSelection = ((m_docsetTemplate.WelcomePageView == null) ? m_list.DefaultView.ID.ToString() : m_docsetTemplate.WelcomePageView.ID.ToString());
			}
			SetDefaultViewSelection(defaultViewSelection);
		}
		string text3 = "";
		if (SPUtility.ContextCompatibilityLevel == 14 && lbTitle != null)
		{
			string format = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetSettings_Title, CultureInfo.CurrentUICulture);
			lbTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { m_ctype.Name }));
		}
		text3 = ((!IsSiteCT) ? (HttpContext.GetGlobalResourceObject("wss", "managecontenttype_list_sitemaptitle", CultureInfo.CurrentUICulture) as string) : (HttpContext.GetGlobalResourceObject("wss", "managecontenttype_site_sitemaptitle", CultureInfo.CurrentUICulture) as string));
		if (lblBreadcrumb != null)
		{
			lblBreadcrumb.Text = string.Format(CultureInfo.InvariantCulture, "<a href='{0}'>{1}</a>", new object[2] { PageToGoBackTo, text3 });
		}
		StringBuilder stringBuilder = new StringBuilder(m_web.Url);
		if (m_web.Url[m_web.Url.Length - 1] != '/')
		{
			stringBuilder.Append("/");
		}
		stringBuilder.AppendFormat("{0}/{1}", m_ctype.ResourceFolder.Url, DocumentSetTemplate.GetWelcomePageName(m_ctype.Id));
		lnkWelcomePage.NavigateUrl = stringBuilder.ToString();
		allowedCTs = m_docsetTemplate.AllowedContentTypes;
		OnLoadAllowedContentTypes();
		OnLoadDefaultContent();
		OnLoadSharedFields();
		OnLoadWelcomePageFields();
		if (m_list != null)
		{
			((Control)(object)PushDownSection).Visible = false;
			lblWelcomePageWarning.Visible = false;
			lblWelcomePagePushdown.Visible = false;
			chkPushdownWelcomepage.Visible = false;
			string text4 = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.docsetsettings_welcomepage_description_list, CultureInfo.CurrentUICulture);
			idWelcomePage.Description = SPHttpUtility.HtmlEncode(text4);
		}
		if (((SPContentTypeId)(ref val)).IsChildOf(DlcContentTypeIds.VideoSet))
		{
			if (idDefaultContent != null)
			{
				((Control)(object)idDefaultContent).Visible = false;
			}
			if (idWelcomePageColumns != null)
			{
				((Control)(object)idWelcomePageColumns).Visible = false;
			}
		}
	}

	protected void SetDefaultViewSelection(string viewId)
	{
		if (string.IsNullOrEmpty(viewId))
		{
			return;
		}
		for (int i = 0; i < DropDownListViews.Items.Count; i++)
		{
			if (viewId.Equals(DropDownListViews.Items[i].Value, StringComparison.OrdinalIgnoreCase))
			{
				DropDownListViews.SelectedIndex = i;
				break;
			}
		}
	}

	protected void DefaultDocs_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		foreach (RepeaterItem item in rptDefaultContent.Items)
		{
			CheckBox checkBox = (CheckBox)FindControlDeep(item, "chkDelete");
			if (!checkBox.Checked)
			{
				Label label = (Label)FindControlDeep(item, "lbDocName");
				string text = label.Text;
				if (hashtable.ContainsKey(text))
				{
					args.IsValid = false;
					return;
				}
				hashtable.Add(text, text);
			}
		}
		foreach (RepeaterItem item2 in rptNewDefaultContent.Items)
		{
			CheckBox checkBox2 = (CheckBox)FindControlDeep(item2, "chkDelete");
			if (checkBox2.Checked)
			{
				continue;
			}
			HtmlInputFile htmlInputFile = (HtmlInputFile)FindControlDeep(item2, "UploadedFile");
			string value = htmlInputFile.Value;
			string leafName = GetLeafName(value);
			if (string.IsNullOrEmpty(leafName))
			{
				continue;
			}
			if (hashtable.ContainsKey(leafName))
			{
				args.IsValid = false;
				return;
			}
			hashtable.Add(leafName, leafName);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				continue;
			}
			HtmlInputText htmlInputText = (HtmlInputText)FindControlDeep(item2, "FilePath");
			if (htmlInputText == null)
			{
				continue;
			}
			string value2 = htmlInputText.Value;
			string[] array = value2.Split('/');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (!string.IsNullOrWhiteSpace(text2) && !SPUrlUtility.IsLegalFileName(SPContext.Current.Web, text2))
				{
					args.IsValid = false;
					return;
				}
			}
		}
		args.IsValid = true;
	}

	protected void Update(object o, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Invalid comparison between Unknown and I4
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (!((Page)this).IsValid)
		{
			return;
		}
		bool flag = false;
		flag |= OnUpdateWelcomePageView();
		flag |= RemoveDefaultContent();
		flag |= OnUpdateAllowedContentTypes();
		flag |= OnUpdateSharedFields();
		flag |= AddNewDefaultContent();
		flag |= OnUpdateWelcomePageFields();
		flag |= chkPushdownWelcomepage.Checked;
		string text = "ManageContentType.aspx?" + ((m_list == null) ? "" : ("List=" + m_list.ID.ToString("B") + "&")) + "ctype=" + ((object)m_ctype.Id/*cast due to .constrained prefix*/).ToString();
		string text2 = ((Page)this).Request.QueryString["Source"];
		if (!string.IsNullOrEmpty(text2))
		{
			text = text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
		}
		bool flag2 = RadPushDownYes.Checked & (m_list == null);
		if (flag || flag2)
		{
			bool flag3 = true;
			SPFile val = null;
			if (chkPushdownWelcomepage.Checked)
			{
				try
				{
					val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocSetSettings.UpdateKillSwitchId")) ? ContentIterator.GetFileInFolder(m_ctype.ResourceFolder, DocumentSetTemplate.GetWelcomePageName(m_ctype.Id)) : ContentIterator.GetFileInFolder(m_ctype.ResourceFolder, DocumentSetTemplate.GetWelcomePagePath(m_ctype.Id)));
					if ((int)val.CheckOutType == 2)
					{
						val.CheckOut();
						val.CheckIn(string.Empty);
					}
					else
					{
						flag3 = false;
					}
				}
				catch (ArgumentOutOfRangeException)
				{
				}
				catch (SPFileCheckOutException)
				{
					flag3 = false;
				}
			}
			if (flag2)
			{
				SPLongOperation val2 = new SPLongOperation((Page)(object)this);
				try
				{
					val2.Begin();
					m_docsetTemplate.Update(flag2);
					if (!flag3)
					{
						string text3 = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.docsetsettings_welcomepage_pushdown_error, CultureInfo.CurrentUICulture);
						throw new SPFileCheckOutException(val, text3, 1, (SPFileCheckOutExceptionType)2);
					}
					val2.End(text, (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
					return;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			m_docsetTemplate.Update(flag2);
			if (m_list != null)
			{
				DocumentSet.ProvisionListForDocSet(m_list, m_docsetTemplate);
			}
			SPUtility.Redirect(text, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect(text, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private static string GetPickerAllGroupDescription(SPContentType ct)
	{
		string text = ct.Description;
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString(CultureInfo.CurrentCulture, "PickerNoDescription", new object[0]);
		}
		return text + "\n\n" + SPResource.GetString(CultureInfo.CurrentCulture, "PickerGroup", new object[0]) + ": " + ct.Group;
	}

	private void OnLoadAllowedContentTypes()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		string text = SPResource.GetString(CultureInfo.CurrentCulture, "AllContentTypesGroup", new object[0]);
		allowedCTs = m_docsetTemplate.AllowedContentTypes;
		Hashtable hashtable = new Hashtable();
		SPContentTypeCollection availableContentTypes = m_web.AvailableContentTypes;
		foreach (SPContentType item in (SPBaseCollection)availableContentTypes)
		{
			SPContentType val = item;
			if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel == 14)
			{
				SPContentTypeId id = val.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Folder))
				{
					continue;
				}
			}
			if (val.Id == SPBuiltInContentTypeId.Folder || val.Group == "_Hidden")
			{
				continue;
			}
			SPContentTypeId id2 = val.Id;
			if (((SPContentTypeId)(ref id2)).IsChildOf(DocumentSetTemplate.Id))
			{
				continue;
			}
			SPContentTypeId id3 = val.Id;
			if (((SPContentTypeId)(ref id3)).IsChildOf(SPBuiltInContentTypeId.UntypedDocument))
			{
				continue;
			}
			SPContentTypeId id4 = val.Id;
			if (((SPContentTypeId)(ref id4)).IsChildOf(SPBuiltInContentTypeId.WikiDocument))
			{
				continue;
			}
			SPContentTypeId id5 = val.Id;
			if (!((SPContentTypeId)(ref id5)).IsChildOf(SPBuiltInContentTypeId.Document))
			{
				SPContentTypeId id6 = val.Id;
				if (!((SPContentTypeId)(ref id6)).IsChildOf(SPBuiltInContentTypeId.Folder))
				{
					continue;
				}
			}
			if (DocumentSet.IsShadowContentType(val))
			{
				continue;
			}
			foreach (SPContentTypeId allowedCT in allowedCTs)
			{
				if (allowedCT == val.Id)
				{
					hashtable[(object)allowedCT] = val.Name;
					break;
				}
			}
			string text2 = val.Group;
			if (val.Group == null || val.Group.Length == 0)
			{
				text2 = SPResource.GetString(CultureInfo.CurrentCulture, "CustomContentTypesGroup", new object[0]);
			}
			string name = val.Name;
			Picker.AddItem(((object)val.Id/*cast due to .constrained prefix*/).ToString(), name, GetPickerAllGroupDescription(val), text2);
			Picker.AddItem(((object)val.Id/*cast due to .constrained prefix*/).ToString(), name, GetPickerAllGroupDescription(val), text);
		}
		foreach (SPContentTypeId allowedCT2 in allowedCTs)
		{
			Picker.AddSelectedItem(((object)allowedCT2/*cast due to .constrained prefix*/).ToString(), (string)hashtable[(object)allowedCT2]);
		}
		Picker.Comparer = new ChoiceComparerWithDefaultGroup(text);
	}

	private bool OnUpdateAllowedContentTypes()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		ICollection selectedIds = Picker.SelectedIds;
		allowedCTs = m_docsetTemplate.AllowedContentTypes;
		List<SPContentTypeId> list = new List<SPContentTypeId>();
		SPContentTypeId val2 = default(SPContentTypeId);
		foreach (SPContentTypeId allowedCT in allowedCTs)
		{
			bool flag2 = false;
			foreach (string item in selectedIds)
			{
				((SPContentTypeId)(ref val2))._002Ector(item);
				if (allowedCT == val2)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				list.Add(allowedCT);
			}
		}
		List<SPContentTypeId> list2 = new List<SPContentTypeId>();
		SPContentTypeId val3 = default(SPContentTypeId);
		foreach (string item2 in selectedIds)
		{
			((SPContentTypeId)(ref val3))._002Ector(item2);
			bool flag3 = false;
			foreach (SPContentTypeId allowedCT2 in allowedCTs)
			{
				if (allowedCT2 == val3)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				list2.Add(val3);
			}
		}
		foreach (SPContentTypeId item3 in list2)
		{
			allowedCTs.Add(item3);
			flag = true;
		}
		flag |= UpdateDefaultContentCTs();
		foreach (SPContentTypeId item4 in list)
		{
			allowedCTs.Remove(item4);
			flag = true;
		}
		return flag;
	}

	private void OnLoadDefaultContent()
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		dtDefaultContent = new DataTable();
		dtDefaultContent.Locale = CultureInfo.InvariantCulture;
		dtDefaultContent.Columns.Add(new DataColumn("CTName", typeof(string)));
		dtDefaultContent.Columns.Add(new DataColumn("CTId", typeof(string)));
		dtDefaultContent.Columns.Add(new DataColumn("DocName", typeof(string)));
		dtDefaultContent.Columns.Add(new DataColumn("DocPath", typeof(string)));
		DefaultDocumentCollection defaultDocuments = m_docsetTemplate.DefaultDocuments;
		chkAddSetName.Checked = defaultDocuments.AddSetName;
		SPContentTypeCollection availableContentTypes = m_web.AvailableContentTypes;
		foreach (DefaultDocument item in defaultDocuments)
		{
			DataRow dataRow = dtDefaultContent.NewRow();
			dataRow["CTName"] = availableContentTypes[item.ContentTypeId].Name;
			dataRow["CTId"] = item.ContentTypeId;
			dataRow["DocName"] = item.Name;
			dataRow["DocPath"] = item.FolderPath.DecodedUrl;
			dtDefaultContent.Rows.Add(dataRow);
		}
		rptDefaultContent.DataSource = dtDefaultContent;
		rptDefaultContent.DataBind();
		foreach (RepeaterItem item2 in rptDefaultContent.Items)
		{
			Label label = (Label)FindControlDeep(item2, "lbDocName");
			Label label2 = (Label)FindControlDeep(item2, "lbDocPath");
			HtmlSelect htmlSelect = (HtmlSelect)FindControlDeep(item2, "selAllowedCTs");
			string text = SPHttpUtility.HtmlEncode((string)dtDefaultContent.Rows[item2.ItemIndex]["CTId"]);
			string text2 = SPHttpUtility.HtmlEncode((string)dtDefaultContent.Rows[item2.ItemIndex]["DocName"]);
			string text3 = SPHttpUtility.HtmlEncode((string)dtDefaultContent.Rows[item2.ItemIndex]["DocPath"]);
			label.Text = text2;
			label.ToolTip = text2;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				label2.Text = text3;
				label2.ToolTip = text3;
			}
			htmlSelect.Items.Clear();
			foreach (SPContentTypeId allowedCT in allowedCTs)
			{
				SPContentType val2 = availableContentTypes[allowedCT];
				htmlSelect.Items.Add(new ListItem(val2.Name, ((object)allowedCT/*cast due to .constrained prefix*/).ToString()));
				if (((object)allowedCT/*cast due to .constrained prefix*/).ToString() == text)
				{
					htmlSelect.SelectedIndex = htmlSelect.Items.Count - 1;
				}
			}
		}
		dtNewDefaultContent = new DataTable();
		dtNewDefaultContent.Locale = CultureInfo.InvariantCulture;
		dtNewDefaultContent.Columns.Add(new DataColumn("Index", typeof(int)));
		dtNewDefaultContent.Columns.Add(new DataColumn("CTName", typeof(string)));
		dtNewDefaultContent.Columns.Add(new DataColumn("DocName", typeof(string)));
		dtNewDefaultContent.Columns.Add(new DataColumn("DocPath", typeof(string)));
		for (int i = 0; i < 10; i++)
		{
			DataRow dataRow = dtNewDefaultContent.NewRow();
			dataRow["Index"] = i;
			dataRow["CTName"] = "";
			dataRow["DocName"] = "";
			dataRow["DocPath"] = "/";
			dtNewDefaultContent.Rows.Add(dataRow);
		}
		rptNewDefaultContent.DataSource = dtNewDefaultContent;
		rptNewDefaultContent.DataBind();
		foreach (RepeaterItem item3 in rptNewDefaultContent.Items)
		{
			HtmlSelect htmlSelect2 = (HtmlSelect)FindControlDeep(item3, "selAllowedCTs");
			HtmlInputHidden htmlInputHidden = (HtmlInputHidden)FindControlDeep(item3, "selCT");
			htmlSelect2.Items.Clear();
			bool flag = true;
			foreach (SPContentTypeId allowedCT2 in allowedCTs)
			{
				if (flag)
				{
					flag = false;
					htmlInputHidden.Value = ((object)allowedCT2/*cast due to .constrained prefix*/).ToString();
				}
				SPContentType val4 = availableContentTypes[allowedCT2];
				htmlSelect2.Items.Add(new ListItem(val4.Name, ((object)allowedCT2/*cast due to .constrained prefix*/).ToString()));
			}
		}
	}

	private bool RemoveDefaultContent()
	{
		bool result = false;
		DefaultDocumentCollection defaultDocuments = m_docsetTemplate.DefaultDocuments;
		foreach (RepeaterItem item in rptDefaultContent.Items)
		{
			CheckBox checkBox = (CheckBox)FindControlDeep(item, "chkDelete");
			if (checkBox.Checked)
			{
				string name = (string)dtDefaultContent.Rows[item.ItemIndex]["DocName"];
				defaultDocuments.Remove(name);
				result = true;
			}
		}
		return result;
	}

	private bool UpdateDefaultContentCTs()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		DefaultDocumentCollection defaultDocuments = m_docsetTemplate.DefaultDocuments;
		foreach (RepeaterItem item in rptDefaultContent.Items)
		{
			CheckBox checkBox = (CheckBox)FindControlDeep(item, "chkDelete");
			if (!checkBox.Checked)
			{
				HtmlInputHidden htmlInputHidden = (HtmlInputHidden)FindControlDeep(item, "selCT");
				if (!string.IsNullOrEmpty(htmlInputHidden.Value))
				{
					Label label = (Label)FindControlDeep(item, "lbDocName");
					flag |= defaultDocuments.ChangeContentTypeForDocument(label.Text, new SPContentTypeId(htmlInputHidden.Value));
				}
			}
		}
		return flag;
	}

	private bool AddNewDefaultContent()
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		DefaultDocumentCollection defaultDocuments = m_docsetTemplate.DefaultDocuments;
		if (chkAddSetName.Checked != defaultDocuments.AddSetName)
		{
			defaultDocuments.AddSetName = chkAddSetName.Checked;
			flag = true;
		}
		foreach (RepeaterItem item in rptNewDefaultContent.Items)
		{
			CheckBox checkBox = (CheckBox)FindControlDeep(item, "chkDelete");
			if (checkBox.Checked)
			{
				continue;
			}
			HtmlInputFile htmlInputFile = (HtmlInputFile)FindControlDeep(item, "UploadedFile");
			HtmlInputHidden htmlInputHidden = (HtmlInputHidden)FindControlDeep(item, "selCT");
			HtmlInputText htmlInputText = (HtmlInputText)FindControlDeep(item, "FilePath");
			string value = htmlInputHidden.Value;
			string value2 = htmlInputFile.Value;
			string leafName = GetLeafName(value2);
			if (!string.IsNullOrEmpty(leafName))
			{
				HttpPostedFile postedFile = htmlInputFile.PostedFile;
				int contentLength = postedFile.ContentLength;
				byte[] array = new byte[contentLength];
				postedFile.InputStream.Read(array, 0, contentLength);
				string text = string.Empty;
				if (htmlInputText != null)
				{
					text = (htmlInputText.Value.EndsWith("/", StringComparison.Ordinal) ? htmlInputText.Value : (htmlInputText.Value + "/"));
					text = SPEncode.HtmlEncode(text);
				}
				text += leafName;
				defaultDocuments.Add(text, new SPContentTypeId(value), array);
				flag = true;
			}
		}
		if (flag)
		{
			SPUserEngagement.WriteLog("DocumentSetDefaultContentTypeUpdated", (Dictionary<string, object>)null);
		}
		return flag;
	}

	private void OnLoadSharedFields()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected O, but got Unknown
		dtSharedFields = new DataTable();
		dtSharedFields.Locale = CultureInfo.InvariantCulture;
		dtSharedFields.Columns.Add(new DataColumn("Name", typeof(string)));
		dtSharedFields.Columns.Add(new DataColumn("Id", typeof(string)));
		dtSharedFields.Columns.Add(new DataColumn("Description", typeof(string)));
		foreach (SPField item in (SPBaseCollection)m_ctype.Fields)
		{
			SPField val = item;
			if (val.ShowInVersionHistory && !val.Hidden && !val.ReadOnlyField && (!val.ShowInEditForm.HasValue || val.ShowInEditForm != false) && (!val.ShowInNewForm.HasValue || val.ShowInNewForm != false) && !(val.FieldValueType == null) && !(val is SPBusinessDataField))
			{
				DataRow dataRow = dtSharedFields.NewRow();
				dataRow["Name"] = val.Title;
				dataRow["Id"] = val.Id;
				dataRow["Description"] = val.Description;
				dtSharedFields.Rows.Add(dataRow);
			}
		}
		rptSharedFields.DataSource = dtSharedFields;
		rptSharedFields.DataBind();
		SharedFieldCollection sharedFields = m_docsetTemplate.SharedFields;
		foreach (RepeaterItem item2 in rptSharedFields.Items)
		{
			CheckBox checkBox = (CheckBox)FindControlDeep(item2, "chkSyncField");
			Label label = (Label)FindControlDeep(item2, "lbColumnName");
			string text = SPHttpUtility.HtmlEncode((string)dtSharedFields.Rows[item2.ItemIndex]["Name"]);
			checkBox.Text = SPHttpUtility.HtmlEncode(string.Empty);
			checkBox.ToolTip = text;
			label.Text = text;
			if (((Control)(object)this).Page.IsPostBack)
			{
				continue;
			}
			bool flag = false;
			foreach (SPField item3 in sharedFields)
			{
				SPField val2 = item3;
				if (val2.Id == new Guid((string)dtSharedFields.Rows[item2.ItemIndex]["Id"]))
				{
					flag = true;
					break;
				}
			}
			checkBox.Checked = flag;
		}
	}

	private bool OnUpdateSharedFields()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		bool result = false;
		SharedFieldCollection sharedFields = m_docsetTemplate.SharedFields;
		List<SPField> list = new List<SPField>();
		List<SPField> list2 = new List<SPField>();
		foreach (RepeaterItem item2 in rptSharedFields.Items)
		{
			CheckBox checkBox = (CheckBox)FindControlDeep(item2, "chkSyncField");
			Guid guid = new Guid((string)dtSharedFields.Rows[item2.ItemIndex]["Id"]);
			bool flag = false;
			SPField item = null;
			foreach (SPField item3 in sharedFields)
			{
				SPField val = item3;
				if (val.Id == guid)
				{
					flag = true;
					item = val;
					break;
				}
			}
			if (flag)
			{
				if (!checkBox.Checked)
				{
					list.Add(item);
				}
			}
			else if (checkBox.Checked)
			{
				item = m_ctype.Fields[guid];
				list2.Add(item);
			}
		}
		foreach (SPField item4 in list)
		{
			sharedFields.Remove(item4);
			result = true;
		}
		foreach (SPField item5 in list2)
		{
			sharedFields.Add(item5);
			result = true;
		}
		return result;
	}

	private void OnLoadWelcomePageFields()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		welcomePageFields = m_docsetTemplate.WelcomePageFields;
		foreach (SPField item in (SPBaseCollection)m_ctype.Fields)
		{
			SPField val = item;
			if (val.ShowInVersionHistory && !val.Hidden && (!val.ShowInDisplayForm.HasValue || val.ShowInDisplayForm != false) && !(val.StaticName == "DocumentSetDescription"))
			{
				string title = val.Title;
				FldsPicker.AddItem(val.Id.ToString(), title, val.Description, "onegroup");
				FldsPicker.AddItem(val.Id.ToString(), title, val.Description, "allgroup");
			}
		}
		foreach (SPField welcomePageField in welcomePageFields)
		{
			SPField val2 = welcomePageField;
			FldsPicker.AddSelectedItem(val2.Id.ToString(), val2.Title);
		}
		FldsPicker.Comparer = new ChoiceComparerWithDefaultGroup("allgroup");
	}

	private bool OnUpdateWelcomePageFields()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		ICollection selectedIds = FldsPicker.SelectedIds;
		welcomePageFields = m_docsetTemplate.WelcomePageFields;
		if (selectedIds.Count == welcomePageFields.Count)
		{
			IEnumerator enumerator = welcomePageFields.GetEnumerator();
			enumerator.Reset();
			if (enumerator.MoveNext())
			{
				foreach (string item in selectedIds)
				{
					if (((SPField)enumerator.Current).Id.ToString() != item)
					{
						flag = true;
						break;
					}
					if (!enumerator.MoveNext())
					{
						break;
					}
				}
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			welcomePageFields.Clear();
			foreach (string item2 in selectedIds)
			{
				welcomePageFields.Add(m_ctype.Fields[new Guid(item2)]);
			}
		}
		if (flag)
		{
			SPUserEngagement.WriteLog("DocumentSetWelcomePageColumnUpdated", (Dictionary<string, object>)null);
		}
		return flag;
	}

	private bool OnUpdateWelcomePageView()
	{
		if (m_list == null)
		{
			return false;
		}
		bool flag = false;
		SPView welcomePageView = m_docsetTemplate.WelcomePageView;
		string selectedValue = DropDownListViews.SelectedValue;
		if (welcomePageView != null)
		{
			if (!welcomePageView.ID.ToString().Equals(selectedValue, StringComparison.OrdinalIgnoreCase))
			{
				m_docsetTemplate.WelcomePageView = m_list.Views[new Guid(selectedValue)];
				flag = true;
			}
		}
		else if (!selectedValue.Equals(m_list.DefaultView.ID.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			m_docsetTemplate.WelcomePageView = m_list.Views[new Guid(selectedValue)];
			flag = true;
		}
		if (flag)
		{
			SPUserEngagement.WriteLog("DocumentSetWelcomePageViewUpdated", (Dictionary<string, object>)null);
		}
		return flag;
	}

	private Control FindControlDeep(Control ctrl, string id)
	{
		foreach (Control control3 in ctrl.Controls)
		{
			if (control3.ID == id)
			{
				return control3;
			}
			Control control2 = FindControlDeep(control3, id);
			if (control2 != null)
			{
				return control2;
			}
		}
		return null;
	}

	private static string GetLeafName(string s)
	{
		int num = s.LastIndexOf('\\');
		if (num >= 0)
		{
			return s.Substring(num + 1);
		}
		return s;
	}
}
