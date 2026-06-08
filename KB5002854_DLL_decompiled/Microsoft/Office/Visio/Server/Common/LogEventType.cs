namespace Microsoft.Office.Visio.Server.Common;

internal enum LogEventType
{
	RasterizationFailed,
	FileNotFound,
	PrimaryKeyColumnDeleted,
	InvalidDataTypeInODCCache,
	InvalidDataTypeInPublishedCache,
	InvalidDataTypeInRenderedCache,
	ConfigurationManagerNotFound,
	TrustedDataProviderError,
	RasterDiagramGenerationFailed,
	VectorDiagramGenerationFailed,
	FailedToGetRasterDiagram,
	FailedToGetVectorDiagram,
	ApplicationProxyInvalidEndpoint,
	DataProviderConnectionFailed,
	FileParseFailed,
	RasterizerInitializationFailed,
	VSDXFileParseError,
	VSDXFailedToGetDiagram,
	VSDXDiagramGenerationFailed,
	FailedToGetXMLFromStateService,
	ServiceUnavailable,
	SecureStoreNotConfigured,
	CacheNotFound,
	PermissionDenied,
	ConnectionPermissionDenied,
	TimeoutExceeded,
	FailedToSaveComment
}
