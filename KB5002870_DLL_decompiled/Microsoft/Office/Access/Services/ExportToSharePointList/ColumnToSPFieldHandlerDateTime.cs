using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerDateTime : ColumnToSPFieldHandlerWithAccessObject
{
	private const string FormatTimeGeneralDate = "General Date";

	private const string FormatTimeLongDate = "Long Date";

	private const string FormatTimeShortDate = "Short Date";

	internal ColumnToSPFieldHandlerDateTime(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)4)
	{
	}

	protected override void PrepareFieldSettings(SPField spField)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			bool flag = false;
			SPFieldDateTime val = (SPFieldDateTime)spField;
			if ((int)val.CalendarType != 0 && (int)val.CalendarType != 1)
			{
				ULS.SendTraceTag(21079838u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerDateTime.PrepareFieldSettings: Resetting Calendar type of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.CalendarType, (object)(SPCalendarType)0, spField.ParentList.Title, spField.ParentList.ID);
				val.CalendarType = (SPCalendarType)0;
				flag = true;
			}
			SPDateTimeFieldFormatType val2 = (SPDateTimeFieldFormatType)1;
			if (AccessObjectProperties.HasProperties && IsDateOnlyFormat(AccessObjectProperties.Format))
			{
				ULS.SendTraceTag(21079839u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerDateTime.PrepareFieldSettings: Format of Field '{0}' is '{1}', which is for Date Only. SharePoint List='{2}'; ListId='{3}'.", FieldName, AccessObjectProperties.Format, spField.ParentList.Title, spField.ParentList.ID);
				val2 = (SPDateTimeFieldFormatType)0;
			}
			if (val.DisplayFormat != val2)
			{
				ULS.SendTraceTag(21079840u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerDateTime.PrepareFieldSettings: Resetting Display format of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.DisplayFormat, val2, spField.ParentList.Title, spField.ParentList.ID);
				val.DisplayFormat = val2;
				flag = true;
			}
			if (flag)
			{
				((SPField)val).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079841u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerDateTime.PrepareFieldSettings: Failed to Update settings for SharePoint List Field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
		}
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		bool result = false;
		ULS.SendTraceTag(21079842u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerDateTime.SetValue: Start    Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		string text = dataRow[base.ColumnName].ToString();
		string text2 = text;
		if (IsTimeOnlyFormat(base.Datacolumn.DataType.UnderlyingSystemType))
		{
			ULS.SendTraceTag(21079843u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerDateTime.SetValue: Convert time-only data to datetime data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
			text2 = string.Format(CultureInfo.InvariantCulture, "1/1/1900 {0}", new object[1] { text });
		}
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ExportAppData, "Set DateTime"))
		{
			monitoredScopeToLogResponseData.UsageData.DatabaseName = base.TableIdentifier.DatabaseName;
			try
			{
				SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
				spListItem[val.Id] = text2;
				result = true;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21079872u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerDateTime.SetValue: Exception while setting data from data string '{0}' for field '{1}' on the SharePoint List='{2}'; ListId='{3}'.", text, FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
				monitoredScopeToLogResponseData.AppendNote("FailedDateTimeString", text);
				monitoredScopeToLogResponseData.AppendNote("FailedDateTimeStringToField", text2);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
			}
		}
		ULS.SendTraceTag(21079873u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerDateTime.SetValue: Complete Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return result;
	}

	private static bool IsDateOnlyFormat(string formatTime)
	{
		string[] array = new string[2] { "Long Date", "Short Date" };
		foreach (string strB in array)
		{
			if (string.Compare(formatTime, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsTimeOnlyFormat(Type formatType)
	{
		if (formatType == typeof(TimeSpan))
		{
			return true;
		}
		if (formatType != typeof(DateTime))
		{
			ULS.SendTraceTag(21079874u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerDateTime.IsTimeOnlyFormat: Given type '{0}' is not for DateTime/Time", formatType.ToString());
		}
		return false;
	}
}
