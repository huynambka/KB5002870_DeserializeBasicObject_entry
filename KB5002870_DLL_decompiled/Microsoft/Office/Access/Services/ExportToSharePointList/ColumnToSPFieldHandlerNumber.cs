using System;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerNumber : ColumnToSPFieldHandlerWithAccessObject
{
	private const string FormatNumberPercent = "Percent";

	internal ColumnToSPFieldHandlerNumber(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)9)
	{
	}

	protected override void PrepareFieldSettings(SPField spField)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			bool flag = false;
			if (AccessObjectProperties.IsCurrency && ProgressLogManager != null)
			{
				string resourceString = ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_CurrencyNotSupported_Title);
				string resourceString2 = ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_CurrencyNotSupported_Description, AccessObjectProperties.CurrencyLocale, AccessObjectProperties.CurrencySymbol, FieldName, spField.ParentList.Title, base.ColumnName, base.TableIdentifier.TableName);
				ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.NotSupported, resourceString, resourceString2);
			}
			SPFieldNumber val = (SPFieldNumber)spField;
			SPNumberFormatTypes val2 = (SPNumberFormatTypes)(-1);
			if (val.DisplayFormat != val2)
			{
				ULS.SendTraceTag(21079875u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerNumber.PrepareFieldSettings: Resetting Display format of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.DisplayFormat, val2, spField.ParentList.Title, spField.ParentList.ID);
				val.DisplayFormat = val2;
				flag = true;
			}
			bool flag2 = false;
			if (AccessObjectProperties.HasProperties && IsPercentFormat(AccessObjectProperties.Format))
			{
				ULS.SendTraceTag(21079876u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerNumber.PrepareFieldSettings: Format of Field '{0}' is '{1}', which is for Percent. SharePoint List='{2}'; ListId='{3}'.", FieldName, AccessObjectProperties.Format, spField.ParentList.Title, spField.ParentList.ID);
				flag2 = true;
			}
			if (val.ShowAsPercentage != flag2)
			{
				ULS.SendTraceTag(21079877u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerNumber.PrepareFieldSettings: Resetting Display as Percentage of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.ShowAsPercentage, flag2, spField.ParentList.Title, spField.ParentList.ID);
				val.ShowAsPercentage = flag2;
				flag = true;
			}
			if (flag)
			{
				((SPField)val).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079878u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerNumber.PrepareFieldSettings: Failed to Reset Display format of Hyperlink Field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
		}
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		ULS.SendTraceTag(21079879u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerNumber.SetValue: Start    Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val.Id] = dataRow[base.ColumnName];
		ULS.SendTraceTag(21079880u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerNumber.SetValue: Complete Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}

	private static bool IsPercentFormat(string format)
	{
		return string.Compare(format, "Percent", StringComparison.OrdinalIgnoreCase) == 0;
	}
}
