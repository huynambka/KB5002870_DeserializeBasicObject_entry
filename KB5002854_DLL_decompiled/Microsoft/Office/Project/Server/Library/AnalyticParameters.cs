using System.Globalization;

namespace Microsoft.Office.Project.Server.Library;

public class AnalyticParameters
{
	public string Key { get; set; }

	public object Value { get; set; }

	public AnalyticParameters(string key, object val)
	{
		Key = key;
		Value = val;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "\"{0}\":\"{1}\"", new object[2]
		{
			Key,
			Value.ToInvariantString()
		});
	}
}
