using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F92 RID: 8082
	[Guid("545F033E-B4E3-4cf9-A161-C44B8634C6A6")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPUserCodeLightweightSolutionAssemblyGroupProvider
	{
		// Token: 0x06013EF8 RID: 81656 RVA: 0x007B7824 File Offset: 0x007B5A24
		public static SPUserCodeAssemblyFileDefinition[] GetAssembliesInGroup(Guid siteId, string assemblyGroupId)
		{
			Verify.ArgumentNotEmptyTag(1717908841U, ULSCat.msoulscat_WSS_UserCode, siteId, "siteId");
			SPUserCodeAssemblyFileDefinition[] array;
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6898634U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeLightweightSolutionAssemblyGroupProvider.GetAssembliesInGroup"))
			{
				Guid solutionIdFromAssemblyGroupId = SPUserCodeLightweightSolutionAssemblyGroupProvider.GetSolutionIdFromAssemblyGroupId(assemblyGroupId);
				string solutionHashFromAssemblyGroupId = SPUserCodeLightweightSolutionAssemblyGroupProvider.GetSolutionHashFromAssemblyGroupId(assemblyGroupId);
				List<SPUserCodeAssemblyFileDefinition> list = null;
				SPUserCodeSolutionPackage spuserCodeSolutionPackage = null;
				try
				{
					spuserCodeSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackage(null, siteId, solutionIdFromAssemblyGroupId, solutionHashFromAssemblyGroupId);
					list = spuserCodeSolutionPackage.GetAssemblyFileDefinitions();
					SPUserCodeTracing.SendTraceTag(6410658U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Fetched assembly file definitions for Sandbox Solution assembly group {0} at siteID {1}.", new object[] { assemblyGroupId, siteId });
				}
				finally
				{
					if (spuserCodeSolutionPackage != null)
					{
						spuserCodeSolutionPackage.CloseTempDirectory(true);
					}
				}
				array = ((list != null) ? list.ToArray() : null);
			}
			return array;
		}

		// Token: 0x06013EF9 RID: 81657 RVA: 0x007B78FC File Offset: 0x007B5AFC
		internal static SPUserCodeAssemblyGroupId GetSPUserCodeAssemblyGroupId(Guid solutionId, string hash)
		{
			return new SPUserCodeAssemblyGroupId
			{
				GroupId = solutionId.ToString("N").ToUpper(CultureInfo.InvariantCulture) + "-" + hash
			};
		}

		// Token: 0x06013EFA RID: 81658 RVA: 0x007B7938 File Offset: 0x007B5B38
		internal static Guid GetSolutionIdFromAssemblyGroupId(string assemblyGroupId)
		{
			Verify.ArgumentNotEmptyTag(1717908842U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentWithinRangeTag<int>(0U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId.Length, "assemblyGroupId.Length", 34, int.MaxValue);
			Guid guid;
			try
			{
				string text = assemblyGroupId.Substring(0, 32);
				guid = new Guid(text);
			}
			catch
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908843U, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException(SPResource.GetString("AssemblyGroupIdNotValidException", new object[0])), "the assemblyGroupId is not a valid Guid {0}", new object[] { assemblyGroupId });
			}
			return guid;
		}

		// Token: 0x06013EFB RID: 81659 RVA: 0x007B79D4 File Offset: 0x007B5BD4
		internal static string GetSolutionHashFromAssemblyGroupId(string assemblyGroupId)
		{
			Verify.ArgumentNotEmptyTag(1717908844U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentWithinRangeTag<int>(0U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId.Length, "assemblyGroupId.Length", 34, int.MaxValue);
			return assemblyGroupId.Substring(33);
		}

		// Token: 0x0400D125 RID: 53541
		private const int AssemblyGroupIdMinLength = 34;
	}
}
