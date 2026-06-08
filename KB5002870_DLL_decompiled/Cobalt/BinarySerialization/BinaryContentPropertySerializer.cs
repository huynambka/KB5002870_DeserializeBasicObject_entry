using Cobalt.StreamObjects;
using Cobalt.StreamObjects.Property;

namespace Cobalt.BinarySerialization;

public static class BinaryContentPropertySerializer
{
	public const uint StreamObjectType = 165u;

	public static void Serialize(ContentProperty contentProperty, StreamObjectWriter streamObjectWriter)
	{
		ContentPropertySO contentPropertySO = new ContentPropertySO();
		contentPropertySO.Namespace = contentProperty.FullId.Namespace;
		contentPropertySO.Id = contentProperty.FullId.Id;
		contentPropertySO.ContentPropertyRetention = (ulong)contentProperty.ContentPropertyRetention;
		ContentPropertySO contentPropertySO2 = contentPropertySO;
		if (contentProperty.ExpiryTime.HasValue)
		{
			contentPropertySO2.ExpiryTime = contentProperty.ExpiryTime.Value;
			contentPropertySO2.HasExpiryTime = true;
		}
		streamObjectWriter.Write(contentPropertySO2);
		BinaryPropertyValueSerializer.Serialize(contentProperty.Value, streamObjectWriter);
		streamObjectWriter.WriteEnd(contentPropertySO2);
	}

	public static ContentProperty Deserialize(StreamObjectParser parser)
	{
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 165u);
		ContentPropertySO contentPropertySO = streamObjectParser.SeekNext<ContentPropertySO>(165u);
		ContentProperty contentProperty = new ContentProperty();
		contentProperty.FullId = new ContentPropertyNamespaceAndId(contentPropertySO.Namespace, contentPropertySO.Id);
		contentProperty.ContentPropertyRetention = (ContentPropertyRetention)checked((uint)contentPropertySO.ContentPropertyRetention);
		ContentProperty contentProperty2 = contentProperty;
		if (contentPropertySO.HasExpiryTime)
		{
			contentProperty2.ExpiryTime = contentPropertySO.ExpiryTime;
		}
		streamObjectParser.SeekNext(166u);
		contentProperty2.Value = BinaryPropertyValueSerializer.Deserialize(streamObjectParser);
		streamObjectParser.MoveToEnd();
		return contentProperty2;
	}
}
