using System;
using System.Globalization;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionDateObjectForXsltCommand
{
	internal ExtensionDateObjectForXsltCommand()
	{
	}

	public static object now()
	{
		ProcessorObject processorObject = new ProcessorObject(new NameTable());
		processorObject.Mode = ProcessorObject.ExecutionMode.Xsl;
		return NowInternal(processorObject);
	}

	public static object today()
	{
		ProcessorObject processorObject = new ProcessorObject(new NameTable());
		processorObject.Mode = ProcessorObject.ExecutionMode.Xsl;
		return TodayInternal(processorObject);
	}

	public static object adddays(string date, string days)
	{
		return AddDaysInternal(date, days);
	}

	public static object addseconds(string datetime, string seconds)
	{
		return AddSecondsInternal(datetime, seconds);
	}

	internal static string NowInternal(XsltContext xsltContext)
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item == null)
		{
			return null;
		}
		ProcessorObject processorObject = (ProcessorObject)xsltContext;
		return processorObject.Mode switch
		{
			ProcessorObject.ExecutionMode.Calculations => DateFormattingInfo.AdjustUtcToSPLocalTime(DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture), 
			ProcessorObject.ExecutionMode.Xsl => item.MainDocument.NowAsOfLoad, 
			_ => string.Empty, 
		};
	}

	internal static string TodayInternal(XsltContext xsltContext)
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item == null)
		{
			return null;
		}
		ProcessorObject processorObject = (ProcessorObject)xsltContext;
		return processorObject.Mode switch
		{
			ProcessorObject.ExecutionMode.Calculations => DateFormattingInfo.AdjustUtcToSPLocalTime(DateTime.UtcNow).Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 
			ProcessorObject.ExecutionMode.Xsl => item.MainDocument.TodayAsOfLoad, 
			_ => string.Empty, 
		};
	}

	internal static string AddDaysInternal(string absoluteDate, string incrementDays)
	{
		if (string.IsNullOrEmpty(absoluteDate) || string.IsNullOrEmpty(incrementDays))
		{
			return "";
		}
		if (!DateCalculationHelper(absoluteDate, incrementDays, seconds: false, out var output))
		{
			return "#ERR?";
		}
		if (absoluteDate.IndexOf('T') == -1)
		{
			if (absoluteDate.IndexOf(":", StringComparison.Ordinal) != -1)
			{
				return "#ERR?";
			}
			return output.Substring(0, output.IndexOf('T'));
		}
		return output;
	}

	internal static string AddSecondsInternal(string absoluteTime, string incrementSeconds)
	{
		if (string.IsNullOrEmpty(absoluteTime) || string.IsNullOrEmpty(incrementSeconds))
		{
			return "";
		}
		if (!DateCalculationHelper(absoluteTime, incrementSeconds, seconds: true, out var output))
		{
			return "#ERR?";
		}
		if (absoluteTime.IndexOf('T') == -1 && absoluteTime.IndexOf('-') == -1 && absoluteTime.IndexOf('/') == -1)
		{
			int num = output.IndexOf('T') + 1;
			return output.Substring(num, output.Length - num);
		}
		return output;
	}

	private static bool DateCalculationHelper(string absolute, string increment, bool seconds, out string output)
	{
		output = null;
		if (!DateTime.TryParse(absolute, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return false;
		}
		int result2;
		if (increment.Length == 0)
		{
			result2 = 0;
		}
		else if (!int.TryParse(increment, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
		{
			return false;
		}
		result = ((!seconds) ? result.AddDays(result2) : result.AddSeconds(result2));
		output = XmlConvert.ToString(result, XmlDateTimeSerializationMode.Unspecified);
		return true;
	}
}
