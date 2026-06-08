using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ChangeContentTypeOrderPage : LayoutsPageBase, IPostBackEventHandler
{
	protected Label lblPageTitle;

	protected Label lblPageDescription;

	protected Label lblSectionDescription;

	protected Repeater EditContentTypes;

	private SPList m_list;

	private SPFolder m_folder;

	private bool? m_IsInDocSet = null;

	protected SPList CurrentList
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (m_list == null)
			{
				m_list = SPContext.Current.List;
				if (m_list == null)
				{
					throw new SPException(SPResource.GetString("ListGone", new object[0]));
				}
			}
			return m_list;
		}
	}

	protected SPFolder CurrentFolder
	{
		get
		{
			if (m_folder == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
				if (value == null || value.Length == 0)
				{
					m_folder = CurrentList.RootFolder;
				}
				else if (!SPKillSwitch.IsActivated(new Guid("{5D2DC436-AF0A-4DC6-A75A-BFEEC0913B56}"), "09/05/2016", "Use SPResourcePath KillSwitch"))
				{
					m_folder = ((UnsecuredLayoutsPageBase)this).Web.GetFolder(SPResourcePath.FromDecodedUrl(value));
				}
				else
				{
					m_folder = ((UnsecuredLayoutsPageBase)this).Web.GetFolder(value);
				}
			}
			return m_folder;
		}
	}

	protected bool IsInDocset
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if (!m_IsInDocSet.HasValue)
			{
				SPListItem val = CurrentFolder.Item;
				while (val != null)
				{
					SPContentTypeId contentTypeId = val.ContentTypeId;
					if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(new SPContentTypeId("0x0120D520")))
					{
						break;
					}
					string url = val.Url;
					int num = url.LastIndexOf('/');
					if (num <= 0)
					{
						val = null;
						continue;
					}
					string text = url.Substring(0, num);
					val = (SPKillSwitch.IsActivated(new Guid("24E1C83D-28A0-4D60-9EBB-7EDE82CDCBD1"), "09/05/2016", "Use SPResourcePath KillSwitch") ? val.ParentList.ParentWeb.GetFolder(text).Item : val.ParentList.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(text)).Item);
				}
				m_IsInDocSet = val != null;
			}
			return m_IsInDocSet.Value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PrepareContent();
		}
	}

	private void PrepareContent()
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).ViewState["Version"] = CurrentList.Version;
		bool flag = false;
		string serverRelativeUrl = CurrentFolder.ServerRelativeUrl;
		if (serverRelativeUrl == CurrentList.RootFolderUrl)
		{
			flag = true;
		}
		bool flag2 = false;
		IList<SPContentType> list = CurrentFolder.UniqueContentTypeOrder;
		if (list == null)
		{
			flag2 = true;
			list = CurrentFolder.ContentTypeOrder;
		}
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Id", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Visible", typeof(bool)));
		dataTable.Columns.Add(new DataColumn("Order", typeof(int)));
		int num = 1;
		foreach (SPContentType item in list)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Id"] = ((object)item.Id/*cast due to .constrained prefix*/).ToString();
			dataRow["Name"] = item.Name;
			dataRow["Visible"] = true;
			dataRow["Order"] = num;
			dataTable.Rows.Add(dataRow);
			num++;
		}
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector("0x0120D520");
		foreach (SPContentType item2 in (SPBaseCollection)CurrentList.ContentTypes)
		{
			SPContentType val2 = item2;
			if (!val2.IsAllowedInContentTypeOrder)
			{
				continue;
			}
			if (IsInDocset)
			{
				SPContentTypeId id = val2.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(val))
				{
					continue;
				}
			}
			bool flag3 = false;
			foreach (SPContentType item3 in list)
			{
				if (val2.Id == item3.Id)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["Id"] = ((object)val2.Id/*cast due to .constrained prefix*/).ToString();
				dataRow2["Name"] = val2.Name;
				dataRow2["Visible"] = false;
				dataRow2["Order"] = num;
				dataTable.Rows.Add(dataRow2);
				num++;
			}
		}
		EditContentTypes.DataSource = dataTable;
		EditContentTypes.DataBind();
		string text = (flag ? "changecontenttypeorder_page_description_root" : ((!flag2) ? "changecontenttypeorder_page_description_unique" : "changecontenttypeorder_page_description_inherit"));
		lblPageDescription.Text = SPHttpUtility.NoEncode(((UnsecuredLayoutsPageBase)this).GetResourceString(text, new object[0]));
		if (flag)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				lblPageTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("changecontenttypeorder_pagetitle_root", new object[0]));
			}
			lblSectionDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("changecontenttypeorder_order_section_description", new object[0])) + "<br><br><b>" + SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("multipages_note_colon", new object[0])) + "</b> " + SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("changecontenttypeorder_order_section_description_root", new object[0]));
		}
		else
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				lblPageTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("changecontenttypeorder_pagetitle", new object[0]));
			}
			lblSectionDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("changecontenttypeorder_order_section_description", new object[0]));
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (RepeaterItem item4 in EditContentTypes.Items)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(item4.FindControl("Visible").ClientID);
			stringBuilder.Append("\"");
		}
		SPPageContentManager.RegisterArrayDeclaration(((Control)(object)this).Page, "VisibleCheckBoxes", stringBuilder.ToString());
	}

	private void Redirect()
	{
		SPUtility.Redirect("listedit.aspx?List=" + CurrentList.ID.ToString(), (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "InheritSettings")
		{
			CurrentFolder.UniqueContentTypeOrder = null;
			CurrentFolder.Update();
			Redirect();
			return;
		}
		if (eventArgument == "Update")
		{
			Update();
			return;
		}
		throw new InvalidOperationException();
	}

	protected void Update()
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (RepeaterItem item in EditContentTypes.Items)
		{
			if (((HtmlInputCheckBox)item.FindControl("Visible")).Checked)
			{
				num++;
			}
		}
		if (num == 0)
		{
			throw new InvalidOperationException();
		}
		SPContentTypeCollection contentTypes = CurrentList.ContentTypes;
		SPContentType[] array = (SPContentType[])(object)new SPContentType[num];
		int[] array2 = new int[num];
		int num2 = 0;
		foreach (RepeaterItem item2 in EditContentTypes.Items)
		{
			if (((HtmlInputCheckBox)item2.FindControl("Visible")).Checked)
			{
				string value = ((HtmlInputHidden)item2.FindControl("ContentTypeId")).Value;
				int order = ((ItemReorderer)item2.FindControl("Position")).Order;
				array[num2] = contentTypes[new SPContentTypeId(value)];
				array2[num2] = order;
				num2++;
			}
		}
		Array.Sort(array2, array);
		IList<SPContentType> contentTypeOrder = CurrentFolder.ContentTypeOrder;
		bool flag = false;
		if (contentTypeOrder.Count == array.Length)
		{
			num2 = 0;
			foreach (SPContentType item3 in contentTypeOrder)
			{
				if (item3.Id != array[num2].Id)
				{
					flag = true;
					break;
				}
				num2++;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			CurrentFolder.UniqueContentTypeOrder = array;
			CurrentFolder.Update();
		}
		Redirect();
	}
}
