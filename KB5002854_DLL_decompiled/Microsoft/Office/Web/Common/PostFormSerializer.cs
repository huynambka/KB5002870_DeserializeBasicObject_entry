using System.Text;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class PostFormSerializer : AWirePrimitiveSerializer
{
	private const int InitialCapacity = 10240;

	protected StringBuilder SerializationBuilder;

	private bool _isEmpty;

	public override string Serialization => SerializationBuilder.ToString();

	public PostFormSerializer()
	{
		_isEmpty = true;
		SerializationBuilder = new StringBuilder(10240);
	}

	public static PostFormSerializer BuildSerializer()
	{
		return new PostFormSerializer();
	}

	public override string SerializeObject(object obj)
	{
		if (!(obj is IWireSerializable wireSerializable))
		{
			return string.Empty;
		}
		wireSerializable.Serialize(this);
		return Serialization;
	}

	protected override void PreAddValue()
	{
		if (!_isEmpty)
		{
			SerializationBuilder.Append("&");
		}
	}

	protected override void PostAddValue()
	{
		_isEmpty = false;
	}

	protected override void AddKeyValuePair(string key, string value, bool formatValueAsString = false)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		else if (formatValueAsString)
		{
			value = FormatStringValue(value);
		}
		SerializationBuilder.Append(key + "=" + value);
	}

	private string FormatStringValue(string value)
	{
		return MsoSpHttpUtility.UrlKeyValueEncode(value);
	}
}
