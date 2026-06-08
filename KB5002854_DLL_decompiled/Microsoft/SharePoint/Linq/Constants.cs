namespace Microsoft.SharePoint.Linq;

internal static class Constants
{
	public const string REQUEST_FROM_ASTORIA = "Microsoft.SharePoint.Linq.DataService";

	public const string ENDPOINT_PATH_AND_QUERY = "Microsoft.SharePoint.Linq.DataService.OriginalPathAndQuery";

	public const string LOOKUP_DELIMITER = ";#";

	public const string CONTENT_TYPE_ID_FIELD = "ContentTypeId";

	public const string CONTENT_TYPE_FIELD = "ContentType";

	public const string UNIQUE_ID_FIELD = "UniqueId";

	public const string FILE_DIR_REF_FIELD = "FileDirRef";

	public const string ID_FIELD = "ID";

	public const string VERSION_FIELD = "owshiddenversion";

	public const string TITLE_FIELD = "Title";

	public const string MODIFIED_FIELD = "Modified";

	public const string FILE_SIZE_FIELD = "File_x0020_Size";

	public const string SUBJECT_FIELD = "Subject";

	public const string CATEGORY_FIELD = "_Category";

	public const string STATUS_FIELD = "_Status";

	public const string CHECKOUT_USER_FIELD = "CheckoutUser";

	public const string VIRUS_STATUS_FIELD = "VirusStatus";

	public const string IS_CURRENT_VERSION_FIELD = "_IsCurrentVersion";

	public const string MODERATION_STATUS_FIELD = "_ModerationStatus";

	public const string ITEM_CONTENT_TYPE = "Item";

	public const string SYSTEM_CONTENT_TYPE_ID = "0x";

	public const string FOLDER_CONTENT_TYPE_ID = "0x0120";

	public const string ITEM_CONTENT_TYPE_ID = "0x01";

	public const string DOCUMENT_CONTENT_TYPE_ID = "0x0101";

	public const string NONE_ENUM_NAME = "None";

	public const string INVALID_ENUM_NAME = "Invalid";

	public const string ASTORIA_BASE_ENTITY_NAME = "Item";

	public const string ASTORIA_BASE_CHOICE_NAME = "Value";

	public const string ASTORIA_ATTACHMENTS_RESOURCE_SET_NAME = "Attachments";

	public const string ASTORIA_ATTACHMENTS_TOKEN = "65D086F8-7D5C-404A-A6CF-12D869A59AF1";

	public const string ASTORIA_CONVERT_LIST_TITLE_SERVICE_OPERATION_NAME = "ConvertListTitleToEntitySetName";

	public const string ASTORIA_DATA_CONTEXT_NAME = "DataContext";

	public const string ASTORIA_NAMESPACE = "Microsoft.SharePoint.DataService";

	public const int SAVE_CONFLICT_ERROR_CODE = -2130575305;

	public const int ITEM_DOES_NOT_EXIST_ERROR_CODE = -2130575338;

	public const int MAX_CAML_ORS = 100;

	public const int MAX_ROW_LIMIT = int.MaxValue;

	public const int MAX_IDENTIFIER_LENGTH = 128;

	public const int ASTORIA_MAX_BATCH_COUNT = 1000;

	public const int ASTORIA_MAX_CHANGE_SET_COUNT = 100;

	public const int ASTORIA_MAX_EXPAND_COUNT = 7;

	public const int ASTORIA_MAX_EXPAND_DEPTH = 7;

	public const int ASTORIA_MAX_OBJECT_COUNT_ON_INSERT = 100;

	public const int ASTORIA_ENTITY_SET_PAGE_SIZE = 1000;

	public const int ASTORIA_STREAM_BUFFER_SIZE = 65536;

	public static readonly string[] ENUM_DELIMITER = new string[1] { ", " };

	public static readonly string[] CHOICE_DELIMITER = new string[1] { ";#" };
}
