using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PublishedProject), TargetTypeId = "{94083bd1-9d58-40b3-becf-c4703547d63c}")]
internal class PublishedProjectServerStub : ProjectServerStub
{
	private static string[] s_valueProperties = new string[35]
	{
		"CurrencyCode", "CurrencyDigits", "CurrencyPosition", "CurrencySymbol", "CurrentDate", "DaysPerMonth", "DefaultEffortDriven", "DefaultEstimatedDuration", "DefaultFixedCostAccrual", "DefaultOvertimeRate",
		"DefaultStandardRate", "DefaultTaskType", "DefaultWorkFormat", "Description", "EnterpriseProjectTypeId", "FinishDate", "FiscalYearStartMonth", "IsEnterpriseProject", "MinutesPerDay", "MinutesPerWeek",
		"Name", "NewTasksAreManual", "NumberFiscalYearFromStart", "OwnerId", "ProjectIdentifier", "ProtectedActualsSynch", "ScheduledFromStart", "ShowEstimatedDurations", "StartDate", "StatusDate",
		"TrackingMode", "UtilizationDate", "UtilizationType", "WeekStartDay", "WinprojVersion"
	};

	private static string[] s_refProperties = new string[10] { "Assignments", "Calendar", "Draft", "EntityLinks", "IncludeCustomFields", "Owner", "ProjectResources", "ProjectWorkflowInstance", "TaskLinks", "Tasks" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[3] { "EnterpriseProjectTypeId", "IsEnterpriseProject", "OwnerId" };

	private static Guid s_targetTypeId = new Guid("{94083bd1-9d58-40b3-becf-c4703547d63c}");

	private static string[] s_checkVersionMethodNames = new string[4] { "CheckOut", "SubmitToWorkflow", "UpdateVisibilityCustomFields", "CreateProjectSite" };

	protected override Type TargetType => typeof(PublishedProject);

	protected override Type TargetBaseType => typeof(Project);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.PublishedProject";

	protected override bool HasExpandoFields => true;

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static DraftProject CheckOut_MethodProxy(PublishedProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.CheckOut();
	}

	private static void SubmitToWorkflow_MethodProxy(PublishedProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.SubmitToWorkflow();
	}

	private static QueueJob DeleteObject_MethodProxy(PublishedProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteObject();
	}

	private static QueueJob UpdateVisibilityCustomFields_MethodProxy(PublishedProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.UpdateVisibilityCustomFields();
	}

	private static void CreateProjectSite_MethodProxy(PublishedProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string siteName = DataConverter.ToString(argument, proxyContext);
		target.CreateProjectSite(siteName);
	}

	private static object GetFieldValue_MethodProxy(PublishedProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		return target.GetCustomFieldValue(fieldName);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PublishedProject target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "CheckOut":
			isVoid = false;
			CheckBlockedMethod("CheckOut", proxyContext);
			return CheckOut_MethodProxy(target2, xmlargs, proxyContext);
		case "SubmitToWorkflow":
			isVoid = true;
			CheckBlockedMethod("SubmitToWorkflow", proxyContext);
			SubmitToWorkflow_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = false;
			CheckBlockedMethod("DeleteObject", proxyContext);
			return DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateVisibilityCustomFields":
			isVoid = false;
			CheckBlockedMethod("UpdateVisibilityCustomFields", proxyContext);
			return UpdateVisibilityCustomFields_MethodProxy(target2, xmlargs, proxyContext);
		case "CreateProjectSite":
			isVoid = true;
			CheckBlockedMethod("CreateProjectSite", proxyContext);
			CreateProjectSite_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PublishedProject publishedProject))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return publishedProject.Assignments;
		case "Calendar":
			CheckBlockedGetProperty("Calendar", proxyContext);
			return publishedProject.Calendar;
		case "CurrencyCode":
			CheckBlockedGetProperty("CurrencyCode", proxyContext);
			return publishedProject.CurrencyCode;
		case "CurrencyDigits":
			CheckBlockedGetProperty("CurrencyDigits", proxyContext);
			return publishedProject.CurrencyDigits;
		case "CurrencyPosition":
			CheckBlockedGetProperty("CurrencyPosition", proxyContext);
			return publishedProject.CurrencyPosition;
		case "CurrencySymbol":
			CheckBlockedGetProperty("CurrencySymbol", proxyContext);
			return publishedProject.CurrencySymbol;
		case "CurrentDate":
			CheckBlockedGetProperty("CurrentDate", proxyContext);
			return publishedProject.CurrentDate;
		case "DaysPerMonth":
			CheckBlockedGetProperty("DaysPerMonth", proxyContext);
			return publishedProject.DaysPerMonth;
		case "DefaultEffortDriven":
			CheckBlockedGetProperty("DefaultEffortDriven", proxyContext);
			return publishedProject.DefaultEffortDriven;
		case "DefaultEstimatedDuration":
			CheckBlockedGetProperty("DefaultEstimatedDuration", proxyContext);
			return publishedProject.DefaultEstimatedDuration;
		case "DefaultFixedCostAccrual":
			CheckBlockedGetProperty("DefaultFixedCostAccrual", proxyContext);
			return publishedProject.DefaultFixedCostAccrual;
		case "DefaultOvertimeRate":
			CheckBlockedGetProperty("DefaultOvertimeRate", proxyContext);
			return publishedProject.DefaultOvertimeRate;
		case "DefaultStandardRate":
			CheckBlockedGetProperty("DefaultStandardRate", proxyContext);
			return publishedProject.DefaultStandardRate;
		case "DefaultTaskType":
			CheckBlockedGetProperty("DefaultTaskType", proxyContext);
			return publishedProject.DefaultTaskType;
		case "DefaultWorkFormat":
			CheckBlockedGetProperty("DefaultWorkFormat", proxyContext);
			return publishedProject.DefaultWorkFormat;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return publishedProject.Description;
		case "Draft":
			CheckBlockedGetProperty("Draft", proxyContext);
			return publishedProject.Draft;
		case "EnterpriseProjectTypeId":
			CheckBlockedGetProperty("EnterpriseProjectTypeId", proxyContext);
			return publishedProject.EnterpriseProjectTypeId;
		case "EntityLinks":
			CheckBlockedGetProperty("EntityLinks", proxyContext);
			return publishedProject.EntityLinks;
		case "FinishDate":
			CheckBlockedGetProperty("FinishDate", proxyContext);
			return publishedProject.FinishDate;
		case "FiscalYearStartMonth":
			CheckBlockedGetProperty("FiscalYearStartMonth", proxyContext);
			return publishedProject.FiscalYearStartMonth;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return publishedProject.Id;
		case "IncludeCustomFields":
			CheckBlockedGetProperty("IncludeCustomFields", proxyContext);
			return publishedProject.IncludeCustomFields;
		case "IsCheckedOut":
			CheckBlockedGetProperty("IsCheckedOut", proxyContext);
			return publishedProject.IsCheckedOut;
		case "IsEnterpriseProject":
			CheckBlockedGetProperty("IsEnterpriseProject", proxyContext);
			return publishedProject.IsEnterpriseProject;
		case "MinutesPerDay":
			CheckBlockedGetProperty("MinutesPerDay", proxyContext);
			return publishedProject.MinutesPerDay;
		case "MinutesPerWeek":
			CheckBlockedGetProperty("MinutesPerWeek", proxyContext);
			return publishedProject.MinutesPerWeek;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return publishedProject.Name;
		case "NewTasksAreManual":
			CheckBlockedGetProperty("NewTasksAreManual", proxyContext);
			return publishedProject.NewTasksAreManual;
		case "NumberFiscalYearFromStart":
			CheckBlockedGetProperty("NumberFiscalYearFromStart", proxyContext);
			return publishedProject.NumberFiscalYearFromStart;
		case "Owner":
			CheckBlockedGetProperty("Owner", proxyContext);
			return publishedProject.Owner;
		case "OwnerId":
			CheckBlockedGetProperty("OwnerId", proxyContext);
			return publishedProject.OwnerId;
		case "ProjectIdentifier":
			CheckBlockedGetProperty("ProjectIdentifier", proxyContext);
			return publishedProject.ProjectIdentifier;
		case "ProjectResources":
			CheckBlockedGetProperty("ProjectResources", proxyContext);
			return publishedProject.ProjectResources;
		case "ProjectSiteUrl":
			CheckBlockedGetProperty("ProjectSiteUrl", proxyContext);
			return publishedProject.ProjectSiteUrl;
		case "ProjectWorkflowInstance":
			CheckBlockedGetProperty("ProjectWorkflowInstance", proxyContext);
			return publishedProject.ProjectWorkflowInstance;
		case "ProtectedActualsSynch":
			CheckBlockedGetProperty("ProtectedActualsSynch", proxyContext);
			return publishedProject.ProtectedActualsSynch;
		case "ScheduledFromStart":
			CheckBlockedGetProperty("ScheduledFromStart", proxyContext);
			return publishedProject.ScheduledFromStart;
		case "ShowEstimatedDurations":
			CheckBlockedGetProperty("ShowEstimatedDurations", proxyContext);
			return publishedProject.ShowEstimatedDurations;
		case "StartDate":
			CheckBlockedGetProperty("StartDate", proxyContext);
			return publishedProject.StartDate;
		case "StatusDate":
			CheckBlockedGetProperty("StatusDate", proxyContext);
			return publishedProject.StatusDate;
		case "TaskLinks":
			CheckBlockedGetProperty("TaskLinks", proxyContext);
			return publishedProject.TaskLinks;
		case "Tasks":
			CheckBlockedGetProperty("Tasks", proxyContext);
			return publishedProject.Tasks;
		case "TrackingMode":
			CheckBlockedGetProperty("TrackingMode", proxyContext);
			return publishedProject.TrackingMode;
		case "UtilizationDate":
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			return publishedProject.UtilizationDate;
		case "UtilizationType":
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			return publishedProject.UtilizationType;
		case "WeekStartDay":
			CheckBlockedGetProperty("WeekStartDay", proxyContext);
			return publishedProject.WeekStartDay;
		case "WinprojVersion":
			CheckBlockedGetProperty("WinprojVersion", proxyContext);
			return publishedProject.WinprojVersion;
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
		if (!(target is PublishedProject publishedProject))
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
		case "IsEnterpriseProject":
			CheckBlockedSetProperty("IsEnterpriseProject", proxyContext);
			publishedProject.IsEnterpriseProject = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			publishedProject.Owner = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "OwnerId":
			CheckBlockedSetProperty("OwnerId", proxyContext);
			publishedProject.OwnerId = DataConverter.ToString(node, proxyContext);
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
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!(target is PublishedProject publishedProject))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Assignments":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Assignments", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "Calendar":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Calendar", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.Calendar, field.ObjectQuery, proxyContext);
			break;
		case "CurrencyCode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyCode", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProject.CurrencyCode, proxyContext);
			break;
		case "CurrencyDigits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyDigits", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedProject.CurrencyDigits, proxyContext);
			break;
		case "CurrencyPosition":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyPosition", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProject.CurrencyPosition, proxyContext);
			break;
		case "CurrencySymbol":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencySymbol", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProject.CurrencySymbol, proxyContext);
			break;
		case "CurrentDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedProject.CurrentDate, proxyContext);
			break;
		case "DaysPerMonth":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DaysPerMonth", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, publishedProject.DaysPerMonth, proxyContext);
			break;
		case "DefaultEffortDriven":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultEffortDriven", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.DefaultEffortDriven, proxyContext);
			break;
		case "DefaultEstimatedDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultEstimatedDuration", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.DefaultEstimatedDuration, proxyContext);
			break;
		case "DefaultFixedCostAccrual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultFixedCostAccrual", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProject.DefaultFixedCostAccrual, proxyContext);
			break;
		case "DefaultOvertimeRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultOvertimeRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedProject.DefaultOvertimeRate, proxyContext);
			break;
		case "DefaultStandardRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultStandardRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedProject.DefaultStandardRate, proxyContext);
			break;
		case "DefaultTaskType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultTaskType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<TaskType>(writer, publishedProject.DefaultTaskType, proxyContext);
			break;
		case "DefaultWorkFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultWorkFormat", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProject.DefaultWorkFormat, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProject.Description, proxyContext);
			break;
		case "Draft":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Draft", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.Draft, field.ObjectQuery, proxyContext);
			break;
		case "EnterpriseProjectTypeId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnterpriseProjectTypeId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, publishedProject.EnterpriseProjectTypeId, proxyContext);
			break;
		case "EntityLinks":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntityLinks", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.EntityLinks, field.ObjectQuery, proxyContext);
			break;
		case "FinishDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedProject.FinishDate, proxyContext);
			break;
		case "FiscalYearStartMonth":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FiscalYearStartMonth", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, publishedProject.FiscalYearStartMonth, proxyContext);
			break;
		case "IncludeCustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IncludeCustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.IncludeCustomFields, field.ObjectQuery, proxyContext);
			break;
		case "IsEnterpriseProject":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsEnterpriseProject", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.IsEnterpriseProject, proxyContext);
			break;
		case "MinutesPerDay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MinutesPerDay", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedProject.MinutesPerDay, proxyContext);
			break;
		case "MinutesPerWeek":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MinutesPerWeek", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedProject.MinutesPerWeek, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProject.Name, proxyContext);
			break;
		case "NewTasksAreManual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NewTasksAreManual", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.NewTasksAreManual, proxyContext);
			break;
		case "NumberFiscalYearFromStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NumberFiscalYearFromStart", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.NumberFiscalYearFromStart, proxyContext);
			break;
		case "Owner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Owner", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.Owner, field.ObjectQuery, proxyContext);
			break;
		case "OwnerId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OwnerId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProject.OwnerId, proxyContext);
			break;
		case "ProjectIdentifier":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectIdentifier", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProject.ProjectIdentifier, proxyContext);
			break;
		case "ProjectResources":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectResources", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.ProjectResources, field.ObjectQuery, proxyContext);
			break;
		case "ProjectWorkflowInstance":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectWorkflowInstance", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.ProjectWorkflowInstance, field.ObjectQuery, proxyContext);
			break;
		case "ProtectedActualsSynch":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProtectedActualsSynch", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.ProtectedActualsSynch, proxyContext);
			break;
		case "ScheduledFromStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduledFromStart", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.ScheduledFromStart, proxyContext);
			break;
		case "ShowEstimatedDurations":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowEstimatedDurations", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProject.ShowEstimatedDurations, proxyContext);
			break;
		case "StartDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedProject.StartDate, proxyContext);
			break;
		case "StatusDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedProject.StatusDate, proxyContext);
			break;
		case "TaskLinks":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskLinks", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.TaskLinks, field.ObjectQuery, proxyContext);
			break;
		case "Tasks":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Tasks", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProject.Tasks, field.ObjectQuery, proxyContext);
			break;
		case "TrackingMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TrackingMode", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProject.TrackingMode, proxyContext);
			break;
		case "UtilizationDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedProject.UtilizationDate, proxyContext);
			break;
		case "UtilizationType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProject.UtilizationType, proxyContext);
			break;
		case "WeekStartDay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WeekStartDay", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, publishedProject.WeekStartDay, proxyContext);
			break;
		case "WinprojVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WinprojVersion", proxyContext);
			flag = true;
			DataConverter.WriteDecimal(writer, publishedProject.WinprojVersion, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		if (target is PublishedProject publishedProject)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CurrencyCode", proxyContext);
			writer.WriteName("CurrencyCode");
			proxyContext.BeginPerformanceMarker("CurrencyCode");
			DataConverter.WriteString(writer, publishedProject.CurrencyCode, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyCode");
			CheckBlockedGetProperty("CurrencyDigits", proxyContext);
			writer.WriteName("CurrencyDigits");
			proxyContext.BeginPerformanceMarker("CurrencyDigits");
			DataConverter.WriteInt32(writer, publishedProject.CurrencyDigits, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyDigits");
			CheckBlockedGetProperty("CurrencyPosition", proxyContext);
			writer.WriteName("CurrencyPosition");
			proxyContext.BeginPerformanceMarker("CurrencyPosition");
			DataConverter.WriteEnum(writer, publishedProject.CurrencyPosition, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyPosition");
			CheckBlockedGetProperty("CurrencySymbol", proxyContext);
			writer.WriteName("CurrencySymbol");
			proxyContext.BeginPerformanceMarker("CurrencySymbol");
			DataConverter.WriteString(writer, publishedProject.CurrencySymbol, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencySymbol");
			CheckBlockedGetProperty("CurrentDate", proxyContext);
			writer.WriteName("CurrentDate");
			proxyContext.BeginPerformanceMarker("CurrentDate");
			DataConverter.WriteDateTime(writer, publishedProject.CurrentDate, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentDate");
			CheckBlockedGetProperty("DaysPerMonth", proxyContext);
			writer.WriteName("DaysPerMonth");
			proxyContext.BeginPerformanceMarker("DaysPerMonth");
			DataConverter.WriteInt16(writer, publishedProject.DaysPerMonth, proxyContext);
			proxyContext.EndPerformanceMarker("DaysPerMonth");
			CheckBlockedGetProperty("DefaultEffortDriven", proxyContext);
			writer.WriteName("DefaultEffortDriven");
			proxyContext.BeginPerformanceMarker("DefaultEffortDriven");
			DataConverter.WriteBoolean(writer, publishedProject.DefaultEffortDriven, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultEffortDriven");
			CheckBlockedGetProperty("DefaultEstimatedDuration", proxyContext);
			writer.WriteName("DefaultEstimatedDuration");
			proxyContext.BeginPerformanceMarker("DefaultEstimatedDuration");
			DataConverter.WriteBoolean(writer, publishedProject.DefaultEstimatedDuration, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultEstimatedDuration");
			CheckBlockedGetProperty("DefaultFixedCostAccrual", proxyContext);
			writer.WriteName("DefaultFixedCostAccrual");
			proxyContext.BeginPerformanceMarker("DefaultFixedCostAccrual");
			DataConverter.WriteEnum(writer, publishedProject.DefaultFixedCostAccrual, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultFixedCostAccrual");
			CheckBlockedGetProperty("DefaultOvertimeRate", proxyContext);
			writer.WriteName("DefaultOvertimeRate");
			proxyContext.BeginPerformanceMarker("DefaultOvertimeRate");
			DataConverter.WriteDouble(writer, publishedProject.DefaultOvertimeRate, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultOvertimeRate");
			CheckBlockedGetProperty("DefaultStandardRate", proxyContext);
			writer.WriteName("DefaultStandardRate");
			proxyContext.BeginPerformanceMarker("DefaultStandardRate");
			DataConverter.WriteDouble(writer, publishedProject.DefaultStandardRate, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultStandardRate");
			CheckBlockedGetProperty("DefaultTaskType", proxyContext);
			writer.WriteName("DefaultTaskType");
			proxyContext.BeginPerformanceMarker("DefaultTaskType");
			DataConverter.WriteEnum<TaskType>(writer, publishedProject.DefaultTaskType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultTaskType");
			CheckBlockedGetProperty("DefaultWorkFormat", proxyContext);
			writer.WriteName("DefaultWorkFormat");
			proxyContext.BeginPerformanceMarker("DefaultWorkFormat");
			DataConverter.WriteEnum(writer, publishedProject.DefaultWorkFormat, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultWorkFormat");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, publishedProject.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("FinishDate", proxyContext);
			writer.WriteName("FinishDate");
			proxyContext.BeginPerformanceMarker("FinishDate");
			DataConverter.WriteDateTime(writer, publishedProject.FinishDate, proxyContext);
			proxyContext.EndPerformanceMarker("FinishDate");
			CheckBlockedGetProperty("FiscalYearStartMonth", proxyContext);
			writer.WriteName("FiscalYearStartMonth");
			proxyContext.BeginPerformanceMarker("FiscalYearStartMonth");
			DataConverter.WriteInt16(writer, publishedProject.FiscalYearStartMonth, proxyContext);
			proxyContext.EndPerformanceMarker("FiscalYearStartMonth");
			CheckBlockedGetProperty("MinutesPerDay", proxyContext);
			writer.WriteName("MinutesPerDay");
			proxyContext.BeginPerformanceMarker("MinutesPerDay");
			DataConverter.WriteInt32(writer, publishedProject.MinutesPerDay, proxyContext);
			proxyContext.EndPerformanceMarker("MinutesPerDay");
			CheckBlockedGetProperty("MinutesPerWeek", proxyContext);
			writer.WriteName("MinutesPerWeek");
			proxyContext.BeginPerformanceMarker("MinutesPerWeek");
			DataConverter.WriteInt32(writer, publishedProject.MinutesPerWeek, proxyContext);
			proxyContext.EndPerformanceMarker("MinutesPerWeek");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, publishedProject.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("NewTasksAreManual", proxyContext);
			writer.WriteName("NewTasksAreManual");
			proxyContext.BeginPerformanceMarker("NewTasksAreManual");
			DataConverter.WriteBoolean(writer, publishedProject.NewTasksAreManual, proxyContext);
			proxyContext.EndPerformanceMarker("NewTasksAreManual");
			CheckBlockedGetProperty("NumberFiscalYearFromStart", proxyContext);
			writer.WriteName("NumberFiscalYearFromStart");
			proxyContext.BeginPerformanceMarker("NumberFiscalYearFromStart");
			DataConverter.WriteBoolean(writer, publishedProject.NumberFiscalYearFromStart, proxyContext);
			proxyContext.EndPerformanceMarker("NumberFiscalYearFromStart");
			CheckBlockedGetProperty("ProjectIdentifier", proxyContext);
			writer.WriteName("ProjectIdentifier");
			proxyContext.BeginPerformanceMarker("ProjectIdentifier");
			DataConverter.WriteString(writer, publishedProject.ProjectIdentifier, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectIdentifier");
			CheckBlockedGetProperty("ProtectedActualsSynch", proxyContext);
			writer.WriteName("ProtectedActualsSynch");
			proxyContext.BeginPerformanceMarker("ProtectedActualsSynch");
			DataConverter.WriteBoolean(writer, publishedProject.ProtectedActualsSynch, proxyContext);
			proxyContext.EndPerformanceMarker("ProtectedActualsSynch");
			CheckBlockedGetProperty("ScheduledFromStart", proxyContext);
			writer.WriteName("ScheduledFromStart");
			proxyContext.BeginPerformanceMarker("ScheduledFromStart");
			DataConverter.WriteBoolean(writer, publishedProject.ScheduledFromStart, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduledFromStart");
			CheckBlockedGetProperty("ShowEstimatedDurations", proxyContext);
			writer.WriteName("ShowEstimatedDurations");
			proxyContext.BeginPerformanceMarker("ShowEstimatedDurations");
			DataConverter.WriteBoolean(writer, publishedProject.ShowEstimatedDurations, proxyContext);
			proxyContext.EndPerformanceMarker("ShowEstimatedDurations");
			CheckBlockedGetProperty("StartDate", proxyContext);
			writer.WriteName("StartDate");
			proxyContext.BeginPerformanceMarker("StartDate");
			DataConverter.WriteDateTime(writer, publishedProject.StartDate, proxyContext);
			proxyContext.EndPerformanceMarker("StartDate");
			CheckBlockedGetProperty("StatusDate", proxyContext);
			writer.WriteName("StatusDate");
			proxyContext.BeginPerformanceMarker("StatusDate");
			DataConverter.WriteDateTime(writer, publishedProject.StatusDate, proxyContext);
			proxyContext.EndPerformanceMarker("StatusDate");
			CheckBlockedGetProperty("TrackingMode", proxyContext);
			writer.WriteName("TrackingMode");
			proxyContext.BeginPerformanceMarker("TrackingMode");
			DataConverter.WriteEnum(writer, publishedProject.TrackingMode, proxyContext);
			proxyContext.EndPerformanceMarker("TrackingMode");
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			writer.WriteName("UtilizationDate");
			proxyContext.BeginPerformanceMarker("UtilizationDate");
			DataConverter.WriteDateTime(writer, publishedProject.UtilizationDate, proxyContext);
			proxyContext.EndPerformanceMarker("UtilizationDate");
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			writer.WriteName("UtilizationType");
			proxyContext.BeginPerformanceMarker("UtilizationType");
			DataConverter.WriteEnum(writer, publishedProject.UtilizationType, proxyContext);
			proxyContext.EndPerformanceMarker("UtilizationType");
			CheckBlockedGetProperty("WeekStartDay", proxyContext);
			writer.WriteName("WeekStartDay");
			proxyContext.BeginPerformanceMarker("WeekStartDay");
			DataConverter.WriteInt16(writer, publishedProject.WeekStartDay, proxyContext);
			proxyContext.EndPerformanceMarker("WeekStartDay");
			CheckBlockedGetProperty("WinprojVersion", proxyContext);
			writer.WriteName("WinprojVersion");
			proxyContext.BeginPerformanceMarker("WinprojVersion");
			DataConverter.WriteDecimal(writer, publishedProject.WinprojVersion, proxyContext);
			proxyContext.EndPerformanceMarker("WinprojVersion");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is PublishedProject publishedProject))
		{
			return null;
		}
		return "77cd66fa-6fca-4a2d-a944-250bb9fada72:" + publishedProject.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is PublishedProject publishedProject))
		{
			return null;
		}
		return publishedProject.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is PublishedProject publishedProject))
		{
			return null;
		}
		return publishedProject.ObjectVersion;
	}

	protected override bool ShouldCheckObjectVersionForMethod(string methodName)
	{
		if (Array.IndexOf(s_checkVersionMethodNames, methodName) >= 0)
		{
			return true;
		}
		return base.ShouldCheckObjectVersionForMethod(methodName);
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

	protected override string[] GetExpandoFieldNames(object target)
	{
		if (!(target is PublishedProject publishedProject))
		{
			return null;
		}
		return publishedProject.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is PublishedProject publishedProject))
		{
			return null;
		}
		return publishedProject.GetCustomFieldValue(fieldName);
	}

	private static DraftProject CheckOut_MethodProxy(PublishedProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.CheckOut();
	}

	private static void SubmitToWorkflow_MethodProxy(PublishedProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.SubmitToWorkflow();
	}

	private static QueueJob DeleteObject_MethodProxy(PublishedProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteObject();
	}

	private static QueueJob UpdateVisibilityCustomFields_MethodProxy(PublishedProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.UpdateVisibilityCustomFields();
	}

	private static void CreateProjectSite_MethodProxy(PublishedProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string siteName = argument.ConvertTo<string>();
		target.CreateProjectSite(siteName);
	}

	private static object GetFieldValue_MethodProxy(PublishedProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		return target.GetCustomFieldValue(fieldName);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PublishedProject target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "CheckOut":
			isVoid = false;
			CheckBlockedMethod("CheckOut", proxyContext);
			return CheckOut_MethodProxy(target2, xmlargs, proxyContext);
		case "SubmitToWorkflow":
			isVoid = true;
			CheckBlockedMethod("SubmitToWorkflow", proxyContext);
			SubmitToWorkflow_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = false;
			CheckBlockedMethod("DeleteObject", proxyContext);
			return DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateVisibilityCustomFields":
			isVoid = false;
			CheckBlockedMethod("UpdateVisibilityCustomFields", proxyContext);
			return UpdateVisibilityCustomFields_MethodProxy(target2, xmlargs, proxyContext);
		case "CreateProjectSite":
			isVoid = true;
			CheckBlockedMethod("CreateProjectSite", proxyContext);
			CreateProjectSite_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is PublishedProject publishedProject))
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
		case "IsEnterpriseProject":
			CheckBlockedSetProperty("IsEnterpriseProject", proxyContext);
			publishedProject.IsEnterpriseProject = node.ConvertTo<bool>();
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			publishedProject.Owner = node.ConvertTo<SPUser>();
			break;
		case "OwnerId":
			CheckBlockedSetProperty("OwnerId", proxyContext);
			publishedProject.OwnerId = node.ConvertTo<string>();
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
		yield return new MethodInformation
		{
			Name = "CheckOut",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CheckOut",
			WildcardPath = false,
			ReturnType = typeof(DraftProject),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "CreateProjectSite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateProjectSite",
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
			Name = "siteName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteObject",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.None,
			OriginalName = "GetCustomFieldValue",
			WildcardPath = false,
			ReturnType = typeof(object),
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
		yield return item;
		yield return new MethodInformation
		{
			Name = "SubmitToWorkflow",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SubmitToWorkflow",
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
			Name = "UpdateVisibilityCustomFields",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateVisibilityCustomFields",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "Assignments",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedAssignmentCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Assignments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Calendar",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Calendar),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Calendar",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrencyCode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CurrencyCode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrencyDigits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "CurrencyDigits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrencyPosition",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CurrencySymbolPosition),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CurrencySymbolPosition.NotSpecified,
			OriginalName = "CurrencyPosition",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrencySymbol",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CurrencySymbol",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrentDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "CurrentDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DaysPerMonth",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "DaysPerMonth",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultEffortDriven",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DefaultEffortDriven",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultEstimatedDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DefaultEstimatedDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultFixedCostAccrual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(FixedCostAccrual),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = FixedCostAccrual.NotSpecified,
			OriginalName = "DefaultFixedCostAccrual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultOvertimeRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "DefaultOvertimeRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultStandardRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "DefaultStandardRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultTaskType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TaskType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(TaskType)0,
			OriginalName = "DefaultTaskType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultWorkFormat",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.Project.WorkFormat),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Microsoft.Office.Project.Server.Library.Project.WorkFormat)0,
			OriginalName = "DefaultWorkFormat",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Draft",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DraftProject),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Draft",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnterpriseProjectTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "EnterpriseProjectTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EntityLinks",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EntityLinksCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EntityLinks",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FinishDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "FinishDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FiscalYearStartMonth",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "FiscalYearStartMonth",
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
			Name = "IncludeCustomFields",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedProject),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IncludeCustomFields",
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
			Name = "IsEnterpriseProject",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsEnterpriseProject",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MinutesPerDay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MinutesPerDay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MinutesPerWeek",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MinutesPerWeek",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NewTasksAreManual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "NewTasksAreManual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NumberFiscalYearFromStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "NumberFiscalYearFromStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Owner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Owner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OwnerId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = false,
			DefaultValue = null,
			OriginalName = "OwnerId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectIdentifier",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectIdentifier",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectResources",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedProjectResourceCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectResources",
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
			Name = "ProjectWorkflowInstance",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectWorkflowInstance),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectWorkflowInstance",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProtectedActualsSynch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ProtectedActualsSynch",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScheduledFromStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ScheduledFromStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowEstimatedDurations",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowEstimatedDurations",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "StartDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StatusDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "StatusDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskLinks",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedTaskLinkCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskLinks",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Tasks",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedTaskCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Tasks",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TrackingMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PSTrackingModeEnum),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = PSTrackingModeEnum.None,
			OriginalName = "TrackingMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UtilizationDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "UtilizationDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UtilizationType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.Project.UtilizationType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = Microsoft.Office.Project.Server.Library.Project.UtilizationType.ProjectPlan,
			OriginalName = "UtilizationType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WeekStartDay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "WeekStartDay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WinprojVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(decimal),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0m,
			OriginalName = "WinprojVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
