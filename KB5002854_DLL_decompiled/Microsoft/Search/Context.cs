using Microsoft.Office.Server.Search;

namespace Microsoft.Search;

internal class Context
{
	internal class HRESULT
	{
		internal class UINT
		{
			internal const uint E_FAIL = 2147500037u;

			internal const uint E_UNEXPECTED = 2147549183u;

			internal const uint E_ACCESSDENIED = 2147942405u;

			internal const uint ERROR_FILE_NOT_FOUND = 2147942402u;

			internal const uint ERROR_SEM_TIMEOUT = 2147942521u;

			internal const uint ERROR_SERVICE_DISABLED = 2147943458u;

			internal const uint E_HANDLE = 2147942406u;

			internal const uint IDS_MON_DEFAULT_ERROR = 264495u;

			internal const uint IDS_MON_ILLEGAL_PASSTHROUGH = 264496u;

			internal const uint IDS_MON_PARSE_ERR_1_PARAM = 264497u;

			internal const uint IDS_MON_PARSE_ERR_2_PARAM = 264498u;

			internal const uint IDS_MON_SEMI_COLON = 264499u;

			internal const uint IDS_MON_ORDINAL_OUT_OF_RANGE = 264500u;

			internal const uint IDS_MON_VIEW_NOT_DEFINED = 264501u;

			internal const uint IDS_MON_COLUMN_NOT_DEFINED = 264502u;

			internal const uint IDS_MON_BUILTIN_VIEW = 264503u;

			internal const uint IDS_MON_OUT_OF_MEMORY = 264504u;

			internal const uint IDS_MON_SELECT_STAR = 264505u;

			internal const uint IDS_MON_OR_NOT = 264506u;

			internal const uint IDS_MON_CANNOT_CONVERT = 264507u;

			internal const uint IDS_MON_OUT_OF_RANGE = 264508u;

			internal const uint IDS_MON_RELATIVE_INTERVAL = 264509u;

			internal const uint IDS_MON_NOT_COLUMN_OF_VIEW = 264510u;

			internal const uint IDS_MON_BUILTIN_PROPERTY = 264511u;

			internal const uint IDS_MON_WEIGHT_OUT_OF_RANGE = 264512u;

			internal const uint IDS_MON_MATCH_STRING = 264513u;

			internal const uint IDS_MON_PROPERTY_NAME_IN_VIEW = 264514u;

			internal const uint IDS_MON_VIEW_ALREADY_DEFINED = 264515u;

			internal const uint IDS_MON_INVALID_CATALOG = 264516u;

			internal const uint IDS_MON_INVALIDSELECT_COALESCE = 264517u;

			internal const uint IDS_MON_CANNOT_CAST = 264518u;

			internal const uint IDS_MON_DATE_OUT_OF_RANGE = 264519u;

			internal const uint srchTP_E_SQLDOWN = 2164391972u;

			internal const uint srchE_SQL_GENERIC_ERROR = 2148735236u;

			internal const uint srchE_HRESULT_ALL_ACCESS_PREVENT = 2164392049u;

			internal const uint srchTYPE_E_ELEMENTNOTFOUND = 2147647531u;

			internal const uint GTHR_E_OUTOFMEMORY = 2147942414u;

			internal const uint srchERROR_REQ_NOT_ACCEP = 2147942471u;

			internal const uint srchERROR_BAD_EXE_FORMAT = 2147942593u;

			internal const uint srchERROR_NO_UNICODE_TRANSLATION = 2147943513u;

			internal const uint srchERROR_LOGON_FAILURE = 2147943726u;

			internal const uint srchRPC_S_SERVER_TOO_BUSY = 2147944123u;

			internal const uint srchDB_E_ERRORSOCCURRED = 2147749409u;

			internal const uint QUERY_E_FAILED = 2147751424u;

			internal const uint QUERY_E_INVALIDQUERY = 2147751425u;

			internal const uint QUERY_E_INVALIDRESTRICTION = 2147751426u;

			internal const uint QUERY_E_INVALIDSORT = 2147751427u;

			internal const uint QUERY_E_INVALIDCATEGORIZE = 2147751428u;

			internal const uint QUERY_E_ALLNOISE = 2147751429u;

			internal const uint QUERY_E_TOOCOMPLEX = 2147751430u;

			internal const uint QUERY_E_TIMEDOUT = 2147751431u;

			internal const uint QUERY_E_DUPLICATE_OUTPUT_COLUMN = 2147751432u;

			internal const uint QUERY_E_INVALID_OUTPUT_COLUMN = 2147751433u;

			internal const uint QUERY_E_INVALID_DIRECTORY = 2147751434u;

			internal const uint QUERY_E_DIR_ON_REMOVABLE_DRIVE = 2147751435u;

			internal const uint QUERY_S_NO_QUERY = 2147751436u;

			internal const uint QUERY_E_ALLNOISE_AND_NO_RELDOC = 2147751437u;

			internal const uint QUERY_E_NO_RELDOC = 2147751438u;

			internal const uint QUERY_E_ALLNOISE_AND_NO_RELPROP = 2147751439u;

			internal const uint QUERY_E_NO_RELPROP = 2147751440u;

			internal const uint QUERY_E_REPEATED_RELDOC = 2147751441u;

			internal const uint QUERY_E_RELDOC_SYNTAX_NOT_SUPPORTED = 2147751442u;

			internal const uint QUERY_E_INVALID_DOCUMENT_IDENTIFIER = 2147751443u;

			internal const uint QUERY_E_INCORRECT_VERSION = 2147751444u;

			internal const uint QUERY_E_INVALIDSCOPE_COALESCE = 2147751445u;

			internal const uint QUERY_E_INVALIDSORT_COALESCE = 2147751446u;

			internal const uint QUERY_E_INVALIDCOALESCE = 2147751447u;

			internal const uint QUERY_E_UPGRADEINPROGRESS = 2147751448u;

			internal const uint QUERY_E_ALLEXCLUDEDTERMS = 2147751449u;

			internal const uint QUERY_E_QP_SWITCH_STRATEGY = 2147751450u;

			internal const uint QPLIST_E_CANT_OPEN_FILE = 2147751505u;

			internal const uint QPLIST_E_READ_ERROR = 2147751506u;

			internal const uint QPLIST_E_EXPECTING_NAME = 2147751507u;

			internal const uint QPLIST_E_EXPECTING_TYPE = 2147751508u;

			internal const uint QPLIST_E_UNRECOGNIZED_TYPE = 2147751509u;

			internal const uint QPLIST_E_EXPECTING_INTEGER = 2147751510u;

			internal const uint QPLIST_E_EXPECTING_CLOSE_PAREN = 2147751511u;

			internal const uint QPLIST_E_EXPECTING_GUID = 2147751512u;

			internal const uint QPLIST_E_BAD_GUID = 2147751513u;

			internal const uint QPLIST_E_EXPECTING_PROP_SPEC = 2147751514u;

			internal const uint QPLIST_E_CANT_SET_PROPERTY = 2147751515u;

			internal const uint QPLIST_E_DUPLICATE = 2147751516u;

			internal const uint QPLIST_E_VECTORBYREF_USED_ALONE = 2147751517u;

			internal const uint QPLIST_E_BYREF_USED_WITHOUT_PTRTYPE = 2147751518u;

			internal const uint QPARSE_E_UNEXPECTED_NOT = 2147751520u;

			internal const uint QPARSE_E_EXPECTING_INTEGER = 2147751521u;

			internal const uint QPARSE_E_EXPECTING_REAL = 2147751522u;

			internal const uint QPARSE_E_EXPECTING_DATE = 2147751523u;

			internal const uint QPARSE_E_EXPECTING_CURRENCY = 2147751524u;

			internal const uint QPARSE_E_EXPECTING_GUID = 2147751525u;

			internal const uint QPARSE_E_EXPECTING_BRACE = 2147751526u;

			internal const uint QPARSE_E_EXPECTING_PAREN = 2147751527u;

			internal const uint QPARSE_E_EXPECTING_PROPERTY = 2147751528u;

			internal const uint QPARSE_E_NOT_YET_IMPLEMENTED = 2147751529u;

			internal const uint QPARSE_E_EXPECTING_PHRASE = 2147751530u;

			internal const uint QPARSE_E_UNSUPPORTED_PROPERTY_TYPE = 2147751531u;

			internal const uint QPARSE_E_EXPECTING_REGEX = 2147751532u;

			internal const uint QPARSE_E_EXPECTING_REGEX_PROPERTY = 2147751533u;

			internal const uint QPARSE_E_INVALID_LITERAL = 2147751534u;

			internal const uint QPARSE_E_NO_SUCH_PROPERTY = 2147751535u;

			internal const uint QPARSE_E_EXPECTING_EOS = 2147751536u;

			internal const uint QPARSE_E_EXPECTING_COMMA = 2147751537u;

			internal const uint QPARSE_E_UNEXPECTED_EOS = 2147751538u;

			internal const uint QPARSE_E_WEIGHT_OUT_OF_RANGE = 2147751539u;

			internal const uint QPARSE_E_NO_SUCH_SORT_PROPERTY = 2147751540u;

			internal const uint QPARSE_E_INVALID_SORT_ORDER = 2147751541u;

			internal const uint QUTIL_E_CANT_CONVERT_VROOT = 2147751542u;

			internal const uint QPARSE_E_INVALID_GROUPING = 2147751543u;

			internal const uint QUTIL_E_INVALID_CODEPAGE = 3221493368u;

			internal const uint QPLIST_S_DUPLICATE = 267897u;

			internal const uint QPARSE_E_INVALID_QUERY = 2147751546u;

			internal const uint QPARSE_E_INVALID_RANKMETHOD = 2147751547u;

			internal const uint QPARSE_E_COERCE_OUT_OF_RANGE = 2147751548u;

			internal const uint QPARSE_E_NON_ASSOCIATIVE = 2147751549u;

			internal const uint QPARSE_E_THRESHOLD_OUT_OF_RANGE = 2147751550u;

			internal const uint QPARSE_E_WEIGHT_AFFECT_OUT_OF_RANGE = 2147751551u;

			internal const uint FDAEMON_W_WORDLISTFULL = 267904u;

			internal const uint FDAEMON_E_LOWRESOURCE = 2147751553u;

			internal const uint FDAEMON_E_FATALERROR = 2147751554u;

			internal const uint FDAEMON_E_PARTITIONDELETED = 2147751555u;

			internal const uint FDAEMON_E_CHANGEUPDATEFAILED = 2147751556u;

			internal const uint FDAEMON_W_EMPTYWORDLIST = 267909u;

			internal const uint FDAEMON_E_WORDLISTCOMMITFAILED = 2147751558u;

			internal const uint FDAEMON_E_NOWORDLIST = 2147751559u;

			internal const uint FDAEMON_E_TOOMANYFILTEREDBLOCKS = 2147751560u;

			internal const uint SEARCH_S_NOMOREHITS = 267936u;

			internal const uint SEARCH_E_NOMONIKER = 2147751585u;

			internal const uint SEARCH_E_NOREGION = 2147751586u;

			internal const uint FILTER_E_TOO_BIG = 2147751728u;

			internal const uint FILTER_S_PARTIAL_CONTENTSCAN_IMMEDIATE = 268081u;

			internal const uint FILTER_S_FULL_CONTENTSCAN_IMMEDIATE = 268082u;

			internal const uint FILTER_S_CONTENTSCAN_DELAYED = 268083u;

			internal const uint FILTER_E_CONTENTINDEXCORRUPT = 3221493556u;

			internal const uint FILTER_S_DISK_FULL = 268085u;

			internal const uint FILTER_E_ALREADY_OPEN = 2147751734u;

			internal const uint FILTER_E_UNREACHABLE = 2147751735u;

			internal const uint FILTER_E_IN_USE = 2147751736u;

			internal const uint FILTER_E_NOT_OPEN = 2147751737u;

			internal const uint FILTER_S_NO_PROPSETS = 268090u;

			internal const uint FILTER_E_NO_SUCH_PROPERTY = 2147751739u;

			internal const uint FILTER_S_NO_SECURITY_DESCRIPTOR = 268092u;

			internal const uint FILTER_E_OFFLINE = 2147751741u;

			internal const uint FILTER_E_PARTIALLY_FILTERED = 2147751742u;

			internal const uint WBREAK_E_END_OF_TEXT = 2147751808u;

			internal const uint LANGUAGE_S_LARGE_WORD = 268161u;

			internal const uint WBREAK_E_QUERY_ONLY = 2147751810u;

			internal const uint WBREAK_E_BUFFER_TOO_SMALL = 2147751811u;

			internal const uint LANGUAGE_E_DATABASE_NOT_FOUND = 2147751812u;

			internal const uint WBREAK_E_INIT_FAILED = 2147751813u;

			internal const uint PSINK_E_QUERY_ONLY = 2147751824u;

			internal const uint PSINK_E_INDEX_ONLY = 2147751825u;

			internal const uint PSINK_E_LARGE_ATTACHMENT = 2147751826u;

			internal const uint PSINK_S_LARGE_WORD = 268179u;

			internal const uint CI_CORRUPT_DATABASE = 3221493760u;

			internal const uint CI_CORRUPT_CATALOG = 3221493761u;

			internal const uint CI_INVALID_PARTITION = 3221493762u;

			internal const uint CI_INVALID_PRIORITY = 3221493763u;

			internal const uint CI_NO_STARTING_KEY = 3221493764u;

			internal const uint CI_OUT_OF_INDEX_IDS = 3221493765u;

			internal const uint CI_NO_CATALOG = 3221493766u;

			internal const uint CI_CORRUPT_FILTER_BUFFER = 3221493767u;

			internal const uint CI_INVALID_INDEX = 3221493768u;

			internal const uint CI_PROPSTORE_INCONSISTENCY = 3221493769u;

			internal const uint CI_E_ALREADY_INITIALIZED = 2147751946u;

			internal const uint CI_E_NOT_INITIALIZED = 2147751947u;

			internal const uint CI_E_BUFFERTOOSMALL = 2147751948u;

			internal const uint CI_E_PROPERTY_NOT_CACHED = 2147751949u;

			internal const uint CI_S_WORKID_DELETED = 268302u;

			internal const uint CI_E_INVALID_STATE = 2147751951u;

			internal const uint CI_E_FILTERING_DISABLED = 2147751952u;

			internal const uint CI_E_DISK_FULL = 2147751953u;

			internal const uint CI_E_SHUTDOWN = 2147751954u;

			internal const uint CI_E_WORKID_NOTVALID = 2147751955u;

			internal const uint CI_S_END_OF_ENUMERATION = 268308u;

			internal const uint CI_E_NOT_FOUND = 2147751957u;

			internal const uint CI_E_USE_DEFAULT_PID = 2147751958u;

			internal const uint CI_E_DUPLICATE_NOTIFICATION = 2147751959u;

			internal const uint CI_E_UPDATES_DISABLED = 2147751960u;

			internal const uint CI_E_INVALID_FLAGS_COMBINATION = 2147751961u;

			internal const uint CI_E_OUTOFSEQ_INCREMENT_DATA = 2147751962u;

			internal const uint CI_E_SHARING_VIOLATION = 2147751963u;

			internal const uint CI_E_LOGON_FAILURE = 2147751964u;

			internal const uint CI_E_NO_CATALOG = 2147751965u;

			internal const uint CI_E_STRANGE_PAGEORSECTOR_SIZE = 2147751966u;

			internal const uint CI_E_TIMEOUT = 2147751967u;

			internal const uint CI_E_NOT_RUNNING = 2147751968u;

			internal const uint CI_INCORRECT_VERSION = 3221493793u;

			internal const uint CI_E_ENUMERATION_STARTED = 3221493794u;

			internal const uint CI_E_PROPERTY_TOOLARGE = 3221493795u;

			internal const uint CI_E_CLIENT_FILTER_ABORT = 3221493796u;

			internal const uint CI_S_NO_DOCSTORE = 268325u;

			internal const uint CI_S_CAT_STOPPED = 268326u;

			internal const uint CI_E_CARDINALITY_MISMATCH = 2147751975u;

			internal const uint CI_E_CONFIG_DISK_FULL = 2147751976u;

			internal const uint CI_E_DISTRIBUTED_GROUPBY_UNSUPPORTED = 2147751977u;

			internal const uint CI_E_NO_AUXMETADATA = 2147751978u;

			internal const uint CI_S_CLIENT_REQUESTED_ABORT = 268331u;

			internal const uint CI_S_RETRY_DOCUMENT = 268332u;

			internal const uint CI_E_CORRUPT_FWIDX = 3221493805u;

			internal const uint CI_E_DIACRITIC_SETTINGS_DIFFER = 3221493806u;

			internal const uint CI_E_INVALID_THESAURUS_FILE = 3221493807u;

			internal const uint CI_E_THESAURUS_FILE_BOM_MISSING = 3221493808u;

			internal const uint CI_S_NEW_AUXMETADATA = 268337u;

			internal const uint CI_E_INVALID_RANKING_MODEL_XML = 3221493810u;

			internal const uint CI_E_NO_DEFAULT_RANKING_MODEL = 3221493811u;

			internal const uint CI_E_MORE_THAN_ONE_DEFAULT_RANKING_MODEL = 3221493812u;

			internal const uint CI_E_NONUNIQUE_RANKING_MODEL_ID = 3221493813u;

			internal const uint CI_E_WORD_IGNORED = 2147751990u;

			internal const uint CI_E_RANKING_MODEL_DOES_NOT_EXIST = 3221493815u;

			internal const uint FILTER_E_END_OF_CHUNKS = 2147751680u;

			internal const uint FILTER_E_NO_MORE_TEXT = 2147751681u;

			internal const uint FILTER_E_NO_MORE_VALUES = 2147751682u;

			internal const uint FILTER_E_ACCESS = 2147751683u;

			internal const uint FILTER_W_MONIKER_CLIPPED = 268036u;

			internal const uint FILTER_E_NO_TEXT = 2147751685u;

			internal const uint FILTER_E_NO_VALUES = 2147751686u;

			internal const uint FILTER_E_EMBEDDING_UNAVAILABLE = 2147751687u;

			internal const uint FILTER_E_LINK_UNAVAILABLE = 2147751688u;

			internal const uint FILTER_S_LAST_TEXT = 268041u;

			internal const uint FILTER_S_LAST_VALUES = 268042u;

			internal const uint FILTER_E_PASSWORD = 2147751691u;

			internal const uint FILTER_E_UNKNOWNFORMAT = 2147751692u;

			internal const uint FILTER_E_FLUSH_BUFFER = 2147751693u;

			internal const uint XML_E_NODEFAULTNS = 2147754496u;

			internal const uint XML_E_BADSXQL = 2147754497u;

			internal const uint XML_E_NOMORESXQLNAME = 2147754498u;

			internal const uint XML_E_BADCONFIG = 2147754499u;

			internal const uint XML_E_NONUNICODECONFIG = 2147754500u;

			internal const uint MSS_E_INVALIDAPPNAME = 2147754240u;

			internal const uint MSS_E_APPNOTFOUND = 2147754241u;

			internal const uint MSS_E_APPALREADYEXISTS = 2147754242u;

			internal const uint MSS_E_CATALOGNOTFOUND = 2147754243u;

			internal const uint MSS_E_CATALOGSTOPPING = 2147754244u;

			internal const uint NET_E_GENERAL = 2147746560u;

			internal const uint NET_E_DISCONNECTED = 2147746563u;

			internal const uint NET_E_INVALIDPARAMS = 2147746568u;

			internal const uint NET_E_OPERATIONINPROGRESS = 2147746569u;

			internal const uint SEC_E_INVALIDCONTEXT = 2147750915u;

			internal const uint SEC_E_INITFAILED = 2147750913u;

			internal const uint SEC_E_NOTINITIALIZED = 2147750914u;

			internal const uint SEC_E_ACCESSDENIED = 2147751167u;

			internal const uint DS_E_NOMOREDATA = 2147746816u;

			internal const uint DS_E_INVALIDDATASOURCE = 2147746817u;

			internal const uint DS_E_DATASOURCENOTAVAILABLE = 2147746818u;

			internal const uint DS_E_QUERYCANCELED = 2147746819u;

			internal const uint DS_E_UNKNOWNREQUEST = 2147746820u;

			internal const uint DS_E_BADREQUEST = 2147746821u;

			internal const uint DS_E_SERVERCAPACITY = 2147746822u;

			internal const uint DS_E_BADSEQUENCE = 2147746823u;

			internal const uint DS_E_MESSAGETOOLONG = 2147746824u;

			internal const uint DS_E_SERVERERROR = 2147746825u;

			internal const uint DS_E_CONFIGBAD = 2147746826u;

			internal const uint DS_E_CANNOTBACKUP = 2147746827u;

			internal const uint DS_E_DATANOTPRESENT = 2147746832u;

			internal const uint DS_E_SETSTATUSINPROGRESS = 2147746833u;

			internal const uint DS_E_DUPLICATEID = 2147746834u;

			internal const uint DS_E_TOOMANYDATASOURCES = 2147746835u;

			internal const uint DS_E_REGISTRY = 2147746836u;

			internal const uint DS_E_DATASOURCENOTDISABLED = 2147746837u;

			internal const uint DS_E_INVALIDTAGDB = 2147746838u;

			internal const uint DS_E_INVALIDCATALOGNAME = 2147746839u;

			internal const uint DS_E_CONFIGNOTRIGHTTYPE = 2147746840u;

			internal const uint DS_E_PROTOCOLVERSION = 2147746841u;

			internal const uint DS_E_ALREADYENABLED = 2147746842u;

			internal const uint DS_E_UNKNOWNPARAM = 2147746846u;

			internal const uint DS_E_BUFFERTOOSMALL = 2147746847u;

			internal const uint DS_E_PARAMOUTOFRANGE = 2147746848u;

			internal const uint DS_E_ALREADYDISABLED = 2147746849u;

			internal const uint DS_E_QUERYHUNG = 2147746850u;

			internal const uint DS_E_BADRESULT = 2147746851u;

			internal const uint DS_E_CANNOTWRITEREGISTRY = 2147746852u;

			internal const uint DS_E_SEARCHCATNAMECOLLISION = 2147746854u;

			internal const uint DS_E_PROPVERSIONMISMATCH = 2147746855u;

			internal const uint COLL_E_BADSEQUENCE = 2147747073u;

			internal const uint COLL_E_NOMOREDATA = 2147747074u;

			internal const uint COLL_E_INCOMPATIBLECOLUMNS = 2147747075u;

			internal const uint COLL_E_BUFFERTOOSMALL = 2147747076u;

			internal const uint COLL_E_BADRESULT = 2147747078u;

			internal const uint COLL_E_NOSORTCOLUMN = 2147747079u;

			internal const uint COLL_E_DUPLICATEDBID = 2147747080u;

			internal const uint COLL_E_TOOMANYMERGECOLUMNS = 2147747081u;

			internal const uint COLL_E_NODEFAULTCATALOG = 2147747082u;

			internal const uint COLL_E_MAXCONNEXCEEDED = 2147747083u;

			internal const uint CM_E_TOOMANYDATASERVERS = 2147747329u;

			internal const uint CM_E_TOOMANYDATASOURCES = 2147747330u;

			internal const uint CM_E_NOQUERYCONNECTIONS = 2147747331u;

			internal const uint CM_E_DATASOURCENOTAVAILABLE = 2147747332u;

			internal const uint CM_E_CONNECTIONTIMEOUT = 2147747333u;

			internal const uint CM_E_SERVERNOTFOUND = 2147747334u;

			internal const uint CM_S_NODATASERVERS = 263687u;

			internal const uint CM_E_REGISTRY = 2147747336u;

			internal const uint CM_E_INVALIDDATASOURCE = 2147747337u;

			internal const uint CM_E_TIMEOUT = 2147747338u;

			internal const uint CM_E_INSUFFICIENTBUFFER = 2147747339u;

			internal const uint QRY_E_QUERYSYNTAX = 2147747585u;

			internal const uint QRY_E_TYPEMISMATCH = 2147747586u;

			internal const uint QRY_E_UNHANDLEDTYPE = 2147747587u;

			internal const uint QRY_S_NOROWSFOUND = 263940u;

			internal const uint QRY_E_TOOMANYCOLUMNS = 2147747589u;

			internal const uint QRY_E_TOOMANYDATABASES = 2147747590u;

			internal const uint QRY_E_STARTHITTOBIG = 2147747591u;

			internal const uint QRY_E_TOOMANYQUERYTERMS = 2147747592u;

			internal const uint QRY_E_NODATASOURCES = 2147747593u;

			internal const uint QRY_E_TIMEOUT = 2147747594u;

			internal const uint QRY_E_COLUMNNOTSORTABLE = 2147747595u;

			internal const uint QRY_E_COLUMNNOTSEARCHABLE = 2147747596u;

			internal const uint QRY_E_INVALIDCOLUMN = 2147747597u;

			internal const uint QRY_E_QUERYCORRUPT = 2147747598u;

			internal const uint QRY_E_PREFIXWILDCARD = 2147747599u;

			internal const uint QRY_E_INFIXWILDCARD = 2147747600u;

			internal const uint QRY_E_WILDCARDPREFIXLENGTH = 2147747601u;

			internal const uint QRY_S_TERMIGNORED = 263954u;

			internal const uint QRY_E_ENGINEFAILED = 2147747603u;

			internal const uint QRY_E_SEARCHTOOBIG = 2147747604u;

			internal const uint QRY_E_NULLQUERY = 2147747605u;

			internal const uint QRY_S_INEXACTRESULTS = 263958u;

			internal const uint QRY_E_NOCOLUMNS = 2147747607u;

			internal const uint QRY_E_INVALIDSCOPES = 2147747608u;

			internal const uint QRY_E_INVALIDCATALOG = 2147747609u;

			internal const uint QRY_E_SCOPECARDINALIDY = 2147747610u;

			internal const uint QRY_E_UNEXPECTED = 2147747611u;

			internal const uint QRY_E_INVALIDPATH = 2147747612u;

			internal const uint QRY_E_LMNOTINITIALIZED = 2147747613u;

			internal const uint QRY_E_INVALIDINTERVAL = 2147747614u;

			internal const uint QRY_E_NOLOGMANAGER = 2147747615u;

			internal const uint SCHEMA_E_LOAD_SPECIAL = 2147748865u;

			internal const uint SCHEMA_E_FILENOTFOUND = 2147748866u;

			internal const uint SCHEMA_E_NESTEDTAG = 2147748867u;

			internal const uint SCHEMA_E_UNEXPECTEDTAG = 2147748868u;

			internal const uint SCHEMA_E_VERSIONMISMATCH = 2147748869u;

			internal const uint SCHEMA_E_CANNOTCREATEFILE = 2147748870u;

			internal const uint SCHEMA_E_CANNOTWRITEFILE = 2147748871u;

			internal const uint SCHEMA_E_EMPTYFILE = 2147748872u;

			internal const uint SCHEMA_E_INVALIDFILETYPE = 2147748873u;

			internal const uint SCHEMA_E_INVALIDDATATYPE = 2147748874u;

			internal const uint SCHEMA_E_CANNOTCREATENOISEWORDFILE = 2147748875u;

			internal const uint SCHEMA_E_ADDSTOPWORDS = 2147748876u;

			internal const uint SCHEMA_E_NAMEEXISTS = 2147748877u;

			internal const uint SCHEMA_E_INVALIDVALUE = 2147748878u;

			internal const uint SCHEMA_E_BADPROPSPEC = 2147748879u;

			internal const uint SCHEMA_E_NOMORECOLUMNS = 2147748880u;

			internal const uint SCHEMA_E_FILECHANGED = 2147748881u;

			internal const uint SCHEMA_E_BADCOLUMNNAME = 2147748882u;

			internal const uint SCHEMA_E_BADPROPPID = 2147748883u;

			internal const uint SCHEMA_E_BADATTRIBUTE = 2147748884u;

			internal const uint SCHEMA_E_BADFILENAME = 2147748885u;

			internal const uint SCHEMA_E_PROPEXISTS = 2147748886u;

			internal const uint SCHEMA_E_DUPLICATENOISE = 2147748887u;

			internal const uint GTHR_E_DUPLICATE_OBJECT = 2147749122u;

			internal const uint GTHR_E_UNABLE_TO_READ_REGISTRY = 2147749123u;

			internal const uint GTHR_E_ERROR_WRITING_REGISTRY = 2147749124u;

			internal const uint GTHR_E_ERROR_INITIALIZING_PERFMON = 2147749125u;

			internal const uint GTHR_E_ERROR_OBJECT_NOT_FOUND = 2147749126u;

			internal const uint GTHR_E_URL_EXCLUDED = 2147749127u;

			internal const uint GTHR_E_URL_EXCLUDED_DEPTH = 2147749128u;

			internal const uint GTHR_E_TENANT_EXCLUDED = 2147749129u;

			internal const uint GTHR_E_CONFIG_DUP_PROJECT = 2147749130u;

			internal const uint GTHR_E_CONFIG_DUP_EXTENSION = 2147749131u;

			internal const uint GTHR_E_START_ADDRESS_EXCLUDED = 2147749132u;

			internal const uint GTHR_E_DUPLICATE_URL = 2147749133u;

			internal const uint GTHR_E_TOO_MANY_PLUGINS = 2147749134u;

			internal const uint GTHR_E_INVALIDFUNCTION = 2147749135u;

			internal const uint GTHR_E_NOFILTERSINK = 2147749136u;

			internal const uint GTHR_E_FILTER_PROCESS_TERMINATED = 2147749137u;

			internal const uint GTHR_E_FILTER_INVALID_MESSAGE = 2147749138u;

			internal const uint GTHR_E_UNSUPPORTED_PROPERTY_TYPE = 2147749139u;

			internal const uint GTHR_E_NAME_TOO_LONG = 2147749140u;

			internal const uint GTHR_E_NO_IDENTITY = 2147749141u;

			internal const uint GTHR_E_FILTER_NOT_FOUND = 2147749142u;

			internal const uint GTHR_E_FILTER_NO_MORE_THREADS = 2147749143u;

			internal const uint GTHR_E_PRT_HNDLR_PROGID_MISSING = 2147749144u;

			internal const uint GTHR_E_FILTER_PROCESS_TERMINATED_QUOTA = 2147749145u;

			internal const uint GTHR_E_UNKNOWN_PROTOCOL = 2147749146u;

			internal const uint GTHR_E_PROJECT_NOT_INITIALIZED = 2147749147u;

			internal const uint GTHR_S_STATUS_CHANGE_IGNORED = 265500u;

			internal const uint GTHR_S_STATUS_END_CRAWL = 265501u;

			internal const uint GTHR_S_STATUS_RESET = 265502u;

			internal const uint GTHR_S_STATUS_THROTTLE = 265503u;

			internal const uint GTHR_S_STATUS_RESUME = 265504u;

			internal const uint GTHR_S_STATUS_PAUSE = 265505u;

			internal const uint GTHR_E_INVALID_PROJECT_NAME = 2147749154u;

			internal const uint GTHR_E_SHUTTING_DOWN = 2147749155u;

			internal const uint GTHR_S_END_STD_CHUNKS = 265508u;

			internal const uint GTHR_E_VALUE_NOT_AVAILABLE = 2147749157u;

			internal const uint GTHR_E_OUT_OF_DOC_ID = 2147749158u;

			internal const uint GTHR_E_NOTIFICATION_START_PAGE = 2147749159u;

			internal const uint GTHR_E_DUP_PROPERTY_MAPPING = 2147749162u;

			internal const uint GTHR_S_NO_CRAWL_SEEDS = 265515u;

			internal const uint GTHR_E_INVALID_ACCOUNT = 2147749164u;

			internal const uint GTHR_E_FILTER_INIT = 2147749166u;

			internal const uint GTHR_E_INVALID_ACCOUNT_SYNTAX = 2147749167u;

			internal const uint GTHR_S_CANNOT_FILTER = 265520u;

			internal const uint GTHR_E_PROXY_NAME = 2147749169u;

			internal const uint GTHR_E_SERVER_UNAVAILABLE = 2147749170u;

			internal const uint GTHR_S_STATUS_STOP = 265523u;

			internal const uint GTHR_E_INVALID_PATH = 2147749172u;

			internal const uint GTHR_E_FILTER_NO_CODEPAGE = 2147749173u;

			internal const uint GTHR_S_STATUS_START = 265526u;

			internal const uint GTHR_E_NO_PRTCLHNLR = 2147749175u;

			internal const uint GTHR_E_IE_OFFLINE = 2147749176u;

			internal const uint GTHR_E_BAD_FILTER_DAEMON = 2147749177u;

			internal const uint GTHR_E_INVALID_MAPPING = 2147749184u;

			internal const uint GTHR_E_USER_AGENT_NOT_SPECIFIED = 2147749185u;

			internal const uint GTHR_E_FROM_NOT_SPECIFIED = 2147749187u;

			internal const uint GTHR_E_INVALID_STREAM_LOGS_COUNT = 2147749188u;

			internal const uint GTHR_E_INVALID_EXTENSION = 2147749189u;

			internal const uint GTHR_E_INVALID_GROW_FACTOR = 2147749190u;

			internal const uint GTHR_E_INVALID_TIME_OUT = 2147749191u;

			internal const uint GTHR_E_INVALID_RETRIES = 2147749192u;

			internal const uint GTHR_E_INVALID_LOG_FILE_NAME = 2147749193u;

			internal const uint GTHR_E_INVALID_HOST_NAME = 2147749200u;

			internal const uint GTHR_E_INVALID_START_PAGE = 2147749201u;

			internal const uint GTHR_E_DUPLICATE_PROJECT = 2147749202u;

			internal const uint GTHR_E_INVALID_DIRECTORY = 2147749203u;

			internal const uint GTHR_E_FILTER_INTERRUPTED = 2147749204u;

			internal const uint GTHR_E_INVALID_PROXY_PORT = 2147749205u;

			internal const uint GTHR_S_CONFIG_HAS_ACCOUNTS = 265558u;

			internal const uint GTHR_E_SECRET_NOT_FOUND = 2147749207u;

			internal const uint GTHR_E_INVALID_PATH_EXPRESSION = 2147749208u;

			internal const uint GTHR_E_INVALID_START_PAGE_HOST = 2147749209u;

			internal const uint GTHR_E_INVALID_START_PAGE_PATH = 2147749216u;

			internal const uint GTHR_E_APPLICATION_NOT_FOUND = 2147749217u;

			internal const uint GTHR_E_CANNOT_REMOVE_PLUGINMGR = 2147749218u;

			internal const uint GTHR_E_INVALID_APPLICATION_NAME = 2147749219u;

			internal const uint GTHR_E_SQL_ACCESS_FAILED = 2147749220u;

			internal const uint GTHR_E_FILTER_FAULT = 2147749221u;

			internal const uint GTHR_E_NON_FIXED_DRIVE = 2147749222u;

			internal const uint GTHR_S_PROB_NOT_MODIFIED = 265575u;

			internal const uint GTHR_S_CRAWL_SCHEDULED = 265576u;

			internal const uint GTHR_S_TRANSACTION_IGNORED = 265577u;

			internal const uint GTHR_S_START_FILTER_FROM_PROTOCOL = 265578u;

			internal const uint GTHR_E_FILTER_SINGLE_THREADED = 2147749227u;

			internal const uint GTHR_S_BAD_FILE_LINK = 265580u;

			internal const uint GTHR_E_URL_UNIDENTIFIED = 2147749229u;

			internal const uint GTHR_S_NOT_ALL_PARTS = 265582u;

			internal const uint GTHR_E_FORCE_NOTIFICATION_RESET = 2147749231u;

			internal const uint GTHR_S_END_PROCESS_LOOP_NOTIFY_QUEUE = 265584u;

			internal const uint GTHR_S_START_FILTER_FROM_BODY = 265585u;

			internal const uint GTHR_E_CONTENT_ID_CONFLICT = 2147749234u;

			internal const uint GTHR_E_UNABLE_TO_READ_EXCHANGE_STORE = 2147749235u;

			internal const uint GTHR_E_RECOVERABLE_EXOLEDB_ERROR = 2147749236u;

			internal const uint GTHR_E_INVALID_CALL_FROM_WBREAKER = 2147749238u;

