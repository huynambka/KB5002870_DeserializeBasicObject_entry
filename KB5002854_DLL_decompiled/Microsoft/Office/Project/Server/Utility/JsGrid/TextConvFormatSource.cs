using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class TextConvFormatSource
{
	public class SourceInfo
	{
		public string FormatFieldName { get; private set; }

		public ConversionType ConversionType { get; private set; }

		public Func<int, bool> FormatValidator => ConversionType switch
		{
			ConversionType.Duration => IsDurationFormatValid, 
			ConversionType.WorkRate => IsWorkRateFormatValid, 
			ConversionType.Work => IsWorkFormatValid, 
			_ => null, 
		};

		public SourceInfo(string formatFieldName, ConversionType convType)
		{
			FormatFieldName = formatFieldName;
			ConversionType = convType;
		}

		public int GetFormatFromLocalizedString(TextConverter textConv, string locString)
		{
			switch (ConversionType)
			{
			case ConversionType.Duration:
			{
				if (!textConv.Duration.TryParse(locString, out IDuration result3))
				{
					return -1;
				}
				return (int)result3.Format;
			}
			case ConversionType.WorkRate:
			{
				if (!textConv.WorkRate.TryParse(locString, out IWorkRate result2))
				{
					return -1;
				}
				return (int)result2.Format;
			}
			case ConversionType.Work:
			{
				if (!textConv.Work.TryParse(locString, out IWork result))
				{
					return -1;
				}
				return (int)result.Format;
			}
			default:
				return -1;
			}
		}
	}

	private static readonly Dictionary<string, SourceInfo> _sourceInfoMap = new Dictionary<string, SourceInfo>
	{
		{
			"TASK_DUR",
			new SourceInfo("TASK_DUR_FMT", ConversionType.Duration)
		},
		{
			"TASK_SCHED_DUR",
			new SourceInfo("TASK_SCHED_DUR_FMT", ConversionType.Duration)
		},
		{
			"TASK_LEVELING_DELAY",
			new SourceInfo("TASK_LEVELING_DELAY_FMT", ConversionType.Duration)
		},
		{
			"ASSN_DELAY",
			new SourceInfo("ASSN_DELAY_FMT", ConversionType.Duration)
		},
		{
			"DUR_VALUE",
			new SourceInfo("DUR_FMT", ConversionType.Duration)
		},
		{
			"RES_OVT_RATE",
			new SourceInfo("RES_OVT_RATE_FMT", ConversionType.WorkRate)
		},
		{
			"RES_STD_RATE",
			new SourceInfo("RES_STD_RATE_FMT", ConversionType.WorkRate)
		}
	};

	private static readonly HashSet<string> _formatFields = new HashSet<string>(_sourceInfoMap.Values.Select((SourceInfo sourceInfo) => sourceInfo.FormatFieldName));

	public static SourceInfo GetFormatSourceInfo(string fieldName)
	{
		_sourceInfoMap.TryGetValue(fieldName, out var value);
		return value;
	}

	public static bool IsFormatField(string fieldName)
	{
		return _formatFields.Contains(fieldName);
	}

	private static bool IsWorkFormatValid(int format)
	{
		if (format != -1 && format != -2 && format != 3)
		{
			return Enum.IsDefined(typeof(WorkFormatType), format);
		}
		return false;
	}

	private static bool IsWorkRateFormatValid(int format)
	{
		return Enum.IsDefined(typeof(WorkRateFormatType), format);
	}

	private static bool IsDurationFormatValid(int format)
	{
		int num = format & -33;
		if (num != -1 && num != -2 && num != 21 && num != 7)
		{
			return Enum.IsDefined(typeof(DurationFormatType), num);
		}
		return false;
	}
}
