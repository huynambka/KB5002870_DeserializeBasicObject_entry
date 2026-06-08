using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.Usage;

public class SPCustomPropertyName
{
	public static readonly JsonEncoder CustomJsonEncoder = delegate(Serializer s, object obj)
	{
		SPCustomPropertyName sPCustomPropertyName = obj as SPCustomPropertyName;
		return sPCustomPropertyName.ToString();
	};

	[JsonIgnore]
	public bool Scrub { get; set; }

	public object Value { get; set; }

	public override string ToString()
	{
		if (Value == null)
		{
			return string.Empty;
		}
		Serializer serializer = new Serializer();
		string text = serializer.SerializeToJson(Scrub ? $"<{Value}>" : Value);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return string.Empty;
	}
}