			internal const uint GTHR_E_PROPERTY_LIST_NOT_INITIALIZED = 2147749239u;

			internal const uint GTHR_S_MODIFIED_PARTS = 265592u;

			internal const uint GHTR_E_LOCAL_SERVER_UNAVAILABLE = 2147749241u;

			internal const uint GTHR_E_TIMEOUT = 2147749243u;

			internal const uint GTHR_E_BACKUPINPROGRESS = 2147749244u;

			internal const uint GTHR_S_STATUS_BACKUP = 265597u;

			internal const uint GTHR_E_RESTOREINPROGRESS = 2147749246u;

			internal const uint GTHR_S_STATUS_RESTORE = 265599u;

			internal const uint GTHR_S_RESTOREINFOUNAVAILABLE = 265600u;

			internal const uint GTHR_E_ANNOTATIONS_ALWAYS_ARE_ABORTED = 2147749249u;

			internal const uint GTHR_E_ANNOTATED_DOC_CAN_NOT_BE_SHORTCUT = 2147749250u;

			internal const uint GTHR_S_CRAWL_FULL = 265603u;

			internal const uint GTHR_S_CRAWL_INCREMENTAL = 265604u;

			internal const uint GTHR_S_CRAWL_ADAPTIVE = 265605u;

			internal const uint GTHR_E_NOTIFICATION_START_ADDRESS_INVALID = 2147749254u;

			internal const uint GTHR_E_NOTIFICATION_TYPE_NOT_SUPPORTED = 2147749255u;

			internal const uint GTHR_E_NOTIFICATION_FILE_SHARE_INFO_NOT_AVAILABLE = 2147749256u;

			internal const uint GTHR_E_NOTIFICATION_LOCAL_PATH_MUST_USE_FIXED_DRIVE = 2147749257u;

			internal const uint GHTR_E_INSUFFICIENT_DISK_SPACE = 2147749259u;

			internal const uint GTHR_E_ANNOTATION_PROPERTY_WRONG_TYPE = 2147749260u;

			internal const uint GTHR_E_INVALID_RESOURCE_ID = 2147749261u;

			internal const uint GTHR_E_NESTED_HIERARCHICAL_START_ADDRESSES = 2147749262u;

			internal const uint GTHR_S_SHORTCUT_NOT_CRAWLED_BY_CATALOG = 265615u;

			internal const uint GTHR_S_NO_INDEX = 265616u;

			internal const uint GTHR_S_NO_BACKUP_PERFORMED = 265617u;

			internal const uint GTHR_S_PAUSE_REASON_EXTERNAL = 265618u;

			internal const uint GTHR_S_PAUSE_REASON_UPGRADING = 265619u;

			internal const uint GTHR_S_PAUSE_REASON_BACKOFF = 265620u;

			internal const uint GTHR_E_RETRY = 2147749269u;

			internal const uint GTHR_E_JET_BACKUP_ERROR = 2147749270u;

			internal const uint GTHR_E_JET_RESTORE_ERROR = 2147749271u;

			internal const uint GTHR_E_BACKUP_WHILE_UPGRADING = 2147749272u;

			internal const uint GTHR_E_BACKUP_CORRUPT_INDEX = 2147749273u;

			internal const uint GTHR_S_OFFICE_CHILD = 265626u;

			internal const uint GTHR_E_PLUGIN_NOT_REGISTERED = 2147749275u;

			internal const uint GTHR_E_NOTIF_ACCESS_TOKEN_UPDATED = 2147749276u;

			internal const uint GTHR_E_DIRMON_NOT_INITIALZED = 2147749277u;

			internal const uint GTHR_E_NOTIF_BEING_REMOVED = 2147749278u;

			internal const uint GTHR_E_NOTIF_EXCESSIVE_THROUGHPUT = 2147749279u;

			internal const uint GTHR_E_INVALID_PATH_SPEC = 2147749280u;

			internal const uint GTHR_E_INSUFFICIENT_FEATURE_TERMS = 2147749281u;

			internal const uint GTHR_E_INSUFFICIENT_EXAMPLE_CATEGORIES = 2147749282u;

			internal const uint GTHR_E_INSUFFICIENT_EXAMPLE_DOCUMENTS = 2147749283u;

			internal const uint GTHR_E_AUTOCAT_UNEXPECTED = 2147749284u;

			internal const uint GTHR_E_SINGLE_THREADED_EMBEDDING = 2147749285u;

			internal const uint GTHR_S_CANNOT_WORDBREAK = 265638u;

			internal const uint GTHR_S_USE_MIME_FILTER = 265639u;

			internal const uint GTHR_E_BACKUP_DURING_IDX_UPDATE = 2147749288u;

			internal const uint GTHR_E_FOLDER_CRAWLED_BY_ANOTHER_WORKSPACE = 2147749289u;

			internal const uint GTHR_E_EMPTY_DACL = 2147749290u;

			internal const uint GTHR_E_OBJECT_NOT_VALID = 2147749291u;

			internal const uint GTHR_E_BACKUP_CREATE_DELETE_IN_PROGRESS = 2147749293u;

			internal const uint GTHR_E_CANNOT_ENABLE_CHECKPOINT = 2147749294u;

			internal const uint GTHR_E_SCOPES_EXCEEDED = 2147749295u;

			internal const uint GTHR_S_PROPERTIES_EXCEEDED = 1074007472u;

			internal const uint GTHR_E_RESTORE_PASSWORD_MISMATCH = 2147749297u;

			internal const uint GTHR_E_INVALID_START_ADDRESS = 2147749298u;

			internal const uint GTHR_S_PAUSE_REASON_PROFILE_IMPORT = 265651u;

			internal const uint GTHR_E_PIPE_NOT_CONNECTTED = 2147749300u;

			internal const uint GTHR_E_RESTORE_SYSTEMLOCALE_MISMATCH = 2147749301u;

			internal const uint GTHR_E_BACKUP_VALIDATION_FAIL = 2147749302u;

			internal const uint GTHR_S_CRAWL_DELETE = 265655u;

			internal const uint GTHR_E_COMMIT_LINKS_FAILED = 2147749304u;

			internal const uint GTHR_E_CONCURRENCY_VIOLATION = 2147749305u;

			internal const uint GTHR_E_UNABLE_TO_UPDATE = 2147749306u;

			internal const uint GTHR_S_PAUSE_REASON_PROPAGATION = 265660u;

			internal const uint GTHR_S_PAUSE_REASON_BACKUP = 265661u;

			internal const uint GTHR_S_PAUSE_REASON_UNRESPONSIVE_QUERY_SERVERS = 265662u;

			internal const uint GTHR_E_DISABLED = 2147749311u;

			internal const uint GTHR_S_PAUSE_MASTER_MERGE = 265664u;

			internal const uint GTHR_S_PAUSE_CRAWLS = 265665u;

			internal const uint GTHR_E_DELETE_OBJECT_NOT_ALLOWED = 2147749314u;

			internal const uint GTHR_E_MODIFY_OBJECT_NOT_ALLOWED = 2147749315u;

			internal const uint PRTH_E_OUTOFMEMORY = 2147749316u;

			internal const uint GTHR_E_OFFLINE_FILE_EXCLUDED = 2147749317u;

			internal const uint GTHR_E_LOG_REQUIRERECRAWL = 2147749318u;

			internal const uint GTHR_E_LOG_REMOVEFROMINDEX = 2147749319u;

			internal const uint GTHR_E_ACL_TOO_BIG = 2147749320u;

			internal const uint GTHR_E_FD_TIMEOUT = 2147749321u;

			internal const uint GTHR_S_OBJECT_MOVED = 265674u;

			internal const uint CONTENTPI_E_PIPELINE_GENERIC_PROCESSING_ERROR = 2147749323u;

			internal const uint CONTENTPI_E_PIPELINE_SUBMIT_ERROR = 2147749324u;

			internal const uint CONTENTPI_E_PIPELINE_TIMEOUT_ERROR = 2147749325u;

			internal const uint CONTENTPI_E_PIPELINE_GENERIC_PLUGIN_ERROR = 2147749326u;

			internal const uint AZUREPI_E_SUBMIT_ERROR = 2147749327u;

			internal const uint AZUREPI_E_INTERNAL_ERROR = 2147749328u;

			internal const uint AZUREPI_E_THROTTLING_ERROR = 2147749329u;

			internal const uint AZUREPI_E_DOCUMENT_TIMEOUT = 2147749330u;

			internal const uint AZUREPI_E_DOCUMENT_LOST = 2147749331u;

			internal const uint AZUREPI_E_DOCUMENT_FAILED = 2147749332u;

			internal const uint AZUREPI_E_ACCESS_DENIED = 2147749333u;

			internal const uint CONTENTPI_E_ACL_FAILED = 2147749334u;

			internal const uint AZUREPI_E_BAD_REQUEST = 2147749335u;

			internal const uint AZUREPI_E_REQUEST_ERROR = 2147749336u;

			internal const uint AZUREPI_E_OBJ_NOT_FOUND = 2147749337u;

			internal const uint AZUREPI_E_TIMEOUT = 2147749338u;

			internal const uint AZUREPI_E_NAME_NOT_RESOLVED = 2147749339u;

			internal const uint AZUREPI_E_COMM_ERROR = 2147749340u;

			internal const uint AZUREPI_E_DOCUMENT_CHECK_STATUS_FAILURE = 2147749341u;

			internal const uint AZUREPI_E_SERVICE_UNAVAILABLE = 2147749342u;

			internal const uint GTHR_E_INVALID_TENANTID = 2147749347u;

			internal const uint GTHR_E_HHCRAWLNOTALLOWED = 2147749348u;

			internal const uint GTHR_E_LINKNOTALLOWED = 2147749349u;

			internal const uint PRTH_E_STS_NODISPLAYURL = 2147749350u;

			internal const uint GTHR_E_CONTINUOUS_CRAWL_CANNOT_ENABLE = 2147749351u;

			internal const uint GTHR_E_CRAWLS_NOT_ALLOWED_TOO_MANY_ITEMS = 2147749354u;

			internal const uint GTHR_SF_WB_FAILED = 2147749355u;

			internal const uint GTHR_SF_DICT_FAILED = 2147749356u;

			internal const uint GTHR_SF_LANGID_FAILED = 2147749357u;

			internal const uint IDX_E_INVALIDTAG = 2147750145u;

			internal const uint IDX_E_METAFILE_CORRUPT = 2147750146u;

			internal const uint IDX_E_TOO_MANY_SEARCH_SERVERS = 2147750147u;

			internal const uint IDX_E_SEARCH_SERVER_ALREADY_EXISTS = 2147750148u;

			internal const uint IDX_E_BUILD_IN_PROGRESS = 2147750149u;

			internal const uint IDX_E_IDXLSTFILE_CORRUPT = 2147750150u;

			internal const uint IDX_E_REGISTRY_ENTRY = 2147750151u;

			internal const uint IDX_E_OBJECT_NOT_FOUND = 2147750152u;

			internal const uint IDX_E_SEARCH_SERVER_NOT_FOUND = 2147750153u;

			internal const uint IDX_E_WB_NOTFOUND = 2147750154u;

			internal const uint IDX_E_NOISELIST_NOTFOUND = 2147750155u;

			internal const uint IDX_E_STEMMER_NOTFOUND = 2147750156u;

			internal const uint IDX_E_PROP_STOPPED = 2147750157u;

			internal const uint IDX_E_DISKFULL = 2147750158u;

			internal const uint IDX_E_INVALID_INDEX = 2147750159u;

			internal const uint IDX_E_CORRUPT_INDEX = 2147750160u;

			internal const uint IDX_E_NO_BACKUP = 2147750161u;

			internal const uint IDX_E_PROPSTORE_INIT_FAILED = 2147750162u;

			internal const uint IDX_E_PROP_STATE_CORRUPT = 2147750163u;

			internal const uint IDX_S_NO_BUILD_IN_PROGRESS = 266516u;

			internal const uint IDX_S_SEARCH_SERVER_ALREADY_EXISTS = 266517u;

			internal const uint IDX_S_SEARCH_SERVER_DOES_NOT_EXIST = 266518u;

			internal const uint IDX_E_NOT_LOADED = 2147750167u;

			internal const uint IDX_E_PROP_MAJOR_VERSION_MISMATCH = 2147750168u;

			internal const uint IDX_E_PROP_MINOR_VERSION_MISMATCH = 2147750169u;

			internal const uint IDX_E_DSS_NOT_CONNECTED = 2147750170u;

			internal const uint IDX_E_DOCUMENT_ABORTED = 2147750171u;

			internal const uint IDX_E_CATALOG_DISMOUNTED = 2147750172u;

			internal const uint IDX_S_DSS_NOT_AVAILABLE = 266525u;

			internal const uint IDX_E_USE_DEFAULT_CONTENTCLASS = 2147750175u;

			internal const uint IDX_E_USE_APPGLOBAL_PROPTABLE = 2147750176u;

			internal const uint IDX_E_BACKUP_IN_PROGRESS = 2147750177u;

			internal const uint JPS_E_JET_ERR = 2147750271u;

			internal const uint JPS_S_DUPLICATE_DOC_DETECTED = 266624u;

			internal const uint JPS_E_CATALOG_DECSRIPTION_MISSING = 2147750273u;

			internal const uint JPS_E_MISSING_INFORMATION = 2147750274u;

			internal const uint JPS_E_INSUFFICIENT_VERSION_STORAGE = 2147750275u;

			internal const uint JPS_E_INSUFFICIENT_DATABASE_SESSIONS = 2147750276u;

			internal const uint JPS_E_INSUFFICIENT_DATABASE_RESOURCES = 2147750277u;

			internal const uint JPS_E_SCHEMA_ERROR = 2147750278u;

			internal const uint JPS_E_PROPAGATION_FILE = 2147750279u;

			internal const uint JPS_E_PROPAGATION_CORRUPTION = 2147750280u;

			internal const uint JPS_E_PROPAGATION_VERSION_MISMATCH = 2147750281u;

			internal const uint EXCI_E_NO_CONFIG = 2147750304u;

			internal const uint EXCI_E_INVALID_SERVER_CONFIG = 2147750305u;

			internal const uint EXCI_E_ACCESS_DENIED = 2147750306u;

			internal const uint EXCI_E_INVALID_EXCHANGE_SERVER = 2147750307u;

			internal const uint EXCI_E_BADCONFIG_OR_ACCESSDENIED = 2147750308u;

			internal const uint EXCI_E_WRONG_SERVER_OR_ACCT = 2147750309u;

			internal const uint EXCI_E_NOT_ADMIN_OR_WRONG_SITE = 2147750310u;

			internal const uint EXCI_E_NO_MAPI = 2147750311u;

			internal const uint EXCI_E_INVALID_ACCOUNT_INFO = 2147750312u;

			internal const uint PRTH_E_INTERNAL_ERROR = 2147750404u;

			internal const uint PRTH_S_MAX_GROWTH = 266761u;

			internal const uint PRTH_E_WININET = 2147750410u;

			internal const uint PRTH_E_RETRY = 2147750411u;

			internal const uint PRTH_S_MAX_DOWNLOAD = 266764u;

			internal const uint PRTH_E_MIME_EXCLUDED = 2147750413u;

			internal const uint PRTH_E_CANT_TRANSFORM_EXTERNAL_ACL = 2147750414u;

			internal const uint PRTH_E_CANT_TRANSFORM_DENIED_ACE = 2147750415u;

			internal const uint PRTH_E_NO_PROPERTY = 2147750419u;

			internal const uint PRTH_E_DATABASE_OPEN_ERROR = 2147750421u;

			internal const uint PRTH_E_OPLOCK_BROKEN = 2147750422u;

			internal const uint PRTH_E_LOAD_FAILED = 2147750423u;

			internal const uint PRTH_E_INIT_FAILED = 2147750424u;

			internal const uint PRTH_E_VOLUME_MOUNT_POINT = 2147750425u;

			internal const uint PRTH_E_TRUNCATED = 2147750426u;

			internal const uint PRTH_E_STS_INIT_SECURITY_FAILED = 2147750432u;

			internal const uint PRTH_E_NAME_NOT_RESOLVED = 2147750433u;

			internal const uint PRTH_E_STS_NEED_ADMIN_PRIVILEDGE = 2147750434u;

			internal const uint PRTH_E_HTTPS_CERTIFICATE_ERROR = 2147750435u;

			internal const uint PRTH_E_HTTPS_REQUIRE_CERTIFICATE = 2147750436u;

			internal const uint PRTH_S_USE_STS_V3 = 266789u;

			internal const uint GTHR_E_REGISTRY_BACKUP = 2147750438u;

			internal const uint GTHR_E_REGISTRY_RESTORE = 3221492263u;

			internal const uint GTHR_E_DATABASE_CONNECTION_STRING = 3221492264u;

			internal const uint GTHR_E_APPLICATION_NOT_ASSIGNED_TO_INDEXER = 3221492265u;

			internal const uint GTHR_E_INDEX_AND_QUERY_ROLES_OFFLINE = 2147750442u;

			internal const uint GTHR_E_REGISTRY_BACKUP_BLOB_VERSION_MISMATCH = 2147750443u;

			internal const uint GTHR_E_INVALID_APPLICATION_INDEX_LOCATION = 3221492268u;

			internal const uint GTHR_E_INDEXER_PROPERTY_UNREACHABLE = 3221492269u;

			internal const uint GTHR_E_METADATA_DATABASE_SCHEMA_VERSION = 3221492270u;

			internal const uint GTHR_E_METADATA_DATABASE_PROPERTY_UNREACHABLE = 3221492271u;

			internal const uint GTHR_E_LOCAL_GROUPS_EXPANSION_INTERNAL_ERROR = 2147750450u;

			internal const uint GTHR_E_GATHERER_DATABASE_SCHEMA_VERSION = 3221492275u;

			internal const uint GTHR_E_GATHERER_DATABASE_PROPERTY_UNREACHABLE = 3221492276u;

			internal const uint GTHR_E_ADMIN_DATABASE_SCHEMA_VERSION = 3221492277u;

			internal const uint GTHR_E_ADMIN_DATABASE_PROPERTY_UNREACHABLE = 3221492278u;

			internal const uint GTHR_E_CANNOT_CONNECT_TO_GATHERER_DATABASE = 2147750455u;

			internal const uint GTHR_E_CANNOT_CONNECT_TO_ADMIN_DATABASE = 2147750456u;

			internal const uint STS_NO_INDEX = 266810u;

			internal const uint CMDLINE_E_UNEXPECTED = 2147751169u;

			internal const uint CMDLINE_E_PAREN = 2147751170u;

			internal const uint CMDLINE_E_PARAM_SIZE = 2147751171u;

			internal const uint CMDLINE_E_NOT_INIT = 2147751172u;

			internal const uint CMDLINE_E_ALREADY_INIT = 2147751173u;

			internal const uint CMDLINE_E_NUM_PARAMS = 2147751174u;

			internal const uint SCRIPTPI_E_CHUNK_NOT_TEXT = 2147753984u;

			internal const uint SCRIPTPI_E_PID_NOT_NAME = 2147753985u;

			internal const uint SCRIPTPI_E_PID_NOT_NUMERIC = 2147753986u;

			internal const uint SCRIPTPI_E_CHUNK_NOT_VALUE = 2147753987u;

			internal const uint SCRIPTPI_E_CANNOT_ALTER_CHUNK = 2147753988u;

			internal const uint SCRIPTPI_E_ALREADY_COMPLETED = 2147753989u;

			internal const uint CTS_FAILED_TO_COMPUTE_RESULT_TYPE = 2147753990u;

			internal const uint CTS_INVALID_CHUNK_IN_SUMMARIZER = 2147753991u;

			internal const uint _MAPI_E_NO_SUPPORT = 2147746050u;

			internal const uint _MAPI_E_BAD_CHARWIDTH = 2147746051u;

			internal const uint _MAPI_E_STRING_TOO_LONG = 2147746053u;

			internal const uint _MAPI_E_UNKNOWN_FLAGS = 2147746054u;

			internal const uint _MAPI_E_INVALID_ENTRYID = 2147746055u;

			internal const uint _MAPI_E_INVALID_OBJECT = 2147746056u;

			internal const uint _MAPI_E_OBJECT_CHANGED = 2147746057u;

			internal const uint _MAPI_E_OBJECT_DELETED = 2147746058u;

			internal const uint _MAPI_E_BUSY = 2147746059u;

			internal const uint _MAPI_E_NOT_ENOUGH_DISK = 2147746061u;

			internal const uint _MAPI_E_NOT_ENOUGH_RESOURCES = 2147746062u;

			internal const uint _MAPI_E_NOT_FOUND = 2147746063u;

			internal const uint _MAPI_E_VERSION = 2147746064u;

			internal const uint _MAPI_E_LOGON_FAILED = 2147746065u;

			internal const uint _MAPI_E_SESSION_LIMIT = 2147746066u;

			internal const uint _MAPI_E_USER_CANCEL = 2147746067u;

			internal const uint _MAPI_E_UNABLE_TO_ABORT = 2147746068u;

			internal const uint _MAPI_E_NETWORK_ERROR = 2147746069u;

			internal const uint _MAPI_E_DISK_ERROR = 2147746070u;

			internal const uint _MAPI_E_TOO_COMPLEX = 2147746071u;

			internal const uint _MAPI_E_BAD_COLUMN = 2147746072u;

			internal const uint _MAPI_E_EXTENDED_ERROR = 2147746073u;

			internal const uint _MAPI_E_COMPUTED = 2147746074u;

			internal const uint _MAPI_E_CORRUPT_DATA = 2147746075u;

			internal const uint _MAPI_E_UNCONFIGURED = 2147746076u;

			internal const uint _MAPI_E_FAILONEPROVIDER = 2147746077u;

			internal const uint _MAPI_E_UNKNOWN_CPID = 2147746078u;

			internal const uint _MAPI_E_UNKNOWN_LCID = 2147746079u;

			internal const uint _MAPI_E_PASSWORD_CHANGE_REQUIRED = 2147746080u;

			internal const uint _MAPI_E_PASSWORD_EXPIRED = 2147746081u;

			internal const uint _MAPI_E_INVALID_WORKSTATION_ACCOUNT = 2147746082u;

			internal const uint _MAPI_E_INVALID_ACCESS_TIME = 2147746083u;

			internal const uint _MAPI_E_ACCOUNT_DISABLED = 2147746084u;

			internal const uint _MAPI_E_END_OF_SESSION = 2147746304u;

			internal const uint _MAPI_E_UNKNOWN_ENTRYID = 2147746305u;

			internal const uint _MAPI_E_MISSING_REQUIRED_COLUMN = 2147746306u;

			internal const uint _MAPI_W_NO_SERVICE = 262659u;

			internal const uint FLTRDMN_E_UNEXPECTED = 2147755009u;

			internal const uint FLTRDMN_E_QI_FILTER_FAILED = 2147755010u;

			internal const uint FLTRDMN_E_FILTER_INIT_FAILED = 2147755012u;

			internal const uint FLTRDMN_E_ENCRYPTED_DOCUMENT = 2147755013u;

			internal const uint FLTRDMN_E_CANNOT_DECRYPT_PASSWORD = 2147755014u;

			internal const uint OLEDB_BINDER_CUSTOM_ERROR = 2147755264u;

			internal const uint NOTESPH_E_UNEXPECTED_STATE = 2147755521u;

			internal const uint NOTESPH_S_IGNORE_ID = 271874u;

			internal const uint NOTESPH_E_UNSUPPORTED_CONTENT_FIELD_TYPE = 2147755523u;

			internal const uint NOTESPH_E_ITEM_NOT_FOUND = 2147755524u;

			internal const uint NOTESPH_E_SERVER_CONFIG = 2147755525u;

			internal const uint NOTESPH_E_ATTACHMENTS = 2147755526u;

			internal const uint NOTESPH_E_NO_NTID = 2147755527u;

			internal const uint NOTESPH_E_NOTESSETUP_ID_MAPPING_ERROR = 2147755529u;

			internal const uint NOTESPH_S_LISTKNOWNFIELDS = 271888u;

			internal const uint NOTESPH_E_FAIL = 2147755537u;

			internal const uint STS_XML_ERROR = 2147755538u;

			internal const uint STS_INTERNAL_ERROR = 2147755539u;

			internal const uint STS_ABORTXMLPARSE = 2147755540u;

			internal const uint SPS_INTERNAL_ERROR = 2147755541u;

			internal const uint STS_WS_ERROR = 2147755542u;

			internal const uint SPS_WS_ERROR = 2147755543u;

			internal const uint EXSTOREPH_E_UNEXPECTED = 2147755777u;

			internal const uint CERT_E_NOT_FOUND_OR_NO_PERMISSSION = 2147756033u;

			internal const uint SRCH_SCHEMA_CACHE_E_UNEXPECTED = 2147758849u;

			internal const uint CONTENT_SOURCE_E_PROPERTY_MAPPING_READ = 2147759105u;

			internal const uint CONTENT_SOURCE_E_UNEXPECTED_NULL_POINTER = 2147759106u;

			internal const uint CONTENT_SOURCE_E_PROPERTY_MAPPING_BAD_VECTOR_SIZE = 2147759107u;

			internal const uint CONTENT_SOURCE_E_CONTENT_CLASS_READ = 2147759108u;

			internal const uint CONTENT_SOURCE_E_UNEXPECTED_EXCEPTION = 2147759109u;

			internal const uint CONTENT_SOURCE_E_NULL_CONTENT_CLASS_BSTR = 2147759110u;

			internal const uint CONTENT_SOURCE_E_CONTENT_SOURCE_COLUMN_TYPE = 2147759111u;

			internal const uint CONTENT_SOURCE_E_OUT_OF_RANGE = 2147759112u;

			internal const uint CONTENT_SOURCE_E_NULL_URI = 2147759113u;

			internal const uint REXSPH_E_INVALID_CALL = 2147759360u;

			internal const uint REXSPH_S_REDIRECTED = 275713u;

			internal const uint REXSPH_E_REDIRECT_ON_SECURITY_UPDATE = 2147759362u;

			internal const uint REXSPH_E_MULTIPLE_REDIRECT = 2147759363u;

			internal const uint REXSPH_E_NO_PROPERTY_ON_ROW = 2147759364u;

			internal const uint REXSPH_E_TYPE_MISMATCH_ON_READ = 2147759365u;

			internal const uint REXSPH_E_UNEXPECTED_DATA_STATUS = 2147759366u;

			internal const uint REXSPH_E_UNKNOWN_DATA_TYPE = 2147759367u;

			internal const uint REXSPH_E_UNEXPECTED_FILTER_STATE = 2147759368u;

			internal const uint REXSPH_E_DUPLICATE_PROPERTY = 2147759369u;

			internal const uint PEOPLE_IMPORT_E_DBCONNFAIL = 2147762176u;

			internal const uint PEOPLE_IMPORT_NODSDEFINED = 2147762177u;

			internal const uint PEOPLE_IMPORT_E_FAILTOGETDSDEF = 2147762178u;

			internal const uint PEOPLE_IMPORT_NOMAPPINGDEFINED = 2147762179u;

			internal const uint PEOPLE_IMPORT_E_FAILTOGETDSMAPPING = 2147762180u;

			internal const uint PEOPLE_IMPORT_E_NOCASTINGSUPPORTED = 2147762182u;

			internal const uint PEOPLE_IMPORT_E_UPDATE_DIRSYNC_COOKIE = 2147762183u;

			internal const uint PEOPLE_IMPORT_E_DIRSYNC_ZERO_COOKIE = 2147762184u;

			internal const uint PEOPLE_IMPORT_E_LDAPPATH_TOOLONG = 2147762185u;

			internal const uint PEOPLE_IMPORT_E_CANONICALURL_TOOLONG = 2147762186u;

			internal const uint PEOPLE_IMPORT_E_USERNAME_NOTRESOLVED = 2147762187u;

			internal const uint PEOPLE_IMPORT_E_DC_NOT_AVAILABLE = 2147762188u;

			internal const uint PEOPLE_IMPORT_E_DOMAIN_DISCOVER_FAILED = 2147762189u;

			internal const uint PEOPLE_IMPORT_E_FAILTOGETLCID = 2147762190u;

			internal const uint PEOPLE_IMPORT_E_DOMAIN_REMOVED = 2147762191u;

			internal const uint PEOPLE_IMPORT_E_DIRSYNC_NOTREFRESHED = 2147762193u;

			internal const uint ANCHORPI_E_SHUTDOWN = 2147762194u;

			internal const uint ANCHORPI_E_PAUSED = 2147762195u;

			internal const uint ANCHORPI_E_SQL_RETURN_EMPTY_ROWSET = 2147762196u;

			internal const uint ANCHORPI_E_TARGET_DOCID_NOT_FOUND_IN_CACHE = 2147762197u;

			internal const uint ANCHORPI_S_READONLY = 278550u;

			internal const uint ANCHORPI_E_PLUGIN_NOT_INITIALIZED = 2147762199u;

			internal const uint GTHR_E_INDEXER_PLUGIN_NOT_FOUND = 2147762200u;

			internal const uint GTHR_S_CRAWL_EXISTS = 278553u;

			internal const uint PEOPLE_IMPORT_E_BDC_EXCEPTION = 2147762208u;

			internal const uint ANCHORPI_E_SQL_ERROR = 2147762209u;

			internal const uint SCOPES_E_UNSUPPORTED_VARIANT_TYPE = 2147762432u;

			internal const uint SCOPES_E_COULD_NOT_FIND_SCOPE_ID = 2147762433u;

			internal const uint SCOPES_E_COMPILATION_MISMATCH = 2147762434u;

			internal const uint ARPI_E_FLUSH_DATA_FAILED = 2147762688u;

			internal const uint ARPI_E_ROW_UPDATE_FAILED = 2147762689u;

			internal const uint ARPI_E_BULK_INSERT_FAILED = 2147762690u;

			internal const uint ARPI_E_DELETION_FAILED = 2147762691u;

			internal const uint FTE_E_CATALOG_ALREADY_MOUNTED = 2147759616u;

			internal const uint FTE_E_CATALOG_NOT_FOUND = 2147759617u;

			internal const uint FTE_E_SECRET_NOT_FOUND = 2147759618u;

			internal const uint FTE_E_PIPE_NOT_CONNECTED = 2147759619u;

			internal const uint FTE_E_ADMIN_BLOB_CORRUPT = 2147759620u;

			internal const uint FTE_E_FILTER_SINGLE_THREADED = 2147759621u;

			internal const uint FTE_E_ERROR_WRITING_REGISTRY = 2147759622u;

			internal const uint FTE_E_PROJECT_SHUTDOWN = 2147759623u;

			internal const uint FTE_E_PROJECT_NOT_INITALIZED = 2147759624u;

			internal const uint FTE_E_PIPE_DATA_CORRUPTED = 2147759625u;

			internal const uint FTE_E_URB_TOO_BIG = 2147759632u;

			internal const uint FTE_E_INVALID_DOCID = 2147759633u;

			internal const uint FTE_E_PAUSE_EXTERNAL = 2147759634u;

			internal const uint FTE_E_REJECTED_DUE_TO_PROJECT_STATUS = 2147759635u;

			internal const uint FTE_E_FD_DID_NOT_CONNECT = 2147759636u;

			internal const uint FTE_E_PROGID_REQUIRED = 2147759638u;

			internal const uint FTE_E_STATIC_THREAD_INVALID_ARGUMENTS = 2147759639u;

			internal const uint FTE_E_CATALOG_ALREADY_EXISTS = 2147759640u;

			internal const uint FTE_S_RESOURCES_STARTING_TO_GET_LOW = 275993u;

			internal const uint FTE_E_PATH_TOO_LONG = 2147759642u;

			internal const uint FTE_INVALID_ADMIN_CLIENT = 2147759643u;

			internal const uint FTE_E_COM_SIGNATURE_VALIDATION = 2147759644u;

			internal const uint FTE_E_AFFINITY_MASK = 2147759645u;

			internal const uint FTE_E_FD_OWNERSHIP_OBSOLETE = 2147759646u;

			internal const uint FTE_E_EXCEEDED_MAX_PLUGINS = 2147759649u;

			internal const uint FTE_S_BEYOND_QUOTA = 276002u;

			internal const uint FTE_E_DUPLICATE_OBJECT = 2147759652u;

			internal const uint FTE_S_REDUNDANT = 276005u;

			internal const uint FTE_E_REDUNDANT_TRAN_FAILURE = 2147759654u;

			internal const uint FTE_E_DEPENDENT_TRAN_FAILED_TO_PERSIST = 2147759655u;

			internal const uint FTE_E_FD_SHUTDOWN = 2147759656u;

			internal const uint FTE_E_CATALOG_DOES_NOT_EXIST = 2147759657u;

			internal const uint FTE_E_NO_PLUGINS = 2147759658u;

			internal const uint FTE_S_STATUS_CHANGE_REQUEST = 276011u;

			internal const uint FTE_E_BATCH_ABORTED = 2147759660u;

			internal const uint FTE_E_ANOTHER_STATUS_CHANGE_IS_ALREADY_ACTIVE = 2147759661u;

			internal const uint FTE_S_RESUME = 276014u;

			internal const uint FTE_E_NOT_PROCESSED_DUE_TO_PREVIOUS_ERRORS = 2147759663u;

			internal const uint FTE_E_FD_TIMEOUT = 2147759664u;

			internal const uint FTE_E_RESOURCE_SHUTDOWN = 2147759665u;

			internal const uint FTE_E_INVALID_PROPERTY = 2147759666u;

			internal const uint FTE_E_NO_MORE_PROPERTIES = 2147759667u;

			internal const uint FTE_E_UNKNOWN_PLUGIN = 2147759668u;

			internal const uint FTE_E_LIBRARY_NOT_LOADED = 2147759669u;

			internal const uint FTE_E_PERFMON_FULL = 2147759670u;

			internal const uint FTE_E_FAILED_TO_CREATE_ACCESSOR = 2147759671u;

			internal const uint FTE_E_INVALID_TYPE = 2147759672u;

			internal const uint FTE_E_OUT_OF_RANGE = 2147759673u;

			internal const uint FTE_E_CORRUPT_PROPERTY_STORE = 2147759674u;

			internal const uint FTE_E_PROPERTY_STORE_WORKID_NOTVALID = 2147759675u;

			internal const uint FTE_S_PROPERTY_STORE_END_OF_ENUMERATION = 276028u;

			internal const uint FTE_E_CORRUPT_GATHERER_HASH_MAP = 2147759677u;

			internal const uint FTE_E_KEY_NOT_CACHED = 2147759678u;

			internal const uint FTE_E_UPGRADE_INTERFACE_ALREADY_SHUTDOWN = 2147759679u;

			internal const uint FTE_E_UPGRADE_INTERFACE_ALREADY_INSTANTIATED = 2147759680u;

			internal const uint FTE_E_STACK_CORRUPTED = 2147759681u;

			internal const uint FTE_E_INVALID_PROG_ID = 2147759682u;

			internal const uint FTE_E_SERIAL_STREAM_CORRUPT = 2147759683u;

			internal const uint FTE_E_READONLY_CATALOG = 2147759684u;

			internal const uint FTE_E_PERF_NOT_LOADED = 2147759685u;

			internal const uint FTE_S_READONLY_CATALOG = 276038u;

			internal const uint FTE_E_RETRY_HUGE_DOC = 2147759688u;

			internal const uint FTE_E_UNKNOWN_FD_TYPE = 2147759689u;

			internal const uint FTE_E_DOC_TOO_HUGE = 2147759690u;

			internal const uint FTE_E_DATATYPE_MISALIGNMENT = 2147759691u;

			internal const uint FTE_E_ALREADY_INITIALIZED = 2147759692u;

			internal const uint FTE_E_FD_USED_TOO_MUCH_MEMORY = 2147759693u;

			internal const uint FTE_E_HIGH_MEMORY_PRESSURE = 2147759695u;

			internal const uint FTE_E_INVALID_ISOLATE_ERROR_BATCH = 2147759696u;

			internal const uint FTE_E_RETRY_SINGLE_DOC_PER_BATCH = 2147759697u;

			internal const uint FTE_E_INVALID_PROJECT_ID = 2147759698u;

