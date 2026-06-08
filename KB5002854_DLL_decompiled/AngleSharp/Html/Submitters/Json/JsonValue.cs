using System.Globalization;
using AngleSharp.Extensions;

namespace AngleSharp.Html.Submitters.Json;

internal sealed class JsonValue : JsonElement
{
	private readonly string _value;

	public JsonValue(string value)
	{
		_value = value.CssString();
	}

	public JsonValue(double value)
	{
		_value = value.ToString(CultureInfo.InvariantCulture);
	}

	public JsonValue(bool value)
	{
		_value = (value ? "true" : "false");
	}

	public override string ToString()
	{
		return _value;
	}
}
