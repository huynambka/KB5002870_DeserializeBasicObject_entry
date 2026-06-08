using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Utilities;

[SubsetCallableType]
internal static class SPShimOutOfProcUtility
{
	[SubsetCallableIncludeInternalMember]
	internal static string GetAspNetRootFolder()
	{
		return SPUserCodeService.Local.AspNetRootFolder;
	}

	[SubsetCallableIncludeInternalMember]
	internal static int GetWorkerProcessExecutionTimeout()
	{
		return SPUserCodeService.Local.WorkerProcessExecutionTimeout;
	}

	[SubsetCallableIncludeInternalMember]
	internal static string GetSecurityPolicyFileCore()
	{
		return SPUserCodeService.Local.SecurityPolicyFileCore;
	}

	[SubsetCallableIncludeInternalMember]
	internal static string AssemblyCacheManager_GetStrongName(string fullName)
	{
		return SPUserCodeAssemblyCacheManager.GetStrongName(fullName);
	}

	[SubsetCallableIncludeInternalMember]
	internal static string SPUtility_GetGenericSetupPath(string strSubdir)
	{
		return SPUtility.GetVersionedGenericSetupPath(strSubdir, 15);
	}
}
