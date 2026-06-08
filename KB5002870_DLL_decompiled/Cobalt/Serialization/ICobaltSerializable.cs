namespace Cobalt.Serialization;

public interface ICobaltSerializable
{
	void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0);
}