			internal const uint FTE_E_FAILURE_TO_POST_SETCOMPLETION_STATUS = 2147759699u;

			internal const uint FTE_E_INVALID_CODEPAGE = 2147759700u;

			internal const uint FTE_E_FD_IDLE = 2147759701u;

			internal const uint FTE_E_FD_UNRESPONSIVE = 2147759702u;

			internal const uint FTE_S_TRY_TO_FLUSH = 276055u;

			internal const uint FTE_S_CATALOG_BLOB_MISMATCHED = 276056u;

			internal const uint FTE_S_PROPERTY_RESET = 276057u;

			internal const uint FTE_E_PROPAGATION_CONTINUOUS_MODE = 2147759712u;

			internal const uint FTE_E_STAGED_PROPAGATION_IN_PROGRESS = 2147759713u;

			internal const uint FTE_E_DUPLICATE_QUERY_SERVER_FOUND_IN_DATABASE = 2147759714u;

			internal const uint FTE_E_CONTINUOUS_PROPAGATION_PAUSED = 2147759715u;

			internal const uint FTE_E_NO_PROPAGATION = 2147759716u;

			internal const uint FTE_E_PROPAGATION_PAUSED_DUE_TO_ERROR = 2147759717u;

			internal const uint FTE_E_FIRST_PIPE_INSTANCE_ACCESS_DENIED = 2147759718u;

			internal const uint FTE_E_CB_OUT_OF_MEMORY = 2147797760u;

			internal const uint FTE_E_CB_CBID_OUT_OF_BOUND = 2147797761u;

			internal const uint FTE_E_CB_NOT_ENOUGH_AVAIL_PHY_MEM = 2147797762u;

			internal const uint FTE_E_CB_NOT_ENOUGH_OCC_BUFFER = 2147797763u;

			internal const uint FTE_E_CORRUPT_WORDLIST = 2147797764u;

			internal const uint FTE_E_FD_NO_IPERSIST_INTERFACE = 2147810560u;

			internal const uint FTE_E_FD_IFILTER_INIT_FAILED = 2147810561u;

			internal const uint FTE_E_FD_FAILED_TO_LOAD_IFILTER = 2147810562u;

			internal const uint FTE_E_FD_DOC_TIMEOUT = 2147810563u;

			internal const uint FTE_E_FD_NOISE_NO_TEXT_FILTER = 2147810566u;

			internal const uint FTE_E_FD_NOISE_NO_IPERSISTSTREAM_ON_TEXT_FILTER = 2147810567u;

			internal const uint FTE_E_FD_NOISE_TEXT_FILTER_LOAD_FAILED = 2147810568u;

			internal const uint FTE_E_FD_NOISE_TEXT_FILTER_INIT_FAILED = 2147810569u;

			internal const uint FTE_E_FD_OCCURRENCE_OVERFLOW = 2147810570u;

			internal const uint FTE_E_FD_FILTER_CAUSED_SHARING_VIOLATION = 2147810571u;

			internal const uint PRTH_S_USE_STS_V4 = 326924u;

			internal const uint STS_E_DELETE_V3 = 2147810573u;

			internal const uint PRTH_E_OBJ_NOT_EXIST = 2147810574u;

			internal const uint PRTH_E_STS_HTTPERROR = 2147810575u;

			internal const uint PRTH_E_STS_THROTTLED = 2147810576u;

			internal const uint PRTH_E_CF_CRAWLERROR = 2147810577u;

			internal const uint PRTH_E_STS_OBJMOVED = 2147810578u;

			internal const uint GTHR_E_ADMIN_DATABASE_SCHEMA_VERSION_PATCH = 2147810579u;

			internal const uint GTHR_E_GATHERER_DATABASE_SCHEMA_VERSION_PATCH = 2147810580u;

			internal const uint GTHR_E_METADATA_DATABASE_SCHEMA_VERSION_PATCH = 2147810581u;

			internal const uint GTHR_E_COMPONENT_SCHEMA_VERSION_ERROR = 2147810582u;

			internal const uint PRTH_S_USE_STS_V5 = 326935u;

			internal const uint GTHR_E_OUT_OF_ORDER_UPDATE = 2147810584u;

			internal const uint GTHR_E_ANONYMOUS_CRAWL_NOT_ALLOWED = 2147810585u;

			internal const uint GTHR_E_ALL_CRAWL_TARGETS_FAILED = 2147810586u;

			internal const uint CTS_E_LINKS_DATABASE_PROPERTY_UNREACHABLE = 2147810587u;

			internal const uint CTS_E_LINKS_DATABASE_SCHEMA_VERSION_PATCH = 2147810588u;

			internal const uint CTS_E_LINKS_DATABASE_SCHEMA_VERSION = 2147810589u;

			internal const uint GTHR_E_SAXXML_PARSING_ERROR = 2147810590u;

			internal const uint PRTH_E_SHAREPOINT_APPLICATION_ERROR = 2147810591u;

			internal const uint GTHR_E_NO_SECURITY_DESCRIPTOR = 2147810592u;

			internal const uint PRTH_E_GATEWAY_TIMEOUT = 2147810593u;

			internal const uint DOCPARSING_E_UNKNOWN_ERROR = 2147810848u;

			internal const uint DOCPARSING_E_UNSUPPORTED_FORMAT_ERROR = 2147810849u;

			internal const uint DOCPARSING_E_INPUT_ERROR = 2147810850u;

			internal const uint DOCPARSING_E_CONFIG_LOAD_ERROR = 2147810851u;

			internal const uint DOCPARSING_E_IFILTER_UNKNOWN_ERROR = 2147810852u;

			internal const uint DOCPARSING_E_TIMEOUT_ERROR = 2147810853u;

			internal const uint DOCPARSING_E_PDF_INIT_ERROR = 2147810854u;

			internal const uint DOCPARSING_E_HTML_INIT_ERROR = 2147810855u;

			internal const uint DOCPARSING_E_PLAINTEXT_INIT_ERROR = 2147810856u;

			internal const uint DOCPARSING_E_JPEG_INIT_ERROR = 2147810857u;

			internal const uint DOCPARSING_E_IFILTER_INIT_ERROR = 2147810858u;

			internal const uint DOCPARSING_E_WORD_INIT_ERROR = 2147810859u;

			internal const uint DOCPARSING_E_XML_INIT_ERROR = 2147810860u;

			internal const uint DOCPARSING_E_GIF_INIT_ERROR = 2147810861u;

			internal const uint DOCPARSING_E_POWERPOINT_INIT_ERROR = 2147810862u;

			internal const uint DOCPARSING_E_PDF_ERROR = 2147810863u;

			internal const uint DOCPARSING_E_HTMLERROR = 2147810864u;

			internal const uint DOCPARSING_E_PLAINTEXT_ERROR = 2147810865u;

			internal const uint DOCPARSING_E_JPEG_ERROR = 2147810866u;

			internal const uint DOCPARSING_E_IFILTER_ERROR = 2147810867u;

			internal const uint DOCPARSING_E_WORD_ERROR = 2147810868u;

			internal const uint DOCPARSING_E_XML_ERROR = 2147810869u;

			internal const uint DOCPARSING_E_GIF_ERROR = 2147810870u;

			internal const uint DOCPARSING_E_POWERPOINT_ERROR = 2147810871u;

			internal const uint DOCPARSING_E_PARSERSERVER_OUT_OF_MEMORY_ERROR = 2147810872u;

			internal const uint DOCPARSING_E_BAD_ENCODING_ERROR = 2147810873u;

			internal const uint DOCPARSING_E_MAX_OUTPUT_ERROR = 2147810874u;

			internal const uint DOCPARSING_E_INVALID_CHARS_ERROR = 2147810875u;

			internal const uint DOCPARSING_E_UNKNOWN_FORMAT_ERROR = 2147810876u;

			internal const uint DOCPARSING_E_FORMAT_DETECTION_ERROR = 2147810877u;

			internal const uint CTS_E_OPERATOR_TIMEOUT_ERROR = 2147810878u;

			internal const uint DOCPARSING_E_MALFORMED_FILE = 2147810879u;

			internal const uint DOCPARSING_S_UNSUPPORTED_FORMAT_ERROR = 327456u;

			internal const uint DOCPARSING_S_UNKNOWN_FORMAT_ERROR = 327457u;

			internal const uint DOCPARSING_S_BAD_ENCODING_ERROR = 327458u;

			internal const uint DOCPARSING_S_MAX_OUTPUT_ERROR = 327459u;

			internal const uint FILTER_S_FF_TOO_BIG = 327460u;

			internal const uint FILTER_S_FF_VERSION = 327461u;

			internal const uint FILTER_S_PASSWORD = 327462u;

			internal const uint DOCPARSING_S_PARTIALLY_PARSED = 327463u;

			internal const uint CTS_S_ITEM_TRUNCATED = 327464u;

			internal const uint DOCPARSING_S_PASSWORD_PROTECTED_FILE = 327465u;

			internal const uint DOCPARSING_S_ENCRYPTED_FILE = 327472u;

			internal const uint DOCPARSING_S_MALFORMED_FILE = 327473u;

			internal const uint DOCPARSING_S_MAX_INPUT_ERROR = 327474u;

			internal const uint DOCPARSING_S_RESERVED2 = 327475u;

			internal const uint DOCPARSING_S_RESERVED3 = 327476u;

			internal const uint PRTH_E_UNSUPPORTED_ACE_TYPE = 2147810595u;

			internal const uint PRTH_E_PRIVILEGE_NOT_HELD = 2147810596u;

			internal const uint CTS_E_SOCIALINFOEXTRACTOR_OPERATOR_ERROR = 2147810597u;

			internal const uint CTS_E_ANALYTICSREPORTING_DATABASE_PROPERTY_UNREACHABLE = 2147810599u;

			internal const uint CTS_E_ANALYTICSREPORTING_DATABASE_SCHEMA_VERSION_PATCH = 2147810600u;

			internal const uint CTS_E_ANALYTICSREPORTING_DATABASE_SCHEMA_VERSION = 2147810601u;

			internal const uint CTS_E_EMPTY_FROM_URL_ERROR = 2147810602u;

			internal const uint CTS_E_INVALID_FROM_URL_ERROR = 2147810603u;

			internal const uint CTS_E_FAILED_TO_LOCATE_SSA_ERROR = 2147810604u;

			internal const uint CTS_E_LINKDB_UNAVAILABLE_ERROR = 2147810605u;

			internal const uint CTS_E_LINKDB_INSERT_ABORTED_ERROR = 2147810606u;

			internal const uint CTS_E_UNKNOWN_SSA_ERROR = 2147810607u;

			internal const uint CTS_E_FAILED_IN_CONTENT_PROCESSING_ENRICHMENT_SERVICE_ERROR = 2147810608u;

			internal const uint CTS_E_FAILED_IN_CONTENT_PROCESSING_ENRICHMENT_OPERATOR_ERROR = 2147810609u;

			internal const uint CTS_E_INDEXWRITER_OPERATOR_ERROR_COMPONENT_LEVEL = 2147810610u;

			internal const uint CTS_E_INDEXWRITER_OPERATOR_ERROR_ITEM_LEVEL = 2147810611u;

			internal const uint CTS_E_INDEXWRITER_OPERATOR_ERROR_CANNOT_DISTRIBUTE = 2147810612u;

			internal const uint CTS_E_INDEXWRITER_OPERATOR_ERROR_CALLBACK = 2147810613u;

			internal const uint PRTH_E_SHAREPOINT_VERSION_UPGRADE = 2147810614u;

			internal const uint CTS_E_PROCESSING_ERROR = 2147810615u;

			internal const uint CTS_E_URI_RETRIEVE_FAILED = 2147810616u;

			internal const uint CTS_E_INDEXSYSTEM_RETRIEVE_FAILED = 2147810617u;

			internal const uint PRTH_E_SHAREPOINT_EMPTY_RESPONSE = 2147810618u;

			internal const uint GTHR_E_MODIFY_OBJECT_NOT_ALLOWED_CONTINUOUS_CRAWL = 2147810619u;

			internal const uint CTS_E_ILLEGAL_ITEM_TRUNCATION = 2147810620u;

			internal const uint PRTH_E_COMM_ERROR = 2147750400u;

			internal const uint PRTH_E_OBJ_NOT_FOUND = 2147750401u;

			internal const uint PRTH_E_REQUEST_ERROR = 2147750402u;

			internal const uint PRTH_S_NOT_MODIFIED = 266755u;

			internal const uint PRTH_E_ACCESS_DENIED = 2147750405u;

			internal const uint PRTH_E_SERVER_ERROR = 2147750406u;

			internal const uint PRTH_E_NOT_REDIRECTED = 2147750407u;

			internal const uint PRTH_E_BAD_REQUEST = 2147750408u;

			internal const uint PRTH_E_HTTP_CANNOT_CONNECT = 2147750409u;

			internal const uint PRTH_S_ACL_IS_READ_EVERYONE = 266768u;

			internal const uint PRTH_E_ACL_IS_READ_NONE = 2147750417u;

			internal const uint PRTH_E_ACL_TOO_BIG = 2147750418u;

			internal const uint PRTH_S_NOT_ALL_PARTS = 266779u;

			internal const uint SrchPEOPLE_E_ACCESS_DENIED = 3221492252u;

			internal const uint SrchPEOPLE_E_ACCOUNT_EMPTY = 3221492253u;

			internal const uint PRTH_E_CLAIMS_COOKIE_EXPIRED = 2147750448u;

			internal const uint PRTH_E_UNEXPECTED_RESPONSE = 3221492273u;
		}

		internal const int E_FAIL = -2147467259;

		internal const int E_UNEXPECTED = -2147418113;

		internal const int E_ACCESSDENIED = -2147024891;

		internal const int ERROR_FILE_NOT_FOUND = -2147024894;

		internal const int ERROR_SEM_TIMEOUT = -2147024775;

		internal const int ERROR_SERVICE_DISABLED = -2147023838;

		internal const int E_HANDLE = -2147024890;

		internal const int IDS_MON_DEFAULT_ERROR = 264495;

		internal const int IDS_MON_ILLEGAL_PASSTHROUGH = 264496;

		internal const int IDS_MON_PARSE_ERR_1_PARAM = 264497;

		internal const int IDS_MON_PARSE_ERR_2_PARAM = 264498;

		internal const int IDS_MON_SEMI_COLON = 264499;

		internal const int IDS_MON_ORDINAL_OUT_OF_RANGE = 264500;

		internal const int IDS_MON_VIEW_NOT_DEFINED = 264501;

		internal const int IDS_MON_COLUMN_NOT_DEFINED = 264502;

		internal const int IDS_MON_BUILTIN_VIEW = 264503;

		internal const int IDS_MON_OUT_OF_MEMORY = 264504;

		internal const int IDS_MON_SELECT_STAR = 264505;

		internal const int IDS_MON_OR_NOT = 264506;

		internal const int IDS_MON_CANNOT_CONVERT = 264507;

		internal const int IDS_MON_OUT_OF_RANGE = 264508;

		internal const int IDS_MON_RELATIVE_INTERVAL = 264509;

		internal const int IDS_MON_NOT_COLUMN_OF_VIEW = 264510;

		internal const int IDS_MON_BUILTIN_PROPERTY = 264511;

		internal const int IDS_MON_WEIGHT_OUT_OF_RANGE = 264512;

		internal const int IDS_MON_MATCH_STRING = 264513;

		internal const int IDS_MON_PROPERTY_NAME_IN_VIEW = 264514;

		internal const int IDS_MON_VIEW_ALREADY_DEFINED = 264515;

		internal const int IDS_MON_INVALID_CATALOG = 264516;

		internal const int IDS_MON_INVALIDSELECT_COALESCE = 264517;

		internal const int IDS_MON_CANNOT_CAST = 264518;

		internal const int IDS_MON_DATE_OUT_OF_RANGE = 264519;

		internal const int srchTP_E_SQLDOWN = -2130575324;

		internal const int srchE_SQL_GENERIC_ERROR = -2146232060;

		internal const int srchE_HRESULT_ALL_ACCESS_PREVENT = -2130575247;

		internal const int srchTYPE_E_ELEMENTNOTFOUND = -2147319765;

		internal const int GTHR_E_OUTOFMEMORY = -2147024882;

		internal const int srchERROR_REQ_NOT_ACCEP = -2147024825;

		internal const int srchERROR_BAD_EXE_FORMAT = -2147024703;

		internal const int srchERROR_NO_UNICODE_TRANSLATION = -2147023783;

		internal const int srchERROR_LOGON_FAILURE = -2147023570;

		internal const int srchRPC_S_SERVER_TOO_BUSY = -2147023173;

		internal const int srchDB_E_ERRORSOCCURRED = -2147217887;

		internal const int QUERY_E_FAILED = -2147215872;

		internal const int QUERY_E_INVALIDQUERY = -2147215871;

		internal const int QUERY_E_INVALIDRESTRICTION = -2147215870;

		internal const int QUERY_E_INVALIDSORT = -2147215869;

		internal const int QUERY_E_INVALIDCATEGORIZE = -2147215868;

		internal const int QUERY_E_ALLNOISE = -2147215867;

		internal const int QUERY_E_TOOCOMPLEX = -2147215866;

		internal const int QUERY_E_TIMEDOUT = -2147215865;

		internal const int QUERY_E_DUPLICATE_OUTPUT_COLUMN = -2147215864;

		internal const int QUERY_E_INVALID_OUTPUT_COLUMN = -2147215863;

		internal const int QUERY_E_INVALID_DIRECTORY = -2147215862;

		internal const int QUERY_E_DIR_ON_REMOVABLE_DRIVE = -2147215861;

		internal const int QUERY_S_NO_QUERY = -2147215860;

		internal const int QUERY_E_ALLNOISE_AND_NO_RELDOC = -2147215859;

		internal const int QUERY_E_NO_RELDOC = -2147215858;

		internal const int QUERY_E_ALLNOISE_AND_NO_RELPROP = -2147215857;

		internal const int QUERY_E_NO_RELPROP = -2147215856;

		internal const int QUERY_E_REPEATED_RELDOC = -2147215855;

		internal const int QUERY_E_RELDOC_SYNTAX_NOT_SUPPORTED = -2147215854;

		internal const int QUERY_E_INVALID_DOCUMENT_IDENTIFIER = -2147215853;

		internal const int QUERY_E_INCORRECT_VERSION = -2147215852;

		internal const int QUERY_E_INVALIDSCOPE_COALESCE = -2147215851;

		internal const int QUERY_E_INVALIDSORT_COALESCE = -2147215850;

		internal const int QUERY_E_INVALIDCOALESCE = -2147215849;

		internal const int QUERY_E_UPGRADEINPROGRESS = -2147215848;

		internal const int QUERY_E_ALLEXCLUDEDTERMS = -2147215847;

		internal const int QUERY_E_QP_SWITCH_STRATEGY = -2147215846;

		internal const int QPLIST_E_CANT_OPEN_FILE = -2147215791;

		internal const int QPLIST_E_READ_ERROR = -2147215790;

		internal const int QPLIST_E_EXPECTING_NAME = -2147215789;

		internal const int QPLIST_E_EXPECTING_TYPE = -2147215788;

		internal const int QPLIST_E_UNRECOGNIZED_TYPE = -2147215787;

		internal const int QPLIST_E_EXPECTING_INTEGER = -2147215786;

		internal const int QPLIST_E_EXPECTING_CLOSE_PAREN = -2147215785;

		internal const int QPLIST_E_EXPECTING_GUID = -2147215784;

		internal const int QPLIST_E_BAD_GUID = -2147215783;

		internal const int QPLIST_E_EXPECTING_PROP_SPEC = -2147215782;

		internal const int QPLIST_E_CANT_SET_PROPERTY = -2147215781;

		internal const int QPLIST_E_DUPLICATE = -2147215780;

		internal const int QPLIST_E_VECTORBYREF_USED_ALONE = -2147215779;

		internal const int QPLIST_E_BYREF_USED_WITHOUT_PTRTYPE = -2147215778;

		internal const int QPARSE_E_UNEXPECTED_NOT = -2147215776;

		internal const int QPARSE_E_EXPECTING_INTEGER = -2147215775;

		internal const int QPARSE_E_EXPECTING_REAL = -2147215774;

		internal const int QPARSE_E_EXPECTING_DATE = -2147215773;

		internal const int QPARSE_E_EXPECTING_CURRENCY = -2147215772;

		internal const int QPARSE_E_EXPECTING_GUID = -2147215771;

		internal const int QPARSE_E_EXPECTING_BRACE = -2147215770;

		internal const int QPARSE_E_EXPECTING_PAREN = -2147215769;

		internal const int QPARSE_E_EXPECTING_PROPERTY = -2147215768;

		internal const int QPARSE_E_NOT_YET_IMPLEMENTED = -2147215767;

		internal const int QPARSE_E_EXPECTING_PHRASE = -2147215766;

		internal const int QPARSE_E_UNSUPPORTED_PROPERTY_TYPE = -2147215765;

		internal const int QPARSE_E_EXPECTING_REGEX = -2147215764;

		internal const int QPARSE_E_EXPECTING_REGEX_PROPERTY = -2147215763;

		internal const int QPARSE_E_INVALID_LITERAL = -2147215762;

		internal const int QPARSE_E_NO_SUCH_PROPERTY = -2147215761;

		internal const int QPARSE_E_EXPECTING_EOS = -2147215760;

		internal const int QPARSE_E_EXPECTING_COMMA = -2147215759;

		internal const int QPARSE_E_UNEXPECTED_EOS = -2147215758;

		internal const int QPARSE_E_WEIGHT_OUT_OF_RANGE = -2147215757;

		internal const int QPARSE_E_NO_SUCH_SORT_PROPERTY = -2147215756;

		internal const int QPARSE_E_INVALID_SORT_ORDER = -2147215755;

		internal const int QUTIL_E_CANT_CONVERT_VROOT = -2147215754;

		internal const int QPARSE_E_INVALID_GROUPING = -2147215753;

		internal const int QUTIL_E_INVALID_CODEPAGE = -1073473928;

		internal const int QPLIST_S_DUPLICATE = 267897;

		internal const int QPARSE_E_INVALID_QUERY = -2147215750;

		internal const int QPARSE_E_INVALID_RANKMETHOD = -2147215749;

		internal const int QPARSE_E_COERCE_OUT_OF_RANGE = -2147215748;

		internal const int QPARSE_E_NON_ASSOCIATIVE = -2147215747;

		internal const int QPARSE_E_THRESHOLD_OUT_OF_RANGE = -2147215746;

		internal const int QPARSE_E_WEIGHT_AFFECT_OUT_OF_RANGE = -2147215745;

		internal const int FDAEMON_W_WORDLISTFULL = 267904;

		internal const int FDAEMON_E_LOWRESOURCE = -2147215743;

		internal const int FDAEMON_E_FATALERROR = -2147215742;

		internal const int FDAEMON_E_PARTITIONDELETED = -2147215741;

		internal const int FDAEMON_E_CHANGEUPDATEFAILED = -2147215740;

		internal const int FDAEMON_W_EMPTYWORDLIST = 267909;

		internal const int FDAEMON_E_WORDLISTCOMMITFAILED = -2147215738;

		internal const int FDAEMON_E_NOWORDLIST = -2147215737;

		internal const int FDAEMON_E_TOOMANYFILTEREDBLOCKS = -2147215736;

		internal const int SEARCH_S_NOMOREHITS = 267936;

		internal const int SEARCH_E_NOMONIKER = -2147215711;

		internal const int SEARCH_E_NOREGION = -2147215710;

		internal const int FILTER_E_TOO_BIG = -2147215568;

		internal const int FILTER_S_PARTIAL_CONTENTSCAN_IMMEDIATE = 268081;

		internal const int FILTER_S_FULL_CONTENTSCAN_IMMEDIATE = 268082;

		internal const int FILTER_S_CONTENTSCAN_DELAYED = 268083;

		internal const int FILTER_E_CONTENTINDEXCORRUPT = -1073473740;

		internal const int FILTER_S_DISK_FULL = 268085;

		internal const int FILTER_E_ALREADY_OPEN = -2147215562;

		internal const int FILTER_E_UNREACHABLE = -2147215561;

		internal const int FILTER_E_IN_USE = -2147215560;

		internal const int FILTER_E_NOT_OPEN = -2147215559;

		internal const int FILTER_S_NO_PROPSETS = 268090;

		internal const int FILTER_E_NO_SUCH_PROPERTY = -2147215557;

		internal const int FILTER_S_NO_SECURITY_DESCRIPTOR = 268092;

		internal const int FILTER_E_OFFLINE = -2147215555;

		internal const int FILTER_E_PARTIALLY_FILTERED = -2147215554;

		internal const int WBREAK_E_END_OF_TEXT = -2147215488;

		internal const int LANGUAGE_S_LARGE_WORD = 268161;

		internal const int WBREAK_E_QUERY_ONLY = -2147215486;

		internal const int WBREAK_E_BUFFER_TOO_SMALL = -2147215485;

		internal const int LANGUAGE_E_DATABASE_NOT_FOUND = -2147215484;

		internal const int WBREAK_E_INIT_FAILED = -2147215483;

		internal const int PSINK_E_QUERY_ONLY = -2147215472;

		internal const int PSINK_E_INDEX_ONLY = -2147215471;

		internal const int PSINK_E_LARGE_ATTACHMENT = -2147215470;

		internal const int PSINK_S_LARGE_WORD = 268179;

		internal const int CI_CORRUPT_DATABASE = -1073473536;

		internal const int CI_CORRUPT_CATALOG = -1073473535;

		internal const int CI_INVALID_PARTITION = -1073473534;

		internal const int CI_INVALID_PRIORITY = -1073473533;

		internal const int CI_NO_STARTING_KEY = -1073473532;

		internal const int CI_OUT_OF_INDEX_IDS = -1073473531;

		internal const int CI_NO_CATALOG = -1073473530;

		internal const int CI_CORRUPT_FILTER_BUFFER = -1073473529;

		internal const int CI_INVALID_INDEX = -1073473528;

		internal const int CI_PROPSTORE_INCONSISTENCY = -1073473527;

		internal const int CI_E_ALREADY_INITIALIZED = -2147215350;

		internal const int CI_E_NOT_INITIALIZED = -2147215349;

		internal const int CI_E_BUFFERTOOSMALL = -2147215348;

		internal const int CI_E_PROPERTY_NOT_CACHED = -2147215347;

		internal const int CI_S_WORKID_DELETED = 268302;

		internal const int CI_E_INVALID_STATE = -2147215345;

		internal const int CI_E_FILTERING_DISABLED = -2147215344;

		internal const int CI_E_DISK_FULL = -2147215343;

		internal const int CI_E_SHUTDOWN = -2147215342;

		internal const int CI_E_WORKID_NOTVALID = -2147215341;

		internal const int CI_S_END_OF_ENUMERATION = 268308;

		internal const int CI_E_NOT_FOUND = -2147215339;

		internal const int CI_E_USE_DEFAULT_PID = -2147215338;

		internal const int CI_E_DUPLICATE_NOTIFICATION = -2147215337;

		internal const int CI_E_UPDATES_DISABLED = -2147215336;

		internal const int CI_E_INVALID_FLAGS_COMBINATION = -2147215335;

		internal const int CI_E_OUTOFSEQ_INCREMENT_DATA = -2147215334;

		internal const int CI_E_SHARING_VIOLATION = -2147215333;

		internal const int CI_E_LOGON_FAILURE = -2147215332;

		internal const int CI_E_NO_CATALOG = -2147215331;

		internal const int CI_E_STRANGE_PAGEORSECTOR_SIZE = -2147215330;

		internal const int CI_E_TIMEOUT = -2147215329;

		internal const int CI_E_NOT_RUNNING = -2147215328;

		internal const int CI_INCORRECT_VERSION = -1073473503;

		internal const int CI_E_ENUMERATION_STARTED = -1073473502;

		internal const int CI_E_PROPERTY_TOOLARGE = -1073473501;

		internal const int CI_E_CLIENT_FILTER_ABORT = -1073473500;

		internal const int CI_S_NO_DOCSTORE = 268325;

		internal const int CI_S_CAT_STOPPED = 268326;

		internal const int CI_E_CARDINALITY_MISMATCH = -2147215321;

		internal const int CI_E_CONFIG_DISK_FULL = -2147215320;

		internal const int CI_E_DISTRIBUTED_GROUPBY_UNSUPPORTED = -2147215319;

		internal const int CI_E_NO_AUXMETADATA = -2147215318;

		internal const int CI_S_CLIENT_REQUESTED_ABORT = 268331;

		internal const int CI_S_RETRY_DOCUMENT = 268332;

		internal const int CI_E_CORRUPT_FWIDX = -1073473491;

		internal const int CI_E_DIACRITIC_SETTINGS_DIFFER = -1073473490;

		internal const int CI_E_INVALID_THESAURUS_FILE = -1073473489;

		internal const int CI_E_THESAURUS_FILE_BOM_MISSING = -1073473488;

		internal const int CI_S_NEW_AUXMETADATA = 268337;

		internal const int CI_E_INVALID_RANKING_MODEL_XML = -1073473486;

		internal const int CI_E_NO_DEFAULT_RANKING_MODEL = -1073473485;

		internal const int CI_E_MORE_THAN_ONE_DEFAULT_RANKING_MODEL = -1073473484;

		internal const int CI_E_NONUNIQUE_RANKING_MODEL_ID = -1073473483;

		internal const int CI_E_WORD_IGNORED = -2147215306;

		internal const int CI_E_RANKING_MODEL_DOES_NOT_EXIST = -1073473481;

		internal const int FILTER_E_END_OF_CHUNKS = -2147215616;

		internal const int FILTER_E_NO_MORE_TEXT = -2147215615;

		internal const int FILTER_E_NO_MORE_VALUES = -2147215614;

		internal const int FILTER_E_ACCESS = -2147215613;

		internal const int FILTER_W_MONIKER_CLIPPED = 268036;

		internal const int FILTER_E_NO_TEXT = -2147215611;

		internal const int FILTER_E_NO_VALUES = -2147215610;

		internal const int FILTER_E_EMBEDDING_UNAVAILABLE = -2147215609;

		internal const int FILTER_E_LINK_UNAVAILABLE = -2147215608;

		internal const int FILTER_S_LAST_TEXT = 268041;

		internal const int FILTER_S_LAST_VALUES = 268042;

		internal const int FILTER_E_PASSWORD = -2147215605;

		internal const int FILTER_E_UNKNOWNFORMAT = -2147215604;

		internal const int FILTER_E_FLUSH_BUFFER = -2147215603;

		internal const int XML_E_NODEFAULTNS = -2147212800;

		internal const int XML_E_BADSXQL = -2147212799;

		internal const int XML_E_NOMORESXQLNAME = -2147212798;

		internal const int XML_E_BADCONFIG = -2147212797;

		internal const int XML_E_NONUNICODECONFIG = -2147212796;

		internal const int MSS_E_INVALIDAPPNAME = -2147213056;

		internal const int MSS_E_APPNOTFOUND = -2147213055;

		internal const int MSS_E_APPALREADYEXISTS = -2147213054;

		internal const int MSS_E_CATALOGNOTFOUND = -2147213053;

		internal const int MSS_E_CATALOGSTOPPING = -2147213052;

		internal const int NET_E_GENERAL = -2147220736;

		internal const int NET_E_DISCONNECTED = -2147220733;

		internal const int NET_E_INVALIDPARAMS = -2147220728;

		internal const int NET_E_OPERATIONINPROGRESS = -2147220727;

		internal const int SEC_E_INVALIDCONTEXT = -2147216381;

		internal const int SEC_E_INITFAILED = -2147216383;

		internal const int SEC_E_NOTINITIALIZED = -2147216382;

		internal const int SEC_E_ACCESSDENIED = -2147216129;

		internal const int DS_E_NOMOREDATA = -2147220480;

		internal const int DS_E_INVALIDDATASOURCE = -2147220479;

		internal const int DS_E_DATASOURCENOTAVAILABLE = -2147220478;

		internal const int DS_E_QUERYCANCELED = -2147220477;

		internal const int DS_E_UNKNOWNREQUEST = -2147220476;

		internal const int DS_E_BADREQUEST = -2147220475;

		internal const int DS_E_SERVERCAPACITY = -2147220474;

		internal const int DS_E_BADSEQUENCE = -2147220473;

		internal const int DS_E_MESSAGETOOLONG = -2147220472;

		internal const int DS_E_SERVERERROR = -2147220471;

		internal const int DS_E_CONFIGBAD = -2147220470;

		internal const int DS_E_CANNOTBACKUP = -2147220469;

		internal const int DS_E_DATANOTPRESENT = -2147220464;

		internal const int DS_E_SETSTATUSINPROGRESS = -2147220463;

		internal const int DS_E_DUPLICATEID = -2147220462;

		internal const int DS_E_TOOMANYDATASOURCES = -2147220461;

		internal const int DS_E_REGISTRY = -2147220460;

		internal const int DS_E_DATASOURCENOTDISABLED = -2147220459;

		internal const int DS_E_INVALIDTAGDB = -2147220458;

		internal const int DS_E_INVALIDCATALOGNAME = -2147220457;

		internal const int DS_E_CONFIGNOTRIGHTTYPE = -2147220456;

		internal const int DS_E_PROTOCOLVERSION = -2147220455;

		internal const int DS_E_ALREADYENABLED = -2147220454;

		internal const int DS_E_UNKNOWNPARAM = -2147220450;

		internal const int DS_E_BUFFERTOOSMALL = -2147220449;

		internal const int DS_E_PARAMOUTOFRANGE = -2147220448;

		internal const int DS_E_ALREADYDISABLED = -2147220447;

		internal const int DS_E_QUERYHUNG = -2147220446;

		internal const int DS_E_BADRESULT = -2147220445;

		internal const int DS_E_CANNOTWRITEREGISTRY = -2147220444;

		internal const int DS_E_SEARCHCATNAMECOLLISION = -2147220442;

		internal const int DS_E_PROPVERSIONMISMATCH = -2147220441;

		internal const int COLL_E_BADSEQUENCE = -2147220223;

		internal const int COLL_E_NOMOREDATA = -2147220222;

		internal const int COLL_E_INCOMPATIBLECOLUMNS = -2147220221;

		internal const int COLL_E_BUFFERTOOSMALL = -2147220220;

		internal const int COLL_E_BADRESULT = -2147220218;

		internal const int COLL_E_NOSORTCOLUMN = -2147220217;

		internal const int COLL_E_DUPLICATEDBID = -2147220216;

		internal const int COLL_E_TOOMANYMERGECOLUMNS = -2147220215;

		internal const int COLL_E_NODEFAULTCATALOG = -2147220214;

		internal const int COLL_E_MAXCONNEXCEEDED = -2147220213;

		internal const int CM_E_TOOMANYDATASERVERS = -2147219967;

		internal const int CM_E_TOOMANYDATASOURCES = -2147219966;

		internal const int CM_E_NOQUERYCONNECTIONS = -2147219965;

		internal const int CM_E_DATASOURCENOTAVAILABLE = -2147219964;

		internal const int CM_E_CONNECTIONTIMEOUT = -2147219963;

		internal const int CM_E_SERVERNOTFOUND = -2147219962;

		internal const int CM_S_NODATASERVERS = 263687;

		internal const int CM_E_REGISTRY = -2147219960;

		internal const int CM_E_INVALIDDATASOURCE = -2147219959;

		internal const int CM_E_TIMEOUT = -2147219958;

		internal const int CM_E_INSUFFICIENTBUFFER = -2147219957;

		internal const int QRY_E_QUERYSYNTAX = -2147219711;

		internal const int QRY_E_TYPEMISMATCH = -2147219710;

		internal const int QRY_E_UNHANDLEDTYPE = -2147219709;

		internal const int QRY_S_NOROWSFOUND = 263940;

		internal const int QRY_E_TOOMANYCOLUMNS = -2147219707;

		internal const int QRY_E_TOOMANYDATABASES = -2147219706;

		internal const int QRY_E_STARTHITTOBIG = -2147219705;

		internal const int QRY_E_TOOMANYQUERYTERMS = -2147219704;

		internal const int QRY_E_NODATASOURCES = -2147219703;

