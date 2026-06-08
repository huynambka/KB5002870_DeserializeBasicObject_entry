using System.Collections.Generic;

namespace Cobalt.OneNotePropertiesX;

public class SerializedPropertyValueArray : IWireSerializable, IWireDeserializable
{
	private const string PropertyIdName = "PropertyId";

	private const string ValuesName = "Values";

	public uint PropertyId { get; private set; }

	public IEnumerable<string> Values { get; private set; }

	public SerializedPropertyValueArray()
	{
	}

	public SerializedPropertyValueArray(uint propId, IEnumerable<string> serializedValues)
	{
		PropertyId = propId;
		Values = new List<string>(serializedValues);
	}

	public void Serialize(WireSerializer serializer)
	{
		serializer.AddValue("PropertyId", PropertyId);
		serializer.AddValue("Values", Values);
	}

	public void Deserialize(WireDeserializer deserializer)
	{
		using IEnumerator<string> enumerator = deserializer.GetKeys().GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case "PropertyId":
				PropertyId = deserializer.GetUInt();
				break;
			case "Values":
			{
				List<string> list = new List<string>();
				deserializer.GetList(list);
				Values = list;
				break;
			}
			}
		}
	}
}
