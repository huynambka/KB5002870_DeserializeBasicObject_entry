using System;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class TextMetadata : IComparable, ICloneable
{
	private EMetadataType _type;

	private int _offset;

	private int _length;

	private int _index;

	public EMetadataType MetadataType => _type;

	public int Offset
	{
		get
		{
			return _offset;
		}
		set
		{
			_offset = value;
		}
	}

	public int Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = value;
		}
	}

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			_index = value;
		}
	}

	public TextMetadata(EMetadataType type)
	{
		_type = type;
		_offset = -1;
		_length = -1;
		_index = -1;
	}

	public TextMetadata(int offset, int length, EMetadataType type)
	{
		_index = -1;
		_offset = offset;
		_length = length;
		_type = type;
	}

	public int CompareTo(object obj)
	{
		TextMetadata textMetadata = obj as TextMetadata;
		return _offset.CompareTo(textMetadata._offset);
	}

	public virtual object Clone()
	{
		TextMetadata textMetadata = new TextMetadata(Offset, Length, _type);
		textMetadata.Index = Index;
		return textMetadata;
	}
}
