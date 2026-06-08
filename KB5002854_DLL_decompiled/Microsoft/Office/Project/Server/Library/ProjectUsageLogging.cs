using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Library;

public static class ProjectUsageLogging
{
	public enum Action
	{
		Create,
		Read,
		Update,
		Delete,
		Open,
		Save,
		Close,
		Remove,
		Compare,
		Contains,
		Enter,
		Leave,
		Recall,
		Submit,
		Approve,
		Load,
		ReadyToLeave,
		ReadProjectSecurityGroup,
		Accept,
		Reject
	}

	public enum Entity
	{
		Project,
		Task,
		Resource,
		Assignment,
		Engagement,
		Team,
		List,
		Property,
		Stage,
		Timesheet,
		AssignmentCollection,
		ProjectProperty,
		ListItem,
		ProjectStage,
		ProjectStageStatus,
		ProjectSecurityGroup,
		ProjectSite
	}

	internal static void ProjectUsageLogTag(uint tagId, ULSCat ulsCategory, IPJContext context, Action action, Entity entity, string source, Guid entityUid)
	{
		ProjectUsageLog(tagId, ulsCategory, context, action.ToInvariantString(), entity.ToInvariantString(), source, entityUid);
	}

	internal static void ProjectUsageLogTag(uint tagId, ULSCat ulsCategory, IPJContext context, Action action, Entity entity, string source, Guid entityUid, string key, object value)
	{
		ProjectUsageLog(tagId, ulsCategory, context, action.ToInvariantString(), entity.ToInvariantString(), source, entityUid, key, value);
	}

	internal static void ProjectUsageLogTag(uint tagId, ULSCat ulsCategory, IPJContext context, Action action, Entity entity, string source, Guid entityUid, string key1, object value1, string key2, object value2)
	{
		ProjectUsageLog(tagId, ulsCategory, context, action.ToInvariantString(), entity.ToInvariantString(), source, entityUid, key1, value1, key2, value2);
	}

	internal static void ProjectUsageLogTag(uint tagId, ULSCat ulsCategory, IPJContext context, Action action, Entity entity, string source, Guid entityUid, string key1, object value1, string key2, object value2, string key3, object value3)
	{
		ProjectUsageLog(tagId, ulsCategory, context, action.ToInvariantString(), entity.ToInvariantString(), source, entityUid, key1, value1, key2, value2, key3, value3);
	}

	internal static void ProjectUsageLogTag(uint tagId, ULSCat ulsCategory, IPJContext context, Action action, Entity entity, string source, Guid entityUid, string key1, object value1, string key2, object value2, string key3, object value3, string key4, object value4)
	{
		ProjectUsageLog(tagId, ulsCategory, context, action.ToInvariantString(), entity.ToInvariantString(), source, entityUid, key1, value1, key2, value2, key3, value3, key4, value4);
	}

	internal static void ProjectUsageLogTag(uint tagId, ULSCat ulsCategory, IPJContext context, Action action, Entity entity, string source, Guid entityUid, string key1, object value1, string key2, object value2, string key3, object value3, string key4, object value4, string key5, object value5)
	{
		ProjectUsageLog(tagId, ulsCategory, context, action.ToInvariantString(), entity.ToInvariantString(), source, entityUid, key1, value1, key2, value2, key3, value3, key4, value4, key5, value5);
	}

	internal static void ProjectUsageLogTag(uint tagId, ULSCat ulsCategory, IPJContext context, Action action, Entity entity, string source, Guid entityUid, string key1, object value1, string key2, object value2, string key3, object value3, string key4, object value4, string key5, object value5, string key6, object value6)
	{
		ProjectUsageLog(tagId, ulsCategory, context, action.ToInvariantString(), entity.ToInvariantString(), source, entityUid, key1, value1, key2, value2, key3, value3, key4, value4, key5, value5, key6, value6);
	}

	private static void ProjectUsageLog(uint tagId, ULSCat ulsCategory, IPJContext context, string action, string entity, string source, Guid entityUid, params object[] propertyBagContent)
	{
		string text = FormattedStringForSLAPI(propertyBagContent);
		ProjectUsageData logEvent = new ProjectUsageData(context.Site.ID, context.Site.Url, action, entity, source, entityUid, text);
		PSUtility.WriteSLAPILogNoThrowForUnitTests(logEvent);
		string text2 = EscapeForUls(action + " " + entity + " from " + source);
		string text3 = text2 + EscapeForUls(text);
		ULS.SendTraceTag(tagId, ulsCategory, ULSTraceLevel.Medium, "Start: " + text3);
		SPReliabilityMonitorBase.WriteStartTag(tagId, text2, null, default(Guid), (SPLogType)0);
	}

	internal static void ProjectUsageSuccessLogTag(uint tagId, ULSCat ulsCategory, Action action, Entity entity, string source)
	{
		string text = EscapeForUls(action.ToInvariantString() + " " + entity.ToInvariantString() + " from " + source);
		ULS.SendTraceTag(tagId, ulsCategory, ULSTraceLevel.Medium, "Success: " + text);
		SPReliabilityMonitorBase.WriteSuccessTag(tagId, text, null, default(Guid), (SPLogType)0);
	}

	internal static void ProjectUsageFailureLogTag(uint tagId, ULSCat ulsCategory, Action action, Entity entity, string source, string failureInformation)
	{
		string text = EscapeForUls(action.ToInvariantString() + " " + entity.ToInvariantString() + " from " + source + ". " + failureInformation);
		ULS.SendTraceTag(tagId, ulsCategory, ULSTraceLevel.Monitorable, "Failure: " + text);
		SPReliabilityMonitorBase.WriteFailureTag(tagId, text, null, default(Guid), (SPLogType)0);
	}

	internal static void ProjectUsageExpectedErrorTag(uint tagId, ULSCat ulsCategory, Action action, Entity entity, string source, string errorInformation)
	{
		string text = EscapeForUls(action.ToInvariantString() + " " + entity.ToInvariantString() + " from " + source + ". " + errorInformation);
		ULS.SendTraceTag(tagId, ulsCategory, ULSTraceLevel.Medium, "Failure: " + text);
		SPReliabilityMonitorBase.WriteFailureTag(tagId, text, null, default(Guid), (SPLogType)0);
	}

	private static string EscapeForUls(string logMessage)
	{
		if (logMessage.Contains("{") || logMessage.Contains("}"))
		{
			logMessage = logMessage.Replace('{', '[').Replace('}', ']');
		}
		return logMessage;
	}

	private static string FormattedStringForSLAPI(params object[] args)
	{
		string result = "";
		if (args.Length > 0)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(3);
			int num = args.Length;
			for (int i = 0; i < num; i += 2)
			{
				string key = "";
				string value = "";
				if (args[i] != null)
				{
					key = args[i].ToInvariantString();
				}
				if (i + 1 < num)
				{
					value = args[i + 1].ToInvariantString();
				}
				dictionary[key] = value;
			}
			result = new JavaScriptSerializer().Serialize(dictionary);
		}
		return result;
	}
}
