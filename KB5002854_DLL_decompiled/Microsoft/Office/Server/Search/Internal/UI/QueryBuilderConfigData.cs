using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Internal.UI;

[Serializable]
public class QueryBuilderConfigData
{
	public QueryBuilderResultSourceData[] ResultSourceData;

	public string DefaultResultSourceId;

	public Dictionary<string, string> QueryRules;

	public bool Error;

	public bool IsSPFSKU;

	public bool UserHasAdminRights;

	public TokenExpansionData TokenExpansionData;
}
