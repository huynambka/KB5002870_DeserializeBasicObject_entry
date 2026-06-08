using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class KeyValuePairBinarySerializer<TKey, TValue> : IBinarySerializer<KeyValuePair<TKey, TValue>>
{
	private readonly IBinarySerializer<TKey> _keySerializer;

	private readonly IBinarySerializer<TValue> _valueSerializer;

	public KeyValuePairBinarySerializer()
	{
		_keySerializer = BinarySerializer<TKey>.Get();
		_valueSerializer = BinarySerializer<TValue>.Get();
	}

	public void WriteToBinary(CobaltBinaryWriter writer, KeyValuePair<TKey, TValue> value)
	{
		_keySerializer.WriteToBinary(writer, value.Key);
		_valueSerializer.WriteToBinary(writer, value.Value);
	}

	public KeyValuePair<TKey, TValue> ReadFromBinary(CobaltBinaryReader reader)
	{
		return new KeyValuePair<TKey, TValue>(_keySerializer.ReadFromBinary(reader), _valueSerializer.ReadFromBinary(reader));
	}

	public ulong GetBinarySerializedSize(KeyValuePair<TKey, TValue> value)
	{
		return checked(_keySerializer.GetBinarySerializedSize(value.Key) + _valueSerializer.GetBinarySerializedSize(value.Value));
	}
}