		internal const int QRY_E_TIMEOUT = -2147219702;

		internal const int QRY_E_COLUMNNOTSORTABLE = -2147219701;

		internal const int QRY_E_COLUMNNOTSEARCHABLE = -2147219700;

		internal const int QRY_E_INVALIDCOLUMN = -2147219699;

		internal const int QRY_E_QUERYCORRUPT = -2147219698;

		internal const int QRY_E_PREFIXWILDCARD = -2147219697;

		internal const int QRY_E_INFIXWILDCARD = -2147219696;

		internal const int QRY_E_WILDCARDPREFIXLENGTH = -2147219695;

		internal const int QRY_S_TERMIGNORED = 263954;

		internal const int QRY_E_ENGINEFAILED = -2147219693;

		internal const int QRY_E_SEARCHTOOBIG = -2147219692;

		internal const int QRY_E_NULLQUERY = -2147219691;

		internal const int QRY_S_INEXACTRESULTS = 263958;

		internal const int QRY_E_NOCOLUMNS = -2147219689;

		internal const int QRY_E_INVALIDSCOPES = -2147219688;

		internal const int QRY_E_INVALIDCATALOG = -2147219687;

		internal const int QRY_E_SCOPECARDINALIDY = -2147219686;

		internal const int QRY_E_UNEXPECTED = -2147219685;

		internal const int QRY_E_INVALIDPATH = -2147219684;

		internal const int QRY_E_LMNOTINITIALIZED = -2147219683;

		internal const int QRY_E_INVALIDINTERVAL = -2147219682;

		internal const int QRY_E_NOLOGMANAGER = -2147219681;

		internal const int SCHEMA_E_LOAD_SPECIAL = -2147218431;

		internal const int SCHEMA_E_FILENOTFOUND = -2147218430;

		internal const int SCHEMA_E_NESTEDTAG = -2147218429;

		internal const int SCHEMA_E_UNEXPECTEDTAG = -2147218428;

		internal const int SCHEMA_E_VERSIONMISMATCH = -2147218427;

		internal const int SCHEMA_E_CANNOTCREATEFILE = -2147218426;

		internal const int SCHEMA_E_CANNOTWRITEFILE = -2147218425;

		internal const int SCHEMA_E_EMPTYFILE = -2147218424;

		internal const int SCHEMA_E_INVALIDFILETYPE = -2147218423;

		internal const int SCHEMA_E_INVALIDDATATYPE = -2147218422;

		internal const int SCHEMA_E_CANNOTCREATENOISEWORDFILE = -2147218421;

		internal const int SCHEMA_E_ADDSTOPWORDS = -2147218420;

		internal const int SCHEMA_E_NAMEEXISTS = -2147218419;

		internal const int SCHEMA_E_INVALIDVALUE = -2147218418;

		internal const int SCHEMA_E_BADPROPSPEC = -2147218417;

		internal const int SCHEMA_E_NOMORECOLUMNS = -2147218416;

		internal const int SCHEMA_E_FILECHANGED = -2147218415;

		internal const int SCHEMA_E_BADCOLUMNNAME = -2147218414;

		internal const int SCHEMA_E_BADPROPPID = -2147218413;

		internal const int SCHEMA_E_BADATTRIBUTE = -2147218412;

		internal const int SCHEMA_E_BADFILENAME = -2147218411;

		internal const int SCHEMA_E_PROPEXISTS = -2147218410;

		internal const int SCHEMA_E_DUPLICATENOISE = -2147218409;

		internal const int GTHR_E_DUPLICATE_OBJECT = -2147218174;

		internal const int GTHR_E_UNABLE_TO_READ_REGISTRY = -2147218173;

		internal const int GTHR_E_ERROR_WRITING_REGISTRY = -2147218172;

		internal const int GTHR_E_ERROR_INITIALIZING_PERFMON = -2147218171;

		internal const int GTHR_E_ERROR_OBJECT_NOT_FOUND = -2147218170;

		internal const int GTHR_E_URL_EXCLUDED = -2147218169;

		internal const int GTHR_E_URL_EXCLUDED_DEPTH = -2147218168;

		internal const int GTHR_E_TENANT_EXCLUDED = -2147218167;

		internal const int GTHR_E_CONFIG_DUP_PROJECT = -2147218166;

		internal const int GTHR_E_CONFIG_DUP_EXTENSION = -2147218165;

		internal const int GTHR_E_START_ADDRESS_EXCLUDED = -2147218164;

		internal const int GTHR_E_DUPLICATE_URL = -2147218163;

		internal const int GTHR_E_TOO_MANY_PLUGINS = -2147218162;

		internal const int GTHR_E_INVALIDFUNCTION = -2147218161;

		internal const int GTHR_E_NOFILTERSINK = -2147218160;

		internal const int GTHR_E_FILTER_PROCESS_TERMINATED = -2147218159;

		internal const int GTHR_E_FILTER_INVALID_MESSAGE = -2147218158;

		internal const int GTHR_E_UNSUPPORTED_PROPERTY_TYPE = -2147218157;

		internal const int GTHR_E_NAME_TOO_LONG = -2147218156;

		internal const int GTHR_E_NO_IDENTITY = -2147218155;

		internal const int GTHR_E_FILTER_NOT_FOUND = -2147218154;

		internal const int GTHR_E_FILTER_NO_MORE_THREADS = -2147218153;

		internal const int GTHR_E_PRT_HNDLR_PROGID_MISSING = -2147218152;

		internal const int GTHR_E_FILTER_PROCESS_TERMINATED_QUOTA = -2147218151;

		internal const int GTHR_E_UNKNOWN_PROTOCOL = -2147218150;

		internal const int GTHR_E_PROJECT_NOT_INITIALIZED = -2147218149;

		internal const int GTHR_S_STATUS_CHANGE_IGNORED = 265500;

		internal const int GTHR_S_STATUS_END_CRAWL = 265501;

		internal const int GTHR_S_STATUS_RESET = 265502;

		internal const int GTHR_S_STATUS_THROTTLE = 265503;

		internal const int GTHR_S_STATUS_RESUME = 265504;

		internal const int GTHR_S_STATUS_PAUSE = 265505;

		internal const int GTHR_E_INVALID_PROJECT_NAME = -2147218142;

		internal const int GTHR_E_SHUTTING_DOWN = -2147218141;

		internal const int GTHR_S_END_STD_CHUNKS = 265508;

		internal const int GTHR_E_VALUE_NOT_AVAILABLE = -2147218139;

		internal const int GTHR_E_OUT_OF_DOC_ID = -2147218138;

		internal const int GTHR_E_NOTIFICATION_START_PAGE = -2147218137;

		internal const int GTHR_E_DUP_PROPERTY_MAPPING = -2147218134;

		internal const int GTHR_S_NO_CRAWL_SEEDS = 265515;

		internal const int GTHR_E_INVALID_ACCOUNT = -2147218132;

		internal const int GTHR_E_FILTER_INIT = -2147218130;

		internal const int GTHR_E_INVALID_ACCOUNT_SYNTAX = -2147218129;

		internal const int GTHR_S_CANNOT_FILTER = 265520;

		internal const int GTHR_E_PROXY_NAME = -2147218127;

		internal const int GTHR_E_SERVER_UNAVAILABLE = -2147218126;

		internal const int GTHR_S_STATUS_STOP = 265523;

		internal const int GTHR_E_INVALID_PATH = -2147218124;

		internal const int GTHR_E_FILTER_NO_CODEPAGE = -2147218123;

		internal const int GTHR_S_STATUS_START = 265526;

		internal const int GTHR_E_NO_PRTCLHNLR = -2147218121;

		internal const int GTHR_E_IE_OFFLINE = -2147218120;

		internal const int GTHR_E_BAD_FILTER_DAEMON = -2147218119;

		internal const int GTHR_E_INVALID_MAPPING = -2147218112;

		internal const int GTHR_E_USER_AGENT_NOT_SPECIFIED = -2147218111;

		internal const int GTHR_E_FROM_NOT_SPECIFIED = -2147218109;

		internal const int GTHR_E_INVALID_STREAM_LOGS_COUNT = -2147218108;

		internal const int GTHR_E_INVALID_EXTENSION = -2147218107;

		internal const int GTHR_E_INVALID_GROW_FACTOR = -2147218106;

		internal const int GTHR_E_INVALID_TIME_OUT = -2147218105;

		internal const int GTHR_E_INVALID_RETRIES = -2147218104;

		internal const int GTHR_E_INVALID_LOG_FILE_NAME = -2147218103;

		internal const int GTHR_E_INVALID_HOST_NAME = -2147218096;

		internal const int GTHR_E_INVALID_START_PAGE = -2147218095;

		internal const int GTHR_E_DUPLICATE_PROJECT = -2147218094;

		internal const int GTHR_E_INVALID_DIRECTORY = -2147218093;

		internal const int GTHR_E_FILTER_INTERRUPTED = -2147218092;

		internal const int GTHR_E_INVALID_PROXY_PORT = -2147218091;

		internal const int GTHR_S_CONFIG_HAS_ACCOUNTS = 265558;

		internal const int GTHR_E_SECRET_NOT_FOUND = -2147218089;

		internal const int GTHR_E_INVALID_PATH_EXPRESSION = -2147218088;

		internal const int GTHR_E_INVALID_START_PAGE_HOST = -2147218087;

		internal const int GTHR_E_INVALID_START_PAGE_PATH = -2147218080;

		internal const int GTHR_E_APPLICATION_NOT_FOUND = -2147218079;

		internal const int GTHR_E_CANNOT_REMOVE_PLUGINMGR = -2147218078;

		internal const int GTHR_E_INVALID_APPLICATION_NAME = -2147218077;

		internal const int GTHR_E_SQL_ACCESS_FAILED = -2147218076;

		internal const int GTHR_E_FILTER_FAULT = -2147218075;

		internal const int GTHR_E_NON_FIXED_DRIVE = -2147218074;

		internal const int GTHR_S_PROB_NOT_MODIFIED = 265575;

		internal const int GTHR_S_CRAWL_SCHEDULED = 265576;

		internal const int GTHR_S_TRANSACTION_IGNORED = 265577;

		internal const int GTHR_S_START_FILTER_FROM_PROTOCOL = 265578;

		internal const int GTHR_E_FILTER_SINGLE_THREADED = -2147218069;

		internal const int GTHR_S_BAD_FILE_LINK = 265580;

		internal const int GTHR_E_URL_UNIDENTIFIED = -2147218067;

		internal const int GTHR_S_NOT_ALL_PARTS = 265582;

		internal const int GTHR_E_FORCE_NOTIFICATION_RESET = -2147218065;

		internal const int GTHR_S_END_PROCESS_LOOP_NOTIFY_QUEUE = 265584;

		internal const int GTHR_S_START_FILTER_FROM_BODY = 265585;

		internal const int GTHR_E_CONTENT_ID_CONFLICT = -2147218062;

		internal const int GTHR_E_UNABLE_TO_READ_EXCHANGE_STORE = -2147218061;

		internal const int GTHR_E_RECOVERABLE_EXOLEDB_ERROR = -2147218060;

		internal const int GTHR_E_INVALID_CALL_FROM_WBREAKER = -2147218058;

		internal const int GTHR_E_PROPERTY_LIST_NOT_INITIALIZED = -2147218057;

		internal const int GTHR_S_MODIFIED_PARTS = 265592;

		internal const int GHTR_E_LOCAL_SERVER_UNAVAILABLE = -2147218055;

		internal const int GTHR_E_TIMEOUT = -2147218053;

		internal const int GTHR_E_BACKUPINPROGRESS = -2147218052;

		internal const int GTHR_S_STATUS_BACKUP = 265597;

		internal const int GTHR_E_RESTOREINPROGRESS = -2147218050;

		internal const int GTHR_S_STATUS_RESTORE = 265599;

		internal const int GTHR_S_RESTOREINFOUNAVAILABLE = 265600;

		internal const int GTHR_E_ANNOTATIONS_ALWAYS_ARE_ABORTED = -2147218047;

		internal const int GTHR_E_ANNOTATED_DOC_CAN_NOT_BE_SHORTCUT = -2147218046;

		internal const int GTHR_S_CRAWL_FULL = 265603;

		internal const int GTHR_S_CRAWL_INCREMENTAL = 265604;

		internal const int GTHR_S_CRAWL_ADAPTIVE = 265605;

		internal const int GTHR_E_NOTIFICATION_START_ADDRESS_INVALID = -2147218042;

		internal const int GTHR_E_NOTIFICATION_TYPE_NOT_SUPPORTED = -2147218041;

		internal const int GTHR_E_NOTIFICATION_FILE_SHARE_INFO_NOT_AVAILABLE = -2147218040;

		internal const int GTHR_E_NOTIFICATION_LOCAL_PATH_MUST_USE_FIXED_DRIVE = -2147218039;

		internal const int GHTR_E_INSUFFICIENT_DISK_SPACE = -2147218037;

		internal const int GTHR_E_ANNOTATION_PROPERTY_WRONG_TYPE = -2147218036;

		internal const int GTHR_E_INVALID_RESOURCE_ID = -2147218035;

		internal const int GTHR_E_NESTED_HIERARCHICAL_START_ADDRESSES = -2147218034;

		internal const int GTHR_S_SHORTCUT_NOT_CRAWLED_BY_CATALOG = 265615;

		internal const int GTHR_S_NO_INDEX = 265616;

		internal const int GTHR_S_NO_BACKUP_PERFORMED = 265617;

		internal const int GTHR_S_PAUSE_REASON_EXTERNAL = 265618;

		internal const int GTHR_S_PAUSE_REASON_UPGRADING = 265619;

		internal const int GTHR_S_PAUSE_REASON_BACKOFF = 265620;

		internal const int GTHR_E_RETRY = -2147218027;

		internal const int GTHR_E_JET_BACKUP_ERROR = -2147218026;

		internal const int GTHR_E_JET_RESTORE_ERROR = -2147218025;

		internal const int GTHR_E_BACKUP_WHILE_UPGRADING = -2147218024;

		internal const int GTHR_E_BACKUP_CORRUPT_INDEX = -2147218023;

		internal const int GTHR_S_OFFICE_CHILD = 265626;

		internal const int GTHR_E_PLUGIN_NOT_REGISTERED = -2147218021;

		internal const int GTHR_E_NOTIF_ACCESS_TOKEN_UPDATED = -2147218020;

		internal const int GTHR_E_DIRMON_NOT_INITIALZED = -2147218019;

		internal const int GTHR_E_NOTIF_BEING_REMOVED = -2147218018;

		internal const int GTHR_E_NOTIF_EXCESSIVE_THROUGHPUT = -2147218017;

		internal const int GTHR_E_INVALID_PATH_SPEC = -2147218016;

		internal const int GTHR_E_INSUFFICIENT_FEATURE_TERMS = -2147218015;

		internal const int GTHR_E_INSUFFICIENT_EXAMPLE_CATEGORIES = -2147218014;

		internal const int GTHR_E_INSUFFICIENT_EXAMPLE_DOCUMENTS = -2147218013;

		internal const int GTHR_E_AUTOCAT_UNEXPECTED = -2147218012;

		internal const int GTHR_E_SINGLE_THREADED_EMBEDDING = -2147218011;

		internal const int GTHR_S_CANNOT_WORDBREAK = 265638;

		internal const int GTHR_S_USE_MIME_FILTER = 265639;

		internal const int GTHR_E_BACKUP_DURING_IDX_UPDATE = -2147218008;

		internal const int GTHR_E_FOLDER_CRAWLED_BY_ANOTHER_WORKSPACE = -2147218007;

		internal const int GTHR_E_EMPTY_DACL = -2147218006;

		internal const int GTHR_E_OBJECT_NOT_VALID = -2147218005;

		internal const int GTHR_E_BACKUP_CREATE_DELETE_IN_PROGRESS = -2147218003;

		internal const int GTHR_E_CANNOT_ENABLE_CHECKPOINT = -2147218002;

		internal const int GTHR_E_SCOPES_EXCEEDED = -2147218001;

		internal const int GTHR_S_PROPERTIES_EXCEEDED = 1074007472;

		internal const int GTHR_E_RESTORE_PASSWORD_MISMATCH = -2147217999;

		internal const int GTHR_E_INVALID_START_ADDRESS = -2147217998;

		internal const int GTHR_S_PAUSE_REASON_PROFILE_IMPORT = 265651;

		internal const int GTHR_E_PIPE_NOT_CONNECTTED = -2147217996;

		internal const int GTHR_E_RESTORE_SYSTEMLOCALE_MISMATCH = -2147217995;

		internal const int GTHR_E_BACKUP_VALIDATION_FAIL = -2147217994;

		internal const int GTHR_S_CRAWL_DELETE = 265655;

		internal const int GTHR_E_COMMIT_LINKS_FAILED = -2147217992;

		internal const int GTHR_E_CONCURRENCY_VIOLATION = -2147217991;

		internal const int GTHR_E_UNABLE_TO_UPDATE = -2147217990;

		internal const int GTHR_S_PAUSE_REASON_PROPAGATION = 265660;

		internal const int GTHR_S_PAUSE_REASON_BACKUP = 265661;

		internal const int GTHR_S_PAUSE_REASON_UNRESPONSIVE_QUERY_SERVERS = 265662;

		internal const int GTHR_E_DISABLED = -2147217985;

		internal const int GTHR_S_PAUSE_MASTER_MERGE = 265664;

		internal const int GTHR_S_PAUSE_CRAWLS = 265665;

		internal const int GTHR_E_DELETE_OBJECT_NOT_ALLOWED = -2147217982;

		internal const int GTHR_E_MODIFY_OBJECT_NOT_ALLOWED = -2147217981;

		internal const int PRTH_E_OUTOFMEMORY = -2147217980;

		internal const int GTHR_E_OFFLINE_FILE_EXCLUDED = -2147217979;

		internal const int GTHR_E_LOG_REQUIRERECRAWL = -2147217978;

		internal const int GTHR_E_LOG_REMOVEFROMINDEX = -2147217977;

		internal const int GTHR_E_ACL_TOO_BIG = -2147217976;

		internal const int GTHR_E_FD_TIMEOUT = -2147217975;

		internal const int GTHR_S_OBJECT_MOVED = 265674;

		internal const int CONTENTPI_E_PIPELINE_GENERIC_PROCESSING_ERROR = -2147217973;

		internal const int CONTENTPI_E_PIPELINE_SUBMIT_ERROR = -2147217972;

		internal const int CONTENTPI_E_PIPELINE_TIMEOUT_ERROR = -2147217971;

		internal const int CONTENTPI_E_PIPELINE_GENERIC_PLUGIN_ERROR = -2147217970;

		internal const int AZUREPI_E_SUBMIT_ERROR = -2147217969;

		internal const int AZUREPI_E_INTERNAL_ERROR = -2147217968;

		internal const int AZUREPI_E_THROTTLING_ERROR = -2147217967;

		internal const int AZUREPI_E_DOCUMENT_TIMEOUT = -2147217966;

		internal const int AZUREPI_E_DOCUMENT_LOST = -2147217965;

		internal const int AZUREPI_E_DOCUMENT_FAILED = -2147217964;

		internal const int AZUREPI_E_ACCESS_DENIED = -2147217963;

		internal const int CONTENTPI_E_ACL_FAILED = -2147217962;

		internal const int AZUREPI_E_BAD_REQUEST = -2147217961;

		internal const int AZUREPI_E_REQUEST_ERROR = -2147217960;

		internal const int AZUREPI_E_OBJ_NOT_FOUND = -2147217959;

		internal const int AZUREPI_E_TIMEOUT = -2147217958;

		internal const int AZUREPI_E_NAME_NOT_RESOLVED = -2147217957;

		internal const int AZUREPI_E_COMM_ERROR = -2147217956;

		internal const int AZUREPI_E_DOCUMENT_CHECK_STATUS_FAILURE = -2147217955;

		internal const int AZUREPI_E_SERVICE_UNAVAILABLE = -2147217954;

		internal const int GTHR_E_INVALID_TENANTID = -2147217949;

		internal const int GTHR_E_HHCRAWLNOTALLOWED = -2147217948;

		internal const int GTHR_E_LINKNOTALLOWED = -2147217947;

		internal const int PRTH_E_STS_NODISPLAYURL = -2147217946;

		internal const int GTHR_E_CONTINUOUS_CRAWL_CANNOT_ENABLE = -2147217945;

		internal const int GTHR_E_CRAWLS_NOT_ALLOWED_TOO_MANY_ITEMS = -2147217942;

		internal const int GTHR_SF_WB_FAILED = -2147217941;

		internal const int GTHR_SF_DICT_FAILED = -2147217940;

		internal const int GTHR_SF_LANGID_FAILED = -2147217939;

		internal const int IDX_E_INVALIDTAG = -2147217151;

		internal const int IDX_E_METAFILE_CORRUPT = -2147217150;

		internal const int IDX_E_TOO_MANY_SEARCH_SERVERS = -2147217149;

		internal const int IDX_E_SEARCH_SERVER_ALREADY_EXISTS = -2147217148;

		internal const int IDX_E_BUILD_IN_PROGRESS = -2147217147;

		internal const int IDX_E_IDXLSTFILE_CORRUPT = -2147217146;

		internal const int IDX_E_REGISTRY_ENTRY = -2147217145;

		internal const int IDX_E_OBJECT_NOT_FOUND = -2147217144;

		internal const int IDX_E_SEARCH_SERVER_NOT_FOUND = -2147217143;

		internal const int IDX_E_WB_NOTFOUND = -2147217142;

		internal const int IDX_E_NOISELIST_NOTFOUND = -2147217141;

		internal const int IDX_E_STEMMER_NOTFOUND = -2147217140;

		internal const int IDX_E_PROP_STOPPED = -2147217139;

		internal const int IDX_E_DISKFULL = -2147217138;

		internal const int IDX_E_INVALID_INDEX = -2147217137;

		internal const int IDX_E_CORRUPT_INDEX = -2147217136;

		internal const int IDX_E_NO_BACKUP = -2147217135;

		internal const int IDX_E_PROPSTORE_INIT_FAILED = -2147217134;

		internal const int IDX_E_PROP_STATE_CORRUPT = -2147217133;

		internal const int IDX_S_NO_BUILD_IN_PROGRESS = 266516;

		internal const int IDX_S_SEARCH_SERVER_ALREADY_EXISTS = 266517;

		internal const int IDX_S_SEARCH_SERVER_DOES_NOT_EXIST = 266518;

		internal const int IDX_E_NOT_LOADED = -2147217129;

		internal const int IDX_E_PROP_MAJOR_VERSION_MISMATCH = -2147217128;

		internal const int IDX_E_PROP_MINOR_VERSION_MISMATCH = -2147217127;

		internal const int IDX_E_DSS_NOT_CONNECTED = -2147217126;

		internal const int IDX_E_DOCUMENT_ABORTED = -2147217125;

		internal const int IDX_E_CATALOG_DISMOUNTED = -2147217124;

		internal const int IDX_S_DSS_NOT_AVAILABLE = 266525;

		internal const int IDX_E_USE_DEFAULT_CONTENTCLASS = -2147217121;

		internal const int IDX_E_USE_APPGLOBAL_PROPTABLE = -2147217120;

		internal const int IDX_E_BACKUP_IN_PROGRESS = -2147217119;

		internal const int JPS_E_JET_ERR = -2147217025;

		internal const int JPS_S_DUPLICATE_DOC_DETECTED = 266624;

		internal const int JPS_E_CATALOG_DECSRIPTION_MISSING = -2147217023;

		internal const int JPS_E_MISSING_INFORMATION = -2147217022;

		internal const int JPS_E_INSUFFICIENT_VERSION_STORAGE = -2147217021;

		internal const int JPS_E_INSUFFICIENT_DATABASE_SESSIONS = -2147217020;

		internal const int JPS_E_INSUFFICIENT_DATABASE_RESOURCES = -2147217019;

		internal const int JPS_E_SCHEMA_ERROR = -2147217018;

		internal const int JPS_E_PROPAGATION_FILE = -2147217017;

		internal const int JPS_E_PROPAGATION_CORRUPTION = -2147217016;

		internal const int JPS_E_PROPAGATION_VERSION_MISMATCH = -2147217015;

		internal const int EXCI_E_NO_CONFIG = -2147216992;

		internal const int EXCI_E_INVALID_SERVER_CONFIG = -2147216991;

		internal const int EXCI_E_ACCESS_DENIED = -2147216990;

		internal const int EXCI_E_INVALID_EXCHANGE_SERVER = -2147216989;

		internal const int EXCI_E_BADCONFIG_OR_ACCESSDENIED = -2147216988;

		internal const int EXCI_E_WRONG_SERVER_OR_ACCT = -2147216987;

		internal const int EXCI_E_NOT_ADMIN_OR_WRONG_SITE = -2147216986;

		internal const int EXCI_E_NO_MAPI = -2147216985;

		internal const int EXCI_E_INVALID_ACCOUNT_INFO = -2147216984;

		internal const int PRTH_E_INTERNAL_ERROR = -2147216892;

		internal const int PRTH_S_MAX_GROWTH = 266761;

		internal const int PRTH_E_WININET = -2147216886;

		internal const int PRTH_E_RETRY = -2147216885;

		internal const int PRTH_S_MAX_DOWNLOAD = 266764;

		internal const int PRTH_E_MIME_EXCLUDED = -2147216883;

		internal const int PRTH_E_CANT_TRANSFORM_EXTERNAL_ACL = -2147216882;

		internal const int PRTH_E_CANT_TRANSFORM_DENIED_ACE = -2147216881;

		internal const int PRTH_E_NO_PROPERTY = -2147216877;

		internal const int PRTH_E_DATABASE_OPEN_ERROR = -2147216875;

		internal const int PRTH_E_OPLOCK_BROKEN = -2147216874;

		internal const int PRTH_E_LOAD_FAILED = -2147216873;

		internal const int PRTH_E_INIT_FAILED = -2147216872;

		internal const int PRTH_E_VOLUME_MOUNT_POINT = -2147216871;

		internal const int PRTH_E_TRUNCATED = -2147216870;

		internal const int PRTH_E_STS_INIT_SECURITY_FAILED = -2147216864;

		internal const int PRTH_E_NAME_NOT_RESOLVED = -2147216863;

		internal const int PRTH_E_STS_NEED_ADMIN_PRIVILEDGE = -2147216862;

		internal const int PRTH_E_HTTPS_CERTIFICATE_ERROR = -2147216861;

		internal const int PRTH_E_HTTPS_REQUIRE_CERTIFICATE = -2147216860;

		internal const int PRTH_S_USE_STS_V3 = 266789;

		internal const int GTHR_E_REGISTRY_BACKUP = -2147216858;

		internal const int GTHR_E_REGISTRY_RESTORE = -1073475033;

		internal const int GTHR_E_DATABASE_CONNECTION_STRING = -1073475032;

		internal const int GTHR_E_APPLICATION_NOT_ASSIGNED_TO_INDEXER = -1073475031;

		internal const int GTHR_E_INDEX_AND_QUERY_ROLES_OFFLINE = -2147216854;

		internal const int GTHR_E_REGISTRY_BACKUP_BLOB_VERSION_MISMATCH = -2147216853;

		internal const int GTHR_E_INVALID_APPLICATION_INDEX_LOCATION = -1073475028;

		internal const int GTHR_E_INDEXER_PROPERTY_UNREACHABLE = -1073475027;

		internal const int GTHR_E_METADATA_DATABASE_SCHEMA_VERSION = -1073475026;

		internal const int GTHR_E_METADATA_DATABASE_PROPERTY_UNREACHABLE = -1073475025;

		internal const int GTHR_E_LOCAL_GROUPS_EXPANSION_INTERNAL_ERROR = -2147216846;

		internal const int GTHR_E_GATHERER_DATABASE_SCHEMA_VERSION = -1073475021;

		internal const int GTHR_E_GATHERER_DATABASE_PROPERTY_UNREACHABLE = -1073475020;

		internal const int GTHR_E_ADMIN_DATABASE_SCHEMA_VERSION = -1073475019;

		internal const int GTHR_E_ADMIN_DATABASE_PROPERTY_UNREACHABLE = -1073475018;

		internal const int GTHR_E_CANNOT_CONNECT_TO_GATHERER_DATABASE = -2147216841;

		internal const int GTHR_E_CANNOT_CONNECT_TO_ADMIN_DATABASE = -2147216840;

		internal const int STS_NO_INDEX = 266810;

		internal const int CMDLINE_E_UNEXPECTED = -2147216127;

		internal const int CMDLINE_E_PAREN = -2147216126;

		internal const int CMDLINE_E_PARAM_SIZE = -2147216125;

		internal const int CMDLINE_E_NOT_INIT = -2147216124;

		internal const int CMDLINE_E_ALREADY_INIT = -2147216123;

		internal const int CMDLINE_E_NUM_PARAMS = -2147216122;

		internal const int SCRIPTPI_E_CHUNK_NOT_TEXT = -2147213312;

		internal const int SCRIPTPI_E_PID_NOT_NAME = -2147213311;

		internal const int SCRIPTPI_E_PID_NOT_NUMERIC = -2147213310;

		internal const int SCRIPTPI_E_CHUNK_NOT_VALUE = -2147213309;

		internal const int SCRIPTPI_E_CANNOT_ALTER_CHUNK = -2147213308;

		internal const int SCRIPTPI_E_ALREADY_COMPLETED = -2147213307;

		internal const int CTS_FAILED_TO_COMPUTE_RESULT_TYPE = -2147213306;

		internal const int CTS_INVALID_CHUNK_IN_SUMMARIZER = -2147213305;

		internal const int _MAPI_E_NO_SUPPORT = -2147221246;

		internal const int _MAPI_E_BAD_CHARWIDTH = -2147221245;

		internal const int _MAPI_E_STRING_TOO_LONG = -2147221243;

		internal const int _MAPI_E_UNKNOWN_FLAGS = -2147221242;

		internal const int _MAPI_E_INVALID_ENTRYID = -2147221241;

		internal const int _MAPI_E_INVALID_OBJECT = -2147221240;

		internal const int _MAPI_E_OBJECT_CHANGED = -2147221239;

		internal const int _MAPI_E_OBJECT_DELETED = -2147221238;

		internal const int _MAPI_E_BUSY = -2147221237;

		internal const int _MAPI_E_NOT_ENOUGH_DISK = -2147221235;

		internal const int _MAPI_E_NOT_ENOUGH_RESOURCES = -2147221234;

		internal const int _MAPI_E_NOT_FOUND = -2147221233;

		internal const int _MAPI_E_VERSION = -2147221232;

		internal const int _MAPI_E_LOGON_FAILED = -2147221231;

		internal const int _MAPI_E_SESSION_LIMIT = -2147221230;

		internal const int _MAPI_E_USER_CANCEL = -2147221229;

		internal const int _MAPI_E_UNABLE_TO_ABORT = -2147221228;

		internal const int _MAPI_E_NETWORK_ERROR = -2147221227;

		internal const int _MAPI_E_DISK_ERROR = -2147221226;

		internal const int _MAPI_E_TOO_COMPLEX = -2147221225;

		internal const int _MAPI_E_BAD_COLUMN = -2147221224;

		internal const int _MAPI_E_EXTENDED_ERROR = -2147221223;

		internal const int _MAPI_E_COMPUTED = -2147221222;

		internal const int _MAPI_E_CORRUPT_DATA = -2147221221;

		internal const int _MAPI_E_UNCONFIGURED = -2147221220;

		internal const int _MAPI_E_FAILONEPROVIDER = -2147221219;

		internal const int _MAPI_E_UNKNOWN_CPID = -2147221218;

		internal const int _MAPI_E_UNKNOWN_LCID = -2147221217;

		internal const int _MAPI_E_PASSWORD_CHANGE_REQUIRED = -2147221216;

		internal const int _MAPI_E_PASSWORD_EXPIRED = -2147221215;

		internal const int _MAPI_E_INVALID_WORKSTATION_ACCOUNT = -2147221214;

		internal const int _MAPI_E_INVALID_ACCESS_TIME = -2147221213;

		internal const int _MAPI_E_ACCOUNT_DISABLED = -2147221212;

		internal const int _MAPI_E_END_OF_SESSION = -2147220992;

		internal const int _MAPI_E_UNKNOWN_ENTRYID = -2147220991;

		internal const int _MAPI_E_MISSING_REQUIRED_COLUMN = -2147220990;

		internal const int _MAPI_W_NO_SERVICE = 262659;

		internal const int FLTRDMN_E_UNEXPECTED = -2147212287;

		internal const int FLTRDMN_E_QI_FILTER_FAILED = -2147212286;

		internal const int FLTRDMN_E_FILTER_INIT_FAILED = -2147212284;

		internal const int FLTRDMN_E_ENCRYPTED_DOCUMENT = -2147212283;

		internal const int FLTRDMN_E_CANNOT_DECRYPT_PASSWORD = -2147212282;

		internal const int OLEDB_BINDER_CUSTOM_ERROR = -2147212032;

		internal const int NOTESPH_E_UNEXPECTED_STATE = -2147211775;

		internal const int NOTESPH_S_IGNORE_ID = 271874;

		internal const int NOTESPH_E_UNSUPPORTED_CONTENT_FIELD_TYPE = -2147211773;

		internal const int NOTESPH_E_ITEM_NOT_FOUND = -2147211772;

		internal const int NOTESPH_E_SERVER_CONFIG = -2147211771;

		internal const int NOTESPH_E_ATTACHMENTS = -2147211770;

		internal const int NOTESPH_E_NO_NTID = -2147211769;

		internal const int NOTESPH_E_NOTESSETUP_ID_MAPPING_ERROR = -2147211767;

		internal const int NOTESPH_S_LISTKNOWNFIELDS = 271888;

		internal const int NOTESPH_E_FAIL = -2147211759;

		internal const int STS_XML_ERROR = -2147211758;

		internal const int STS_INTERNAL_ERROR = -2147211757;

		internal const int STS_ABORTXMLPARSE = -2147211756;

		internal const int SPS_INTERNAL_ERROR = -2147211755;

		internal const int STS_WS_ERROR = -2147211754;

		internal const int SPS_WS_ERROR = -2147211753;

		internal const int EXSTOREPH_E_UNEXPECTED = -2147211519;

		internal const int CERT_E_NOT_FOUND_OR_NO_PERMISSSION = -2147211263;

		internal const int SRCH_SCHEMA_CACHE_E_UNEXPECTED = -2147208447;

		internal const int CONTENT_SOURCE_E_PROPERTY_MAPPING_READ = -2147208191;

		internal const int CONTENT_SOURCE_E_UNEXPECTED_NULL_POINTER = -2147208190;

		internal const int CONTENT_SOURCE_E_PROPERTY_MAPPING_BAD_VECTOR_SIZE = -2147208189;

		internal const int CONTENT_SOURCE_E_CONTENT_CLASS_READ = -2147208188;

		internal const int CONTENT_SOURCE_E_UNEXPECTED_EXCEPTION = -2147208187;

		internal const int CONTENT_SOURCE_E_NULL_CONTENT_CLASS_BSTR = -2147208186;

		internal const int CONTENT_SOURCE_E_CONTENT_SOURCE_COLUMN_TYPE = -2147208185;

		internal const int CONTENT_SOURCE_E_OUT_OF_RANGE = -2147208184;

		internal const int CONTENT_SOURCE_E_NULL_URI = -2147208183;

		internal const int REXSPH_E_INVALID_CALL = -2147207936;

		internal const int REXSPH_S_REDIRECTED = 275713;

		internal const int REXSPH_E_REDIRECT_ON_SECURITY_UPDATE = -2147207934;

		internal const int REXSPH_E_MULTIPLE_REDIRECT = -2147207933;

		internal const int REXSPH_E_NO_PROPERTY_ON_ROW = -2147207932;

		internal const int REXSPH_E_TYPE_MISMATCH_ON_READ = -2147207931;

		internal const int REXSPH_E_UNEXPECTED_DATA_STATUS = -2147207930;

		internal const int REXSPH_E_UNKNOWN_DATA_TYPE = -2147207929;

		internal const int REXSPH_E_UNEXPECTED_FILTER_STATE = -2147207928;

		internal const int REXSPH_E_DUPLICATE_PROPERTY = -2147207927;

