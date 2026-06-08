using System.IO;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.Property;

namespace Cobalt.BinarySerialization;

public static class BinaryPropertyValueSerializer
{
	public const uint StreamObjectType = 166u;

	public static void Serialize(PropertyValue propertyValue, StreamObjectWriter streamObjectWriter)
	{
		PropertyValueSO streamObject = new PropertyValueSO();
		streamObjectWriter.Write(streamObject);
		if (propertyValue is UInt64PropertyValue)
		{
			streamObjectWriter.WriteSingle(new UInt64PropertyValueSO
			{
				Value = ((UInt64PropertyValue)propertyValue).Value
			});
		}
		if (propertyValue is Int64PropertyValue)
		{
			streamObjectWriter.WriteSingle(new Int64PropertyValueSO
			{
				Value = ((Int64PropertyValue)propertyValue).Value
			});
		}
		else if (propertyValue is StringPropertyValue)
		{
			streamObjectWriter.WriteSingle(new StringPropertyValueSO
			{
				Value = ((StringPropertyValue)propertyValue).Value
			});
		}
		else if (propertyValue is BinaryPropertyValue)
		{
			streamObjectWriter.WriteSingle(new BinaryPropertyValueSO
			{
				Value = ((BinaryPropertyValue)propertyValue).Value
			});
		}
		else if (propertyValue is BoolPropertyValue)
		{
			streamObjectWriter.WriteSingle(new BoolPropertyValueSO
			{
				Value = ((BoolPropertyValue)propertyValue).Value
			});
		}
		else if (propertyValue is DateTimePropertyValue)
		{
			streamObjectWriter.WriteSingle(new DateTimePropertyValueSO
			{
				Value = ((DateTimePropertyValue)propertyValue).Value
			});
		}
		else if (propertyValue is GuidPropertyValue)
		{
			streamObjectWriter.WriteSingle(new GuidPropertyValueSO
			{
				Value = ((GuidPropertyValue)propertyValue).Value
			});
		}
		else if (propertyValue is ExtendedGuidPropertyValue)
		{
			streamObjectWriter.WriteSingle(new ExtendedGuidPropertyValueSO
			{
				Value = ((ExtendedGuidPropertyValue)propertyValue).Value
			});
		}
		streamObjectWriter.WriteEnd(streamObject);
	}

	public static PropertyValue Deserialize(StreamObjectParser parser)
	{
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 166u);
		streamObjectParser.SeekNext<PropertyValueSO>(166u);
		PropertyValue propertyValue = null;
		while (streamObjectParser.MoveNext())
		{
			switch (streamObjectParser.TypeIdOfCurrent)
			{
			case 167u:
			{
				UInt64PropertyValueSO uInt64PropertyValueSO = streamObjectParser.Current<UInt64PropertyValueSO>();
				propertyValue = new UInt64PropertyValue(uInt64PropertyValueSO.Value);
				break;
			}
			case 168u:
			{
				Int64PropertyValueSO int64PropertyValueSO = streamObjectParser.Current<Int64PropertyValueSO>();
				propertyValue = new Int64PropertyValue(int64PropertyValueSO.Value);
				break;
			}
			case 169u:
			{
				StringPropertyValueSO stringPropertyValueSO = streamObjectParser.Current<StringPropertyValueSO>();
				propertyValue = new StringPropertyValue(stringPropertyValueSO.Value);
				break;
			}
			case 170u:
			{
				BinaryPropertyValueSO binaryPropertyValueSO = streamObjectParser.Current<BinaryPropertyValueSO>();
				propertyValue = new BinaryPropertyValue(binaryPropertyValueSO.Value);
				break;
			}
			case 171u:
			{
				BoolPropertyValueSO boolPropertyValueSO = streamObjectParser.Current<BoolPropertyValueSO>();
				propertyValue = new BoolPropertyValue(boolPropertyValueSO.Value);
				break;
			}
			case 172u:
			{
				DateTimePropertyValueSO dateTimePropertyValueSO = streamObjectParser.Current<DateTimePropertyValueSO>();
				propertyValue = new DateTimePropertyValue(dateTimePropertyValueSO.Value);
				break;
			}
			case 173u:
			{
				GuidPropertyValueSO guidPropertyValueSO = streamObjectParser.Current<GuidPropertyValueSO>();
				propertyValue = new GuidPropertyValue(guidPropertyValueSO.Value);
				break;
			}
			case 174u:
			{
				ExtendedGuidPropertyValueSO extendedGuidPropertyValueSO = streamObjectParser.Current<ExtendedGuidPropertyValueSO>();
				propertyValue = new ExtendedGuidPropertyValue(extendedGuidPropertyValueSO.Value);
				break;
			}
			}
		}
		if (propertyValue == null)
		{
			throw new IOException("Invalid error serialization.");
		}
		return propertyValue;
	}
}
