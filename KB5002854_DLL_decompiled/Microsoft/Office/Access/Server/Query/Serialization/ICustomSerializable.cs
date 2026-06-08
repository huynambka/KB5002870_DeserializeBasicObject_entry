namespace Microsoft.Office.Access.Server.Query.Serialization;

internal interface ICustomSerializable
{
	void Serialize(CustomBinaryWriter writer);

	void Deserialize(CustomBinaryReader reader);
}
