using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ResourceQueryControl : PickerQueryControlBase
{
	private const string RESOURCE_CONTENT_TYPE_STRING = "0x01004c9f4486fbf54864a7b0a33d02ad19b1";

	private const string EXTRAINFO_MEMBERS = "ResourceMembers";

	private const string EXTRAINFO_ID = "SPResourceId";

	private const string EXTRAINFO_TYPE_RESOURCE = "Resource";

	private const string EXTRAINFO_TYPE_RESOURCE_GROUP = "ResourceGroup";

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		base.ColumnList.Visible = false;
		if (!Page.IsPostBack)
		{
			IssueQuery(string.Empty, null, 0, base.PickerDialog.ResultControl.PageSize);
		}
		base.OnPreRender(e);
	}

	public override PickerEntity GetEntity(DataRow dr)
	{
		SPContentTypeId sPContentTypeId = new SPContentTypeId("0x01004c9f4486fbf54864a7b0a33d02ad19b1");
		PickerEntity pickerEntity = new PickerEntity();
		if (dr != null)
		{
			pickerEntity.DisplayText = (string)dr["Title"];
			pickerEntity.Key = ResourcePickerDialog.EncodeString((string)dr["Title"]);
			pickerEntity.EntityData["SPResourceId"] = dr["ID"].ToString();
			pickerEntity.IsResolved = true;
			if (sPContentTypeId.IsParentOf((SPContentTypeId)dr["ContentTypeId"]))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.PrincipalType] = "Resource";
			}
			else
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.PrincipalType] = "ResourceGroup";
				pickerEntity.EntityData["ResourceMembers"] = (string)dr["Facilities"];
			}
		}
		return pickerEntity;
	}

	internal DataTable QueryDataTable(string searchString, int pageSize)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentCulture;
		dataTable.Columns.Add(new DataColumn("Title", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ContentType", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ID", typeof(int)));
		dataTable.Columns.Add(new DataColumn("ContentTypeId", typeof(SPContentTypeId)));
		dataTable.Columns.Add(new DataColumn("Facilities", typeof(string)));
		try
		{
			SPListItemCollection sPListItemCollection = ExecuteQuery(searchString, pageSize + 1);
			if (sPListItemCollection.Count > pageSize)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults");
				return null;
			}
			if (sPListItemCollection.Count == 0)
			{
				if (string.IsNullOrEmpty(searchString))
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("ResourcePickerNoItems");
				}
				else
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("ResourcePickerNoMatches");
				}
				return null;
			}
			int num = 0;
			SPContentTypeId id = new SPContentTypeId("0x01004c9f4486fbf54864a7b0a33d02ad19b1");
			foreach (SPListItem item in sPListItemCollection)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Title"] = item["Title"];
				dataRow["ContentType"] = item["ContentType"];
				dataRow["ID"] = item.ID;
				dataRow["ContentTypeId"] = item["ContentTypeId"];
				dataRow["Facilities"] = item["Facilities"].ToString();
				if (((SPContentTypeId)item["ContentTypeId"]).IsChildOf(id))
				{
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataTable.Rows.InsertAt(dataRow, num++);
				}
			}
		}
		catch (SPQueryThrottledException)
		{
			base.PickerDialog.ErrorMessage = SPResource.GetString("ResourcePickerDialogExceedsLimit");
		}
		return dataTable;
	}

	protected override int IssueQuery(string searchString, string filterName, int pageIndex, int pageSize)
	{
		if (!Enabled)
		{
			return 0;
		}
		DataTable dataTable = QueryDataTable(searchString, pageSize);
		if (dataTable == null)
		{
			return 0;
		}
		base.PickerDialog.Results = dataTable;
		return dataTable.Rows.Count;
	}

	private SPListItemCollection ExecuteQuery(string search, int rowMax)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"ContentTypeId\"/>";
		sPQuery.RowLimit = (uint)rowMax;
		if (!string.IsNullOrEmpty(search))
		{
			sPQuery.Query = "<Where><Contains><FieldRef Name=\"Title\"/><Value Type=\"Text\">" + SPHttpUtility.XmlValueEncode(search) + "</Value></Contains></Where><OrderBy><FieldRef Name=\"Title\"/></OrderBy>";
		}
		else
		{
			sPQuery.Query = "<OrderBy><FieldRef Name=\"Title\"/></OrderBy>";
		}
		return GetTargetResourceList().GetItems(sPQuery);
	}

	private SPList GetTargetResourceList()
	{
		return SPContext.Current.Web.Lists[new Guid(base.PickerDialog.CustomProperty)];
	}
}
