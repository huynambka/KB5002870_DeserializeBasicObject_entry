using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F47 RID: 8007
	[SubsetCallableType]
	internal static class SPShimOutOfProcUtility
	{
		// Token: 0x06013D01 RID: 81153 RVA: 0x007AEE78 File Offset: 0x007AD078
		[SubsetCallableIncludeInternalMember]
		internal static string GetAspNetRootFolder()
		{
			return SPUserCodeService.Local.AspNetRootFolder;
		}

		// Token: 0x06013D02 RID: 81154 RVA: 0x007AEE84 File Offset: 0x007AD084
		[SubsetCallableIncludeInternalMember]
		internal static int GetWorkerProcessExecutionTimeout()
		{
			return SPUserCodeService.Local.WorkerProcessExecutionTimeout;
		}

		// Token: 0x06013D03 RID: 81155 RVA: 0x007AEE90 File Offset: 0x007AD090
		[SubsetCallableIncludeInternalMember]
		internal static string GetSecurityPolicyFileCore()
		{
			return SPUserCodeService.Local.SecurityPolicyFileCore;
		}

		// Token: 0x06013D04 RID: 81156 RVA: 0x007AEE9C File Offset: 0x007AD09C
		[SubsetCallableIncludeInternalMember]
		internal static string AssemblyCacheManager_GetStrongName(string fullName)
		{
			return SPUserCodeAssemblyCacheManager.GetStrongName(fullName);
		}

		// Token: 0x06013D05 RID: 81157 RVA: 0x007AEEA4 File Offset: 0x007AD0A4
		[SubsetCallableIncludeInternalMember]
		internal static string SPUtility_GetGenericSetupPath(string strSubdir)
		{
			return SPUtility.GetVersionedGenericSetupPath(strSubdir, 15);
		}
	}
}
