namespace Microsoft.Office.InfoPath.Server.Serialization;

internal interface IBinarySerializable
{
	void Serialize(EnhancedBinaryWriter writer);
}
