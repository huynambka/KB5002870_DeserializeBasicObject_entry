using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RevisionManifestObjectGroupsElement : SerializationElementManual
{
	public ImmutableList<DataElementId> ObjectGroupIds { get; set; }

	public static RevisionManifestObjectGroupsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RevisionManifestObjectGroupsElement revisionManifestObjectGroupsElement = new RevisionManifestObjectGroupsElement();
		revisionManifestObjectGroupsElement.ReadFromReader(new BinarySerializationReader(reader));
		return revisionManifestObjectGroupsElement;
	}

	public static RevisionManifestObjectGroupsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestObjectGroupsElement revisionManifestObjectGroupsElement = new RevisionManifestObjectGroupsElement();
		revisionManifestObjectGroupsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestObjectGroupsElement;
	}

	public static RevisionManifestObjectGroupsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestObjectGroupsElement revisionManifestObjectGroupsElement = new RevisionManifestObjectGroupsElement();
		revisionManifestObjectGroupsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestObjectGroupsElement;
	}

	public static RevisionManifestObjectGroupsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestObjectGroupsElement revisionManifestObjectGroupsElement = new RevisionManifestObjectGroupsElement();
		revisionManifestObjectGroupsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestObjectGroupsElement;
	}

	public static RevisionManifestObjectGroupsElement Deserialize(SerializationReader reader)
	{
		RevisionManifestObjectGroupsElement revisionManifestObjectGroupsElement = new RevisionManifestObjectGroupsElement();
		revisionManifestObjectGroupsElement.ReadFromReader(reader);
		return revisionManifestObjectGroupsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			int num = Primitives.ReadInt32Count(reader);
			Builder<DataElementId> val = ImmutableList.CreateBuilder<DataElementId>();
			for (int i = 0; i < num; i = checked(i + 1))
			{
				DataElementId dataElementId = DataElementId.ReadFromBinary(reader);
				val.Add(dataElementId);
			}
			ObjectGroupIds = val.ToImmutable();
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		if (ObjectGroupIds != null)
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((ulong)ObjectGroupIds.Count));
			Enumerator<DataElementId> enumerator = ObjectGroupIds.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					DataElementId current = enumerator.Current;
					DataElementId.WriteToBinary(binaryWriter.BinaryWriter, current);
				}
				return;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				if (ObjectGroupIds != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ObjectGroupIds.Count);
					Enumerator<DataElementId> enumerator = ObjectGroupIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DataElementId current = enumerator.Current;
							num += DataElementId.GetBinarySerializedSize(current);
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				return num;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 5)
		{
			return typeof(RevisionManifestObjectGroupElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(RevisionManifestObjectGroupElement))
		{
			return 5;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
