using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003461 RID: 13409
	internal enum WriteStatus
	{
		// Token: 0x04019B9E RID: 105374
		Success,
		// Token: 0x04019B9F RID: 105375
		AccessDenied,
		// Token: 0x04019BA0 RID: 105376
		BadArgument,
		// Token: 0x04019BA1 RID: 105377
		ChildItemCountExceeded,
		// Token: 0x04019BA2 RID: 105378
		ContainerNotEmpty,
		// Token: 0x04019BA3 RID: 105379
		CycleDetected,
		// Token: 0x04019BA4 RID: 105380
		ItemAlreadyExists,
		// Token: 0x04019BA5 RID: 105381
		ItemDoesNotExist,
		// Token: 0x04019BA6 RID: 105382
		InsufficientSpaceAvailable,
		// Token: 0x04019BA7 RID: 105383
		LockMismatch,
		// Token: 0x04019BA8 RID: 105384
		MaxFolderCountExceeded,
		// Token: 0x04019BA9 RID: 105385
		MaxDocumentCountExceeded,
		// Token: 0x04019BAA RID: 105386
		MaxItemCountExceeded,
		// Token: 0x04019BAB RID: 105387
		ParentDidNotSucceed,
		// Token: 0x04019BAC RID: 105388
		PathIsTooLong,
		// Token: 0x04019BAD RID: 105389
		RelationshipNameAlreadyExists,
		// Token: 0x04019BAE RID: 105390
		ServiceNotAvailable,
		// Token: 0x04019BAF RID: 105391
		ServiceReadOnly,
		// Token: 0x04019BB0 RID: 105392
		SqlError,
		// Token: 0x04019BB1 RID: 105393
		Unknown,
		// Token: 0x04019BB2 RID: 105394
		UploadSessionIncomplete,
		// Token: 0x04019BB3 RID: 105395
		VersionNumberDoesNotMatch,
		// Token: 0x04019BB4 RID: 105396
		RestoreIsOnlyAllowedOnSoftDeletedItems,
		// Token: 0x04019BB5 RID: 105397
		StreamNotSupportedForAssembly,
		// Token: 0x04019BB6 RID: 105398
		UploadSessionNotFound,
		// Token: 0x04019BB7 RID: 105399
		InternalError,
		// Token: 0x04019BB8 RID: 105400
		UploadSessionInProgress,
		// Token: 0x04019BB9 RID: 105401
		Retry,
		// Token: 0x04019BBA RID: 105402
		InvalidCharactersInRelationshipName,
		// Token: 0x04019BBB RID: 105403
		DocumentCheckedOut,
		// Token: 0x04019BBC RID: 105404
		FileAlreadyExists,
		// Token: 0x04019BBD RID: 105405
		InvalidFileType,
		// Token: 0x04019BBE RID: 105406
		CannotMoveThickets,
		// Token: 0x04019BBF RID: 105407
		MinorVersionLimitExceeded,
		// Token: 0x04019BC0 RID: 105408
		FileTooLarge,
		// Token: 0x04019BC1 RID: 105409
		CancelledByEventReceiver,
		// Token: 0x04019BC2 RID: 105410
		IrmRejected,
		// Token: 0x04019BC3 RID: 105411
		HashMismatch,
		// Token: 0x04019BC4 RID: 105412
		RequestThrottled
	}
}
