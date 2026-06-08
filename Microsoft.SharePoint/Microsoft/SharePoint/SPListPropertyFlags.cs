using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020014DE RID: 5342
	[Flags]
	internal enum SPListPropertyFlags : long
	{
		// Token: 0x040088C9 RID: 35017
		OrderedList = 1L,
		// Token: 0x040088CA RID: 35018
		PublicList = 2L,
		// Token: 0x040088CB RID: 35019
		UndeletableList = 4L,
		// Token: 0x040088CC RID: 35020
		DisableAttachments = 8L,
		// Token: 0x040088CD RID: 35021
		IsCatalog = 16L,
		// Token: 0x040088CE RID: 35022
		MultipleMeetingDataList = 32L,
		// Token: 0x040088CF RID: 35023
		EnableAssignToEmail = 64L,
		// Token: 0x040088D0 RID: 35024
		VersioningEnabled = 128L,
		// Token: 0x040088D1 RID: 35025
		HiddenList = 256L,
		// Token: 0x040088D2 RID: 35026
		RequestAccessDenied = 512L,
		// Token: 0x040088D3 RID: 35027
		ModeratedList = 1024L,
		// Token: 0x040088D4 RID: 35028
		AllowMultiVote = 2048L,
		// Token: 0x040088D5 RID: 35029
		ShowUser = 4096L,
		// Token: 0x040088D6 RID: 35030
		ExcludeFromTemplate = 8192L,
		// Token: 0x040088D7 RID: 35031
		RootWebOnly = 16384L,
		// Token: 0x040088D8 RID: 35032
		MustSaveRootFiles = 32768L,
		// Token: 0x040088D9 RID: 35033
		PrivateList = 131072L,
		// Token: 0x040088DA RID: 35034
		ForceCheckout = 262144L,
		// Token: 0x040088DB RID: 35035
		EnableMinorVersions = 524288L,
		// Token: 0x040088DC RID: 35036
		AuthorVisibility = 1048576L,
		// Token: 0x040088DD RID: 35037
		ApproverVisibility = 2097152L,
		// Token: 0x040088DE RID: 35038
		EnableContentTypes = 4194304L,
		// Token: 0x040088DF RID: 35039
		FieldSchemaModified = 8388608L,
		// Token: 0x040088E0 RID: 35040
		EnableThumbnails = 16777216L,
		// Token: 0x040088E1 RID: 35041
		AllowEveryoneViewItems = 33554432L,
		// Token: 0x040088E2 RID: 35042
		WorkflowsAssociated = 67108864L,
		// Token: 0x040088E3 RID: 35043
		DisableDeployWithDependentList = 134217728L,
		// Token: 0x040088E4 RID: 35044
		DefaultItemOpen = 268435456L,
		// Token: 0x040088E5 RID: 35045
		DisableFolders = 536870912L,
		// Token: 0x040088E6 RID: 35046
		RestrictedTemplateList = 1073741824L,
		// Token: 0x040088E7 RID: 35047
		ForceUpdateViews = 2147483648L,
		// Token: 0x040088E8 RID: 35048
		ForceDefaultContentType = 4294967296L,
		// Token: 0x040088E9 RID: 35049
		CacheSchema = 8589934592L,
		// Token: 0x040088EA RID: 35050
		NoCrawl = 34359738368L,
		// Token: 0x040088EB RID: 35051
		AlwaysIncludeContent = 68719476736L,
		// Token: 0x040088EC RID: 35052
		DisallowContentTypes = 137438953472L,
		// Token: 0x040088ED RID: 35053
		SyndicationDisabled = 274877906944L,
		// Token: 0x040088EE RID: 35054
		IrmEnabled = 549755813888L,
		// Token: 0x040088EF RID: 35055
		IrmExpire = 1099511627776L,
		// Token: 0x040088F0 RID: 35056
		IrmReject = 2199023255552L,
		// Token: 0x040088F1 RID: 35057
		FetchPropertyBagForListView = 4398046511104L,
		// Token: 0x040088F2 RID: 35058
		EnablePeopleSelector = 8796093022208L,
		// Token: 0x040088F3 RID: 35059
		HasValidation = 17592186044416L,
		// Token: 0x040088F4 RID: 35060
		EnableResourceSelector = 35184372088832L,
		// Token: 0x040088F5 RID: 35061
		HasExternalDataSource = 70368744177664L,
		// Token: 0x040088F6 RID: 35062
		PreserveEmptyValues = 140737488355328L,
		// Token: 0x040088F7 RID: 35063
		HasListScopedUserCustomActions = 281474976710656L,
		// Token: 0x040088F8 RID: 35064
		ExcludeFromOfflineClient = 562949953421312L,
		// Token: 0x040088F9 RID: 35065
		EnforceDataValidation = 1125899906842624L,
		// Token: 0x040088FA RID: 35066
		DefaultItemOpenUseListSetting = 2251799813685248L,
		// Token: 0x040088FB RID: 35067
		IsApplicationList = 4503599627370496L,
		// Token: 0x040088FC RID: 35068
		DisableGridEditing = 9007199254740992L,
		// Token: 0x040088FD RID: 35069
		BrowserFileHandlingStrict = 18014398509481984L,
		// Token: 0x040088FE RID: 35070
		NavigateForFormsPages = 36028797018963968L,
		// Token: 0x040088FF RID: 35071
		StrictTypeCoercion = 72057594037927936L,
		// Token: 0x04008900 RID: 35072
		NeedUpdateSiteClientTag = 288230376151711744L,
		// Token: 0x04008901 RID: 35073
		ReadOnlyUI = 576460752303423488L,
		// Token: 0x04008902 RID: 35074
		RestrictUserUpdates = 1152921504606846976L,
		// Token: 0x04008903 RID: 35075
		IncludedInMyFilesScope = 2305843009213693952L,
		// Token: 0x04008904 RID: 35076
		DisableAutoIndex = 4611686018427387904L,
		// Token: 0x04008905 RID: 35077
		InvalidFlags = -1L
	}
}
