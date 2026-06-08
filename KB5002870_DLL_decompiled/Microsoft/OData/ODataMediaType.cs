using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Microsoft.OData;

[DebuggerDisplay("MediaType [{ToText()}]")]
public sealed class ODataMediaType
{
	private readonly IEnumerable<KeyValuePair<string, string>> parameters;

	private readonly string subType;

	private readonly string type;

	public string SubType => subType;

	public string Type => type;

	public IEnumerable<KeyValuePair<string, string>> Parameters => parameters;

	internal string FullTypeName => type + "/" + subType;

	public ODataMediaType(string type, string subType)
		: this(type, subType, null)
	{
	}

	public ODataMediaType(string type, string subType, IEnumerable<KeyValuePair<string, string>> parameters)
	{
		this.type = type;
		this.subType = subType;
		this.parameters = parameters;
	}

	internal ODataMediaType(string type, string subType, KeyValuePair<string, string> parameter)
		: this(type, subType, new KeyValuePair<string, string>[1] { parameter })
	{
	}

	internal Encoding SelectEncoding()
	{
		if (parameters != null)
		{
			using IEnumerator<string> enumerator = (from parameter in parameters
				where HttpUtils.CompareMediaTypeParameterNames("charset", parameter.Key)
				select parameter.Value.Trim() into encodingName
				where encodingName.Length > 0
				select encodingName).GetEnumerator();
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				return EncodingFromName(current);
			}
		}
		if (HttpUtils.CompareMediaTypeNames("text", type))
		{
			if (!HttpUtils.CompareMediaTypeNames("xml", subType))
			{
				return MediaTypeUtils.MissingEncoding;
			}
			return null;
		}
		if (HttpUtils.CompareMediaTypeNames("application", type) && HttpUtils.CompareMediaTypeNames("json", subType))
		{
			return MediaTypeUtils.FallbackEncoding;
		}
		return null;
	}

	internal string ToText()
	{
		return ToText(null);
	}

	internal string ToText(Encoding encoding)
	{
		if (parameters == null || !parameters.Any())
		{
			string text = FullTypeName;
			if (encoding != null)
			{
				text = text + ";" + "charset" + "=" + encoding.WebName;
			}
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(FullTypeName);
		foreach (KeyValuePair<string, string> parameter in parameters)
		{
			if (!HttpUtils.CompareMediaTypeParameterNames("charset", parameter.Key))
			{
				stringBuilder.Append(";");
				stringBuilder.Append(parameter.Key);
				stringBuilder.Append("=");
				stringBuilder.Append(parameter.Value);
			}
		}
		if (encoding != null)
		{
			stringBuilder.Append(";");
			stringBuilder.Append("charset");
			stringBuilder.Append("=");
			stringBuilder.Append(encoding.WebName);
		}
		return stringBuilder.ToString();
	}

	private static Encoding EncodingFromName(string name)
	{
		Encoding encodingFromCharsetName = HttpUtils.GetEncodingFromCharsetName(name);
		if (encodingFromCharsetName == null)
		{
			throw new ODataException(Strings.MediaType_EncodingNotSupported(name));
		}
		return encodingFromCharsetName;
	}
}