		internal const int PEOPLE_IMPORT_E_DBCONNFAIL = -2147205120;

		internal const int PEOPLE_IMPORT_NODSDEFINED = -2147205119;

		internal const int PEOPLE_IMPORT_E_FAILTOGETDSDEF = -2147205118;

		internal const int PEOPLE_IMPORT_NOMAPPINGDEFINED = -2147205117;

		internal const int PEOPLE_IMPORT_E_FAILTOGETDSMAPPING = -2147205116;

		internal const int PEOPLE_IMPORT_E_NOCASTINGSUPPORTED = -2147205114;

		internal const int PEOPLE_IMPORT_E_UPDATE_DIRSYNC_COOKIE = -2147205113;

		internal const int PEOPLE_IMPORT_E_DIRSYNC_ZERO_COOKIE = -2147205112;

		internal const int PEOPLE_IMPORT_E_LDAPPATH_TOOLONG = -2147205111;

		internal const int PEOPLE_IMPORT_E_CANONICALURL_TOOLONG = -2147205110;

		internal const int PEOPLE_IMPORT_E_USERNAME_NOTRESOLVED = -2147205109;

		internal const int PEOPLE_IMPORT_E_DC_NOT_AVAILABLE = -2147205108;

		internal const int PEOPLE_IMPORT_E_DOMAIN_DISCOVER_FAILED = -2147205107;

		internal const int PEOPLE_IMPORT_E_FAILTOGETLCID = -2147205106;

		internal const int PEOPLE_IMPORT_E_DOMAIN_REMOVED = -2147205105;

		internal const int PEOPLE_IMPORT_E_DIRSYNC_NOTREFRESHED = -2147205103;

		internal const int ANCHORPI_E_SHUTDOWN = -2147205102;

		internal const int ANCHORPI_E_PAUSED = -2147205101;

		internal const int ANCHORPI_E_SQL_RETURN_EMPTY_ROWSET = -2147205100;

		internal const int ANCHORPI_E_TARGET_DOCID_NOT_FOUND_IN_CACHE = -2147205099;

		internal const int ANCHORPI_S_READONLY = 278550;

		internal const int ANCHORPI_E_PLUGIN_NOT_INITIALIZED = -2147205097;

		internal const int GTHR_E_INDEXER_PLUGIN_NOT_FOUND = -2147205096;

		internal const int GTHR_S_CRAWL_EXISTS = 278553;

		internal const int PEOPLE_IMPORT_E_BDC_EXCEPTION = -2147205088;

		internal const int ANCHORPI_E_SQL_ERROR = -2147205087;

		internal const int SCOPES_E_UNSUPPORTED_VARIANT_TYPE = -2147204864;

		internal const int SCOPES_E_COULD_NOT_FIND_SCOPE_ID = -2147204863;

		internal const int SCOPES_E_COMPILATION_MISMATCH = -2147204862;

		internal const int ARPI_E_FLUSH_DATA_FAILED = -2147204608;

		internal const int ARPI_E_ROW_UPDATE_FAILED = -2147204607;

		internal const int ARPI_E_BULK_INSERT_FAILED = -2147204606;

		internal const int ARPI_E_DELETION_FAILED = -2147204605;

		internal const int FTE_E_CATALOG_ALREADY_MOUNTED = -2147207680;

		internal const int FTE_E_CATALOG_NOT_FOUND = -2147207679;

		internal const int FTE_E_SECRET_NOT_FOUND = -2147207678;

		internal const int FTE_E_PIPE_NOT_CONNECTED = -2147207677;

		internal const int FTE_E_ADMIN_BLOB_CORRUPT = -2147207676;

		internal const int FTE_E_FILTER_SINGLE_THREADED = -2147207675;

		internal const int FTE_E_ERROR_WRITING_REGISTRY = -2147207674;

		internal const int FTE_E_PROJECT_SHUTDOWN = -2147207673;

		internal const int FTE_E_PROJECT_NOT_INITALIZED = -2147207672;

		internal const int FTE_E_PIPE_DATA_CORRUPTED = -2147207671;

		internal const int FTE_E_URB_TOO_BIG = -2147207664;

		internal const int FTE_E_INVALID_DOCID = -2147207663;

		internal const int FTE_E_PAUSE_EXTERNAL = -2147207662;

		internal const int FTE_E_REJECTED_DUE_TO_PROJECT_STATUS = -2147207661;

		internal const int FTE_E_FD_DID_NOT_CONNECT = -2147207660;

		internal const int FTE_E_PROGID_REQUIRED = -2147207658;

		internal const int FTE_E_STATIC_THREAD_INVALID_ARGUMENTS = -2147207657;

		internal const int FTE_E_CATALOG_ALREADY_EXISTS = -2147207656;

		internal const int FTE_S_RESOURCES_STARTING_TO_GET_LOW = 275993;

		internal const int FTE_E_PATH_TOO_LONG = -2147207654;

		internal const int FTE_INVALID_ADMIN_CLIENT = -2147207653;

		internal const int FTE_E_COM_SIGNATURE_VALIDATION = -2147207652;

		internal const int FTE_E_AFFINITY_MASK = -2147207651;

		internal const int FTE_E_FD_OWNERSHIP_OBSOLETE = -2147207650;

		internal const int FTE_E_EXCEEDED_MAX_PLUGINS = -2147207647;

		internal const int FTE_S_BEYOND_QUOTA = 276002;

		internal const int FTE_E_DUPLICATE_OBJECT = -2147207644;

		internal const int FTE_S_REDUNDANT = 276005;

		internal const int FTE_E_REDUNDANT_TRAN_FAILURE = -2147207642;

		internal const int FTE_E_DEPENDENT_TRAN_FAILED_TO_PERSIST = -2147207641;

		internal const int FTE_E_FD_SHUTDOWN = -2147207640;

		internal const int FTE_E_CATALOG_DOES_NOT_EXIST = -2147207639;

		internal const int FTE_E_NO_PLUGINS = -2147207638;

		internal const int FTE_S_STATUS_CHANGE_REQUEST = 276011;

		internal const int FTE_E_BATCH_ABORTED = -2147207636;

		internal const int FTE_E_ANOTHER_STATUS_CHANGE_IS_ALREADY_ACTIVE = -2147207635;

		internal const int FTE_S_RESUME = 276014;

		internal const int FTE_E_NOT_PROCESSED_DUE_TO_PREVIOUS_ERRORS = -2147207633;

		internal const int FTE_E_FD_TIMEOUT = -2147207632;

		internal const int FTE_E_RESOURCE_SHUTDOWN = -2147207631;

		internal const int FTE_E_INVALID_PROPERTY = -2147207630;

		internal const int FTE_E_NO_MORE_PROPERTIES = -2147207629;

		internal const int FTE_E_UNKNOWN_PLUGIN = -2147207628;

		internal const int FTE_E_LIBRARY_NOT_LOADED = -2147207627;

		internal const int FTE_E_PERFMON_FULL = -2147207626;

		internal const int FTE_E_FAILED_TO_CREATE_ACCESSOR = -2147207625;

		internal const int FTE_E_INVALID_TYPE = -2147207624;

		internal const int FTE_E_OUT_OF_RANGE = -2147207623;

		internal const int FTE_E_CORRUPT_PROPERTY_STORE = -2147207622;

		internal const int FTE_E_PROPERTY_STORE_WORKID_NOTVALID = -2147207621;

		internal const int FTE_S_PROPERTY_STORE_END_OF_ENUMERATION = 276028;

		internal const int FTE_E_CORRUPT_GATHERER_HASH_MAP = -2147207619;

		internal const int FTE_E_KEY_NOT_CACHED = -2147207618;

		internal const int FTE_E_UPGRADE_INTERFACE_ALREADY_SHUTDOWN = -2147207617;

		internal const int FTE_E_UPGRADE_INTERFACE_ALREADY_INSTANTIATED = -2147207616;

		internal const int FTE_E_STACK_CORRUPTED = -2147207615;

		internal const int FTE_E_INVALID_PROG_ID = -2147207614;

		internal const int FTE_E_SERIAL_STREAM_CORRUPT = -2147207613;

		internal const int FTE_E_READONLY_CATALOG = -2147207612;

		internal const int FTE_E_PERF_NOT_LOADED = -2147207611;

		internal const int FTE_S_READONLY_CATALOG = 276038;

		internal const int FTE_E_RETRY_HUGE_DOC = -2147207608;

		internal const int FTE_E_UNKNOWN_FD_TYPE = -2147207607;

		internal const int FTE_E_DOC_TOO_HUGE = -2147207606;

		internal const int FTE_E_DATATYPE_MISALIGNMENT = -2147207605;

		internal const int FTE_E_ALREADY_INITIALIZED = -2147207604;

		internal const int FTE_E_FD_USED_TOO_MUCH_MEMORY = -2147207603;

		internal const int FTE_E_HIGH_MEMORY_PRESSURE = -2147207601;

		internal const int FTE_E_INVALID_ISOLATE_ERROR_BATCH = -2147207600;

		internal const int FTE_E_RETRY_SINGLE_DOC_PER_BATCH = -2147207599;

		internal const int FTE_E_INVALID_PROJECT_ID = -2147207598;

		internal const int FTE_E_FAILURE_TO_POST_SETCOMPLETION_STATUS = -2147207597;

		internal const int FTE_E_INVALID_CODEPAGE = -2147207596;

		internal const int FTE_E_FD_IDLE = -2147207595;

		internal const int FTE_E_FD_UNRESPONSIVE = -2147207594;

		internal const int FTE_S_TRY_TO_FLUSH = 276055;

		internal const int FTE_S_CATALOG_BLOB_MISMATCHED = 276056;

		internal const int FTE_S_PROPERTY_RESET = 276057;

		internal const int FTE_E_PROPAGATION_CONTINUOUS_MODE = -2147207584;

		internal const int FTE_E_STAGED_PROPAGATION_IN_PROGRESS = -2147207583;

		internal const int FTE_E_DUPLICATE_QUERY_SERVER_FOUND_IN_DATABASE = -2147207582;

		internal const int FTE_E_CONTINUOUS_PROPAGATION_PAUSED = -2147207581;

		internal const int FTE_E_NO_PROPAGATION = -2147207580;

		internal const int FTE_E_PROPAGATION_PAUSED_DUE_TO_ERROR = -2147207579;

		internal const int FTE_E_FIRST_PIPE_INSTANCE_ACCESS_DENIED = -2147207578;

		internal const int FTE_E_CB_OUT_OF_MEMORY = -2147169536;

		internal const int FTE_E_CB_CBID_OUT_OF_BOUND = -2147169535;

		internal const int FTE_E_CB_NOT_ENOUGH_AVAIL_PHY_MEM = -2147169534;

		internal const int FTE_E_CB_NOT_ENOUGH_OCC_BUFFER = -2147169533;

		internal const int FTE_E_CORRUPT_WORDLIST = -2147169532;

		internal const int FTE_E_FD_NO_IPERSIST_INTERFACE = -2147156736;

		internal const int FTE_E_FD_IFILTER_INIT_FAILED = -2147156735;

		internal const int FTE_E_FD_FAILED_TO_LOAD_IFILTER = -2147156734;

		internal const int FTE_E_FD_DOC_TIMEOUT = -2147156733;

		internal const int FTE_E_FD_NOISE_NO_TEXT_FILTER = -2147156730;

		internal const int FTE_E_FD_NOISE_NO_IPERSISTSTREAM_ON_TEXT_FILTER = -2147156729;

		internal const int FTE_E_FD_NOISE_TEXT_FILTER_LOAD_FAILED = -2147156728;

		internal const int FTE_E_FD_NOISE_TEXT_FILTER_INIT_FAILED = -2147156727;

		internal const int FTE_E_FD_OCCURRENCE_OVERFLOW = -2147156726;

		internal const int FTE_E_FD_FILTER_CAUSED_SHARING_VIOLATION = -2147156725;

		internal const int PRTH_S_USE_STS_V4 = 326924;

		internal const int STS_E_DELETE_V3 = -2147156723;

		internal const int PRTH_E_OBJ_NOT_EXIST = -2147156722;

		internal const int PRTH_E_STS_HTTPERROR = -2147156721;

		internal const int PRTH_E_STS_THROTTLED = -2147156720;

		internal const int PRTH_E_CF_CRAWLERROR = -2147156719;

		internal const int PRTH_E_STS_OBJMOVED = -2147156718;

		internal const int GTHR_E_ADMIN_DATABASE_SCHEMA_VERSION_PATCH = -2147156717;

		internal const int GTHR_E_GATHERER_DATABASE_SCHEMA_VERSION_PATCH = -2147156716;

		internal const int GTHR_E_METADATA_DATABASE_SCHEMA_VERSION_PATCH = -2147156715;

		internal const int GTHR_E_COMPONENT_SCHEMA_VERSION_ERROR = -2147156714;

		internal const int PRTH_S_USE_STS_V5 = 326935;

		internal const int GTHR_E_OUT_OF_ORDER_UPDATE = -2147156712;

		internal const int GTHR_E_ANONYMOUS_CRAWL_NOT_ALLOWED = -2147156711;

		internal const int GTHR_E_ALL_CRAWL_TARGETS_FAILED = -2147156710;

		internal const int CTS_E_LINKS_DATABASE_PROPERTY_UNREACHABLE = -2147156709;

		internal const int CTS_E_LINKS_DATABASE_SCHEMA_VERSION_PATCH = -2147156708;

		internal const int CTS_E_LINKS_DATABASE_SCHEMA_VERSION = -2147156707;

		internal const int GTHR_E_SAXXML_PARSING_ERROR = -2147156706;

		internal const int PRTH_E_SHAREPOINT_APPLICATION_ERROR = -2147156705;

		internal const int GTHR_E_NO_SECURITY_DESCRIPTOR = -2147156704;

		internal const int PRTH_E_GATEWAY_TIMEOUT = -2147156703;

		internal const int DOCPARSING_E_UNKNOWN_ERROR = -2147156448;

		internal const int DOCPARSING_E_UNSUPPORTED_FORMAT_ERROR = -2147156447;

		internal const int DOCPARSING_E_INPUT_ERROR = -2147156446;

		internal const int DOCPARSING_E_CONFIG_LOAD_ERROR = -2147156445;

		internal const int DOCPARSING_E_IFILTER_UNKNOWN_ERROR = -2147156444;

		internal const int DOCPARSING_E_TIMEOUT_ERROR = -2147156443;

		internal const int DOCPARSING_E_PDF_INIT_ERROR = -2147156442;

		internal const int DOCPARSING_E_HTML_INIT_ERROR = -2147156441;

		internal const int DOCPARSING_E_PLAINTEXT_INIT_ERROR = -2147156440;

		internal const int DOCPARSING_E_JPEG_INIT_ERROR = -2147156439;

		internal const int DOCPARSING_E_IFILTER_INIT_ERROR = -2147156438;

		internal const int DOCPARSING_E_WORD_INIT_ERROR = -2147156437;

		internal const int DOCPARSING_E_XML_INIT_ERROR = -2147156436;

		internal const int DOCPARSING_E_GIF_INIT_ERROR = -2147156435;

		internal const int DOCPARSING_E_POWERPOINT_INIT_ERROR = -2147156434;

		internal const int DOCPARSING_E_PDF_ERROR = -2147156433;

		internal const int DOCPARSING_E_HTMLERROR = -2147156432;

		internal const int DOCPARSING_E_PLAINTEXT_ERROR = -2147156431;

		internal const int DOCPARSING_E_JPEG_ERROR = -2147156430;

		internal const int DOCPARSING_E_IFILTER_ERROR = -2147156429;

		internal const int DOCPARSING_E_WORD_ERROR = -2147156428;

		internal const int DOCPARSING_E_XML_ERROR = -2147156427;

		internal const int DOCPARSING_E_GIF_ERROR = -2147156426;

		internal const int DOCPARSING_E_POWERPOINT_ERROR = -2147156425;

		internal const int DOCPARSING_E_PARSERSERVER_OUT_OF_MEMORY_ERROR = -2147156424;

		internal const int DOCPARSING_E_BAD_ENCODING_ERROR = -2147156423;

		internal const int DOCPARSING_E_MAX_OUTPUT_ERROR = -2147156422;

		internal const int DOCPARSING_E_INVALID_CHARS_ERROR = -2147156421;

		internal const int DOCPARSING_E_UNKNOWN_FORMAT_ERROR = -2147156420;

		internal const int DOCPARSING_E_FORMAT_DETECTION_ERROR = -2147156419;

		internal const int CTS_E_OPERATOR_TIMEOUT_ERROR = -2147156418;

		internal const int DOCPARSING_E_MALFORMED_FILE = -2147156417;

		internal const int DOCPARSING_S_UNSUPPORTED_FORMAT_ERROR = 327456;

		internal const int DOCPARSING_S_UNKNOWN_FORMAT_ERROR = 327457;

		internal const int DOCPARSING_S_BAD_ENCODING_ERROR = 327458;

		internal const int DOCPARSING_S_MAX_OUTPUT_ERROR = 327459;

		internal const int FILTER_S_FF_TOO_BIG = 327460;

		internal const int FILTER_S_FF_VERSION = 327461;

		internal const int FILTER_S_PASSWORD = 327462;

		internal const int DOCPARSING_S_PARTIALLY_PARSED = 327463;

		internal const int CTS_S_ITEM_TRUNCATED = 327464;

		internal const int DOCPARSING_S_PASSWORD_PROTECTED_FILE = 327465;

		internal const int DOCPARSING_S_ENCRYPTED_FILE = 327472;

		internal const int DOCPARSING_S_MALFORMED_FILE = 327473;

		internal const int DOCPARSING_S_MAX_INPUT_ERROR = 327474;

		internal const int DOCPARSING_S_RESERVED2 = 327475;

		internal const int DOCPARSING_S_RESERVED3 = 327476;

		internal const int PRTH_E_UNSUPPORTED_ACE_TYPE = -2147156701;

		internal const int PRTH_E_PRIVILEGE_NOT_HELD = -2147156700;

		internal const int CTS_E_SOCIALINFOEXTRACTOR_OPERATOR_ERROR = -2147156699;

		internal const int CTS_E_ANALYTICSREPORTING_DATABASE_PROPERTY_UNREACHABLE = -2147156697;

		internal const int CTS_E_ANALYTICSREPORTING_DATABASE_SCHEMA_VERSION_PATCH = -2147156696;

		internal const int CTS_E_ANALYTICSREPORTING_DATABASE_SCHEMA_VERSION = -2147156695;

		internal const int CTS_E_EMPTY_FROM_URL_ERROR = -2147156694;

		internal const int CTS_E_INVALID_FROM_URL_ERROR = -2147156693;

		internal const int CTS_E_FAILED_TO_LOCATE_SSA_ERROR = -2147156692;

		internal const int CTS_E_LINKDB_UNAVAILABLE_ERROR = -2147156691;

		internal const int CTS_E_LINKDB_INSERT_ABORTED_ERROR = -2147156690;

		internal const int CTS_E_UNKNOWN_SSA_ERROR = -2147156689;

		internal const int CTS_E_FAILED_IN_CONTENT_PROCESSING_ENRICHMENT_SERVICE_ERROR = -2147156688;

		internal const int CTS_E_FAILED_IN_CONTENT_PROCESSING_ENRICHMENT_OPERATOR_ERROR = -2147156687;

		internal const int CTS_E_INDEXWRITER_OPERATOR_ERROR_COMPONENT_LEVEL = -2147156686;

		internal const int CTS_E_INDEXWRITER_OPERATOR_ERROR_ITEM_LEVEL = -2147156685;

		internal const int CTS_E_INDEXWRITER_OPERATOR_ERROR_CANNOT_DISTRIBUTE = -2147156684;

		internal const int CTS_E_INDEXWRITER_OPERATOR_ERROR_CALLBACK = -2147156683;

		internal const int PRTH_E_SHAREPOINT_VERSION_UPGRADE = -2147156682;

		internal const int CTS_E_PROCESSING_ERROR = -2147156681;

		internal const int CTS_E_URI_RETRIEVE_FAILED = -2147156680;

		internal const int CTS_E_INDEXSYSTEM_RETRIEVE_FAILED = -2147156679;

		internal const int PRTH_E_SHAREPOINT_EMPTY_RESPONSE = -2147156678;

		internal const int GTHR_E_MODIFY_OBJECT_NOT_ALLOWED_CONTINUOUS_CRAWL = -2147156677;

		internal const int CTS_E_ILLEGAL_ITEM_TRUNCATION = -2147156676;

		internal const int PRTH_E_COMM_ERROR = -2147216896;

		internal const int PRTH_E_OBJ_NOT_FOUND = -2147216895;

		internal const int PRTH_E_REQUEST_ERROR = -2147216894;

		internal const int PRTH_S_NOT_MODIFIED = 266755;

		internal const int PRTH_E_ACCESS_DENIED = -2147216891;

		internal const int PRTH_E_SERVER_ERROR = -2147216890;

		internal const int PRTH_E_NOT_REDIRECTED = -2147216889;

		internal const int PRTH_E_BAD_REQUEST = -2147216888;

		internal const int PRTH_E_HTTP_CANNOT_CONNECT = -2147216887;

		internal const int PRTH_S_ACL_IS_READ_EVERYONE = 266768;

		internal const int PRTH_E_ACL_IS_READ_NONE = -2147216879;

		internal const int PRTH_E_ACL_TOO_BIG = -2147216878;

		internal const int PRTH_S_NOT_ALL_PARTS = 266779;

		internal const int SrchPEOPLE_E_ACCESS_DENIED = -1073475044;

		internal const int SrchPEOPLE_E_ACCOUNT_EMPTY = -1073475043;

		internal const int PRTH_E_CLAIMS_COOKIE_EXPIRED = -2147216848;

		internal const int PRTH_E_UNEXPECTED_RESPONSE = -1073475023;

		internal static int[] SQLMarkDeleteCodes = new int[8] { -2147024891, -2147218169, -2147218167, -2147218164, -2147156723, -2147156722, -2147216895, -2147216891 };

		internal static LocStringId[] SQLSuccessMessages = new LocStringId[1] { LocStringId.HR_4294700541 };

		internal static int[] SQLSuccessCodes = new int[1] { 266755 };

		internal static LocStringId[] SQLWarningMessages = new LocStringId[34]
		{
			LocStringId.HR_2147218169,
			LocStringId.HR_2147218168,
			LocStringId.HR_2147218167,
			LocStringId.HR_2147218164,
			LocStringId.HR_4294701776,
			LocStringId.HR_4294701714,
			LocStringId.HR_4294701680,
			LocStringId.HR_4294701670,
			LocStringId.HR_2147217977,
			LocStringId.HR_4294701622,
			LocStringId.HR_2147217949,
			LocStringId.HR_2147217948,
			LocStringId.HR_4294700535,
			LocStringId.HR_4294700532,
			LocStringId.HR_4294700486,
			LocStringId.HR_2147156723,
			LocStringId.HR_2147156722,
			LocStringId.HR_4294639840,
			LocStringId.HR_4294639839,
			LocStringId.HR_4294639838,
			LocStringId.HR_4294639837,
			LocStringId.HR_4294639836,
			LocStringId.HR_4294639835,
			LocStringId.HR_4294639834,
			LocStringId.HR_4294639833,
			LocStringId.HR_4294639832,
			LocStringId.HR_4294639831,
			LocStringId.HR_4294639824,
			LocStringId.HR_4294639823,
			LocStringId.HR_4294639822,
			LocStringId.HR_4294639821,
			LocStringId.HR_4294639820,
			LocStringId.HR_2147156682,
			LocStringId.HR_2147216848
		};

		internal static int[] SQLWarningCodes = new int[34]
		{
			-2147218169, -2147218168, -2147218167, -2147218164, 265520, 265582, 265616, 265626, -2147217977, 265674,
			-2147217949, -2147217948, 266761, 266764, 266810, -2147156723, -2147156722, 327456, 327457, 327458,
			327459, 327460, 327461, 327462, 327463, 327464, 327465, 327472, 327473, 327474,
			327475, 327476, -2147156682, -2147216848
		};

