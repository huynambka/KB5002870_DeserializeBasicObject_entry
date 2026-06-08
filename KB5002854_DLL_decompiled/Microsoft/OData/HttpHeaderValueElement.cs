using System.Collections.Generic;
using System.Text;

namespace Microsoft.OData;

public sealed class HttpHeaderValueElement
{
	public string Name { get; private set; }

	public string Value { get; private set; }

	public IEnumerable<KeyValuePair<string, string>> Parameters { get; private set; }

	public HttpHeaderValueElement(string name, string value, IEnumerable<KeyValuePair<string, string>> parameters)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(name, "name");
		ExceptionUtils.CheckArgumentNotNull(parameters, "parameters");
		Name = name;
		Value = value;
		Parameters = parameters;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendNameValuePair(stringBuilder, Name, Value);
		foreach (KeyValuePair<string, string> parameter in Parameters)
		{
			stringBuilder.Append(";");
			AppendNameValuePair(stringBuilder, parameter.Key, parameter.Value);
		}
		return stringBuilder.ToString();
	}

	private static void AppendNameValuePair(StringBuilder stringBuilder, string name, string value)
	{
		stringBuilder.Append(name);
		if (value != null)
		{
			stringBuilder.Append("=");
			stringBuilder.Append(value);
		}
	}
}
