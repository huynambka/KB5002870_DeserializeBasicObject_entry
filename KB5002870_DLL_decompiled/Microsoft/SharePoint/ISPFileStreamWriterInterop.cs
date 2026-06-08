using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

[ComImport]
[ComVisible(true)]
[Guid("C1E3A559-B828-4615-88C6-D84B69C5E944")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISPFileStreamWriterInterop
{
	ILockBytes GetInputStream();

	unsafe void SetInputLockBytes(bool bCopy, byte* pbData, int cbData);

	void InitializeAndClearOutputStream(long cbContentHint);

	ILockBytes GetOutputStream();

	long GetOutputLength();

	ILockBytes SetOutputLockBytes(ILockBytes ilbIn);

	void TransferOutputToInput();

	void StartCoherencyCheckOnInput();

	void StartCoherencyCheckOnInputWithBitsFixUp(bool persistBITSInfo, Guid parentDocId, StorePath serverRelUrl, Guid BITSSessionId, string oldETag, string newETag, bool decrypted, bool emitV2, out string BITSInfo, out string writeValidationToken);

	void RevokeInputOwnership();

	void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long newBSNBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame);

	void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead);

	void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string AbsLocatorId);

	void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc);

	void BindFileInfoToInput(ref SPFileInfo pfileInfo);
}
