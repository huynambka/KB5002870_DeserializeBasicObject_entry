using System.Collections;

namespace Cobalt.OneNotePropertiesX;

public static class PropertyTypesDictionary
{
	private static readonly Hashtable _dictionary;

	private static readonly Hashtable _dictionary14;

	private static readonly Hashtable _dictionaryWord;

	private static readonly Hashtable _dictionaryWordNonPersisted;

	private static readonly Hashtable _dictionaryClientServer;

	public static uint GetPropertyType(uint propertyIndex, PropertySpaceId propertySpaceId, PropertyStorageType storageType)
	{
		checked
		{
			if (propertySpaceId == PropertySpaceId.Jot11Persisted && _dictionary.Contains((int)propertyIndex))
			{
				return (uint)_dictionary[(int)propertyIndex];
			}
			if (propertySpaceId == PropertySpaceId.Jot14Persisted && _dictionary14.Contains((int)propertyIndex))
			{
				return (uint)_dictionary14[(int)propertyIndex];
			}
			if (propertySpaceId == PropertySpaceId.WordCompanionPersisted && _dictionaryWord.Contains((int)propertyIndex))
			{
				return (uint)_dictionaryWord[(int)propertyIndex];
			}
			if (propertySpaceId == PropertySpaceId.WordCompanion && _dictionaryWordNonPersisted.Contains((int)propertyIndex))
			{
				return (uint)_dictionaryWordNonPersisted[(int)propertyIndex];
			}
			if (propertySpaceId == PropertySpaceId.Box4ClientServer && _dictionaryClientServer.Contains((int)propertyIndex))
			{
				return (uint)_dictionaryClientServer[(int)propertyIndex];
			}
			return PropertyType.DefinePropertyType((uint)storageType, storageType);
		}
	}

