using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[Guid("545F033E-B4E3-4cf9-A161-C44B8634C6A6")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPUserCodeLightweightSolutionAssemblyGroupProvider
{
	private const int AssemblyGroupIdMinLength = 34;

	public static SPUserCodeAssemblyFileDefinition[] GetAssembliesInGroup(Guid siteId, string assemblyGroupId)
	{
		Verify.ArgumentNotEmptyTag(1717908841u, ULSCat.msoulscat_WSS_UserCode, siteId, "siteId");
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898634u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeLightweightSolutionAssemblyGroupProvider.GetAssembliesInGroup"))
		{
			Guid solutionIdFromAssemblyGroupId = GetSolutionIdFromAssemblyGroupId(assemblyGroupId);
			string solutionHashFromAssemblyGroupId = GetSolutionHashFromAssemblyGroupId(assemblyGroupId);
			List<SPUserCodeAssemblyFileDefinition> list = null;
			SPUserCodeSolutionPackage sPUserCodeSolutionPackage = null;
			try
			{
				sPUserCodeSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackage(null, siteId, solutionIdFromAssemblyGroupId, solutionHashFromAssemblyGroupId);
				list = sPUserCodeSolutionPackage.GetAssemblyFileDefinitions();
				SPUserCodeTracing.SendTraceTag(6410658u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Fetched assembly file definitions for Sandbox Solution assembly group {0} at siteID {1}.", assemblyGroupId, siteId);
			}
			finally
			{
				sPUserCodeSolutionPackage?.CloseTempDirectory(delete: true);
			}
			return list?.ToArray();
		}
	}

	internal static SPUserCodeAssemblyGroupId GetSPUserCodeAssemblyGroupId(Guid solutionId, string hash)
	{
		SPUserCodeAssemblyGroupId sPUserCodeAssemblyGroupId = new SPUserCodeAssemblyGroupId();
		sPUserCodeAssemblyGroupId.GroupId = solutionId.ToString("N").ToUpper(CultureInfo.InvariantCulture) + "-" + hash;
		return sPUserCodeAssemblyGroupId;
	}

	internal static Guid GetSolutionIdFromAssemblyGroupId(string assemblyGroupId)
	{
		Verify.ArgumentNotEmptyTag(1717908842u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentWithinRangeTag(0u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId.Length, "assemblyGroupId.Length", 34, int.MaxValue);
		try
		{
			string g = assemblyGroupId.Substring(0, 32);
			return new Guid(g);
		}
		catch
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717908843u, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException(SPResource.GetString("AssemblyGroupIdNotValidException")), "the assemblyGroupId is not a valid Guid {0}", assemblyGroupId);
		}
	}

	internal static string GetSolutionHashFromAssemblyGroupId(string assemblyGroupId)
	{
		Verify.ArgumentNotEmptyTag(1717908844u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentWithinRangeTag(0u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId.Length, "assemblyGroupId.Length", 34, int.MaxValue);
		return assemblyGroupId.Substring(33);
	}
}
