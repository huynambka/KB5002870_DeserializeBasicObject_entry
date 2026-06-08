using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public interface IBinarySerializer<T>
{
	void WriteToBinary(CobaltBinaryWriter writer, T value);

	T ReadFromBinary(CobaltBinaryReader reader);

	ulong GetBinarySerializedSize(T value);
}
