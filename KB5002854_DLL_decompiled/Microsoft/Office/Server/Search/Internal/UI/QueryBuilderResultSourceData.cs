using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Internal.UI;

[Serializable]
public class QueryBuilderResultSourceData
{
	public string Id;

	public string Name;

	public string Level;

	public string QueryTemplate;

	public List<TemplateVariable> QueryTemplateProperties;
}
