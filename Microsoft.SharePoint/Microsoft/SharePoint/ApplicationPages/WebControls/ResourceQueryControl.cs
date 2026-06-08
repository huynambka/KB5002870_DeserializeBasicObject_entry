using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D6F RID: 3439
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class ResourceQueryControl : PickerQueryControlBase
	{
		// Token: 0x06009447 RID: 37959 RVA: 0x003FA7E8 File Offset: 0x003F89E8
		protected override void OnPreRender(EventArgs e)
		{
			this.EnsureChildControls();
			base.ColumnList.Visible = false;
			if (!this.Page.IsPostBack)
			{
				this.IssueQuery(string.Empty, null, 0, base.PickerDialog.ResultControl.PageSize);
			}
			base.OnPreRender(e);
		}

		// Token: 0x06009448 RID: 37960 RVA: 0x003FA83C File Offset: 0x003F8A3C
		public override PickerEntity GetEntity(DataRow dr)
		{
			SPContentTypeId spcontentTypeId = new SPContentTypeId("0x01004c9f4486fbf54864a7b0a33d02ad19b1");
			PickerEntity pickerEntity = new PickerEntity();
			if (dr != null)
			{
				pickerEntity.DisplayText = (string)dr["Title"];
				pickerEntity.Key = ResourcePickerDialog.EncodeString((string)dr["Title"]);
				pickerEntity.EntityData["SPResourceId"] = dr["ID"].ToString();
				pickerEntity.IsResolved = true;
				if (spcontentTypeId.IsParentOf((SPContentTypeId)dr["ContentTypeId"]))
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

		// Token: 0x06009449 RID: 37961 RVA: 0x003FA920 File Offset: 0x003F8B20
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
				SPListItemCollection splistItemCollection = this.ExecuteQuery(searchString, pageSize + 1);
				if (splistItemCollection.Count > pageSize)
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults", new object[0]);
					return null;
				}
				if (splistItemCollection.Count == 0)
				{
					if (string.IsNullOrEmpty(searchString))
					{
						base.PickerDialog.ErrorMessage = SPResource.GetString("ResourcePickerNoItems", new object[0]);
					}
					else
					{
						base.PickerDialog.ErrorMessage = SPResource.GetString("ResourcePickerNoMatches", new object[0]);
					}
					return null;
				}
				int num = 0;
				SPContentTypeId spcontentTypeId = new SPContentTypeId("0x01004c9f4486fbf54864a7b0a33d02ad19b1");
				foreach (object obj in splistItemCollection)
				{
					SPListItem splistItem = (SPListItem)obj;
					DataRow dataRow = dataTable.NewRow();
					dataRow["Title"] = splistItem["Title"];
					dataRow["ContentType"] = splistItem["ContentType"];
					dataRow["ID"] = splistItem.ID;
					dataRow["ContentTypeId"] = splistItem["ContentTypeId"];
					dataRow["Facilities"] = splistItem["Facilities"].ToString();
					if (((SPContentTypeId)splistItem["ContentTypeId"]).IsChildOf(spcontentTypeId))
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
				base.PickerDialog.ErrorMessage = SPResource.GetString("ResourcePickerDialogExceedsLimit", new object[0]);
			}
			return dataTable;
		}

		// Token: 0x0600944A RID: 37962 RVA: 0x003FABC8 File Offset: 0x003F8DC8
		protected override int IssueQuery(string searchString, string filterName, int pageIndex, int pageSize)
		{
			if (!this.Enabled)
			{
				return 0;
			}
			DataTable dataTable = this.QueryDataTable(searchString, pageSize);
			if (dataTable == null)
			{
				return 0;
			}
			base.PickerDialog.Results = dataTable;
			return dataTable.Rows.Count;
		}

		// Token: 0x0600944B RID: 37963 RVA: 0x003FAC08 File Offset: 0x003F8E08
		private SPListItemCollection ExecuteQuery(string search, int rowMax)
		{
			SPQuery spquery = new SPQuery();
			spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Facilities\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"ContentTypeId\"/>";
			spquery.RowLimit = (uint)rowMax;
			if (!string.IsNullOrEmpty(search))
			{
				spquery.Query = "<Where><Contains><FieldRef Name=\"Title\"/><Value Type=\"Text\">" + SPHttpUtility.XmlValueEncode(search) + "</Value></Contains></Where><OrderBy><FieldRef Name=\"Title\"/></OrderBy>";
			}
			else
			{
				spquery.Query = "<OrderBy><FieldRef Name=\"Title\"/></OrderBy>";
			}
			return this.GetTargetResourceList().GetItems(spquery);
		}

		// Token: 0x0600944C RID: 37964 RVA: 0x003FAC69 File Offset: 0x003F8E69
		private SPList GetTargetResourceList()
		{
			return SPContext.Current.Web.Lists[new Guid(base.PickerDialog.CustomProperty)];
		}

		// Token: 0x0400526C RID: 21100
		private const string RESOURCE_CONTENT_TYPE_STRING = "0x01004c9f4486fbf54864a7b0a33d02ad19b1";

		// Token: 0x0400526D RID: 21101
		private const string EXTRAINFO_MEMBERS = "ResourceMembers";

		// Token: 0x0400526E RID: 21102
		private const string EXTRAINFO_ID = "SPResourceId";

		// Token: 0x0400526F RID: 21103
		private const string EXTRAINFO_TYPE_RESOURCE = "Resource";

		// Token: 0x04005270 RID: 21104
		private const string EXTRAINFO_TYPE_RESOURCE_GROUP = "ResourceGroup";
	}
}
