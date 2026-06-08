using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Validate
{
	public static bool CheckDate(DateTime dt)
	{
		if (ValidationConst.MinProjectDate <= dt)
		{
			return dt <= ValidationConst.MaxProjectDate;
		}
		return false;
	}

	public static bool CheckCost(decimal cost)
	{
		if (ValidationConst.MinProjectCost <= cost)
		{
			return cost <= ValidationConst.MaxProjectCost;
		}
		return false;
	}

	public static bool CheckWork(double work)
	{
		if (ValidationConst.MinProjectWork <= work)
		{
			return work <= ValidationConst.MaxProjectWork;
		}
		return false;
	}

	public static bool CheckDuration(double dur)
	{
		if (ValidationConst.MinProjectDuration <= dur)
		{
			return dur <= ValidationConst.MaxProjectDuration;
		}
		return false;
	}

	public static bool CheckLinkLag(double dur)
	{
		if (0.0 - ValidationConst.MaxProjectDuration <= dur)
		{
			return dur <= ValidationConst.MaxProjectDuration;
		}
		return false;
	}

	public static bool CheckUnits(decimal units)
	{
		if ((decimal)ValidationConst.MinProjectUnits <= units)
		{
			return units <= (decimal)ValidationConst.MaxProjectUnits;
		}
		return false;
	}

	public static bool CheckName(string name)
	{
		if (name != null)
		{
			return name.Length <= 255;
		}
		return true;
	}

	public static bool CheckDateNoTime(DateTime dt)
	{
		if (CheckDate(dt))
		{
			return dt == dt.Date;
		}
		return false;
	}

	public static bool CheckCustomFieldName(string name)
	{
		if (string.IsNullOrEmpty(name) || name.Length > CustomField.MAX_LEN_MD_PROP_NAME)
		{
			return false;
		}
		if (name.IndexOfAny(CustomField.INVALID_MD_PROP_NAME_CHARS()) >= 0)
		{
			return false;
		}
		return true;
	}

	public static bool CheckLookupTableName(string name)
	{
		if (string.IsNullOrEmpty(name) || name.Length > LookupTables.MAX_LEN_LT_NAME)
		{
			return false;
		}
		if (name.IndexOfAny(LookupTables.INVALID_LT_NAME_CHARS()) >= 0)
		{
			return false;
		}
		return true;
	}

	public static bool CheckCurrencyCode(string currencyCode)
	{
		return new TextConverter(new TranslationFormulaDataProvider.HardwiredEnglishCultureProvider()).IsCurrencyCodeValid(currencyCode);
	}

	public static bool CheckCurrencySymbol(string currencySymbol)
	{
		return new TextConverter(new TranslationFormulaDataProvider.HardwiredEnglishCultureProvider()).IsCurrencySymbolValid(currencySymbol);
	}
}
