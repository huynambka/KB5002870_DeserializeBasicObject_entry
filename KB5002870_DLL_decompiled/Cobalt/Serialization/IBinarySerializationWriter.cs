using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public interface IBinarySerializationWriter : ISerializationWriter
{
	CobaltBinaryWriter BinaryWriter { get; }

	void WriteBeginItemGroup(int itemGroupId, ulong itemGroupLength);
}
