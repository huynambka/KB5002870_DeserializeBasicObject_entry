using System;
using System.Collections;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewMWSPage : WebAdminPageBase
{
	private const string KEY_LANGUAGE = "Language";

	private const int MAX_URLCHAR_DISPLAY = 50;

	private const string m_strListID = "List";

	private const string m_strItemID = "Item";

	private const string m_strShowLinkUI = "ShowLinkUI";

	private const string m_strUID = "UID";

	private const string m_strWorkspace = "Workspace";

	private const string m_strTitle = "Title";

	private const string m_strName = "Name";

	private const string m_strItemQuery = "<View ModerationType=\"Moderator\"><Query><Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\"> |0</Value></Eq></Where></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"fRecurrence\" /></ViewFields></View>";

	protected TextBox TxtCreateSubwebName;

	protected TextBox TxtCreateSubwebTitle;

	protected TextBox TxtCreateSubwebDescription;

	protected Button BtnCreateSubweb;

	protected DropDownList DdlCreateSubwebLCID;

	protected HtmlInputRadioButton RadCreateInheritedSubweb;

	protected HtmlInputRadioButton RadCreateUniqueSubweb;

	protected PlaceHolder PanelLanguage;

	protected HtmlInputRadioButton RadLinkMWS;

	protected HtmlInputRadioButton RadCreateMWS;

	protected DropDownList DdlMWSName;

	protected SPList m_list;

	private bool m_fShowLinkUI;

	private string m_listid;

	private string m_itemid;

	protected bool ShowLinkUI
	{
		get
		{
			return m_fShowLinkUI;
		}
		set
		{
			m_fShowLinkUI = value;
		}
	}

	private bool HasEvent
	{
		get
		{
			if (ListId != null)
			{
				return ItemId != null;
			}
			return false;
		}
	}

	private string ListId
	{
		get
		{
			return m_listid;
		}
		set
		{
			m_listid = value;
		}
	}

	private string ItemId
	{
		get
		{
			return m_itemid;
		}
		set
		{
			m_itemid = value;
		}
	}

	protected void PopulateMWSList(bool fRecur)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		SPWebCollection workspacesToLinkTo = SPMeeting.GetMeetingInformation(((UnsecuredLayoutsPageBase)this).Web).GetWorkspacesToLinkTo(fRecur);
		if (((SPBaseCollection)workspacesToLinkTo).Count <= 0)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Url", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Title", typeof(string)));
		foreach (SPWeb item in (SPBaseCollection)workspacesToLinkTo)
		{
			SPWeb val = item;
			DataRow dataRow = dataTable.NewRow();
			string text = val.Title;
			if (text == string.Empty)
			{
				text = val.Url;
			}
			if (text.Length > 50)
			{
				text = text.Substring(0, 49) + "...";
			}
			dataRow["Title"] = text;
			dataRow["Url"] = val.ServerRelativeUrl;
			dataTable.Rows.Add(dataRow);
			ShowLinkUI = true;
		}
		DdlMWSName.DataSource = dataTable;
		DdlMWSName.DataTextField = "Title";
		DdlMWSName.DataValueField = "Url";
		DdlMWSName.SelectedIndex = 0;
		DdlMWSName.DataBind();
		DdlMWSName.Enabled = false;
		if (ShowLinkUI)
		{
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "ShowLinkUI", "true");
		}
	}

	protected void PopulateLanguageDD()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPLanguageCollection installedLanguages = contextWeb.RegionalSettings.InstalledLanguages;
		SortedList sortedList = new SortedList();
		int count = ((SPBaseCollection)installedLanguages).Count;
		for (int i = 0; i < count; i++)
		{
			int lCID = installedLanguages[i].LCID;
			string displayName = installedLanguages[i].DisplayName;
			ListItem listItem = new ListItem(displayName, lCID.ToString());
			listItem.Selected = lCID == contextWeb.Language;
			sortedList.Add(displayName, listItem);
		}
		for (int j = 0; j < sortedList.Count; j++)
		{
			DdlCreateSubwebLCID.Items.Add((ListItem)sortedList.GetByIndex(j));
		}
		if (count == 1)
		{
			PanelLanguage.Visible = false;
			((Control)(object)this).ViewState["Language"] = uint.Parse(installedLanguages[0].LCID.ToString());
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		base.OnLoad(e);
		ListId = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)(object)this).Request, "List");
		ItemId = SPRequestParameterUtility.GetValueCheckType<int>(((Page)(object)this).Request, "Item");
		Guid guid = new Guid(ListId);
		m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid];
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_list;
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		int num = Math.Min(SPGlobal.MAX_LEAFNAME_LENGTH, SPGlobal.MAX_DIRNAME_LENGTH - ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl.Length);
		if (num < 0)
		{
			num = 0;
		}
		TxtCreateSubwebName.MaxLength = num;
		PopulateLanguageDD();
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824))
		{
			RadCreateUniqueSubweb.Checked = true;
			RadCreateInheritedSubweb.Checked = false;
			RadCreateInheritedSubweb.Disabled = true;
		}
		if (!HasEvent)
		{
			return;
		}
		try
		{
			int num2 = Convert.ToInt32(ItemId);
			SPQuery val = new SPQuery();
			val.IncludeMandatoryColumns = true;
			val.ViewXml = "<View ModerationType=\"Moderator\"><Query><Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\"> |0</Value></Eq></Where></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"fRecurrence\" /></ViewFields></View>".Replace("|0", num2.ToString());
			SPListItemCollection items = m_list.GetItems(val);
			SPListItem val2 = items[0];
			object obj = ((SPItem)val2)["Title"];
			if (obj != null)
			{
				TxtCreateSubwebTitle.Text = obj.ToString();
				TxtCreateSubwebName.Text = TxtCreateSubwebTitle.Text.Replace(";", "").Replace("'", "");
			}
			bool fRecur = (bool)((SPItem)val2)["fRecurrence"];
			PopulateMWSList(fRecur);
		}
		catch (Exception)
		{
			throw new SPException(SPResource.GetString("LinkToMeetingError", new object[0]));
		}
	}

	protected void BtnCreateSubweb_Click(object sender, EventArgs e)
	{
		string text = null;
		if (!HasEvent || !RadLinkMWS.Checked)
		{
			string text2 = TxtCreateSubwebName.Text.Trim();
			if (text2.Length > 1024)
			{
				text2 = text2.Substring(0, 1024);
			}
			uint num = ((!PanelLanguage.Visible) ? ((uint)((Control)(object)this).ViewState["Language"]) : uint.Parse(DdlCreateSubwebLCID.SelectedItem.Value));
			string text3 = null;
			SPWeb val = ((UnsecuredLayoutsPageBase)this).Web.Webs.Add(text2, (TxtCreateSubwebTitle.Text == "") ? null : TxtCreateSubwebTitle.Text.Trim(), (TxtCreateSubwebDescription.Text == "") ? null : TxtCreateSubwebDescription.Text.Trim(), num, text3, RadCreateUniqueSubweb.Checked, false);
			text = SPUtility.GetWebLayoutsFolder(val) + "templatepick.aspx";
			text = ((!HasEvent) ? (text + "?ID=2") : (text + ((Page)(object)this).Request.Url.Query + "&ID=2&Web=" + ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl));
			SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		else
		{
			string value = DdlMWSName.SelectedItem.Value;
			SPWeb val2 = ((UnsecuredLayoutsPageBase)this).Web.Site.OpenWeb(value);
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "List");
			int value3 = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "Item").Value;
			string value4 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FieldSource");
			string value5 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "CPLinkSource");
			text = SPMeeting.GetMeetingInformation(val2).LinkWithEvent(((UnsecuredLayoutsPageBase)this).Web, value2, value3, value4, value5);
			val2.Close();
			SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}
}
