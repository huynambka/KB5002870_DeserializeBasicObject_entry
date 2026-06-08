using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class WireDeserializerKeysEnumerator : IEnumerator<string>, IDisposable, IEnumerator
{
	private readonly WireDeserializer _deserializer;

	public string Current => _deserializer.Current;

	object IEnumerator.Current => Current;

	public WireDeserializerKeysEnumerator(WireDeserializer deserializer)
	{
		_deserializer = deserializer;
	}

	public void Reset()
	{
		throw new NotSupportedException();
	}

	public bool MoveNext()
	{
		return _deserializer.MoveNext();
	}

	public void Dispose()
	{
	}
}
