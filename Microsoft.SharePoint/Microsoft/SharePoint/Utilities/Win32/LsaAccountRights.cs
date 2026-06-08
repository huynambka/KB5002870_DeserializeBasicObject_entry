using System;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037D3 RID: 14291
	internal sealed class LsaAccountRights
	{
		// Token: 0x0401ACE4 RID: 109796
		internal const string SE_INTERACTIVE_LOGON_NAME = "SeInteractiveLogonRight";

		// Token: 0x0401ACE5 RID: 109797
		internal const string SE_NETWORK_LOGON_NAME = "SeNetworkLogonRight";

		// Token: 0x0401ACE6 RID: 109798
		internal const string SE_BATCH_LOGON_NAME = "SeBatchLogonRight";

		// Token: 0x0401ACE7 RID: 109799
		internal const string SE_SERVICE_LOGON_NAME = "SeServiceLogonRight";

		// Token: 0x0401ACE8 RID: 109800
		internal const string SE_DENY_INTERACTIVE_LOGON_NAME = "SeDenyInteractiveLogonRight";

		// Token: 0x0401ACE9 RID: 109801
		internal const string SE_DENY_NETWORK_LOGON_NAME = "SeDenyNetworkLogonRight";

		// Token: 0x0401ACEA RID: 109802
		internal const string SE_DENY_BATCH_LOGON_NAME = "SeDenyBatchLogonRight";

		// Token: 0x0401ACEB RID: 109803
		internal const string SE_DENY_SERVICE_LOGON_NAME = "SeDenyServiceLogonRight";

		// Token: 0x0401ACEC RID: 109804
		internal const string SE_REMOTE_INTERACTIVE_LOGON_NAME = "SeRemoteInteractiveLogonRight";

		// Token: 0x0401ACED RID: 109805
		internal const string SE_DENY_REMOTE_INTERACTIVE_LOGON_NAME = "SeDenyRemoteInteractiveLogonRight";

		// Token: 0x0401ACEE RID: 109806
		internal const string SE_ASSIGNPRIMARYTOKEN_NAME = "SeAssignPrimaryTokenPrivilege";

		// Token: 0x0401ACEF RID: 109807
		internal const string SE_INCREASE_QUOTA_NAME = "SeIncreaseQuotaPrivilege";
	}
}
