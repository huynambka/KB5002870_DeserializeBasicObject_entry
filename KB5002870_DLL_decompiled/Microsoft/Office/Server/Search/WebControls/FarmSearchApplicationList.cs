using System;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("8909A391-0F3F-485e-A000-CE2289A39138")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:searchadmindashboardwebpart")]
public sealed class FarmSearchApplicationList : SearchAdminDashboardWebPart
{
	private SPGridView m_searchApplicationList;

	private DataTable m_searchApplicationData;

	private string SearchApplicationName = "SearchApplicationName";

	private string SearchApplicationUrl = "SearchApplicationUrl";

	protected override bool AllowPaging => false;

	protected override bool HasMorePages => false;

	protected override uint TotalPages => 1u;

	protected override void BindContentToTable(int pageNumber, Table contentTable)
	{
		contentTable.Attributes.Add("summary", WebPartPlatform.Current.GetLocResourceString(LocStringId.FarmSearchApplicationsWP_Title));
		int rowIndex = 0;
		TableRow tableRow = CreateTableRow(rowIndex);
		contentTable.Rows.Add(tableRow);
		TableCell tableCell = CreateTableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.ID = ((Control)(object)this).ID + "__SearchAdminWebPart_SearchApplicationList";
		m_searchApplicationData = GetSearchApplications();
		InitGridView();
		((BaseDataBoundControl)(object)m_searchApplicationList).DataSource = m_searchApplicationData;
		((Control)(object)m_searchApplicationList).DataBind();
		tableCell.Controls.Add((Control)(object)m_searchApplicationList);
	}

	private void InitGridView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		m_searchApplicationList = new SPGridView();
		((GridView)(object)m_searchApplicationList).AutoGenerateColumns = false;
		((GridView)(object)m_searchApplicationList).AllowSorting = false;
		m_searchApplicationList.AllowGrouping = false;
		((Control)(object)m_searchApplicationList).EnableViewState = false;
		((GridView)(object)m_searchApplicationList).EmptyDataText = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.FarmSearchApplicationsWP_EmptyList));
		HyperLinkField hyperLinkField = new HyperLinkField();
		hyperLinkField.HeaderText = StringResourceManager.GetString(LocStringId.FarmSearchApplicationsWP_SSAName);
		hyperLinkField.DataTextField = SearchApplicationName;
		hyperLinkField.DataNavigateUrlFields = new string[1] { SearchApplicationUrl };
		hyperLinkField.HeaderStyle.HorizontalAlign = ((!CultureInfo.CurrentCulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		hyperLinkField.ItemStyle.HorizontalAlign = ((!CultureInfo.CurrentCulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		((GridView)(object)m_searchApplicationList).Columns.Add(hyperLinkField);
	}

	private DataTable GetSearchApplications()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(SearchApplicationName, typeof(string)));
		dataTable.Columns.Add(new DataColumn(SearchApplicationUrl, typeof(string)));
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Local.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[SearchApplicationName] = ((SPPersistedObject)searchServiceApplication).Name;
				dataRow[SearchApplicationUrl] = "/searchadministration.aspx?appid=" + ((SPPersistedObject)searchServiceApplication).Id.ToString();
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	protected override string[] GetHeaders()
	{
		return new string[0];
	}

	protected override int GetColumnSpan()
	{
		return 1;
	}
}
