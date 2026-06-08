using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class PresenceManager
{
	public const string PJGridParamsPresenceInfoKey = "PresenceFieldsInfo";

	public static IDictionary<string, string> GetPresenceFieldsInfo(TableQueryInfo tableInfo, IDictionary<string, GridField> gridFieldMap)
	{
		Dictionary<string, string> dictionary = tableInfo.PresenceDisplayNameToIdentifierFieldMap.Where((KeyValuePair<string, string> pairedFields) => gridFieldMap.ContainsKey(pairedFields.Key)).ToDictionary((KeyValuePair<string, string> pairedFields) => pairedFields.Key, (KeyValuePair<string, string> pairedFields) => pairedFields.Value);
		IEnumerable<KeyValuePair<string, string>> enumerable = dictionary.Where((KeyValuePair<string, string> pairedFields) => !gridFieldMap.ContainsKey(pairedFields.Value));
		if (enumerable.Any())
		{
			string output = $"Presence is configured incorrectly for table query info '{tableInfo.Name}', as it has user presence field mappings pointing to field keys that are not configured as grid fields: {Serializer.Shared.SerializeToJson((object)enumerable)}";
			ULS.SendTraceTag(2479395u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, output);
		}
		return dictionary;
	}
}
