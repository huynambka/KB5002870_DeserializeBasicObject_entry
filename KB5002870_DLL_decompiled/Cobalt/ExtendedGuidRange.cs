using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

[AutoRandomUsingConstructor]
public struct ExtendedGuidRange : IBinaryPrimitive
{
	private readonly ArrayGuid _guid;

	private readonly Range _integerRange;

	public ArrayGuid Guid => _guid;

	public Range IntegerRange => _integerRange;

	public bool IsNil
	{
		get
		{
			if (Guid.IsEmpty)
			{
				return _integerRange.IsNil;
			}
			return false;
		}
	}

	public static ExtendedGuidRange Nil => default(ExtendedGuidRange);

	[AutoRandomConstructor]
	public ExtendedGuidRange(ArrayGuid guid, Range integerRange)
	{
		_guid = guid;
		_integerRange = integerRange;
	}

	public override string ToString()
	{
		return $"({Guid},{_integerRange})";
	}

	public static ExtendedGuidRange ReadFromBinary(CobaltBinaryReader reader)
	{
		ArrayGuid guid = ArrayGuid.ReadFromBinary(reader);
		Range integerRange = Range.ReadFromBinary(reader);
		return new ExtendedGuidRange(guid, integerRange);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ExtendedGuidRange value)
	{
		ArrayGuid.WriteToBinary(writer, value.Guid);
		Range.WriteToBinary(writer, value.IntegerRange);
	}

	public static ulong GetBinarySerializedSize(ExtendedGuidRange value)
	{
		return checked(ArrayGuid.GetBinarySerializedSize(value.Guid) + Range.GetBinarySerializedSize(value.IntegerRange));
	}
}
