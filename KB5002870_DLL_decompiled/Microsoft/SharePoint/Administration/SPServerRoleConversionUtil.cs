using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPServerRoleConversionUtil
{
	private const string JobResultName = "ServerRoleConversionJobResult-7AA416AB-D30E-4F54-AA1A-30D261DF2426";

	private static readonly IEnumerable<SPServerRole> MultipleServerRoleCandidates;

	private static readonly IEnumerable<SPServerRole> SingleServerRoleCandidates;

	static SPServerRoleConversionUtil()
	{
		MultipleServerRoleCandidates = new SPServerRole[7]
		{
			SPServerRole.Application,
			SPServerRole.WebFrontEnd,
			SPServerRole.DistributedCache,
			SPServerRole.Search,
			SPServerRole.ApplicationWithSearch,
			SPServerRole.WebFrontEndWithDistributedCache,
			SPServerRole.Custom
		};
		SingleServerRoleCandidates = MultipleServerRoleCandidates.Concat(new SPServerRole[1] { SPServerRole.SingleServerFarm });
	}

	public static Guid Convert(IDictionary<SPServer, SPServerRole> roleConversionDictionary)
	{
		DeleteAllExistingJobResultsObjects();
		IEnumerable<KeyValuePair<SPServer, SPServerRole>> enumerable = roleConversionDictionary.Where((KeyValuePair<SPServer, SPServerRole> kvp) => kvp.Key.Role != kvp.Value);
		if (!enumerable.Any())
		{
			return Guid.Empty;
		}
		SPServerRoleConversionJobResults sPServerRoleConversionJobResults = new SPServerRoleConversionJobResults("ServerRoleConversionJobResult-7AA416AB-D30E-4F54-AA1A-30D261DF2426", SPFarm.Local.TimerService);
		sPServerRoleConversionJobResults.Update();
		foreach (KeyValuePair<SPServer, SPServerRole> item in enumerable)
		{
			SPServer key = item.Key;
			SPServerRole value = item.Value;
			SPServerRoleConversionJobDefinition jobDefinition = new SPServerRoleConversionJobDefinition(key, value, sPServerRoleConversionJobResults);
			SPTimerJobUtility.ScheduleOneTimeJob(jobDefinition);
		}
		return sPServerRoleConversionJobResults.Id;
	}

	public static bool WaitForConvertResult(Guid jobResultId)
	{
		while (DoesTimerJobExist())
		{
			Thread.Sleep(500);
		}
		SPServerRoleConversionJobResults sPServerRoleConversionJobResults = new SPServerRoleConversionJobResultsCollection(SPFarm.Local.TimerService).FirstOrDefault((SPServerRoleConversionJobResults r) => r.Id == jobResultId);
		if (sPServerRoleConversionJobResults == null)
		{
			ULS.SendTraceTag(8726034u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "There should be one role conversion job result, but found nothing here.");
			return true;
		}
		return sPServerRoleConversionJobResults.Succeeded;
	}

	public static IEnumerable<SPServerRole> GetRoleCandidates()
	{
		if (SPFarm.Local.Servers.Count((SPServer s) => s.Role != SPServerRole.Invalid) != 1)
		{
			return MultipleServerRoleCandidates;
		}
		return SingleServerRoleCandidates;
	}

	internal static string GetTimerJobName(SPServer server)
	{
		if (server == null)
		{
			throw new ArgumentNullException("server");
		}
		return "job-server-role-conversion-" + server.Name;
	}

	internal static bool DoesTimerJobExist(SPServer server)
	{
		string timerJobName = GetTimerJobName(server);
		SPServerRoleConversionJobDefinition value = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPServerRoleConversionJobDefinition>(timerJobName);
		return value != null;
	}

	internal static bool DoesTimerJobExist()
	{
		return SPFarm.LocalOrThrow.TimerService.Instances.Any((SPServiceInstance instance) => DoesTimerJobExist(instance.Server));
	}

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
		switch (newRole)
		{
		case SPServerRole.Invalid:
		case SPServerRole.SingleServer:
			return false;
		case SPServerRole.SingleServerFarm:
		{
			SPFarm farm = server.Farm;
			int num = farm.Servers.Count((SPServer s) => s.Role != SPServerRole.Invalid);
			return num == 1;
		}
		default:
			return true;
		}
	}

	internal static List<string> GetAllPreValidationErrors(IDictionary<SPServer, SPServerRole> serverRoleMap, bool validateServersWithNewRolesOnly = true)
	{
		List<string> list = new List<string>();
		IEnumerable<KeyValuePair<SPServer, SPServerRole>> enumerable = (validateServersWithNewRolesOnly ? serverRoleMap.Where((KeyValuePair<SPServer, SPServerRole> kvp) => kvp.Key.Role != kvp.Value) : serverRoleMap);
		foreach (KeyValuePair<SPServer, SPServerRole> item in enumerable)
		{
			string preValidationError = GetPreValidationError(item.Key, item.Value);
			if (!string.IsNullOrEmpty(preValidationError))
			{
				list.Add(preValidationError);
			}
		}
		return list;
	}

	internal static string GetPreValidationError(SPServer server, SPServerRole newRole)
	{
		string text = string.Empty;
		switch (newRole)
		{
		case SPServerRole.Custom:
			return text;
		case SPServerRole.SingleServerFarm:
		case SPServerRole.DistributedCache:
		case SPServerRole.WebFrontEndWithDistributedCache:
			if (server.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>() == null)
			{
				SPDistributedCacheService value = SPFarm.Local.Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
				if (value.AutoProvision)
				{
					string text2 = "Add-SPDistributedCacheServiceInstance -Role " + newRole;
					text = SPResource.GetString("ServerRoleConversion_DCServiceInstanceNotConfigured", text2) + " ";
				}
			}
			break;
		}
		foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
		{
			if (serviceInstance.IsReadyForRoleConversion(newRole, out var errorMessages))
			{
				continue;
			}
			foreach (string item in errorMessages)
			{
				text = text + item + " ";
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = server.Address + ": " + text;
		}
		return text;
	}

	private static void DeleteAllExistingJobResultsObjects()
	{
		IEnumerable<SPServerRoleConversionJobResults> enumerable = new SPServerRoleConversionJobResultsCollection(SPFarm.Local.TimerService).Where((SPServerRoleConversionJobResults r) => r.Name == "ServerRoleConversionJobResult-7AA416AB-D30E-4F54-AA1A-30D261DF2426");
		foreach (SPServerRoleConversionJobResults item in enumerable)
		{
			item.Delete();
		}
	}
}
