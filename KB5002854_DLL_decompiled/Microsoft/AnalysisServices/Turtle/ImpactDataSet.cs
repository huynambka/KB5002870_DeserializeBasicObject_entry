using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class ImpactDataSet
{
	internal DataSet Data { get; private set; }

	public string DatabaseName { get; private set; }

	public long BaseVersion { get; private set; }

	public long CurrentVersion { get; private set; }

	public bool IsEmpty => string.IsNullOrEmpty(DatabaseName);

	internal ImpactDataSet(DataSet data, Dictionary<XName, string> attributes)
	{
		Data = data;
		BaseVersion = -1L;
		CurrentVersion = -1L;
		if (attributes.ContainsKey("name"))
		{
			DatabaseName = attributes["name"];
			BaseVersion = long.Parse(attributes["BaseVersion"]);
			CurrentVersion = long.Parse(attributes["CurrentVersion"]);
		}
	}
}
