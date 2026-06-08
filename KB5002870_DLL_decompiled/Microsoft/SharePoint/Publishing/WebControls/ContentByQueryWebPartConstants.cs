using System;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class ContentByQueryWebPartConstants
{
	public const string BeginsNewColumnXmlAttributeName = "__begincolumn";

	public const string BeginsNewGroupXmlAttributeName = "__begingroup";

	public const string ItemTemplateXmlAttributeName = "Style";

	public const string HeaderTemplateXmlAttributeName = "GroupStyle";

	public const string SiteNameXmlAttributeName = "__sitename";

	public const string SiteNameDataColumnName = "ProjectProperty.Title";

	public const string SitePropertyDataColumnNamePrefix = "ProjectProperty.";

	public const string FileRefDataColumnName = "FileRef";

	public const string ItemUrlXmlAttributeName = "LinkUrl";

	public const string ModifiedDataColumnName = "Modified";

	public const string PubDateXmlAttributeName = "PubDate";

	public const string SiteIdAttributeName = "SiteId";

	public const string WebUrlAttributeName = "WebUrl";

	public const string PageIdAttributeName = "PageId";

	public const string WebPartIdAttributeName = "WebPartId";

	public const string FeedPageUrlIdAttributeName = "FeedPageUrl";

	public const string FeedTitleIdAttributeName = "FeedTitle";

	public const string FeedEnabledIdAttributeName = "FeedEnabled";

	public const string FeedDescriptionIdAttributeName = "FeedDescription";

	public const string PageUrlIdAttributeName = "PageUrl";

	public const string SiteUrlIdAttributeName = "SiteUrl";

	public const string OnClickForWebRenderingColumnName = "OnClickForWebRendering";

	public const string FileExtensionXmlAttributeName = "FileExtension";

	public const string FileSizeXmlAttributeName = "FileSize";

	public const string PageUrlAttributeName = "CBQPageUrl";

	public const string QueryStringForFiltersAttributeName = "CBQPageUrlQueryStringForFilters";

	public const string RollupImageUrlXmlAttributeName = "ImageUrl";

	public const string RollupImageAltXmlAttributeName = "ImageUrlAltText";

	public const string RollupImageDataColumnName = "PublishingRollupImage";

	public const string DocumentIconImageUrlXmlAttributeName = "DocumentIconImageUrl";

	public const string DescriptionXmlAttributeName = "Description";

	public const string DescriptionDataColumnName = "Comments";

	public const string BlankTitle = "BlankTitle";

	public const string BlankGroup = "BlankGroup";

	public const string DataColumnTypes = "DataColumnTypes";

	public const string GroupField = "Group";

	public const string GroupFieldType = "GroupType";

	public const string ColumnWidth = "cbq_columnwidth";

	public const string IsGrouping = "cbq_isgrouping";

	public const string IsEditMode = "cbq_iseditmode";

	public const string ViewEmptyText = "cbq_viewemptytext";

	public const string ErrorText = "cbq_errortext";

	public const string ClientId = "ClientId";

	public const string Source = "Source";

	public const string RootSiteRef = "RootSiteRef";

	public const string UseCopyUtil = "UseCopyUtil";

	public const string ItemsHaveStreams = "ItemsHaveStreams";

	public const string TextType = "Text";

	public const string ContentType = "ContentType";

	public const string ContentTypeId = "ContentTypeId";

	public const string HiddenSlotsTitle = "HiddenSlots";

	public const string HiddenSlotID = "ID";

	public const string HiddenSlotWebID = "WebId";

	public const string HiddenSlotListID = "ListId";

	public const string FieldTypeImage = "Image";

	internal const int DefaultLimitNumberOfItems = 15;

	internal const int FilterAudiencesLimitIncreaseFactor = 5;

	internal static string titleColumnId;

	internal static string idColumnId;

	internal static string authorColumnId;

	internal static string editorColumnId;

	internal static string createdColumnId;

	internal static string fsobjTypeColumnId;

	internal static string fileRefColumnId;

	internal static string permMaskColumnId;

	internal static string progIdColumnId;

	internal static string modifiedColumnId;

	internal static string previewColumnId;

	internal static string fileSizeColumnId;

	internal static string fileTypeColumnId;

	internal static string rollupImageColumnId;

	internal static string levelColumnId;

	internal static string descriptionColumnId;

	internal static string titleColumnName;

	internal static string idColumnName;

	internal static string authorColumnName;

	internal static string editorColumnName;

	internal static string createdColumnName;

	internal static string fsobjTypeColumnName;

	internal static string fileRefColumnName;

	internal static string permMaskColumnName;

	internal static string progIdColumnName;

	internal static string modifiedColumnName;

	internal static string previewColumnName;

	internal static string fileSizeColumnName;

	internal static string fileTypeColumnName;

	internal static string rollupImageColumnName;

	internal static string levelColumnName;

	internal static string descriptionColumnName;

	internal static Guid catchAllId;

	internal static string containsAllKeyString;

	internal static string includeChildrenKeyString;

	internal static Regex pageFieldValueRegex;

	private ContentByQueryWebPartConstants()
	{
	}

	static ContentByQueryWebPartConstants()
	{
		Guid title = SPBuiltInFieldId.Title;
		titleColumnId = title.ToString("B");
		Guid iD = SPBuiltInFieldId.ID;
		idColumnId = iD.ToString("B");
		Guid author = SPBuiltInFieldId.Author;
		authorColumnId = author.ToString("B");
		Guid editor = SPBuiltInFieldId.Editor;
		editorColumnId = editor.ToString("B");
		Guid created = SPBuiltInFieldId.Created;
		createdColumnId = created.ToString("B");
		Guid fSObjType = SPBuiltInFieldId.FSObjType;
		fsobjTypeColumnId = fSObjType.ToString("B");
		Guid fileRef = SPBuiltInFieldId.FileRef;
		fileRefColumnId = fileRef.ToString("B");
		Guid permMask = SPBuiltInFieldId.PermMask;
		permMaskColumnId = permMask.ToString("B");
		Guid progId = SPBuiltInFieldId.ProgId;
		progIdColumnId = progId.ToString("B");
		Guid modified = SPBuiltInFieldId.Modified;
		modifiedColumnId = modified.ToString("B");
		Guid previewOnForm = SPBuiltInFieldId.PreviewOnForm;
		previewColumnId = previewOnForm.ToString("B");
		Guid file_x0020_Size = SPBuiltInFieldId.File_x0020_Size;
		fileSizeColumnId = file_x0020_Size.ToString("B");
		Guid file_x0020_Type = SPBuiltInFieldId.File_x0020_Type;
		fileTypeColumnId = file_x0020_Type.ToString("B");
		rollupImageColumnId = FieldId.RollupImage.ToString("B");
		Guid level = SPBuiltInFieldId._Level;
		levelColumnId = level.ToString("B");
		descriptionColumnId = FieldId.Description.ToString("B");
		titleColumnName = "Title";
		idColumnName = "ID";
		authorColumnName = "Author";
		editorColumnName = "Editor";
		createdColumnName = "Created";
		fsobjTypeColumnName = "FSObjType";
		fileRefColumnName = "FileRef";
		permMaskColumnName = "PermMask";
		progIdColumnName = "ProgId";
		modifiedColumnName = "Modified";
		previewColumnName = "PreviewOnForm";
		fileSizeColumnName = "File_x0020_Size";
		fileTypeColumnName = "File_x0020_Type";
		rollupImageColumnName = "PublishingRollupImage";
		levelColumnName = "_Level";
		descriptionColumnName = "Comments";
		catchAllId = new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}");
		containsAllKeyString = "[containsall]";
		includeChildrenKeyString = "[includechildren]";
		pageFieldValueRegex = new Regex("^\\[[\\s]*PageFieldValue[\\s]*:(?<FieldGroupName>.+)\\]$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
