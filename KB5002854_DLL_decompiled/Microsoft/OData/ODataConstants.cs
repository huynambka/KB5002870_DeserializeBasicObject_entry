using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData;

public static class ODataConstants
{
	public const string MethodGet = "GET";

	public const string MethodPost = "POST";

	public const string MethodPut = "PUT";

	public const string MethodDelete = "DELETE";

	public const string MethodPatch = "PATCH";

	public const string ContentTypeHeader = "Content-Type";

	public const string ODataVersionHeader = "OData-Version";

	public const string ContentIdHeader = "Content-ID";

	internal const string ContentLengthHeader = "Content-Length";

	internal const string HttpQValueParameter = "q";

	internal const string HttpVersionInBatching = "HTTP/1.1";

	internal const string HttpVersionInAsync = "HTTP/1.1";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Charset", Justification = "Member name chosen based on HTTP header name.")]
	internal const string Charset = "charset";

	internal const string HttpMultipartBoundary = "boundary";

	internal const string ContentTransferEncoding = "Content-Transfer-Encoding";

	internal const string BatchContentTransferEncoding = "binary";

	internal const ODataVersion ODataDefaultProtocolVersion = ODataVersion.V4;

	internal const string BatchRequestBoundaryTemplate = "batch_{0}";

	internal const string BatchResponseBoundaryTemplate = "batchresponse_{0}";

	internal const string RequestChangeSetBoundaryTemplate = "changeset_{0}";

	internal const string ResponseChangeSetBoundaryTemplate = "changesetresponse_{0}";

	internal const string HttpWeakETagPrefix = "W/\"";

	internal const string HttpWeakETagSuffix = "\"";

	internal const int DefaultMaxRecursionDepth = 100;

	internal const long DefaultMaxReadMessageSize = 1048576L;

	internal const int DefaultMaxPartsPerBatch = 100;

	internal const int DefulatMaxOperationsPerChangeset = 1000;

	internal const string UriSegmentSeparator = "/";

	internal const char UriSegmentSeparatorChar = '/';

	internal const string EntityReferenceSegmentName = "$ref";

	internal const string EntityReferenceCollectionSegmentName = "Collection";

	internal const string DefaultStreamSegmentName = "$value";

	internal const string TypeNamePrefix = "#";

	internal const string UriMetadataSegment = "$metadata";

	internal const string CollectionOfEntityReferencesContextUrlSegment = "#Collection($ref)";

	internal const string SingleEntityReferencesContextUrlSegment = "#$ref";

	internal const char ContextUriFragmentIndicator = '#';

	internal const string ContextUriFragmentItemSelector = "/$entity";

	internal const char ContextUriProjectionStart = '(';

	internal const char ContextUriProjectionEnd = ')';

	internal const string ContextUriProjectionPropertySeparator = ",";

	internal const string ContextUriFragmentUntyped = "Edm.Untyped";

	internal const string ContextUriDeltaResourceSet = "/$delta";

	internal const string ContextUriDeletedEntry = "/$deletedEntity";

	internal const string ContextUriDeltaLink = "/$link";

	internal const string ContextUriDeletedLink = "/$deletedLink";
}
