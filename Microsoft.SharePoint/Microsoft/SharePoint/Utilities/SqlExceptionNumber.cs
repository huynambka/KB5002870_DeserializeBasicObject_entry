using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002708 RID: 9992
	internal enum SqlExceptionNumber
	{
		// Token: 0x0400F516 RID: 62742
		ServerNotFound = -2,
		// Token: 0x0400F517 RID: 62743
		None = 0,
		// Token: 0x0400F518 RID: 62744
		ServerDoesNotAllowRemoteConnections = 2,
		// Token: 0x0400F519 RID: 62745
		NetworkProtocolFailure = 6,
		// Token: 0x0400F51A RID: 62746
		ServerNotFound2 = 17,
		// Token: 0x0400F51B RID: 62747
		NetworkNameNotAvailable = 64,
		// Token: 0x0400F51C RID: 62748
		InvalidColumnName = 207,
		// Token: 0x0400F51D RID: 62749
		NotEnoughPermissions = 229,
		// Token: 0x0400F51E RID: 62750
		TransportErrorNoProcessForPipe = 233,
		// Token: 0x0400F51F RID: 62751
		TransactionMisMatch = 266,
		// Token: 0x0400F520 RID: 62752
		ConstraintViolation = 547,
		// Token: 0x0400F521 RID: 62753
		SparseDataTooWide = 576,
		// Token: 0x0400F522 RID: 62754
		DatabaseFull = 1105,
		// Token: 0x0400F523 RID: 62755
		Deadlock = 1205,
		// Token: 0x0400F524 RID: 62756
		CouldNotOpenConnection3 = 1396,
		// Token: 0x0400F525 RID: 62757
		CouldNotObtainExLock = 1807,
		// Token: 0x0400F526 RID: 62758
		DuplicateUniqueIndex = 2601,
		// Token: 0x0400F527 RID: 62759
		PrimaryKeyViolation = 2627,
		// Token: 0x0400F528 RID: 62760
		SprocNotFound = 2812,
		// Token: 0x0400F529 RID: 62761
		DatabaseReadOnly = 3906,
		// Token: 0x0400F52A RID: 62762
		DatabaseNotFound = 4060,
		// Token: 0x0400F52B RID: 62763
		ViewOrFunctionBindingError = 4413,
		// Token: 0x0400F52C RID: 62764
		ServerAccessDenied = 15247,
		// Token: 0x0400F52D RID: 62765
		LoginFailed = 18456,
		// Token: 0x0400F52E RID: 62766
		LoginFailedOnDatabase = 916,
		// Token: 0x0400F52F RID: 62767
		ServerOrInstanceNotReachable = 52,
		// Token: 0x0400F530 RID: 62768
		CouldNotOpenConnection,
		// Token: 0x0400F531 RID: 62769
		SemaphoreTimeout = 121,
		// Token: 0x0400F532 RID: 62770
		LoginTimeout = 258,
		// Token: 0x0400F533 RID: 62771
		ConnectionResetByPeer = 10054,
		// Token: 0x0400F534 RID: 62772
		ConnectionResetByPeer2 = 10053,
		// Token: 0x0400F535 RID: 62773
		CouldNotOpenConnection2 = 10060,
		// Token: 0x0400F536 RID: 62774
		ErrorProcessingRequest = 40143,
		// Token: 0x0400F537 RID: 62775
		ServiceError = 40197,
		// Token: 0x0400F538 RID: 62776
		ServiceBusy = 40501,
		// Token: 0x0400F539 RID: 62777
		LoginAlreadyExists = 15025,
		// Token: 0x0400F53A RID: 62778
		LoginDoesNotExist = 15151,
		// Token: 0x0400F53B RID: 62779
		LoginAlreadyHasUserOnDatabase = 15063,
		// Token: 0x0400F53C RID: 62780
		AddRemoveDboUserToRoleFailed = 15405,
		// Token: 0x0400F53D RID: 62781
		ServiceMemoryExceeded = 40553,
		// Token: 0x0400F53E RID: 62782
		DatabaseBusy = 40627,
		// Token: 0x0400F53F RID: 62783
		LinkedServerNotFound = 7202,
		// Token: 0x0400F540 RID: 62784
		ServerNotConfigured = 7411,
		// Token: 0x0400F541 RID: 62785
		SQLAzureDatabaseNotAvail = 40613,
		// Token: 0x0400F542 RID: 62786
		FatalError = 2147483647
	}
}
