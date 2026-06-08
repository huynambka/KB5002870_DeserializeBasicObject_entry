using Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class RemoteWorkflowException : SubstrateSearchException
{
	internal ErrorDetails InnerErrorDetails { get; private set; }

	public RemoteWorkflowException(ErrorDetails errorDetails)
		: base(errorDetails.Code)
	{
		InnerErrorDetails = errorDetails;
	}
}
