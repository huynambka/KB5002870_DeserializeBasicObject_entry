namespace Microsoft.SharePoint.Administration.SPUploadManagement;

internal class WsaConstants
{
	internal const int LoggingRequestTimeout = 10000;

	internal const uint SlapiStreamId = 1234u;

	internal const string SlapiJsonVersion = "V1";

	internal const uint SlapiIdxVersion = 0u;

	internal const uint SlapiIdxEventname = 1u;

	internal const uint SlapiIdxPropertyStart = 2u;

	internal const uint SlapiMaxDataSize = 65536u;

	internal const uint SlapiMaxRowsInStream = 1000u;

	internal const uint SlapiSizeDword = 4u;

	internal const uint SlapiSizeDatapointEntry = 12u;

	internal const uint SlapiSizeStreamEntry = 12u;

	internal const long SlapiMsBtnEpochs = 11644473600000L;

	internal const uint SlapiMaxInt32 = uint.MaxValue;

	internal const uint SlapiMaxSqmDataid = 2147483647u;

	internal const uint SlapiDatakeySessionNormal = 0u;

	internal const uint SlapiDatakeySessionContinuation = 1u;

	internal const uint SlapiFlagBsqmEnabled = 16u;

	internal const uint SlapiDataidBsqmMaxstreamrowsstreamid = 8048u;

	internal const uint SlapiDataidBsqmMaxstreamrows = 7993u;

	internal const uint SlapiDataidSessionType = 60u;

	internal const int WebRequestFailureRetryCount = 3;

	internal const string WsaUploadEndPointString = "/_layouts/15/WsaUpload.ashx";
}
