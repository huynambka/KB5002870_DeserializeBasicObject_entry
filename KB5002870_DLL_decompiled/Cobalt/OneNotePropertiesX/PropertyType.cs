namespace Cobalt.OneNotePropertiesX;

public static class PropertyType
{
	public static readonly uint Nil = DefinePropertyType(0u, PropertyStorageType.Nil);

	public static readonly uint NoData = DefinePropertyType(1u, PropertyStorageType.First);

	public static readonly uint Bool = DefinePropertyType(2u, PropertyStorageType.Bool);

	public static readonly uint OneByte = DefinePropertyType(3u, PropertyStorageType.OneByteOfData);

	public static readonly uint TwoBytes = DefinePropertyType(4u, PropertyStorageType.TwoBytesOfData);

	public static readonly uint FourBytes = DefinePropertyType(5u, PropertyStorageType.FourBytesOfData);

	public static readonly uint EightBytes = DefinePropertyType(6u, PropertyStorageType.EightBytesOfData);

	public static readonly uint ByteArray = DefinePropertyType(7u, PropertyStorageType.FourBytesOfLengthFollowedByData);

	public static readonly uint ObjectId = DefinePropertyType(8u, PropertyStorageType.ObjectId);

	public static readonly uint ArrayOfObjectIds = DefinePropertyType(9u, PropertyStorageType.ArrayOfObjectIds);

	public static readonly uint ObjectSpaceId = DefinePropertyType(10u, PropertyStorageType.SubspaceId);

	public static readonly uint ArrayOfObjectSpaceIds = DefinePropertyType(11u, PropertyStorageType.ArrayOfSubspaceIds);

	public static readonly uint ContextId = DefinePropertyType(12u, PropertyStorageType.ContextId);

	public static readonly uint ArrayOfContextIds = DefinePropertyType(13u, PropertyStorageType.ArrayOfContextIds);

	public static readonly uint Reserved14 = DefinePropertyType(14u, PropertyStorageType.Reserved14);

	public static readonly uint Reserved15 = DefinePropertyType(15u, PropertyStorageType.Reserved15);

	public static readonly uint ArrayOfPropertyValues = DefinePropertyType(16u, PropertyStorageType.ArrayOfPropertyValues);

	public static readonly uint PropertySet = DefinePropertyType(17u, PropertyStorageType.PropertySet);

	public static readonly uint IUnknown = DefinePropertyType(18u, PropertyStorageType.IUnknown);

	public static readonly uint IUnknownInPropertySet = DefinePropertyType(19u, PropertyStorageType.IUnknownInPropertySet);

	public static readonly uint Reserved20 = DefinePropertyType(20u, PropertyStorageType.Reserved20);

	public static readonly uint Reserved21 = DefinePropertyType(21u, PropertyStorageType.Reserved21);

	public static readonly uint Reserved22 = DefinePropertyType(22u, PropertyStorageType.Reserved22);

	public static readonly uint Reserved23 = DefinePropertyType(23u, PropertyStorageType.Reserved23);

	public static readonly uint Reserved24 = DefinePropertyType(24u, PropertyStorageType.Reserved24);

	public static readonly uint Reserved25 = DefinePropertyType(25u, PropertyStorageType.Reserved25);

	public static readonly uint Reserved26 = DefinePropertyType(26u, PropertyStorageType.Reserved26);

	public static readonly uint Reserved27 = DefinePropertyType(27u, PropertyStorageType.Reserved27);

	public static readonly uint Reserved28 = DefinePropertyType(28u, PropertyStorageType.Reserved28);

	public static readonly uint Reserved29 = DefinePropertyType(29u, PropertyStorageType.Reserved29);

	public static readonly uint Reserved30 = DefinePropertyType(30u, PropertyStorageType.Reserved30);

	public static readonly uint Conflict = DefinePropertyType(31u, PropertyStorageType.Conflict);

	public static readonly uint Int_8 = DefinePropertyType(32u, PropertyStorageType.OneByteOfData);

	public static readonly uint Int_16 = DefinePropertyType(33u, PropertyStorageType.TwoBytesOfData);

	public static readonly uint Int_32 = DefinePropertyType(34u, PropertyStorageType.FourBytesOfData);

	public static readonly uint UInt_8 = DefinePropertyType(36u, PropertyStorageType.OneByteOfData);

	public static readonly uint UInt_16 = DefinePropertyType(37u, PropertyStorageType.TwoBytesOfData);

	public static readonly uint UInt_32 = DefinePropertyType(38u, PropertyStorageType.FourBytesOfData);

	public static readonly uint Float_32 = DefinePropertyType(40u, PropertyStorageType.FourBytesOfData);

	public static readonly uint Float_64 = DefinePropertyType(41u, PropertyStorageType.EightBytesOfData);

	public static readonly uint ArrayOfUINT32s = DefinePropertyType(48u, PropertyStorageType.FourBytesOfLengthFollowedByData);

	public static readonly uint ArrayOfFloat32s = DefinePropertyType(50u, PropertyStorageType.FourBytesOfLengthFollowedByData);

	public static readonly uint String = DefinePropertyType(58u, PropertyStorageType.FourBytesOfLengthFollowedByData);

	public static readonly uint ArrayOfCharCodesWithLength = DefinePropertyType(59u, PropertyStorageType.FourBytesOfLengthFollowedByData);

	public static readonly uint Guid = DefinePropertyType(63u, PropertyStorageType.FourBytesOfLengthFollowedByData);

	public static readonly uint DateTime_64 = DefinePropertyType(67u, PropertyStorageType.EightBytesOfData);

	public static readonly uint ArrayOfPropertySets = DefinePropertyType(78u, PropertyStorageType.FourBytesOfLengthFollowedByData);

	public static readonly uint DateTime_32 = DefinePropertyType(75u, PropertyStorageType.FourBytesOfData);

	internal static uint DefinePropertyType(uint index, PropertyStorageType storageType)
	{
		return index | (checked((uint)storageType) << 16);
	}

	public static PropertyStorageType GetStorageType(uint propertyType)
	{
		return (PropertyStorageType)checked((int)(propertyType >> 16));
	}
}
