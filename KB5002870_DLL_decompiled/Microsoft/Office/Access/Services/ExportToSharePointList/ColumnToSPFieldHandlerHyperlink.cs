using System;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerHyperlink : ColumnToSPFieldHandlerWithAccessObject
{
	private const string TextTypeHyperlink = "Hyperlink";

	internal ColumnToSPFieldHandlerHyperlink(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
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
			SPUrlFieldFormatType val2 = (SPUrlFieldFormatType)0;
			if (val.DisplayFormat != val2)
			{
				ULS.SendTraceTag(21079834u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerHyperlink.PrepareFieldSettings: Resetting Display format of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.DisplayFormat, val2, spField.ParentList.Title, spField.ParentList.ID);
				val.DisplayFormat = val2;
				((SPField)val).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079835u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerHyperlink.PrepareFieldSettings: Failed to Reset Display format of Hyperlink Field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
		}
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		ULS.SendTraceTag(21079836u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerHyperlink.SetValue: Start    Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPFieldUrlValue val = new SPFieldUrlValue();
		string hyperlink = (string)dataRow[base.ColumnName];
		SharedHelper.ParseHyperlinkString(hyperlink, out var href, out var description);
		val.Url = href;
		val.Description = description;
		SPField val2 = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val2.Id] = val;
		ULS.SendTraceTag(21079837u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerHyperlink.SetValue: Complete Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}

	internal static bool IsTextTypeHyperlink(string textType)
	{
		return string.Compare(textType, "Hyperlink", StringComparison.OrdinalIgnoreCase) == 0;
	}
}
