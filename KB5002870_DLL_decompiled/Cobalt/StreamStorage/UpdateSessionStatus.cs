using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

[AutoRandomUsingConstructor]
public class UpdateSessionStatus : ICobaltSerializable, ICloneable
{
	public ArrayGuid SessionId { get; private set; }

	public DateTime ExpirationDateTime { get; private set; }

	public ImmutableList<Range> NextExpectedRanges { get; private set; }

	public ulong? ExpectedFinalLength { get; private set; }

	public Atom CoherencyToken { get; private set; }

	public UpdateSessionStatus()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += ArrayGuid.GetBinarySerializedSize(SessionId);
			num += DateTimeBinarySerializer.GetBinarySerializedSize(ExpirationDateTime);
			if (NextExpectedRanges != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)NextExpectedRanges.Count);
				Enumerator<Range> enumerator = NextExpectedRanges.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Range current = enumerator.Current;
						num += Range.GetBinarySerializedSize(current);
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
			num++;
			if (ExpectedFinalLength.HasValue)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(ExpectedFinalLength.Value);
			}
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, SessionId);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ExpirationDateTime);
			if (NextExpectedRanges != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)NextExpectedRanges.Count);
				Enumerator<Range> enumerator2 = NextExpectedRanges.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						Range current2 = enumerator2.Current;
						Range.WriteToBinary(binarySerializationWriter.BinaryWriter, current2);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			if (ExpectedFinalLength.HasValue)
			{
				binarySerializationWriter.BinaryWriter.Write((byte)1);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ExpectedFinalLength.Value);
			}
			else
			{
				binarySerializationWriter.BinaryWriter.Write((byte)0);
			}
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
			writer.WriteEndElement();
		}
	}

	public static UpdateSessionStatus Deserialize(SerializationReader reader)
	{
		return new UpdateSessionStatus(reader);
	}

	private UpdateSessionStatus(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				SessionId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ExpirationDateTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						Builder<Range> val = ImmutableList.CreateBuilder<Range>();
						for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
						{
							Range range = Range.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							val.Add(range);
						}
						NextExpectedRanges = val.ToImmutable();
						if (binaryItemGroupReader.MoreItems)
						{
							if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
							{
								ExpectedFinalLength = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
							if (binaryItemGroupReader.MoreItems)
							{
								CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected UpdateSessionStatus(UpdateSessionStatus source)
	{
		SessionId = source.SessionId;
		ExpirationDateTime = source.ExpirationDateTime;
		NextExpectedRanges = source.NextExpectedRanges;
		ExpectedFinalLength = source.ExpectedFinalLength;
		CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new UpdateSessionStatus(this);
	}

	[AutoRandomConstructor]
	public UpdateSessionStatus(ArrayGuid sessionId, DateTime expirationDateTime, ImmutableList<Range> nextExpectedRanges, ulong? expectedFinalLength, Atom coherencyToken)
	{
		SessionId = sessionId;
		ExpirationDateTime = expirationDateTime;
		NextExpectedRanges = nextExpectedRanges;
		ExpectedFinalLength = expectedFinalLength;
		CoherencyToken = coherencyToken;
	}

	public UpdateSessionStatus(ArrayGuid sessionId, DateTime expirationDateTime, Range nextExpectedRanges, ulong? expectedFinalLength, Atom coherencyToken)
		: this(sessionId, expirationDateTime, ImmutableList.Create<Range>(nextExpectedRanges), expectedFinalLength, coherencyToken)
	{
	}
}
