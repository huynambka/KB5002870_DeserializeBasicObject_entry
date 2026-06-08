using System.Globalization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

public sealed class ContentItemProperty
{
	public string Name { get; set; }

	public string Value { get; set; }

	public ContentItemProperty()
	{
	}

	public ContentItemProperty(string name, string value)
	{
		Name = name;
		Value = value;
	}

	public ContentItemProperty(string name, object value)
	{
		Name = name;
		Value = ((value == null) ? null : string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value }));
	}
}
