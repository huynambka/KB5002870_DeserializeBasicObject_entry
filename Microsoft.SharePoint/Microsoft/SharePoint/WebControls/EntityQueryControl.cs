using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003561 RID: 13665
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EntityQueryControl : PickerQueryControlBase
	{
		// Token: 0x0601FCC0 RID: 130240 RVA: 0x00B033E4 File Offset: 0x00B015E4
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			try
			{
				if (BdcClientUtil.MetadataCatalog.GetLobSystems("*").Count == 0)
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_NoEntitiesAvailable", new object[0]);
					this.Enabled = false;
				}
				this.initializationSucceeded = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630889783U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "There was an error in accessing the Catalog. Error: " + ex.ToString());
			}
			base.OnLoad(e);
		}

		// Token: 0x0601FCC1 RID: 130241 RVA: 0x00B03474 File Offset: 0x00B01674
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.initializationSucceeded)
			{
				if (!this.Page.IsPostBack)
				{
					base.ExecuteQuery(string.Empty, string.Empty);
				}
			}
			else
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_CatalogNotAvailable", new object[0]);
				this.Enabled = false;
			}
			base.ColumnList.Visible = false;
		}

		// Token: 0x0601FCC2 RID: 130242 RVA: 0x00B034E0 File Offset: 0x00B016E0
		public override PickerEntity GetEntity(DataRow dataRow)
		{
			if (dataRow == null)
			{
				throw new ArgumentNullException("dataRow");
			}
			return new PickerEntity
			{
				DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text", new object[0]), new object[]
				{
					dataRow["ColEntityName"],
					dataRow["ColLobSystemInstanceName"]
				}),
				Key = BdcClientUtil.CombineStrings(new string[]
				{
					dataRow["ColLobSystemInstanceNameId"] as string,
					dataRow["ColEntityNameId"] as string,
					dataRow["ColEntityNamespaceId"] as string
				}),
				IsResolved = true
			};
		}

		// Token: 0x0601FCC3 RID: 130243 RVA: 0x00B0359C File Offset: 0x00B0179C
		protected override int IssueQuery(string search, string groupName, int pageIndex, int pageSize)
		{
			if (search == null)
			{
				search = string.Empty;
			}
			BdcAccessor bdcAccessor = new BdcAccessor(EntityPicker.MatchLimit);
			EntityPickerExtendedData entityPickerExtendedData = ((EntityPickerDialog)base.PickerDialog).EntityPickerExtendedData;
			foreach (BdcAccessor.Validator validator in entityPickerExtendedData.Validators)
			{
				bdcAccessor.AddMatchValidator(validator);
			}
			bool flag = false;
			IList<Pair<ILobSystemInstance, IEntity>> list = bdcAccessor.FindMatching(search, out flag);
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.CurrentCulture;
			dataTable.Columns.Add(new DataColumn("ColLobSystemInstanceName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ColEntityName", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ColLobSystemInstanceNameId", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ColEntityNameId", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ColEntityNamespaceId", typeof(string)));
			foreach (Pair<ILobSystemInstance, IEntity> pair in list)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["ColLobSystemInstanceName"] = BdcClientUtil.GetLocalizedName(pair.First);
				dataRow["ColEntityName"] = BdcClientUtil.GetLocalizedName(pair.Second);
				dataRow["ColLobSystemInstanceNameId"] = pair.First.Name;
				dataRow["ColEntityNameId"] = pair.Second.Name;
				dataRow["ColEntityNamespaceId"] = pair.Second.Namespace;
				dataTable.Rows.Add(dataRow);
			}
			if (dataTable.Rows.Count == 0)
			{
				if (string.IsNullOrEmpty(search))
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_NoEntitiesAvailable", new object[0]);
				}
				else
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_NoEntitiesFound", new object[0]);
				}
			}
			else if (flag)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_TooManyEntities", new object[0]);
			}
			base.PickerDialog.Results = dataTable;
			return dataTable.Rows.Count;
		}

		// Token: 0x04019F6F RID: 106351
		internal const string ColNameLobSystemInstanceNameId = "ColLobSystemInstanceNameId";

		// Token: 0x04019F70 RID: 106352
		internal const string ColNameEntityNameId = "ColEntityNameId";

		// Token: 0x04019F71 RID: 106353
		internal const string ColNameEntityNamespaceId = "ColEntityNamespaceId";

		// Token: 0x04019F72 RID: 106354
		private bool initializationSucceeded;
	}
}
