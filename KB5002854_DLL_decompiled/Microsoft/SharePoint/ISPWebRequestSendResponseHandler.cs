namespace Microsoft.SharePoint;

internal interface ISPWebRequestSendResponseHandler
{
	void PostProcessResponse(object taskContext, SPWebRequestSendResult taskResult);
}
