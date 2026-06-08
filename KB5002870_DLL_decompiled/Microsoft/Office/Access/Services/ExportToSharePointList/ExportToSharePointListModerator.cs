using System;
using System.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListModerator : IDisposable
{
	private ColumnToSPFieldModerator ColumnToSPFieldModerator = new ColumnToSPFieldModerator();

	private ExportToSharePointListAppDataManager AppDataManager { get; set; }

	private ExportToSharePointListSPObjectManager SPObjectManager { get; set; }

	internal ExportToSharePointListModerator(ExportToSharePointListWorkItemManager workItemManager)
	{
		try
		{
			AppDataManager = new ExportToSharePointListAppDataManager(workItemManager);
			SPObjectManager = new ExportToSharePointListSPObjectManager(workItemManager, AppDataManager.AppInstance.Title);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(35991942u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator ctor: Failed with Exception.");
		}
	}

	public void Dispose()
	{
		if (AppDataManager != null)
		{
			AppDataManager.Dispose();
		}
		if (SPObjectManager != null)
		{
			SPObjectManager.Dispose();
		}
	}

	internal bool IsLoaded()
	{
		if (SPObjectManager != null && SPObjectManager.SPObjectsLoaded && AppDataManager != null)
		{
			return AppDataManager.DatabaseLoaded;
		}
		return false;
	}

	internal bool PrepareExport_SharePointLists()
	{
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-ExportOperation-PrepareExport", TaggingUtilities.ReserveTag(21549341u), TaggingUtilities.ReserveTag(21549342u), TaggingUtilities.ReserveTag(21549343u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(21001669u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PrepareExport. Prepare SharePoint List.");
				flag &= PrepareSharePointLists();
				ULS.SendTraceTag(21001670u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PrepareExport. Prepared SharePoint List: '{0}'.", flag);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21001673u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.PrepareExport. Failed with Exception.");
				sPReliabilityMonitor.UnexpectedFailure(ex, SPObjectManager.WorkItemManager.MonitorProperties);
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(21079895u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.PrepareExport. Some lists and fields are failed to be prepared.");
				sPReliabilityMonitor.UnexpectedFailure("Failed to prepare SharePoint Lists and Fields", SPObjectManager.WorkItemManager.MonitorProperties);
			}
			else
			{
				sPReliabilityMonitor.Success(SPObjectManager.WorkItemManager.MonitorProperties);
			}
		}
		return flag;
	}

	internal bool PrepareExport_SharePointFields()
	{
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-ExportOperation-ProvisionSharePointFields", TaggingUtilities.ReserveTag(22630666u), TaggingUtilities.ReserveTag(22630667u), TaggingUtilities.ReserveTag(22630668u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(21001671u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ProvisionSharePointFields. Prepare SharePoint Fields.");
				flag &= PrepareSharePointFields();
				ULS.SendTraceTag(21001672u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ProvisionSharePointFields. Prepare SharePoint Fields: '{0}'.", flag);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22630669u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.ProvisionSharePointFields. Failed with Exception.");
				sPReliabilityMonitor.UnexpectedFailure(ex, SPObjectManager.WorkItemManager.MonitorProperties);
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(22630670u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ProvisionSharePointFields. Some lists and fields are failed to be prepared.");
				sPReliabilityMonitor.UnexpectedFailure("Failed to provision SharePoint Fields", SPObjectManager.WorkItemManager.MonitorProperties);
			}
			else
			{
				sPReliabilityMonitor.Success(SPObjectManager.WorkItemManager.MonitorProperties);
			}
		}
		return flag;
	}

	internal bool ExecuteExport_ExportImage()
	{
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-ExportOperation-ExportImage", TaggingUtilities.ReserveTag(22630671u), TaggingUtilities.ReserveTag(22630672u), TaggingUtilities.ReserveTag(22630673u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(21095364u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExportImage. Exporting Image Data.");
				flag &= ExecuteImageExport();
				ULS.SendTraceTag(21095365u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExportImage. Exported Image Data: Success'{0}'.", flag);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22630674u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.ExportImage. Failed with Exception.");
				sPReliabilityMonitor.UnexpectedFailure(ex, SPObjectManager.WorkItemManager.MonitorProperties);
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(22630675u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ExportImage. Failed to export images.");
				sPReliabilityMonitor.UnexpectedFailure("Failed to Export Access Web App Images to SharePoint Lists", SPObjectManager.WorkItemManager.MonitorProperties);
			}
			else
			{
				sPReliabilityMonitor.Success(SPObjectManager.WorkItemManager.MonitorProperties);
			}
		}
		return flag;
	}

	internal bool ExecuteExport_ExportData()
	{
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-ExportOperation-ExportData", TaggingUtilities.ReserveTag(21549344u), TaggingUtilities.ReserveTag(21549345u), TaggingUtilities.ReserveTag(21549346u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(21095366u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExportData. Exporting Table Data.");
				flag &= ExecuteDataExport();
				ULS.SendTraceTag(21095367u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExportData. Exported Table Data: Success'{0}'.", flag);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21095368u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.ExportData. Failed with Exception.");
				sPReliabilityMonitor.UnexpectedFailure(ex, SPObjectManager.WorkItemManager.MonitorProperties);
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(21095369u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ExportData. Failed to export data.");
				sPReliabilityMonitor.UnexpectedFailure("Failed to Export Access Web App Data to SharePoint Lists", SPObjectManager.WorkItemManager.MonitorProperties);
			}
			else
			{
				sPReliabilityMonitor.Success(SPObjectManager.WorkItemManager.MonitorProperties);
			}
		}
		return flag;
	}

	internal bool WrapUpExport_FinalizeLookup()
	{
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-ExportOperation-FinalizeLookup", TaggingUtilities.ReserveTag(22630676u), TaggingUtilities.ReserveTag(22630677u), TaggingUtilities.ReserveTag(22630678u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(21285001u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.FinalizeLookup. Populate Lookup fields.");
				flag &= PopulateLookupFields();
				ULS.SendTraceTag(21285002u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.FinalizeLookup. Populated Lookup fields: Success'{0}'.", flag);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22630679u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.FinalizeLookup. Failed with Exception.");
				sPReliabilityMonitor.UnexpectedFailure(ex, SPObjectManager.WorkItemManager.MonitorProperties);
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(22630680u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.FinalizeLookup. Failed to finalize export process.");
				sPReliabilityMonitor.UnexpectedFailure("Failed to handle Lookups fields of SharePoint Lists", SPObjectManager.WorkItemManager.MonitorProperties);
			}
			else
			{
				sPReliabilityMonitor.Success(SPObjectManager.WorkItemManager.MonitorProperties);
			}
		}
		return flag;
	}

	internal bool WrapUpExport_FinalizeIndex()
	{
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-ExportOperation-FinalizeExport", TaggingUtilities.ReserveTag(21549347u), TaggingUtilities.ReserveTag(21549376u), TaggingUtilities.ReserveTag(21549377u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(21285003u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.FinalizeExport. Switch to SharePoint ID field.");
				SwitchToSharePointIDField();
				ULS.SendTraceTag(21285004u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.FinalizeExport. Finish Switching to SharePoint ID field.");
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21285005u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.FinalizeExport. Failed with Exception.");
				sPReliabilityMonitor.UnexpectedFailure(ex, SPObjectManager.WorkItemManager.MonitorProperties);
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(21285006u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.FinalizeExport. Failed to finalize export process.");
				sPReliabilityMonitor.UnexpectedFailure("Failed to handle Index fields of SharePoint Lists", SPObjectManager.WorkItemManager.MonitorProperties);
			}
			else
			{
				sPReliabilityMonitor.Success(SPObjectManager.WorkItemManager.MonitorProperties);
			}
		}
		return flag;
	}

	private bool PrepareSharePointLists()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.PrepareSharePointLists);
		monitoredScopeToLogResponseData.UsageData.DatabaseName = AppDataManager.AppDatabase.Name;
		bool result = true;
		int num = 0;
		int num2 = 0;
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointList_Title);
		SPObjectManager.ProgressLogManager.LogMessageStepStart(resourceString);
		monitoredScopeToLogResponseData.AppendNote("TotalTableCounts", AppDataManager.ExportableTableIdentifiers.Count);
		foreach (DataTableIdentifier exportableTableIdentifier in AppDataManager.ExportableTableIdentifiers)
		{
			num++;
			try
			{
				SPList val = SPObjectManager.EnsureSPList(exportableTableIdentifier);
				if (val == null)
				{
					ULS.SendTraceTag(21001684u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.PrepareSharePointLists. Failed to ensure SharePoint List for a Table. Continue.");
					monitoredScopeToLogResponseData.AppendNote("FailedFindListForTable", exportableTableIdentifier.TableName);
					result = false;
					string resourceString2 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointList_Description_Failed, exportableTableIdentifier.TableName, num, AppDataManager.ExportableTableIdentifiers.Count);
					SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString2);
				}
				else
				{
					string resourceString3 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointList_Description_Created, val.Title, exportableTableIdentifier.TableName, num, AppDataManager.ExportableTableIdentifiers.Count);
					SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString3);
					num2++;
				}
				ULS.SendTraceTag(21001685u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PrepareSharePointLists. Tables:'{0}'/'{1}'. Prepared SharePoint List '{2}'; ListId='{3}'.", num, AppDataManager.ExportableTableIdentifiers.Count, val.Title, val.ID);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21001686u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.PrepareSharePointLists. Failed with Exception.");
				monitoredScopeToLogResponseData.AppendNote("FailedLoadListForTable", exportableTableIdentifier.TableName);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				result = false;
				string resourceString4 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointList_Description_Failed, exportableTableIdentifier.TableName, num, AppDataManager.ExportableTableIdentifiers.Count);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString4);
			}
		}
		monitoredScopeToLogResponseData.AppendNote("CreatedListsCount", num2);
		monitoredScopeToLogResponseData.AppendNote("AllListsPrepared", result.ToString());
		SPObjectManager.ProgressLogManager.LogMessageStepEnd(resourceString);
		return result;
	}

	private bool PrepareSharePointFields()
	{
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.PrepareSharePointFields);
		monitoredScopeToLogResponseData.UsageData.DatabaseName = AppDataManager.AppDatabase.Name;
		bool result = true;
		int num = 0;
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointFields_Title);
		SPObjectManager.ProgressLogManager.LogMessageStepStart(resourceString);
		foreach (DataTableIdentifier exportableTableIdentifier in AppDataManager.ExportableTableIdentifiers)
		{
			num++;
			try
			{
				SPList val = SPObjectManager.EnsureSPList(exportableTableIdentifier);
				if (val == null)
				{
					ULS.SendTraceTag(21001687u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.PrepareSharePointFields. Failed to find SharePoint List for a Table. Continue.");
					result = false;
					continue;
				}
				ULS.SendTraceTag(21001688u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PrepareSharePointFields. Tables:'{0}'/'{1}' Adding columns to the SharePoint List '{2}'; ListId='{3}'.", num, AppDataManager.ExportableTableIdentifiers.Count, val.Title, val.ID);
				int num2 = 0;
				int num3 = 0;
				DataTable tableData = AppDataManager.GetTableData(exportableTableIdentifier);
				monitoredScopeToLogResponseData.AppendNote("ListNameForFields", val.Title);
				monitoredScopeToLogResponseData.AppendNote("ListIdForFields", val.ID.ToString());
				monitoredScopeToLogResponseData.AppendNote("TotalColumnsCount", tableData.Columns.Count);
				foreach (DataColumn column in tableData.Columns)
				{
					num2++;
					ULS.SendTraceTag(21001689u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PrepareSharePointFields. Columns:'{0}'/'{1}' Adding the column '{2}' to the SharePoint List '{3}'; ListId='{4}'.", num2, tableData.Columns.Count, column, val.Title, val.ID);
					IColumnToSPFieldHandler columnToSPFieldHandler = ColumnToSPFieldModerator.GetColumnToSPFieldHandler(AppDataManager, SPObjectManager.ProgressLogManager, exportableTableIdentifier, column);
					if (columnToSPFieldHandler == null)
					{
						ULS.SendTraceTag(21001690u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListModerator.PrepareSharePointFields. Unable to find ColumnToSPFieldHandler to create a Field '{0}' for SharePoint List '{1}'; ListId='{2}'.", column, val.Title, val.ID);
						monitoredScopeToLogResponseData.AppendNote("MissingHandlerColumnName", column.ColumnName.ToString());
						monitoredScopeToLogResponseData.AppendNote("MissingHandlerColumnDataType", column.DataType.ToString());
						StringManager.StringId stringId = StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_NotSupported;
						if (AppDataManager.IsComputedColumn(exportableTableIdentifier, column))
						{
							stringId = StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_CalculatedNotSupported;
							monitoredScopeToLogResponseData.AppendNote("MissingHandlerColumnComputed", "True");
						}
						string resourceString2 = SPObjectManager.ProgressLogManager.GetResourceString(stringId, column.ColumnName, exportableTableIdentifier.TableName);
						SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.NotSupported, resourceString, resourceString2);
						continue;
					}
					SPField val2 = columnToSPFieldHandler.PrepareField(val);
					if (val2 == null)
					{
						ULS.SendTraceTag(21001691u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PrepareSharePointFields. Unable to create SharePoint Field for Database Column '{0}' from SharePoint List '{1}'; ListId='{2}'.", column, val.Title, val.ID);
						monitoredScopeToLogResponseData.AppendNote("FailedHandlerColumnName", column.ColumnName.ToString());
						monitoredScopeToLogResponseData.AppendNote("FailedHandlerColumnDataType", column.DataType.ToString());
						string resourceString3 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_FieldCreationFailed, column.ColumnName, exportableTableIdentifier.TableName);
						SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString3);
					}
					else
					{
						ULS.SendTraceTag(21001692u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PrepareSharePointFields. new SharePoint Field with type '{0}' and title '{1}' added to the SharePoint List '{2}'; ListId='{3}'.", val2.Type, val2.Title, val.Title, val.ID);
						monitoredScopeToLogResponseData.AppendNote("CreatedFieldInternalName", val2.InternalName);
						monitoredScopeToLogResponseData.AppendNote("CreatedFieldId", val2.Id.ToString());
						monitoredScopeToLogResponseData.AppendNote("CreatedFieldType", ((object)val2.Type).ToString());
						num3++;
					}
				}
				monitoredScopeToLogResponseData.AppendNote("CreateFieldsCount", num3);
				string resourceString4 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_Done, num3, val.Title, tableData.Columns.Count, exportableTableIdentifier.TableName, num, AppDataManager.ExportableTableIdentifiers.Count);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString4);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21001693u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.PrepareSharePointFields. Failed with Exception.");
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				result = false;
				string resourceString5 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_Failed, exportableTableIdentifier.TableName);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString5);
			}
		}
		monitoredScopeToLogResponseData.AppendNote("AllFieldsPrepared", result.ToString());
		SPObjectManager.ProgressLogManager.LogMessageStepEnd(resourceString);
		return result;
	}

	private bool ExecuteImageExport()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ExportImageData);
		monitoredScopeToLogResponseData.UsageData.DatabaseName = AppDataManager.AppDatabase.Name;
		bool result = true;
		int num = 0;
		int num2 = 0;
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportImages_Title);
		SPObjectManager.ProgressLogManager.LogMessageStepStart(resourceString);
		foreach (DataTableIdentifier exportableTableIdentifier in AppDataManager.ExportableTableIdentifiers)
		{
			num++;
			ULS.SendTraceTag(21095370u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteImageExport. Tables:'{0}'/'{1}'. Start to export image data for Table {2} to SharePoint List.", num, AppDataManager.ExportableTableIdentifiers.Count, exportableTableIdentifier.TableName);
			DataTable imageTableData = AppDataManager.GetImageTableData(exportableTableIdentifier);
			if (imageTableData == null || imageTableData.Rows.Count == 0)
			{
				ULS.SendTraceTag(21095371u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteImageExport. There's no Image to export for Table {0} to SharePoint List.", exportableTableIdentifier.TableName);
				continue;
			}
			num2++;
			SPPictureLibrary val = SPObjectManager.EnsureSPPictureLibrary(exportableTableIdentifier);
			if (val == null)
			{
				ULS.SendTraceTag(21095372u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ExecuteImageExport. Failed to find PictureLibrary to Export Images for Table {0}.", exportableTableIdentifier.TableName);
				monitoredScopeToLogResponseData.AppendNote("FailedCreatePictureLibraryForTableName", exportableTableIdentifier.TableName);
				result = false;
				string resourceString2 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportImages_Description_FailedPictureLibrary, exportableTableIdentifier.TableName);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString2);
			}
			int num3 = 0;
			int num4 = 0;
			monitoredScopeToLogResponseData.AppendNote("PictureLibraryNameForTable", ((SPList)val).Title);
			monitoredScopeToLogResponseData.AppendNote("PictureLibraryIdForTable", ((SPList)val).ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("TotalImagesCount", imageTableData.Rows.Count);
			ULS.SendTraceTag(21095373u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteImageExport. Start to export '{0}' Images to SharePoint List '{1}'; ListId='{2}'.", imageTableData.Rows.Count, ((SPList)val).Title, ((SPList)val).ID);
			foreach (DataRow row in imageTableData.Rows)
			{
				num3++;
				ULS.SendTraceTag(21095374u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteImageExport. Exporting '{0}'/'{1}' Images to SharePoint List '{2}'; ListId='{3}'.", num3, imageTableData.Rows.Count, ((SPList)val).Title, ((SPList)val).ID);
				try
				{
					int num5 = (int)row["ID"];
					if (ExportToSharePointListSPObjectManager.ExistImageInSPPictureLibrary(val, exportableTableIdentifier, num5))
					{
						ULS.SendTraceTag(21095375u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListModerator.ExecuteImageExport. Image for Image Id '{0}', Table '{1}' already exists on SharePoint List '{2}'; ListId='{3}'.", num5, exportableTableIdentifier.TableName, ((SPList)val).Title, ((SPList)val).ID);
						monitoredScopeToLogResponseData.AppendNote("ExistingImageTableName", exportableTableIdentifier.TableName);
						monitoredScopeToLogResponseData.AppendNote("ExistingImageId", num5);
						continue;
					}
					byte[] array = (byte[])row["Image"];
					string imageFileNameWithExtension = ExportToSharePointListImageUtility.GetImageFileNameWithExtension(exportableTableIdentifier, num5, array);
					ULS.SendTraceTag(21095376u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteImageExport. Start adding Image {0} to SharePoint List '{1}'; ListId='{2}'.", imageFileNameWithExtension, ((SPList)val).Title, ((SPList)val).ID);
					SPFile val2 = ((SPList)val).RootFolder.Files.Add(imageFileNameWithExtension, array, false);
					ULS.SendTraceTag(21095377u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteImageExport. Added Image as SPFile ID='{0}'; DisplayName='{1}'; URL='{2}',  to SharePoint SharePoint List '{3}'; ListId='{4}'.", val2.UniqueId, val2.Name, val2.Url, ((SPList)val).Title, ((SPList)val).ID);
					num4++;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(21095378u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.ExecuteImageExport. Failed to add an Image with Exception.");
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					result = false;
					string resourceString3 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportImages_Description_FailedSaveImage, ((SPList)val).Title, exportableTableIdentifier.TableName);
					SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString3);
				}
				if (num3 % 100 == 0)
				{
					string resourceString4 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportImages_Description_Progress, ((SPList)val).Title, exportableTableIdentifier.TableName, num4, num3, imageTableData.Rows.Count);
					SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString4);
				}
			}
			monitoredScopeToLogResponseData.AppendNote("ExportedImagesCount", num4);
			string resourceString5 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportImages_Description_Done, ((SPList)val).Title, exportableTableIdentifier.TableName, num4, imageTableData.Rows.Count);
			SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString5);
		}
		monitoredScopeToLogResponseData.AppendNote("TablesWithImagesCount", num2);
		monitoredScopeToLogResponseData.AppendNote("AllImagesExported", result.ToString());
		SPObjectManager.ProgressLogManager.LogMessageStepEnd(resourceString);
		return result;
	}

	private bool ExecuteDataExport()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ExportAppData);
		monitoredScopeToLogResponseData.UsageData.DatabaseName = AppDataManager.AppDatabase.Name;
		bool result = true;
		int num = 0;
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Title);
		SPObjectManager.ProgressLogManager.LogMessageStepStart(resourceString);
		foreach (DataTableIdentifier exportableTableIdentifier in AppDataManager.ExportableTableIdentifiers)
		{
			num++;
			SPList val = SPObjectManager.EnsureSPList(exportableTableIdentifier);
			if (val == null)
			{
				ULS.SendTraceTag(21001674u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ExecuteDataExport. Failed to find SharePoint List for a Table. Continue.");
				result = false;
				string resourceString2 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Description_NoList, exportableTableIdentifier.TableName, num, AppDataManager.ExportableTableIdentifiers.Count);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString2);
				continue;
			}
			ULS.SendTraceTag(21001675u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteDataExport. Tables:'{0}'/'{1}'. Start to export data to SharePoint List '{2}'; ListId='{3}'.", num, AppDataManager.ExportableTableIdentifiers.Count, val.Title, val.ID);
			DataTable tableData = AppDataManager.GetTableData(exportableTableIdentifier);
			if (tableData == null || tableData.Rows.Count == 0)
			{
				ULS.SendTraceTag(21095379u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteDataExport. There's no data to export to List for the Table '{0}' to SharePoint List '{1}'; ListId='{2}'.", exportableTableIdentifier.TableName, val.Title, val.ID);
				string resourceString3 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Description_NoData, exportableTableIdentifier.TableName, val.Title, num, AppDataManager.ExportableTableIdentifiers.Count);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Attention, resourceString, resourceString3);
				continue;
			}
			monitoredScopeToLogResponseData.AppendNote("ListTitleForDataExport", val.Title);
			monitoredScopeToLogResponseData.AppendNote("ListIdForDataExport", val.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("TotalRowsForDataExport", tableData.Rows.Count);
			int num2 = 0;
			int num3 = 0;
			ULS.SendTraceTag(21001676u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteDataExport. Start to export '{0}' data row to SharePoint List '{1}'; ListId='{2}'.", tableData.Rows.Count, val.Title, val.ID);
			ExportToSharePointListItemProvider exportToSharePointListItemProvider = new ExportToSharePointListItemProvider(val, AppDataManager, exportableTableIdentifier);
			foreach (DataRow row in tableData.Rows)
			{
				num2++;
				ULS.SendTraceTag(21001677u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteDataExport. Exporting '{0}'/'{1}' data row to SharePoint List '{2}'; ListId='{3}'.", num2, tableData.Rows.Count, val.Title, val.ID);
				try
				{
					ExportToSharePointListItemProvider.ListItemForDataRowStatus listItemStatus;
					SPListItem val2 = exportToSharePointListItemProvider.ProvideSPListItemToAddOrUpdate(row, out listItemStatus);
					if (val2 == null)
					{
						ULS.SendTraceTag(21001678u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ExecuteDataExport. Failed to add an Item to SharePoint List '{0}'; ListId='{1}'.", val.Title, val.ID);
						result = false;
						monitoredScopeToLogResponseData.AppendNote("FailedNewListItemListId", val.ID.ToString());
						monitoredScopeToLogResponseData.AppendNote("FailedNewListItemListItemCount", val.ItemCount);
						string resourceString4 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Description_UnableToCreateItem, val.Title, exportableTableIdentifier.TableName, num3, num2, tableData.Rows.Count);
						SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString4);
						continue;
					}
					if (listItemStatus == ExportToSharePointListItemProvider.ListItemForDataRowStatus.AllDataExists)
					{
						ULS.SendTraceTag(22630681u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteDataExport. Skipped adding existing Item {0} to SharePoint List '{1}'; ListId='{2}'.", ((SPItem)val2).ID, val.Title, val.ID);
						continue;
					}
					foreach (DataColumn column in tableData.Columns)
					{
						IColumnToSPFieldHandler columnToSPFieldHandler = ColumnToSPFieldModerator.GetColumnToSPFieldHandler(AppDataManager, SPObjectManager.ProgressLogManager, exportableTableIdentifier, column);
						if (columnToSPFieldHandler == null)
						{
							ULS.SendTraceTag(21001679u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListModerator.ExecuteDataExport. Unable to find ColumnToSPFieldHandler to transfer data column '{0}' of a row of the database to an SP List item for SharePoint List '{1}'; ListId='{2}'.", column, val.Title, val.ID);
							monitoredScopeToLogResponseData.AppendNote("NotAvailableHandlerColumnName", column.ColumnName.ToString());
							monitoredScopeToLogResponseData.AppendNote("NotAvailableHandlerColumnDataType", column.DataType.ToString());
						}
						else if (!columnToSPFieldHandler.TransferData(val2, row))
						{
							ULS.SendTraceTag(21001680u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ExecuteDataExport. Failed to transfer data column '{0}' of a row of the database to an SP List item for SharePoint List '{1}'; ListId='{2}'.", column, val.Title, val.ID);
							result = false;
							monitoredScopeToLogResponseData.AppendNote("FailedTransferColumnName", column.ColumnName.ToString());
							monitoredScopeToLogResponseData.AppendNote("FailedTransferColumnDataType", column.DataType.ToString());
							string resourceString5 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Description_UnableToExportColumnData, ((SPItem)val2).ID, val.Title, column.ColumnName, exportableTableIdentifier.TableName, num3, num2, tableData.Rows.Count);
							SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString5);
						}
					}
					ULS.SendTraceTag(21001681u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteDataExport. Start updating SPListItem ID='{0}'; DisplayName='{1}',  to SharePoint SharePoint List '{2}'; ListId='{3}'.", ((SPItem)val2).ID, val2.DisplayName, val.Title, val.ID);
					((SPItem)val2).Update();
					ULS.SendTraceTag(21001682u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ExecuteDataExport. Updated SPListItem ID='{0}'; DisplayName='{1}',  to SharePoint SharePoint List '{2}'; ListId='{3}'.", ((SPItem)val2).ID, val2.DisplayName, val.Title, val.ID);
					num3++;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(21001683u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListModerator.ExecuteDataExport. Failed to add a data row with Exception.");
					monitoredScopeToLogResponseData.AppendNote("ExceptionTransferListTitle", val.Title);
					monitoredScopeToLogResponseData.AppendNote("ExceptionTransferListId", val.ID.ToString());
					monitoredScopeToLogResponseData.AppendNote("ExceptionTransferListItemCount", val.ItemCount);
					monitoredScopeToLogResponseData.AppendNote("ExceptionTransferExportedRowsForDataExport", num3);
					monitoredScopeToLogResponseData.AppendNote("ExceptionTransferProcessedRowsForDataExport", num2);
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					result = false;
					string resourceString6 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Description_UnableToUpdateItem, val.Title, exportableTableIdentifier.TableName, num3, num2, tableData.Rows.Count);
					SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString6);
				}
				if (num2 % 100 == 0)
				{
					string resourceString7 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Description_ProgressRows, val.Title, exportableTableIdentifier.TableName, num3, num2, tableData.Rows.Count);
					SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString7);
				}
			}
			monitoredScopeToLogResponseData.AppendNote("ExportedRowsForDataExport", num3);
			string resourceString8 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportData_Description_ProgressTables, num3, val.Title, exportableTableIdentifier.TableName, num, AppDataManager.ExportableTableIdentifiers.Count);
			SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString8);
		}
		SPObjectManager.ProgressLogManager.LogMessageStepEnd(resourceString);
		return result;
	}

	private bool PopulateLookupFields()
	{
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected O, but got Unknown
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.MigrateLookup);
		monitoredScopeToLogResponseData.UsageData.DatabaseName = AppDataManager.AppDatabase.Name;
		bool result = true;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TransferLookup_Title);
		SPObjectManager.ProgressLogManager.LogMessageStepStart(resourceString);
		foreach (DataTableIdentifier exportableTableIdentifier in AppDataManager.ExportableTableIdentifiers)
		{
			num++;
			SPList val = SPObjectManager.EnsureSPList(exportableTableIdentifier);
			if (val == null)
			{
				ULS.SendTraceTag(21285007u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. No SharePoint List for a Table '{0}'. Continue.", exportableTableIdentifier.TableName);
				continue;
			}
			int num4 = 0;
			int num5 = 0;
			DataTable tableData = AppDataManager.GetTableData(exportableTableIdentifier);
			foreach (DataColumn column in tableData.Columns)
			{
				IColumnToSPFieldHandler columnToSPFieldHandler = ColumnToSPFieldModerator.GetColumnToSPFieldHandler(AppDataManager, SPObjectManager.ProgressLogManager, exportableTableIdentifier, column);
				if (columnToSPFieldHandler == null)
				{
					ULS.SendTraceTag(21285008u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. No ColumnToSPFieldHandler to handle data column '{0}'.", column);
					continue;
				}
				if (!(columnToSPFieldHandler is ColumnToSPFieldHandlerLookup))
				{
					ULS.SendTraceTag(21285009u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. Data column '{0}' is not for Lookup.", column);
					continue;
				}
				num4++;
				ColumnToSPFieldHandlerLookup columnToSPFieldHandlerLookup = (ColumnToSPFieldHandlerLookup)columnToSPFieldHandler;
				SPField val3;
				using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData2 = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.MigrateLookup, "CreateLookupField"))
				{
					SPRelationshipDeleteBehavior val2 = ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints(AppDataManager, exportableTableIdentifier, column);
					ULS.SendTraceTag(21285010u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. SPRelationshipDeleteBehavior '{0}' for Data Column '{1}' to the SharePoint List '{1}'; ListId='{2}'.", val2, column, val.Title, val.ID);
					monitoredScopeToLogResponseData2.AppendNote("ListNameForLookupField", val.Title);
					monitoredScopeToLogResponseData2.AppendNote("ListIdForLookupField", val.ID.ToString());
					monitoredScopeToLogResponseData2.AppendNote("ColumnNameForLookupField", column.ColumnName);
					monitoredScopeToLogResponseData2.AppendNote("ColumnDeleteBehaviorForLookupField", ((object)val2).ToString());
					ULS.SendTraceTag(21285011u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. Data Column '{0}' is Lookup. Setting up the SharePoint List '{1}'; ListId='{2}'.", column, val.Title, val.ID);
					val3 = columnToSPFieldHandlerLookup.PrepareLookupField(val, val2);
					if (val3 == null)
					{
						ULS.SendTraceTag(21285012u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. Unable to prepare SharePoint list for Lookup Data column '{0}' for the SharePoint List '{1}'; ListId='{2}'.", column, val.Title, val.ID);
						string resourceString2 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TransferLookup_Description_NotSupportedColumn, column.ColumnName, exportableTableIdentifier.TableName);
						SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.NotSupported, resourceString, resourceString2);
						monitoredScopeToLogResponseData2.AppendNote("UnablePrepLookupListNameForLookupField", val.Title);
						monitoredScopeToLogResponseData2.AppendNote("UnablePrepLookupListIdForLookupField", val.ID.ToString());
						monitoredScopeToLogResponseData2.AppendNote("UnablePrepLookupColumnNameForLookupField", column.ColumnName);
						continue;
					}
					num5++;
				}
				using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData3 = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.MigrateLookup, "AssociateLookupItems");
				int num6 = 0;
				int num7 = 0;
				ULS.SendTraceTag(21285013u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. Start to map Lookup Data column '{0}' and corresponding field of SharePoint List '{1}'; ListId='{2}'.", column, val.Title, val.ID);
				foreach (SPListItem item in (SPBaseCollection)val.Items)
				{
					SPListItem val4 = item;
					num6++;
					ULS.SendTraceTag(21285014u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. Mapping lookup field of '{0}'/'{1}' list items on SharePoint List '{2}'; ListId='{3}'.", num6, ((SPBaseCollection)val.Items).Count, val.Title, val.ID);
					if (!columnToSPFieldHandlerLookup.AssociateIndexToLookupField(val4))
					{
						ULS.SendTraceTag(21285015u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.PopulateLookupFields. Failed to Map the list item '{0}' for Lookup Data column '{1}' on SharePoint List '{2}'; ListId='{3}'.", ((SPItem)val4).ID, column, val.Title, val.ID);
						monitoredScopeToLogResponseData3.AppendNote("FailedAssociateListIdForLookupItems", val.ID.ToString());
						monitoredScopeToLogResponseData3.AppendNote("FailedAssociateListItemIdForLookup", ((SPItem)val4).ID);
						monitoredScopeToLogResponseData3.AppendNote("FailedAssociateListItemListItemsCount", val.ItemCount);
						monitoredScopeToLogResponseData3.AppendNote("FailedAssociateListItemProcessedListItemsCount", num6);
						monitoredScopeToLogResponseData3.AppendNote("FailedAssociateListItemAssociatedListItemsCount", num7);
						result = false;
						string resourceString3 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TransferLookup_Description_UnableToResolveLookup, val.Title, ((SPItem)val4).ID, column, exportableTableIdentifier.TableName);
						SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Error, resourceString, resourceString3);
					}
					else
					{
						num7++;
					}
					if (num6 % 100 == 0)
					{
						string resourceString4 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TransferLookup_Description_ProgressItems, val.Title, column.ColumnName, exportableTableIdentifier.TableName, num7, num6, ((SPBaseCollection)val.Items).Count);
						SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString4);
					}
				}
				monitoredScopeToLogResponseData3.AppendNote("ListNameForLookupItems", val.Title);
				monitoredScopeToLogResponseData3.AppendNote("ListIdForLookupItems", val.ID.ToString());
				monitoredScopeToLogResponseData3.AppendNote("TotalListItemsForLookup", val.ItemCount);
				monitoredScopeToLogResponseData3.AppendNote("AssociatedListItemsForLookup", num7);
				string resourceString5 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TransferLookup_Description_ProgressFields, num7, val3.Title, val.Title, column.ColumnName, exportableTableIdentifier.TableName, ((SPBaseCollection)val.Items).Count);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString5);
			}
			if (num4 > 0)
			{
				num2++;
			}
			if (num5 > 0)
			{
				num3++;
			}
			monitoredScopeToLogResponseData.AppendNote("ListNameForLookup", val.Title);
			monitoredScopeToLogResponseData.AppendNote("ListIdForLookup", val.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("ProcessedLookupFieldsCount", num4);
			monitoredScopeToLogResponseData.AppendNote("AssociatedLookupFieldsCount", num5);
			string resourceString6 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TransferLookup_Description_ProgressLists, val.Title, exportableTableIdentifier.TableName, num, AppDataManager.ExportableTableIdentifiers.Count);
			SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString6);
		}
		monitoredScopeToLogResponseData.AppendNote("TotalExportableTableCount", AppDataManager.ExportableTableIdentifiers.Count);
		monitoredScopeToLogResponseData.AppendNote("ExistsLookupListsCount", num2);
		monitoredScopeToLogResponseData.AppendNote("AssociatedLookupListsCount", num3);
		SPObjectManager.ProgressLogManager.LogMessageStepEnd(resourceString);
		return result;
	}

	private void SwitchToSharePointIDField()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.MigrateIndex);
		monitoredScopeToLogResponseData.UsageData.DatabaseName = AppDataManager.AppDatabase.Name;
		int num = 0;
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_SwitchToSharePointID_Title);
		SPObjectManager.ProgressLogManager.LogMessageStepStart(resourceString);
		foreach (DataTableIdentifier exportableTableIdentifier in AppDataManager.ExportableTableIdentifiers)
		{
			num++;
			SPList val = SPObjectManager.EnsureSPList(exportableTableIdentifier);
			if (val == null)
			{
				ULS.SendTraceTag(21285016u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.SwitchToSharePointIDField. No SharePoint List for a Table '{0}'. Continue.", exportableTableIdentifier.TableName);
				continue;
			}
			SPField sPField = ExportToSharePointListSPObjectManager.GetSPField(val, "ID");
			if (sPField != null)
			{
				ULS.SendTraceTag(21285017u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.SwitchToSharePointIDField. Showing SharePoint ID Field for SharePoint List '{0}'; ListId='{1}'", val.Title, val.ID);
				ExportToSharePointListSPObjectManager.SetAndRegisterSPField(sPField, addFieldToDefaultView: true);
				ExportToSharePointListSPObjectManager.MoveSPFieldToDefaultViewFirstColumn(sPField);
				string resourceString2 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_SwitchToSharePointID_Description_ShowIDField, sPField.Title, val.Title, exportableTableIdentifier.TableName);
				SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString2);
			}
			else
			{
				monitoredScopeToLogResponseData.AppendNote("MissingSharePointIDFieldListId", val.ID.ToString());
				monitoredScopeToLogResponseData.AppendNote("MissingSharePointIDFieldListTitle", val.Title);
			}
			DataTable tableData = AppDataManager.GetTableData(exportableTableIdentifier);
			foreach (DataColumn column in tableData.Columns)
			{
				if (AppDataManager.IsIdentityColumn(exportableTableIdentifier, column))
				{
					string sPFieldNameFromColumnName = ExportToSharePointListSPObjectManager.GetSPFieldNameFromColumnName(column.ColumnName);
					SPField val2 = ExportToSharePointListSPObjectManager.TryGetSPField(val, sPFieldNameFromColumnName);
					if (val2 != null)
					{
						ULS.SendTraceTag(21285018u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.SwitchToSharePointIDField. Hiding ID Field '{0}' from Database ID Column '{1}' ported over to SharePoint List '{2}'; ListId='{3}'", sPFieldNameFromColumnName, column.ColumnName, val.Title, val.ID);
						ExportToSharePointListSPObjectManager.SetSPFieldHidden(val2, hidden: true);
						string resourceString3 = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_SwitchToSharePointID_Description_HideIdentityColumn, val2.Title, val.Title, column.ColumnName, exportableTableIdentifier.TableName);
						SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, resourceString3);
					}
					else
					{
						monitoredScopeToLogResponseData.AppendNote("MissingAppTableIdentityFieldListId", val.ID.ToString());
						monitoredScopeToLogResponseData.AppendNote("MissingAppTableIdentityFieldListTitle", val.Title);
						monitoredScopeToLogResponseData.AppendNote("MissingAppTableIdentityColumnName", column.ColumnName);
					}
				}
			}
		}
		SPObjectManager.ProgressLogManager.LogMessageStepEnd(resourceString);
	}

	private static SPRelationshipDeleteBehavior ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints(ExportToSharePointListAppDataManager appDataManager, DataTableIdentifier tableIdentifier, DataColumn dataColumn)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		DataTable columnForeignKeyConstraints = appDataManager.GetColumnForeignKeyConstraints(tableIdentifier, dataColumn.ColumnName);
		if (columnForeignKeyConstraints == null)
		{
			ULS.SendTraceTag(21285019u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints: Failed to query foreign key constraints for table '{0}', Column {1}", tableIdentifier.TableName, dataColumn.ColumnName);
			return (SPRelationshipDeleteBehavior)0;
		}
		if (columnForeignKeyConstraints.Rows.Count > 1)
		{
			ULS.SendTraceTag(21285020u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints: Unexpected to see multiple '{0}' foreign key constraints found for table '{1}', Column {2}", columnForeignKeyConstraints.Rows.Count, tableIdentifier.TableName, dataColumn.ColumnName);
		}
		ULS.SendTraceTag(21285021u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints: Found '{0}' constraints for table '{1}', Column {2}", columnForeignKeyConstraints.Rows.Count, tableIdentifier.TableName, dataColumn.ColumnName);
		SPRelationshipDeleteBehavior val = (SPRelationshipDeleteBehavior)0;
		if (columnForeignKeyConstraints.Rows.Count == 0)
		{
			ULS.SendTraceTag(21285022u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints: No Constraint found for table '{0}', Column {1}", tableIdentifier.TableName, dataColumn.ColumnName);
			val = (SPRelationshipDeleteBehavior)0;
		}
		foreach (DataRow row in columnForeignKeyConstraints.Rows)
		{
			string text = (string)row["delete_rule"];
			ULS.SendTraceTag(21285023u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints: Found delete rule '{0}' for table '{1}', Column {2}", text, tableIdentifier.TableName, dataColumn.ColumnName);
			if (string.Compare(text, "CASCADE", StringComparison.OrdinalIgnoreCase) == 0)
			{
				val = (SPRelationshipDeleteBehavior)1;
				continue;
			}
			if (string.Compare(text, "NO ACTION", StringComparison.OrdinalIgnoreCase) == 0)
			{
				val = (SPRelationshipDeleteBehavior)2;
				continue;
			}
			ULS.SendTraceTag(21285024u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListModerator.ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints: Found unexpected delete rule '{0}' for table '{1}', Column {2}", text, tableIdentifier.TableName, dataColumn.ColumnName);
		}
		ULS.SendTraceTag(21285025u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListModerator.ResolveSPRelationshipDeleteBehaviorFromTableColumnForeignKeyConstraints: Returning SP Delete Behavior '{0}' for table '{1}', Column {2}", val, tableIdentifier.TableName, dataColumn.ColumnName);
		return val;
	}

	internal void MarkExportStarted()
	{
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportStarted);
		SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, string.Empty);
		SPObjectManager.ProgressLogManager.SendNotification(ExportToSharePointListNotificationHandler.NotificationCategory.Started);
	}

	internal void MarkExportStartFailed()
	{
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_ExportStartFailed);
		SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, string.Empty);
		SPObjectManager.ProgressLogManager.SendNotification(ExportToSharePointListNotificationHandler.NotificationCategory.StartFailed);
	}

	internal void MarkExportSucceeded()
	{
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_AllComplete);
		SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, string.Empty);
		SPObjectManager.ProgressLogManager.SendNotification(ExportToSharePointListNotificationHandler.NotificationCategory.Completed);
	}

	internal void MarkExportCompletedWithError()
	{
		string resourceString = SPObjectManager.ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_AllCompleteWithError);
		SPObjectManager.ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Information, resourceString, string.Empty);
		SPObjectManager.ProgressLogManager.SendNotification(ExportToSharePointListNotificationHandler.NotificationCategory.CompletedWithError);
	}
}
