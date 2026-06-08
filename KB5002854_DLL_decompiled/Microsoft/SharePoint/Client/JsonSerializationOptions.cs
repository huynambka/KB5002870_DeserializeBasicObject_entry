using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Client;

public sealed class JsonSerializationOptions
{
	private Collection<string> m_properties = new Collection<string>();

	private Collection<string> m_childItemProperties = new Collection<string>();

	public bool IncludeDefaultProperties { get; set; }

	public bool ChildItemIncludeDefaultProperties { get; set; }

	public Collection<string> Properties => m_properties;

	public Collection<string> ChildItemProperties => m_childItemProperties;

	internal static JsonSerializationOptions ToChildItemOptions(JsonSerializationOptions options)
	{
		if (options == null)
		{
			return null;
		}
		JsonSerializationOptions jsonSerializationOptions = new JsonSerializationOptions();
		jsonSerializationOptions.IncludeDefaultProperties = options.ChildItemIncludeDefaultProperties;
		foreach (string childItemProperty in options.ChildItemProperties)
		{
			jsonSerializationOptions.Properties.Add(childItemProperty);
		}
		return jsonSerializationOptions;
	}
}
