using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ValidationBase
{
	private IPlatformContext _context;

	private IPSError _error;

	private DataRow _row;

	protected IPlatformContext Context => _context;

	public ValidationBase(IPlatformContext context)
	{
		_context = context;
		_error = context.Error;
	}

	public void Init(DataRow row)
	{
		_row = row;
	}

	internal virtual void AddGeneralErrorTag(uint ulsID, ULSCat catID, PSErrorID error)
	{
		if (error != PSErrorID.NoError)
		{
			_error.AddGeneralErrorTag(ulsID, catID, "Validation", error);
		}
	}

	internal void AddRowErrorTag(uint ulsID, ULSCat catID, PSErrorID error)
	{
		if (error != PSErrorID.NoError)
		{
			_error.AddRowErrorTag(ulsID, catID, _row, error);
		}
	}

	internal void AddRowErrorTag(uint ulsID, ULSCat catID, string column, PSErrorID error)
	{
		if (error != PSErrorID.NoError)
		{
			_error.AddRowErrorTag(ulsID, catID, _row, column, error);
		}
	}

	internal void AddRowErrorTag(uint ulsID, ULSCat catID, PSErrorID error, string column)
	{
		if (error != PSErrorID.NoError)
		{
			_error.AddRowErrorTag(ulsID, catID, _row, column, error);
		}
	}

	public bool IsNameProperLength(int curValue, int max)
	{
		if (curValue > max)
		{
			return false;
		}
		return true;
	}

	protected void CheckNameLength(int curValue, int max, PSErrorID error, string column)
	{
		if (!IsNameProperLength(curValue, max))
		{
			AddRowErrorTag(942815079u, ULSCat.msoulscat_PS_ProjectServerGeneral, error, column);
		}
	}

	protected void CheckValidDateTime(DateTime curValue, string column)
	{
		if (curValue < ValidationConst.MinProjectDate || curValue >= ValidationConst.MaxProjectDate)
		{
			AddRowErrorTag(942815080u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.GeneralDateNotValid, column);
		}
	}

	protected void CheckRange(int curValue, int minValue, int maxValue, PSErrorID error)
	{
		if (curValue < minValue || curValue > maxValue)
		{
			AddRowErrorTag(942815081u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
		}
	}

	protected void CheckEnum(int curValue, Type type, PSErrorID error)
	{
		if (!Enum.IsDefined(type, curValue))
		{
			AddRowErrorTag(942815082u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
		}
	}

	public bool IsNameValidChars(string name, char[] badChars, bool checkForListSeparator)
	{
		if (string.IsNullOrEmpty(name) || string.Compare(name, name.Trim(), StringComparison.Ordinal) != 0)
		{
			return false;
		}
		if (badChars != null && name.IndexOfAny(badChars) != -1)
		{
			return false;
		}
		if (checkForListSeparator && name.IndexOf(_context.LocaleCulture.TextInfo.ListSeparator, StringComparison.Ordinal) != -1)
		{
			return false;
		}
		return true;
	}

	protected void CheckNameValidChars(string name, char[] badChars, bool checkForListSeparator, PSErrorID error)
	{
		if (!IsNameValidChars(name, badChars, checkForListSeparator))
		{
			if (PSErrorID.ProjectNameInvalid == error)
			{
				_error.AddRowErrorTag(947480881u, ULSCat.msoulscat_PS_ProjectServerGeneral, _row, error, name);
			}
			else
			{
				AddRowErrorTag(942815083u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
			}
		}
	}

	public void CheckNameForOnlyLetters(string name, PSErrorID error)
	{
		if (string.IsNullOrEmpty(name) || string.Compare(name, name.Trim(), StringComparison.Ordinal) != 0)
		{
			AddRowErrorTag(942815084u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
			return;
		}
		for (int i = 0; i < name.Length; i++)
		{
			if (!char.IsLetter(name, i))
			{
				AddRowErrorTag(942815085u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
				break;
			}
		}
	}

	protected void CheckValidChars(string name, char[] badChars, bool checkForListSeparator, PSErrorID error)
	{
		if (badChars != null && name.IndexOfAny(badChars) != -1)
		{
			AddRowErrorTag(942815086u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
		}
		if (checkForListSeparator && name.IndexOf(_context.LocaleCulture.TextInfo.ListSeparator, StringComparison.Ordinal) != -1)
		{
			AddRowErrorTag(942815087u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
		}
	}

	public void CheckNameLengthOrd(int ordinal, PSErrorID error, string column)
	{
		CheckNameLength(((string)_row[ordinal]).Length, 255, error, column);
	}

	public void CheckNameLengthOrd(int ordinal, int max, PSErrorID error)
	{
		CheckNameLength(((string)_row[ordinal]).Length, max, error, "");
	}

	public void CheckNameLengthOrd(int ordinal, PSErrorID error)
	{
		CheckNameLength(((string)_row[ordinal]).Length, 255, error, "");
	}

	public void CheckStringMinLengthOrd(int ordinal, int min, PSErrorID error)
	{
		if (((string)_row[ordinal]).Length < min)
		{
			AddRowErrorTag(942815088u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
		}
	}

	public void CheckValueUnchanged(int ordinal, string expectedValue, PSErrorID error)
	{
		if ((string)_row[ordinal] != expectedValue)
		{
			AddRowErrorTag(942815089u, ULSCat.msoulscat_PS_ProjectServerGeneral, error);
		}
	}

	public void CheckNameValidCharsOrd(int ordinal, char[] badChars, bool checkForListSeparator, PSErrorID error)
	{
		CheckNameValidChars((string)_row[ordinal], badChars, checkForListSeparator, error);
	}

	public void CheckValidCharsOrd(int ordinal, char[] badChars, bool checkForListSeparator, PSErrorID error)
	{
		CheckValidChars((string)_row[ordinal], badChars, checkForListSeparator, error);
	}

	public void CheckRangeOrd(int ordinal, int minValue, int maxValue, PSErrorID error)
	{
		CheckRange((int)_row[ordinal], minValue, maxValue, error);
	}

	public void CheckEnumValue(int value, Type type, PSErrorID error)
	{
		CheckEnum(value, type, error);
	}

	public void CheckEnumOrd(int ordinal, Type type, PSErrorID error)
	{
		CheckEnum((int)_row[ordinal], type, error);
	}

	public void CheckValidDateTimeOrd(int ordinal, string column)
	{
		CheckValidDateTime((DateTime)_row[ordinal], column);
	}

	public void CheckCostOrd(int ordinal, string column)
	{
		if (!Validate.CheckCost((decimal)(double)_row[ordinal]))
		{
			AddRowErrorTag(942815090u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.GeneralCostInvalid, column);
		}
	}

	public void CheckWorkOrd(int ordinal, string column)
	{
		if (!Validate.CheckWork((double)_row[ordinal]))
		{
			AddRowErrorTag(942815091u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.GeneralWorkInvalid, column);
		}
	}

	public void CheckDurationOrd(int ordinal, string column)
	{
		if (!Validate.CheckDuration((int)_row[ordinal]))
		{
			AddRowErrorTag(942815092u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.GeneralDurationInvalid, column);
		}
	}

	public void CheckLinkLagOrd(int ordinal)
	{
		if (!Validate.CheckLinkLag((int)_row[ordinal]))
		{
			AddRowErrorTag(942815093u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.TaskLinkLagInvalid);
		}
	}

	public void CheckUnitsOrd(int ordinal, string column)
	{
		if (!Validate.CheckUnits((decimal)(double)_row[ordinal]))
		{
			AddRowErrorTag(942815094u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.GeneralUnitsInvalid, column);
		}
	}

	public void CheckBool(int ordinal)
	{
		if (_row.IsNull(ordinal))
		{
			AddRowErrorTag(942815095u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.GeneralNotNullColumn);
		}
	}

	public void CheckCurrencyCodeOrd(int ordinal)
	{
		if (!Validate.CheckCurrencyCode((string)_row[ordinal]))
		{
			AddRowErrorTag(880374648u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.ProjectOptCurrencyCodeInvalid);
		}
	}

	public void CheckCurrencySymbolOrd(int ordinal)
	{
		if (!Validate.CheckCurrencySymbol((string)_row[ordinal]))
		{
			AddRowErrorTag(24909705u, ULSCat.msoulscat_PS_ProjectServerGeneral, PSErrorID.ProjectOptCurrencySymbolInvalid);
		}
	}
}
