using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(WorkflowActivities), TargetTypeId = "{7601f2aa-a0f0-43d5-b109-5e228abc0809}")]
internal class WorkflowActivitiesServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{7601f2aa-a0f0-43d5-b109-5e228abc0809}");

	protected override Type TargetType => typeof(WorkflowActivities);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.WorkflowActivities";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static Guid CreateProjectFromListItem_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid webId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid listId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		int itemId = DataConverter.ToInt32(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 3);
		Guid eptId = DataConverter.ToGuid(argument, proxyContext);
		return target.CreateProjectFromListItem(webId, listId, itemId, eptId);
	}

	private static void UpdateIdeaListItemStatus_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string status = DataConverter.ToString(argument, proxyContext);
		target.UpdateIdeaListItemStatus(projectId, status);
	}

	private static double ReadCurrencyProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadCurrencyProperty(projectId, propertyId);
	}

	private static DateTime ReadDateTimeProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadDateTimeProperty(projectId, propertyId);
	}

	private static int ReadIntegerProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadIntegerProperty(projectId, propertyId);
	}

	private static bool ReadBooleanProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadBooleanProperty(projectId, propertyId);
	}

	private static double ReadNumberProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadNumberProperty(projectId, propertyId);
	}

	private static string ReadTextProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadTextProperty(projectId, propertyId);
	}

	private static Guid ReadGuidProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadGuidProperty(projectId, propertyId);
	}

	private static string ReadProjectProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		return target.ReadProjectProperty(projectId, propertyId);
	}

	private static void UpdateCurrencyProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		double value = DataConverter.ToDouble(argument, proxyContext);
		target.UpdateCurrencyProperty(projectId, propertyId, value);
	}

	private static void UpdateDateTimeProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		DateTime value = DataConverter.ToDateTime(argument, proxyContext);
		target.UpdateDateTimeProperty(projectId, propertyId, value);
	}

	private static void UpdateIntegerProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		int value = DataConverter.ToInt32(argument, proxyContext);
		target.UpdateIntegerProperty(projectId, propertyId, value);
	}

	private static void UpdateBooleanProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool value = DataConverter.ToBoolean(argument, proxyContext);
		target.UpdateBooleanProperty(projectId, propertyId, value);
	}

	private static void UpdateNumberProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		double value = DataConverter.ToDouble(argument, proxyContext);
		target.UpdateNumberProperty(projectId, propertyId, value);
	}

	private static void UpdateTextProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string value = DataConverter.ToString(argument, proxyContext);
		target.UpdateTextProperty(projectId, propertyId, value);
	}

	private static void UpdateGuidProperty_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		Guid value = DataConverter.ToGuid(argument, proxyContext);
		target.UpdateGuidProperty(projectId, propertyId, value);
	}

	private static void UpdateProjectStageStatus_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid stageId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string statusInformation = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 3);
		UpdateProjectStageStatusFieldValue stageStatusValue = DataConverter.ToEnum<UpdateProjectStageStatusFieldValue>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 4);
		bool append = DataConverter.ToBoolean(argument, proxyContext);
		target.UpdateProjectStageStatus(projectId, stageId, statusInformation, stageStatusValue, append);
	}

	private static void EnterProjectStage_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid stageId = DataConverter.ToGuid(argument, proxyContext);
		target.EnterProjectStage(projectId, stageId);
	}

	private static ReadyToLeaveProjectStageValue ReadyToLeaveProjectStage_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		return target.ReadyToLeaveProjectStage(projectId);
	}

	private static void LeaveProjectStage_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		target.LeaveProjectStage(projectId);
	}

	private static void PublishWithJobId_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid jobId = DataConverter.ToGuid(argument, proxyContext);
		target.PublishWithJobId(projectId, jobId);
	}

	private static void CheckInWithJobId_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid jobId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool force = DataConverter.ToBoolean(argument, proxyContext);
		target.CheckInWithJobId(projId, jobId, force);
	}

	private static void PublishSummaryWithJobId_MethodProxy(WorkflowActivities target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projId = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid jobId = DataConverter.ToGuid(argument, proxyContext);
		target.PublishSummaryWithJobId(projId, jobId);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is WorkflowActivities target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "CreateProjectFromListItem":
			isVoid = false;
			CheckBlockedMethod("CreateProjectFromListItem", proxyContext);
			return CreateProjectFromListItem_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateIdeaListItemStatus":
			isVoid = true;
			CheckBlockedMethod("UpdateIdeaListItemStatus", proxyContext);
			UpdateIdeaListItemStatus_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "ReadCurrencyProperty":
			isVoid = false;
			CheckBlockedMethod("ReadCurrencyProperty", proxyContext);
			return ReadCurrencyProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadDateTimeProperty":
			isVoid = false;
			CheckBlockedMethod("ReadDateTimeProperty", proxyContext);
			return ReadDateTimeProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadIntegerProperty":
			isVoid = false;
			CheckBlockedMethod("ReadIntegerProperty", proxyContext);
			return ReadIntegerProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadBooleanProperty":
			isVoid = false;
			CheckBlockedMethod("ReadBooleanProperty", proxyContext);
			return ReadBooleanProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadNumberProperty":
			isVoid = false;
			CheckBlockedMethod("ReadNumberProperty", proxyContext);
			return ReadNumberProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadTextProperty":
			isVoid = false;
			CheckBlockedMethod("ReadTextProperty", proxyContext);
			return ReadTextProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadGuidProperty":
			isVoid = false;
			CheckBlockedMethod("ReadGuidProperty", proxyContext);
			return ReadGuidProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadProjectProperty":
			isVoid = false;
			CheckBlockedMethod("ReadProjectProperty", proxyContext);
			return ReadProjectProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateCurrencyProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateCurrencyProperty", proxyContext);
			UpdateCurrencyProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateDateTimeProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateDateTimeProperty", proxyContext);
			UpdateDateTimeProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateIntegerProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateIntegerProperty", proxyContext);
			UpdateIntegerProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateBooleanProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateBooleanProperty", proxyContext);
			UpdateBooleanProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateNumberProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateNumberProperty", proxyContext);
			UpdateNumberProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateTextProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateTextProperty", proxyContext);
			UpdateTextProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateGuidProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateGuidProperty", proxyContext);
			UpdateGuidProperty_MethodProxy(target2, xmlargs, proxyContext);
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
		case "ReadyToLeaveProjectStage":
			isVoid = false;
			CheckBlockedMethod("ReadyToLeaveProjectStage", proxyContext);
			return ReadyToLeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
		case "LeaveProjectStage":
			isVoid = true;
			CheckBlockedMethod("LeaveProjectStage", proxyContext);
			LeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "PublishWithJobId":
			isVoid = true;
			CheckBlockedMethod("PublishWithJobId", proxyContext);
			PublishWithJobId_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "CheckInWithJobId":
			isVoid = true;
			CheckBlockedMethod("CheckInWithJobId", proxyContext);
			CheckInWithJobId_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "PublishSummaryWithJobId":
			isVoid = true;
			CheckBlockedMethod("PublishSummaryWithJobId", proxyContext);
			PublishSummaryWithJobId_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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

	private static Guid CreateProjectFromListItem_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid webId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid listId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		int itemId = argument.ConvertTo<int>();
		argument = ServerStub.GetArgument(xmlargs, 3);
		Guid eptId = argument.ConvertTo<Guid>();
		return target.CreateProjectFromListItem(webId, listId, itemId, eptId);
	}

	private static void UpdateIdeaListItemStatus_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string status = argument.ConvertTo<string>();
		target.UpdateIdeaListItemStatus(projectId, status);
	}

	private static double ReadCurrencyProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadCurrencyProperty(projectId, propertyId);
	}

	private static DateTime ReadDateTimeProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadDateTimeProperty(projectId, propertyId);
	}

	private static int ReadIntegerProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadIntegerProperty(projectId, propertyId);
	}

	private static bool ReadBooleanProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadBooleanProperty(projectId, propertyId);
	}

	private static double ReadNumberProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadNumberProperty(projectId, propertyId);
	}

	private static string ReadTextProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadTextProperty(projectId, propertyId);
	}

	private static Guid ReadGuidProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadGuidProperty(projectId, propertyId);
	}

	private static string ReadProjectProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		return target.ReadProjectProperty(projectId, propertyId);
	}

	private static void UpdateCurrencyProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		double value = argument.ConvertTo<double>();
		target.UpdateCurrencyProperty(projectId, propertyId, value);
	}

	private static void UpdateDateTimeProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		DateTime value = argument.ConvertTo<DateTime>();
		target.UpdateDateTimeProperty(projectId, propertyId, value);
	}

	private static void UpdateIntegerProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		int value = argument.ConvertTo<int>();
		target.UpdateIntegerProperty(projectId, propertyId, value);
	}

	private static void UpdateBooleanProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool value = argument.ConvertTo<bool>();
		target.UpdateBooleanProperty(projectId, propertyId, value);
	}

	private static void UpdateNumberProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		double value = argument.ConvertTo<double>();
		target.UpdateNumberProperty(projectId, propertyId, value);
	}

	private static void UpdateTextProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string value = argument.ConvertTo<string>();
		target.UpdateTextProperty(projectId, propertyId, value);
	}

	private static void UpdateGuidProperty_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string propertyId = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		Guid value = argument.ConvertTo<Guid>();
		target.UpdateGuidProperty(projectId, propertyId, value);
	}

	private static void UpdateProjectStageStatus_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid stageId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string statusInformation = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 3);
		UpdateProjectStageStatusFieldValue stageStatusValue = argument.ConvertTo<UpdateProjectStageStatusFieldValue>();
		argument = ServerStub.GetArgument(xmlargs, 4);
		bool append = argument.ConvertTo<bool>();
		target.UpdateProjectStageStatus(projectId, stageId, statusInformation, stageStatusValue, append);
	}

	private static void EnterProjectStage_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid stageId = argument.ConvertTo<Guid>();
		target.EnterProjectStage(projectId, stageId);
	}

	private static ReadyToLeaveProjectStageValue ReadyToLeaveProjectStage_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		return target.ReadyToLeaveProjectStage(projectId);
	}

	private static void LeaveProjectStage_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		target.LeaveProjectStage(projectId);
	}

	private static void PublishWithJobId_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projectId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid jobId = argument.ConvertTo<Guid>();
		target.PublishWithJobId(projectId, jobId);
	}

	private static void CheckInWithJobId_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid jobId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool force = argument.ConvertTo<bool>();
		target.CheckInWithJobId(projId, jobId, force);
	}

	private static void PublishSummaryWithJobId_MethodProxy(WorkflowActivities target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid projId = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid jobId = argument.ConvertTo<Guid>();
		target.PublishSummaryWithJobId(projId, jobId);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is WorkflowActivities target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "CreateProjectFromListItem":
			isVoid = false;
			CheckBlockedMethod("CreateProjectFromListItem", proxyContext);
			return CreateProjectFromListItem_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateIdeaListItemStatus":
			isVoid = true;
			CheckBlockedMethod("UpdateIdeaListItemStatus", proxyContext);
			UpdateIdeaListItemStatus_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "ReadCurrencyProperty":
			isVoid = false;
			CheckBlockedMethod("ReadCurrencyProperty", proxyContext);
			return ReadCurrencyProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadDateTimeProperty":
			isVoid = false;
			CheckBlockedMethod("ReadDateTimeProperty", proxyContext);
			return ReadDateTimeProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadIntegerProperty":
			isVoid = false;
			CheckBlockedMethod("ReadIntegerProperty", proxyContext);
			return ReadIntegerProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadBooleanProperty":
			isVoid = false;
			CheckBlockedMethod("ReadBooleanProperty", proxyContext);
			return ReadBooleanProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadNumberProperty":
			isVoid = false;
			CheckBlockedMethod("ReadNumberProperty", proxyContext);
			return ReadNumberProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadTextProperty":
			isVoid = false;
			CheckBlockedMethod("ReadTextProperty", proxyContext);
			return ReadTextProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadGuidProperty":
			isVoid = false;
			CheckBlockedMethod("ReadGuidProperty", proxyContext);
			return ReadGuidProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "ReadProjectProperty":
			isVoid = false;
			CheckBlockedMethod("ReadProjectProperty", proxyContext);
			return ReadProjectProperty_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateCurrencyProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateCurrencyProperty", proxyContext);
			UpdateCurrencyProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateDateTimeProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateDateTimeProperty", proxyContext);
			UpdateDateTimeProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateIntegerProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateIntegerProperty", proxyContext);
			UpdateIntegerProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateBooleanProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateBooleanProperty", proxyContext);
			UpdateBooleanProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateNumberProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateNumberProperty", proxyContext);
			UpdateNumberProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateTextProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateTextProperty", proxyContext);
			UpdateTextProperty_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateGuidProperty":
			isVoid = true;
			CheckBlockedMethod("UpdateGuidProperty", proxyContext);
			UpdateGuidProperty_MethodProxy(target2, xmlargs, proxyContext);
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
		case "ReadyToLeaveProjectStage":
			isVoid = false;
			CheckBlockedMethod("ReadyToLeaveProjectStage", proxyContext);
			return ReadyToLeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
		case "LeaveProjectStage":
			isVoid = true;
			CheckBlockedMethod("LeaveProjectStage", proxyContext);
			LeaveProjectStage_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "PublishWithJobId":
			isVoid = true;
			CheckBlockedMethod("PublishWithJobId", proxyContext);
			PublishWithJobId_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "CheckInWithJobId":
			isVoid = true;
			CheckBlockedMethod("CheckInWithJobId", proxyContext);
			CheckInWithJobId_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "PublishSummaryWithJobId":
			isVoid = true;
			CheckBlockedMethod("PublishSummaryWithJobId", proxyContext);
			PublishSummaryWithJobId_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "CheckInWithJobId",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CheckInWithJobId",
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
			Name = "projId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "jobId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "force",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateProjectFromListItem",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateProjectFromListItem",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "eptId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "stageId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "PublishSummaryWithJobId",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "PublishSummaryWithJobId",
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
			Name = "projId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "jobId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "PublishWithJobId",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "PublishWithJobId",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "jobId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadBooleanProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadBooleanProperty",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadCurrencyProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadCurrencyProperty",
			WildcardPath = false,
			ReturnType = typeof(double),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadDateTimeProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadDateTimeProperty",
			WildcardPath = false,
			ReturnType = typeof(DateTime),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadGuidProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadGuidProperty",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadIntegerProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadIntegerProperty",
			WildcardPath = false,
			ReturnType = typeof(int),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadNumberProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadNumberProperty",
			WildcardPath = false,
			ReturnType = typeof(double),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadProjectProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadProjectProperty",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadTextProperty",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReadTextProperty",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ReadyToLeaveProjectStage",
			IsStatic = false,
			OperationType = OperationType.Read,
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateBooleanProperty",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateBooleanProperty",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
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
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateCurrencyProperty",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateCurrencyProperty",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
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
			ParameterType = typeof(double),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateDateTimeProperty",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateDateTimeProperty",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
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
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateGuidProperty",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateGuidProperty",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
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
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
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
			Name = "UpdateIntegerProperty",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateIntegerProperty",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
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
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateNumberProperty",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateNumberProperty",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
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
			ParameterType = typeof(double),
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "stageId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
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
		item = new MethodInformation
		{
			Name = "UpdateTextProperty",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateTextProperty",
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
			Name = "projectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propertyId",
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
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
