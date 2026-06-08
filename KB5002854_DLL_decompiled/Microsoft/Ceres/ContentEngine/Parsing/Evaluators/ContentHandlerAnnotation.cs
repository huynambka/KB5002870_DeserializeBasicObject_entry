using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class ContentHandlerAnnotation
{
	private static IDictionary<string, string> emptyProperties = new Dictionary<string, string>(0);

	private readonly IDictionary<string, string> properties;

	public string Name { get; private set; }

	public long StartPos { get; private set; }

	public IEnumerable<KeyValuePair<string, string>> Properties => properties.Where((KeyValuePair<string, string> x) => x.Key != null);

	public ContentHandlerAnnotation(string name, long startPos, IDictionary<string, string> properties)
	{
		Name = name;
		StartPos = startPos;
		this.properties = properties ?? emptyProperties;
	}

	public string GetProperty(string propertyName)
	{
		if (!properties.TryGetValue(propertyName, out var value))
		{
			return null;
		}
		return value;
	}

	public void SetProperty(string name, string value)
	{
		properties[name] = value;
	}
}
