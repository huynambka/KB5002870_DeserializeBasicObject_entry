using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public class SupplementalStoreObject : ICobaltSerializable, IDiagnosticDumpable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public virtual FormattedString DiagnosticDumpName => "SupplementalStoreObject";

	public SupplementalStoreObject()
	{
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		writer.Finish();
	}

	public static SupplementalStoreObject Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (SupplementalStoreObject)TypeFactoryRegistry.CreateInstance(typeof(SupplementalStoreObject), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public SupplementalStoreObject(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		OnAddToDiagnosticDump(diagnosticDumpTable);
		return diagnosticDumpTable;
	}
}
