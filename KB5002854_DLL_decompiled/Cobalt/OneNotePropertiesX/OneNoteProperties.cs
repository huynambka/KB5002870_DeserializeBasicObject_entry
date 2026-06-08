using System;
using System.Collections.Generic;
using System.Reflection;

namespace Cobalt.OneNotePropertiesX;

public class OneNoteProperties
{
	public class PersistedProperties
	{
		public static readonly uint LayoutTightLayout = PropertyId.Define(PropertySpaceId.Jot11Persisted, 0u, PropertyStorageType.Bool);

		public static readonly uint OutlineElementChildLevel = PropertyId.Define(PropertySpaceId.Jot11Persisted, 3u, PropertyStorageType.OneByteOfData);

		public static readonly uint Bold = PropertyId.Define(PropertySpaceId.Jot11Persisted, 4u, PropertyStorageType.Bool);

		public static readonly uint Italic = PropertyId.Define(PropertySpaceId.Jot11Persisted, 5u, PropertyStorageType.Bool);

		public static readonly uint Underline = PropertyId.Define(PropertySpaceId.Jot11Persisted, 6u, PropertyStorageType.Bool);

		public static readonly uint Strikethrough = PropertyId.Define(PropertySpaceId.Jot11Persisted, 7u, PropertyStorageType.Bool);

		public static readonly uint Superscript = PropertyId.Define(PropertySpaceId.Jot11Persisted, 8u, PropertyStorageType.Bool);

		public static readonly uint Subscript = PropertyId.Define(PropertySpaceId.Jot11Persisted, 9u, PropertyStorageType.Bool);

