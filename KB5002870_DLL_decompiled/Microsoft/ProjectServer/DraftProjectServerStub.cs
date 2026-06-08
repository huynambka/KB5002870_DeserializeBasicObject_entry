using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(DraftProject), TargetTypeId = "{e4ecf863-df42-46dd-b72a-d8c813969224}")]
internal class DraftProjectServerStub : ProjectServerStub
{
	private static string[] s_valueProperties = new string[33]
	{
		"CurrencyCode", "CurrencyDigits", "CurrencyPosition", "CurrencySymbol", "CurrentDate", "DaysPerMonth", "DefaultEffortDriven", "DefaultEstimatedDuration", "DefaultFixedCostAccrual", "DefaultOvertimeRate",
		"DefaultStandardRate", "DefaultTaskType", "DefaultWorkFormat", "Description", "FinishDate", "FiscalYearStartMonth", "MinutesPerDay", "MinutesPerWeek", "Name", "NewTasksAreManual",
		"NumberFiscalYearFromStart", "OwnerId", "ProjectIdentifier", "ProtectedActualsSynch", "ScheduledFromStart", "ShowEstimatedDurations", "StartDate", "StatusDate", "TrackingMode", "UtilizationDate",
		"UtilizationType", "WeekStartDay", "WinprojVersion"
	};

	private static string[] s_refProperties = new string[7] { "Assignments", "Calendar", "IncludeCustomFields", "Owner", "ProjectResources", "TaskLinks", "Tasks" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[1] { "OwnerId" };

	private static Guid s_targetTypeId = new Guid("{e4ecf863-df42-46dd-b72a-d8c813969224}");

	private static string[] s_checkVersionMethodNames = new string[7] { "Validate", "Update", "UpdateCustomFields", "ChangeEnterpriseProjectType", "Publish", "PublishSummary", "CheckIn" };

	protected override Type TargetType => typeof(DraftProject);

	protected override Type TargetBaseType => typeof(Project);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.DraftProject";

	protected override bool HasExpandoFields => true;

	protected override string PutUpdateMethodName => "RESTfulUpdate";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static ChangedProject GetChanges_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string token = DataConverter.ToString(argument, proxyContext);
		return target.GetChanges(token);
	}

