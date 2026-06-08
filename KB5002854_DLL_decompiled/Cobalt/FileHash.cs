using System;
using System.Globalization;
using Cobalt.Serialization;
using Cobalt.SerializationElements.FileHashElements;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class FileHash : ICobaltSerializable, ICloneable
{
	[AutoRandomEnum]
	public enum HashType
	{
		AggregatedXorHash = 1
	}

	public HashType Type { get; private set; }

	public byte[] DataHash { get; private set; }

	[AutoRandomConstructor]
	public FileHash(HashType hashType, byte[] dataHash)
	{
		Type = hashType;
		DataHash = dataHash;
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new FileHashElement
		{
			Type = checked((ulong)Type),
			Hash = DataHash
		}, idOfRootElement);
	}

	public static FileHash Deserialize(SerializationReader reader)
	{
		FileHashElement fileHashElement = FileHashElement.Deserialize(reader);
		return new FileHash((HashType)checked((int)fileHashElement.Type), fileHashElement.Hash);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Type:{0}, Hash:{1}", new object[2]
		{
			Type,
			BitConverter.ToString(DataHash)
		});
	}

	public object Clone()
	{
		return this;
	}
}