	static PropertyTypesDictionary()
	{
		_dictionary = new Hashtable();
		_dictionary14 = new Hashtable();
		_dictionaryWord = new Hashtable();
		_dictionaryWordNonPersisted = new Hashtable();
		_dictionaryClientServer = new Hashtable();
		_dictionary.Add(3, PropertyType.UInt_8);
		_dictionary.Add(4, PropertyType.Bool);
		_dictionary.Add(5, PropertyType.Bool);
		_dictionary.Add(6, PropertyType.Bool);
		_dictionary.Add(7, PropertyType.Bool);
		_dictionary.Add(8, PropertyType.Bool);
		_dictionary.Add(9, PropertyType.Bool);
		_dictionary.Add(10, PropertyType.String);
		_dictionary.Add(11, PropertyType.Int_16);
		_dictionary.Add(12, PropertyType.UInt_32);
		_dictionary.Add(13, PropertyType.UInt_32);
		_dictionary.Add(18, PropertyType.ArrayOfFloat32s);
		_dictionary.Add(20, PropertyType.Float_32);
		_dictionary.Add(21, PropertyType.Float_32);
		_dictionary.Add(26, PropertyType.ArrayOfCharCodesWithLength);
		_dictionary.Add(27, PropertyType.Float_32);
		_dictionary.Add(28, PropertyType.Float_32);
		_dictionary.Add(31, PropertyType.ArrayOfObjectIds);
		_dictionary.Add(32, PropertyType.ArrayOfObjectIds);
		_dictionary.Add(34, PropertyType.String);
		_dictionary.Add(36, PropertyType.ArrayOfObjectIds);
		_dictionary.Add(38, PropertyType.ArrayOfObjectIds);
		_dictionary.Add(39, PropertyType.Float_32);
		_dictionary.Add(40, PropertyType.Float_32);
		_dictionary.Add(48, PropertyType.Guid);
		_dictionary.Add(59, PropertyType.Int_32);
		_dictionary.Add(63, PropertyType.ObjectId);
		_dictionary.Add(70, PropertyType.Float_32);
		_dictionary.Add(71, PropertyType.Float_32);
		_dictionary.Add(72, PropertyType.Float_32);
		_dictionary.Add(73, PropertyType.Float_32);
		_dictionary.Add(74, PropertyType.Float_32);
		_dictionary.Add(75, PropertyType.Float_32);
		_dictionary.Add(82, PropertyType.String);
		_dictionary.Add(101, PropertyType.DateTime_64);
		_dictionary.Add(135, PropertyType.Bool);
		_dictionary.Add(136, PropertyType.Bool);
		_dictionary.Add(178, PropertyType.Bool);
		_dictionary.Add(180, PropertyType.Bool);
		_dictionary.Add(181, PropertyType.Bool);
		_dictionary.Add(183, PropertyType.Int_32);
		_dictionary.Add(189, PropertyType.Bool);
		_dictionary.Add(190, PropertyType.UInt_32);
		_dictionary.Add(192, PropertyType.UInt_8);
		_dictionary.Add(203, PropertyType.Float_32);
		_dictionary.Add(218, PropertyType.ArrayOfCharCodesWithLength);
		_dictionary.Add(222, PropertyType.Bool);
		_dictionary.Add(224, PropertyType.Bool);
		_dictionary.Add(236, PropertyType.Float_32);
		_dictionary.Add(243, PropertyType.String);
		_dictionary.Add(265, PropertyType.DateTime_32);
		_dictionary.Add(268, PropertyType.Bool);
		_dictionary.Add(270, PropertyType.UInt_16);
		_dictionary.Add(271, PropertyType.Float_32);
		_dictionary.Add(272, PropertyType.Float_32);
		_dictionary.Add(334, PropertyType.UInt_32);
		_dictionary.Add(340, PropertyType.String);
		_dictionary.Add(343, PropertyType.Int_32);
		_dictionary.Add(344, PropertyType.Int_32);
		_dictionary.Add(348, PropertyType.UInt_32);
		_dictionary.Add(350, PropertyType.Bool);
		_dictionary.Add(351, PropertyType.ArrayOfObjectIds);
		_dictionary.Add(354, PropertyType.ArrayOfObjectSpaceIds);
		_dictionary.Add(355, PropertyType.ArrayOfObjectSpaceIds);
		_dictionary.Add(358, PropertyType.ByteArray);
		_dictionary.Add(361, PropertyType.String);
		_dictionary.Add(363, PropertyType.String);
		_dictionary.Add(373, PropertyType.String);
		_dictionary.Add(374, PropertyType.String);
		_dictionary.Add(375, PropertyType.DateTime_64);
		_dictionary.Add(378, PropertyType.DateTime_32);
		_dictionary.Add(381, PropertyType.ByteArray);
		_dictionary.Add(403, PropertyType.UInt_32);
		_dictionary.Add(404, PropertyType.Guid);
		_dictionary.Add(405, PropertyType.Guid);
		_dictionary.Add(409, PropertyType.UInt_32);
		_dictionary.Add(412, PropertyType.String);
		_dictionary.Add(414, PropertyType.String);
		_dictionary.Add(457, PropertyType.Bool);
		_dictionary.Add(471, PropertyType.String);
		_dictionary.Add(504, PropertyType.String);
		_dictionary.Add(511, PropertyType.Int_32);
		_dictionary.Add(530, PropertyType.ArrayOfUINT32s);
		_dictionary.Add(544, PropertyType.String);
		_dictionary.Add(600, PropertyType.String);
		_dictionary14.Add(10, PropertyType.ByteArray);
		_dictionary14.Add(11, PropertyType.ByteArray);
		_dictionary14.Add(12, PropertyType.Float_32);
		_dictionary14.Add(13, PropertyType.Float_32);
		_dictionary14.Add(24, PropertyType.ByteArray);
		_dictionary14.Add(26, PropertyType.ByteArray);
		_dictionary14.Add(30, PropertyType.ByteArray);
		_dictionary14.Add(36, PropertyType.String);
		_dictionary14.Add(42, PropertyType.ArrayOfContextIds);
		_dictionary14.Add(46, PropertyType.Float_32);
		_dictionary14.Add(47, PropertyType.Float_32);
		_dictionary14.Add(48, PropertyType.Float_32);
		_dictionary14.Add(53, PropertyType.String);
		_dictionary14.Add(54, PropertyType.String);
		_dictionary14.Add(55, PropertyType.String);
		_dictionary14.Add(57, PropertyType.OneByte);
		_dictionary14.Add(58, PropertyType.String);
		_dictionary14.Add(62, PropertyType.Guid);
		_dictionary14.Add(77, PropertyType.ArrayOfPropertySets);
		_dictionary14.Add(87, PropertyType.UInt_32);
		_dictionary14.Add(88, PropertyType.ArrayOfObjectIds);
		_dictionary14.Add(90, PropertyType.String);
		_dictionary14.Add(99, PropertyType.UInt_16);
		_dictionary14.Add(100, PropertyType.Int_16);
		_dictionary14.Add(101, PropertyType.UInt_32);
		_dictionary14.Add(102, PropertyType.UInt_32);
		_dictionary14.Add(103, PropertyType.UInt_32);
		_dictionary14.Add(104, PropertyType.String);
		_dictionary14.Add(107, PropertyType.DateTime_32);
		_dictionary14.Add(110, PropertyType.DateTime_32);
		_dictionary14.Add(111, PropertyType.DateTime_32);
		_dictionary14.Add(112, PropertyType.UInt_16);
		_dictionary14.Add(113, PropertyType.ArrayOfObjectIds);
		_dictionary14.Add(114, PropertyType.ArrayOfPropertySets);
		_dictionary14.Add(115, PropertyType.UInt_8);
		_dictionary14.Add(118, PropertyType.Bool);
		_dictionary14.Add(119, PropertyType.Int_8);
		_dictionary14.Add(123, PropertyType.ArrayOfContextIds);
		_dictionary14.Add(138, PropertyType.String);
		_dictionary14.Add(150, PropertyType.String);
		_dictionary14.Add(155, PropertyType.String);
		_dictionary14.Add(158, PropertyType.Float_32);
		_dictionary14.Add(159, PropertyType.Float_32);
		_dictionary14.Add(160, PropertyType.Float_32);
		_dictionary14.Add(161, PropertyType.Float_32);
		_dictionary14.Add(162, PropertyType.Float_32);
		_dictionary14.Add(163, PropertyType.Float_32);
		_dictionary14.Add(164, PropertyType.Float_32);
		_dictionary14.Add(165, PropertyType.Float_32);
		_dictionary14.Add(202, PropertyType.String);
		_dictionary14.Add(203, PropertyType.Int_32);
		_dictionary14.Add(205, PropertyType.Float_32);
		_dictionary14.Add(206, PropertyType.Float_32);
		_dictionary14.Add(217, PropertyType.String);
		_dictionary14.Add(221, PropertyType.Bool);
		_dictionary14.Add(223, PropertyType.String);
		_dictionary14.Add(224, PropertyType.UInt_32);
		_dictionaryWord.Add(2, PropertyType.Int_32);
		_dictionaryWord.Add(3, PropertyType.Int_32);
		_dictionaryWord.Add(4, PropertyType.Int_32);
		_dictionaryWord.Add(5, PropertyType.Int_32);
		_dictionaryWord.Add(7, PropertyType.ArrayOfUINT32s);
		_dictionaryWord.Add(8, PropertyType.String);
		_dictionaryWord.Add(9, PropertyType.ArrayOfUINT32s);
		_dictionaryWord.Add(13, PropertyType.Int_32);
		_dictionaryWord.Add(14, PropertyType.String);
		_dictionaryWord.Add(15, PropertyType.Int_32);
		_dictionaryWord.Add(16, PropertyType.Int_32);
		_dictionaryWord.Add(17, PropertyType.String);
		_dictionaryWord.Add(18, PropertyType.ObjectId);
		_dictionaryWord.Add(19, PropertyType.UInt_32);
		_dictionaryWord.Add(24, PropertyType.Int_32);
		_dictionaryWord.Add(25, PropertyType.Int_32);
		_dictionaryWord.Add(31, PropertyType.UInt_8);
		_dictionaryWord.Add(32, PropertyType.String);
		_dictionaryWord.Add(33, PropertyType.String);
		_dictionaryWord.Add(34, PropertyType.Int_8);
		_dictionaryWord.Add(41, PropertyType.String);
		_dictionaryWord.Add(43, PropertyType.String);
		_dictionaryWord.Add(47, PropertyType.Int_32);
		_dictionaryWord.Add(49, PropertyType.String);
		_dictionaryWord.Add(50, PropertyType.String);
		_dictionaryWord.Add(54, PropertyType.String);
		_dictionaryWord.Add(55, PropertyType.Int_8);
		_dictionaryWord.Add(56, PropertyType.Bool);
		_dictionaryWord.Add(57, PropertyType.Int_32);
		_dictionaryWord.Add(58, PropertyType.UInt_32);
		_dictionaryWord.Add(59, PropertyType.UInt_32);
		_dictionaryWord.Add(60, PropertyType.Int_32);
		_dictionaryWord.Add(61, PropertyType.String);
		_dictionaryWord.Add(64, PropertyType.String);
		_dictionaryWord.Add(65, PropertyType.Int_32);
		_dictionaryWord.Add(66, PropertyType.Int_32);
		_dictionaryWord.Add(67, PropertyType.UInt_32);
		_dictionaryWord.Add(68, PropertyType.UInt_32);
		_dictionaryWord.Add(69, PropertyType.Int_32);
		_dictionaryWord.Add(70, PropertyType.Int_32);
		_dictionaryWord.Add(71, PropertyType.UInt_32);
		_dictionaryWord.Add(73, PropertyType.UInt_32);
		_dictionaryWord.Add(74, PropertyType.UInt_32);
		_dictionaryWord.Add(76, PropertyType.String);
		_dictionaryWord.Add(77, PropertyType.String);
		_dictionaryWord.Add(78, PropertyType.String);
		_dictionaryWord.Add(79, PropertyType.String);
		_dictionaryWord.Add(80, PropertyType.ArrayOfFloat32s);
		_dictionaryWord.Add(81, PropertyType.Int_32);
		_dictionaryWord.Add(83, PropertyType.Bool);
		_dictionaryWord.Add(84, PropertyType.Int_32);
		_dictionaryWord.Add(86, PropertyType.Bool);
		_dictionaryWord.Add(87, PropertyType.Int_32);
		_dictionaryWord.Add(88, PropertyType.ContextId);
		_dictionaryWord.Add(89, PropertyType.String);
		_dictionaryWord.Add(90, PropertyType.String);
		_dictionaryWord.Add(91, PropertyType.String);
		_dictionaryWord.Add(92, PropertyType.String);
		_dictionaryWord.Add(93, PropertyType.String);
		_dictionaryWord.Add(94, PropertyType.UInt_32);
		_dictionaryWord.Add(95, PropertyType.ArrayOfObjectIds);
		_dictionaryWord.Add(96, PropertyType.Bool);
		_dictionaryWord.Add(97, PropertyType.String);
		_dictionaryWord.Add(98, PropertyType.ArrayOfObjectIds);
		_dictionaryWord.Add(99, PropertyType.String);
		_dictionaryWord.Add(100, PropertyType.String);
		_dictionaryWord.Add(101, PropertyType.String);
		_dictionaryWord.Add(102, PropertyType.String);
		_dictionaryWord.Add(103, PropertyType.Int_32);
		_dictionaryWord.Add(104, PropertyType.Bool);
		_dictionaryWord.Add(105, PropertyType.ArrayOfUINT32s);
		_dictionaryWord.Add(107, PropertyType.ArrayOfUINT32s);
		_dictionaryWord.Add(108, PropertyType.ArrayOfUINT32s);
		_dictionaryWord.Add(109, PropertyType.Bool);
		_dictionaryWord.Add(110, PropertyType.Bool);
		_dictionaryWord.Add(111, PropertyType.String);
		_dictionaryWord.Add(112, PropertyType.Bool);
		_dictionaryWord.Add(113, PropertyType.Guid);
		_dictionaryWord.Add(114, PropertyType.Bool);
		_dictionaryWord.Add(115, PropertyType.Int_32);
		_dictionaryWord.Add(116, PropertyType.Int_32);
		_dictionaryWord.Add(117, PropertyType.Int_32);
		_dictionaryWord.Add(118, PropertyType.Bool);
		_dictionaryWord.Add(119, PropertyType.ArrayOfUINT32s);
		_dictionaryWord.Add(120, PropertyType.String);
		_dictionaryWord.Add(121, PropertyType.Int_32);
		_dictionaryWord.Add(122, PropertyType.Bool);
		_dictionaryWordNonPersisted.Add(17, PropertyType.String);
		_dictionaryClientServer.Add(0, PropertyType.String);
		_dictionaryClientServer.Add(1, PropertyType.String);
		_dictionaryClientServer.Add(3, PropertyType.String);
		_dictionaryClientServer.Add(4, PropertyType.String);
		_dictionaryClientServer.Add(5, PropertyType.String);
		_dictionaryClientServer.Add(6, PropertyType.String);
		_dictionaryClientServer.Add(7, PropertyType.String);
		_dictionaryClientServer.Add(8, PropertyType.String);
		_dictionaryClientServer.Add(12, PropertyType.String);
	}
}