	private static void RESTfulUpdate_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void Validate_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Validate();
	}

	private static QueueJob Update_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Update();
	}

	private static QueueJob UpdateCustomFields_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Dictionary<string, object> customFieldDictionary = DataConverter.ToDictionary<object>(argument, proxyContext);
		return target.UpdateCustomFields(customFieldDictionary);
	}

	private static void ChangeEnterpriseProjectType_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid enterpriseProjectTypeUid = DataConverter.ToGuid(argument, proxyContext);
		target.ChangeEnterpriseProjectType(enterpriseProjectTypeUid);
	}

	private static QueueJob Publish_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		bool checkIn = DataConverter.ToBoolean(argument, proxyContext);
		return target.Publish(checkIn);
	}

	private static QueueJob PublishSummary_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		bool checkIn = DataConverter.ToBoolean(argument, proxyContext);
		return target.PublishSummary(checkIn);
	}

	private static QueueJob CheckIn_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		bool force = DataConverter.ToBoolean(argument, proxyContext);
		return target.CheckIn(force);
	}

	private static object GetFieldValue_MethodProxy(DraftProject target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftProject target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(target2, xmlargs, proxyContext);
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Validate":
			isVoid = true;
			CheckBlockedMethod("Validate", proxyContext);
			Validate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = false;
			CheckBlockedMethod("Update", proxyContext);
			return Update_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateCustomFields":
			isVoid = false;
			CheckBlockedMethod("UpdateCustomFields", proxyContext);
			return UpdateCustomFields_MethodProxy(target2, xmlargs, proxyContext);
		case "ChangeEnterpriseProjectType":
			isVoid = true;
			CheckBlockedMethod("ChangeEnterpriseProjectType", proxyContext);
			ChangeEnterpriseProjectType_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Publish":
			isVoid = false;
			CheckBlockedMethod("Publish", proxyContext);
			return Publish_MethodProxy(target2, xmlargs, proxyContext);
		case "PublishSummary":
			isVoid = false;
			CheckBlockedMethod("PublishSummary", proxyContext);
			return PublishSummary_MethodProxy(target2, xmlargs, proxyContext);
		case "CheckIn":
			isVoid = false;
			CheckBlockedMethod("CheckIn", proxyContext);
			return CheckIn_MethodProxy(target2, xmlargs, proxyContext);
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
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftProject draftProject))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return draftProject.Assignments;
		case "Calendar":
			CheckBlockedGetProperty("Calendar", proxyContext);
			return draftProject.Calendar;
		case "CurrencyCode":
			CheckBlockedGetProperty("CurrencyCode", proxyContext);
			return draftProject.CurrencyCode;
		case "CurrencyDigits":
			CheckBlockedGetProperty("CurrencyDigits", proxyContext);
			return draftProject.CurrencyDigits;
		case "CurrencyPosition":
			CheckBlockedGetProperty("CurrencyPosition", proxyContext);
			return draftProject.CurrencyPosition;
		case "CurrencySymbol":
			CheckBlockedGetProperty("CurrencySymbol", proxyContext);
			return draftProject.CurrencySymbol;
		case "CurrentDate":
			CheckBlockedGetProperty("CurrentDate", proxyContext);
			return draftProject.CurrentDate;
		case "DaysPerMonth":
			CheckBlockedGetProperty("DaysPerMonth", proxyContext);
			return draftProject.DaysPerMonth;
		case "DefaultEffortDriven":
			CheckBlockedGetProperty("DefaultEffortDriven", proxyContext);
			return draftProject.DefaultEffortDriven;
		case "DefaultEstimatedDuration":
			CheckBlockedGetProperty("DefaultEstimatedDuration", proxyContext);
			return draftProject.DefaultEstimatedDuration;
		case "DefaultFixedCostAccrual":
			CheckBlockedGetProperty("DefaultFixedCostAccrual", proxyContext);
			return draftProject.DefaultFixedCostAccrual;
		case "DefaultOvertimeRate":
			CheckBlockedGetProperty("DefaultOvertimeRate", proxyContext);
			return draftProject.DefaultOvertimeRate;
		case "DefaultStandardRate":
			CheckBlockedGetProperty("DefaultStandardRate", proxyContext);
			return draftProject.DefaultStandardRate;
		case "DefaultTaskType":
			CheckBlockedGetProperty("DefaultTaskType", proxyContext);
			return draftProject.DefaultTaskType;
		case "DefaultWorkFormat":
			CheckBlockedGetProperty("DefaultWorkFormat", proxyContext);
			return draftProject.DefaultWorkFormat;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return draftProject.Description;
		case "FinishDate":
			CheckBlockedGetProperty("FinishDate", proxyContext);
			return draftProject.FinishDate;
		case "FiscalYearStartMonth":
			CheckBlockedGetProperty("FiscalYearStartMonth", proxyContext);
			return draftProject.FiscalYearStartMonth;
		case "IncludeCustomFields":
			CheckBlockedGetProperty("IncludeCustomFields", proxyContext);
			return draftProject.IncludeCustomFields;
		case "MinutesPerDay":
			CheckBlockedGetProperty("MinutesPerDay", proxyContext);
			return draftProject.MinutesPerDay;
		case "MinutesPerWeek":
			CheckBlockedGetProperty("MinutesPerWeek", proxyContext);
			return draftProject.MinutesPerWeek;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return draftProject.Name;
		case "NewTasksAreManual":
			CheckBlockedGetProperty("NewTasksAreManual", proxyContext);
			return draftProject.NewTasksAreManual;
		case "NumberFiscalYearFromStart":
			CheckBlockedGetProperty("NumberFiscalYearFromStart", proxyContext);
			return draftProject.NumberFiscalYearFromStart;
		case "Owner":
			CheckBlockedGetProperty("Owner", proxyContext);
			return draftProject.Owner;
		case "OwnerId":
			CheckBlockedGetProperty("OwnerId", proxyContext);
			return draftProject.OwnerId;
		case "ProjectIdentifier":
			CheckBlockedGetProperty("ProjectIdentifier", proxyContext);
			return draftProject.ProjectIdentifier;
		case "ProjectResources":
			CheckBlockedGetProperty("ProjectResources", proxyContext);
			return draftProject.ProjectResources;
		case "ProtectedActualsSynch":
			CheckBlockedGetProperty("ProtectedActualsSynch", proxyContext);
			return draftProject.ProtectedActualsSynch;
		case "ScheduledFromStart":
			CheckBlockedGetProperty("ScheduledFromStart", proxyContext);
			return draftProject.ScheduledFromStart;
		case "ShowEstimatedDurations":
			CheckBlockedGetProperty("ShowEstimatedDurations", proxyContext);
			return draftProject.ShowEstimatedDurations;
		case "StartDate":
			CheckBlockedGetProperty("StartDate", proxyContext);
			return draftProject.StartDate;
		case "StatusDate":
			CheckBlockedGetProperty("StatusDate", proxyContext);
			return draftProject.StatusDate;
		case "TaskLinks":
			CheckBlockedGetProperty("TaskLinks", proxyContext);
			return draftProject.TaskLinks;
		case "Tasks":
			CheckBlockedGetProperty("Tasks", proxyContext);
			return draftProject.Tasks;
		case "TrackingMode":
			CheckBlockedGetProperty("TrackingMode", proxyContext);
			return draftProject.TrackingMode;
		case "UtilizationDate":
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			return draftProject.UtilizationDate;
		case "UtilizationType":
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			return draftProject.UtilizationType;
		case "WeekStartDay":
			CheckBlockedGetProperty("WeekStartDay", proxyContext);
			return draftProject.WeekStartDay;
		case "WinprojVersion":
			CheckBlockedGetProperty("WinprojVersion", proxyContext);
			return draftProject.WinprojVersion;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftProject draftProject))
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
		case "Calendar":
			CheckBlockedSetProperty("Calendar", proxyContext);
			draftProject.Calendar = DataConverter.GetObject<Calendar>(node, proxyContext);
			break;
		case "CurrencyCode":
			CheckBlockedSetProperty("CurrencyCode", proxyContext);
			draftProject.CurrencyCode = DataConverter.ToString(node, proxyContext);
			break;
		case "CurrencyDigits":
			CheckBlockedSetProperty("CurrencyDigits", proxyContext);
			draftProject.CurrencyDigits = DataConverter.ToInt32(node, proxyContext);
			break;
		case "CurrencyPosition":
			CheckBlockedSetProperty("CurrencyPosition", proxyContext);
			draftProject.CurrencyPosition = DataConverter.ToEnum<CurrencySymbolPosition>(node, proxyContext);
			break;
		case "CurrencySymbol":
			CheckBlockedSetProperty("CurrencySymbol", proxyContext);
			draftProject.CurrencySymbol = DataConverter.ToString(node, proxyContext);
			break;
		case "CurrentDate":
			CheckBlockedSetProperty("CurrentDate", proxyContext);
			draftProject.CurrentDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "DaysPerMonth":
			CheckBlockedSetProperty("DaysPerMonth", proxyContext);
			draftProject.DaysPerMonth = DataConverter.ToInt16(node, proxyContext);
			break;
		case "DefaultEffortDriven":
			CheckBlockedSetProperty("DefaultEffortDriven", proxyContext);
			draftProject.DefaultEffortDriven = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DefaultEstimatedDuration":
			CheckBlockedSetProperty("DefaultEstimatedDuration", proxyContext);
			draftProject.DefaultEstimatedDuration = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DefaultFixedCostAccrual":
			CheckBlockedSetProperty("DefaultFixedCostAccrual", proxyContext);
			draftProject.DefaultFixedCostAccrual = DataConverter.ToEnum<FixedCostAccrual>(node, proxyContext);
			break;
		case "DefaultOvertimeRate":
			CheckBlockedSetProperty("DefaultOvertimeRate", proxyContext);
			draftProject.DefaultOvertimeRate = DataConverter.ToDouble(node, proxyContext);
			break;
		case "DefaultStandardRate":
			CheckBlockedSetProperty("DefaultStandardRate", proxyContext);
			draftProject.DefaultStandardRate = DataConverter.ToDouble(node, proxyContext);
			break;
		case "DefaultTaskType":
			CheckBlockedSetProperty("DefaultTaskType", proxyContext);
			draftProject.DefaultTaskType = DataConverter.ToEnum<TaskType>(node, proxyContext);
			break;
		case "DefaultWorkFormat":
			CheckBlockedSetProperty("DefaultWorkFormat", proxyContext);
			draftProject.DefaultWorkFormat = DataConverter.ToEnum<Microsoft.Office.Project.Server.Library.Project.WorkFormat>(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			draftProject.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "FinishDate":
			CheckBlockedSetProperty("FinishDate", proxyContext);
			draftProject.FinishDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "FiscalYearStartMonth":
			CheckBlockedSetProperty("FiscalYearStartMonth", proxyContext);
			draftProject.FiscalYearStartMonth = DataConverter.ToInt16(node, proxyContext);
			break;
		case "MinutesPerDay":
			CheckBlockedSetProperty("MinutesPerDay", proxyContext);
			draftProject.MinutesPerDay = DataConverter.ToInt32(node, proxyContext);
			break;
		case "MinutesPerWeek":
			CheckBlockedSetProperty("MinutesPerWeek", proxyContext);
			draftProject.MinutesPerWeek = DataConverter.ToInt32(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			draftProject.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "NewTasksAreManual":
			CheckBlockedSetProperty("NewTasksAreManual", proxyContext);
			draftProject.NewTasksAreManual = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "NumberFiscalYearFromStart":
			CheckBlockedSetProperty("NumberFiscalYearFromStart", proxyContext);
			draftProject.NumberFiscalYearFromStart = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			draftProject.Owner = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "OwnerId":
			CheckBlockedSetProperty("OwnerId", proxyContext);
			draftProject.OwnerId = DataConverter.ToString(node, proxyContext);
			break;
		case "ProjectIdentifier":
			CheckBlockedSetProperty("ProjectIdentifier", proxyContext);
			draftProject.ProjectIdentifier = DataConverter.ToString(node, proxyContext);
			break;
		case "ProtectedActualsSynch":
			CheckBlockedSetProperty("ProtectedActualsSynch", proxyContext);
			draftProject.ProtectedActualsSynch = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ScheduledFromStart":
			CheckBlockedSetProperty("ScheduledFromStart", proxyContext);
			draftProject.ScheduledFromStart = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ShowEstimatedDurations":
			CheckBlockedSetProperty("ShowEstimatedDurations", proxyContext);
			draftProject.ShowEstimatedDurations = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "StartDate":
			CheckBlockedSetProperty("StartDate", proxyContext);
			draftProject.StartDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "StatusDate":
			CheckBlockedSetProperty("StatusDate", proxyContext);
			draftProject.StatusDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "TrackingMode":
			CheckBlockedSetProperty("TrackingMode", proxyContext);
			draftProject.TrackingMode = DataConverter.ToEnum<PSTrackingModeEnum>(node, proxyContext);
			break;
		case "UtilizationDate":
			CheckBlockedSetProperty("UtilizationDate", proxyContext);
			draftProject.UtilizationDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "UtilizationType":
			CheckBlockedSetProperty("UtilizationType", proxyContext);
			draftProject.UtilizationType = DataConverter.ToEnum<Microsoft.Office.Project.Server.Library.Project.UtilizationType>(node, proxyContext);
			break;
		case "WeekStartDay":
			CheckBlockedSetProperty("WeekStartDay", proxyContext);
			draftProject.WeekStartDay = DataConverter.ToInt16(node, proxyContext);
			break;
		case "WinprojVersion":
			CheckBlockedSetProperty("WinprojVersion", proxyContext);
			draftProject.WinprojVersion = DataConverter.ToDecimal(node, proxyContext);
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
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!(target is DraftProject draftProject))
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
			WriteQueryResult(writer, draftProject.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "Calendar":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Calendar", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftProject.Calendar, field.ObjectQuery, proxyContext);
			break;
		case "CurrencyCode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyCode", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProject.CurrencyCode, proxyContext);
			break;
		case "CurrencyDigits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyDigits", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftProject.CurrencyDigits, proxyContext);
			break;
		case "CurrencyPosition":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyPosition", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProject.CurrencyPosition, proxyContext);
			break;
		case "CurrencySymbol":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencySymbol", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProject.CurrencySymbol, proxyContext);
			break;
		case "CurrentDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftProject.CurrentDate, proxyContext);
			break;
		case "DaysPerMonth":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DaysPerMonth", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, draftProject.DaysPerMonth, proxyContext);
			break;
		case "DefaultEffortDriven":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultEffortDriven", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProject.DefaultEffortDriven, proxyContext);
			break;
		case "DefaultEstimatedDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultEstimatedDuration", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProject.DefaultEstimatedDuration, proxyContext);
			break;
		case "DefaultFixedCostAccrual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultFixedCostAccrual", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProject.DefaultFixedCostAccrual, proxyContext);
			break;
		case "DefaultOvertimeRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultOvertimeRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftProject.DefaultOvertimeRate, proxyContext);
			break;
		case "DefaultStandardRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultStandardRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftProject.DefaultStandardRate, proxyContext);
			break;
		case "DefaultTaskType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultTaskType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<TaskType>(writer, draftProject.DefaultTaskType, proxyContext);
			break;
		case "DefaultWorkFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultWorkFormat", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProject.DefaultWorkFormat, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProject.Description, proxyContext);
			break;
		case "FinishDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftProject.FinishDate, proxyContext);
			break;
		case "FiscalYearStartMonth":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FiscalYearStartMonth", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, draftProject.FiscalYearStartMonth, proxyContext);
			break;
		case "IncludeCustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IncludeCustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftProject.IncludeCustomFields, field.ObjectQuery, proxyContext);
			break;
		case "MinutesPerDay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MinutesPerDay", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftProject.MinutesPerDay, proxyContext);
			break;
		case "MinutesPerWeek":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MinutesPerWeek", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftProject.MinutesPerWeek, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProject.Name, proxyContext);
			break;
		case "NewTasksAreManual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NewTasksAreManual", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProject.NewTasksAreManual, proxyContext);
			break;
		case "NumberFiscalYearFromStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NumberFiscalYearFromStart", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProject.NumberFiscalYearFromStart, proxyContext);
			break;
		case "Owner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Owner", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftProject.Owner, field.ObjectQuery, proxyContext);
			break;
		case "OwnerId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OwnerId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProject.OwnerId, proxyContext);
			break;
		case "ProjectIdentifier":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectIdentifier", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProject.ProjectIdentifier, proxyContext);
			break;
		case "ProjectResources":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectResources", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftProject.ProjectResources, field.ObjectQuery, proxyContext);
			break;
		case "ProtectedActualsSynch":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProtectedActualsSynch", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProject.ProtectedActualsSynch, proxyContext);
			break;
		case "ScheduledFromStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScheduledFromStart", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProject.ScheduledFromStart, proxyContext);
			break;
		case "ShowEstimatedDurations":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowEstimatedDurations", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProject.ShowEstimatedDurations, proxyContext);
			break;
		case "StartDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftProject.StartDate, proxyContext);
			break;
		case "StatusDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftProject.StatusDate, proxyContext);
			break;
		case "TaskLinks":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskLinks", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftProject.TaskLinks, field.ObjectQuery, proxyContext);
			break;
		case "Tasks":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Tasks", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftProject.Tasks, field.ObjectQuery, proxyContext);
			break;
		case "TrackingMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TrackingMode", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProject.TrackingMode, proxyContext);
			break;
		case "UtilizationDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftProject.UtilizationDate, proxyContext);
			break;
		case "UtilizationType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProject.UtilizationType, proxyContext);
			break;
		case "WeekStartDay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WeekStartDay", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, draftProject.WeekStartDay, proxyContext);
			break;
		case "WinprojVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WinprojVersion", proxyContext);
			flag = true;
			DataConverter.WriteDecimal(writer, draftProject.WinprojVersion, proxyContext);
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
		if (target is DraftProject draftProject)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CurrencyCode", proxyContext);
			writer.WriteName("CurrencyCode");
			proxyContext.BeginPerformanceMarker("CurrencyCode");
			DataConverter.WriteString(writer, draftProject.CurrencyCode, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyCode");
			CheckBlockedGetProperty("CurrencyDigits", proxyContext);
			writer.WriteName("CurrencyDigits");
			proxyContext.BeginPerformanceMarker("CurrencyDigits");
			DataConverter.WriteInt32(writer, draftProject.CurrencyDigits, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyDigits");
			CheckBlockedGetProperty("CurrencyPosition", proxyContext);
			writer.WriteName("CurrencyPosition");
			proxyContext.BeginPerformanceMarker("CurrencyPosition");
			DataConverter.WriteEnum(writer, draftProject.CurrencyPosition, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyPosition");
			CheckBlockedGetProperty("CurrencySymbol", proxyContext);
			writer.WriteName("CurrencySymbol");
			proxyContext.BeginPerformanceMarker("CurrencySymbol");
			DataConverter.WriteString(writer, draftProject.CurrencySymbol, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencySymbol");
			CheckBlockedGetProperty("CurrentDate", proxyContext);
			writer.WriteName("CurrentDate");
			proxyContext.BeginPerformanceMarker("CurrentDate");
			DataConverter.WriteDateTime(writer, draftProject.CurrentDate, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentDate");
			CheckBlockedGetProperty("DaysPerMonth", proxyContext);
			writer.WriteName("DaysPerMonth");
			proxyContext.BeginPerformanceMarker("DaysPerMonth");
			DataConverter.WriteInt16(writer, draftProject.DaysPerMonth, proxyContext);
			proxyContext.EndPerformanceMarker("DaysPerMonth");
			CheckBlockedGetProperty("DefaultEffortDriven", proxyContext);
			writer.WriteName("DefaultEffortDriven");
			proxyContext.BeginPerformanceMarker("DefaultEffortDriven");
			DataConverter.WriteBoolean(writer, draftProject.DefaultEffortDriven, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultEffortDriven");
			CheckBlockedGetProperty("DefaultEstimatedDuration", proxyContext);
			writer.WriteName("DefaultEstimatedDuration");
			proxyContext.BeginPerformanceMarker("DefaultEstimatedDuration");
			DataConverter.WriteBoolean(writer, draftProject.DefaultEstimatedDuration, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultEstimatedDuration");
			CheckBlockedGetProperty("DefaultFixedCostAccrual", proxyContext);
			writer.WriteName("DefaultFixedCostAccrual");
			proxyContext.BeginPerformanceMarker("DefaultFixedCostAccrual");
			DataConverter.WriteEnum(writer, draftProject.DefaultFixedCostAccrual, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultFixedCostAccrual");
			CheckBlockedGetProperty("DefaultOvertimeRate", proxyContext);
			writer.WriteName("DefaultOvertimeRate");
			proxyContext.BeginPerformanceMarker("DefaultOvertimeRate");
			DataConverter.WriteDouble(writer, draftProject.DefaultOvertimeRate, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultOvertimeRate");
			CheckBlockedGetProperty("DefaultStandardRate", proxyContext);
			writer.WriteName("DefaultStandardRate");
			proxyContext.BeginPerformanceMarker("DefaultStandardRate");
			DataConverter.WriteDouble(writer, draftProject.DefaultStandardRate, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultStandardRate");
			CheckBlockedGetProperty("DefaultTaskType", proxyContext);
			writer.WriteName("DefaultTaskType");
			proxyContext.BeginPerformanceMarker("DefaultTaskType");
			DataConverter.WriteEnum<TaskType>(writer, draftProject.DefaultTaskType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultTaskType");
			CheckBlockedGetProperty("DefaultWorkFormat", proxyContext);
			writer.WriteName("DefaultWorkFormat");
			proxyContext.BeginPerformanceMarker("DefaultWorkFormat");
			DataConverter.WriteEnum(writer, draftProject.DefaultWorkFormat, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultWorkFormat");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, draftProject.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("FinishDate", proxyContext);
			writer.WriteName("FinishDate");
			proxyContext.BeginPerformanceMarker("FinishDate");
			DataConverter.WriteDateTime(writer, draftProject.FinishDate, proxyContext);
			proxyContext.EndPerformanceMarker("FinishDate");
			CheckBlockedGetProperty("FiscalYearStartMonth", proxyContext);
			writer.WriteName("FiscalYearStartMonth");
			proxyContext.BeginPerformanceMarker("FiscalYearStartMonth");
			DataConverter.WriteInt16(writer, draftProject.FiscalYearStartMonth, proxyContext);
			proxyContext.EndPerformanceMarker("FiscalYearStartMonth");
			CheckBlockedGetProperty("MinutesPerDay", proxyContext);
			writer.WriteName("MinutesPerDay");
			proxyContext.BeginPerformanceMarker("MinutesPerDay");
			DataConverter.WriteInt32(writer, draftProject.MinutesPerDay, proxyContext);
			proxyContext.EndPerformanceMarker("MinutesPerDay");
			CheckBlockedGetProperty("MinutesPerWeek", proxyContext);
			writer.WriteName("MinutesPerWeek");
			proxyContext.BeginPerformanceMarker("MinutesPerWeek");
			DataConverter.WriteInt32(writer, draftProject.MinutesPerWeek, proxyContext);
			proxyContext.EndPerformanceMarker("MinutesPerWeek");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, draftProject.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("NewTasksAreManual", proxyContext);
			writer.WriteName("NewTasksAreManual");
			proxyContext.BeginPerformanceMarker("NewTasksAreManual");
			DataConverter.WriteBoolean(writer, draftProject.NewTasksAreManual, proxyContext);
			proxyContext.EndPerformanceMarker("NewTasksAreManual");
			CheckBlockedGetProperty("NumberFiscalYearFromStart", proxyContext);
			writer.WriteName("NumberFiscalYearFromStart");
			proxyContext.BeginPerformanceMarker("NumberFiscalYearFromStart");
			DataConverter.WriteBoolean(writer, draftProject.NumberFiscalYearFromStart, proxyContext);
			proxyContext.EndPerformanceMarker("NumberFiscalYearFromStart");
			CheckBlockedGetProperty("ProjectIdentifier", proxyContext);
			writer.WriteName("ProjectIdentifier");
			proxyContext.BeginPerformanceMarker("ProjectIdentifier");
			DataConverter.WriteString(writer, draftProject.ProjectIdentifier, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectIdentifier");
			CheckBlockedGetProperty("ProtectedActualsSynch", proxyContext);
			writer.WriteName("ProtectedActualsSynch");
			proxyContext.BeginPerformanceMarker("ProtectedActualsSynch");
			DataConverter.WriteBoolean(writer, draftProject.ProtectedActualsSynch, proxyContext);
			proxyContext.EndPerformanceMarker("ProtectedActualsSynch");
			CheckBlockedGetProperty("ScheduledFromStart", proxyContext);
			writer.WriteName("ScheduledFromStart");
			proxyContext.BeginPerformanceMarker("ScheduledFromStart");
			DataConverter.WriteBoolean(writer, draftProject.ScheduledFromStart, proxyContext);
			proxyContext.EndPerformanceMarker("ScheduledFromStart");
			CheckBlockedGetProperty("ShowEstimatedDurations", proxyContext);
			writer.WriteName("ShowEstimatedDurations");
			proxyContext.BeginPerformanceMarker("ShowEstimatedDurations");
			DataConverter.WriteBoolean(writer, draftProject.ShowEstimatedDurations, proxyContext);
			proxyContext.EndPerformanceMarker("ShowEstimatedDurations");
			CheckBlockedGetProperty("StartDate", proxyContext);
			writer.WriteName("StartDate");
			proxyContext.BeginPerformanceMarker("StartDate");
			DataConverter.WriteDateTime(writer, draftProject.StartDate, proxyContext);
			proxyContext.EndPerformanceMarker("StartDate");
			CheckBlockedGetProperty("StatusDate", proxyContext);
			writer.WriteName("StatusDate");
			proxyContext.BeginPerformanceMarker("StatusDate");
			DataConverter.WriteDateTime(writer, draftProject.StatusDate, proxyContext);
			proxyContext.EndPerformanceMarker("StatusDate");
			CheckBlockedGetProperty("TrackingMode", proxyContext);
			writer.WriteName("TrackingMode");
			proxyContext.BeginPerformanceMarker("TrackingMode");
			DataConverter.WriteEnum(writer, draftProject.TrackingMode, proxyContext);
			proxyContext.EndPerformanceMarker("TrackingMode");
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			writer.WriteName("UtilizationDate");
			proxyContext.BeginPerformanceMarker("UtilizationDate");
			DataConverter.WriteDateTime(writer, draftProject.UtilizationDate, proxyContext);
			proxyContext.EndPerformanceMarker("UtilizationDate");
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			writer.WriteName("UtilizationType");
			proxyContext.BeginPerformanceMarker("UtilizationType");
			DataConverter.WriteEnum(writer, draftProject.UtilizationType, proxyContext);
			proxyContext.EndPerformanceMarker("UtilizationType");
			CheckBlockedGetProperty("WeekStartDay", proxyContext);
			writer.WriteName("WeekStartDay");
			proxyContext.BeginPerformanceMarker("WeekStartDay");
			DataConverter.WriteInt16(writer, draftProject.WeekStartDay, proxyContext);
			proxyContext.EndPerformanceMarker("WeekStartDay");
			CheckBlockedGetProperty("WinprojVersion", proxyContext);
			writer.WriteName("WinprojVersion");
			proxyContext.BeginPerformanceMarker("WinprojVersion");
			DataConverter.WriteDecimal(writer, draftProject.WinprojVersion, proxyContext);
			proxyContext.EndPerformanceMarker("WinprojVersion");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is DraftProject draftProject))
		{
			return null;
		}
		return "444fbf26-0e09-496d-b256-d16ef0117384:" + draftProject.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is DraftProject draftProject))
		{
			return null;
		}
		return draftProject.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is DraftProject draftProject))
		{
			return null;
		}
		return draftProject.ObjectVersion;
	}

	protected override string GetObjectETag(object target)
	{
		if (!(target is DraftProject draftProject))
		{
			return null;
		}
		return draftProject.ETag;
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
		if (!(target is DraftProject draftProject))
		{
			return null;
		}
		return draftProject.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is DraftProject draftProject))
		{
			return null;
		}
		return draftProject.GetCustomFieldValue(fieldName);
	}

	private static ChangedProject GetChanges_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string token = argument.ConvertTo<string>();
		return target.GetChanges(token);
	}

	private static void RESTfulUpdate_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void Validate_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Validate();
	}

	private static QueueJob Update_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Update();
	}

	private static QueueJob UpdateCustomFields_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Dictionary<string, object> customFieldDictionary = argument.ConvertTo<Dictionary<string, object>>();
		return target.UpdateCustomFields(customFieldDictionary);
	}

	private static void ChangeEnterpriseProjectType_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid enterpriseProjectTypeUid = argument.ConvertTo<Guid>();
		target.ChangeEnterpriseProjectType(enterpriseProjectTypeUid);
	}

	private static QueueJob Publish_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		bool checkIn = argument.ConvertTo<bool>();
		return target.Publish(checkIn);
	}

	private static QueueJob PublishSummary_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		bool checkIn = argument.ConvertTo<bool>();
		return target.PublishSummary(checkIn);
	}

	private static QueueJob CheckIn_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		bool force = argument.ConvertTo<bool>();
		return target.CheckIn(force);
	}

	private static object GetFieldValue_MethodProxy(DraftProject target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftProject target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(target2, xmlargs, proxyContext);
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Validate":
			isVoid = true;
			CheckBlockedMethod("Validate", proxyContext);
			Validate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = false;
			CheckBlockedMethod("Update", proxyContext);
			return Update_MethodProxy(target2, xmlargs, proxyContext);
		case "UpdateCustomFields":
			isVoid = false;
			CheckBlockedMethod("UpdateCustomFields", proxyContext);
			return UpdateCustomFields_MethodProxy(target2, xmlargs, proxyContext);
		case "ChangeEnterpriseProjectType":
			isVoid = true;
			CheckBlockedMethod("ChangeEnterpriseProjectType", proxyContext);
			ChangeEnterpriseProjectType_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Publish":
			isVoid = false;
			CheckBlockedMethod("Publish", proxyContext);
			return Publish_MethodProxy(target2, xmlargs, proxyContext);
		case "PublishSummary":
			isVoid = false;
			CheckBlockedMethod("PublishSummary", proxyContext);
			return PublishSummary_MethodProxy(target2, xmlargs, proxyContext);
		case "CheckIn":
			isVoid = false;
			CheckBlockedMethod("CheckIn", proxyContext);
			return CheckIn_MethodProxy(target2, xmlargs, proxyContext);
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
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftProject draftProject))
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
		case "Calendar":
			CheckBlockedSetProperty("Calendar", proxyContext);
			draftProject.Calendar = node.ConvertTo<Calendar>();
			break;
		case "CurrencyCode":
			CheckBlockedSetProperty("CurrencyCode", proxyContext);
			draftProject.CurrencyCode = node.ConvertTo<string>();
			break;
		case "CurrencyDigits":
			CheckBlockedSetProperty("CurrencyDigits", proxyContext);
			draftProject.CurrencyDigits = node.ConvertTo<int>();
			break;
		case "CurrencyPosition":
			CheckBlockedSetProperty("CurrencyPosition", proxyContext);
			draftProject.CurrencyPosition = node.ConvertTo<CurrencySymbolPosition>();
			break;
		case "CurrencySymbol":
			CheckBlockedSetProperty("CurrencySymbol", proxyContext);
			draftProject.CurrencySymbol = node.ConvertTo<string>();
			break;
		case "CurrentDate":
			CheckBlockedSetProperty("CurrentDate", proxyContext);
			draftProject.CurrentDate = node.ConvertTo<DateTime>();
			break;
		case "DaysPerMonth":
			CheckBlockedSetProperty("DaysPerMonth", proxyContext);
			draftProject.DaysPerMonth = node.ConvertTo<short>();
			break;
		case "DefaultEffortDriven":
			CheckBlockedSetProperty("DefaultEffortDriven", proxyContext);
			draftProject.DefaultEffortDriven = node.ConvertTo<bool>();
			break;
		case "DefaultEstimatedDuration":
			CheckBlockedSetProperty("DefaultEstimatedDuration", proxyContext);
			draftProject.DefaultEstimatedDuration = node.ConvertTo<bool>();
			break;
		case "DefaultFixedCostAccrual":
			CheckBlockedSetProperty("DefaultFixedCostAccrual", proxyContext);
			draftProject.DefaultFixedCostAccrual = node.ConvertTo<FixedCostAccrual>();
			break;
		case "DefaultOvertimeRate":
			CheckBlockedSetProperty("DefaultOvertimeRate", proxyContext);
			draftProject.DefaultOvertimeRate = node.ConvertTo<double>();
			break;
		case "DefaultStandardRate":
			CheckBlockedSetProperty("DefaultStandardRate", proxyContext);
			draftProject.DefaultStandardRate = node.ConvertTo<double>();
			break;
		case "DefaultTaskType":
			CheckBlockedSetProperty("DefaultTaskType", proxyContext);
			draftProject.DefaultTaskType = node.ConvertTo<TaskType>();
			break;
		case "DefaultWorkFormat":
			CheckBlockedSetProperty("DefaultWorkFormat", proxyContext);
			draftProject.DefaultWorkFormat = node.ConvertTo<Microsoft.Office.Project.Server.Library.Project.WorkFormat>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			draftProject.Description = node.ConvertTo<string>();
			break;
		case "FinishDate":
			CheckBlockedSetProperty("FinishDate", proxyContext);
			draftProject.FinishDate = node.ConvertTo<DateTime>();
			break;
		case "FiscalYearStartMonth":
			CheckBlockedSetProperty("FiscalYearStartMonth", proxyContext);
			draftProject.FiscalYearStartMonth = node.ConvertTo<short>();
			break;
		case "MinutesPerDay":
			CheckBlockedSetProperty("MinutesPerDay", proxyContext);
			draftProject.MinutesPerDay = node.ConvertTo<int>();
			break;
		case "MinutesPerWeek":
			CheckBlockedSetProperty("MinutesPerWeek", proxyContext);
			draftProject.MinutesPerWeek = node.ConvertTo<int>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			draftProject.Name = node.ConvertTo<string>();
			break;
		case "NewTasksAreManual":
			CheckBlockedSetProperty("NewTasksAreManual", proxyContext);
			draftProject.NewTasksAreManual = node.ConvertTo<bool>();
			break;
		case "NumberFiscalYearFromStart":
			CheckBlockedSetProperty("NumberFiscalYearFromStart", proxyContext);
			draftProject.NumberFiscalYearFromStart = node.ConvertTo<bool>();
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			draftProject.Owner = node.ConvertTo<SPUser>();
			break;
		case "OwnerId":
			CheckBlockedSetProperty("OwnerId", proxyContext);
			draftProject.OwnerId = node.ConvertTo<string>();
			break;
		case "ProjectIdentifier":
			CheckBlockedSetProperty("ProjectIdentifier", proxyContext);
			draftProject.ProjectIdentifier = node.ConvertTo<string>();
			break;
		case "ProtectedActualsSynch":
			CheckBlockedSetProperty("ProtectedActualsSynch", proxyContext);
			draftProject.ProtectedActualsSynch = node.ConvertTo<bool>();
			break;
		case "ScheduledFromStart":
			CheckBlockedSetProperty("ScheduledFromStart", proxyContext);
			draftProject.ScheduledFromStart = node.ConvertTo<bool>();
			break;
		case "ShowEstimatedDurations":
			CheckBlockedSetProperty("ShowEstimatedDurations", proxyContext);
			draftProject.ShowEstimatedDurations = node.ConvertTo<bool>();
			break;
		case "StartDate":
			CheckBlockedSetProperty("StartDate", proxyContext);
			draftProject.StartDate = node.ConvertTo<DateTime>();
			break;
		case "StatusDate":
			CheckBlockedSetProperty("StatusDate", proxyContext);
			draftProject.StatusDate = node.ConvertTo<DateTime>();
			break;
		case "TrackingMode":
			CheckBlockedSetProperty("TrackingMode", proxyContext);
			draftProject.TrackingMode = node.ConvertTo<PSTrackingModeEnum>();
			break;
		case "UtilizationDate":
			CheckBlockedSetProperty("UtilizationDate", proxyContext);
			draftProject.UtilizationDate = node.ConvertTo<DateTime>();
			break;
		case "UtilizationType":
			CheckBlockedSetProperty("UtilizationType", proxyContext);
			draftProject.UtilizationType = node.ConvertTo<Microsoft.Office.Project.Server.Library.Project.UtilizationType>();
			break;
		case "WeekStartDay":
			CheckBlockedSetProperty("WeekStartDay", proxyContext);
			draftProject.WeekStartDay = node.ConvertTo<short>();
			break;
		case "WinprojVersion":
			CheckBlockedSetProperty("WinprojVersion", proxyContext);
			draftProject.WinprojVersion = node.ConvertTo<decimal>();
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
			Name = "ChangeEnterpriseProjectType",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ChangeEnterpriseProjectType",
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
			Name = "enterpriseProjectTypeUid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CheckIn",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CheckIn",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "GetChanges",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetChanges",
			WildcardPath = false,
			ReturnType = typeof(ChangedProject),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "token",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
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
		item = new MethodInformation
		{
			Name = "Publish",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Publish",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkIn",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "PublishSummary",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "PublishSummary",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkIn",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "RESTfulUpdate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "RESTfulUpdate",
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
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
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
			Name = "UpdateCustomFields",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateCustomFields",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "customFieldDictionary",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Dictionary<string, object>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Validate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Validate",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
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
			PropertyType = typeof(DraftAssignmentCollection),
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "FinishDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "IncludeCustomFields",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DraftProject),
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
			Name = "MinutesPerDay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			PropertyType = typeof(DraftProjectResourceCollection),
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
			Name = "ProtectedActualsSynch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			PropertyType = typeof(DraftTaskLinkCollection),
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
			PropertyType = typeof(DraftTaskCollection),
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
