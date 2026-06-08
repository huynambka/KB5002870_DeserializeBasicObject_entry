using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Server.Utility;

internal static class ManualFieldUtil
{
	private class ManualField
	{
		public string TextFieldKey { get; set; }

		public string ManualFieldKey { get; set; }

		public string FormatFieldKey { get; set; }

		public string EstFieldKey { get; set; }

		public bool IsBaselineField { get; set; }

		public bool IsDurationField { get; set; }
	}

	private static Lazy<IEnumerable<ManualField>> _manFields = new Lazy<IEnumerable<ManualField>>(() => InitManualFields());

	private static Lazy<IDictionary<string, ManualField>> _manKeyManualFieldMap = new Lazy<IDictionary<string, ManualField>>(() => InitManKeyManualFieldMap());

	private static Lazy<IDictionary<string, ManualField>> _manTxtKeyManualFieldMap = new Lazy<IDictionary<string, ManualField>>(() => InitManTxtKeyManualFieldMap());

	private static Lazy<IDictionary<string, ManualField>> _manEstKeyManualFieldMap = new Lazy<IDictionary<string, ManualField>>(() => InitManEstKeyManualFieldMap());

	private static IEnumerable<ManualField> ManFields => _manFields.Value;

	private static IDictionary<string, ManualField> ManKeyManualFieldMap => _manKeyManualFieldMap.Value;

	private static IDictionary<string, ManualField> ManTxtKeyManualFieldMap => _manTxtKeyManualFieldMap.Value;

	private static IDictionary<string, ManualField> ManEstKeyManualFieldMap => _manEstKeyManualFieldMap.Value;

	public static IEnumerable<string> ManualFields => ManKeyManualFieldMap.Keys;

	private static IEnumerable<ManualField> InitManualFields()
	{
		List<ManualField> list = new List<ManualField>(new ManualField[3]
		{
			new ManualField
			{
				IsDurationField = true,
				IsBaselineField = false,
				ManualFieldKey = "TASK_DUR",
				TextFieldKey = "TASK_DUR_TXT",
				FormatFieldKey = "TASK_DUR_FMT"
			},
			new ManualField
			{
				IsDurationField = false,
				IsBaselineField = false,
				ManualFieldKey = "TASK_START_DATE",
				TextFieldKey = "TASK_START_TXT"
			},
			new ManualField
			{
				IsDurationField = false,
				IsBaselineField = false,
				ManualFieldKey = "TASK_FINISH_DATE",
				TextFieldKey = "TASK_FINISH_TXT"
			}
		});
		for (int i = 0; i <= 10; i++)
		{
			list.Add(new ManualField
			{
				IsDurationField = true,
				IsBaselineField = true,
				ManualFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_{0}", new object[1] { i }),
				TextFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_TXT_{0}", new object[1] { i }),
				FormatFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_DUR_FMT_{0}", new object[1] { i }),
				EstFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_DUR_{0}", new object[1] { i })
			});
			list.Add(new ManualField
			{
				IsDurationField = false,
				IsBaselineField = true,
				ManualFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_FINISH_{0}", new object[1] { i }),
				TextFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_FINISH_TXT_{0}", new object[1] { i }),
				EstFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_FINISH_{0}", new object[1] { i })
			});
			list.Add(new ManualField
			{
				IsDurationField = false,
				IsBaselineField = true,
				ManualFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_START_{0}", new object[1] { i }),
				TextFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_START_TXT_{0}", new object[1] { i }),
				EstFieldKey = string.Format(CultureInfo.InvariantCulture, "TB_BASE_EST_START_{0}", new object[1] { i })
			});
		}
		return list;
	}

	private static IDictionary<string, ManualField> InitManKeyManualFieldMap()
	{
		return ManFields.ToDictionary((ManualField f) => f.ManualFieldKey);
	}

	private static IDictionary<string, ManualField> InitManTxtKeyManualFieldMap()
	{
		return ManFields.ToDictionary((ManualField f) => f.TextFieldKey);
	}

	private static IDictionary<string, ManualField> InitManEstKeyManualFieldMap()
	{
		return ManFields.Where((ManualField m) => m.IsBaselineField).ToDictionary((ManualField f) => f.EstFieldKey);
	}

	public static bool IsManualField(string fieldKey)
	{
		return ManKeyManualFieldMap.ContainsKey(fieldKey);
	}

	public static bool IsDurationField(string fieldKey)
	{
		if (!ManKeyManualFieldMap.ContainsKey(fieldKey))
		{
			return false;
		}
		return ManKeyManualFieldMap[fieldKey].IsDurationField;
	}

	public static bool IsBaselineManualField(string fieldKey)
	{
		if (!ManKeyManualFieldMap.ContainsKey(fieldKey))
		{
			return false;
		}
		return ManKeyManualFieldMap[fieldKey].IsBaselineField;
	}

	public static bool IsBaselineTextField(string fieldKey)
	{
		if (!ManTxtKeyManualFieldMap.ContainsKey(fieldKey))
		{
			return false;
		}
		return ManTxtKeyManualFieldMap[fieldKey].IsBaselineField;
	}

	public static bool IsBaselineEstimatedField(string fieldKey)
	{
		return ManEstKeyManualFieldMap.ContainsKey(fieldKey);
	}

	public static string ManKeyToTextKey(string manKey)
	{
		if (!ManKeyManualFieldMap.ContainsKey(manKey))
		{
			return string.Empty;
		}
		return ManKeyManualFieldMap[manKey].TextFieldKey;
	}

	public static string ManTextKeyToManKey(string manKey)
	{
		if (!ManTxtKeyManualFieldMap.ContainsKey(manKey))
		{
			return string.Empty;
		}
		return ManTxtKeyManualFieldMap[manKey].ManualFieldKey;
	}

	public static string ManEstKeyToManKey(string manEstKey)
	{
		if (!ManEstKeyManualFieldMap.ContainsKey(manEstKey))
		{
			return string.Empty;
		}
		return ManEstKeyManualFieldMap[manEstKey].ManualFieldKey;
	}

	public static string ManKeyToFormatKey(string manKey)
	{
		if (!ManKeyManualFieldMap.ContainsKey(manKey) || !ManKeyManualFieldMap[manKey].IsDurationField)
		{
			return string.Empty;
		}
		return ManKeyManualFieldMap[manKey].FormatFieldKey;
	}

	public static string ManKeyToEstKey(string manKey)
	{
		if (ManKeyManualFieldMap.ContainsKey(manKey))
		{
			if (!ManKeyManualFieldMap[manKey].IsBaselineField)
			{
				return string.Empty;
			}
			return ManKeyManualFieldMap[manKey].EstFieldKey;
		}
		return string.Empty;
	}
}
