using System;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C5 RID: 709
	internal class WsaConstants
	{
		// Token: 0x0400178F RID: 6031
		internal const int LoggingRequestTimeout = 10000;

		// Token: 0x04001790 RID: 6032
		internal const uint SlapiStreamId = 1234U;

		// Token: 0x04001791 RID: 6033
		internal const string SlapiJsonVersion = "V1";

		// Token: 0x04001792 RID: 6034
		internal const uint SlapiIdxVersion = 0U;

		// Token: 0x04001793 RID: 6035
		internal const uint SlapiIdxEventname = 1U;

		// Token: 0x04001794 RID: 6036
		internal const uint SlapiIdxPropertyStart = 2U;

		// Token: 0x04001795 RID: 6037
		internal const uint SlapiMaxDataSize = 65536U;

		// Token: 0x04001796 RID: 6038
		internal const uint SlapiMaxRowsInStream = 1000U;

		// Token: 0x04001797 RID: 6039
		internal const uint SlapiSizeDword = 4U;

		// Token: 0x04001798 RID: 6040
		internal const uint SlapiSizeDatapointEntry = 12U;

		// Token: 0x04001799 RID: 6041
		internal const uint SlapiSizeStreamEntry = 12U;

		// Token: 0x0400179A RID: 6042
		internal const long SlapiMsBtnEpochs = 11644473600000L;

		// Token: 0x0400179B RID: 6043
		internal const uint SlapiMaxInt32 = 4294967295U;

		// Token: 0x0400179C RID: 6044
		internal const uint SlapiMaxSqmDataid = 2147483647U;

		// Token: 0x0400179D RID: 6045
		internal const uint SlapiDatakeySessionNormal = 0U;

		// Token: 0x0400179E RID: 6046
		internal const uint SlapiDatakeySessionContinuation = 1U;

		// Token: 0x0400179F RID: 6047
		internal const uint SlapiFlagBsqmEnabled = 16U;

		// Token: 0x040017A0 RID: 6048
		internal const uint SlapiDataidBsqmMaxstreamrowsstreamid = 8048U;

		// Token: 0x040017A1 RID: 6049
		internal const uint SlapiDataidBsqmMaxstreamrows = 7993U;

		// Token: 0x040017A2 RID: 6050
		internal const uint SlapiDataidSessionType = 60U;

		// Token: 0x040017A3 RID: 6051
		internal const int WebRequestFailureRetryCount = 3;

		// Token: 0x040017A4 RID: 6052
		internal const string WsaUploadEndPointString = "/_layouts/15/WsaUpload.ashx";
	}
}
