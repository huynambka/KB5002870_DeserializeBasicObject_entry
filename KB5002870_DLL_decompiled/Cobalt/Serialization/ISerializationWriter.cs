namespace Cobalt.Serialization;

public interface ISerializationWriter
{
	void WriteBeginElement(int elementId);

	void WriteEndElement();

	void Flush();
}
