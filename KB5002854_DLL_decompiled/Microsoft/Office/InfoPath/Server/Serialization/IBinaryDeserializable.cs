namespace Microsoft.Office.InfoPath.Server.Serialization;

internal interface IBinaryDeserializable : IBinarySerializable
{
	void Deserialize(EnhancedBinaryReader reader);
}
