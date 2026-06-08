using System;
using System.Collections.Generic;

namespace Cobalt.Serialization;

public abstract class SerializationElementManual : LoadedSerializationElement
{
	public class ChildHelper
	{
		private readonly SerializationElement _parent;

		private readonly int _childElementId;

		private SerializationReader _childReader;

		public int ElementId => _childElementId;

		public ChildHelper(SerializationElement parent, SerializationReader childReader)
		{
			_parent = parent;
			_childElementId = childReader.ElementId;
			_childReader = childReader;
		}

		public bool Is<T>()
		{
			return _parent.GetElementType(_childElementId, throwIfNotFound: false) == typeof(T);
		}

		public SerializationReader GetReader()
		{
			if (_childReader == null)
			{
				throw new InvalidOperationException();
			}
			SerializationReader childReader = _childReader;
			_childReader = null;
			return childReader;
		}
	}

	public IEnumerable<ChildHelper> ReadAllChildren()
	{
		while (true)
		{
			SerializationReader serializationReader;
			SerializationReader childReader = (serializationReader = base.Reader.ReadNextChild());
			if (serializationReader != null)
			{
				yield return new ChildHelper(this, childReader);
				childReader.EnsureReadFinished();
				continue;
			}
			break;
		}
	}
}
