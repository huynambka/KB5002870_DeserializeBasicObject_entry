using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class Dvwp
{
	public const string DspNamespace = "http://schemas.microsoft.com/sharepoint/dsp";

	public const string UdcNamespace = "http://schemas.microsoft.com/data/udc";

	public const string UdcsNamespace = "http://schemas.microsoft.com/data/udc/soap";

	public const string DdwNamespace = "http://schemas.microsoft.com/office/fpddw";

	public const string XmlUrlNamespace = "http://schemas.microsoft.com/sharepoint/dsp/xmlurl";

	public const string RuntimeNamespace = "http://schemas.microsoft.com/WebParts/v2/DataView/runtime";

	public const string XslNamespace = "http://www.w3.org/1999/XSL/Transform";

	public const string SoapNamespace = "http://schemas.xmlsoap.org/soap/envelope/";

	public const string XsdNamespace = "http://www.w3.org/2001/XMLSchema";

	public const string XmlUrlAdapter = "XMLURLDataAdapter";

	public const string CgiXmlAdapter = "CGIXMLDataAdapter";

	public const string OLEDBAdapter = "OLEDBDataAdapter";

	public const string StsAdapter = "STSDataAdapter";

	public const string SoapAdapter = "SoapDataAdapter";

	public const string SCHEMA = "Schema";

	public const string OWS = "ows_";

	public const string ORDERBY = "OrderBy";

	public const string ORDERFIELD = "OrderField";

	public const string FIELDREF = "FieldRef";

	public const string SharepointAscending = "Ascending";

	public const string FALSE = "FALSE";

	public const string WHERE = "Where";

	public const string VALUE = "Value";

	public const string BOOLEAN = "boolean";

	public const string FormatDateTimeStr = "yyyy-MM-ddTHH:mm:ssZ";

	public const string SORTDISABLE = "SortDisable";

	public const string HTTP_HOST = "HttpHost";

	public const string IMAGESPATH = "ImagesPath";

	public const string LANGUAGE = "Language";

	public const string LIST = "List";

	public const string HTTP_PATH = "HttpPath";

	public const string HTTP_VDIR = "HttpVDir";

	public const string HTTP_VDIR_UNIENCODED = "HttpVDirUniEncoded";

	public const string HTTP_VDIR_SCRIPTENCODED = "HttpVDirScriptEncoded";

	public const string HTTP_VDIR_SCRIPTENCODED_KS = "HttpVDirScriptEncoded2";

	public const string PresenceEnabled = "PresenceEnabled";

	public const string LIST_URLDIR = "ListUrlDir";

	public const string LIST_URLDIRT = "ListUrlDir_TRUE";

	public const string LIST_URLDIRF = "ListUrlDir_FALSE";

	public const string PAGE_URL = "PageUrl";

	public const string PAGE_PATH = "PagePath";

	public const string PROJECT = "Project";

	public const string TEMPLATEURL = "ListProperty_TemplateUrl";

	public const string VIEW = "View";

	public const string VIEWTITLE = "ViewTitle";

	public const string URL_NEW = "URL_New";

	public const string URL_New = "URL_NEW";

	public const string URL_EDIT = "URL_EDIT";

	public const string URL_Edit = "URL_Edit";

	public const string URL_DISP = "URL_Display";

	public const string URL_DISPLAY = "URL_DISPLAY";

	public const string ROOT_SITE_URL = "RootSiteUrl";

	public const long FORMATDATE_SHOWDATE = 1L;

	public const long FORMATDATE_LONGDATE = 2L;

	public const long FORMATDATE_SHOWTIME = 4L;

	public const long FORMATDATE_LONGTIME = 8L;

	public const string PAGE_NEWFORM_URL = "newform";

	public const string PAGE_EDITFORM_URL = "editform";

	public const string PAGE_DISPLAYFORM_URL = "displayform";

	public const string PAGE_DEFAULTVIEW_URL = "defaultviewurl";

	public const string ScriptPermissionsError = "<table border=\"0\" cellspacing=\"0\" width=\"138\"><tr><td bgcolor=\"#C0C0C0\" bordercolor=\"#000000\" height=\"48\" width=\"138\" style=\"border-style: solid; border-width: 1\" ><font face=\"Tahoma\" size=\"2\">{0}</font></td></tr></table>";

	public const string DataSource = "Data Source";

	public const string UserID = "User ID";

	public const string Userid = "Userid";

	public const string Password = "Password";

	public const string equal = "=";

	public const string semicolon = ";";

	public const string doubleQuote = "\"";

	public const string keyXMLCache = "DVWPXML";

	public const string keyXSLCache = "DVWPXSL";

	public const string keyFormURLCache = "FormURL";

	public const string keySPListCache = "SPList";

	public const string keyFormUserTable = "UserTable";

	public const string keyListTimestamp = "DVWPListTS";

	public const string CAMLVariable = "CAMLVariable";

	public const int CURRENT_DATASOURCE_MAJORVERSION = 1;

	public const int CURRENT_DATASOURCE_MINORVERSION = 0;

	public const int CURRENT_SOAP_MAJORVERSION = 1;

	public const int CURRENT_SOAP_MINORVERSION = 0;

	public const int CURRENT_DSP_MAJORVERSION = 1;

	public const int CURRENT_DSP_MINORVERSION = 0;

	public const string APOS_WORKAROUND_ENTITY = "&#8242;";

	public const string APOS_WORKAROUND_ENTITY_VAR = "dvt_apos";

	public const string RootStr = "dsQueryResponse";

	public static XmlQualifiedName ErrorCodeNullResponse => new XmlQualifiedName("DataViewWebPart.NullResponse", "http://schemas.microsoft.com/office/fpddw");

	public static XmlQualifiedName ErrorCodeCouldNotInstantiateAdapter => new XmlQualifiedName("DataViewWebPart.CouldNotInstantiateAdapter", "http://schemas.microsoft.com/office/fpddw");

	public static XmlQualifiedName ErrorCodeEmptyXslText => new XmlQualifiedName("DataViewWebPart.EmptyXslText", "http://schemas.microsoft.com/office/fpddw");

	public static XmlQualifiedName ErrorCodeBadXslXmlText => new XmlQualifiedName("DataViewWebPart.BadXslXmlText", "http://schemas.microsoft.com/office/fpddw");

	public static XmlQualifiedName ErrorCodeIncompatibleDataQueryVersion => new XmlQualifiedName("DataViewWebPart.IncompatibleDataQueryVersion", "http://schemas.microsoft.com/office/fpddw");
}
