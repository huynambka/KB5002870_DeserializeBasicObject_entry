using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerCurrency : ColumnToSPFieldHandlerWithAccessObject
{
	internal ColumnToSPFieldHandlerCurrency(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)10)
	{
	}

	protected override void PrepareFieldSettings(SPField spField)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			bool flag = false;
			SPFieldCurrency val = (SPFieldCurrency)spField;
			SPNumberFormatTypes val2 = (SPNumberFormatTypes)(-1);
			if (((SPFieldNumber)val).DisplayFormat != val2)
			{
				ULS.SendTraceTag(21079881u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerCurrency.PrepareFieldSettings: Resetting Display format of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, ((SPFieldNumber)val).DisplayFormat, val2, spField.ParentList.Title, spField.ParentList.ID);
				((SPFieldNumber)val).DisplayFormat = val2;
				flag = true;
			}
			if (TryResolveLCIDFromLocale(AccessObjectProperties.CurrencyLocale, out var LCID))
			{
				ULS.SendTraceTag(21079882u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerCurrency.PrepareFieldSettings: Currency Locale Id '{0}' for Access Currency Locale '{1}', Symbol '{2}' of Field '{3}'. SharePoint List Item has LCID '{4}'. SharePoint List='{5}'; ListId='{6}'.", LCID, AccessObjectProperties.CurrencyLocale, AccessObjectProperties.CurrencySymbol, FieldName, val.CurrencyLocaleId, spField.ParentList.Title, spField.ParentList.ID);
				if (val.CurrencyLocaleId != LCID)
				{
					ULS.SendTraceTag(21079883u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerCurrency.PrepareFieldSettings: Resetting Currency Locale Id of Field '{0}'. It is '{1}'. Should be '{2}'. SharePoint List='{3}'; ListId='{4}'.", FieldName, val.CurrencyLocaleId, LCID, spField.ParentList.Title, spField.ParentList.ID);
					val.CurrencyLocaleId = LCID;
					flag = true;
				}
			}
			else
			{
				ULS.SendTraceTag(21079884u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ColumnToSPFieldHandlerCurrency.PrepareFieldSettings: Cannot resolve Locale Id for Access Currency Locale '{0}', Symbol '{1}' of Field '{2}'. SharePoint List='{3}'; ListId='{4}'.", AccessObjectProperties.CurrencyLocale, AccessObjectProperties.CurrencySymbol, FieldName, spField.ParentList.Title, spField.ParentList.ID);
			}
			if (flag)
			{
				((SPField)val).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079885u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerCurrency.PrepareFieldSettings: Failed to Reset Display format of Hyperlink Field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
		}
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		ULS.SendTraceTag(21079886u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerCurrency.SetValue: Start    Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val.Id] = dataRow[base.ColumnName];
		ULS.SendTraceTag(21079887u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerCurrency.SetValue: Complete Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}

	private static bool TryResolveLCIDFromLocale(string locale, out int LCID)
	{
		LCID = 0;
		try
		{
			LCID = CultureInfo.GetCultureInfo(locale).LCID;
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079888u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerCurrency.TryResolveLCIDFromLocale: Unable to resolve locale '{0}' with exception.", locale);
		}
		return false;
	}

	private static bool TryGetCurrencySymbolFromLocale(string locale, out string currencySymbol)
	{
		currencySymbol = string.Empty;
		if (!TryResolveLCIDFromLocale(locale, out var LCID))
		{
			return false;
		}
		try
		{
			RegionInfo regionInfo = new RegionInfo(LCID);
			currencySymbol = regionInfo.CurrencySymbol;
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21079889u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerCurrency.TryGetCurrencySymbolFromLocale: Unable to resolve Regional Info for LCID '{0}' with exception.", LCID);
		}
		return false;
	}

	internal static bool IsCurrencySymbolSupported(AccessProperties accessProperties)
	{
		if (!accessProperties.HasProperties || !accessProperties.IsCurrency)
		{
			return false;
		}
		if (!TryGetCurrencySymbolFromLocale(accessProperties.CurrencyLocale, out var currencySymbol))
		{
			return false;
		}
		if (string.Compare(currencySymbol, accessProperties.CurrencySymbol, StringComparison.Ordinal) != 0)
		{
			ULS.SendTraceTag(21079890u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerCurrency.IsCurrencySymbolSupported: Found symbol mismatch between .NET Currency symbol '{0}, which is inferred from Access Currency symbol '{1}' with locale '{2}' based on Windows API EnumSystemLocalesEx.", currencySymbol, accessProperties.CurrencySymbol, accessProperties.CurrencyLocale);
		}
		return true;
	}
}
