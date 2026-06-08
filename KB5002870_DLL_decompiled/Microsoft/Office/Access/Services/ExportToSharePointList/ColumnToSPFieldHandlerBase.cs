using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerBase : IColumnToSPFieldHandler
{
	protected bool ShowOriginalFieldToDefaultView;

	protected string m_fieldName;

	protected ExportToSharePointListSPProgressLogManager ProgressLogManager;

	protected DataTableIdentifier TableIdentifier { get; set; }

	protected DataColumn Datacolumn { get; set; }

	protected SPFieldType FieldType { get; set; }

	protected CultureInfo Culture { get; set; }

	protected bool Required
	{
		get
		{
			if (!Datacolumn.AllowDBNull)
			{
				return false;
			}
			return false;
		}
	}

	protected string ColumnName => Datacolumn.ColumnName;

	protected virtual string FieldName
	{
		get
		{
			if (string.IsNullOrEmpty(m_fieldName))
			{
				m_fieldName = ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(Datacolumn.ColumnName);
			}
			return m_fieldName;
		}
	}

	internal ColumnToSPFieldHandlerBase(DataTableIdentifier tableIdentifier, DataColumn dataColumn, SPFieldType fieldType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		TableIdentifier = tableIdentifier;
		Datacolumn = dataColumn;
		FieldType = fieldType;
		Culture = CultureInfo.InvariantCulture;
		ShowOriginalFieldToDefaultView = true;
		if ((int)fieldType == 9 && ExportToSharePointListAppDataManager.IsIndexColumn(dataColumn))
		{
			FieldType = (SPFieldType)1;
			ULS.SendTraceTag(21284957u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerNumber.ctor: Setting Index column '{0}' as '{1}' SPFieldType", dataColumn.ColumnName, FieldType);
		}
		ULS.SendTraceTag(21062622u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase ctor: Handler created for Field='{0}', FieldType='{1}', Required='{2}', TableName='{3}'", Datacolumn.ColumnName, FieldType, Required, TableIdentifier.TableName);
	}

	public void SetProgressLogManager(ExportToSharePointListSPProgressLogManager progressLogManager)
	{
		ProgressLogManager = progressLogManager;
	}

	public virtual SPField PrepareField(SPList spList)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.PrepareSharePointFields, "PrepareField");
		monitoredScopeToLogResponseData.UsageData.DatabaseName = TableIdentifier.DatabaseName;
		if ((int)FieldType == 0)
		{
			monitoredScopeToLogResponseData.AppendNote("FailedHandlerFieldTypeInvalid", "True");
			ULS.SendTraceTag(21284958u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.PrepareField: Start    No SharePoint field can support Database Column ='{0}', TableName='{1}' from the SharePoint List='{2}'; ListId='{3}'", Datacolumn.ColumnName, TableIdentifier.TableName, spList.Title, spList.ID);
			return null;
		}
		ULS.SendTraceTag(21062623u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.PrepareField: Start    Preparing SharePoint field for Database Column ='{0}', TableName='{1}' on the SharePoint List='{2}'; ListId='{3}'", Datacolumn.ColumnName, TableIdentifier.TableName, spList.Title, spList.ID);
		SPField val = ExportToSharePointListSPObjectManager.EnsureSPField(spList, FieldName, ColumnName, FieldType, Required, ShowOriginalFieldToDefaultView);
		if (val != null)
		{
			ULS.SendTraceTag(21079824u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.PrepareField: Field '{0}' is created as SharePoint Field Type='{1}', ID='{2}'. SharePoint List='{3}'; ListId='{4}'.", val.Title, val.Type, val.Id, val.ParentList.Title, val.ParentList.ID);
			Culture = val.ParentList.ParentWeb.UICulture;
			PrepareFieldSettings(val);
			PrepareDefaultValue(val);
		}
		ULS.SendTraceTag(21062624u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.PrepareField: Complete Preparing SharePoint field for Database Column ='{0}', TableName='{1}' as FieldName='{2}', FieldID='{3}' on the SharePoint List '{4}'; ListId='{5}'", Datacolumn.ColumnName, TableIdentifier.TableName, val.Title, val.Id, spList.Title, spList.ID);
		return val;
	}

	protected virtual void PrepareFieldSettings(SPField spField)
	{
	}

	protected virtual void PrepareDefaultValue(SPField spField)
	{
	}

	public virtual bool TransferData(SPListItem spListItem, DataRow dataRow, bool callUpdate = false)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ExportAppData, "TransferData");
		monitoredScopeToLogResponseData.UsageData.DatabaseName = TableIdentifier.DatabaseName;
		bool flag = false;
		if (ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName) == null)
		{
			ULS.SendTraceTag(21001632u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ColumnToSPFieldHandlerBase.TransferData: There's no field '{0}' existing on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
			monitoredScopeToLogResponseData.AppendNote("MissingFieldHandlerTableName", TableIdentifier.TableName);
			monitoredScopeToLogResponseData.AppendNote("MissingFieldHandlerDataColumnName", Datacolumn.ColumnName);
			monitoredScopeToLogResponseData.AppendNote("MissingFieldHandlerDataColumnDataType", Datacolumn.DataType.ToString());
			monitoredScopeToLogResponseData.AppendNote("MissingFieldHandlerFieldName", FieldName);
			monitoredScopeToLogResponseData.AppendNote("MissingFieldHandlerFieldType", ((object)FieldType).ToString());
			monitoredScopeToLogResponseData.AppendNote("MissingFieldHandlerListItemId", ((SPItem)spListItem).ID);
			monitoredScopeToLogResponseData.AppendNote("MissingFieldHandlerListItemTitle", spListItem.Title.ToString());
		}
		else if (!dataRow.IsNull(ColumnName))
		{
			try
			{
				bool flag2 = SetValue(spListItem, dataRow);
				if (flag2 && callUpdate)
				{
					ULS.SendTraceTag(21079826u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.TransferData: Call SPListItem.Update for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
					((SPItem)spListItem).Update();
				}
				flag = !flag2;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21001631u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerBase.TransferData: Failed to export data to field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				flag = true;
			}
			if (flag)
			{
				monitoredScopeToLogResponseData.AppendNote("FailedSetValueTableName", TableIdentifier.TableName);
				monitoredScopeToLogResponseData.AppendNote("FailedSetValueDataColumnName", Datacolumn.ColumnName);
				monitoredScopeToLogResponseData.AppendNote("FailedSetValueDataColumnDataType", Datacolumn.DataType.ToString());
				monitoredScopeToLogResponseData.AppendNote("FailedSetValueFieldName", FieldName);
				monitoredScopeToLogResponseData.AppendNote("FailedSetValueFieldType", ((object)FieldType).ToString());
				monitoredScopeToLogResponseData.AppendNote("FailedSetValueListItemId", ((SPItem)spListItem).ID);
				monitoredScopeToLogResponseData.AppendNote("FailedSetValueListItemTitle", spListItem.Title.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(21062625u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.TransferData: No data available for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		}
		return !flag;
	}

	protected virtual bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (Convert.IsDBNull(dataRow[ColumnName]))
		{
			ULS.SendTraceTag(21079827u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ColumnToSPFieldHandlerBase.SetValue: Unexpected to call SetValue for database column with numm value. Check the code flow and handle this case separately. SPFieldType '{0}' of FieldName '{1}'. SharePoint List='{2}'; ListId='{3}'.", FieldType, FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
			return true;
		}
		Type netTypeForSPFieldType = SPFieldTypeToNetTypeMapping.GetNetTypeForSPFieldType(FieldType);
		if (netTypeForSPFieldType == null)
		{
			ULS.SendTraceTag(21062626u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ColumnToSPFieldHandlerBase.SetValue: Unable to resolve the .Net type for SPFieldType '{0}' of FieldName '{1}'. SharePoint List='{2}'; ListId='{3}'.", FieldType, FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
			return true;
		}
		ULS.SendTraceTag(21062627u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.SetValue: Start    Transfer data from data row for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val.Id] = Convert.ChangeType(dataRow[ColumnName], netTypeForSPFieldType, Culture);
		ULS.SendTraceTag(21062656u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerBase.SetValue: Complete Transfer data from data row for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}
}
