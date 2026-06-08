namespace Cobalt.Serialization;

public abstract class SerializationElementAuto : LoadedSerializationElement
{
	private static readonly IdNamespace EmptyIdNamespace = new IdNamespace();

	public override void ReadFromReader(SerializationReader reader)
	{
		base.ReadFromReader(reader);
		using (new PushIdNamespace(EmptyIdNamespace))
		{
			ReadManagedChildElements(reader);
		}
	}

	protected abstract void ReadManagedChildElements(SerializationReader reader);
}
