using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal abstract class FormattingInfo
{
	private enum KnownLcid
	{
		UseCurrent = -1
	}

	internal const string DataFormat_datafmt = "datafmt";

	internal const string DataFormat_datafmt2 = "datafmt2";

	internal const string DataFormat_number = "\"number\"";

	internal const string DataFormat_percentage = "\"percentage\"";

	internal const string DataFormat_currency = "\"currency\"";

	internal const string DataFormat_date = "\"date\"";

	internal const string DataFormat_time = "\"time\"";

	internal const string DataFormat_datetime = "\"datetime\"";

	internal const string DataFormat_locale = "locale";

	internal const string DataFormat_numDigits = "numDigits";

	internal const string DataFormat_leadingZero = "leadingZero";

	internal const string DataFormat_grouping = "grouping";

	internal const string DataFormat_decimalSep = "decimalSep";

	internal const string DataFormat_thousandSep = "thousandSep";

	internal const string DataFormat_negativeOrder = "negativeOrder";

	internal const string DataFormat_positiveOrder = "positiveOrder";

	internal const string DataFormat_currencyLocale = "currencyLocale";

	internal const string DataFormat_dateFormat = "dateFormat";

	internal const string DataFormat_timeFormat = "timeFormat";

	internal const string DataFormat_useAltCalendar = "useAltCalendar";

	internal const string DataFormat_englishStringsAlways = "englishStringsAlways";

	internal const string DataFormat_noSeconds = "noSeconds";

	internal const string DataFormat_ShortDate = "Short Date";

	internal const string DataFormat_LongDate = "Long Date";

	internal const string DataFormat_YearMonth = "Year Month";

	internal const string DataFormat_auto = "auto";

	internal const string DataFormat_none = "none";

	internal const string DataFormat_calendar = "calendar";

	protected BaseControl _control;

	private static Regex _splitXslDisplayFormat = new Regex("^(\\\"[^,\\\"]*\\\"),\\\"(?:([^:;\\\"]*):([^;<>\\\"]*);)*\\\"$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private int _cultureLcid;

	private static string addedColons = "：﹕︰׃:";

	private static string addedFSlashes = "／";

	internal virtual int Lcid
	{
		get
		{
			if (_cultureLcid == -1)
			{
				return CultureInfo.CurrentCulture.LCID;
			}
			return _cultureLcid;
		}
	}

	protected void AddErrorOrThrowException(InfoPathResourceManager.Ids iid, ConverterLogId cid, params string[] args)
	{
		if (_control != null)
		{
			_control.Solution.ConverterLog.Add(cid, _control.LogLocation, args);
			return;
		}
		throw new InfoPathLocalizedException(iid, args);
	}

	internal FormattingInfo()
	{
		_cultureLcid = -1;
	}

	internal FormattingInfo(int cultureLcid)
	{
		_cultureLcid = cultureLcid;
	}

	protected FormattingInfo(BaseControl control)
	{
		_cultureLcid = -1;
		_control = control;
	}

	internal abstract string Format(string unformattedValue);

	internal abstract string Unformat(string formattedValue);

	internal static void SplitDisplayFormattingFromXsl(string displayFormat, out string type, out string[] keys, out string[] values)
	{
		Match match = _splitXslDisplayFormat.Match(displayFormat);
		if (!match.Success)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoInvalid, displayFormat);
		}
		type = match.Groups[1].Captures[0].Value;
		CaptureCollection captures = match.Groups[2].Captures;
		CaptureCollection captures2 = match.Groups[3].Captures;
		int count = captures.Count;
		keys = new string[count];
		values = new string[count];
		for (int i = 0; i < count; i++)
		{
			keys[i] = captures[i].Value;
			values[i] = captures2[i].Value;
		}
	}

	protected internal void SetLcid(int lcid)
	{
		if (lcid > 1)
		{
			try
			{
				new CultureInfo(lcid);
			}
			catch (ArgumentException)
			{
				AddErrorOrThrowException(InfoPathResourceManager.Ids.ConverterErrorInvalidLanguage, ConverterLogId.ConverterXslInvalidLcid, string.Concat(lcid), (_control == null) ? "" : _control.SnippetElement.View.Name);
				lcid = -1;
			}
		}
		_cultureLcid = lcid;
	}

	protected internal bool IsUsingCurrentCulture()
	{
		return _cultureLcid == -1;
	}

	internal virtual void RegisterScriptReferences(ScriptIncludes includes, AspxInfoPathControl aspxControl)
	{
		if (aspxControl.Control.SnippetElement == null)
		{
			return;
		}
		FormattingInfo formattingInfo = aspxControl.Control.SnippetElement.FormattingInfo;
		if (formattingInfo != null)
		{
			if (formattingInfo.IsUsingCurrentCulture())
			{
				includes.AddCurrentCultureReference();
			}
			else
			{
				includes.AddCultureReference(formattingInfo.Lcid);
			}
		}
	}

	internal abstract void WriteToScript(ScriptWriter scriptWriter);

	internal static void WriteNoFormattingToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteVariableReference("BaseControl._objNoFormatting");
		scriptWriter.WriteStartArray();
		scriptWriter.WriteEndArray();
		scriptWriter.WriteEndArray();
	}

	public void SerializeBase(EnhancedBinaryWriter writer)
	{
		writer.Write(_cultureLcid);
	}

	public void DeserializeBase(EnhancedBinaryReader reader)
	{
		_cultureLcid = reader.ReadInt32();
	}

	protected static string ReplaceNonLatinDigitsAndPunctuation(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.DecimalDigitNumber)
			{
				stringBuilder.Append(CharUnicodeInfo.GetDigitValue(c));
			}
			else if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.DashPunctuation)
			{
				stringBuilder.Append('-');
			}
			else if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator)
			{
				stringBuilder.Append(' ');
			}
			else if (addedColons.IndexOf(c) >= 0)
			{
				stringBuilder.Append(':');
			}
			else if (addedFSlashes.IndexOf(c) >= 0)
			{
				stringBuilder.Append('/');
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}
}
