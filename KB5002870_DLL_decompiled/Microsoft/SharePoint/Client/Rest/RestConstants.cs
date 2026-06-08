namespace Microsoft.SharePoint.Client.Rest;

internal static class RestConstants
{
	internal class HeaderNames
	{
		internal const string Accept = "ACCEPT";

		internal const string IfMatch = "IF-MATCH";

		internal const string IfNoneMatch = "IF-NONE-MATCH";

		internal const string ContentType = "CONTENT-TYPE";

		internal const string ContentId = "CONTENT-ID";

		internal const string ContentTag = "X-SP-CONTENTTAG";

		internal const string CardActionStatus = "CARD-ACTION-STATUS";

		internal const string CardUpdateInBody = "CARD-UPDATE-IN-BODY";

		internal const string ETag = "ETAG";

		internal const string Location = "LOCATION";

		internal const string ContentLength = "CONTENT-LENGTH";

		internal const string ContentRange = "CONTENT-RANGE";

		internal const string AcceptRange = "ACCEPT-RANGES";

		internal const string ODataVersion = "ODATA-VERSION";

		internal const string OData3Version = "DATASERVICEVERSION";

		internal const string ReturnOriginalStream = "X-SP-RETURNORIGINALSTREAM";
	}

	public const string ServerGeneratedMetadata = "servergeneratedmetadata";

	public const string Select = "$select";

	public const string Expand = "$expand";

	public const string Filter = "$filter";

	public const string OrderBy = "$orderby";

	public const string Star = "*";

	public const string SkipToken = "$skiptoken";

	public const string Top = "$top";

	public const string Skip = "$skip";

	public const string DeltaToken = "$deltatoken";

	public const string Value = "$value";

	public const string Metadata = "$metadata";

	public const string InlineCount = "$inlinecount";

	public const string InlineCountValueAllPages = "allpages";

	public const string InlineCountValueNone = "none";

	public const string IfMatchWildcard = "*";

	public const string Api = "$api";

	public const string Batch = "$batch";

	internal const string ApiPathName = "Api";

	internal const string GlobalTypeName = "";

	public const string EdmFunctionSubstringOf = "substringof";

	public const string EdmFunctionStartsWith = "startswith";

	public const string EdmFunctionIsOf = "isof";

	public const string EdmFunctionCast = "cast";

	public const string ContentTypeHeaderName = "Content-Type";

	public const string ContentTypeHeaderValueAtomXml = "application/atom+xml";

	public const string ContentTypeHeaderValueJson = "application/json";

	public const string ContentTypeHeaderValueJsonODataVerbose = "application/json; odata=verbose";

	public const string ContentTypeHeaderValueXml = "application/xml";

	public const string ContentTypeHeaderValueBinary = "application/octet-stream";

	public const string ContentTypeHeaderValueJsonUtf8Charset = "application/json; charset=utf-8";

	public const string ContentTypeHeaderValueXmlUtf8Charset = "application/xml; charset=utf-8";

	public const string ContentTypeHeaderValueAtomXmlUtf8Charset = "application/atom+xml; charset=utf-8";

	public const string PreferHeaderName = "Prefer";

	public const string PreferHeaderValueEnforceDataValidation = "enforce-data-validation";

	internal const string CollectionItemsPropertyName = "Items";

	internal const string HttpHeaderNameXHttpMethod = "X-HTTP-Method";

	internal const string HttpVerbOptions = "OPTIONS";

	internal const string HttpVerbHead = "HEAD";

	internal const string HttpVerbGet = "GET";

	internal const string HttpVerbPost = "POST";

	internal const string HttpVerbDelete = "DELETE";

	internal const string HttpVerbPut = "PUT";

	internal const string HttpVerbPatch = "PATCH";

	internal const string ClientCallableEntityContainerNameSpace = "SP";

	internal const string ClientCallableEntityContainerName = "ApiData";

	internal const string WcfDataServiceMissingFwlink = "https://go.microsoft.com/fwlink/?LinkId=321931";

	internal const string ODataLibMissingFwlink = "https://go.microsoft.com/fwlink/?LinkId=511784";

	internal const string ODataRestServiceTypeFullName = "Microsoft.SharePoint.Client.OData.RestService";

	internal const string ConstructorMethodName = ".ctor";

	internal const string ODataVersion4 = "4.0";

	internal const string ODataVersion3 = "3.0";
}
