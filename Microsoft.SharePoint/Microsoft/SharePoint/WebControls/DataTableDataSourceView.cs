using System;
using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200226A RID: 8810
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class DataTableDataSourceView : AdministrationDataSourceView
	{
		// Token: 0x06015975 RID: 88437 RVA: 0x008489EB File Offset: 0x00846BEB
		protected DataTableDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
			: base(owner, viewName, context)
		{
		}

		// Token: 0x17006697 RID: 26263
		// (get) Token: 0x06015976 RID: 88438 RVA: 0x008489F6 File Offset: 0x00846BF6
		public override bool CanSort
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006698 RID: 26264
		// (get) Token: 0x06015977 RID: 88439 RVA: 0x008489F9 File Offset: 0x00846BF9
		protected virtual string DefaultSortExpression
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06015978 RID: 88440 RVA: 0x008489FC File Offset: 0x00846BFC
		protected override IEnumerable Select(DataSourceSelectArguments selectArguments)
		{
			DataTable dataTable = this.CreateDataTable();
			this.FillDataTable(dataTable, selectArguments);
			DataView defaultView = dataTable.DefaultView;
			string text = selectArguments.SortExpression.Trim();
			if (string.IsNullOrEmpty(text))
			{
				text = this.DefaultSortExpression;
			}
			if (!string.IsNullOrEmpty(text))
			{
				defaultView.Sort = text;
			}
			return defaultView;
		}

		// Token: 0x06015979 RID: 88441
		protected abstract void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments);

		// Token: 0x17006699 RID: 26265
		// (get) Token: 0x0601597A RID: 88442
		protected abstract string[] ColumnNames { get; }

		// Token: 0x0601597B RID: 88443 RVA: 0x00848A4C File Offset: 0x00846C4C
		protected virtual DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			for (int i = 0; i < this.ColumnNames.Length; i++)
			{
				dataTable.Columns.Add(new DataColumn(this.ColumnNames[i], typeof(string)));
			}
			return dataTable;
		}

		// Token: 0x0400DF23 RID: 57123
		protected const string DateTimeColumnName = "DateTime";

		// Token: 0x0400DF24 RID: 57124
		protected const string IdColumnName = "Id";

		// Token: 0x0400DF25 RID: 57125
		protected const string ItemColumnName = "ItemName";

		// Token: 0x0400DF26 RID: 57126
		protected const string ManageLinkColumnName = "ManageLink";

		// Token: 0x0400DF27 RID: 57127
		protected const string NameColumnName = "Name";

		// Token: 0x0400DF28 RID: 57128
		protected const string ProvisionLinkColumnName = "UnprovisionLink";

		// Token: 0x0400DF29 RID: 57129
		protected const string RoleColumnName = "Role";

		// Token: 0x0400DF2A RID: 57130
		protected const string SelectItemScriptColumnName = "SelectItemScript";

		// Token: 0x0400DF2B RID: 57131
		protected const string SelectScriptColumnName = "SelectScript";

		// Token: 0x0400DF2C RID: 57132
		protected const string ServerColumnName = "Server";

		// Token: 0x0400DF2D RID: 57133
		protected const string StatusColumnName = "Status";

		// Token: 0x0400DF2E RID: 57134
		protected const string TypeColumnName = "Type";

		// Token: 0x0400DF2F RID: 57135
		protected const string UnprovisionLinkColumnName = "UnprovisionLink";

		// Token: 0x0400DF30 RID: 57136
		protected const string UrlColumnName = "Url";

		// Token: 0x0400DF31 RID: 57137
		protected const string WebApplicationColumnName = "WebApplication";
	}
}
