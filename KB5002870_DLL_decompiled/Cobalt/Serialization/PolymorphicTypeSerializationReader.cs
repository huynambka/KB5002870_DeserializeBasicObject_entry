namespace Cobalt.Serialization;

public class PolymorphicTypeSerializationReader
{
	public class OurReader : SerializationReader
	{
		private readonly SerializationReader _reader;

		public override SerializationReader CurrentChildReader => _reader.CurrentChildReader;

		public SerializationReader NextInChainReader { get; private set; }

		public OurReader(SerializationReader reader)
		{
			_reader = reader;
		}

		public override ItemGroupReader ReadNextItemGroup()
		{
			return _reader.ReadNextItemGroup();
		}

		public override SerializationReader ReadNextChild()
		{
			if (NextInChainReader != null)
			{
				return null;
			}
			SerializationReader serializationReader = _reader.ReadNextChild();
			if (serializationReader == null)
			{
				return null;
			}
			if (serializationReader.ElementId != 1)
			{
				return serializationReader;
			}
			NextInChainReader = serializationReader;
			return null;
		}

		public override void EnsureReadFinished()
		{
			while (ReadNextChild() != null)
			{
			}
		}
	}

	private OurReader _nextOurReader;

	private OurReader _currentOurReader;

	private SerializationReader _rootReader;

	public uint TypeId { get; private set; }

	public PolymorphicTypeSerializationReader(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup();
		if (binaryItemGroupReader == null || binaryItemGroupReader.ItemGroupId != 0)
		{
			throw new ErrorExceptionTag(23621723u, ErrorValue.InvalidSerialization);
		}
		TypeId = checked((uint)UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader));
		binaryItemGroupReader.EnsureFinished();
		reader.SkipRemainingItemGroups();
		SerializationReader serializationReader = reader.FindChild(1, nullIfNotFound: true);
		if (serializationReader != null)
		{
			_nextOurReader = new OurReader(serializationReader);
		}
		_rootReader = reader;
	}

	public SerializationReader GetNextReader()
	{
		if (_nextOurReader != null)
		{
			if (_currentOurReader != null)
			{
				throw new CatastrophicBugException();
			}
			_currentOurReader = _nextOurReader;
			_nextOurReader = null;
			return _currentOurReader;
		}
		if (_currentOurReader == null)
		{
			return null;
		}
		_currentOurReader.EnsureReadFinished();
		if (_currentOurReader.NextInChainReader == null)
		{
			_currentOurReader = null;
			return null;
		}
		_currentOurReader = new OurReader(_currentOurReader.NextInChainReader);
		return _currentOurReader;
	}
}