		internal static LocStringId[] SQLErrorMessages = new LocStringId[806]
		{
			LocStringId.HR_2130575324,
			LocStringId.HR_2146232060,
			LocStringId.HR_2130575247,
			LocStringId.HR_2147319765,
			LocStringId.HR_2147024882,
			LocStringId.HR_2147024825,
			LocStringId.HR_2147024703,
			LocStringId.HR_2147023783,
			LocStringId.HR_2147023570,
			LocStringId.HR_2147023173,
			LocStringId.HR_2147217887,
			LocStringId.HR_2147215872,
			LocStringId.HR_2147215871,
			LocStringId.HR_2147215870,
			LocStringId.HR_2147215869,
			LocStringId.HR_2147215868,
			LocStringId.HR_2147215867,
			LocStringId.HR_2147215866,
			LocStringId.HR_2147215865,
			LocStringId.HR_2147215864,
			LocStringId.HR_2147215863,
			LocStringId.HR_2147215862,
			LocStringId.HR_2147215861,
			LocStringId.HR_2147215860,
			LocStringId.HR_2147215859,
			LocStringId.HR_2147215858,
			LocStringId.HR_2147215857,
			LocStringId.HR_2147215856,
			LocStringId.HR_2147215855,
			LocStringId.HR_2147215854,
			LocStringId.HR_2147215853,
			LocStringId.HR_2147215852,
			LocStringId.HR_2147215851,
			LocStringId.HR_2147215850,
			LocStringId.HR_2147215849,
			LocStringId.HR_2147215848,
			LocStringId.HR_2147215847,
			LocStringId.HR_2147215846,
			LocStringId.HR_2147215791,
			LocStringId.HR_2147215790,
			LocStringId.HR_2147215789,
			LocStringId.HR_2147215788,
			LocStringId.HR_2147215787,
			LocStringId.HR_2147215786,
			LocStringId.HR_2147215785,
			LocStringId.HR_2147215784,
			LocStringId.HR_2147215783,
			LocStringId.HR_2147215782,
			LocStringId.HR_2147215781,
			LocStringId.HR_2147215780,
			LocStringId.HR_2147215779,
			LocStringId.HR_2147215778,
			LocStringId.HR_2147215776,
			LocStringId.HR_2147215775,
			LocStringId.HR_2147215774,
			LocStringId.HR_2147215773,
			LocStringId.HR_2147215772,
			LocStringId.HR_2147215771,
			LocStringId.HR_2147215770,
			LocStringId.HR_2147215769,
			LocStringId.HR_2147215768,
			LocStringId.HR_2147215767,
			LocStringId.HR_2147215766,
			LocStringId.HR_2147215765,
			LocStringId.HR_2147215764,
			LocStringId.HR_2147215763,
			LocStringId.HR_2147215762,
			LocStringId.HR_2147215761,
			LocStringId.HR_2147215760,
			LocStringId.HR_2147215759,
			LocStringId.HR_2147215758,
			LocStringId.HR_2147215757,
			LocStringId.HR_2147215756,
			LocStringId.HR_2147215755,
			LocStringId.HR_2147215754,
			LocStringId.HR_2147215753,
			LocStringId.HR_1073473928,
			LocStringId.HR_2147215750,
			LocStringId.HR_2147215749,
			LocStringId.HR_2147215748,
			LocStringId.HR_2147215747,
			LocStringId.HR_2147215746,
			LocStringId.HR_2147215745,
			LocStringId.HR_2147215743,
			LocStringId.HR_2147215742,
			LocStringId.HR_2147215741,
			LocStringId.HR_2147215740,
			LocStringId.HR_2147215738,
			LocStringId.HR_2147215737,
			LocStringId.HR_2147215736,
			LocStringId.HR_2147215711,
			LocStringId.HR_2147215710,
			LocStringId.HR_2147215568,
			LocStringId.HR_1073473740,
			LocStringId.HR_2147215562,
			LocStringId.HR_2147215561,
			LocStringId.HR_2147215560,
			LocStringId.HR_2147215559,
			LocStringId.HR_2147215557,
			LocStringId.HR_2147215555,
			LocStringId.HR_2147215554,
			LocStringId.HR_2147215488,
			LocStringId.HR_2147215486,
			LocStringId.HR_2147215485,
			LocStringId.HR_2147215484,
			LocStringId.HR_2147215483,
			LocStringId.HR_2147215472,
			LocStringId.HR_2147215471,
			LocStringId.HR_2147215470,
			LocStringId.HR_1073473536,
			LocStringId.HR_1073473535,
			LocStringId.HR_1073473534,
			LocStringId.HR_1073473533,
			LocStringId.HR_1073473532,
			LocStringId.HR_1073473531,
			LocStringId.HR_1073473530,
			LocStringId.HR_1073473529,
			LocStringId.HR_1073473528,
			LocStringId.HR_1073473527,
			LocStringId.HR_2147215350,
			LocStringId.HR_2147215349,
			LocStringId.HR_2147215348,
			LocStringId.HR_2147215347,
			LocStringId.HR_2147215345,
			LocStringId.HR_2147215344,
			LocStringId.HR_2147215343,
			LocStringId.HR_2147215342,
			LocStringId.HR_2147215341,
			LocStringId.HR_2147215339,
			LocStringId.HR_2147215338,
			LocStringId.HR_2147215337,
			LocStringId.HR_2147215336,
			LocStringId.HR_2147215335,
			LocStringId.HR_2147215334,
			LocStringId.HR_2147215333,
			LocStringId.HR_2147215332,
			LocStringId.HR_2147215331,
			LocStringId.HR_2147215330,
			LocStringId.HR_2147215329,
			LocStringId.HR_2147215328,
			LocStringId.HR_1073473503,
			LocStringId.HR_1073473502,
			LocStringId.HR_1073473501,
			LocStringId.HR_1073473500,
			LocStringId.HR_2147215321,
			LocStringId.HR_2147215320,
			LocStringId.HR_2147215319,
			LocStringId.HR_2147215318,
			LocStringId.HR_1073473491,
			LocStringId.HR_1073473490,
			LocStringId.HR_1073473489,
			LocStringId.HR_1073473488,
			LocStringId.HR_1073473486,
			LocStringId.HR_1073473485,
			LocStringId.HR_1073473484,
			LocStringId.HR_1073473483,
			LocStringId.HR_1073473481,
			LocStringId.HR_2147215616,
			LocStringId.HR_2147215615,
			LocStringId.HR_2147215614,
			LocStringId.HR_2147215613,
			LocStringId.HR_2147215611,
			LocStringId.HR_2147215610,
			LocStringId.HR_2147215609,
			LocStringId.HR_2147215608,
			LocStringId.HR_2147215605,
			LocStringId.HR_2147215604,
			LocStringId.HR_2147215603,
			LocStringId.HR_2147212800,
			LocStringId.HR_2147212799,
			LocStringId.HR_2147212798,
			LocStringId.HR_2147212797,
			LocStringId.HR_2147212796,
			LocStringId.HR_2147213056,
			LocStringId.HR_2147213055,
			LocStringId.HR_2147213054,
			LocStringId.HR_2147213053,
			LocStringId.HR_2147213052,
			LocStringId.HR_2147220736,
			LocStringId.HR_2147220733,
			LocStringId.HR_2147220728,
			LocStringId.HR_2147220727,
			LocStringId.HR_2147216381,
			LocStringId.HR_2147216383,
			LocStringId.HR_2147216382,
			LocStringId.HR_2147216129,
			LocStringId.HR_2147220480,
			LocStringId.HR_2147220479,
			LocStringId.HR_2147220478,
			LocStringId.HR_2147220477,
			LocStringId.HR_2147220476,
			LocStringId.HR_2147220475,
			LocStringId.HR_2147220474,
			LocStringId.HR_2147220473,
			LocStringId.HR_2147220472,
			LocStringId.HR_2147220471,
			LocStringId.HR_2147220470,
			LocStringId.HR_2147220469,
			LocStringId.HR_2147220464,
			LocStringId.HR_2147220463,
			LocStringId.HR_2147220462,
			LocStringId.HR_2147220461,
			LocStringId.HR_2147220460,
			LocStringId.HR_2147220459,
			LocStringId.HR_2147220458,
			LocStringId.HR_2147220457,
			LocStringId.HR_2147220456,
			LocStringId.HR_2147220455,
			LocStringId.HR_2147220454,
			LocStringId.HR_2147220450,
			LocStringId.HR_2147220449,
			LocStringId.HR_2147220448,
			LocStringId.HR_2147220447,
			LocStringId.HR_2147220446,
			LocStringId.HR_2147220445,
			LocStringId.HR_2147220444,
			LocStringId.HR_2147220442,
			LocStringId.HR_2147220441,
			LocStringId.HR_2147220223,
			LocStringId.HR_2147220222,
			LocStringId.HR_2147220221,
			LocStringId.HR_2147220220,
			LocStringId.HR_2147220218,
			LocStringId.HR_2147220217,
			LocStringId.HR_2147220216,
			LocStringId.HR_2147220215,
			LocStringId.HR_2147220214,
			LocStringId.HR_2147220213,
			LocStringId.HR_2147219967,
			LocStringId.HR_2147219966,
			LocStringId.HR_2147219965,
			LocStringId.HR_2147219964,
			LocStringId.HR_2147219963,
			LocStringId.HR_2147219962,
			LocStringId.HR_2147219960,
			LocStringId.HR_2147219959,
			LocStringId.HR_2147219958,
			LocStringId.HR_2147219957,
			LocStringId.HR_2147219711,
			LocStringId.HR_2147219710,
			LocStringId.HR_2147219709,
			LocStringId.HR_2147219707,
			LocStringId.HR_2147219706,
			LocStringId.HR_2147219705,
			LocStringId.HR_2147219704,
			LocStringId.HR_2147219703,
			LocStringId.HR_2147219702,
			LocStringId.HR_2147219701,
			LocStringId.HR_2147219700,
			LocStringId.HR_2147219699,
			LocStringId.HR_2147219698,
			LocStringId.HR_2147219697,
			LocStringId.HR_2147219696,
			LocStringId.HR_2147219695,
			LocStringId.HR_2147219693,
			LocStringId.HR_2147219692,
			LocStringId.HR_2147219691,
			LocStringId.HR_2147219689,
			LocStringId.HR_2147219688,
			LocStringId.HR_2147219687,
			LocStringId.HR_2147219686,
			LocStringId.HR_2147219685,
			LocStringId.HR_2147219684,
			LocStringId.HR_2147219683,
			LocStringId.HR_2147219682,
			LocStringId.HR_2147219681,
			LocStringId.HR_2147218431,
			LocStringId.HR_2147218430,
			LocStringId.HR_2147218429,
			LocStringId.HR_2147218428,
			LocStringId.HR_2147218427,
			LocStringId.HR_2147218426,
			LocStringId.HR_2147218425,
			LocStringId.HR_2147218424,
			LocStringId.HR_2147218423,
			LocStringId.HR_2147218422,
			LocStringId.HR_2147218421,
			LocStringId.HR_2147218420,
			LocStringId.HR_2147218419,
			LocStringId.HR_2147218418,
			LocStringId.HR_2147218417,
			LocStringId.HR_2147218416,
			LocStringId.HR_2147218415,
			LocStringId.HR_2147218414,
			LocStringId.HR_2147218413,
			LocStringId.HR_2147218412,
			LocStringId.HR_2147218411,
			LocStringId.HR_2147218410,
			LocStringId.HR_2147218409,
			LocStringId.HR_2147218174,
			LocStringId.HR_2147218173,
			LocStringId.HR_2147218172,
			LocStringId.HR_2147218171,
			LocStringId.HR_2147218170,
			LocStringId.HR_2147218166,
			LocStringId.HR_2147218165,
			LocStringId.HR_2147218163,
			LocStringId.HR_2147218162,
			LocStringId.HR_2147218161,
			LocStringId.HR_2147218160,
			LocStringId.HR_2147218159,
			LocStringId.HR_2147218158,
			LocStringId.HR_2147218157,
			LocStringId.HR_2147218156,
			LocStringId.HR_2147218155,
			LocStringId.HR_2147218154,
			LocStringId.HR_2147218153,
			LocStringId.HR_2147218152,
			LocStringId.HR_2147218151,
			LocStringId.HR_2147218150,
			LocStringId.HR_2147218149,
			LocStringId.HR_2147218142,
			LocStringId.HR_2147218141,
			LocStringId.HR_2147218139,
			LocStringId.HR_2147218138,
			LocStringId.HR_2147218137,
			LocStringId.HR_2147218134,
			LocStringId.HR_2147218132,
			LocStringId.HR_2147218130,
			LocStringId.HR_2147218129,
			LocStringId.HR_2147218127,
			LocStringId.HR_2147218126,
			LocStringId.HR_2147218124,
			LocStringId.HR_2147218123,
			LocStringId.HR_2147218121,
			LocStringId.HR_2147218120,
			LocStringId.HR_2147218119,
			LocStringId.HR_2147218112,
			LocStringId.HR_2147218111,
			LocStringId.HR_2147218109,
			LocStringId.HR_2147218108,
			LocStringId.HR_2147218107,
			LocStringId.HR_2147218106,
			LocStringId.HR_2147218105,
			LocStringId.HR_2147218104,
			LocStringId.HR_2147218103,
			LocStringId.HR_2147218096,
			LocStringId.HR_2147218095,
			LocStringId.HR_2147218094,
			LocStringId.HR_2147218093,
			LocStringId.HR_2147218092,
			LocStringId.HR_2147218091,
			LocStringId.HR_2147218089,
			LocStringId.HR_2147218088,
			LocStringId.HR_2147218087,
			LocStringId.HR_2147218080,
			LocStringId.HR_2147218079,
			LocStringId.HR_2147218078,
			LocStringId.HR_2147218077,
			LocStringId.HR_2147218076,
			LocStringId.HR_2147218075,
			LocStringId.HR_2147218074,
			LocStringId.HR_2147218069,
			LocStringId.HR_2147218067,
			LocStringId.HR_2147218065,
			LocStringId.HR_2147218062,
			LocStringId.HR_2147218061,
			LocStringId.HR_2147218060,
			LocStringId.HR_2147218058,
			LocStringId.HR_2147218057,
			LocStringId.HR_2147218055,
			LocStringId.HR_2147218053,
			LocStringId.HR_2147218052,
			LocStringId.HR_2147218050,
			LocStringId.HR_2147218047,
			LocStringId.HR_2147218046,
			LocStringId.HR_2147218042,
			LocStringId.HR_2147218041,
			LocStringId.HR_2147218040,
			LocStringId.HR_2147218039,
			LocStringId.HR_2147218037,
			LocStringId.HR_2147218036,
			LocStringId.HR_2147218035,
			LocStringId.HR_2147218034,
			LocStringId.HR_2147218027,
			LocStringId.HR_2147218026,
			LocStringId.HR_2147218025,
			LocStringId.HR_2147218024,
			LocStringId.HR_2147218023,
			LocStringId.HR_2147218021,
			LocStringId.HR_2147218020,
			LocStringId.HR_2147218019,
			LocStringId.HR_2147218018,
			LocStringId.HR_2147218017,
			LocStringId.HR_2147218016,
			LocStringId.HR_2147218015,
			LocStringId.HR_2147218014,
			LocStringId.HR_2147218013,
			LocStringId.HR_2147218012,
			LocStringId.HR_2147218011,
			LocStringId.HR_2147218008,
			LocStringId.HR_2147218006,
			LocStringId.HR_2147218005,
			LocStringId.HR_2147218003,
			LocStringId.HR_2147218002,
			LocStringId.HR_2147218001,
			LocStringId.HR_3220959824,
			LocStringId.HR_2147217999,
			LocStringId.HR_2147217998,
			LocStringId.HR_2147217996,
			LocStringId.HR_2147217995,
			LocStringId.HR_2147217994,
			LocStringId.HR_2147217992,
			LocStringId.HR_2147217991,
			LocStringId.HR_2147217990,
			LocStringId.HR_2147217985,
			LocStringId.HR_2147217980,
			LocStringId.HR_2147217979,
			LocStringId.HR_2147217978,
			LocStringId.HR_2147217976,
			LocStringId.HR_2147217975,
			LocStringId.HR_2147217973,
			LocStringId.HR_2147217972,
			LocStringId.HR_2147217971,
			LocStringId.HR_2147217970,
			LocStringId.HR_2147217969,
			LocStringId.HR_2147217968,
			LocStringId.HR_2147217967,
			LocStringId.HR_2147217966,
			LocStringId.HR_2147217965,
			LocStringId.HR_2147217964,
			LocStringId.HR_2147217963,
			LocStringId.HR_2147217962,
			LocStringId.HR_2147217961,
			LocStringId.HR_2147217960,
			LocStringId.HR_2147217959,
			LocStringId.HR_2147217958,
			LocStringId.HR_2147217957,
			LocStringId.HR_2147217956,
			LocStringId.HR_2147217955,
			LocStringId.HR_2147217954,
			LocStringId.HR_2147217947,
			LocStringId.HR_2147217946,
			LocStringId.HR_2147217945,
			LocStringId.HR_2147217941,
			LocStringId.HR_2147217940,
			LocStringId.HR_2147217939,
			LocStringId.HR_2147217151,
			LocStringId.HR_2147217150,
			LocStringId.HR_2147217149,
			LocStringId.HR_2147217148,
			LocStringId.HR_2147217147,
			LocStringId.HR_2147217146,
			LocStringId.HR_2147217145,
			LocStringId.HR_2147217144,
			LocStringId.HR_2147217143,
			LocStringId.HR_2147217142,
			LocStringId.HR_2147217141,
			LocStringId.HR_2147217140,
			LocStringId.HR_2147217139,
			LocStringId.HR_2147217138,
			LocStringId.HR_2147217137,
			LocStringId.HR_2147217136,
			LocStringId.HR_2147217135,
			LocStringId.HR_2147217134,
			LocStringId.HR_2147217133,
			LocStringId.HR_2147217129,
			LocStringId.HR_2147217128,
			LocStringId.HR_2147217127,
			LocStringId.HR_2147217126,
			LocStringId.HR_2147217125,
			LocStringId.HR_2147217124,
			LocStringId.HR_2147217121,
			LocStringId.HR_2147217120,
			LocStringId.HR_2147217119,
			LocStringId.HR_2147217025,
			LocStringId.HR_2147217023,
			LocStringId.HR_2147217022,
			LocStringId.HR_2147217021,
			LocStringId.HR_2147217020,
			LocStringId.HR_2147217019,
			LocStringId.HR_2147217018,
			LocStringId.HR_2147217017,
			LocStringId.HR_2147217016,
			LocStringId.HR_2147217015,
			LocStringId.HR_2147216992,
			LocStringId.HR_2147216991,
			LocStringId.HR_2147216990,
			LocStringId.HR_2147216989,
			LocStringId.HR_2147216988,
			LocStringId.HR_2147216987,
			LocStringId.HR_2147216986,
			LocStringId.HR_2147216985,
			LocStringId.HR_2147216984,
			LocStringId.HR_2147216892,
			LocStringId.HR_2147216886,
			LocStringId.HR_2147216885,
			LocStringId.HR_2147216883,
			LocStringId.HR_2147216882,
			LocStringId.HR_2147216881,
			LocStringId.HR_2147216877,
			LocStringId.HR_2147216875,
			LocStringId.HR_2147216874,
			LocStringId.HR_2147216873,
			LocStringId.HR_2147216872,
			LocStringId.HR_2147216871,
			LocStringId.HR_2147216870,
			LocStringId.HR_2147216864,
			LocStringId.HR_2147216863,
			LocStringId.HR_2147216862,
			LocStringId.HR_2147216861,
			LocStringId.HR_2147216860,
			LocStringId.HR_2147216858,
			LocStringId.HR_1073475033,
			LocStringId.HR_1073475032,
			LocStringId.HR_1073475031,
			LocStringId.HR_2147216854,
			LocStringId.HR_2147216853,
			LocStringId.HR_1073475028,
			LocStringId.HR_1073475027,
			LocStringId.HR_1073475026,
			LocStringId.HR_1073475025,
			LocStringId.HR_2147216846,
			LocStringId.HR_1073475021,
			LocStringId.HR_1073475020,
			LocStringId.HR_1073475019,
			LocStringId.HR_1073475018,
			LocStringId.HR_2147216127,
			LocStringId.HR_2147216126,
			LocStringId.HR_2147216125,
			LocStringId.HR_2147216124,
			LocStringId.HR_2147216123,
			LocStringId.HR_2147216122,
			LocStringId.HR_2147213312,
			LocStringId.HR_2147213311,
			LocStringId.HR_2147213310,
			LocStringId.HR_2147213309,
			LocStringId.HR_2147213308,
			LocStringId.HR_2147213307,
			LocStringId.HR_2147213306,
			LocStringId.HR_2147213305,
			LocStringId.HR_2147221246,
			LocStringId.HR_2147221245,
			LocStringId.HR_2147221243,
			LocStringId.HR_2147221242,
			LocStringId.HR_2147221241,
			LocStringId.HR_2147221240,
			LocStringId.HR_2147221239,
			LocStringId.HR_2147221238,
			LocStringId.HR_2147221237,
			LocStringId.HR_2147221235,
			LocStringId.HR_2147221234,
			LocStringId.HR_2147221233,
			LocStringId.HR_2147221232,
			LocStringId.HR_2147221231,
			LocStringId.HR_2147221230,
			LocStringId.HR_2147221229,
			LocStringId.HR_2147221228,
			LocStringId.HR_2147221227,
			LocStringId.HR_2147221226,
			LocStringId.HR_2147221225,
			LocStringId.HR_2147221224,
			LocStringId.HR_2147221223,
			LocStringId.HR_2147221222,
			LocStringId.HR_2147221221,
			LocStringId.HR_2147221220,
			LocStringId.HR_2147221219,
			LocStringId.HR_2147221218,
			LocStringId.HR_2147221217,
			LocStringId.HR_2147221216,
			LocStringId.HR_2147221215,
			LocStringId.HR_2147221214,
			LocStringId.HR_2147221213,
			LocStringId.HR_2147221212,
			LocStringId.HR_2147220992,
			LocStringId.HR_2147220991,
			LocStringId.HR_2147220990,
			LocStringId.HR_2147212287,
			LocStringId.HR_2147212286,
			LocStringId.HR_2147212284,
			LocStringId.HR_2147212283,
			LocStringId.HR_2147212282,
			LocStringId.HR_2147211775,
			LocStringId.HR_2147211773,
			LocStringId.HR_2147211772,
			LocStringId.HR_2147211771,
			LocStringId.HR_2147211770,
			LocStringId.HR_2147211769,
			LocStringId.HR_2147211767,
			LocStringId.HR_2147211758,
			LocStringId.HR_2147211757,
			LocStringId.HR_2147211756,
			LocStringId.HR_2147211755,
			LocStringId.HR_2147211754,
			LocStringId.HR_2147211753,
			LocStringId.HR_2147211519,
			LocStringId.HR_2147211263,
			LocStringId.HR_2147208447,
			LocStringId.HR_2147208191,
			LocStringId.HR_2147208190,
			LocStringId.HR_2147208189,
			LocStringId.HR_2147208188,
			LocStringId.HR_2147208187,
			LocStringId.HR_2147208186,
			LocStringId.HR_2147208185,
			LocStringId.HR_2147208184,
			LocStringId.HR_2147208183,
			LocStringId.HR_2147207936,
			LocStringId.HR_2147207934,
			LocStringId.HR_2147207933,
			LocStringId.HR_2147207932,
			LocStringId.HR_2147207931,
			LocStringId.HR_2147207930,
			LocStringId.HR_2147207929,
			LocStringId.HR_2147207928,
			LocStringId.HR_2147207927,
			LocStringId.HR_2147205119,
			LocStringId.HR_2147205117,
			LocStringId.HR_2147205116,
			LocStringId.HR_2147205113,
			LocStringId.HR_2147205112,
			LocStringId.HR_2147205111,
			LocStringId.HR_2147205110,
			LocStringId.HR_2147205109,
			LocStringId.HR_2147205103,
			LocStringId.HR_2147205102,
			LocStringId.HR_2147205101,
			LocStringId.HR_2147205100,
			LocStringId.HR_2147205099,
			LocStringId.HR_2147205097,
			LocStringId.HR_2147205096,
			LocStringId.HR_2147205088,
			LocStringId.HR_2147205087,
			LocStringId.HR_2147204864,
			LocStringId.HR_2147204863,
			LocStringId.HR_2147204862,
			LocStringId.HR_2147204608,
			LocStringId.HR_2147204607,
			LocStringId.HR_2147204606,
			LocStringId.HR_2147204605,
			LocStringId.HR_2147207680,
			LocStringId.HR_2147207679,
			LocStringId.HR_2147207678,
			LocStringId.HR_2147207677,
			LocStringId.HR_2147207676,
			LocStringId.HR_2147207675,
			LocStringId.HR_2147207674,
			LocStringId.HR_2147207673,
			LocStringId.HR_2147207672,
			LocStringId.HR_2147207671,
			LocStringId.HR_2147207664,
			LocStringId.HR_2147207663,
			LocStringId.HR_2147207662,
			LocStringId.HR_2147207661,
			LocStringId.HR_2147207660,
			LocStringId.HR_2147207658,
			LocStringId.HR_2147207657,
			LocStringId.HR_2147207656,
			LocStringId.HR_2147207654,
			LocStringId.HR_2147207653,
			LocStringId.HR_2147207652,
			LocStringId.HR_2147207651,
			LocStringId.HR_2147207650,
			LocStringId.HR_2147207647,
			LocStringId.HR_2147207644,
			LocStringId.HR_2147207642,
			LocStringId.HR_2147207641,
			LocStringId.HR_2147207640,
			LocStringId.HR_2147207639,
			LocStringId.HR_2147207638,
			LocStringId.HR_2147207636,
			LocStringId.HR_2147207635,
			LocStringId.HR_2147207633,
			LocStringId.HR_2147207632,
			LocStringId.HR_2147207631,
			LocStringId.HR_2147207630,
			LocStringId.HR_2147207629,
			LocStringId.HR_2147207628,
			LocStringId.HR_2147207627,
			LocStringId.HR_2147207626,
			LocStringId.HR_2147207625,
			LocStringId.HR_2147207624,
			LocStringId.HR_2147207623,
			LocStringId.HR_2147207622,
			LocStringId.HR_2147207621,
			LocStringId.HR_2147207619,
			LocStringId.HR_2147207618,
			LocStringId.HR_2147207617,
			LocStringId.HR_2147207616,
			LocStringId.HR_2147207615,
			LocStringId.HR_2147207614,
			LocStringId.HR_2147207613,
			LocStringId.HR_2147207612,
			LocStringId.HR_2147207611,
			LocStringId.HR_2147207608,
			LocStringId.HR_2147207607,
			LocStringId.HR_2147207606,
			LocStringId.HR_2147207605,
			LocStringId.HR_2147207604,
			LocStringId.HR_2147207603,
			LocStringId.HR_2147207601,
			LocStringId.HR_2147207600,
			LocStringId.HR_2147207599,
			LocStringId.HR_2147207598,
			LocStringId.HR_2147207597,
			LocStringId.HR_2147207596,
			LocStringId.HR_2147207595,
			LocStringId.HR_2147207594,
			LocStringId.HR_2147207584,
			LocStringId.HR_2147207583,
			LocStringId.HR_2147207582,
			LocStringId.HR_2147207581,
			LocStringId.HR_2147207580,
			LocStringId.HR_2147207579,
			LocStringId.HR_2147207578,
			LocStringId.HR_2147169536,
			LocStringId.HR_2147169535,
			LocStringId.HR_2147169534,
			LocStringId.HR_2147169533,
			LocStringId.HR_2147169532,
			LocStringId.HR_2147156736,
			LocStringId.HR_2147156735,
			LocStringId.HR_2147156734,
			LocStringId.HR_2147156733,
			LocStringId.HR_2147156730,
			LocStringId.HR_2147156729,
			LocStringId.HR_2147156728,
			LocStringId.HR_2147156727,
			LocStringId.HR_2147156726,
			LocStringId.HR_2147156725,
			LocStringId.HR_2147156721,
			LocStringId.HR_2147156720,
			LocStringId.HR_2147156719,
			LocStringId.HR_2147156718,
			LocStringId.HR_2147156717,
			LocStringId.HR_2147156716,
			LocStringId.HR_2147156715,
			LocStringId.HR_2147156714,
			LocStringId.HR_2147156711,
			LocStringId.HR_2147156710,
			LocStringId.HR_2147156709,
			LocStringId.HR_2147156708,
			LocStringId.HR_2147156707,
			LocStringId.HR_2147156706,
			LocStringId.HR_2147156705,
			LocStringId.HR_2147156704,
			LocStringId.HR_2147156703,
			LocStringId.HR_2147156448,
			LocStringId.HR_2147156447,
			LocStringId.HR_2147156446,
			LocStringId.HR_2147156445,
			LocStringId.HR_2147156444,
			LocStringId.HR_2147156443,
			LocStringId.HR_2147156442,
			LocStringId.HR_2147156441,
			LocStringId.HR_2147156440,
			LocStringId.HR_2147156439,
			LocStringId.HR_2147156438,
			LocStringId.HR_2147156437,
			LocStringId.HR_2147156436,
			LocStringId.HR_2147156435,
			LocStringId.HR_2147156434,
			LocStringId.HR_2147156433,
			LocStringId.HR_2147156432,
			LocStringId.HR_2147156431,
			LocStringId.HR_2147156430,
			LocStringId.HR_2147156429,
			LocStringId.HR_2147156428,
			LocStringId.HR_2147156427,
			LocStringId.HR_2147156426,
			LocStringId.HR_2147156425,
			LocStringId.HR_2147156424,
			LocStringId.HR_2147156423,
			LocStringId.HR_2147156422,
			LocStringId.HR_2147156421,
			LocStringId.HR_2147156420,
			LocStringId.HR_2147156419,
			LocStringId.HR_2147156418,
			LocStringId.HR_2147156417,
			LocStringId.HR_2147156701,
			LocStringId.HR_2147156700,
			LocStringId.HR_2147156699,
			LocStringId.HR_2147156697,
			LocStringId.HR_2147156696,
			LocStringId.HR_2147156695,
			LocStringId.HR_2147156694,
			LocStringId.HR_2147156693,
			LocStringId.HR_2147156692,
			LocStringId.HR_2147156691,
			LocStringId.HR_2147156690,
			LocStringId.HR_2147156689,
			LocStringId.HR_2147156688,
			LocStringId.HR_2147156687,
			LocStringId.HR_2147156686,
			LocStringId.HR_2147156685,
			LocStringId.HR_2147156684,
			LocStringId.HR_2147156683,
			LocStringId.HR_2147156681,
			LocStringId.HR_2147156680,
			LocStringId.HR_2147156679,
			LocStringId.HR_2147156678,
			LocStringId.HR_2147156676,
			LocStringId.HR_2147216896,
			LocStringId.HR_2147216895,
			LocStringId.HR_2147216894,
			LocStringId.HR_4294700541,
			LocStringId.HR_2147216891,
			LocStringId.HR_2147216890,
			LocStringId.HR_2147216889,
			LocStringId.HR_2147216888,
			LocStringId.HR_2147216887,
			LocStringId.HR_2147216879,
			LocStringId.HR_2147216878,
			LocStringId.HR_1073475044,
			LocStringId.HR_1073475043,
			LocStringId.HR_1073475023
		};

		internal static int[] SQLErrorCodes = new int[806]
		{
			-2130575324, -2146232060, -2130575247, -2147319765, -2147024882, -2147024825, -2147024703, -2147023783, -2147023570, -2147023173,
			-2147217887, -2147215872, -2147215871, -2147215870, -2147215869, -2147215868, -2147215867, -2147215866, -2147215865, -2147215864,
			-2147215863, -2147215862, -2147215861, -2147215860, -2147215859, -2147215858, -2147215857, -2147215856, -2147215855, -2147215854,
			-2147215853, -2147215852, -2147215851, -2147215850, -2147215849, -2147215848, -2147215847, -2147215846, -2147215791, -2147215790,
			-2147215789, -2147215788, -2147215787, -2147215786, -2147215785, -2147215784, -2147215783, -2147215782, -2147215781, -2147215780,
			-2147215779, -2147215778, -2147215776, -2147215775, -2147215774, -2147215773, -2147215772, -2147215771, -2147215770, -2147215769,
			-2147215768, -2147215767, -2147215766, -2147215765, -2147215764, -2147215763, -2147215762, -2147215761, -2147215760, -2147215759,
			-2147215758, -2147215757, -2147215756, -2147215755, -2147215754, -2147215753, -1073473928, -2147215750, -2147215749, -2147215748,
			-2147215747, -2147215746, -2147215745, -2147215743, -2147215742, -2147215741, -2147215740, -2147215738, -2147215737, -2147215736,
			-2147215711, -2147215710, -2147215568, -1073473740, -2147215562, -2147215561, -2147215560, -2147215559, -2147215557, -2147215555,
			-2147215554, -2147215488, -2147215486, -2147215485, -2147215484, -2147215483, -2147215472, -2147215471, -2147215470, -1073473536,
			-1073473535, -1073473534, -1073473533, -1073473532, -1073473531, -1073473530, -1073473529, -1073473528, -1073473527, -2147215350,
			-2147215349, -2147215348, -2147215347, -2147215345, -2147215344, -2147215343, -2147215342, -2147215341, -2147215339, -2147215338,
			-2147215337, -2147215336, -2147215335, -2147215334, -2147215333, -2147215332, -2147215331, -2147215330, -2147215329, -2147215328,
			-1073473503, -1073473502, -1073473501, -1073473500, -2147215321, -2147215320, -2147215319, -2147215318, -1073473491, -1073473490,
			-1073473489, -1073473488, -1073473486, -1073473485, -1073473484, -1073473483, -1073473481, -2147215616, -2147215615, -2147215614,
			-2147215613, -2147215611, -2147215610, -2147215609, -2147215608, -2147215605, -2147215604, -2147215603, -2147212800, -2147212799,
			-2147212798, -2147212797, -2147212796, -2147213056, -2147213055, -2147213054, -2147213053, -2147213052, -2147220736, -2147220733,
			-2147220728, -2147220727, -2147216381, -2147216383, -2147216382, -2147216129, -2147220480, -2147220479, -2147220478, -2147220477,
			-2147220476, -2147220475, -2147220474, -2147220473, -2147220472, -2147220471, -2147220470, -2147220469, -2147220464, -2147220463,
			-2147220462, -2147220461, -2147220460, -2147220459, -2147220458, -2147220457, -2147220456, -2147220455, -2147220454, -2147220450,
			-2147220449, -2147220448, -2147220447, -2147220446, -2147220445, -2147220444, -2147220442, -2147220441, -2147220223, -2147220222,
			-2147220221, -2147220220, -2147220218, -2147220217, -2147220216, -2147220215, -2147220214, -2147220213, -2147219967, -2147219966,
			-2147219965, -2147219964, -2147219963, -2147219962, -2147219960, -2147219959, -2147219958, -2147219957, -2147219711, -2147219710,
			-2147219709, -2147219707, -2147219706, -2147219705, -2147219704, -2147219703, -2147219702, -2147219701, -2147219700, -2147219699,
			-2147219698, -2147219697, -2147219696, -2147219695, -2147219693, -2147219692, -2147219691, -2147219689, -2147219688, -2147219687,
			-2147219686, -2147219685, -2147219684, -2147219683, -2147219682, -2147219681, -2147218431, -2147218430, -2147218429, -2147218428,
			-2147218427, -2147218426, -2147218425, -2147218424, -2147218423, -2147218422, -2147218421, -2147218420, -2147218419, -2147218418,
			-2147218417, -2147218416, -2147218415, -2147218414, -2147218413, -2147218412, -2147218411, -2147218410, -2147218409, -2147218174,
			-2147218173, -2147218172, -2147218171, -2147218170, -2147218166, -2147218165, -2147218163, -2147218162, -2147218161, -2147218160,
			-2147218159, -2147218158, -2147218157, -2147218156, -2147218155, -2147218154, -2147218153, -2147218152, -2147218151, -2147218150,
			-2147218149, -2147218142, -2147218141, -2147218139, -2147218138, -2147218137, -2147218134, -2147218132, -2147218130, -2147218129,
			-2147218127, -2147218126, -2147218124, -2147218123, -2147218121, -2147218120, -2147218119, -2147218112, -2147218111, -2147218109,
			-2147218108, -2147218107, -2147218106, -2147218105, -2147218104, -2147218103, -2147218096, -2147218095, -2147218094, -2147218093,
			-2147218092, -2147218091, -2147218089, -2147218088, -2147218087, -2147218080, -2147218079, -2147218078, -2147218077, -2147218076,
			-2147218075, -2147218074, -2147218069, -2147218067, -2147218065, -2147218062, -2147218061, -2147218060, -2147218058, -2147218057,
			-2147218055, -2147218053, -2147218052, -2147218050, -2147218047, -2147218046, -2147218042, -2147218041, -2147218040, -2147218039,
			-2147218037, -2147218036, -2147218035, -2147218034, -2147218027, -2147218026, -2147218025, -2147218024, -2147218023, -2147218021,
			-2147218020, -2147218019, -2147218018, -2147218017, -2147218016, -2147218015, -2147218014, -2147218013, -2147218012, -2147218011,
			-2147218008, -2147218006, -2147218005, -2147218003, -2147218002, -2147218001, 1074007472, -2147217999, -2147217998, -2147217996,
			-2147217995, -2147217994, -2147217992, -2147217991, -2147217990, -2147217985, -2147217980, -2147217979, -2147217978, -2147217976,
			-2147217975, -2147217973, -2147217972, -2147217971, -2147217970, -2147217969, -2147217968, -2147217967, -2147217966, -2147217965,
			-2147217964, -2147217963, -2147217962, -2147217961, -2147217960, -2147217959, -2147217958, -2147217957, -2147217956, -2147217955,
			-2147217954, -2147217947, -2147217946, -2147217945, -2147217941, -2147217940, -2147217939, -2147217151, -2147217150, -2147217149,
			-2147217148, -2147217147, -2147217146, -2147217145, -2147217144, -2147217143, -2147217142, -2147217141, -2147217140, -2147217139,
			-2147217138, -2147217137, -2147217136, -2147217135, -2147217134, -2147217133, -2147217129, -2147217128, -2147217127, -2147217126,
			-2147217125, -2147217124, -2147217121, -2147217120, -2147217119, -2147217025, -2147217023, -2147217022, -2147217021, -2147217020,
			-2147217019, -2147217018, -2147217017, -2147217016, -2147217015, -2147216992, -2147216991, -2147216990, -2147216989, -2147216988,
			-2147216987, -2147216986, -2147216985, -2147216984, -2147216892, -2147216886, -2147216885, -2147216883, -2147216882, -2147216881,
			-2147216877, -2147216875, -2147216874, -2147216873, -2147216872, -2147216871, -2147216870, -2147216864, -2147216863, -2147216862,
			-2147216861, -2147216860, -2147216858, -1073475033, -1073475032, -1073475031, -2147216854, -2147216853, -1073475028, -1073475027,
			-1073475026, -1073475025, -2147216846, -1073475021, -1073475020, -1073475019, -1073475018, -2147216127, -2147216126, -2147216125,
			-2147216124, -2147216123, -2147216122, -2147213312, -2147213311, -2147213310, -2147213309, -2147213308, -2147213307, -2147213306,
			-2147213305, -2147221246, -2147221245, -2147221243, -2147221242, -2147221241, -2147221240, -2147221239, -2147221238, -2147221237,
			-2147221235, -2147221234, -2147221233, -2147221232, -2147221231, -2147221230, -2147221229, -2147221228, -2147221227, -2147221226,
			-2147221225, -2147221224, -2147221223, -2147221222, -2147221221, -2147221220, -2147221219, -2147221218, -2147221217, -2147221216,
			-2147221215, -2147221214, -2147221213, -2147221212, -2147220992, -2147220991, -2147220990, -2147212287, -2147212286, -2147212284,
			-2147212283, -2147212282, -2147211775, -2147211773, -2147211772, -2147211771, -2147211770, -2147211769, -2147211767, -2147211758,
			-2147211757, -2147211756, -2147211755, -2147211754, -2147211753, -2147211519, -2147211263, -2147208447, -2147208191, -2147208190,
			-2147208189, -2147208188, -2147208187, -2147208186, -2147208185, -2147208184, -2147208183, -2147207936, -2147207934, -2147207933,
			-2147207932, -2147207931, -2147207930, -2147207929, -2147207928, -2147207927, -2147205119, -2147205117, -2147205116, -2147205113,
			-2147205112, -2147205111, -2147205110, -2147205109, -2147205103, -2147205102, -2147205101, -2147205100, -2147205099, -2147205097,
			-2147205096, -2147205088, -2147205087, -2147204864, -2147204863, -2147204862, -2147204608, -2147204607, -2147204606, -2147204605,
			-2147207680, -2147207679, -2147207678, -2147207677, -2147207676, -2147207675, -2147207674, -2147207673, -2147207672, -2147207671,
			-2147207664, -2147207663, -2147207662, -2147207661, -2147207660, -2147207658, -2147207657, -2147207656, -2147207654, -2147207653,
			-2147207652, -2147207651, -2147207650, -2147207647, -2147207644, -2147207642, -2147207641, -2147207640, -2147207639, -2147207638,
			-2147207636, -2147207635, -2147207633, -2147207632, -2147207631, -2147207630, -2147207629, -2147207628, -2147207627, -2147207626,
			-2147207625, -2147207624, -2147207623, -2147207622, -2147207621, -2147207619, -2147207618, -2147207617, -2147207616, -2147207615,
			-2147207614, -2147207613, -2147207612, -2147207611, -2147207608, -2147207607, -2147207606, -2147207605, -2147207604, -2147207603,
			-2147207601, -2147207600, -2147207599, -2147207598, -2147207597, -2147207596, -2147207595, -2147207594, -2147207584, -2147207583,
			-2147207582, -2147207581, -2147207580, -2147207579, -2147207578, -2147169536, -2147169535, -2147169534, -2147169533, -2147169532,
			-2147156736, -2147156735, -2147156734, -2147156733, -2147156730, -2147156729, -2147156728, -2147156727, -2147156726, -2147156725,
			-2147156721, -2147156720, -2147156719, -2147156718, -2147156717, -2147156716, -2147156715, -2147156714, -2147156711, -2147156710,
			-2147156709, -2147156708, -2147156707, -2147156706, -2147156705, -2147156704, -2147156703, -2147156448, -2147156447, -2147156446,
			-2147156445, -2147156444, -2147156443, -2147156442, -2147156441, -2147156440, -2147156439, -2147156438, -2147156437, -2147156436,
			-2147156435, -2147156434, -2147156433, -2147156432, -2147156431, -2147156430, -2147156429, -2147156428, -2147156427, -2147156426,
			-2147156425, -2147156424, -2147156423, -2147156422, -2147156421, -2147156420, -2147156419, -2147156418, -2147156417, -2147156701,
			-2147156700, -2147156699, -2147156697, -2147156696, -2147156695, -2147156694, -2147156693, -2147156692, -2147156691, -2147156690,
			-2147156689, -2147156688, -2147156687, -2147156686, -2147156685, -2147156684, -2147156683, -2147156681, -2147156680, -2147156679,
			-2147156678, -2147156676, -2147216896, -2147216895, -2147216894, 266755, -2147216891, -2147216890, -2147216889, -2147216888,
			-2147216887, -2147216879, -2147216878, -1073475044, -1073475043, -1073475023
		};
	}

	internal class Registry
	{
		internal const string WSSSearchRegistryProductRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0";

		internal const string WSSSearchRegistryRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Search";

		internal const string WSSSearchRegistrySetupRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Search\\Setup";

		internal const string WSSSearchRegistryGlobalRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Search\\Global";

		internal const string WSSSearchRegistryApplicationsRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Search\\Applications";

		internal const string WSSSearchRegistryComponentsRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Search\\Components";

		internal const string WSSSearchRegistryParentFarmRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Search\\ParentFarm";

		internal const string WSSSearchRegistryParentFarmApplicationsRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Search\\ParentFarm\\Applications";

		internal const string OSSSearchRegistryProductRoot = "Software\\Microsoft\\Office Server\\16.0";

		internal const string OSSSearchRegistryRoot = "Software\\Microsoft\\Office Server\\16.0\\Search";

		internal const string OSSSearchRegistrySetupRoot = "Software\\Microsoft\\Office Server\\16.0\\Search\\Setup";

		internal const string OSSSearchRegistryCeresRoot = "Software\\Microsoft\\Office Server\\16.0\\Search\\Ceres";

		internal const string OSSSearchRegistryCeresProductName = "Office Server\\16.0\\Search";

		internal const string OSSSearchRegistryGlobalRoot = "Software\\Microsoft\\Office Server\\16.0\\Search\\Global";

		internal const string OSSSearchRegistryApplicationsRoot = "Software\\Microsoft\\Office Server\\16.0\\Search\\Applications";

		internal const string OSSSearchRegistryComponentsRoot = "Software\\Microsoft\\Office Server\\16.0\\Search\\Components";

		internal const string OSSSearchRegistryParentFarmRoot = "Software\\Microsoft\\Office Server\\16.0\\Search\\ParentFarm";

		internal const string OSSSearchRegistryParentFarmApplicationsRoot = "Software\\Microsoft\\Office Server\\16.0\\Search\\ParentFarm\\Applications";
	}

	internal class Product
	{
		internal const string WSSProductId = "2";

		internal const string WSSPreviousProductVersion = "3";

		internal const string WSSPreviousBuildVersion = "12.0";

		internal const string WSSAssemblyVersion = "16.0.0.0";

		internal const string WSSProgIdPrefix = "SPSearch0";

		internal const string WSSUlsCorrelationId = "22222222-2222-2222-2222-222222222222";

		internal const string WSSCOMApplicationIdGUID = "35500000-0200-0000-0000-000000000000";

		internal const string WSSTemporaryStoredProcedureIdGUID = "35500000-0000-0000-0000-000000000000";

		internal const string WSSSearchApplicationGUID = "662EE618-CC1F-45BB-A526-9D09CEAF9121";

		internal const string WSSSearchVSSWriterGUID = "35500000-0201-0000-0000-000000000000";

		internal const string WSSSearchVSSWriterName = "SPSearch0 VSS Writer";

		internal const string WSSSearchVSSWriterDescription = "SPSearch0 Content Index Catalog";

		internal const string WSSSearchVSSWriterComponent = "ContentIndex_SPSearch0";

		internal const string WSSDatabaseBuildVersionGUID = "00000000-0000-0000-0000-000000000000";

		internal const string WSSLongProgIdPrefix = "Microsoft.SharePoint.Search";

		internal const string WSSNonVersionedName = "Microsoft SharePoint Foundation Search";

		internal const string WSSVersionedName = "Microsoft SharePoint Foundation 2019 Search";

		internal const string WSSCopyRightName = "Microsoft® SharePoint® Foundation 2019 Search";

		internal const string WSSAssemblyPublicKey = "71e9bce111e9429c";

		internal const string WSSSearchURTVersion = "URTVersion";

		internal const string WSSServerPipeNamePrefix = "\\\\.\\pipe\\";

		internal const string WSSAdminProcessGroup = "WSS_ADMIN_WPG";

		internal const string WSSUserProcessGroup = "WSS_WPG";

		internal const string WSSULSDllName = "onetnative.dll";

		internal const string WSSMainCatalog = "Search";

		internal const string WSSAnchorProject = "AnchorProject";

		internal const string WSSGathererPluginPerformanceCounterObjectName = "SPSEARCH 0 GathererObj";

		internal const string WSSGathererPerformanceCounterObjectName = "SPSEARCH 0 GthrSvcObj";

		internal const string WSSPerformanceCounterIndexerSharedMemory = "SPSEARCH 0 SearchIDX";

		internal const string WSSGathererPerfName = "SPSEARCH 0 GTHRSVC";

		internal const string WSSGatherPIPerfName = "SPSEARCH 0 GATHERER";

		internal const string WSSIndexerPerfName = "SPSEARCH 0 INDEX";

		internal const string WSSPerfName = "SPSEARCH 0";

