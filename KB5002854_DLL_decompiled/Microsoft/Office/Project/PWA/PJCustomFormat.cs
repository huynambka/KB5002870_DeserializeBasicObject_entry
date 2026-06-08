using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PJCustomFormat
{
	private int _nCustomLCID;

	private string _sNumThouSep = "";

	private string _sNumDecSep = "";

	private string _sDateShortMask = "";

	private string _sDateTimeShortMask = "";

	private uint _nNumDigitsPlacement;

	private string _sCurrencySymbol = "";

	public int LCID => _nCustomLCID;

	public string NumThouSep => _sNumThouSep;

	public string NumDecSep => _sNumDecSep;

	public string DateShortMask => _sDateShortMask;

	public string DateTimeShortMask => _sDateTimeShortMask;

	public uint NumDigitsPlacement => _nNumDigitsPlacement;

	public string CurrencySymbol => _sCurrencySymbol;

	public PJCustomFormat(PJContext parentContext)
	{
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		_nCustomLCID = currentCulture.LCID;
		_sNumThouSep = currentCulture.NumberFormat.NumberGroupSeparator + currentCulture.NumberFormat.CurrencyGroupSeparator;
		_sNumDecSep = currentCulture.NumberFormat.NumberDecimalSeparator + currentCulture.NumberFormat.CurrencyDecimalSeparator;
		_sDateShortMask = currentCulture.DateTimeFormat.ShortDatePattern;
		_sDateTimeShortMask = currentCulture.DateTimeFormat.ShortDatePattern + " " + currentCulture.DateTimeFormat.ShortTimePattern;
		_nNumDigitsPlacement = (uint)Math.Max(Math.Min(currentCulture.NumberFormat.CurrencyDecimalDigits, 2), 0);
		_nNumDigitsPlacement = (uint)(_nNumDigitsPlacement + (currentCulture.NumberFormat.CurrencyPositivePattern << 16));
		_sCurrencySymbol = currentCulture.NumberFormat.CurrencySymbol;
		if (parentContext != null)
		{
			string text = TextConverter.CurrencySymbolFromCurrencyCode(parentContext.ServerCurrency);
			if (!string.IsNullOrEmpty(text))
			{
				_sCurrencySymbol = text;
			}
		}
	}
}
