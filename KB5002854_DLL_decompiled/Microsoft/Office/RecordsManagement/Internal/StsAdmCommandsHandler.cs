using System;
using System.Collections.Specialized;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.StsAdmin;

namespace Microsoft.Office.RecordsManagement.Internal;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class StsAdmCommandsHandler : ISPStsadmCommand
{
	private static string GetJobNameFromCommand(string command)
	{
		command = command.ToLowerInvariant();
		return command switch
		{
			"setpolicyschedule" => "PolicyUpdateProcessing", 
			"setsearchandprocessschedule" => "SearchAndProcess", 
			"setholdschedule" => "HoldProcessing", 
			"setrecordsrepositoryschedule" => "RouterProcessingJob", 
			"setbulkworkflowtaskprocessingschedule" => "BulkWorkflow", 
			_ => throw new InvalidOperationException(), 
		};
	}

	private static string GetScheduleFromParam(StringDictionary keyValues)
	{
		string text = null;
		if (!keyValues.ContainsKey("schedule"))
		{
			throw new ArgumentException("schedule");
		}
		return keyValues["schedule"];
	}

	public int Run(string command, StringDictionary keyValues, out string output)
	{
		string jobNameFromCommand = GetJobNameFromCommand(command);
		string scheduleFromParam = GetScheduleFromParam(keyValues);
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)
		{
			PolicyConfigService.EnsureJobDefinitionSchedule(item, jobNameFromCommand, scheduleFromParam, fSetSchedule: true);
		}
		output = string.Empty;
		return 0;
	}

	public string GetHelpMessage(string command)
	{
		return "-schedule <recurrence string>";
	}
}