		internal const string WSSGatherPerfName = "SPSEARCH 0 GATHER";

		internal const string WSSApplicationNamePrefix = "WSS_Search_";

		internal const string WSSWebApplicationNoIndex = "Microsoft.SharePoint.Search.NoIndex";

		internal const string WSSDefaultUserAgent = "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)";

		internal const string WSSServiceInstanceConfigurationPage = "SPSearchServiceInstanceSettings.aspx";

		internal const string WSSDefaultContactEmail = "someone@example.com";

		internal const string WSSSPDatabaseTargetSchemaVersion = "4.0.196.0";

		internal const string WSSSPDatabaseBackwardsCompatibleSchemaVersion = "4.0.196.0";

		internal const string OSSProductId = "3";

		internal const string OSSPreviousProductVersion = "12";

		internal const string OSSPreviousBuildVersion = "12.0";

		internal const string OSSAssemblyVersion = "16.0.0.0";

		internal const string OSSProgIdPrefix = "OSearch16";

		internal const string OSSUlsCorrelationId = "33333333-3333-3333-3333-333333333333";

		internal const string OSSCOMApplicationIdGUID = "0FF1CE16-0200-0000-0000-000000000000";

		internal const string OSSSearchApplicationGUID = "1DD1DB1D-8A07-4E27-9249-B7D328818FA2";

		internal const string OSSSearchVSSWriterGUID = "0FF1CE16-0201-0000-0000-000000000000";

		internal const string OSSSearchVSSWriterName = "OSearch16 VSS Writer";

		internal const string OSSSearchVSSWriterDescription = "OSearch16 Content Index Catalog";

		internal const string OSSSearchVSSWriterComponent = "ContentIndex_OSearch16";

		internal const string OSSTemporaryStoredProcedureIdGUID = "0FF1CE16-0000-0000-0000-000000000000";

		internal const string OSSSPDatabaseTargetSchemaVersion = "4.0.0.0";

		internal const string OSSSPDatabaseBackwardsCompatibleSchemaVersion = "4.0.0.0";

		internal const string OSSAdminDatabaseTargetSchemaVersion = "16.0.160.0";

		internal const string OSSAdminDatabaseBackwardsCompatibleSchemaVersion = "15.0.223.0";

		internal const string OSSAdminDatabaseBackwardsCompatibleAdminComponentSchemaVersion = "15.0.223.0";

		internal const string OSSAdminDatabaseBackwardsCompatibleCrawlComponentSchemaVersion = "15.0.223.0";

		internal const string OSSAdminDatabaseBackwardsCompatibleQueryComponentSchemaVersion = "15.0.223.0";

		internal const string OSSGathererDatabaseTargetSchemaVersion = "16.0.18.0";

		internal const string OSSGathererDatabaseBackwardsCompatibleSchemaVersion = "15.0.7.0";

		internal const string OSSGathererDatabaseBackwardsCompatibleAdminComponentSchemaVersion = "15.0.7.0";

		internal const string OSSGathererDatabaseBackwardsCompatibleCrawlComponentSchemaVersion = "15.0.7.0";

		internal const string OSSGathererDatabaseBackwardsCompatibleQueryComponentSchemaVersion = "15.0.7.0";

		internal const string OSSLinksDatabaseTargetSchemaVersion = "15.0.23.0";

		internal const string OSSLinksDatabaseBackwardsCompatibleSchemaVersion = "15.0.21.0";

		internal const string OSSLinksDatabaseBackwardsCompatibleAdminComponentSchemaVersion = "15.0.21.0";

		internal const string OSSLinksDatabaseBackwardsCompatibleCrawlComponentSchemaVersion = "15.0.21.0";

		internal const string OSSLinksDatabaseBackwardsCompatibleQueryComponentSchemaVersion = "15.0.21.0";

		internal const string OSSMetadataDatabaseTargetSchemaVersion = "13.0.35.0";

		internal const string OSSMetadataDatabaseBackwardsCompatibleSchemaVersion = "13.0.35.0";

		internal const string OSSMetadataDatabaseBackwardsCompatibleAdminComponentSchemaVersion = "13.0.35.0";

		internal const string OSSMetadataDatabaseBackwardsCompatibleCrawlComponentSchemaVersion = "13.0.35.0";

		internal const string OSSMetadataDatabaseBackwardsCompatibleQueryComponentSchemaVersion = "13.0.35.0";

		internal const string OSSAnalyticsReportingDatabaseTargetSchemaVersion = "15.0.6.0";

		internal const string OSSAnalyticsReportingDatabaseBackwardsCompatibleSchemaVersion = "15.0.3.0";

		internal const string OSSAnalyticsReportingDatabaseBackwardsCompatibleAdminComponentSchemaVersion = "15.0.3.0";

		internal const string OSSAnalyticsReportingDatabaseBackwardsCompatibleCrawlComponentSchemaVersion = "15.0.3.0";

		internal const string OSSAnalyticsReportingDatabaseBackwardsCompatibleQueryComponentSchemaVersion = "15.0.3.0";

		internal const string OSSSearchSettingsDatabaseTargetSchemaVersion = "16.0.106.0";

		internal const string OSSSearchSettingsDatabaseBackwardsCompatibleSchemaVersion = "16.0.0.0";

		internal const string OSSSearchSettingsDatabaseBackwardsCompatibleAdminComponentSchemaVersion = "16.0.0.0";

		internal const string OSSSearchSettingsDatabaseBackwardsCompatibleQueryComponentSchemaVersion = "16.0.0.0";

		internal const string OSSSearchSettingsDatabaseBackwardsCompatibleCrawlComponentSchemaVersion = "16.0.0.0";

		internal const string OSSDatabaseBuildVersionGUID = "53D65723-A256-48D7-A477-1D3466089EEF";

		internal const string OSSLongProgIdPrefix = "Microsoft.Office.Server.Search";

		internal const string OSSNonVersionedName = "Microsoft Search Server";

		internal const string OSSVersionedName = "Microsoft Search Server 2019";

		internal const string OSSCopyRightName = "Microsoft® Search Server 2019";

		internal const string OSSAssemblyPublicKey = "71e9bce111e9429c";

		internal const string OSSSearchURTVersion = "URTVersion";

		internal const string OSSServerPipeNamePrefix = "\\\\.\\pipe\\";

		internal const string OSSAdminProcessGroup = "WSS_ADMIN_WPG";

		internal const string OSSUserProcessGroup = "WSS_WPG";

		internal const string OSSULSDllName = "Microsoft.Office.Server.Native.dll";

		internal const string OSSMainCatalog = "Portal_Content";

		internal const string OSSAnchorProject = "AnchorProject";

		internal const string OSSSoapNamespace = "http://microsoft.com/webservices/OfficeServer/Search/SearchWebService";

		internal const string OSSApplicationSoapNamespace = "http://microsoft.com/webservices/OfficeServer/Search/SearchApplicationWebService";

		internal const string OSSTriggerKeyPrefix = "OSSSearch16-";

		internal const string OSSGathererPluginPerformanceCounterObjectName = "OSEARCH 16 GathererObj";

		internal const string OSSGathererPerformanceCounterObjectName = "OSEARCH 16 GthrSvcObj";

		internal const string OSSPerformanceCounterIndexerSharedMemory = "OSEARCH 16 SearchIDX";

		internal const string OSSGathererPerfName = "OSEARCH 16 GTHRSVC";

		internal const string OSSGatherPIPerfName = "OSEARCH 16 GATHERER";

		internal const string OSSIndexerPerfName = "OSEARCH 16 INDEX";

		internal const string OSSPerfName = "OSEARCH 16";

		internal const string OSSGatherPerfName = "OSEARCH 16 GATHER";

		internal const string OSSApplicationNamePrefix = "-";

		internal const string OSSWebApplicationNoIndex = "Microsoft.Office.Server.Search.NoIndex";

		internal const string OSSDefaultUserAgent = "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)";

		internal const string OSSIndexServiceInstancePropertyName = "Microsoft.Office.Server.Search.SearchContext.IndexServiceInstance";

		internal const string OSSSearchDatabasePropertyName = "Microsoft.Office.Server.Search.SearchContext.SearchDatabase";

		internal const string OSSSearchAdminDatabasePropertyName = "Microsoft.Office.Server.Search.SearchContext.SearchAdminDatabase";

		internal const string OSSSearchGathererDatabasePropertyName = "Microsoft.Office.Server.Search.SearchContext.SearchGathererDatabase";

		internal const string OSSKeepIndexPropertyName = "Microsoft.Office.Server.Search.SearchContext.KeepIndex";

		internal const string OSSIndexLocationPropertyName = "Microsoft.Office.Server.Search.SearchContext.IndexLocation";

		internal const string OSSServiceInstanceConfigurationPage = "SearchServiceInstanceSettings.aspx";

		internal const string OSSNotesServiceInstanceConfigurationPage = "NotesServiceInstanceSettings.aspx";

		internal const string OSSDefaultContactEmail = "someone@example.com";
	}

	internal class Service
	{
		internal const string WSSSearchServiceShortNameInPreviousVersion = "SPSearch";

		internal const string WSSSearchServiceShortName = "SPSearch0";

		internal const string WSSSearchServiceDisplayName = "SharePoint Foundation Search V0";

		internal const string WSSSearchServiceEventDisplayName = "SharePoint Foundation Search V0";

		internal const string OSSSearchServiceShortNameInPreviousVersion = "OSearch";

		internal const string OSSSearchServiceShortName = "OSearch16";

		internal const string OSSSearchServiceDisplayName = "SharePoint Server Search 16";

		internal const string OSSSearchServiceEventDisplayName = "SharePoint Server Search 16";
	}

	internal class CLSID
	{
		internal const string WSSXmlContentFilter = "41B9BE05-B3AF-460C-BF0B-2CDD44A093B1";

		internal const string OSSXmlContentFilter = "41B9BE05-B3AF-460C-BF0B-2CDD44A093B1";

		internal const string WSSFeatureExtractorPlugin = "35500000-0004-0000-0000-000000000000";

		internal const string OSSFeatureExtractorPlugin = "0FF1CE16-0004-0000-0000-000000000000";

		internal const string WSSGatherMgr = "35500000-0005-0000-0000-000000000000";

		internal const string OSSGatherMgr = "0FF1CE16-0005-0000-0000-000000000000";

		internal const string WSSPropertyCache = "35500000-0006-0000-0000-000000000000";

		internal const string OSSPropertyCache = "0FF1CE16-0006-0000-0000-000000000000";

		internal const string WSSUrlMap = "35500000-0008-0000-0000-000000000000";

		internal const string OSSUrlMap = "0FF1CE16-0008-0000-0000-000000000000";

		internal const string WSSGatherSamplePlugin = "35500000-0009-0000-0000-000000000000";

		internal const string OSSGatherSamplePlugin = "0FF1CE16-0009-0000-0000-000000000000";

		internal const string WSSGatherScriptPlugin = "35500000-000A-0000-0000-000000000000";

		internal const string OSSGatherScriptPlugin = "0FF1CE16-000A-0000-0000-000000000000";

		internal const string WSSSimplePI = "35500000-000B-0000-0000-000000000000";

		internal const string OSSSimplePI = "0FF1CE16-000B-0000-0000-000000000000";

		internal const string WSSFileHandler = "35500000-000C-0000-0000-000000000000";

		internal const string OSSFileHandler = "0FF1CE16-000C-0000-0000-000000000000";

		internal const string WSSHttpHandler = "35500000-000D-0000-0000-000000000000";

		internal const string OSSHttpHandler = "0FF1CE16-000D-0000-0000-000000000000";

		internal const string WSSSTS3Handler = "35500000-0010-0000-0000-000000000000";

		internal const string OSSSTS3Handler = "0FF1CE16-0010-0000-0000-000000000000";

		internal const string WSSMatrixHandler = "35500000-0011-0000-0000-000000000000";

		internal const string OSSMatrixHandler = "0FF1CE16-0011-0000-0000-000000000000";

		internal const string WSSCSPSV2Helper = "35500000-0015-0000-0000-000000000000";

		internal const string OSSCSPSV2Helper = "0FF1CE16-0015-0000-0000-000000000000";

		internal const string WSSCSTS3Helper = "35500000-0016-0000-0000-000000000000";

		internal const string OSSCSTS3Helper = "0FF1CE16-0016-0000-0000-000000000000";

		internal const string WSSCSPHelper = "35500000-0017-0000-0000-000000000000";

		internal const string OSSCSPHelper = "0FF1CE16-0017-0000-0000-000000000000";

		internal const string WSSMapNotesByNetName = "00000000-0000-0000-0000-000000000000";

		internal const string OSSMapNotesByNetName = "0FF1CE16-0018-0000-0000-000000000000";

		internal const string WSSHelpConfigNotes = "00000000-0000-0000-0000-000000000000";

		internal const string OSSHelpConfigNotes = "0FF1CE16-0019-0000-0000-000000000000";

		internal const string WSSNotesConnector = "00000000-0000-0000-0000-000000000000";

		internal const string OSSNotesConnector = "0FF1CE16-001A-0000-0000-000000000000";

		internal const string WSSRecordLocalNotesConfiguration = "00000000-0000-0000-0000-000000000000";

		internal const string OSSRecordLocalNotesConfiguration = "0FF1CE16-001B-0000-0000-000000000000";

		internal const string WSSSearchNotesAdmin = "00000000-0000-0000-0000-000000000000";

		internal const string OSSSearchNotesAdmin = "0FF1CE16-001C-0000-0000-000000000000";

		internal const string WSSCHttpHelper = "35500000-001D-0000-0000-000000000000";

		internal const string OSSCHttpHelper = "0FF1CE16-001D-0000-0000-000000000000";

		internal const string WSSURIMapper = "35500000-001F-0000-0000-000000000000";

		internal const string OSSURIMapper = "0FF1CE16-001F-0000-0000-000000000000";

		internal const string WSSSearchServiceObj = "35500000-0020-0000-0000-000000000000";

		internal const string OSSSearchServiceObj = "0FF1CE16-0020-0000-0000-000000000000";

		internal const string WSSGatherTrx = "35500000-0021-0000-0000-000000000000";

		internal const string OSSGatherTrx = "0FF1CE16-0021-0000-0000-000000000000";

		internal const string WSSLoadLangRes = "35500000-0022-0000-0000-000000000000";

		internal const string OSSLoadLangRes = "0FF1CE16-0022-0000-0000-000000000000";

		internal const string WSSLangResManage = "35500000-0023-0000-0000-000000000000";

		internal const string OSSLangResManage = "0FF1CE16-0023-0000-0000-000000000000";

		internal const string WSSLanguageResource = "35500000-0024-0000-0000-000000000000";

		internal const string OSSLanguageResource = "0FF1CE16-0024-0000-0000-000000000000";

		internal const string WSSDirMonitorNotifier = "35500000-0025-0000-0000-000000000000";

		internal const string OSSDirMonitorNotifier = "0FF1CE16-0025-0000-0000-000000000000";

		internal const string WSSGatherer = "35500000-0026-0000-0000-000000000000";

		internal const string OSSGatherer = "0FF1CE16-0026-0000-0000-000000000000";

		internal const string WSSBackoffController = "35500000-0027-0000-0000-000000000000";

		internal const string OSSBackoffController = "0FF1CE16-0027-0000-0000-000000000000";

		internal const string WSSNullWB = "35500000-0028-0000-0000-000000000000";

		internal const string OSSNullWB = "0FF1CE16-0028-0000-0000-000000000000";

		internal const string WSSGathererLogFileProvider = "35500000-0029-0000-0000-000000000000";

		internal const string OSSGathererLogFileProvider = "0FF1CE16-0029-0000-0000-000000000000";

		internal const string WSSIndexer = "35500000-002A-0000-0000-000000000000";

		internal const string OSSIndexer = "0FF1CE16-002A-0000-0000-000000000000";

		internal const string WSSFilterRegistration = "35500000-002B-0000-0000-000000000000";

		internal const string OSSFilterRegistration = "0FF1CE16-002B-0000-0000-000000000000";

		internal const string WSSTextIFilter = "35500000-002C-0000-0000-000000000000";

		internal const string OSSTextIFilter = "0FF1CE16-002C-0000-0000-000000000000";

		internal const string WSSNullIFilter = "35500000-002D-0000-0000-000000000000";

		internal const string OSSNullIFilter = "0FF1CE16-002D-0000-0000-000000000000";

		internal const string WSSNeutralWBreaker = "35500000-002E-0000-0000-000000000000";

		internal const string OSSNeutralWBreaker = "0FF1CE16-002E-0000-0000-000000000000";

		internal const string WSSCommandCreator = "35500000-002F-0000-0000-000000000000";

		internal const string OSSCommandCreator = "0FF1CE16-002F-0000-0000-000000000000";

		internal const string WSSAnchorPlugin = "35500000-0030-0000-0000-000000000000";

		internal const string OSSAnchorPlugin = "0FF1CE16-0030-0000-0000-000000000000";

		internal const string WSSScopesPlugin = "35500000-0031-0000-0000-000000000000";

		internal const string OSSScopesPlugin = "0FF1CE16-0031-0000-0000-000000000000";

		internal const string WSSTracerMap = "35500000-0032-0000-0000-000000000000";

		internal const string OSSTracerMap = "0FF1CE16-0032-0000-0000-000000000000";

		internal const string WSSNlCiIndex = "35500000-0034-0000-0000-000000000000";

		internal const string OSSNlCiIndex = "0FF1CE16-0034-0000-0000-000000000000";

		internal const string WSSEmbeddedGatherMgr = "35500000-0035-0000-0000-000000000000";

		internal const string OSSEmbeddedGatherMgr = "0FF1CE16-0035-0000-0000-000000000000";

		internal const string WSSContentPI = "35500000-0038-0000-0000-000000000000";

		internal const string OSSContentPI = "0FF1CE16-0038-0000-0000-000000000000";

		internal const string WSSMSSLAD = "35500000-0039-0000-0000-000000000000";

		internal const string OSSMSSLAD = "0FF1CE16-0039-0000-0000-000000000000";

		internal const string WSSManagedSqlSession = "35500000-003A-0000-0000-000000000000";

		internal const string OSSManagedSqlSession = "0FF1CE16-003A-0000-0000-000000000000";

		internal const string WSSCrawlerCache = "35500000-003B-0000-0000-000000000000";

		internal const string OSSCrawlerCache = "0FF1CE16-003B-0000-0000-000000000000";

		internal const string WSSSitemapHandler = "35500000-003C-0000-0000-000000000000";

		internal const string OSSSitemapHandler = "0FF1CE16-003C-0000-0000-000000000000";

		internal const string WSSFTEQuery = "35500000-0040-0000-0000-000000000000";

		internal const string OSSFTEQuery = "0FF1CE16-0040-0000-0000-000000000000";

		internal const string WSSCSSFeedersManager = "35500000-0041-0000-0000-000000000000";

		internal const string OSSCSSFeedersManager = "0FF1CE16-0041-0000-0000-000000000000";

		internal const string WSSAzureServiceProxy = "35500000-0042-0000-0000-000000000000";

		internal const string OSSAzureServiceProxy = "0FF1CE16-0042-0000-0000-000000000000";

		internal const string WSSSPHandler = "35500000-0043-0000-0000-000000000000";

		internal const string OSSSPHandler = "0FF1CE16-0043-0000-0000-000000000000";

		internal const string WSSAzurePI = "35500000-0044-0000-0000-000000000000";

		internal const string OSSAzurePI = "0FF1CE16-0044-0000-0000-000000000000";

		internal const string WSSParserProxy = "35500000-0045-0000-0000-000000000000";

		internal const string OSSParserProxy = "0FF1CE16-0045-0000-0000-000000000000";

		internal const string WSSFlightingProxy = "35500000-0046-0000-0000-000000000000";

		internal const string OSSFlightingProxy = "0FF1CE16-0046-0000-0000-000000000000";
	}

	internal class TYPELIB
	{
		internal const string WSS_LIBID_MSSITLB_GUID = "35500000-0001-11B0-0000-000000000000";

		internal const string OSS_LIBID_MSSITLB_GUID = "0FF1CE16-0001-11B0-0000-000000000000";

		internal const string WSS_LIBID_RESOURCEMANAGER_GUID = "35500000-0002-11B0-0000-000000000000";

		internal const string OSS_LIBID_RESOURCEMANAGER_GUID = "0FF1CE16-0002-11B0-0000-000000000000";

		internal const string WSS_LIBID_MANAGED_GUID = "35500000-0003-11B0-0000-000000000000";

		internal const string OSS_LIBID_MANAGED_GUID = "0FF1CE16-0003-11B0-0000-000000000000";

		internal const string WSS_LIBID_NOTESCONNECTORTLB_GUID = "35500000-0004-11B0-0000-000000000000";

		internal const string OSS_LIBID_NOTESCONNECTORTLB_GUID = "0FF1CE16-0004-11B0-0000-000000000000";
	}

	internal class PROGID
	{
		internal const string WSSFeatureExtractorPlugin = "SPSearch0.FeatureExtractorPlugin";

		internal const string WSSFeatureExtractorPluginWithVersion = "SPSearch0.FeatureExtractorPlugin.1";

		internal const string OSSFeatureExtractorPlugin = "OSearch16.FeatureExtractorPlugin";

		internal const string OSSFeatureExtractorPluginWithVersion = "OSearch16.FeatureExtractorPlugin.1";

		internal const string WSSGatherMgr = "SPSearch0.GatherMgr";

		internal const string WSSGatherMgrWithVersion = "SPSearch0.GatherMgr.1";

		internal const string OSSGatherMgr = "OSearch16.GatherMgr";

		internal const string OSSGatherMgrWithVersion = "OSearch16.GatherMgr.1";

		internal const string WSSPropertyCache = "SPSearch0.PropertyCache";

		internal const string WSSPropertyCacheWithVersion = "SPSearch0.PropertyCache.1";

		internal const string OSSPropertyCache = "OSearch16.PropertyCache";

		internal const string OSSPropertyCacheWithVersion = "OSearch16.PropertyCache.1";

		internal const string WSSUrlMap = "SPSearch0.UrlMap";

		internal const string WSSUrlMapWithVersion = "SPSearch0.UrlMap.1";

		internal const string OSSUrlMap = "OSearch16.UrlMap";

		internal const string OSSUrlMapWithVersion = "OSearch16.UrlMap.1";

		internal const string WSSFileHandler = "SPSearch0.FileHandler";

		internal const string WSSFileHandlerWithVersion = "SPSearch0.FileHandler.1";

		internal const string OSSFileHandler = "OSearch16.FileHandler";

		internal const string OSSFileHandlerWithVersion = "OSearch16.FileHandler.1";

		internal const string WSSHttpHandler = "SPSearch0.HttpHandler";

		internal const string WSSHttpHandlerWithVersion = "SPSearch0.HttpHandler.1";

		internal const string OSSHttpHandler = "OSearch16.HttpHandler";

		internal const string OSSHttpHandlerWithVersion = "OSearch16.HttpHandler.1";

		internal const string WSSSTS3Handler = "SPSearch0.STS3Handler";

		internal const string WSSSTS3HandlerWithVersion = "SPSearch0.STS3Handler.1";

		internal const string OSSSTS3Handler = "OSearch16.STS3Handler";

		internal const string OSSSTS3HandlerWithVersion = "OSearch16.STS3Handler.1";

		internal const string WSSMatrixHandler = "SPSearch0.MatrixHandler";

		internal const string WSSMatrixHandlerWithVersion = "SPSearch0.MatrixHandler.1";

		internal const string OSSMatrixHandler = "OSearch16.MatrixHandler";

		internal const string OSSMatrixHandlerWithVersion = "OSearch16.MatrixHandler.1";

		internal const string WSSCSPSV2Helper = "SPSearch0.CSPSV2Helper";

		internal const string WSSCSPSV2HelperWithVersion = "SPSearch0.CSPSV2Helper.1";

		internal const string OSSCSPSV2Helper = "OSearch16.CSPSV2Helper";

		internal const string OSSCSPSV2HelperWithVersion = "OSearch16.CSPSV2Helper.1";

		internal const string WSSCSTS3Helper = "SPSearch0.CSTS3Helper";

		internal const string WSSCSTS3HelperWithVersion = "SPSearch0.CSTS3Helper.1";

		internal const string OSSCSTS3Helper = "OSearch16.CSTS3Helper";

		internal const string OSSCSTS3HelperWithVersion = "OSearch16.CSTS3Helper.1";

		internal const string WSSCSPHelper = "SPSearch0.CSPHelper";

		internal const string WSSCSPHelperWithVersion = "SPSearch0.CSPHelper.1";

		internal const string OSSCSPHelper = "OSearch16.CSPHelper";

		internal const string OSSCSPHelperWithVersion = "OSearch16.CSPHelper.1";

		internal const string WSSMapNotesByNetName = "SPSearch0.MapNotesByNetName";

		internal const string WSSMapNotesByNetNameWithVersion = "SPSearch0.MapNotesByNetName.1";

		internal const string OSSMapNotesByNetName = "OSearch16.MapNotesByNetName";

		internal const string OSSMapNotesByNetNameWithVersion = "OSearch16.MapNotesByNetName.1";

		internal const string WSSHelpConfigNotes = "SPSearch0.HelpConfigNotes";

		internal const string WSSHelpConfigNotesWithVersion = "SPSearch0.HelpConfigNotes.1";

		internal const string OSSHelpConfigNotes = "OSearch16.HelpConfigNotes";

		internal const string OSSHelpConfigNotesWithVersion = "OSearch16.HelpConfigNotes.1";

		internal const string WSSNotesConnector = "SPSearch0.NotesConnector";

		internal const string WSSNotesConnectorWithVersion = "SPSearch0.NotesConnector.1";

		internal const string OSSNotesConnector = "OSearch16.NotesConnector";

		internal const string OSSNotesConnectorWithVersion = "OSearch16.NotesConnector.1";

		internal const string WSSRecordLocalNotesConfiguration = "SPSearch0.RecordLocalNotesConfiguration";

		internal const string WSSRecordLocalNotesConfigurationWithVersion = "SPSearch0.RecordLocalNotesConfiguration.1";

		internal const string OSSRecordLocalNotesConfiguration = "OSearch16.RecordLocalNotesConfiguration";

		internal const string OSSRecordLocalNotesConfigurationWithVersion = "OSearch16.RecordLocalNotesConfiguration.1";

		internal const string WSSSearchNotesAdmin = "SPSearch0.SearchNotesAdmin";

		internal const string WSSSearchNotesAdminWithVersion = "SPSearch0.SearchNotesAdmin.1";

		internal const string OSSSearchNotesAdmin = "OSearch16.SearchNotesAdmin";

		internal const string OSSSearchNotesAdminWithVersion = "OSearch16.SearchNotesAdmin.1";

		internal const string WSSCHttpHelper = "SPSearch0.CHttpHelper";

		internal const string WSSCHttpHelperWithVersion = "SPSearch0.CHttpHelper.1";

		internal const string OSSCHttpHelper = "OSearch16.CHttpHelper";

		internal const string OSSCHttpHelperWithVersion = "OSearch16.CHttpHelper.1";

		internal const string WSSURIMapper = "SPSearch0.URIMapper";

		internal const string WSSURIMapperWithVersion = "SPSearch0.URIMapper.1";

		internal const string OSSURIMapper = "OSearch16.URIMapper";

		internal const string OSSURIMapperWithVersion = "OSearch16.URIMapper.1";

		internal const string WSSSearchServiceObj = "SPSearch0.SearchServiceObj";

		internal const string WSSSearchServiceObjWithVersion = "SPSearch0.SearchServiceObj.1";

		internal const string OSSSearchServiceObj = "OSearch16.SearchServiceObj";

		internal const string OSSSearchServiceObjWithVersion = "OSearch16.SearchServiceObj.1";

		internal const string WSSGatherTrx = "SPSearch0.GatherTrx";

		internal const string WSSGatherTrxWithVersion = "SPSearch0.GatherTrx.1";

		internal const string OSSGatherTrx = "OSearch16.GatherTrx";

		internal const string OSSGatherTrxWithVersion = "OSearch16.GatherTrx.1";

		internal const string WSSLoadLangRes = "SPSearch0.LoadLangRes";

		internal const string WSSLoadLangResWithVersion = "SPSearch0.LoadLangRes.1";

		internal const string OSSLoadLangRes = "OSearch16.LoadLangRes";

		internal const string OSSLoadLangResWithVersion = "OSearch16.LoadLangRes.1";

		internal const string WSSLangResManage = "SPSearch0.LangResManage";

		internal const string WSSLangResManageWithVersion = "SPSearch0.LangResManage.1";

		internal const string OSSLangResManage = "OSearch16.LangResManage";

		internal const string OSSLangResManageWithVersion = "OSearch16.LangResManage.1";

		internal const string WSSLanguageResource = "SPSearch0.LanguageResource";

		internal const string WSSLanguageResourceWithVersion = "SPSearch0.LanguageResource.1";

		internal const string OSSLanguageResource = "OSearch16.LanguageResource";

		internal const string OSSLanguageResourceWithVersion = "OSearch16.LanguageResource.1";

		internal const string WSSDirMonitorNotifier = "SPSearch0.DirMonitorNotifier";

		internal const string WSSDirMonitorNotifierWithVersion = "SPSearch0.DirMonitorNotifier.1";

		internal const string OSSDirMonitorNotifier = "OSearch16.DirMonitorNotifier";

		internal const string OSSDirMonitorNotifierWithVersion = "OSearch16.DirMonitorNotifier.1";

		internal const string WSSGatherer = "SPSearch0.Gatherer";

		internal const string WSSGathererWithVersion = "SPSearch0.Gatherer.1";

		internal const string OSSGatherer = "OSearch16.Gatherer";

		internal const string OSSGathererWithVersion = "OSearch16.Gatherer.1";

		internal const string WSSBackoffController = "SPSearch0.BackoffController";

		internal const string WSSBackoffControllerWithVersion = "SPSearch0.BackoffController.1";

		internal const string OSSBackoffController = "OSearch16.BackoffController";

		internal const string OSSBackoffControllerWithVersion = "OSearch16.BackoffController.1";

		internal const string WSSNullWB = "SPSearch0.NullWB";

		internal const string WSSNullWBWithVersion = "SPSearch0.NullWB.1";

		internal const string OSSNullWB = "OSearch16.NullWB";

		internal const string OSSNullWBWithVersion = "OSearch16.NullWB.1";

		internal const string WSSGathererLogFileProvider = "SPSearch0.GathererLogFileProvider";

		internal const string WSSGathererLogFileProviderWithVersion = "SPSearch0.GathererLogFileProvider.1";

		internal const string OSSGathererLogFileProvider = "OSearch16.GathererLogFileProvider";

		internal const string OSSGathererLogFileProviderWithVersion = "OSearch16.GathererLogFileProvider.1";

		internal const string WSSIndexer = "SPSearch0.Indexer";

		internal const string WSSIndexerWithVersion = "SPSearch0.Indexer.1";

		internal const string OSSIndexer = "OSearch16.Indexer";

		internal const string OSSIndexerWithVersion = "OSearch16.Indexer.1";

		internal const string WSSFilterRegistration = "SPSearch0.FilterRegistration";

		internal const string WSSFilterRegistrationWithVersion = "SPSearch0.FilterRegistration.1";

		internal const string OSSFilterRegistration = "OSearch16.FilterRegistration";

		internal const string OSSFilterRegistrationWithVersion = "OSearch16.FilterRegistration.1";

		internal const string WSSCommandCreator = "SPSearch0.CommandCreator";

		internal const string WSSCommandCreatorWithVersion = "SPSearch0.CommandCreator.1";

		internal const string OSSCommandCreator = "OSearch16.CommandCreator";

		internal const string OSSCommandCreatorWithVersion = "OSearch16.CommandCreator.1";

		internal const string WSSAnchorPlugin = "SPSearch0.AnchorPlugin";

		internal const string WSSAnchorPluginWithVersion = "SPSearch0.AnchorPlugin.1";

		internal const string OSSAnchorPlugin = "OSearch16.AnchorPlugin";

		internal const string OSSAnchorPluginWithVersion = "OSearch16.AnchorPlugin.1";

		internal const string WSSScopesPlugin = "SPSearch0.ScopesPlugin";

		internal const string WSSScopesPluginWithVersion = "SPSearch0.ScopesPlugin.1";

		internal const string OSSScopesPlugin = "OSearch16.ScopesPlugin";

		internal const string OSSScopesPluginWithVersion = "OSearch16.ScopesPlugin.1";

		internal const string WSSNlCiIndex = "SPSearch0.NlCiIndex";

		internal const string WSSNlCiIndexWithVersion = "SPSearch0.NlCiIndex.1";

		internal const string OSSNlCiIndex = "OSearch16.NlCiIndex";

		internal const string OSSNlCiIndexWithVersion = "OSearch16.NlCiIndex.1";

		internal const string WSSEmbeddedGatherMgr = "SPSearch0.EmbeddedGatherMgr";

		internal const string WSSEmbeddedGatherMgrWithVersion = "SPSearch0.EmbeddedGatherMgr.1";

		internal const string OSSEmbeddedGatherMgr = "OSearch16.EmbeddedGatherMgr";

		internal const string OSSEmbeddedGatherMgrWithVersion = "OSearch16.EmbeddedGatherMgr.1";

		internal const string WSSContentPI = "SPSearch0.ContentPI";

		internal const string WSSContentPIWithVersion = "SPSearch0.ContentPI.1";

		internal const string OSSContentPI = "OSearch16.ContentPI";

		internal const string OSSContentPIWithVersion = "OSearch16.ContentPI.1";

		internal const string WSSMSSLAD = "SPSearch0.MSSLAD";

		internal const string WSSMSSLADWithVersion = "SPSearch0.MSSLAD.1";

		internal const string OSSMSSLAD = "OSearch16.MSSLAD";

		internal const string OSSMSSLADWithVersion = "OSearch16.MSSLAD.1";

		internal const string WSSManagedSqlSession = "SPSearch0.ManagedSqlSession";

		internal const string WSSManagedSqlSessionWithVersion = "SPSearch0.ManagedSqlSession.1";

		internal const string OSSManagedSqlSession = "OSearch16.ManagedSqlSession";

		internal const string OSSManagedSqlSessionWithVersion = "OSearch16.ManagedSqlSession.1";

		internal const string WSSCrawlerCache = "SPSearch0.CrawlerCache";

		internal const string WSSCrawlerCacheWithVersion = "SPSearch0.CrawlerCache.1";

		internal const string OSSCrawlerCache = "OSearch16.CrawlerCache";

		internal const string OSSCrawlerCacheWithVersion = "OSearch16.CrawlerCache.1";

		internal const string WSSSitemapHandler = "SPSearch0.SitemapHandler";

		internal const string WSSSitemapHandlerWithVersion = "SPSearch0.SitemapHandler.1";

		internal const string OSSSitemapHandler = "OSearch16.SitemapHandler";

		internal const string OSSSitemapHandlerWithVersion = "OSearch16.SitemapHandler.1";

		internal const string WSSFTEQuery = "SPSearch0.FTEQuery";

		internal const string WSSFTEQueryWithVersion = "SPSearch0.FTEQuery.1";

		internal const string OSSFTEQuery = "OSearch16.FTEQuery";

		internal const string OSSFTEQueryWithVersion = "OSearch16.FTEQuery.1";

		internal const string WSSCSSFeedersManager = "SPSearch0.CSSFeedersManager";

		internal const string WSSCSSFeedersManagerWithVersion = "SPSearch0.CSSFeedersManager.1";

		internal const string OSSCSSFeedersManager = "OSearch16.CSSFeedersManager";

		internal const string OSSCSSFeedersManagerWithVersion = "OSearch16.CSSFeedersManager.1";

		internal const string WSSAzureServiceProxy = "SPSearch0.AzureServiceProxy";

		internal const string WSSAzureServiceProxyWithVersion = "SPSearch0.AzureServiceProxy.1";

		internal const string OSSAzureServiceProxy = "OSearch16.AzureServiceProxy";

		internal const string OSSAzureServiceProxyWithVersion = "OSearch16.AzureServiceProxy.1";

		internal const string WSSSPHandler = "SPSearch0.SPHandler";

