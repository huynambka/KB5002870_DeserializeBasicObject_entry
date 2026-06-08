using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200339A RID: 13210
	internal static class SyncErrorCode
	{
		// Token: 0x0401986F RID: 104559
		internal const int BadRequest = 400;

		// Token: 0x04019870 RID: 104560
		internal const int NotFound = 404;

		// Token: 0x04019871 RID: 104561
		internal const int MethodNotAllowed = 405;

		// Token: 0x04019872 RID: 104562
		internal const int NotAcceptable = 406;

		// Token: 0x04019873 RID: 104563
		internal const int Conflict = 409;

		// Token: 0x04019874 RID: 104564
		internal const int InternalServer = 500;

		// Token: 0x04019875 RID: 104565
		internal const int NotImplemented = 501;

		// Token: 0x04019876 RID: 104566
		internal const int ServiceUnavailable = 503;

		// Token: 0x04019877 RID: 104567
		internal const int ArgumentNull = 3001;

		// Token: 0x04019878 RID: 104568
		internal const int ArgumentOutRange = 3002;

		// Token: 0x04019879 RID: 104569
		internal const int InvalidOperation = 3003;

		// Token: 0x0401987A RID: 104570
		internal const int NotSupported = 3004;

		// Token: 0x0401987B RID: 104571
		internal const int InvalidUrl = 3005;

		// Token: 0x0401987C RID: 104572
		internal const int QueryExceededThreshold = 3006;

		// Token: 0x0401987D RID: 104573
		internal const int ResourceNotFound = 3007;

		// Token: 0x0401987E RID: 104574
		internal const int ParentResourceNotFound = 3007;

		// Token: 0x0401987F RID: 104575
		internal const int ResourceAlreadyExists = 3008;

		// Token: 0x04019880 RID: 104576
		internal const int InvalidResourceType = 3009;

		// Token: 0x04019881 RID: 104577
		internal const int ServerError = 3010;

		// Token: 0x04019882 RID: 104578
		internal const int ListVersionConflict = 3011;

		// Token: 0x04019883 RID: 104579
		internal const int DeleteFolderWithSubWebs = 3012;

		// Token: 0x04019884 RID: 104580
		internal const int BitsCommitFailed = 3013;

		// Token: 0x04019885 RID: 104581
		internal const int Unknown = 3014;

		// Token: 0x04019886 RID: 104582
		internal const int InsufficientSpace = 3015;

		// Token: 0x04019887 RID: 104583
		internal const int ParentFailed = 3016;

		// Token: 0x04019888 RID: 104584
		internal const int UploadSessionIncomplete = 3017;

		// Token: 0x04019889 RID: 104585
		internal const int IrmLibraryNotImplemented = 3018;

		// Token: 0x0401988A RID: 104586
		internal const int RequiredFieldOrValidationFormulaNotSupported = 3019;

		// Token: 0x0401988B RID: 104587
		internal const int LibraryRequiringCheckoutNotSupported = 3020;

		// Token: 0x0401988C RID: 104588
		internal const int ChildTombstoneFetchFailure = 3021;

		// Token: 0x0401988D RID: 104589
		internal const int ChangeTokenExpired = 3022;

		// Token: 0x0401988E RID: 104590
		internal const int OrphanRecordDetected = 3023;

		// Token: 0x0401988F RID: 104591
		internal const int MissingOrInvalidData = 3024;

		// Token: 0x04019890 RID: 104592
		internal const int InvalidOrTooComplexQuery = 3025;

		// Token: 0x04019891 RID: 104593
		internal const int QueryThrottled = 3026;

		// Token: 0x04019892 RID: 104594
		internal const int GenericQueryException = 3027;

		// Token: 0x04019893 RID: 104595
		internal const int GenericQueryProcessingException = 3028;

		// Token: 0x04019894 RID: 104596
		internal const int DatabaseError = 3029;

		// Token: 0x04019895 RID: 104597
		internal const int ExcludeFromOfflineClientNotSupported = 3030;

		// Token: 0x04019896 RID: 104598
		internal const int MachineIsNotAllowedToSync = 3031;

		// Token: 0x04019897 RID: 104599
		internal const int ModeratedLibraryNotSupported = 3032;

		// Token: 0x04019898 RID: 104600
		internal const int DocumentCheckedOut = 3033;

		// Token: 0x04019899 RID: 104601
		internal const int ParserNotSupported = 3034;

		// Token: 0x0401989A RID: 104602
		internal const int UserNotSupported = 3035;

		// Token: 0x0401989B RID: 104603
		internal const int SubscriptionCountExceeded = 3036;

		// Token: 0x0401989C RID: 104604
		internal const int ChangeTokenFromFuture = 3037;

		// Token: 0x0401989D RID: 104605
		internal const int InvalidPerms = 3038;

		// Token: 0x0401989E RID: 104606
		internal const int InvalidFileType = 3039;

		// Token: 0x0401989F RID: 104607
		internal const int LibraryWithUnsupportedDraftItemSecurity = 3040;

		// Token: 0x040198A0 RID: 104608
		internal const int LibraryWithUnsupportedItemLevelPermissions = 3041;

		// Token: 0x040198A1 RID: 104609
		internal const int SecurityChange = 3042;

		// Token: 0x040198A2 RID: 104610
		internal const int ListSchemaChange = 3043;

		// Token: 0x040198A3 RID: 104611
		internal const int CannotSendNotification = 3044;

		// Token: 0x040198A4 RID: 104612
		internal const int WebPushNotSupported = 3045;

		// Token: 0x040198A5 RID: 104613
		internal const int ETagMissMatch = 4001;

		// Token: 0x040198A6 RID: 104614
		internal const int QueryInvalidDocumentStream = 4002;

		// Token: 0x040198A7 RID: 104615
		internal const int InvalidRequest = 4004;

		// Token: 0x040198A8 RID: 104616
		internal const int AccessDenied = 4005;

		// Token: 0x040198A9 RID: 104617
		internal const int BadArgument = 4006;

		// Token: 0x040198AA RID: 104618
		internal const int ItemDoesNotExist = 4007;

		// Token: 0x040198AB RID: 104619
		internal const int ChildItemCountExeeded = 4008;

		// Token: 0x040198AC RID: 104620
		internal const int MacDocumentCountExceeded = 4009;

		// Token: 0x040198AD RID: 104621
		internal const int MaxFolderCountExceeded = 4010;

		// Token: 0x040198AE RID: 104622
		internal const int MaxItemCountExceeded = 4011;

		// Token: 0x040198AF RID: 104623
		internal const int PathTooLong = 4012;

		// Token: 0x040198B0 RID: 104624
		internal const int RelationshipNameAlreadExists = 4013;

		// Token: 0x040198B1 RID: 104625
		internal const int VersionNumberDoesNotMatch = 4014;

		// Token: 0x040198B2 RID: 104626
		internal const int ItemAlreadyExist = 4015;

		// Token: 0x040198B3 RID: 104627
		internal const int UploadSessionNotFound = 4016;

		// Token: 0x040198B4 RID: 104628
		internal const int InvalidSyncToken = 4017;

		// Token: 0x040198B5 RID: 104629
		internal const int UploadSessionInProgress = 4018;

		// Token: 0x040198B6 RID: 104630
		internal const int UploadSessionRetry = 4019;

		// Token: 0x040198B7 RID: 104631
		internal const int StreamInfoUnavailable = 4020;

		// Token: 0x040198B8 RID: 104632
		internal const int CompoundOperationNotSupported = 4021;

		// Token: 0x040198B9 RID: 104633
		internal const int ConcurrentUpdateConflict = 4022;

		// Token: 0x040198BA RID: 104634
		internal const int ScopeDoesNotExist = 4023;

		// Token: 0x040198BB RID: 104635
		internal const int ResyncRequested = 4024;
	}
}
