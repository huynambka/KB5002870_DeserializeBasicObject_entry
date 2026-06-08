using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009BB RID: 2491
	internal static class SPServerRoleConversionUtil
	{
		// Token: 0x06006720 RID: 26400 RVA: 0x00308B4C File Offset: 0x00306D4C
		public static Guid Convert(IDictionary<SPServer, SPServerRole> roleConversionDictionary)
		{
			SPServerRoleConversionUtil.DeleteAllExistingJobResultsObjects();
			IEnumerable<KeyValuePair<SPServer, SPServerRole>> enumerable = roleConversionDictionary.Where<KeyValuePair<SPServer, SPServerRole>>((KeyValuePair<SPServer, SPServerRole> kvp) => kvp.Key.Role != kvp.Value);
			if (!enumerable.Any<KeyValuePair<SPServer, SPServerRole>>())
			{
				return Guid.Empty;
			}
			SPServerRoleConversionJobResults spserverRoleConversionJobResults = new SPServerRoleConversionJobResults("ServerRoleConversionJobResult-7AA416AB-D30E-4F54-AA1A-30D261DF2426", SPFarm.Local.TimerService);
			spserverRoleConversionJobResults.Update();
			foreach (KeyValuePair<SPServer, SPServerRole> keyValuePair in enumerable)
			{
				SPServer key = keyValuePair.Key;
				SPServerRole value = keyValuePair.Value;
				SPServerRoleConversionJobDefinition spserverRoleConversionJobDefinition = new SPServerRoleConversionJobDefinition(key, value, spserverRoleConversionJobResults);
				SPTimerJobUtility.ScheduleOneTimeJob(spserverRoleConversionJobDefinition);
			}
			return spserverRoleConversionJobResults.Id;
		}

		// Token: 0x06006721 RID: 26401 RVA: 0x00308C2C File Offset: 0x00306E2C
		public static bool WaitForConvertResult(Guid jobResultId)
		{
			while (SPServerRoleConversionUtil.DoesTimerJobExist())
			{
				Thread.Sleep(500);
			}
			SPServerRoleConversionJobResults spserverRoleConversionJobResults = new SPServerRoleConversionJobResultsCollection(SPFarm.Local.TimerService).FirstOrDefault<SPServerRoleConversionJobResults>((SPServerRoleConversionJobResults r) => r.Id == jobResultId);
			if (spserverRoleConversionJobResults == null)
			{
				ULS.SendTraceTag(8726034U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "There should be one role conversion job result, but found nothing here.");
				return true;
			}
			return spserverRoleConversionJobResults.Succeeded;
		}

		// Token: 0x06006722 RID: 26402 RVA: 0x00308CAF File Offset: 0x00306EAF
		public static IEnumerable<SPServerRole> GetRoleCandidates()
		{
			if (SPFarm.Local.Servers.Count<SPServer>((SPServer s) => s.Role != SPServerRole.Invalid) != 1)
			{
				return SPServerRoleConversionUtil.MultipleServerRoleCandidates;
			}
			return SPServerRoleConversionUtil.SingleServerRoleCandidates;
		}

		// Token: 0x06006723 RID: 26403 RVA: 0x00308CEB File Offset: 0x00306EEB
		internal static string GetTimerJobName(SPServer server)
		{
			if (server == null)
			{
				throw new ArgumentNullException("server");
			}
			return "job-server-role-conversion-" + server.Name;
		}

		// Token: 0x06006724 RID: 26404 RVA: 0x00308D14 File Offset: 0x00306F14
		internal static bool DoesTimerJobExist(SPServer server)
		{
			string timerJobName = SPServerRoleConversionUtil.GetTimerJobName(server);
			SPServerRoleConversionJobDefinition value = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPServerRoleConversionJobDefinition>(timerJobName);
			return value != null;
		}

		// Token: 0x06006725 RID: 26405 RVA: 0x00308D52 File Offset: 0x00306F52
		internal static bool DoesTimerJobExist()
		{
			return SPFarm.LocalOrThrow.TimerService.Instances.Any<SPServiceInstance>((SPServiceInstance instance) => SPServerRoleConversionUtil.DoesTimerJobExist(instance.Server));
		}

		// Token: 0x06006726 RID: 26406 RVA: 0x00308D94 File Offset: 0x00306F94
		internal static bool IsNewRoleValidForServer(SPServer server, SPServerRole newRole)
		{
			if (server == null)
			{
				throw new ArgumentNullException("server");
			}
			SPServerRole role = server.Role;
			if (role == newRole)
			{
				return true;
			}
			if (role == SPServerRole.Invalid || role == SPServerRole.SingleServer)
			{
				return false;
			}
			if (newRole == SPServerRole.Invalid || newRole == SPServerRole.SingleServer)
			{
				return false;
			}
			if (newRole == SPServerRole.SingleServerFarm)
			{
				SPFarm farm = server.Farm;
				int num = farm.Servers.Count<SPServer>((SPServer s) => s.Role != SPServerRole.Invalid);
				return num == 1;
			}
			return true;
		}

		// Token: 0x06006727 RID: 26407 RVA: 0x00308E28 File Offset: 0x00307028
		internal static List<string> GetAllPreValidationErrors(IDictionary<SPServer, SPServerRole> serverRoleMap, bool validateServersWithNewRolesOnly = true)
		{
			List<string> list = new List<string>();
			IEnumerable<KeyValuePair<SPServer, SPServerRole>> enumerable;
			if (!validateServersWithNewRolesOnly)
			{
				enumerable = serverRoleMap;
			}
			else
			{
				enumerable = serverRoleMap.Where<KeyValuePair<SPServer, SPServerRole>>((KeyValuePair<SPServer, SPServerRole> kvp) => kvp.Key.Role != kvp.Value);
			}
			IEnumerable<KeyValuePair<SPServer, SPServerRole>> enumerable2 = enumerable;
			foreach (KeyValuePair<SPServer, SPServerRole> keyValuePair in enumerable2)
			{
				string preValidationError = SPServerRoleConversionUtil.GetPreValidationError(keyValuePair.Key, keyValuePair.Value);
				if (!string.IsNullOrEmpty(preValidationError))
				{
					list.Add(preValidationError);
				}
			}
			return list;
		}

		// Token: 0x06006728 RID: 26408 RVA: 0x00308EC4 File Offset: 0x003070C4
		internal static string GetPreValidationError(SPServer server, SPServerRole newRole)
		{
			string text = string.Empty;
			if (newRole == SPServerRole.Custom)
			{
				return text;
			}
			if ((newRole == SPServerRole.DistributedCache || newRole == SPServerRole.WebFrontEndWithDistributedCache || newRole == SPServerRole.SingleServerFarm) && server.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>() == null)
			{
				SPDistributedCacheService value = SPFarm.Local.Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
				if (value.AutoProvision)
				{
					string text2 = "Add-SPDistributedCacheServiceInstance -Role " + newRole;
					text = SPResource.GetString("ServerRoleConversion_DCServiceInstanceNotConfigured", new object[] { text2 }) + " ";
				}
			}
			foreach (SPServiceInstance spserviceInstance in server.ServiceInstances)
			{
				IEnumerable<string> enumerable;
				if (!spserviceInstance.IsReadyForRoleConversion(newRole, out enumerable))
				{
					foreach (string text3 in enumerable)
					{
						text = text + text3 + " ";
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = server.Address + ": " + text;
			}
			return text;
		}

		// Token: 0x06006729 RID: 26409 RVA: 0x0030900C File Offset: 0x0030720C
		private static void DeleteAllExistingJobResultsObjects()
		{
			IEnumerable<SPServerRoleConversionJobResults> enumerable = new SPServerRoleConversionJobResultsCollection(SPFarm.Local.TimerService).Where<SPServerRoleConversionJobResults>((SPServerRoleConversionJobResults r) => r.Name == "ServerRoleConversionJobResult-7AA416AB-D30E-4F54-AA1A-30D261DF2426");
			foreach (SPServerRoleConversionJobResults spserverRoleConversionJobResults in enumerable)
			{
				spserverRoleConversionJobResults.Delete();
			}
		}

		// Token: 0x04003D71 RID: 15729
		private const string JobResultName = "ServerRoleConversionJobResult-7AA416AB-D30E-4F54-AA1A-30D261DF2426";

		// Token: 0x04003D72 RID: 15730
		private static readonly IEnumerable<SPServerRole> MultipleServerRoleCandidates = new SPServerRole[]
		{
			SPServerRole.Application,
			SPServerRole.WebFrontEnd,
			SPServerRole.DistributedCache,
			SPServerRole.Search,
			SPServerRole.ApplicationWithSearch,
			SPServerRole.WebFrontEndWithDistributedCache,
			SPServerRole.Custom
		};

		// Token: 0x04003D73 RID: 15731
		private static readonly IEnumerable<SPServerRole> SingleServerRoleCandidates = SPServerRoleConversionUtil.MultipleServerRoleCandidates.Concat<SPServerRole>(new SPServerRole[] { SPServerRole.SingleServerFarm });
	}
}
