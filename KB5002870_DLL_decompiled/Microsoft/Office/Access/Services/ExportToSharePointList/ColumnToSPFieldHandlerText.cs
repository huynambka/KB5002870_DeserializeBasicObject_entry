using System;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerText : ColumnToSPFieldHandlerWithAccessObject
{
	protected int MaxTextLength = 63999;

	protected int SubTextLength = 30;

	internal ColumnToSPFieldHandlerText(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)3)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (accessProperties.HasProperties && 0 < dataColumn.MaxLength && dataColumn.MaxLength < 255 && string.Compare(accessProperties.TextType, "SingleLine", StringComparison.OrdinalIgnoreCase) == 0)
		{
			base.FieldType = (SPFieldType)2;
			MaxTextLength = dataColumn.MaxLength;
			ULS.SendTraceTag(21079828u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerText ctor: Field for DataColumn '{0}' set Type as '{1}', MaxTextLength '{2}' for TextType '{3}' .", dataColumn, base.FieldType, MaxTextLength, AccessObjectProperties.TextType);
		}
	}

	protected override void PrepareFieldSettings(SPField spField)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		if ((int)spField.Type != 2)
		{
			return;
		}
		SPFieldText val = (SPFieldText)spField;
		if (0 < val.MaxLength && val.MaxLength < MaxTextLength)
		{
			try
			{
				ULS.SendTraceTag(21079829u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerText.PrepareFieldSettings: Resetting MaxLength of Text Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.MaxLength, MaxTextLength, ((SPField)val).ParentList.Title, ((SPField)val).ParentList.ID);
				val.MaxLength = MaxTextLength;
				((SPField)val).Update();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21079830u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerText.PrepareFieldSettings: Failed to Set MaxLength of Text Field '{0}' from '{1}' to '{2}' on the SharePoint List='{3}'; ListId='{4}'.", FieldName, val.MaxLength, MaxTextLength, ((SPField)val).ParentList.Title, ((SPField)val).ParentList.ID);
			}
		}
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		string text = (string)dataRow[base.ColumnName];
		string text2 = FilterDataString(text);
		if (text2.Length != text.Length && ProgressLogManager != null)
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ExportAppData, "TruncatedString");
			monitoredScopeToLogResponseData.UsageData.DatabaseName = base.TableIdentifier.DatabaseName;
			int length = Math.Min(text.Length, SubTextLength);
			string text3 = text.Substring(0, length);
			string resourceString = ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TextTruncated_Title);
			string resourceString2 = ProgressLogManager.GetResourceString(StringManager.StringId.ExportToSharePointList_ProgressLog_TextTruncated_Description, text3, text.Length, MaxTextLength, ((SPItem)spListItem).ID, FieldName, spListItem.ParentList.Title, base.ColumnName, base.TableIdentifier.TableName);
			ProgressLogManager.LogMessage(ExportToSharePointListSPProgressLogManager.LogCategory.Warning, resourceString, resourceString2);
			monitoredScopeToLogResponseData.AppendNote("TruncatedStringOriginalLength", text.Length);
			monitoredScopeToLogResponseData.AppendNote("TruncatedStringTruncatedLength", text2.Length);
			ULS.SendTraceTag(21079833u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ColumnToSPFieldHandlerText.FilterDataString: Truncate string. String to transfer from database to SharePoint list exceeded the limit. String Length='{0}' Limit='{1}' for field '{2}'.", text.Length, MaxTextLength, FieldName);
		}
		ULS.SendTraceTag(21079831u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerText.SetValue: Start    Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val.Id] = text2;
		ULS.SendTraceTag(21079832u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerText.SetValue: Complete Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}

	private string FilterDataString(string dataString)
	{
		if (dataString.Length > MaxTextLength)
		{
			return dataString.Substring(0, MaxTextLength);
		}
		return dataString;
	}
}
