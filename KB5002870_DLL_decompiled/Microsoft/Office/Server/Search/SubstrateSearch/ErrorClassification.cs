namespace Microsoft.Office.Server.Search.SubstrateSearch;

public enum ErrorClassification
{
	Success,
	UnknownError,
	TenantInstanceInfoError,
	MalformedMultiGeoSearchConfigProperty,
	RemoteServerError,
	HttpWebRequestError,
	UnableToParseSpoResponse,
	RemoteWorkflowError,
	AuthTimeError,
	InvalidQueryConfiguration,
	NullSpSearchContext,
	NullPersonalRelevanceContext
}