		internal const string WSSSPHandlerWithVersion = "SPSearch0.SPHandler.1";

		internal const string OSSSPHandler = "OSearch16.SPHandler";

		internal const string OSSSPHandlerWithVersion = "OSearch16.SPHandler.1";

		internal const string WSSAzurePI = "SPSearch0.AzurePI";

		internal const string WSSAzurePIWithVersion = "SPSearch0.AzurePI.1";

		internal const string OSSAzurePI = "OSearch16.AzurePI";

		internal const string OSSAzurePIWithVersion = "OSearch16.AzurePI.1";

		internal const string WSSParserProxy = "SPSearch0.ParserProxy";

		internal const string WSSParserProxyWithVersion = "SPSearch0.ParserProxy.1";

		internal const string OSSParserProxy = "OSearch16.ParserProxy";

		internal const string OSSParserProxyWithVersion = "OSearch16.ParserProxy.1";

		internal const string WSSFlightingProxy = "SPSearch0.FlightingProxy";

		internal const string WSSFlightingProxyWithVersion = "SPSearch0.FlightingProxy.1";

		internal const string OSSFlightingProxy = "OSearch16.FlightingProxy";

		internal const string OSSFlightingProxyWithVersion = "OSearch16.FlightingProxy.1";
	}

	internal class Interface
	{
		internal const string WSS_IID_IxCatAdmin_GUID = "35500000-0102-0000-0000-000000000000";

		internal const string OSS_IID_IxCatAdmin_GUID = "0FF1CE16-0102-0000-0000-000000000000";

		internal const string WSS_IID_IxCatAdmin2_GUID = "35500000-0103-0000-0000-000000000000";

		internal const string OSS_IID_IxCatAdmin2_GUID = "0FF1CE16-0103-0000-0000-000000000000";

		internal const string WSS_IID_ICatalogSearchServerList_GUID = "35500000-0104-0000-0000-000000000000";

		internal const string OSS_IID_ICatalogSearchServerList_GUID = "0FF1CE16-0104-0000-0000-000000000000";

		internal const string WSS_IID_IIndexDs_GUID = "35500000-0105-0000-0000-000000000000";

		internal const string OSS_IID_IIndexDs_GUID = "0FF1CE16-0105-0000-0000-000000000000";

		internal const string WSS_IID_ICatalogProperties_GUID = "35500000-0106-0000-0000-000000000000";

		internal const string OSS_IID_ICatalogProperties_GUID = "0FF1CE16-0106-0000-0000-000000000000";

		internal const string WSS_IID_IPluginManagerConfig_GUID = "35500000-0107-0000-0000-000000000000";

		internal const string OSS_IID_IPluginManagerConfig_GUID = "0FF1CE16-0107-0000-0000-000000000000";

		internal const string WSS_IID_ISearchSchema_GUID = "35500000-0108-0000-0000-000000000000";

		internal const string OSS_IID_ISearchSchema_GUID = "0FF1CE16-0108-0000-0000-000000000000";

		internal const string WSS_IID_IColumn_GUID = "35500000-0109-0000-0000-000000000000";

		internal const string OSS_IID_IColumn_GUID = "0FF1CE16-0109-0000-0000-000000000000";

		internal const string WSS_IID_IColumns_GUID = "35500000-010A-0000-0000-000000000000";

		internal const string OSS_IID_IColumns_GUID = "0FF1CE16-010A-0000-0000-000000000000";

		internal const string WSS_IID_IStoplist_GUID = "35500000-010B-0000-0000-000000000000";

		internal const string OSS_IID_IStoplist_GUID = "0FF1CE16-010B-0000-0000-000000000000";

		internal const string WSS_IID_IStoplists_GUID = "35500000-010C-0000-0000-000000000000";

		internal const string OSS_IID_IStoplists_GUID = "0FF1CE16-010C-0000-0000-000000000000";

		internal const string WSS_IID_ILMAuthenticate_GUID = "35500000-010D-0000-0000-000000000000";

		internal const string OSS_IID_ILMAuthenticate_GUID = "0FF1CE16-010D-0000-0000-000000000000";

		internal const string WSS_IID_IGatherSiteHits_GUID = "35500000-010E-0000-0000-000000000000";

		internal const string OSS_IID_IGatherSiteHits_GUID = "0FF1CE16-010E-0000-0000-000000000000";

		internal const string WSS_IID_IGatherSiteHit_GUID = "35500000-010F-0000-0000-000000000000";

		internal const string OSS_IID_IGatherSiteHit_GUID = "0FF1CE16-010F-0000-0000-000000000000";

		internal const string WSS_IID_IApplicationPlugins_GUID = "35500000-0110-0000-0000-000000000000";

		internal const string OSS_IID_IApplicationPlugins_GUID = "0FF1CE16-0110-0000-0000-000000000000";

		internal const string WSS_IID_IApplicationPlugin_GUID = "35500000-0111-0000-0000-000000000000";

		internal const string OSS_IID_IApplicationPlugin_GUID = "0FF1CE16-0111-0000-0000-000000000000";

		internal const string WSS_IID_IPlugins_GUID = "35500000-0112-0000-0000-000000000000";

		internal const string OSS_IID_IPlugins_GUID = "0FF1CE16-0112-0000-0000-000000000000";

		internal const string WSS_IID_IPlugin_GUID = "35500000-0113-0000-0000-000000000000";

		internal const string OSS_IID_IPlugin_GUID = "0FF1CE16-0113-0000-0000-000000000000";

		internal const string WSS_IID_IPlugin2_GUID = "35500000-0114-0000-0000-000000000000";

		internal const string OSS_IID_IPlugin2_GUID = "0FF1CE16-0114-0000-0000-000000000000";

		internal const string WSS_IID_ISiteRestrictions_GUID = "35500000-0115-0000-0000-000000000000";

		internal const string OSS_IID_ISiteRestrictions_GUID = "0FF1CE16-0115-0000-0000-000000000000";

		internal const string WSS_IID_ISiteRestriction_GUID = "35500000-0116-0000-0000-000000000000";

		internal const string OSS_IID_ISiteRestriction_GUID = "0FF1CE16-0116-0000-0000-000000000000";

		internal const string WSS_IID_ISiteRestriction2_GUID = "35500000-0117-0000-0000-000000000000";

		internal const string OSS_IID_ISiteRestriction2_GUID = "0FF1CE16-0117-0000-0000-000000000000";

		internal const string WSS_IID_ISitePaths_GUID = "35500000-0118-0000-0000-000000000000";

		internal const string OSS_IID_ISitePaths_GUID = "0FF1CE16-0118-0000-0000-000000000000";

		internal const string WSS_IID_ISitePath_GUID = "35500000-0119-0000-0000-000000000000";

		internal const string OSS_IID_ISitePath_GUID = "0FF1CE16-0119-0000-0000-000000000000";

		internal const string WSS_IID_ISitePath2_GUID = "35500000-011A-0000-0000-000000000000";

		internal const string OSS_IID_ISitePath2_GUID = "0FF1CE16-011A-0000-0000-000000000000";

		internal const string WSS_IID_IExtensions_GUID = "35500000-011B-0000-0000-000000000000";

		internal const string OSS_IID_IExtensions_GUID = "0FF1CE16-011B-0000-0000-000000000000";

		internal const string WSS_IID_IExtension_GUID = "35500000-011C-0000-0000-000000000000";

		internal const string OSS_IID_IExtension_GUID = "0FF1CE16-011C-0000-0000-000000000000";

		internal const string WSS_IID_IContentSource_GUID = "35500000-011D-0000-0000-000000000000";

		internal const string OSS_IID_IContentSource_GUID = "0FF1CE16-011D-0000-0000-000000000000";

		internal const string WSS_IID_IContentSources_GUID = "35500000-011E-0000-0000-000000000000";

		internal const string OSS_IID_IContentSources_GUID = "0FF1CE16-011E-0000-0000-000000000000";

		internal const string WSS_IID_IStartAddresses_GUID = "35500000-011F-0000-0000-000000000000";

		internal const string OSS_IID_IStartAddresses_GUID = "0FF1CE16-011F-0000-0000-000000000000";

		internal const string WSS_IID_IStartAddresses2_GUID = "35500000-0120-0000-0000-000000000000";

		internal const string OSS_IID_IStartAddresses2_GUID = "0FF1CE16-0120-0000-0000-000000000000";

		internal const string WSS_IID_IStartAddress_GUID = "35500000-0121-0000-0000-000000000000";

		internal const string OSS_IID_IStartAddress_GUID = "0FF1CE16-0121-0000-0000-000000000000";

		internal const string WSS_IID_IPropagationManager_GUID = "35500000-0124-0000-0000-000000000000";

		internal const string OSS_IID_IPropagationManager_GUID = "0FF1CE16-0124-0000-0000-000000000000";

		internal const string WSS_IID_IMappings_GUID = "35500000-0125-0000-0000-000000000000";

		internal const string OSS_IID_IMappings_GUID = "0FF1CE16-0125-0000-0000-000000000000";

		internal const string WSS_IID_IMapping_GUID = "35500000-0126-0000-0000-000000000000";

		internal const string OSS_IID_IMapping_GUID = "0FF1CE16-0126-0000-0000-000000000000";

		internal const string WSS_IID_IProtocols_GUID = "35500000-0127-0000-0000-000000000000";

		internal const string OSS_IID_IProtocols_GUID = "0FF1CE16-0127-0000-0000-000000000000";

		internal const string WSS_IID_IProtocol_GUID = "35500000-0128-0000-0000-000000000000";

		internal const string OSS_IID_IProtocol_GUID = "0FF1CE16-0128-0000-0000-000000000000";

		internal const string WSS_IID_IProtocol2_GUID = "35500000-0129-0000-0000-000000000000";

		internal const string OSS_IID_IProtocol2_GUID = "0FF1CE16-0129-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogs_GUID = "35500000-012A-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogs_GUID = "0FF1CE16-012A-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLog_GUID = "35500000-012B-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLog_GUID = "0FF1CE16-012B-0000-0000-000000000000";

		internal const string WSS_IID_ISearchAccessList_GUID = "35500000-012C-0000-0000-000000000000";

		internal const string OSS_IID_ISearchAccessList_GUID = "0FF1CE16-012C-0000-0000-000000000000";

		internal const string WSS_IID_IObjCreator_GUID = "35500000-012D-0000-0000-000000000000";

		internal const string OSS_IID_IObjCreator_GUID = "0FF1CE16-012D-0000-0000-000000000000";

		internal const string WSS_IID_IObjCreatorAuth_GUID = "35500000-012E-0000-0000-000000000000";

		internal const string OSS_IID_IObjCreatorAuth_GUID = "0FF1CE16-012E-0000-0000-000000000000";

		internal const string WSS_IID_IApplicationProtocol_GUID = "35500000-012F-0000-0000-000000000000";

		internal const string OSS_IID_IApplicationProtocol_GUID = "0FF1CE16-012F-0000-0000-000000000000";

		internal const string WSS_IID_IApplicationProtocols_GUID = "35500000-0130-0000-0000-000000000000";

		internal const string OSS_IID_IApplicationProtocols_GUID = "0FF1CE16-0130-0000-0000-000000000000";

		internal const string WSS_IID_IGatherProjectAdmin_GUID = "35500000-0131-0000-0000-000000000000";

		internal const string OSS_IID_IGatherProjectAdmin_GUID = "0FF1CE16-0131-0000-0000-000000000000";

		internal const string WSS_IID_IGatherProjectAdmin2_GUID = "35500000-0132-0000-0000-000000000000";

		internal const string OSS_IID_IGatherProjectAdmin2_GUID = "0FF1CE16-0132-0000-0000-000000000000";

		internal const string WSS_IID_IGatherProjectAdmin3_GUID = "35500000-0133-0000-0000-000000000000";

		internal const string OSS_IID_IGatherProjectAdmin3_GUID = "0FF1CE16-0133-0000-0000-000000000000";

		internal const string WSS_IID_IGatherApplication_GUID = "35500000-0134-0000-0000-000000000000";

		internal const string OSS_IID_IGatherApplication_GUID = "0FF1CE16-0134-0000-0000-000000000000";

		internal const string WSS_IID_IGatherApplication2_GUID = "35500000-0135-0000-0000-000000000000";

		internal const string OSS_IID_IGatherApplication2_GUID = "0FF1CE16-0135-0000-0000-000000000000";

		internal const string WSS_IID_IGatherApplications_GUID = "35500000-0136-0000-0000-000000000000";

		internal const string OSS_IID_IGatherApplications_GUID = "0FF1CE16-0136-0000-0000-000000000000";

		internal const string WSS_IID_IGatherApplications2_GUID = "35500000-0137-0000-0000-000000000000";

		internal const string OSS_IID_IGatherApplications2_GUID = "0FF1CE16-0137-0000-0000-000000000000";

		internal const string WSS_IID_IGatherManagerAdmin_GUID = "35500000-0138-0000-0000-000000000000";

		internal const string OSS_IID_IGatherManagerAdmin_GUID = "0FF1CE16-0138-0000-0000-000000000000";

		internal const string WSS_IID_IGatherManagerAdmin2_GUID = "35500000-0139-0000-0000-000000000000";

		internal const string OSS_IID_IGatherManagerAdmin2_GUID = "0FF1CE16-0139-0000-0000-000000000000";

		internal const string WSS_IID_IGatherManagerAdmin3_GUID = "35500000-013A-0000-0000-000000000000";

		internal const string OSS_IID_IGatherManagerAdmin3_GUID = "0FF1CE16-013A-0000-0000-000000000000";

		internal const string WSS_IID_IProjects_GUID = "35500000-013B-0000-0000-000000000000";

		internal const string OSS_IID_IProjects_GUID = "0FF1CE16-013B-0000-0000-000000000000";

		internal const string WSS_IID_IProjects2_GUID = "35500000-013C-0000-0000-000000000000";

		internal const string OSS_IID_IProjects2_GUID = "0FF1CE16-013C-0000-0000-000000000000";

		internal const string WSS_IID_IHelpConfigOleDb_GUID = "35500000-013D-0000-0000-000000000000";

		internal const string OSS_IID_IHelpConfigOleDb_GUID = "0FF1CE16-013D-0000-0000-000000000000";

		internal const string WSS_IID_ISearchOleDbAdmin_GUID = "35500000-013E-0000-0000-000000000000";

		internal const string OSS_IID_ISearchOleDbAdmin_GUID = "0FF1CE16-013E-0000-0000-000000000000";

		internal const string WSS_IID_ISearchService_GUID = "35500000-013F-0000-0000-000000000000";

		internal const string OSS_IID_ISearchService_GUID = "0FF1CE16-013F-0000-0000-000000000000";

		internal const string WSS_IID_IDCOMServiceStatus_GUID = "35500000-0140-0000-0000-000000000000";

		internal const string OSS_IID_IDCOMServiceStatus_GUID = "0FF1CE16-0140-0000-0000-000000000000";

		internal const string WSS_IID_IGatherAdmin_GUID = "35500000-0141-0000-0000-000000000000";

		internal const string OSS_IID_IGatherAdmin_GUID = "0FF1CE16-0141-0000-0000-000000000000";

		internal const string WSS_IID_IGatherAdmin2_GUID = "35500000-0142-0000-0000-000000000000";

		internal const string OSS_IID_IGatherAdmin2_GUID = "0FF1CE16-0142-0000-0000-000000000000";

		internal const string WSS_IID_IGatherAdmin3_GUID = "35500000-0143-0000-0000-000000000000";

		internal const string OSS_IID_IGatherAdmin3_GUID = "0FF1CE16-0143-0000-0000-000000000000";

		internal const string WSS_IID_IGatherNotify_GUID = "35500000-0144-0000-0000-000000000000";

		internal const string OSS_IID_IGatherNotify_GUID = "0FF1CE16-0144-0000-0000-000000000000";

		internal const string WSS_IID_IManageLanguageResources_GUID = "35500000-0145-0000-0000-000000000000";

		internal const string OSS_IID_IManageLanguageResources_GUID = "0FF1CE16-0145-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogStatistics_GUID = "35500000-0146-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogStatistics_GUID = "0FF1CE16-0146-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogCrawlsNumbers_GUID = "35500000-0147-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogCrawlsNumbers_GUID = "0FF1CE16-0147-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogErrorCodes_GUID = "35500000-0148-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogErrorCodes_GUID = "0FF1CE16-0148-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogStartAddresses_GUID = "35500000-0149-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogStartAddresses_GUID = "0FF1CE16-0149-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogTransactionTypes_GUID = "35500000-014A-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogTransactionTypes_GUID = "0FF1CE16-014A-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogHosts_GUID = "35500000-014B-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogHosts_GUID = "0FF1CE16-014B-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogCrawl_GUID = "35500000-014C-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogCrawl_GUID = "0FF1CE16-014C-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogCrawlNumbers_GUID = "35500000-014D-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogCrawlNumbers_GUID = "0FF1CE16-014D-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogErrorCode_GUID = "35500000-014E-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogErrorCode_GUID = "0FF1CE16-014E-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogStartAddress_GUID = "35500000-014F-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogStartAddress_GUID = "0FF1CE16-014F-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogTransactionType_GUID = "35500000-0150-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogTransactionType_GUID = "0FF1CE16-0150-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogHost_GUID = "35500000-0151-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogHost_GUID = "0FF1CE16-0151-0000-0000-000000000000";

		internal const string WSS_IID_IQueryGatherLogStatistics_GUID = "35500000-0152-0000-0000-000000000000";

		internal const string OSS_IID_IQueryGatherLogStatistics_GUID = "0FF1CE16-0152-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogStartAddressGlobal_GUID = "35500000-0153-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogStartAddressGlobal_GUID = "0FF1CE16-0153-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogStartAddressesGlobal_GUID = "35500000-0154-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogStartAddressesGlobal_GUID = "0FF1CE16-0154-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogRecord_GUID = "35500000-0155-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogRecord_GUID = "0FF1CE16-0155-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogRecord2_GUID = "35500000-0156-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogRecord2_GUID = "0FF1CE16-0156-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogResult_GUID = "35500000-0157-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogResult_GUID = "0FF1CE16-0157-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogQuery_GUID = "35500000-0158-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogQuery_GUID = "0FF1CE16-0158-0000-0000-000000000000";

		internal const string WSS_IID_ICmdLineParser_GUID = "35500000-0159-0000-0000-000000000000";

		internal const string OSS_IID_ICmdLineParser_GUID = "0FF1CE16-0159-0000-0000-000000000000";

		internal const string WSS_IID_ISearchHelp_GUID = "35500000-015A-0000-0000-000000000000";

		internal const string OSS_IID_ISearchHelp_GUID = "0FF1CE16-015A-0000-0000-000000000000";

		internal const string WSS_IID_ISearchNameList_GUID = "35500000-015B-0000-0000-000000000000";

		internal const string OSS_IID_ISearchNameList_GUID = "0FF1CE16-015B-0000-0000-000000000000";

		internal const string WSS_IID_ISearchNameObj_GUID = "35500000-015C-0000-0000-000000000000";

		internal const string OSS_IID_ISearchNameObj_GUID = "0FF1CE16-015C-0000-0000-000000000000";

		internal const string WSS_IID_ISearchNameAndDescriptionList_GUID = "35500000-015D-0000-0000-000000000000";

		internal const string OSS_IID_ISearchNameAndDescriptionList_GUID = "0FF1CE16-015D-0000-0000-000000000000";

		internal const string WSS_IID_ISearchNameAndDescriptionObj_GUID = "35500000-015E-0000-0000-000000000000";

		internal const string OSS_IID_ISearchNameAndDescriptionObj_GUID = "0FF1CE16-015E-0000-0000-000000000000";

		internal const string WSS_IID_ISearchColumnList_GUID = "35500000-015F-0000-0000-000000000000";

		internal const string OSS_IID_ISearchColumnList_GUID = "0FF1CE16-015F-0000-0000-000000000000";

		internal const string WSS_IID_ISearchColumnObj_GUID = "35500000-0160-0000-0000-000000000000";

		internal const string OSS_IID_ISearchColumnObj_GUID = "0FF1CE16-0160-0000-0000-000000000000";

		internal const string WSS_IID_ISearchOleDbConfigs_GUID = "35500000-0161-0000-0000-000000000000";

		internal const string OSS_IID_ISearchOleDbConfigs_GUID = "0FF1CE16-0161-0000-0000-000000000000";

		internal const string WSS_IID_ISearchOleDbConfig_GUID = "35500000-0162-0000-0000-000000000000";

		internal const string OSS_IID_ISearchOleDbConfig_GUID = "0FF1CE16-0162-0000-0000-000000000000";

		internal const string WSS_IID_IGatherLogCrawls_GUID = "35500000-0163-0000-0000-000000000000";

		internal const string OSS_IID_IGatherLogCrawls_GUID = "0FF1CE16-0163-0000-0000-000000000000";

		internal const string WSS_IID_IQLogWriter_GUID = "35500000-0164-0000-0000-000000000000";

		internal const string OSS_IID_IQLogWriter_GUID = "0FF1CE16-0164-0000-0000-000000000000";

		internal const string WSS_IID_IGatherNotify2_GUID = "35500000-0165-0000-0000-000000000000";

		internal const string OSS_IID_IGatherNotify2_GUID = "0FF1CE16-0165-0000-0000-000000000000";

		internal const string WSS_IID_IGatherNotify3_GUID = "35500000-0166-0000-0000-000000000000";

		internal const string OSS_IID_IGatherNotify3_GUID = "0FF1CE16-0166-0000-0000-000000000000";

		internal const string WSS_IID_ISTSConfigHelper_GUID = "35500000-0167-0000-0000-000000000000";

		internal const string OSS_IID_ISTSConfigHelper_GUID = "0FF1CE16-0167-0000-0000-000000000000";

		internal const string WSS_IID_IEnumScheduledTasks_GUID = "35500000-0168-0000-0000-000000000000";

		internal const string OSS_IID_IEnumScheduledTasks_GUID = "0FF1CE16-0168-0000-0000-000000000000";

		internal const string WSS_IID_IScheduleTrigger_GUID = "35500000-0169-0000-0000-000000000000";

		internal const string OSS_IID_IScheduleTrigger_GUID = "0FF1CE16-0169-0000-0000-000000000000";

		internal const string WSS_IID_IScheduledTask_GUID = "35500000-016A-0000-0000-000000000000";

		internal const string OSS_IID_IScheduledTask_GUID = "0FF1CE16-016A-0000-0000-000000000000";

		internal const string WSS_IID_IScheduler_GUID = "35500000-016B-0000-0000-000000000000";

		internal const string OSS_IID_IScheduler_GUID = "0FF1CE16-016B-0000-0000-000000000000";

		internal const string WSS_IID_ISPSBackup_GUID = "35500000-016D-0000-0000-000000000000";

		internal const string OSS_IID_ISPSBackup_GUID = "0FF1CE16-016D-0000-0000-000000000000";

		internal const string WSS_IID_IFilterSetParameters_GUID = "35500000-016E-0000-0000-000000000000";

		internal const string OSS_IID_IFilterSetParameters_GUID = "0FF1CE16-016E-0000-0000-000000000000";

		internal const string WSS_IID_IGatherProjectAdmin4_GUID = "35500000-016F-0000-0000-000000000000";

		internal const string OSS_IID_IGatherProjectAdmin4_GUID = "0FF1CE16-016F-0000-0000-000000000000";

		internal const string WSS_IID_ISPSUrlMap_GUID = "35500000-0172-0000-0000-000000000000";

		internal const string OSS_IID_ISPSUrlMap_GUID = "0FF1CE16-0172-0000-0000-000000000000";

		internal const string WSS_IID_ISPHelper_GUID = "35500000-0173-0000-0000-000000000000";

		internal const string OSS_IID_ISPHelper_GUID = "35500000-0173-0000-0000-000000000000";

		internal const string WSS_IID_IHttpHelper_GUID = "35500000-0174-0000-0000-000000000000";

		internal const string OSS_IID_IHttpHelper_GUID = "35500000-0174-0000-0000-000000000000";

		internal const string WSS_IID_ISPSV2Helper_GUID = "35500000-0176-0000-0000-000000000000";

		internal const string OSS_IID_ISPSV2Helper_GUID = "35500000-0176-0000-0000-000000000000";

		internal const string WSS_IID_ISTS3Helper_GUID = "35500000-0177-0000-0000-000000000000";

		internal const string OSS_IID_ISTS3Helper_GUID = "35500000-0177-0000-0000-000000000000";

		internal const string WSS_IID_IHostPlugin_GUID = "35500000-0178-0000-0000-000000000000";

		internal const string OSS_IID_IHostPlugin_GUID = "0FF1CE16-0178-0000-0000-000000000000";

		internal const string WSS_IID_INotesData_GUID = "35500000-0179-0000-0000-000000000000";

		internal const string OSS_IID_INotesData_GUID = "0FF1CE16-0179-0000-0000-000000000000";

		internal const string WSS_IID_IManagedSqlSession_GUID = "35500000-017A-0000-0000-000000000000";

		internal const string OSS_IID_IManagedSqlSession_GUID = "0FF1CE16-017A-0000-0000-000000000000";

		internal const string WSS_IID_ICrawlerCache_GUID = "35500000-017B-0000-0000-000000000000";

		internal const string OSS_IID_ICrawlerCache_GUID = "0FF1CE16-017B-0000-0000-000000000000";

		internal const string WSS_IID_IFTEWordSink_GUID = "0FF1CE16-0180-0000-0000-000000000000";

		internal const string OSS_IID_IFTEWordSink_GUID = "0FF1CE16-0180-0000-0000-000000000000";

		internal const string WSS_IID_IFTEQuery_GUID = "35500000-0181-0000-0000-000000000000";

		internal const string OSS_IID_IFTEQuery_GUID = "0FF1CE16-0181-0000-0000-000000000000";

		internal const string WSS_IID_ICSSFeedersManager_GUID = "35500000-0182-0000-0000-000000000000";

		internal const string OSS_IID_ICSSFeedersManager_GUID = "0FF1CE16-0182-0000-0000-000000000000";

		internal const string WSS_IID_ICompleteDocument_GUID = "35500000-0183-0000-0000-000000000000";

		internal const string OSS_IID_ICompleteDocument_GUID = "0FF1CE16-0183-0000-0000-000000000000";

		internal const string WSS_IID_IAzureServiceProxy_GUID = "35500000-0184-0000-0000-000000000000";

		internal const string OSS_IID_IAzureServiceProxy_GUID = "0FF1CE16-0184-0000-0000-000000000000";

		internal const string WSS_IID_IParserProxy_GUID = "35500000-0185-0000-0000-000000000000";

		internal const string OSS_IID_IParserProxy_GUID = "0FF1CE16-0185-0000-0000-000000000000";

		internal const string WSS_IID_IFlightingProxy_GUID = "35500000-0186-0000-0000-000000000000";

		internal const string OSS_IID_IFlightingProxy_GUID = "0FF1CE16-0186-0000-0000-000000000000";
	}

	internal class Structure
	{
		internal const string WSS_STRUCT_sSite3Header_GUID = "35500000-1004-0000-0000-000000000000";

		internal const string OSS_STRUCT_sSite3Header_GUID = "0FF1CE16-1004-0000-0000-000000000000";

		internal const string WSS_STRUCT_sContentDatabaseHeader_GUID = "35500000-1005-0000-0000-000000000000";

		internal const string OSS_STRUCT_sContentDatabaseHeader_GUID = "0FF1CE16-1005-0000-0000-000000000000";

		internal const string WSS_STRUCT_sSite3_GUID = "35500000-1006-0000-0000-000000000000";

		internal const string OSS_STRUCT_sSite3_GUID = "0FF1CE16-1006-0000-0000-000000000000";

		internal const string WSS_STRUCT_sWeb3Header_GUID = "35500000-1007-0000-0000-000000000000";

		internal const string OSS_STRUCT_sWeb3Header_GUID = "0FF1CE16-1007-0000-0000-000000000000";

		internal const string WSS_STRUCT_sWeb3_GUID = "35500000-1008-0000-0000-000000000000";

		internal const string OSS_STRUCT_sWeb3_GUID = "0FF1CE16-1008-0000-0000-000000000000";

		internal const string WSS_STRUCT_sList3Header_GUID = "35500000-1009-0000-0000-000000000000";

		internal const string OSS_STRUCT_sList3Header_GUID = "0FF1CE16-1009-0000-0000-000000000000";

		internal const string WSS_STRUCT_sList3_GUID = "35500000-100A-0000-0000-000000000000";

		internal const string OSS_STRUCT_sList3_GUID = "0FF1CE16-100A-0000-0000-000000000000";

		internal const string WSS_STRUCT_sListItemWithBlob_GUID = "35500000-100B-0000-0000-000000000000";

		internal const string OSS_STRUCT_sListItemWithBlob_GUID = "0FF1CE16-100B-0000-0000-000000000000";

		internal const string WSS_STRUCT_sPermission3_GUID = "35500000-100C-0000-0000-000000000000";

		internal const string OSS_STRUCT_sPermission3_GUID = "0FF1CE16-100C-0000-0000-000000000000";

		internal const string WSS_STRUCT_sFPUrl3_GUID = "35500000-100D-0000-0000-000000000000";

		internal const string OSS_STRUCT_sFPUrl3_GUID = "0FF1CE16-100D-0000-0000-000000000000";

		internal const string WSS_STRUCT_sChange_GUID = "35500000-100E-0000-0000-000000000000";

		internal const string OSS_STRUCT_sChange_GUID = "0FF1CE16-100E-0000-0000-000000000000";

		internal const string WSS_STRUCT_SPSSite_GUID = "35500000-100F-0000-0000-000000000000";

		internal const string OSS_STRUCT_SPSSite_GUID = "0FF1CE16-100F-0000-0000-000000000000";

		internal const string WSS_STRUCT_SPSItem_GUID = "35500000-1010-0000-0000-000000000000";

		internal const string OSS_STRUCT_SPSItem_GUID = "0FF1CE16-1010-0000-0000-000000000000";

		internal const string WSS_STRUCT_SPSPropValue_GUID = "35500000-1011-0000-0000-000000000000";

		internal const string OSS_STRUCT_SPSPropValue_GUID = "0FF1CE16-1011-0000-0000-000000000000";

		internal const string WSS_STRUCT_sListItem_GUID = "35500000-1012-0000-0000-000000000000";

		internal const string OSS_STRUCT_sListItem_GUID = "0FF1CE16-1012-0000-0000-000000000000";

		internal const string WSS_STRUCT_sProperty_GUID = "35500000-1013-0000-0000-000000000000";

		internal const string OSS_STRUCT_sProperty_GUID = "0FF1CE16-1013-0000-0000-000000000000";

		internal const string WSS_STRUCT_sPropValue_GUID = "35500000-1014-0000-0000-000000000000";

		internal const string OSS_STRUCT_sPropValue_GUID = "0FF1CE16-1014-0000-0000-000000000000";

		internal const string WSS_STRUCT_sFPUrl_GUID = "35500000-1015-0000-0000-000000000000";

		internal const string OSS_STRUCT_sFPUrl_GUID = "0FF1CE16-1015-0000-0000-000000000000";

		internal const string WSS_STRUCT_sSecurityGroup_GUID = "35500000-1016-0000-0000-000000000000";

		internal const string OSS_STRUCT_sSecurityGroup_GUID = "0FF1CE16-1016-0000-0000-000000000000";

		internal const string WSS_STRUCT_sSecurityUser_GUID = "35500000-1017-0000-0000-000000000000";

		internal const string OSS_STRUCT_sSecurityUser_GUID = "0FF1CE16-1017-0000-0000-000000000000";

		internal const string WSS_STRUCT_sPolicyUser_GUID = "35500000-1018-0000-0000-000000000000";

		internal const string OSS_STRUCT_sPolicyUser_GUID = "0FF1CE16-1018-0000-0000-000000000000";

		internal const string WSS_STRUCT_sSecurityPermission_GUID = "35500000-1019-0000-0000-000000000000";

		internal const string OSS_STRUCT_sSecurityPermission_GUID = "0FF1CE16-1019-0000-0000-000000000000";

		internal const string WSS_STRUCT_sView_GUID = "35500000-101A-0000-0000-000000000000";

		internal const string OSS_STRUCT_sView_GUID = "0FF1CE16-101A-0000-0000-000000000000";

		internal const string WSS_STRUCT_SchemaInfo_GUID = "35500000-101B-0000-0000-000000000000";

		internal const string OSS_STRUCT_SchemaInfo_GUID = "0FF1CE16-101B-0000-0000-000000000000";

		internal const string WSS_STRUCT_NativeProperty_GUID = "35500000-101C-0000-0000-000000000000";

		internal const string OSS_STRUCT_NativeProperty_GUID = "0FF1CE16-101C-0000-0000-000000000000";

		internal const string WSS_STRUCT_NativeSchema_GUID = "35500000-101D-0000-0000-000000000000";

		internal const string OSS_STRUCT_NativeSchema_GUID = "0FF1CE16-101D-0000-0000-000000000000";

		internal const string WSS_STRUCT_sRequestInfo_GUID = "35500000-101E-0000-0000-000000000000";

		internal const string OSS_STRUCT_sRequestInfo_GUID = "0FF1CE16-101E-0000-0000-000000000000";

		internal const string WSS_STRUCT_sSubmitDocument_GUID = "35500000-101F-0000-0000-000000000000";

		internal const string OSS_STRUCT_sSubmitDocument_GUID = "0FF1CE16-101F-0000-0000-000000000000";

		internal const string WSS_STRUCT_sDocumentResult_GUID = "35500000-1020-0000-0000-000000000000";

		internal const string OSS_STRUCT_sDocumentResult_GUID = "0FF1CE16-1020-0000-0000-000000000000";

		internal const string WSS_STRUCT_sStatusResult_GUID = "35500000-1021-0000-0000-000000000000";

		internal const string OSS_STRUCT_sStatusResult_GUID = "0FF1CE16-1021-0000-0000-000000000000";
	}

	internal const string FarmAdministratorsGroupId = "Farm Administrators";

	internal const string ServiceAccountNETWORKSERVICE = "NT AUTHORITY\\NetworkService";

	internal const string ServiceAccountLocalService = "NT AUTHORITY\\LocalService";

	internal const string Language = "\\Language";

	internal const string Accounts = "\\Accounts";

	internal const string PerformanceCounters = "\\PerformanceCounters";

	internal const string ProtocolHandlers = "ProtocolHandlers";

	internal const string InstallPath = "InstallDirectory";

	internal const string GlobalFolderName = "Global";

	internal const string GatheringManager = "Gathering Manager";

	internal const string Secrets = "Secrets";

	internal const string DefaultAccount = "DefaultAccount";

	internal const string DefaultAccountSecret = "DefaultAccountSecret";

	internal const string Gather = "Gather";

	internal const string Sites = "Sites";

	internal const string Paths = "Paths";

	internal const string Path = "Path";

	internal const string SecretName = "SecretName";

	internal const string AccountName = "AccountName";

	internal const string ExportSecret = "ExportSecret";

	internal const string EventMessageFile = "mssmsg.dll";

	internal const string MSSearchMutexName = "SearchServiceMUT";

	internal const string ServerIdParameter = "ServerId";

	internal const string IndexRole = "Index";

	internal const string QueryRole = "Query";

	internal const string SearchProviderNamePropertyName = "SearchProviderName";

	internal const string IndexLocationLength = "139";

	internal const string MinimumFreeDiskSpace = "60000000";

	internal const string DriveFormatNTFS = "NTFS";

	internal const string DriveFormatReFS = "ReFS";

	internal const string ContentClass = "urn:content-class:remotesite";

	internal const string ResourceManagerKey = "ResourceManager";

	internal const string StandaloneStartupDelayInMinutesKeyName = "StandaloneStartupDelayInMinutes";

	internal const string ServerLanguageRegistryPath = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\ServerLanguage";

	internal const string WSSRegistryRoot = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";

	internal const string ClickInfoXmlRootAttribute = "i";

	internal const string ClickInfoXmlRootAttributeEndTag = "</i>";

	private Context()
	{
	}
}
