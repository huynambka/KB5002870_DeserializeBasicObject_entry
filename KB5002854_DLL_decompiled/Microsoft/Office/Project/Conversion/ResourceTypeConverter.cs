using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class ResourceTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[1] = "RES_TYPE_PURE_USER";
			dictionary[2] = "RES_TYPE_WORK";
			dictionary[20] = "RES_TYPE_GEN_WORK";
			dictionary[21] = "RES_TYPE_MATERIAL";
			dictionary[22] = "RES_TYPE_GEN_MATERIAL";
			dictionary[25] = "RES_TYPE_COST";
			dictionary[26] = "RES_TYPE_GEN_COST";
			dictionary[50] = "RES_TYPE_BUDGET_WORK";
			dictionary[51] = "RES_TYPE_BUDGET_COST";
			dictionary[52] = "RES_TYPE_BUDGET_MATERIAL";
			dictionary[53] = "RES_TYPE_GEN_BUD_WORK";
			dictionary[54] = "RES_TYPE_GEN_BUD_COST";
			dictionary[55] = "RES_TYPE_GEN_BUD_MATERIAL";
			return dictionary;
		}
	}

	public ResourceTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
