using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA;

public static class RibbonUtility
{
	public static string GenerateDateFormatRibbonFunctions(string ribbonGroupName, PJContext context)
	{
		Dictionary<DateFormatType, string> dateFormatStrings = GetDateFormatStrings(context);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\nfunction GetDateFormatXml()\r\n{\r\n   return '");
		stringBuilder.AppendFormat("<Menu Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu\">", ribbonGroupName);
		stringBuilder.AppendFormat("   <MenuSection Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions\" Sequence=\"10\">", ribbonGroupName);
		stringBuilder.AppendFormat("      <Controls Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.Controls\">", ribbonGroupName);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.ShortDate\" Sequence=\"10\" MenuItemId=\"DateFormat.ShortDate\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.ShortDate]);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.ShortTime\" Sequence=\"20\" MenuItemId=\"DateFormat.ShortTime\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.ShortTime]);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.ShortDateTime\" Sequence=\"30\" MenuItemId=\"DateFormat.ShortDateTime\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.ShortDateTime]);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.LongDate\" Sequence=\"40\" MenuItemId=\"DateFormat.LongDate\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.LongDate]);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.LongDateTime\" Sequence=\"50\" MenuItemId=\"DateFormat.LongDateTime\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.LongDateTime]);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.WeekdayDate\" Sequence=\"60\" MenuItemId=\"DateFormat.WeekdayDate\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.WeekdayDayMonth]);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.MonthDay\" Sequence=\"70\" MenuItemId=\"DateFormat.MonthDay\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.MonthDay]);
		stringBuilder.AppendFormat("         <Button Id=\"Ribbon.ContextualTabs.{0}.Home.DateOptions.DateFormat.Menu.DateOptions.MonthYear\" Sequence=\"80\" MenuItemId=\"DateFormat.MonthYear\" Alt=\"{1}\" Command=\"HandleDateFormat\"  LabelText=\"{1}\" CommandType=\"OptionSelection\"/>", ribbonGroupName, dateFormatStrings[DateFormatType.YearMonth]);
		stringBuilder.AppendFormat("      </Controls>");
		stringBuilder.AppendFormat("   </MenuSection>");
		stringBuilder.AppendFormat("</Menu>");
		stringBuilder.AppendFormat("';\r\n}}\r\n\r\nvar DateFormatEnum = \r\n{{\r\n    shortDate: 1, \r\n    shortTime: 2, \r\n    shortDateTime: 3, \r\n    longDate: 4, \r\n    longDateTime: 5, \r\n    weekDayDate: 6, \r\n    monthDayDate: 7, \r\n    monthYearDate: 8\r\n}}\r\n\r\nfunction GetDateFormatString(dateFormat)\r\n{{\r\n   switch (dateFormat)\r\n   {{\r\n      case DateFormatEnum.shortDate:\r\n         return '{0}';\r\n      case DateFormatEnum.shortTime:\r\n         return '{1}';\r\n      case DateFormatEnum.shortDateTime:\r\n         return '{2}';\r\n      case DateFormatEnum.longDate:\r\n         return '{3}';\r\n      case DateFormatEnum.longDateTime:\r\n         return '{4}';\r\n      case DateFormatEnum.weekDayDate:\r\n         return '{5}';\r\n      case DateFormatEnum.monthDayDate:\r\n         return '{6}';\r\n      case DateFormatEnum.monthYearDate:\r\n         return '{7}';\r\n   }}\r\n}}\r\n", dateFormatStrings[DateFormatType.ShortDate], dateFormatStrings[DateFormatType.ShortTime], dateFormatStrings[DateFormatType.ShortDateTime], dateFormatStrings[DateFormatType.LongDate], dateFormatStrings[DateFormatType.LongDateTime], dateFormatStrings[DateFormatType.WeekdayDayMonth], dateFormatStrings[DateFormatType.MonthDay], dateFormatStrings[DateFormatType.YearMonth]);
		return stringBuilder.ToString();
	}

	private static Dictionary<DateFormatType, string> GetDateFormatStrings(PJContext context)
	{
		DateTime dateTime = new DateTime(2010, 1, 28, 12, 33, 0);
		TextConverter textConverter = new TextConverter(context);
		Dictionary<DateFormatType, string> dictionary = new Dictionary<DateFormatType, string>();
		dictionary[DateFormatType.ShortDate] = textConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
		dictionary[DateFormatType.ShortTime] = textConverter.Date.ToString(dateTime, DateFormatType.ShortTime);
		dictionary[DateFormatType.ShortDateTime] = textConverter.Date.ToString(dateTime, DateFormatType.ShortDateTime);
		dictionary[DateFormatType.LongDate] = textConverter.Date.ToString(dateTime, DateFormatType.LongDate);
		dictionary[DateFormatType.LongDateTime] = textConverter.Date.ToString(dateTime, DateFormatType.LongDateTime);
		dictionary[DateFormatType.WeekdayDayMonth] = textConverter.Date.ToString(dateTime, DateFormatType.WeekdayDayMonth);
		dictionary[DateFormatType.MonthDay] = textConverter.Date.ToString(dateTime, DateFormatType.MonthDay);
		dictionary[DateFormatType.YearMonth] = textConverter.Date.ToString(dateTime, DateFormatType.YearMonth);
		return dictionary;
	}
}
