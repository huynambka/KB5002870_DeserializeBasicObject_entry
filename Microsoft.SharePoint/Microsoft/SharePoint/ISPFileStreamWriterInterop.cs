using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001126 RID: 4390
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(true)]
	[Guid("C1E3A559-B828-4615-88C6-D84B69C5E944")]
	[ComImport]
	internal interface ISPFileStreamWriterInterop
	{
		// Token: 0x0600B037 RID: 45111
		Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetInputStream();

		// Token: 0x0600B038 RID: 45112
		unsafe void SetInputLockBytes(bool bCopy, byte* pbData, int cbData);

		// Token: 0x0600B039 RID: 45113
		void InitializeAndClearOutputStream(long cbContentHint);

		// Token: 0x0600B03A RID: 45114
		Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetOutputStream();

		// Token: 0x0600B03B RID: 45115
		long GetOutputLength();

		// Token: 0x0600B03C RID: 45116
		Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes SetOutputLockBytes(Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes ilbIn);

		// Token: 0x0600B03D RID: 45117
		void TransferOutputToInput();

		// Token: 0x0600B03E RID: 45118
		void StartCoherencyCheckOnInput();

		// Token: 0x0600B03F RID: 45119
		void StartCoherencyCheckOnInputWithBitsFixUp(bool persistBITSInfo, Guid parentDocId, StorePath serverRelUrl, Guid BITSSessionId, string oldETag, string newETag, bool decrypted, bool emitV2, out string BITSInfo, out string writeValidationToken);

		// Token: 0x0600B040 RID: 45120
		void RevokeInputOwnership();

		// Token: 0x0600B041 RID: 45121
		void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long newBSNBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame);

		// Token: 0x0600B042 RID: 45122
		void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead);

		// Token: 0x0600B043 RID: 45123
		void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string AbsLocatorId);

		// Token: 0x0600B044 RID: 45124
		void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc);

		// Token: 0x0600B045 RID: 45125
		void BindFileInfoToInput(ref SPFileInfo pfileInfo);
	}
}
