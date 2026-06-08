using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(Project), TargetTypeId = "{533000bc-b31e-43a1-abd9-d5e7710cc641}")]
internal class ProjectServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[36]
	{
		"ApprovedEnd", "ApprovedStart", "CalculateActualCosts", "CalculatesActualCosts", "CheckedOutDate", "CheckOutDescription", "CheckOutId", "CreatedDate", "CriticalSlackLimit", "DefaultFinishTime",
		"DefaultOvertimeRateUnits", "DefaultStandardRateUnits", "DefaultStartTime", "HasMppPendingImport", "HonorConstraints", "Id", "IsCheckedOut", "LastPublishedDate", "LastSavedDate", "ListId",
		"MoveActualIfLater", "MoveActualToStatus", "MoveRemainingIfEarlier", "MoveRemainingToStatus", "MultipleCriticalPaths", "OptimizerDecision", "PercentComplete", "PlannerDecision", "ProjectSiteUrl", "ProjectType",
		"SplitInProgress", "SpreadActualCostsToStatus", "SpreadPercentCompleteToStatus", "SummaryTaskId", "TaskListId", "WebId"
	};

	private static string[] s_refProperties = new string[9] { "CheckedOutBy", "CustomFields", "Engagements", "EnterpriseProjectType", "UserPermissions", "Phase", "ProjectSummaryTask", "QueueJobs", "Stage" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[5] { "HasMppPendingImport", "ListId", "ProjectSiteUrl", "TaskListId", "WebId" };

	private static Guid s_targetTypeId = new Guid("{533000bc-b31e-43a1-abd9-d5e7710cc641}");

	protected override Type TargetType => typeof(Project);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.Project";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetCustomFieldValue_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = DataConverter.ToObject(argument, proxyContext);
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void UpdateIdeaListItemStatus_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string status = DataConverter.ToString(argument, proxyContext);
		target.UpdateIdeaListItemStatus(status);
	}

	private static void UpdateProjectStageStatus_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Stage stage = DataConverter.GetObject<Stage>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string statusInformation = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		UpdateProjectStageStatusFieldValue stageStatusValue = DataConverter.ToEnum<UpdateProjectStageStatusFieldValue>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 3);
		bool append = DataConverter.ToBoolean(argument, proxyContext);
		target.UpdateProjectStageStatus(stage, statusInformation, stageStatusValue, append);
	}

	private static void EnterProjectStage_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Stage stage = DataConverter.GetObject<Stage>(argument, proxyContext);
		target.EnterProjectStage(stage);
	}

	private static void LeaveProjectStage_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.LeaveProjectStage();
	}

	private static ReadyToLeaveProjectStageValue ReadyToLeaveProjectStage_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.ReadyToLeaveProjectStage();
	}

	private static ResourcePlan GetResourcePlanByUrl_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string start = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string end = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string scale = DataConverter.ToString(argument, proxyContext);
		return target.GetResourcePlan(start, end, scale);
	}

	private static ResourcePlan GetResourcePlan_MethodProxy(Project target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime start = DataConverter.ToDateTime(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		DateTime end = DataConverter.ToDateTime(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		TimeScaleClass.TimeScale timeScale = DataConverter.ToEnum<TimeScaleClass.TimeScale>(argument, proxyContext);
		return target.GetResourcePlan(start, end, timeScale);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Project target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetCustomFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetCustomFieldValue", proxyContext);
			SetCustomFieldValue_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateIdeaListItemStatus":
			isVoid = true;
			CheckBlockedMethod("UpdateIdeaListItemStatus", proxyContext);
			UpdateIdeaListItemStatus_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateProjectStageStatus":
			isVoid = true;
			CheckBlockedMethod("UpdateProjectStageStatus", proxyContext);
			UpdateProjectStageStatus_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "EnterProjectStage":
			isVoid = true;
			CheckBlockedMethod("EnterProjectStage", proxyContext);
			EnterProjectStage_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "LeaveProjectStage":
			isVoid = true;
			CheckBlockedMethod("LeaveProjectStage", proxyContext);
			LeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "ReadyToLeaveProjectStage":
			isVoid = false;
			CheckBlockedMethod("ReadyToLeaveProjectStage", proxyContext);
			return ReadyToLeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
		case "GetResourcePlanByUrl":
			isVoid = false;
			CheckBlockedMethod("GetResourcePlanByUrl", proxyContext);
			return GetResourcePlanByUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "GetResourcePlan":
			isVoid = false;
			CheckBlockedMethod("GetResourcePlan", proxyContext);
			return GetResourcePlan_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Project project))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ApprovedEnd":
			CheckBlockedGetProperty("ApprovedEnd", proxyContext);
			return project.ApprovedEnd;
		case "ApprovedStart":
			CheckBlockedGetProperty("ApprovedStart", proxyContext);
			return project.ApprovedStart;
		case "CalculateActualCosts":
			CheckBlockedGetProperty("CalculateActualCosts", proxyContext);
			return project.CalculateActualCosts;
		case "CalculatesActualCosts":
			CheckBlockedGetProperty("CalculatesActualCosts", proxyContext);
			return project.CalculatesActualCosts;
		case "CheckedOutBy":
			CheckBlockedGetProperty("CheckedOutBy", proxyContext);
			return project.CheckedOutBy;
		case "CheckedOutDate":
			CheckBlockedGetProperty("CheckedOutDate", proxyContext);
			return project.CheckedOutDate;
		case "CheckOutDescription":
			CheckBlockedGetProperty("CheckOutDescription", proxyContext);
			return project.CheckOutDescription;
		case "CheckOutId":
			CheckBlockedGetProperty("CheckOutId", proxyContext);
			return project.CheckOutId;
		case "CreatedDate":
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			return project.CreatedDate;
		case "CriticalSlackLimit":
			CheckBlockedGetProperty("CriticalSlackLimit", proxyContext);
			return project.CriticalSlackLimit;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return project.CustomFields;
		case "DefaultFinishTime":
			CheckBlockedGetProperty("DefaultFinishTime", proxyContext);
			return project.DefaultFinishTime;
		case "DefaultOvertimeRateUnits":
			CheckBlockedGetProperty("DefaultOvertimeRateUnits", proxyContext);
			return project.DefaultOvertimeRateUnits;
		case "DefaultStandardRateUnits":
			CheckBlockedGetProperty("DefaultStandardRateUnits", proxyContext);
			return project.DefaultStandardRateUnits;
		case "DefaultStartTime":
			CheckBlockedGetProperty("DefaultStartTime", proxyContext);
			return project.DefaultStartTime;
		case "Engagements":
			CheckBlockedGetProperty("Engagements", proxyContext);
			return project.Engagements;
		case "EnterpriseProjectType":
			CheckBlockedGetProperty("EnterpriseProjectType", proxyContext);
			return project.EnterpriseProjectType;
		case "HasMppPendingImport":
			CheckBlockedGetProperty("HasMppPendingImport", proxyContext);
			return project.HasMppPendingImport;
		case "HonorConstraints":
			CheckBlockedGetProperty("HonorConstraints", proxyContext);
			return project.HonorConstraints;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return project.Id;
		case "IsCheckedOut":
			CheckBlockedGetProperty("IsCheckedOut", proxyContext);
			return project.IsCheckedOut;
		case "LastPublishedDate":
			CheckBlockedGetProperty("LastPublishedDate", proxyContext);
			return project.LastPublishedDate;
		case "LastSavedDate":
			CheckBlockedGetProperty("LastSavedDate", proxyContext);
			return project.LastSavedDate;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return project.ListId;
		case "MoveActualIfLater":
			CheckBlockedGetProperty("MoveActualIfLater", proxyContext);
			return project.MoveActualIfLater;
		case "MoveActualToStatus":
			CheckBlockedGetProperty("MoveActualToStatus", proxyContext);
			return project.MoveActualToStatus;
		case "MoveRemainingIfEarlier":
			CheckBlockedGetProperty("MoveRemainingIfEarlier", proxyContext);
			return project.MoveRemainingIfEarlier;
		case "MoveRemainingToStatus":
			CheckBlockedGetProperty("MoveRemainingToStatus", proxyContext);
			return project.MoveRemainingToStatus;
		case "MultipleCriticalPaths":
			CheckBlockedGetProperty("MultipleCriticalPaths", proxyContext);
			return project.MultipleCriticalPaths;
		case "OptimizerDecision":
			CheckBlockedGetProperty("OptimizerDecision", proxyContext);
			return project.OptimizerDecision;
		case "PercentComplete":
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			return project.PercentComplete;
		case "UserPermissions":
			CheckBlockedGetProperty("UserPermissions", proxyContext);
			return project.Permissions;
		case "Phase":
			CheckBlockedGetProperty("Phase", proxyContext);
			return project.Phase;
		case "PlannerDecision":
			CheckBlockedGetProperty("PlannerDecision", proxyContext);
			return project.PlannerDecision;
		case "ProjectSiteUrl":
			CheckBlockedGetProperty("ProjectSiteUrl", proxyContext);
			return project.ProjectSiteUrl;
		case "ProjectSummaryTask":
			CheckBlockedGetProperty("ProjectSummaryTask", proxyContext);
			return project.ProjectSummaryTask;
		case "ProjectType":
			CheckBlockedGetProperty("ProjectType", proxyContext);
			return project.ProjectType;
		case "QueueJobs":
			CheckBlockedGetProperty("QueueJobs", proxyContext);
			return project.QueueJobs;
		case "SplitInProgress":
			CheckBlockedGetProperty("SplitInProgress", proxyContext);
			return project.SplitInProgress;
		case "SpreadActualCostsToStatus":
			CheckBlockedGetProperty("SpreadActualCostsToStatus", proxyContext);
			return project.SpreadActualCostsToStatus;
		case "SpreadPercentCompleteToStatus":
			CheckBlockedGetProperty("SpreadPercentCompleteToStatus", proxyContext);
			return project.SpreadPercentCompleteToStatus;
		case "Stage":
			CheckBlockedGetProperty("Stage", proxyContext);
			return project.Stage;
		case "SummaryTaskId":
			CheckBlockedGetProperty("SummaryTaskId", proxyContext);
			return project.SummaryTaskId;
		case "TaskListId":
			CheckBlockedGetProperty("TaskListId", proxyContext);
			return project.TaskListId;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return project.WebId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Project project))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ListId":
			CheckBlockedSetProperty("ListId", proxyContext);
			project.ListId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "WebId":
			CheckBlockedSetProperty("WebId", proxyContext);
			project.WebId = DataConverter.ToGuid(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		if (!(target is Project project))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ApprovedEnd":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedEnd", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.ApprovedEnd, proxyContext);
			break;
		case "ApprovedStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ApprovedStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.ApprovedStart, proxyContext);
			break;
		case "CalculateActualCosts":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CalculateActualCosts", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.CalculateActualCosts, proxyContext);
			break;
		case "CalculatesActualCosts":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CalculatesActualCosts", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.CalculatesActualCosts, proxyContext);
			break;
		case "CheckedOutBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckedOutBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.CheckedOutBy, field.ObjectQuery, proxyContext);
			break;
		case "CheckedOutDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckedOutDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.CheckedOutDate, proxyContext);
			break;
		case "CheckOutDescription":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckOutDescription", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, project.CheckOutDescription, proxyContext);
			break;
		case "CheckOutId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckOutId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, project.CheckOutId, proxyContext);
			break;
		case "CreatedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.CreatedDate, proxyContext);
			break;
		case "CriticalSlackLimit":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CriticalSlackLimit", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, project.CriticalSlackLimit, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "DefaultFinishTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultFinishTime", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.DefaultFinishTime, proxyContext);
			break;
		case "DefaultOvertimeRateUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultOvertimeRateUnits", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, project.DefaultOvertimeRateUnits, proxyContext);
			break;
		case "DefaultStandardRateUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultStandardRateUnits", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, project.DefaultStandardRateUnits, proxyContext);
			break;
		case "DefaultStartTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultStartTime", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.DefaultStartTime, proxyContext);
			break;
		case "Engagements":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Engagements", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.Engagements, field.ObjectQuery, proxyContext);
			break;
		case "EnterpriseProjectType":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnterpriseProjectType", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.EnterpriseProjectType, field.ObjectQuery, proxyContext);
			break;
		case "HasMppPendingImport":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasMppPendingImport", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.HasMppPendingImport, proxyContext);
			break;
		case "HonorConstraints":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HonorConstraints", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.HonorConstraints, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, project.Id, proxyContext);
			break;
		case "IsCheckedOut":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCheckedOut", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.IsCheckedOut, proxyContext);
			break;
		case "LastPublishedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastPublishedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.LastPublishedDate, proxyContext);
			break;
		case "LastSavedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastSavedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, project.LastSavedDate, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, project.ListId, proxyContext);
			break;
		case "MoveActualIfLater":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MoveActualIfLater", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.MoveActualIfLater, proxyContext);
			break;
		case "MoveActualToStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MoveActualToStatus", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.MoveActualToStatus, proxyContext);
			break;
		case "MoveRemainingIfEarlier":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MoveRemainingIfEarlier", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.MoveRemainingIfEarlier, proxyContext);
			break;
		case "MoveRemainingToStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MoveRemainingToStatus", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.MoveRemainingToStatus, proxyContext);
			break;
		case "MultipleCriticalPaths":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MultipleCriticalPaths", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.MultipleCriticalPaths, proxyContext);
			break;
		case "OptimizerDecision":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OptimizerDecision", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, project.OptimizerDecision, proxyContext);
			break;
		case "PercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, project.PercentComplete, proxyContext);
			break;
		case "UserPermissions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserPermissions", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.Permissions, field.ObjectQuery, proxyContext);
			break;
		case "Phase":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Phase", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.Phase, field.ObjectQuery, proxyContext);
			break;
		case "PlannerDecision":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PlannerDecision", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, project.PlannerDecision, proxyContext);
			break;
		case "ProjectSiteUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectSiteUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, project.ProjectSiteUrl, proxyContext);
			break;
		case "ProjectSummaryTask":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectSummaryTask", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.ProjectSummaryTask, field.ObjectQuery, proxyContext);
			break;
		case "ProjectType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, project.ProjectType, proxyContext);
			break;
		case "QueueJobs":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("QueueJobs", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.QueueJobs, field.ObjectQuery, proxyContext);
			break;
		case "SplitInProgress":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SplitInProgress", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.SplitInProgress, proxyContext);
			break;
		case "SpreadActualCostsToStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SpreadActualCostsToStatus", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.SpreadActualCostsToStatus, proxyContext);
			break;
		case "SpreadPercentCompleteToStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SpreadPercentCompleteToStatus", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, project.SpreadPercentCompleteToStatus, proxyContext);
			break;
		case "Stage":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Stage", proxyContext);
			flag = true;
			WriteQueryResult(writer, project.Stage, field.ObjectQuery, proxyContext);
			break;
		case "SummaryTaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SummaryTaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, project.SummaryTaskId, proxyContext);
			break;
		case "TaskListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, project.TaskListId, proxyContext);
			break;
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, project.WebId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is Project project)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ApprovedEnd", proxyContext);
			writer.WriteName("ApprovedEnd");
			proxyContext.BeginPerformanceMarker("ApprovedEnd");
			DataConverter.WriteDateTime(writer, project.ApprovedEnd, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedEnd");
			CheckBlockedGetProperty("ApprovedStart", proxyContext);
			writer.WriteName("ApprovedStart");
			proxyContext.BeginPerformanceMarker("ApprovedStart");
			DataConverter.WriteDateTime(writer, project.ApprovedStart, proxyContext);
			proxyContext.EndPerformanceMarker("ApprovedStart");
			CheckBlockedGetProperty("CalculateActualCosts", proxyContext);
			writer.WriteName("CalculateActualCosts");
			proxyContext.BeginPerformanceMarker("CalculateActualCosts");
			DataConverter.WriteBoolean(writer, project.CalculateActualCosts, proxyContext);
			proxyContext.EndPerformanceMarker("CalculateActualCosts");
			CheckBlockedGetProperty("CalculatesActualCosts", proxyContext);
			writer.WriteName("CalculatesActualCosts");
			proxyContext.BeginPerformanceMarker("CalculatesActualCosts");
			DataConverter.WriteBoolean(writer, project.CalculatesActualCosts, proxyContext);
			proxyContext.EndPerformanceMarker("CalculatesActualCosts");
			CheckBlockedGetProperty("CheckedOutDate", proxyContext);
			writer.WriteName("CheckedOutDate");
			proxyContext.BeginPerformanceMarker("CheckedOutDate");
			DataConverter.WriteDateTime(writer, project.CheckedOutDate, proxyContext);
			proxyContext.EndPerformanceMarker("CheckedOutDate");
			CheckBlockedGetProperty("CheckOutDescription", proxyContext);
			writer.WriteName("CheckOutDescription");
			proxyContext.BeginPerformanceMarker("CheckOutDescription");
			DataConverter.WriteString(writer, project.CheckOutDescription, proxyContext);
			proxyContext.EndPerformanceMarker("CheckOutDescription");
			CheckBlockedGetProperty("CheckOutId", proxyContext);
			writer.WriteName("CheckOutId");
			proxyContext.BeginPerformanceMarker("CheckOutId");
			DataConverter.WriteGuid(writer, project.CheckOutId, proxyContext);
			proxyContext.EndPerformanceMarker("CheckOutId");
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			writer.WriteName("CreatedDate");
			proxyContext.BeginPerformanceMarker("CreatedDate");
			DataConverter.WriteDateTime(writer, project.CreatedDate, proxyContext);
			proxyContext.EndPerformanceMarker("CreatedDate");
			CheckBlockedGetProperty("CriticalSlackLimit", proxyContext);
			writer.WriteName("CriticalSlackLimit");
			proxyContext.BeginPerformanceMarker("CriticalSlackLimit");
			DataConverter.WriteInt32(writer, project.CriticalSlackLimit, proxyContext);
			proxyContext.EndPerformanceMarker("CriticalSlackLimit");
			CheckBlockedGetProperty("DefaultFinishTime", proxyContext);
			writer.WriteName("DefaultFinishTime");
			proxyContext.BeginPerformanceMarker("DefaultFinishTime");
			DataConverter.WriteDateTime(writer, project.DefaultFinishTime, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultFinishTime");
			CheckBlockedGetProperty("DefaultOvertimeRateUnits", proxyContext);
			writer.WriteName("DefaultOvertimeRateUnits");
			proxyContext.BeginPerformanceMarker("DefaultOvertimeRateUnits");
			DataConverter.WriteEnum(writer, project.DefaultOvertimeRateUnits, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultOvertimeRateUnits");
			CheckBlockedGetProperty("DefaultStandardRateUnits", proxyContext);
			writer.WriteName("DefaultStandardRateUnits");
			proxyContext.BeginPerformanceMarker("DefaultStandardRateUnits");
			DataConverter.WriteEnum(writer, project.DefaultStandardRateUnits, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultStandardRateUnits");
			CheckBlockedGetProperty("DefaultStartTime", proxyContext);
			writer.WriteName("DefaultStartTime");
			proxyContext.BeginPerformanceMarker("DefaultStartTime");
			DataConverter.WriteDateTime(writer, project.DefaultStartTime, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultStartTime");
			CheckBlockedGetProperty("HonorConstraints", proxyContext);
			writer.WriteName("HonorConstraints");
			proxyContext.BeginPerformanceMarker("HonorConstraints");
			DataConverter.WriteBoolean(writer, project.HonorConstraints, proxyContext);
			proxyContext.EndPerformanceMarker("HonorConstraints");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, project.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsCheckedOut", proxyContext);
			writer.WriteName("IsCheckedOut");
			proxyContext.BeginPerformanceMarker("IsCheckedOut");
			DataConverter.WriteBoolean(writer, project.IsCheckedOut, proxyContext);
			proxyContext.EndPerformanceMarker("IsCheckedOut");
			CheckBlockedGetProperty("LastPublishedDate", proxyContext);
			writer.WriteName("LastPublishedDate");
			proxyContext.BeginPerformanceMarker("LastPublishedDate");
			DataConverter.WriteDateTime(writer, project.LastPublishedDate, proxyContext);
			proxyContext.EndPerformanceMarker("LastPublishedDate");
			CheckBlockedGetProperty("LastSavedDate", proxyContext);
			writer.WriteName("LastSavedDate");
			proxyContext.BeginPerformanceMarker("LastSavedDate");
			DataConverter.WriteDateTime(writer, project.LastSavedDate, proxyContext);
			proxyContext.EndPerformanceMarker("LastSavedDate");
			CheckBlockedGetProperty("MoveActualIfLater", proxyContext);
			writer.WriteName("MoveActualIfLater");
			proxyContext.BeginPerformanceMarker("MoveActualIfLater");
			DataConverter.WriteBoolean(writer, project.MoveActualIfLater, proxyContext);
			proxyContext.EndPerformanceMarker("MoveActualIfLater");
			CheckBlockedGetProperty("MoveActualToStatus", proxyContext);
			writer.WriteName("MoveActualToStatus");
			proxyContext.BeginPerformanceMarker("MoveActualToStatus");
			DataConverter.WriteBoolean(writer, project.MoveActualToStatus, proxyContext);
			proxyContext.EndPerformanceMarker("MoveActualToStatus");
			CheckBlockedGetProperty("MoveRemainingIfEarlier", proxyContext);
			writer.WriteName("MoveRemainingIfEarlier");
			proxyContext.BeginPerformanceMarker("MoveRemainingIfEarlier");
			DataConverter.WriteBoolean(writer, project.MoveRemainingIfEarlier, proxyContext);
			proxyContext.EndPerformanceMarker("MoveRemainingIfEarlier");
			CheckBlockedGetProperty("MoveRemainingToStatus", proxyContext);
			writer.WriteName("MoveRemainingToStatus");
			proxyContext.BeginPerformanceMarker("MoveRemainingToStatus");
			DataConverter.WriteBoolean(writer, project.MoveRemainingToStatus, proxyContext);
			proxyContext.EndPerformanceMarker("MoveRemainingToStatus");
			CheckBlockedGetProperty("MultipleCriticalPaths", proxyContext);
			writer.WriteName("MultipleCriticalPaths");
			proxyContext.BeginPerformanceMarker("MultipleCriticalPaths");
			DataConverter.WriteBoolean(writer, project.MultipleCriticalPaths, proxyContext);
			proxyContext.EndPerformanceMarker("MultipleCriticalPaths");
			CheckBlockedGetProperty("OptimizerDecision", proxyContext);
			writer.WriteName("OptimizerDecision");
			proxyContext.BeginPerformanceMarker("OptimizerDecision");
			DataConverter.WriteEnum(writer, project.OptimizerDecision, proxyContext);
			proxyContext.EndPerformanceMarker("OptimizerDecision");
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			writer.WriteName("PercentComplete");
			proxyContext.BeginPerformanceMarker("PercentComplete");
			DataConverter.WriteInt32(writer, project.PercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentComplete");
			CheckBlockedGetProperty("PlannerDecision", proxyContext);
			writer.WriteName("PlannerDecision");
			proxyContext.BeginPerformanceMarker("PlannerDecision");
			DataConverter.WriteEnum(writer, project.PlannerDecision, proxyContext);
			proxyContext.EndPerformanceMarker("PlannerDecision");
			CheckBlockedGetProperty("ProjectType", proxyContext);
			writer.WriteName("ProjectType");
			proxyContext.BeginPerformanceMarker("ProjectType");
			DataConverter.WriteEnum(writer, project.ProjectType, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectType");
			CheckBlockedGetProperty("SplitInProgress", proxyContext);
			writer.WriteName("SplitInProgress");
			proxyContext.BeginPerformanceMarker("SplitInProgress");
			DataConverter.WriteBoolean(writer, project.SplitInProgress, proxyContext);
			proxyContext.EndPerformanceMarker("SplitInProgress");
			CheckBlockedGetProperty("SpreadActualCostsToStatus", proxyContext);
			writer.WriteName("SpreadActualCostsToStatus");
			proxyContext.BeginPerformanceMarker("SpreadActualCostsToStatus");
			DataConverter.WriteBoolean(writer, project.SpreadActualCostsToStatus, proxyContext);
			proxyContext.EndPerformanceMarker("SpreadActualCostsToStatus");
			CheckBlockedGetProperty("SpreadPercentCompleteToStatus", proxyContext);
			writer.WriteName("SpreadPercentCompleteToStatus");
			proxyContext.BeginPerformanceMarker("SpreadPercentCompleteToStatus");
			DataConverter.WriteBoolean(writer, project.SpreadPercentCompleteToStatus, proxyContext);
			proxyContext.EndPerformanceMarker("SpreadPercentCompleteToStatus");
			CheckBlockedGetProperty("SummaryTaskId", proxyContext);
			writer.WriteName("SummaryTaskId");
			proxyContext.BeginPerformanceMarker("SummaryTaskId");
			DataConverter.WriteGuid(writer, project.SummaryTaskId, proxyContext);
			proxyContext.EndPerformanceMarker("SummaryTaskId");
		}
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	private static void SetCustomFieldValue_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = argument.ConvertTo<object>();
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void UpdateIdeaListItemStatus_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string status = argument.ConvertTo<string>();
		target.UpdateIdeaListItemStatus(status);
	}

	private static void UpdateProjectStageStatus_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Stage stage = argument.ConvertTo<Stage>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string statusInformation = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		UpdateProjectStageStatusFieldValue stageStatusValue = argument.ConvertTo<UpdateProjectStageStatusFieldValue>();
		argument = ServerStub.GetArgument(xmlargs, 3);
		bool append = argument.ConvertTo<bool>();
		target.UpdateProjectStageStatus(stage, statusInformation, stageStatusValue, append);
	}

	private static void EnterProjectStage_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Stage stage = argument.ConvertTo<Stage>();
		target.EnterProjectStage(stage);
	}

	private static void LeaveProjectStage_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.LeaveProjectStage();
	}

	private static ReadyToLeaveProjectStageValue ReadyToLeaveProjectStage_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.ReadyToLeaveProjectStage();
	}

	private static ResourcePlan GetResourcePlanByUrl_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string start = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string end = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string scale = argument.ConvertTo<string>();
		return target.GetResourcePlan(start, end, scale);
	}

	private static ResourcePlan GetResourcePlan_MethodProxy(Project target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime start = argument.ConvertTo<DateTime>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		DateTime end = argument.ConvertTo<DateTime>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		TimeScaleClass.TimeScale timeScale = argument.ConvertTo<TimeScaleClass.TimeScale>();
		return target.GetResourcePlan(start, end, timeScale);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Project target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetCustomFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetCustomFieldValue", proxyContext);
			SetCustomFieldValue_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateIdeaListItemStatus":
			isVoid = true;
			CheckBlockedMethod("UpdateIdeaListItemStatus", proxyContext);
			UpdateIdeaListItemStatus_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateProjectStageStatus":
			isVoid = true;
			CheckBlockedMethod("UpdateProjectStageStatus", proxyContext);
			UpdateProjectStageStatus_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "EnterProjectStage":
			isVoid = true;
			CheckBlockedMethod("EnterProjectStage", proxyContext);
			EnterProjectStage_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "LeaveProjectStage":
			isVoid = true;
			CheckBlockedMethod("LeaveProjectStage", proxyContext);
			LeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "ReadyToLeaveProjectStage":
			isVoid = false;
			CheckBlockedMethod("ReadyToLeaveProjectStage", proxyContext);
			return ReadyToLeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
		case "GetResourcePlanByUrl":
			isVoid = false;
			CheckBlockedMethod("GetResourcePlanByUrl", proxyContext);
			return GetResourcePlanByUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "GetResourcePlan":
			isVoid = false;
			CheckBlockedMethod("GetResourcePlan", proxyContext);
			return GetResourcePlan_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Project project))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ListId":
			CheckBlockedSetProperty("ListId", proxyContext);
			project.ListId = node.ConvertTo<Guid>();
			break;
		case "WebId":
			CheckBlockedSetProperty("WebId", proxyContext);
			project.WebId = node.ConvertTo<Guid>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		MethodInformation item = new MethodInformation
		{
			Name = "EnterProjectStage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "EnterProjectStage",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "stage",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stage),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetResourcePlan",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetResourcePlan",
			WildcardPath = false,
			ReturnType = typeof(ResourcePlan),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "start",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "end",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "timeScale",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TimeScaleClass.TimeScale),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetResourcePlanByUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "GetResourcePlan",
			WildcardPath = false,
			ReturnType = typeof(ResourcePlan),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "start",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "end",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "scale",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "LeaveProjectStage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LeaveProjectStage",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "ReadyToLeaveProjectStage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadyToLeaveProjectStage",
			WildcardPath = false,
			ReturnType = typeof(ReadyToLeaveProjectStageValue),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "SetCustomFieldValue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetCustomFieldValue",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(object),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateIdeaListItemStatus",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateIdeaListItemStatus",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "status",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateProjectStageStatus",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateProjectStageStatus",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "stage",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stage),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "statusInformation",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "stageStatusValue",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(UpdateProjectStageStatusFieldValue),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "append",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "ApprovedEnd",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ApprovedEnd",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ApprovedStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ApprovedStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CalculateActualCosts",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CalculateActualCosts",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CalculatesActualCosts",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CalculatesActualCosts",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckedOutBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CheckedOutBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckedOutDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "CheckedOutDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckOutDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CheckOutDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckOutId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "CheckOutId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CreatedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "CreatedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CriticalSlackLimit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "CriticalSlackLimit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomFields",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomFieldCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultFinishTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "DefaultFinishTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultOvertimeRateUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Resource.OvertimeRateFormat),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Resource.OvertimeRateFormat)0,
			OriginalName = "DefaultOvertimeRateUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultStandardRateUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Resource.StandardRateFormat),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Resource.StandardRateFormat)0,
			OriginalName = "DefaultStandardRateUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultStartTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "DefaultStartTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Engagements",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectEngagementCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Engagements",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnterpriseProjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseProjectType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EnterpriseProjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasMppPendingImport",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasMppPendingImport",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HonorConstraints",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HonorConstraints",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCheckedOut",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCheckedOut",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastPublishedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastPublishedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastSavedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastSavedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "ListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MoveActualIfLater",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MoveActualIfLater",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MoveActualToStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MoveActualToStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MoveRemainingIfEarlier",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MoveRemainingIfEarlier",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MoveRemainingToStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MoveRemainingToStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MultipleCriticalPaths",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MultipleCriticalPaths",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OptimizerDecision",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CommittedDecisionResult),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CommittedDecisionResult.NotSpecified,
			OriginalName = "OptimizerDecision",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PercentComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PercentComplete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UserPermissions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(UserPermissionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Permissions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Phase",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Phase),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Phase",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PlannerDecision",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CommittedDecisionResult),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CommittedDecisionResult.NotSpecified,
			OriginalName = "PlannerDecision",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectSiteUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectSiteUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectSummaryTask",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectSummaryTask),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectSummaryTask",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.Project.ProjectType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue,
			OriginalName = "ProjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "QueueJobs",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(QueueJobCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "QueueJobs",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SplitInProgress",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SplitInProgress",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SpreadActualCostsToStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SpreadActualCostsToStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SpreadPercentCompleteToStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SpreadPercentCompleteToStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Stage",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Stage),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Stage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SummaryTaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SummaryTaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TaskListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
