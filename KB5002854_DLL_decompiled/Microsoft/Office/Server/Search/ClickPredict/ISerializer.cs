using System.IO;

namespace Microsoft.Office.Server.Search.ClickPredict;

public interface ISerializer<T>
{
	string Serialize(T value);

	void BinarySerialize(BinaryWriter writer, T value);

	T BinaryDeserialize(BinaryReader reader);
}
