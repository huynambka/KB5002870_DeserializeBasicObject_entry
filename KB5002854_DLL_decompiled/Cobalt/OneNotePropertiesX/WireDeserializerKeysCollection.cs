using System.Collections;
using System.Collections.Generic;

namespace Cobalt.OneNotePropertiesX;

public class WireDeserializerKeysCollection : IEnumerable<string>, IEnumerable
{
	private readonly WireDeserializer _deserializer;

	public WireDeserializerKeysCollection(WireDeserializer deserializer)
	{
		_deserializer = deserializer;
	}

	public IEnumerator<string> GetEnumerator()
	{
		return new WireDeserializerKeysEnumerator(_deserializer);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new WireDeserializerKeysEnumerator(_deserializer);
	}
}
