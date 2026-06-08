using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EntityQueryControl : PickerQueryControlBase
{
	internal const string ColNameLobSystemInstanceNameId = "ColLobSystemInstanceNameId";

	internal const string ColNameEntityNameId = "ColEntityNameId";

	internal const string ColNameEntityNamespaceId = "ColEntityNamespaceId";

	private bool initializationSucceeded;

	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		try
		{
			if (((IReadOnlyCollection<KeyValuePair<string, ILobSystem>>)(object)BdcClientUtil.MetadataCatalog.GetLobSystems("*")).Count == 0)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_NoEntitiesAvailable");
				Enabled = false;
			}
			initializationSucceeded = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1630889783u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "There was an error in accessing the Catalog. Error: " + ex.ToString());
		}
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (initializationSucceeded)
		{
			if (!Page.IsPostBack)
			{
				ExecuteQuery(string.Empty, string.Empty);
			}
		}
		else
		{
			base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_CatalogNotAvailable");
			Enabled = false;
		}
		base.ColumnList.Visible = false;
	}

	public override PickerEntity GetEntity(DataRow dataRow)
	{
		if (dataRow == null)
		{
			throw new ArgumentNullException("dataRow");
		}
		PickerEntity pickerEntity = new PickerEntity();
		pickerEntity.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text"), new object[2]
		{
			dataRow["ColEntityName"],
			dataRow["ColLobSystemInstanceName"]
		});
		pickerEntity.Key = BdcClientUtil.CombineStrings(new string[3]
		{
			dataRow["ColLobSystemInstanceNameId"] as string,
			dataRow["ColEntityNameId"] as string,
			dataRow["ColEntityNamespaceId"] as string
		});
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	protected override int IssueQuery(string search, string groupName, int pageIndex, int pageSize)
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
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
		bool matchLimitExceeded = false;
		IList<Pair<ILobSystemInstance, IEntity>> list = bdcAccessor.FindMatching(search, out matchLimitExceeded);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentCulture;
		dataTable.Columns.Add(new DataColumn("ColLobSystemInstanceName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ColEntityName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ColLobSystemInstanceNameId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ColEntityNameId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ColEntityNamespaceId", typeof(string)));
		foreach (Pair<ILobSystemInstance, IEntity> item in list)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["ColLobSystemInstanceName"] = BdcClientUtil.GetLocalizedName((IMetadataObject)(object)item.First);
			dataRow["ColEntityName"] = BdcClientUtil.GetLocalizedName((IMetadataObject)(object)item.Second);
			dataRow["ColLobSystemInstanceNameId"] = ((IMetadataStruct)item.First).Name;
			dataRow["ColEntityNameId"] = ((IMetadataStruct)item.Second).Name;
			dataRow["ColEntityNamespaceId"] = ((IDataClass)item.Second).Namespace;
			dataTable.Rows.Add(dataRow);
		}
		if (dataTable.Rows.Count == 0)
		{
			if (string.IsNullOrEmpty(search))
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_NoEntitiesAvailable");
			}
			else
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_NoEntitiesFound");
			}
		}
		else if (matchLimitExceeded)
		{
			base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataFieldEditor_TooManyEntities");
		}
		base.PickerDialog.Results = dataTable;
		return dataTable.Rows.Count;
	}
}
