using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033C9 RID: 13257
	internal enum ApiDataPoint
	{
		// Token: 0x04019913 RID: 104723
		Unknown,
		// Token: 0x04019914 RID: 104724
		HttpMethod,
		// Token: 0x04019915 RID: 104725
		Path,
		// Token: 0x04019916 RID: 104726
		EndpointType,
		// Token: 0x04019917 RID: 104727
		RequestType,
		// Token: 0x04019918 RID: 104728
		ScopeID,
		// Token: 0x04019919 RID: 104729
		SyncToken,
		// Token: 0x0401991A RID: 104730
		UserName,
		// Token: 0x0401991B RID: 104731
		TargetLib,
		// Token: 0x0401991C RID: 104732
		Result,
		// Token: 0x0401991D RID: 104733
		ResponseCode,
		// Token: 0x0401991E RID: 104734
		Exception,
		// Token: 0x0401991F RID: 104735
		ExceptionSyncError,
		// Token: 0x04019920 RID: 104736
		inETag,
		// Token: 0x04019921 RID: 104737
		outETag,
		// Token: 0x04019922 RID: 104738
		ReqHdrSyncOptions,
		// Token: 0x04019923 RID: 104739
		ReqQryStrWeb3sPaging,
		// Token: 0x04019924 RID: 104740
		ReqQryStrMaxItemCount,
		// Token: 0x04019925 RID: 104741
		ReqQryStrDepth,
		// Token: 0x04019926 RID: 104742
		ReqHdrTransactionID,
		// Token: 0x04019927 RID: 104743
		RspHdrHasMoreData,
		// Token: 0x04019928 RID: 104744
		RspHdrSyncStatus,
		// Token: 0x04019929 RID: 104745
		ReqHrdBITSPacketType,
		// Token: 0x0401992A RID: 104746
		ReqHrdBITSSupportedProtocols,
		// Token: 0x0401992B RID: 104747
		RspHrdBITSReceivedContentRange,
		// Token: 0x0401992C RID: 104748
		RspHrdBITSPacketType,
		// Token: 0x0401992D RID: 104749
		RspHrdBITSSupportedProtocols,
		// Token: 0x0401992E RID: 104750
		RspHrdBITSSessionId,
		// Token: 0x0401992F RID: 104751
		BITSTotalBytes,
		// Token: 0x04019930 RID: 104752
		BITSInternalWriteStatus,
		// Token: 0x04019931 RID: 104753
		BITSInternalIsNewFile,
		// Token: 0x04019932 RID: 104754
		BITSCreateSession,
		// Token: 0x04019933 RID: 104755
		BITSOperation,
		// Token: 0x04019934 RID: 104756
		CrudBITSBytesCommitted,
		// Token: 0x04019935 RID: 104757
		CrudBatchCount,
		// Token: 0x04019936 RID: 104758
		CrudUpateOperation,
		// Token: 0x04019937 RID: 104759
		CrudWriteMode,
		// Token: 0x04019938 RID: 104760
		CrudItemType,
		// Token: 0x04019939 RID: 104761
		CrudWriteStatus,
		// Token: 0x0401993A RID: 104762
		CrudIsDeleted,
		// Token: 0x0401993B RID: 104763
		ParentResourceID,
		// Token: 0x0401993C RID: 104764
		RelationShipName,
		// Token: 0x0401993D RID: 104765
		ResourceID,
		// Token: 0x0401993E RID: 104766
		CrudFragmentID,
		// Token: 0x0401993F RID: 104767
		CrudInternalItemIdx,
		// Token: 0x04019940 RID: 104768
		CbInternalID,
		// Token: 0x04019941 RID: 104769
		CbFolderCnt,
		// Token: 0x04019942 RID: 104770
		CbDocumentCnt,
		// Token: 0x04019943 RID: 104771
		CbCreateCnt,
		// Token: 0x04019944 RID: 104772
		CbBitsCommitCnt,
		// Token: 0x04019945 RID: 104773
		CbMoveCnt,
		// Token: 0x04019946 RID: 104774
		CbRenameCnt,
		// Token: 0x04019947 RID: 104775
		CbDeleteCnt,
		// Token: 0x04019948 RID: 104776
		CbDeleteIfEmptyCnt,
		// Token: 0x04019949 RID: 104777
		CbIsDeletedCnt,
		// Token: 0x0401994A RID: 104778
		CbWriteStatusList,
		// Token: 0x0401994B RID: 104779
		SyncNumItems,
		// Token: 0x0401994C RID: 104780
		SyncNumFiles,
		// Token: 0x0401994D RID: 104781
		SyncNumFolders,
		// Token: 0x0401994E RID: 104782
		SyncNumIsDeleted,
		// Token: 0x0401994F RID: 104783
		RspHrdClientErrorCode,
		// Token: 0x04019950 RID: 104784
		SourceResourceId,
		// Token: 0x04019951 RID: 104785
		SourceETag,
		// Token: 0x04019952 RID: 104786
		SegmentLength,
		// Token: 0x04019953 RID: 104787
		CbFileCopyCnt,
		// Token: 0x04019954 RID: 104788
		EmitFlatRecords,
		// Token: 0x04019955 RID: 104789
		SyncVerificationRequest,
		// Token: 0x04019956 RID: 104790
		DateCreatedOnClient,
		// Token: 0x04019957 RID: 104791
		DateModifiedOnClient,
		// Token: 0x04019958 RID: 104792
		DateCreated,
		// Token: 0x04019959 RID: 104793
		DateModified
	}
}
