using System;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementManifest;

namespace Cobalt.FragmentStorage;

public abstract class DataElementManifest : ICobaltSerializable, IDiagnosticDumpable
{
	private uint _nextFragmentBlobId;

	public abstract bool IsComplete { get; }

	public abstract bool IsEmpty { get; }

	public FormattedString DiagnosticDumpName => "Manifest";

	public static DataElementManifest CreateFor(Type type)
	{
		if (type == typeof(BinaryDataElementFragment))
		{
			return new BinaryDataElementManifest();
		}
		if (type == typeof(ObjectGroupFragment))
		{
			return new ObjectGroupManifest();
		}
		if (type == typeof(ObjectDataBlobFragment))
		{
			return new ObjectDataBlobManifest();
		}
		throw new ArgumentOutOfRangeException();
	}

	public abstract void AddFragment(DataElementFragmentBase fragment);

	public uint GetNextFragmentBlobId()
	{
		return checked(_nextFragmentBlobId++);
	}

	protected DataElementManifest()
	{
	}

	public static DataElementManifest Deserialize(SerializationReader reader)
	{
		BaseElement baseElement = BaseElement.Deserialize(reader);
		return DataElementManifestTypeFactory.CreateInstance(baseElement.TheDataElementManifestType, baseElement);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		if (IsEmpty)
		{
			throw new InvalidOperationException("Cannot serialize empty manifest");
		}
		BaseElement baseElement = new BaseElement();
		baseElement.TheDataElementManifestType = DataElementManifestTypeFactory.GetTypeId(this);
		baseElement.LastFragmentBlobId = _nextFragmentBlobId;
		BaseElement element = baseElement;
		writer.WriteStart(element, idOfRootElement);
		OnSerializeDerived(writer);
		writer.WriteEnd(element);
	}

	protected DataElementManifest(BaseElement element)
	{
		_nextFragmentBlobId = checked((uint)element.LastFragmentBlobId);
	}

	protected abstract void OnSerializeDerived(SerializationWriter writer);

	public abstract object ToDiagnosticDump();
}
