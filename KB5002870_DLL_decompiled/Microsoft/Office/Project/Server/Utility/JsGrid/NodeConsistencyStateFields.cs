using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class NodeConsistencyStateFields
{
	private class NodeConsistenyStateField
	{
		public string StateFieldKey { get; set; }

		public string MappedFieldKey { get; set; }

		public ConversionType ConvType { get; set; }
	}

	private static readonly string StateFieldKeyToken = "NC_STATE_FIELD_";

	private static readonly IEnumerable<NodeConsistenyStateField> _fields = new NodeConsistenyStateField[2]
	{
		new NodeConsistenyStateField
		{
			StateFieldKey = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { StateFieldKeyToken, "TASK_IS_SUMMARY" }),
			MappedFieldKey = "TASK_IS_SUMMARY",
			ConvType = ConversionType.YesNo
		},
		new NodeConsistenyStateField
		{
			StateFieldKey = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { StateFieldKeyToken, "TASK_IS_MANUAL" }),
			MappedFieldKey = "TASK_IS_MANUAL",
			ConvType = ConversionType.YesNo
		}
	};

	private static IDictionary<string, NodeConsistenyStateField> _fieldMap = _fields.ToDictionary((NodeConsistenyStateField fld) => fld.StateFieldKey);

	public static IEnumerable<string> StateFieldKeys => _fieldMap.Keys;

	public static bool IsStateField(string stateFieldKey)
	{
		return _fieldMap.ContainsKey(stateFieldKey);
	}

	public static ConversionType GetConversionTypeForStateField(string stateFieldKey)
	{
		return _fieldMap[stateFieldKey].ConvType;
	}

	public static string GetMappedFieldKeyForStateField(string stateFieldKey)
	{
		return _fieldMap[stateFieldKey].MappedFieldKey;
	}
}
