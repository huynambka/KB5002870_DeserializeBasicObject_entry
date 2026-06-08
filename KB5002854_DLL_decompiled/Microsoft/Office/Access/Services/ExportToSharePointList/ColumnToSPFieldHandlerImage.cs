using System;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerImage : ColumnToSPFieldHandlerWithAccessObject
{
	internal ColumnToSPFieldHandlerImage(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)11)
	{
	}

	protected override void PrepareFieldSettings(SPField spField)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPFieldUrl val = (SPFieldUrl)spField;
			SPUrlFieldFormatType val2 = (SPUrlFieldFormatType)1;
			if (val.DisplayFormat != val2)
			{
				ULS.SendTraceTag(21095331u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerImage.PrepareFieldSettings: Resetting Display format of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.DisplayFormat, val2, spField.ParentList.Title, spField.ParentList.ID);
				val.DisplayFormat = val2;
				((SPField)val).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21095360u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerImage.PrepareFieldSettings: Failed to Reset Display format of Hyperlink Field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
		}
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		ULS.SendTraceTag(21095361u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerImage.SetValue: Start    Setting Image link for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		int num = (int)dataRow[base.ColumnName];
		string imageFileName = ExportToSharePointListImageUtility.GetImageFileName(base.TableIdentifier, num);
		string text = ExportToSharePointListSPObjectManager.ResolveImageUrl(spListItem.ParentList.ParentWeb, base.TableIdentifier, num);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(21095362u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ColumnToSPFieldHandlerImage.SetValue: Failed to find Image file for imageId '{0}' for field '{1}' on the SharePoint List='{2}'; ListId='{3}'.", num, FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		}
		SPFieldUrlValue val = new SPFieldUrlValue();
		val.Url = text;
		val.Description = imageFileName;
		SPField val2 = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val2.Id] = val;
		ULS.SendTraceTag(21095363u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerImage.SetValue: Complete Setting Image link for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}
}
