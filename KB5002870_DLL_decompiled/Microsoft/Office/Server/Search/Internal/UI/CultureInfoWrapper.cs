using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Internal.UI;

[Serializable]
public sealed class CultureInfoWrapper
{
	public DateTimeFormatInfo dateTimeFormat;

	public string name;

	public int lcid;

	public NumberFormatInfo numberFormat;

	public int? calendarType;
}
