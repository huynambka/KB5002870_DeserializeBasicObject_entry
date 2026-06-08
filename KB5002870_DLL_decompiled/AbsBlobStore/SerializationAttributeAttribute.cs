using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class SerializationAttributeAttribute : Attribute
{
	private readonly int _groupId;

	private readonly int _bitsInBitField;

	public int GroupId => _groupId;

	public bool IsBitField => _bitsInBitField > 0;

	public int BitsInBitField => _bitsInBitField;

	public SerializationAttributeAttribute(int groupId = 0)
	{
		_groupId = groupId;
	}

	public SerializationAttributeAttribute(int groupId, int bitsInBitField)
	{
		_groupId = groupId;
		if (bitsInBitField < 0 || bitsInBitField > 64)
		{
			throw new ArgumentException("Invalid bitsInBitField", "bitsInBitField");
		}
		_bitsInBitField = bitsInBitField;
	}
}