		public static readonly uint Font = PropertyId.Define(PropertySpaceId.Jot11Persisted, 10u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint FontSize = PropertyId.Define(PropertySpaceId.Jot11Persisted, 11u, PropertyStorageType.TwoBytesOfData);

		public static readonly uint FontColor = PropertyId.Define(PropertySpaceId.Jot11Persisted, 12u, PropertyStorageType.FourBytesOfData);

		public static readonly uint Highlight = PropertyId.Define(PropertySpaceId.Jot11Persisted, 13u, PropertyStorageType.FourBytesOfData);

		public static readonly uint RgOutlineIndentDistance = PropertyId.Define(PropertySpaceId.Jot11Persisted, 18u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint BodyTextAlignment = PropertyId.Define(PropertySpaceId.Jot11Persisted, 19u, PropertyStorageType.OneByteOfData);

		public static readonly uint OffsetFromParentHoriz = PropertyId.Define(PropertySpaceId.Jot11Persisted, 20u, PropertyStorageType.FourBytesOfData);

		public static readonly uint OffsetFromParentVert = PropertyId.Define(PropertySpaceId.Jot11Persisted, 21u, PropertyStorageType.FourBytesOfData);

		public static readonly uint NumberListFormat = PropertyId.Define(PropertySpaceId.Jot11Persisted, 26u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint LayoutMaxWidth = PropertyId.Define(PropertySpaceId.Jot11Persisted, 27u, PropertyStorageType.FourBytesOfData);

		public static readonly uint LayoutMaxHeight = PropertyId.Define(PropertySpaceId.Jot11Persisted, 28u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ContentNodes = PropertyId.Define(PropertySpaceId.Jot11Persisted, 31u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint ElementNodes = PropertyId.Define(PropertySpaceId.Jot11Persisted, 32u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint RichEditTextUnicode = PropertyId.Define(PropertySpaceId.Jot11Persisted, 34u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ListNodes = PropertyId.Define(PropertySpaceId.Jot11Persisted, 38u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint NotebookMangementEntityGuid = PropertyId.Define(PropertySpaceId.Jot11Persisted, 48u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint OutlineElementRTL = PropertyId.Define(PropertySpaceId.Jot11Persisted, 52u, PropertyStorageType.Bool);

		public static readonly uint LanguageID = PropertyId.Define(PropertySpaceId.Jot11Persisted, 59u, PropertyStorageType.FourBytesOfData);

		public static readonly uint LayoutAlignmentInParent = PropertyId.Define(PropertySpaceId.Jot11Persisted, 62u, PropertyStorageType.FourBytesOfData);

		public static readonly uint PictureContainer = PropertyId.Define(PropertySpaceId.Jot11Persisted, 63u, PropertyStorageType.ObjectId);

		public static readonly uint ListFont = PropertyId.Define(PropertySpaceId.Jot11Persisted, 82u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint Color = PropertyId.Define(PropertySpaceId.Jot11Persisted, 87u, PropertyStorageType.FourBytesOfData);

		public static readonly uint TopologyCreationTimeStamp = PropertyId.Define(PropertySpaceId.Jot11Persisted, 101u, PropertyStorageType.EightBytesOfData);

		public static readonly uint LayoutAlignmentSelf = PropertyId.Define(PropertySpaceId.Jot11Persisted, 132u, PropertyStorageType.FourBytesOfData);

		public static readonly uint IsTitleTime = PropertyId.Define(PropertySpaceId.Jot11Persisted, 135u, PropertyStorageType.Bool);

		public static readonly uint IsBoilerText = PropertyId.Define(PropertySpaceId.Jot11Persisted, 136u, PropertyStorageType.Bool);

		public static readonly uint EnforceOutlineStructure = PropertyId.Define(PropertySpaceId.Jot11Persisted, 145u, PropertyStorageType.Bool);

		public static readonly uint CannotBeSelected = PropertyId.Define(PropertySpaceId.Jot11Persisted, 178u, PropertyStorageType.Bool);

		public static readonly uint IsTitleText = PropertyId.Define(PropertySpaceId.Jot11Persisted, 180u, PropertyStorageType.Bool);

		public static readonly uint IsTitleDate = PropertyId.Define(PropertySpaceId.Jot11Persisted, 181u, PropertyStorageType.Bool);

		public static readonly uint ListRestart = PropertyId.Define(PropertySpaceId.Jot11Persisted, 183u, PropertyStorageType.FourBytesOfData);

		public static readonly uint SectionOrder = PropertyId.Define(PropertySpaceId.Jot11Persisted, 185u, PropertyStorageType.FourBytesOfData);

		public static readonly uint NotebookColor = PropertyId.Define(PropertySpaceId.Jot11Persisted, 190u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ListFormatBits = PropertyId.Define(PropertySpaceId.Jot11Persisted, 192u, PropertyStorageType.OneByteOfData);

		public static readonly uint ListSpacingMu = PropertyId.Define(PropertySpaceId.Jot11Persisted, 203u, PropertyStorageType.FourBytesOfData);

		public static readonly uint AutoTriggerString = PropertyId.Define(PropertySpaceId.Jot11Persisted, 218u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsReadOnly = PropertyId.Define(PropertySpaceId.Jot11Persisted, 222u, PropertyStorageType.Bool);

		public static readonly uint LayoutMinimumOutlineWidth = PropertyId.Define(PropertySpaceId.Jot11Persisted, 236u, PropertyStorageType.FourBytesOfData);

		public static readonly uint PageTitle = PropertyId.Define(PropertySpaceId.Jot11Persisted, 243u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint TocEntryIndex_OidIndex = PropertyId.Define(PropertySpaceId.Jot11Persisted, 246u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint RichTextLanguageId = PropertyId.Define(PropertySpaceId.Jot11Persisted, 254u, PropertyStorageType.TwoBytesOfData);

		public static readonly uint CreationTimeStamp = PropertyId.Define(PropertySpaceId.Jot11Persisted, 265u, PropertyStorageType.FourBytesOfData);

		public static readonly uint Deletable = PropertyId.Define(PropertySpaceId.Jot11Persisted, 268u, PropertyStorageType.Bool);

		public static readonly uint ListMSAAIndex = PropertyId.Define(PropertySpaceId.Jot11Persisted, 270u, PropertyStorageType.TwoBytesOfData);

		public static readonly uint PageMarginOriginX = PropertyId.Define(PropertySpaceId.Jot11Persisted, 271u, PropertyStorageType.FourBytesOfData);

		public static readonly uint PageMarginOriginY = PropertyId.Define(PropertySpaceId.Jot11Persisted, 272u, PropertyStorageType.FourBytesOfData);

		public static readonly uint TableRowCount = PropertyId.Define(PropertySpaceId.Jot11Persisted, 343u, PropertyStorageType.FourBytesOfData);

		public static readonly uint TableColumnCount = PropertyId.Define(PropertySpaceId.Jot11Persisted, 344u, PropertyStorageType.FourBytesOfData);

		public static readonly uint TableBordersVisible = PropertyId.Define(PropertySpaceId.Jot11Persisted, 350u, PropertyStorageType.Bool);

		public static readonly uint StructureElementNodes = PropertyId.Define(PropertySpaceId.Jot11Persisted, 351u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint GraphSpaceElementNodes = PropertyId.Define(PropertySpaceId.Jot11Persisted, 355u, PropertyStorageType.ArrayOfSubspaceIds);

		public static readonly uint TableColumnWidths = PropertyId.Define(PropertySpaceId.Jot11Persisted, 358u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint SectionName = PropertyId.Define(PropertySpaceId.Jot11Persisted, 361u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint SectionFileName = PropertyId.Define(PropertySpaceId.Jot11Persisted, 363u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint Author = PropertyId.Define(PropertySpaceId.Jot11Persisted, 373u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint LastModifier = PropertyId.Define(PropertySpaceId.Jot11Persisted, 374u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint LastModifiedTimeStamp = PropertyId.Define(PropertySpaceId.Jot11Persisted, 375u, PropertyStorageType.EightBytesOfData);

		public static readonly uint AuthorOriginal = PropertyId.Define(PropertySpaceId.Jot11Persisted, 376u, PropertyStorageType.ObjectId);

		public static readonly uint AuthorMostRecent = PropertyId.Define(PropertySpaceId.Jot11Persisted, 377u, PropertyStorageType.ObjectId);

		public static readonly uint LastModifiedTime = PropertyId.Define(PropertySpaceId.Jot11Persisted, 378u, PropertyStorageType.FourBytesOfData);

		public static readonly uint IsConflictPage = PropertyId.Define(PropertySpaceId.Jot11Persisted, 380u, PropertyStorageType.Bool);

		public static readonly uint TableLockedColumns = PropertyId.Define(PropertySpaceId.Jot11Persisted, 381u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint SchemaRevisionInOrderToRead = PropertyId.Define(PropertySpaceId.Jot11Persisted, 386u, PropertyStorageType.FourBytesOfData);

		public static readonly uint FileNameCRC = PropertyId.Define(PropertySpaceId.Jot11Persisted, 403u, PropertyStorageType.FourBytesOfData);

		public static readonly uint FileIdentityGuid = PropertyId.Define(PropertySpaceId.Jot11Persisted, 404u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint FileAncestorIdentityGuid = PropertyId.Define(PropertySpaceId.Jot11Persisted, 405u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsConflictObjectForRender = PropertyId.Define(PropertySpaceId.Jot11Persisted, 406u, PropertyStorageType.Bool);

		public static readonly uint HasConflictPages = PropertyId.Define(PropertySpaceId.Jot11Persisted, 407u, PropertyStorageType.Bool);

		public static readonly uint FileLastCodeVersionThatWroteToIt = PropertyId.Define(PropertySpaceId.Jot11Persisted, 409u, PropertyStorageType.FourBytesOfData);

		public static readonly uint EmbeddedFileName = PropertyId.Define(PropertySpaceId.Jot11Persisted, 412u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ConflictingUserName = PropertyId.Define(PropertySpaceId.Jot11Persisted, 414u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IndentLists = PropertyId.Define(PropertySpaceId.Jot11Persisted, 457u, PropertyStorageType.Bool);

		public static readonly uint PendingGraphSpaceDelete = PropertyId.Define(PropertySpaceId.Jot11Persisted, 460u, PropertyStorageType.Bool);

		public static readonly uint ImageFilename = PropertyId.Define(PropertySpaceId.Jot11Persisted, 471u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsDeletedGraphSpaceContent = PropertyId.Define(PropertySpaceId.Jot11Persisted, 489u, PropertyStorageType.Bool);

		public static readonly uint PageLevel = PropertyId.Define(PropertySpaceId.Jot11Persisted, 511u, PropertyStorageType.FourBytesOfData);

		public static readonly uint TextRunIndex = PropertyId.Define(PropertySpaceId.Jot11Persisted, 530u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint TextRunFormatting = PropertyId.Define(PropertySpaceId.Jot11Persisted, 531u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint IsLink = PropertyId.Define(PropertySpaceId.Jot11Persisted, 532u, PropertyStorageType.Bool);

		public static readonly uint IsHidden = PropertyId.Define(PropertySpaceId.Jot11Persisted, 534u, PropertyStorageType.Bool);

		public static readonly uint IsLinkProtected = PropertyId.Define(PropertySpaceId.Jot11Persisted, 537u, PropertyStorageType.Bool);

		public static readonly uint IsVersionHistoryEnabled = PropertyId.Define(PropertySpaceId.Jot11Persisted, 542u, PropertyStorageType.Bool);

		public static readonly uint HyperlinkUrl = PropertyId.Define(PropertySpaceId.Jot11Persisted, 544u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint TextRunIsEmbeddedObject = PropertyId.Define(PropertySpaceId.Jot11Persisted, 546u, PropertyStorageType.Bool);

		public static readonly uint ImageAltText = PropertyId.Define(PropertySpaceId.Jot11Persisted, 600u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint NumberListFormatStyle = PropertyId.Define(PropertySpaceId.Jot11Persisted, 699u, PropertyStorageType.FourBytesOfData);
	}

	public class PersistedProperties14
	{
		public static readonly uint MathFormatting = PropertyId.Define(PropertySpaceId.Jot14Persisted, 1u, PropertyStorageType.Bool);

		public static readonly uint InkPacketDescription = PropertyId.Define(PropertySpaceId.Jot14Persisted, 10u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint InkPacketDataCompressed = PropertyId.Define(PropertySpaceId.Jot14Persisted, 11u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint InkExtendedProp_BodyRect = PropertyId.Define(PropertySpaceId.Jot14Persisted, 24u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint InkExtendedProp_StrokeGUID = PropertyId.Define(PropertySpaceId.Jot14Persisted, 26u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint InkExtendedProp_WordAlts = PropertyId.Define(PropertySpaceId.Jot14Persisted, 30u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint FileDataObject_Extension = PropertyId.Define(PropertySpaceId.Jot14Persisted, 36u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ParagraphStyle = PropertyId.Define(PropertySpaceId.Jot14Persisted, 44u, PropertyStorageType.ObjectId);

		public static readonly uint ParagraphSpaceBefore = PropertyId.Define(PropertySpaceId.Jot14Persisted, 46u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParagraphSpaceAfter = PropertyId.Define(PropertySpaceId.Jot14Persisted, 47u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParagraphLineSpacingExact = PropertyId.Define(PropertySpaceId.Jot14Persisted, 48u, PropertyStorageType.FourBytesOfData);

		public static readonly uint LinkedNoteUri = PropertyId.Define(PropertySpaceId.Jot14Persisted, 53u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint LinkedNoteShortName = PropertyId.Define(PropertySpaceId.Jot14Persisted, 54u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint LinkedNoteExcerpt = PropertyId.Define(PropertySpaceId.Jot14Persisted, 55u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint LinkedNoteState = PropertyId.Define(PropertySpaceId.Jot14Persisted, 57u, PropertyStorageType.OneByteOfData);

		public static readonly uint LinkedNoteFriendlyName = PropertyId.Define(PropertySpaceId.Jot14Persisted, 58u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint FileDataObject_GUID = PropertyId.Define(PropertySpaceId.Jot14Persisted, 62u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		internal static readonly uint CachedMetaDataObjects = PropertyId.Define(PropertySpaceId.Jot14Persisted, 66u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint TextRunData = PropertyId.Define(PropertySpaceId.Jot14Persisted, 77u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint TextRunDataObject = PropertyId.Define(PropertySpaceId.Jot14Persisted, 88u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint ParagraphStyleId = PropertyId.Define(PropertySpaceId.Jot14Persisted, 90u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ActionItemType = PropertyId.Define(PropertySpaceId.Jot14Persisted, 99u, PropertyStorageType.TwoBytesOfData);

		public static readonly uint NoteTagShape = PropertyId.Define(PropertySpaceId.Jot14Persisted, 100u, PropertyStorageType.TwoBytesOfData);

		public static readonly uint NoteTagHighlightColor = PropertyId.Define(PropertySpaceId.Jot14Persisted, 101u, PropertyStorageType.FourBytesOfData);

		public static readonly uint NoteTagTextColor = PropertyId.Define(PropertySpaceId.Jot14Persisted, 102u, PropertyStorageType.FourBytesOfData);

		public static readonly uint NoteTagPropertyStatus = PropertyId.Define(PropertySpaceId.Jot14Persisted, 103u, PropertyStorageType.FourBytesOfData);

		public static readonly uint NoteTagLabel = PropertyId.Define(PropertySpaceId.Jot14Persisted, 104u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint NoteTagCreated = PropertyId.Define(PropertySpaceId.Jot14Persisted, 110u, PropertyStorageType.FourBytesOfData);

		public static readonly uint NoteTagCompleted = PropertyId.Define(PropertySpaceId.Jot14Persisted, 111u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ActionItemStatus = PropertyId.Define(PropertySpaceId.Jot14Persisted, 112u, PropertyStorageType.TwoBytesOfData);

		public static readonly uint ActionItemSchemaVersion = PropertyId.Define(PropertySpaceId.Jot14Persisted, 115u, PropertyStorageType.OneByteOfData);

		internal static readonly uint GraphSpaceVersionHistoryContextNodes = PropertyId.Define(PropertySpaceId.Jot14Persisted, 123u, PropertyStorageType.ArrayOfContextIds);

		public static readonly uint NoteTagDefinitionOid = PropertyId.Define(PropertySpaceId.Jot14Persisted, 136u, PropertyStorageType.ObjectId);

		public static readonly uint NoteTagStates = PropertyId.Define(PropertySpaceId.Jot14Persisted, 137u, PropertyStorageType.ArrayOfPropertyValues);

		public static readonly uint NextStyle = PropertyId.Define(PropertySpaceId.Jot14Persisted, 138u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint SchemaRevisionInOrderToWrite = PropertyId.Define(PropertySpaceId.Jot14Persisted, 139u, PropertyStorageType.FourBytesOfData);

		public static readonly uint BlockReadForWebEditor14 = PropertyId.Define(PropertySpaceId.Jot14Persisted, 141u, PropertyStorageType.Bool);

		public static readonly uint BlockWriteForWebEditor14 = PropertyId.Define(PropertySpaceId.Jot14Persisted, 144u, PropertyStorageType.Bool);

		public static readonly uint TextExtendedAscii = PropertyId.Define(PropertySpaceId.Jot14Persisted, 152u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint PreferredSectionName = PropertyId.Define(PropertySpaceId.Jot14Persisted, 155u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint WebPictureContainer14 = PropertyId.Define(PropertySpaceId.Jot14Persisted, 200u, PropertyStorageType.ObjectId);

		public static readonly uint ImageUploadState = PropertyId.Define(PropertySpaceId.Jot14Persisted, 203u, PropertyStorageType.FourBytesOfData);

		public static readonly uint PictureWidth = PropertyId.Define(PropertySpaceId.Jot14Persisted, 205u, PropertyStorageType.FourBytesOfData);

		public static readonly uint PictureHeight = PropertyId.Define(PropertySpaceId.Jot14Persisted, 206u, PropertyStorageType.FourBytesOfData);

		public static readonly uint StyleSet = PropertyId.Define(PropertySpaceId.Jot14Persisted, 216u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint StyleName = PropertyId.Define(PropertySpaceId.Jot14Persisted, 217u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint StyleTargetType = PropertyId.Define(PropertySpaceId.Jot14Persisted, 218u, PropertyStorageType.OneByteOfData);

		public static readonly uint CharacterStyle = PropertyId.Define(PropertySpaceId.Jot14Persisted, 219u, PropertyStorageType.ObjectId);

		public static readonly uint IsQuickStyle = PropertyId.Define(PropertySpaceId.Jot14Persisted, 220u, PropertyStorageType.First);

		public static readonly uint NoSpellingErrors = PropertyId.Define(PropertySpaceId.Jot14Persisted, 221u, PropertyStorageType.Bool);

		public static readonly uint IsHiddenStyle = PropertyId.Define(PropertySpaceId.Jot14Persisted, 222u, PropertyStorageType.Bool);

		public static readonly uint ParagraphStyleUIName = PropertyId.Define(PropertySpaceId.Jot14Persisted, 223u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint Shading = PropertyId.Define(PropertySpaceId.Jot14Persisted, 224u, PropertyStorageType.FourBytesOfData);
	}

	public class ClientServerProperties
	{
		public static readonly uint FileQuerySignature = PropertyId.Define(PropertySpaceId.Box4ClientServer, 0u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ObjectDataBlobId = PropertyId.Define(PropertySpaceId.Box4ClientServer, 1u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint OriginalElementNodes = PropertyId.Define(PropertySpaceId.Box4ClientServer, 2u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint SectionFileName = PropertyId.Define(PropertySpaceId.Box4ClientServer, 3u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint FileIdentityGuid = PropertyId.Define(PropertySpaceId.Box4ClientServer, 4u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint FolderChildFilename = PropertyId.Define(PropertySpaceId.Box4ClientServer, 5u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint DeletedElements = PropertyId.Define(PropertySpaceId.Box4ClientServer, 6u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint DeletedFileIdentityGuids = PropertyId.Define(PropertySpaceId.Box4ClientServer, 7u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint SectionFileIdentityGuids = PropertyId.Define(PropertySpaceId.Box4ClientServer, 9u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsVersionHistoryEnabled = PropertyId.Define(PropertySpaceId.Box4ClientServer, 11u, PropertyStorageType.Bool);

		public static readonly uint FileId = PropertyId.Define(PropertySpaceId.Box4ClientServer, 12u, PropertyStorageType.FourBytesOfData);
	}

	public class CommonProperties
	{
		public static readonly uint Nil = PropertyId.Define(PropertySpaceId.Common, 0u, PropertyType.GetStorageType(PropertyType.Nil));

		public static readonly uint NoData = PropertyId.Define(PropertySpaceId.Common, 1u, PropertyType.GetStorageType(PropertyType.NoData));

		public static readonly uint Bool = PropertyId.Define(PropertySpaceId.Common, 2u, PropertyType.GetStorageType(PropertyType.Bool));

		public static readonly uint OneByteOfData = PropertyId.Define(PropertySpaceId.Common, 3u, PropertyType.GetStorageType(PropertyType.OneByte));

		public static readonly uint TwoBytesOfData = PropertyId.Define(PropertySpaceId.Common, 4u, PropertyType.GetStorageType(PropertyType.TwoBytes));

		public static readonly uint FourBytesOfData = PropertyId.Define(PropertySpaceId.Common, 5u, PropertyType.GetStorageType(PropertyType.FourBytes));

		public static readonly uint EightBytesOfData = PropertyId.Define(PropertySpaceId.Common, 6u, PropertyType.GetStorageType(PropertyType.EightBytes));

		public static readonly uint FourBytesOfLengthFollowedByData = PropertyId.Define(PropertySpaceId.Common, 7u, PropertyType.GetStorageType(PropertyType.ByteArray));

		public static readonly uint ObjectId = PropertyId.Define(PropertySpaceId.Common, 8u, PropertyType.GetStorageType(PropertyType.ObjectId));

		public static readonly uint ArrayOfObjectIds = PropertyId.Define(PropertySpaceId.Common, 9u, PropertyType.GetStorageType(PropertyType.ArrayOfObjectIds));

		public static readonly uint ObjectSpaceId = PropertyId.Define(PropertySpaceId.Common, 10u, PropertyType.GetStorageType(PropertyType.ObjectSpaceId));

		public static readonly uint ArrayOfObjectSpaceIds = PropertyId.Define(PropertySpaceId.Common, 11u, PropertyType.GetStorageType(PropertyType.ArrayOfObjectSpaceIds));

		public static readonly uint ContextId = PropertyId.Define(PropertySpaceId.Common, 12u, PropertyType.GetStorageType(PropertyType.ContextId));

		public static readonly uint ArrayOfContextIds = PropertyId.Define(PropertySpaceId.Common, 13u, PropertyType.GetStorageType(PropertyType.ArrayOfContextIds));

		public static readonly uint Reserved14 = PropertyId.Define(PropertySpaceId.Common, 14u, PropertyType.GetStorageType(PropertyType.Reserved14));

		public static readonly uint Reserved15 = PropertyId.Define(PropertySpaceId.Common, 15u, PropertyType.GetStorageType(PropertyType.Reserved15));

		public static readonly uint ArrayOfPropertyValues = PropertyId.Define(PropertySpaceId.Common, 16u, PropertyType.GetStorageType(PropertyType.ArrayOfPropertyValues));

		public static readonly uint PropertySet = PropertyId.Define(PropertySpaceId.Common, 17u, PropertyType.GetStorageType(PropertyType.PropertySet));

		public static readonly uint IUnknown = PropertyId.Define(PropertySpaceId.Common, 18u, PropertyType.GetStorageType(PropertyType.IUnknown));

		public static readonly uint IUnknownInPropertySet = PropertyId.Define(PropertySpaceId.Common, 19u, PropertyType.GetStorageType(PropertyType.IUnknownInPropertySet));

		public static readonly uint Reserved20 = PropertyId.Define(PropertySpaceId.Common, 20u, PropertyType.GetStorageType(PropertyType.Reserved20));

		public static readonly uint Reserved21 = PropertyId.Define(PropertySpaceId.Common, 21u, PropertyType.GetStorageType(PropertyType.Reserved21));

		public static readonly uint Reserved22 = PropertyId.Define(PropertySpaceId.Common, 22u, PropertyType.GetStorageType(PropertyType.Reserved22));

		public static readonly uint Reserved23 = PropertyId.Define(PropertySpaceId.Common, 23u, PropertyType.GetStorageType(PropertyType.Reserved23));

		public static readonly uint Reserved24 = PropertyId.Define(PropertySpaceId.Common, 24u, PropertyType.GetStorageType(PropertyType.Reserved24));

		public static readonly uint Reserved25 = PropertyId.Define(PropertySpaceId.Common, 25u, PropertyType.GetStorageType(PropertyType.Reserved25));

		public static readonly uint Reserved26 = PropertyId.Define(PropertySpaceId.Common, 26u, PropertyType.GetStorageType(PropertyType.Reserved26));

		public static readonly uint Reserved27 = PropertyId.Define(PropertySpaceId.Common, 27u, PropertyType.GetStorageType(PropertyType.Reserved27));

		public static readonly uint Reserved28 = PropertyId.Define(PropertySpaceId.Common, 28u, PropertyType.GetStorageType(PropertyType.Reserved28));

		public static readonly uint Reserved29 = PropertyId.Define(PropertySpaceId.Common, 29u, PropertyType.GetStorageType(PropertyType.Reserved29));

		public static readonly uint Reserved30 = PropertyId.Define(PropertySpaceId.Common, 30u, PropertyType.GetStorageType(PropertyType.Reserved30));

		public static readonly uint Conflict = PropertyId.Define(PropertySpaceId.Common, 31u, PropertyType.GetStorageType(PropertyType.Conflict));
	}

	public static class WordProperties
	{
		public static readonly uint ListID = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 2u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ListLevel = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 3u, PropertyStorageType.FourBytesOfData);

		public static readonly uint BaseListId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 4u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaIndentLeft = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 5u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ListDefinitions = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 6u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint RunIds = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 7u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint DirtyRuns = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 8u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ThemeColors = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 9u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint RestartsWith = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 13u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ThemeTooltips = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 14u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint WordId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 15u, PropertyStorageType.FourBytesOfData);

		public static readonly uint PlaceholderKind = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 16u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ListIds = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 17u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint DocDefaultsId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 18u, PropertyStorageType.ObjectId);

		public static readonly uint RunId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 19u, PropertyStorageType.FourBytesOfData);

		public static readonly uint CannotBeDeleted = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 20u, PropertyStorageType.Bool);

		public static readonly uint GhostCell = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 21u, PropertyStorageType.Bool);

		public static readonly uint ComplexTable = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 22u, PropertyStorageType.Bool);

		public static readonly uint NoProof = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 23u, PropertyStorageType.Bool);

		public static readonly uint LanguageIDBidi = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 24u, PropertyStorageType.FourBytesOfData);

		public static readonly uint LanguageIDEastAsia = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 25u, PropertyStorageType.FourBytesOfData);

		public static readonly uint WordListLastStartAt = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 26u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParagraphSpaceBeforeAuto = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 29u, PropertyStorageType.Bool);

		public static readonly uint ParagraphSpaceAfterAuto = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 30u, PropertyStorageType.Bool);

		public static readonly uint LineSpacingRule = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 31u, PropertyStorageType.OneByteOfData);

		public static readonly uint DocumentFontsList = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 32u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ThemeFontsList = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 33u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ThemeFont = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 34u, PropertyStorageType.OneByteOfData);

		public static readonly uint ListImpliedByStyle = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 37u, PropertyStorageType.Bool);

		public static readonly uint IsDeadHyperlink = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 39u, PropertyStorageType.Bool);

		public static readonly uint IsReadOnlyRecommended = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 40u, PropertyStorageType.Bool);

		public static readonly uint IsSymbolFontList = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 41u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ClearFormattingFierce = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 42u, PropertyStorageType.Bool);

		public static readonly uint DefaultListIndents = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 43u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint BaseRevisionContext = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 44u, PropertyStorageType.ContextId);

		public static readonly uint IsWord11CompatMode = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 45u, PropertyStorageType.Bool);

		public static readonly uint WordDomStartAt = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 46u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ImageRenderType = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 47u, PropertyStorageType.FourBytesOfData);

		public static readonly uint LanguageHint = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 48u, PropertyStorageType.OneByteOfData);

		public static readonly uint DocumentVersion14 = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 49u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint QuerySignatureWithVersion = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 50u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ParaIndentFirstLine = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 51u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaTabCountInTheBeginning = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 52u, PropertyStorageType.FourBytesOfData);

		public static readonly uint DefaultTabStop = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 53u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaCustomTabStops = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 54u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ImageType = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 55u, PropertyStorageType.OneByteOfData);

		public static readonly uint IsTracked = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 56u, PropertyStorageType.Bool);

		public static readonly uint ParaIndentRight = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 57u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaSpacingBefore = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 58u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaSpacingAfter = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 59u, PropertyStorageType.FourBytesOfData);

		public static readonly uint LineSpacingValue = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 60u, PropertyStorageType.FourBytesOfData);

		public static readonly uint RenderedImageName = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 61u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint AnchoredObjectNodes = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 64u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint ParaSpacingBeforeLines = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 65u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaSpacingAfterLines = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 66u, PropertyStorageType.FourBytesOfData);

		public static readonly uint MarginLeft = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 67u, PropertyStorageType.FourBytesOfData);

		public static readonly uint MarginRight = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 68u, PropertyStorageType.FourBytesOfData);

		public static readonly uint MarginTop = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 69u, PropertyStorageType.FourBytesOfData);

		public static readonly uint MarginBottom = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 70u, PropertyStorageType.FourBytesOfData);

		public static readonly uint Gutter = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 71u, PropertyStorageType.FourBytesOfData);

		public static readonly uint IsGutterOnRight = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 72u, PropertyStorageType.Bool);

		public static readonly uint PageWidth = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 73u, PropertyStorageType.FourBytesOfData);

		public static readonly uint PageHeight = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 74u, PropertyStorageType.FourBytesOfData);

		public static readonly uint LandscapeOrientation = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 75u, PropertyStorageType.Bool);

		public static readonly uint NewlyTypedRuns = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 76u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint PictureRelId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 77u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint PictureGraphicProperties = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 78u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint PictureUpdatedGraphicProperties = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 79u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint PictureEffectExtents = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 80u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint FieldNestedLevel = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 81u, PropertyStorageType.FourBytesOfData);

		public static readonly uint DoNotRenderChildren = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 83u, PropertyStorageType.Bool);

		public static readonly uint ApproximateHeight = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 84u, PropertyStorageType.FourBytesOfData);

		public static readonly uint IsCoauthorable = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 86u, PropertyStorageType.Bool);

		public static readonly uint ImageAnchorId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 87u, PropertyStorageType.FourBytesOfData);

		public static readonly uint SessionId14 = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 88u, PropertyStorageType.ContextId);

		public static readonly uint CoauthorUserName = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 89u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint CoauthorSIP = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 90u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint CoauthorEmail = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 91u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint CoauthorName = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 92u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint CoauthorID = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 93u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint StickyLockId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 94u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ConflictResolutionChoicesServer = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 95u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint IsCoauthoringAtJoin = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 96u, PropertyStorageType.Bool);

		public static readonly uint CoauthTransitionID = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 97u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ConflictResolutionChoicesClient = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 98u, PropertyStorageType.ArrayOfObjectIds);

		public static readonly uint ConflictDocumentVersion = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 99u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint Rsids = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 100u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ImageHash = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 101u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint DefaultPartitionKnowledge = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 102u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint LastParaId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 103u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaEndInField = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 104u, PropertyStorageType.Bool);

		public static readonly uint ParaIds = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 105u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsSynthesizedRun = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 106u, PropertyStorageType.Bool);

		public static readonly uint SqmPersistentDocHash = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 107u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint SqmPersistentDocId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 108u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsStrict = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 109u, PropertyStorageType.Bool);

		public static readonly uint IsFormattingTracked = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 110u, PropertyStorageType.Bool);

		public static readonly uint BuildVersion = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 111u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint ParaStartInField = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 112u, PropertyStorageType.Bool);

		public static readonly uint SessionId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 113u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsNewEop = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 114u, PropertyStorageType.Bool);

		public static readonly uint ParaIndentLeftChars = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 115u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaIndentRightChars = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 116u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ParaIndentFirstLineChars = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 117u, PropertyStorageType.FourBytesOfData);

		public static readonly uint IsResilientEop = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 118u, PropertyStorageType.Bool);

		public static readonly uint SkippedRunIds = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 119u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint EditedImageUrl = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 120u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint PictureStyleId = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 121u, PropertyStorageType.FourBytesOfData);

		public static readonly uint ForceObjectInSyncDiff = PropertyId.Define(PropertySpaceId.WordCompanionPersisted, 122u, PropertyStorageType.Bool);

		public static readonly uint RunsFromMerge = PropertyId.Define(PropertySpaceId.WordCompanion, 17u, PropertyStorageType.FourBytesOfLengthFollowedByData);

		public static readonly uint IsMarkedAsFinal = PropertyId.Define(PropertySpaceId.WordCompanion, 18u, PropertyStorageType.Bool);

		public static readonly uint IsSigned = PropertyId.Define(PropertySpaceId.WordCompanion, 19u, PropertyStorageType.Bool);
	}

	private static readonly Dictionary<uint, string> PropertyNameMappings;

	static OneNoteProperties()
	{
		PropertyNameMappings = new Dictionary<uint, string>();
		Type[] nestedTypes = typeof(OneNoteProperties).GetNestedTypes(BindingFlags.DeclaredOnly | BindingFlags.Public);
		foreach (Type type in nestedTypes)
		{
			if (type.IsClass)
			{
				FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in fields)
				{
					PropertyNameMappings[(uint)fieldInfo.GetValue(null)] = fieldInfo.Name;
				}
			}
		}
	}

	public static string GetPropertyName(uint propertyId)
	{
		if (PropertyNameMappings.TryGetValue(propertyId, out var value))
		{
			return value;
		}
		return "Unknown";
	}
}
