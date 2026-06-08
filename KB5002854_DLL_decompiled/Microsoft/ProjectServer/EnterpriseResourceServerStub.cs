using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(EnterpriseResource), TargetTypeId = "{f6167b82-e04e-4ce2-8631-09ce14f6277e}")]
internal class EnterpriseResourceServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[25]
	{
		"CanLevel", "Code", "CostAccrual", "CostCenter", "Created", "DefaultBookingType", "Email", "ExternalId", "Group", "HireDate",
		"Id", "Initials", "IsActive", "IsBudget", "IsCheckedOut", "IsGeneric", "IsTeam", "MaterialLabel", "Modified", "Name",
		"Phonetics", "RequiresEngagements", "ResourceIdentifier", "ResourceType", "TerminationDate"
	};

	private static string[] s_refProperties = new string[10] { "Assignments", "BaseCalendar", "CostRateTables", "CustomFields", "DefaultAssignmentOwner", "Engagements", "UserPermissions", "ResourceCalendarExceptions", "TimesheetManager", "User" };

	private static Guid s_targetTypeId = new Guid("{f6167b82-e04e-4ce2-8631-09ce14f6277e}");

	protected override Type TargetType => typeof(EnterpriseResource);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.EnterpriseResource";

	protected override bool HasExpandoFields => true;

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetCustomFieldValue_MethodProxy(EnterpriseResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = DataConverter.ToObject(argument, proxyContext);
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void Update_MethodProxy(EnterpriseResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(EnterpriseResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static void ForceCheckIn_MethodProxy(EnterpriseResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.ForceCheckIn();
	}

	private static object GetFieldValue_MethodProxy(EnterpriseResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is EnterpriseResource target2))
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
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "ForceCheckIn":
			isVoid = true;
			CheckBlockedMethod("ForceCheckIn", proxyContext);
			ForceCheckIn_MethodProxy(target2, xmlargs, proxyContext);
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
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseResource enterpriseResource))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return enterpriseResource.Assignments;
		case "BaseCalendar":
			CheckBlockedGetProperty("BaseCalendar", proxyContext);
			return enterpriseResource.BaseCalendar;
		case "CanLevel":
			CheckBlockedGetProperty("CanLevel", proxyContext);
			return enterpriseResource.CanLevel;
		case "Code":
			CheckBlockedGetProperty("Code", proxyContext);
			return enterpriseResource.Code;
		case "CostAccrual":
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			return enterpriseResource.CostAccrual;
		case "CostCenter":
			CheckBlockedGetProperty("CostCenter", proxyContext);
			return enterpriseResource.CostCenter;
		case "CostRateTables":
			CheckBlockedGetProperty("CostRateTables", proxyContext);
			return enterpriseResource.CostRateTables;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return enterpriseResource.Created;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return enterpriseResource.CustomFields;
		case "DefaultAssignmentOwner":
			CheckBlockedGetProperty("DefaultAssignmentOwner", proxyContext);
			return enterpriseResource.DefaultAssignmentOwner;
		case "DefaultBookingType":
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			return enterpriseResource.DefaultBookingType;
		case "Email":
			CheckBlockedGetProperty("Email", proxyContext);
			return enterpriseResource.Email;
		case "Engagements":
			CheckBlockedGetProperty("Engagements", proxyContext);
			return enterpriseResource.Engagements;
		case "ExternalId":
			CheckBlockedGetProperty("ExternalId", proxyContext);
			return enterpriseResource.ExternalId;
		case "Group":
			CheckBlockedGetProperty("Group", proxyContext);
			return enterpriseResource.Group;
		case "HireDate":
			CheckBlockedGetProperty("HireDate", proxyContext);
			return enterpriseResource.HireDate;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return enterpriseResource.Id;
		case "Initials":
			CheckBlockedGetProperty("Initials", proxyContext);
			return enterpriseResource.Initials;
		case "IsActive":
			CheckBlockedGetProperty("IsActive", proxyContext);
			return enterpriseResource.IsActive;
		case "IsBudget":
			CheckBlockedGetProperty("IsBudget", proxyContext);
			return enterpriseResource.IsBudget;
		case "IsCheckedOut":
			CheckBlockedGetProperty("IsCheckedOut", proxyContext);
			return enterpriseResource.IsCheckedOut;
		case "IsGeneric":
			CheckBlockedGetProperty("IsGeneric", proxyContext);
			return enterpriseResource.IsGeneric;
		case "IsTeam":
			CheckBlockedGetProperty("IsTeam", proxyContext);
			return enterpriseResource.IsTeam;
		case "MaterialLabel":
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			return enterpriseResource.MaterialLabel;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return enterpriseResource.Modified;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return enterpriseResource.Name;
		case "UserPermissions":
			CheckBlockedGetProperty("UserPermissions", proxyContext);
			return enterpriseResource.Permissions;
		case "Phonetics":
			CheckBlockedGetProperty("Phonetics", proxyContext);
			return enterpriseResource.Phonetics;
		case "RequiresEngagements":
			CheckBlockedGetProperty("RequiresEngagements", proxyContext);
			return enterpriseResource.RequiresEngagements;
		case "ResourceCalendarExceptions":
			CheckBlockedGetProperty("ResourceCalendarExceptions", proxyContext);
			return enterpriseResource.ResourceCalendarExceptions;
		case "ResourceIdentifier":
			CheckBlockedGetProperty("ResourceIdentifier", proxyContext);
			return enterpriseResource.ResourceIdentifier;
		case "ResourceType":
			CheckBlockedGetProperty("ResourceType", proxyContext);
			return enterpriseResource.ResourceType;
		case "TerminationDate":
			CheckBlockedGetProperty("TerminationDate", proxyContext);
			return enterpriseResource.TerminationDate;
		case "TimesheetManager":
			CheckBlockedGetProperty("TimesheetManager", proxyContext);
			return enterpriseResource.TimesheetManager;
		case "User":
			CheckBlockedGetProperty("User", proxyContext);
			return enterpriseResource.User;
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
		if (!(target is EnterpriseResource enterpriseResource))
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
		case "BaseCalendar":
			CheckBlockedSetProperty("BaseCalendar", proxyContext);
			enterpriseResource.BaseCalendar = DataConverter.GetObject<Calendar>(node, proxyContext);
			break;
		case "CanLevel":
			CheckBlockedSetProperty("CanLevel", proxyContext);
			enterpriseResource.CanLevel = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Code":
			CheckBlockedSetProperty("Code", proxyContext);
			enterpriseResource.Code = DataConverter.ToString(node, proxyContext);
			break;
		case "CostAccrual":
			CheckBlockedSetProperty("CostAccrual", proxyContext);
			enterpriseResource.CostAccrual = DataConverter.ToEnum<AccrueAt>(node, proxyContext);
			break;
		case "CostCenter":
			CheckBlockedSetProperty("CostCenter", proxyContext);
			enterpriseResource.CostCenter = DataConverter.ToString(node, proxyContext);
			break;
		case "DefaultAssignmentOwner":
			CheckBlockedSetProperty("DefaultAssignmentOwner", proxyContext);
			enterpriseResource.DefaultAssignmentOwner = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "DefaultBookingType":
			CheckBlockedSetProperty("DefaultBookingType", proxyContext);
			enterpriseResource.DefaultBookingType = DataConverter.ToEnum<BookingType>(node, proxyContext);
			break;
		case "Email":
			CheckBlockedSetProperty("Email", proxyContext);
			enterpriseResource.Email = DataConverter.ToString(node, proxyContext);
			break;
		case "ExternalId":
			CheckBlockedSetProperty("ExternalId", proxyContext);
			enterpriseResource.ExternalId = DataConverter.ToString(node, proxyContext);
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			enterpriseResource.Group = DataConverter.ToString(node, proxyContext);
			break;
		case "HireDate":
			CheckBlockedSetProperty("HireDate", proxyContext);
			enterpriseResource.HireDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "Initials":
			CheckBlockedSetProperty("Initials", proxyContext);
			enterpriseResource.Initials = DataConverter.ToString(node, proxyContext);
			break;
		case "IsActive":
			CheckBlockedSetProperty("IsActive", proxyContext);
			enterpriseResource.IsActive = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "MaterialLabel":
			CheckBlockedSetProperty("MaterialLabel", proxyContext);
			enterpriseResource.MaterialLabel = DataConverter.ToString(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			enterpriseResource.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "Phonetics":
			CheckBlockedSetProperty("Phonetics", proxyContext);
			enterpriseResource.Phonetics = DataConverter.ToString(node, proxyContext);
			break;
		case "RequiresEngagements":
			CheckBlockedSetProperty("RequiresEngagements", proxyContext);
			enterpriseResource.RequiresEngagements = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "TerminationDate":
			CheckBlockedSetProperty("TerminationDate", proxyContext);
			enterpriseResource.TerminationDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "TimesheetManager":
			CheckBlockedSetProperty("TimesheetManager", proxyContext);
			enterpriseResource.TimesheetManager = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "User":
			CheckBlockedSetProperty("User", proxyContext);
			enterpriseResource.User = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override object GetStaticProperty(string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Self")
		{
			CheckBlockedGetProperty("Self", proxyContext);
			return EnterpriseResource.Self;
		}
		throw new ArgumentOutOfRangeException(propName);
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		if (!(target is EnterpriseResource enterpriseResource))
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
			WriteQueryResult(writer, enterpriseResource.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "BaseCalendar":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseCalendar", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.BaseCalendar, field.ObjectQuery, proxyContext);
			break;
		case "CanLevel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanLevel", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseResource.CanLevel, proxyContext);
			break;
		case "Code":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Code", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.Code, proxyContext);
			break;
		case "CostAccrual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, enterpriseResource.CostAccrual, proxyContext);
			break;
		case "CostCenter":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostCenter", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.CostCenter, proxyContext);
			break;
		case "CostRateTables":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostRateTables", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.CostRateTables, field.ObjectQuery, proxyContext);
			break;
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, enterpriseResource.Created, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "DefaultAssignmentOwner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultAssignmentOwner", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.DefaultAssignmentOwner, field.ObjectQuery, proxyContext);
			break;
		case "DefaultBookingType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, enterpriseResource.DefaultBookingType, proxyContext);
			break;
		case "Email":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Email", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.Email, proxyContext);
			break;
		case "Engagements":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Engagements", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.Engagements, field.ObjectQuery, proxyContext);
			break;
		case "ExternalId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExternalId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.ExternalId, proxyContext);
			break;
		case "Group":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Group", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.Group, proxyContext);
			break;
		case "HireDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HireDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, enterpriseResource.HireDate, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, enterpriseResource.Id, proxyContext);
			break;
		case "Initials":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Initials", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.Initials, proxyContext);
			break;
		case "IsActive":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsActive", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseResource.IsActive, proxyContext);
			break;
		case "IsBudget":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsBudget", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseResource.IsBudget, proxyContext);
			break;
		case "IsCheckedOut":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCheckedOut", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseResource.IsCheckedOut, proxyContext);
			break;
		case "IsGeneric":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsGeneric", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseResource.IsGeneric, proxyContext);
			break;
		case "IsTeam":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsTeam", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseResource.IsTeam, proxyContext);
			break;
		case "MaterialLabel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.MaterialLabel, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, enterpriseResource.Modified, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.Name, proxyContext);
			break;
		case "UserPermissions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserPermissions", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.Permissions, field.ObjectQuery, proxyContext);
			break;
		case "Phonetics":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Phonetics", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseResource.Phonetics, proxyContext);
			break;
		case "RequiresEngagements":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequiresEngagements", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseResource.RequiresEngagements, proxyContext);
			break;
		case "ResourceCalendarExceptions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourceCalendarExceptions", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.ResourceCalendarExceptions, field.ObjectQuery, proxyContext);
			break;
		case "ResourceIdentifier":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourceIdentifier", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, enterpriseResource.ResourceIdentifier, proxyContext);
			break;
		case "ResourceType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourceType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, enterpriseResource.ResourceType, proxyContext);
			break;
		case "TerminationDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TerminationDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, enterpriseResource.TerminationDate, proxyContext);
			break;
		case "TimesheetManager":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimesheetManager", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.TimesheetManager, field.ObjectQuery, proxyContext);
			break;
		case "User":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("User", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResource.User, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EnterpriseResource enterpriseResource)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CanLevel", proxyContext);
			writer.WriteName("CanLevel");
			proxyContext.BeginPerformanceMarker("CanLevel");
			DataConverter.WriteBoolean(writer, enterpriseResource.CanLevel, proxyContext);
			proxyContext.EndPerformanceMarker("CanLevel");
			CheckBlockedGetProperty("Code", proxyContext);
			writer.WriteName("Code");
			proxyContext.BeginPerformanceMarker("Code");
			DataConverter.WriteString(writer, enterpriseResource.Code, proxyContext);
			proxyContext.EndPerformanceMarker("Code");
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			writer.WriteName("CostAccrual");
			proxyContext.BeginPerformanceMarker("CostAccrual");
			DataConverter.WriteEnum(writer, enterpriseResource.CostAccrual, proxyContext);
			proxyContext.EndPerformanceMarker("CostAccrual");
			CheckBlockedGetProperty("CostCenter", proxyContext);
			writer.WriteName("CostCenter");
			proxyContext.BeginPerformanceMarker("CostCenter");
			DataConverter.WriteString(writer, enterpriseResource.CostCenter, proxyContext);
			proxyContext.EndPerformanceMarker("CostCenter");
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, enterpriseResource.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			writer.WriteName("DefaultBookingType");
			proxyContext.BeginPerformanceMarker("DefaultBookingType");
			DataConverter.WriteEnum(writer, enterpriseResource.DefaultBookingType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultBookingType");
			CheckBlockedGetProperty("Email", proxyContext);
			writer.WriteName("Email");
			proxyContext.BeginPerformanceMarker("Email");
			DataConverter.WriteString(writer, enterpriseResource.Email, proxyContext);
			proxyContext.EndPerformanceMarker("Email");
			CheckBlockedGetProperty("ExternalId", proxyContext);
			writer.WriteName("ExternalId");
			proxyContext.BeginPerformanceMarker("ExternalId");
			DataConverter.WriteString(writer, enterpriseResource.ExternalId, proxyContext);
			proxyContext.EndPerformanceMarker("ExternalId");
			CheckBlockedGetProperty("Group", proxyContext);
			writer.WriteName("Group");
			proxyContext.BeginPerformanceMarker("Group");
			DataConverter.WriteString(writer, enterpriseResource.Group, proxyContext);
			proxyContext.EndPerformanceMarker("Group");
			CheckBlockedGetProperty("HireDate", proxyContext);
			writer.WriteName("HireDate");
			proxyContext.BeginPerformanceMarker("HireDate");
			DataConverter.WriteDateTime(writer, enterpriseResource.HireDate, proxyContext);
			proxyContext.EndPerformanceMarker("HireDate");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, enterpriseResource.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Initials", proxyContext);
			writer.WriteName("Initials");
			proxyContext.BeginPerformanceMarker("Initials");
			DataConverter.WriteString(writer, enterpriseResource.Initials, proxyContext);
			proxyContext.EndPerformanceMarker("Initials");
			CheckBlockedGetProperty("IsActive", proxyContext);
			writer.WriteName("IsActive");
			proxyContext.BeginPerformanceMarker("IsActive");
			DataConverter.WriteBoolean(writer, enterpriseResource.IsActive, proxyContext);
			proxyContext.EndPerformanceMarker("IsActive");
			CheckBlockedGetProperty("IsBudget", proxyContext);
			writer.WriteName("IsBudget");
			proxyContext.BeginPerformanceMarker("IsBudget");
			DataConverter.WriteBoolean(writer, enterpriseResource.IsBudget, proxyContext);
			proxyContext.EndPerformanceMarker("IsBudget");
			CheckBlockedGetProperty("IsCheckedOut", proxyContext);
			writer.WriteName("IsCheckedOut");
			proxyContext.BeginPerformanceMarker("IsCheckedOut");
			DataConverter.WriteBoolean(writer, enterpriseResource.IsCheckedOut, proxyContext);
			proxyContext.EndPerformanceMarker("IsCheckedOut");
			CheckBlockedGetProperty("IsGeneric", proxyContext);
			writer.WriteName("IsGeneric");
			proxyContext.BeginPerformanceMarker("IsGeneric");
			DataConverter.WriteBoolean(writer, enterpriseResource.IsGeneric, proxyContext);
			proxyContext.EndPerformanceMarker("IsGeneric");
			CheckBlockedGetProperty("IsTeam", proxyContext);
			writer.WriteName("IsTeam");
			proxyContext.BeginPerformanceMarker("IsTeam");
			DataConverter.WriteBoolean(writer, enterpriseResource.IsTeam, proxyContext);
			proxyContext.EndPerformanceMarker("IsTeam");
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			writer.WriteName("MaterialLabel");
			proxyContext.BeginPerformanceMarker("MaterialLabel");
			DataConverter.WriteString(writer, enterpriseResource.MaterialLabel, proxyContext);
			proxyContext.EndPerformanceMarker("MaterialLabel");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, enterpriseResource.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, enterpriseResource.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Phonetics", proxyContext);
			writer.WriteName("Phonetics");
			proxyContext.BeginPerformanceMarker("Phonetics");
			DataConverter.WriteString(writer, enterpriseResource.Phonetics, proxyContext);
			proxyContext.EndPerformanceMarker("Phonetics");
			CheckBlockedGetProperty("RequiresEngagements", proxyContext);
			writer.WriteName("RequiresEngagements");
			proxyContext.BeginPerformanceMarker("RequiresEngagements");
			DataConverter.WriteBoolean(writer, enterpriseResource.RequiresEngagements, proxyContext);
			proxyContext.EndPerformanceMarker("RequiresEngagements");
			CheckBlockedGetProperty("ResourceIdentifier", proxyContext);
			writer.WriteName("ResourceIdentifier");
			proxyContext.BeginPerformanceMarker("ResourceIdentifier");
			DataConverter.WriteInt32(writer, enterpriseResource.ResourceIdentifier, proxyContext);
			proxyContext.EndPerformanceMarker("ResourceIdentifier");
			CheckBlockedGetProperty("ResourceType", proxyContext);
			writer.WriteName("ResourceType");
			proxyContext.BeginPerformanceMarker("ResourceType");
			DataConverter.WriteEnum(writer, enterpriseResource.ResourceType, proxyContext);
			proxyContext.EndPerformanceMarker("ResourceType");
			CheckBlockedGetProperty("TerminationDate", proxyContext);
			writer.WriteName("TerminationDate");
			proxyContext.BeginPerformanceMarker("TerminationDate");
			DataConverter.WriteDateTime(writer, enterpriseResource.TerminationDate, proxyContext);
			proxyContext.EndPerformanceMarker("TerminationDate");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is EnterpriseResource enterpriseResource))
		{
			return null;
		}
		return "44595418-8528-44db-9ac7-0af7ab33cd12:" + enterpriseResource.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is EnterpriseResource enterpriseResource))
		{
			return null;
		}
		return enterpriseResource.UrlPath;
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
		if (!(target is EnterpriseResource enterpriseResource))
		{
			return null;
		}
		return enterpriseResource.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is EnterpriseResource enterpriseResource))
		{
			return null;
		}
		return enterpriseResource.GetCustomFieldValue(fieldName);
	}

	private static void SetCustomFieldValue_MethodProxy(EnterpriseResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = argument.ConvertTo<object>();
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void Update_MethodProxy(EnterpriseResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(EnterpriseResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static void ForceCheckIn_MethodProxy(EnterpriseResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.ForceCheckIn();
	}

	private static object GetFieldValue_MethodProxy(EnterpriseResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is EnterpriseResource target2))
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
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "ForceCheckIn":
			isVoid = true;
			CheckBlockedMethod("ForceCheckIn", proxyContext);
			ForceCheckIn_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is EnterpriseResource enterpriseResource))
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
		case "BaseCalendar":
			CheckBlockedSetProperty("BaseCalendar", proxyContext);
			enterpriseResource.BaseCalendar = node.ConvertTo<Calendar>();
			break;
		case "CanLevel":
			CheckBlockedSetProperty("CanLevel", proxyContext);
			enterpriseResource.CanLevel = node.ConvertTo<bool>();
			break;
		case "Code":
			CheckBlockedSetProperty("Code", proxyContext);
			enterpriseResource.Code = node.ConvertTo<string>();
			break;
		case "CostAccrual":
			CheckBlockedSetProperty("CostAccrual", proxyContext);
			enterpriseResource.CostAccrual = node.ConvertTo<AccrueAt>();
			break;
		case "CostCenter":
			CheckBlockedSetProperty("CostCenter", proxyContext);
			enterpriseResource.CostCenter = node.ConvertTo<string>();
			break;
		case "DefaultAssignmentOwner":
			CheckBlockedSetProperty("DefaultAssignmentOwner", proxyContext);
			enterpriseResource.DefaultAssignmentOwner = node.ConvertTo<SPUser>();
			break;
		case "DefaultBookingType":
			CheckBlockedSetProperty("DefaultBookingType", proxyContext);
			enterpriseResource.DefaultBookingType = node.ConvertTo<BookingType>();
			break;
		case "Email":
			CheckBlockedSetProperty("Email", proxyContext);
			enterpriseResource.Email = node.ConvertTo<string>();
			break;
		case "ExternalId":
			CheckBlockedSetProperty("ExternalId", proxyContext);
			enterpriseResource.ExternalId = node.ConvertTo<string>();
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			enterpriseResource.Group = node.ConvertTo<string>();
			break;
		case "HireDate":
			CheckBlockedSetProperty("HireDate", proxyContext);
			enterpriseResource.HireDate = node.ConvertTo<DateTime>();
			break;
		case "Initials":
			CheckBlockedSetProperty("Initials", proxyContext);
			enterpriseResource.Initials = node.ConvertTo<string>();
			break;
		case "IsActive":
			CheckBlockedSetProperty("IsActive", proxyContext);
			enterpriseResource.IsActive = node.ConvertTo<bool>();
			break;
		case "MaterialLabel":
			CheckBlockedSetProperty("MaterialLabel", proxyContext);
			enterpriseResource.MaterialLabel = node.ConvertTo<string>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			enterpriseResource.Name = node.ConvertTo<string>();
			break;
		case "Phonetics":
			CheckBlockedSetProperty("Phonetics", proxyContext);
			enterpriseResource.Phonetics = node.ConvertTo<string>();
			break;
		case "RequiresEngagements":
			CheckBlockedSetProperty("RequiresEngagements", proxyContext);
			enterpriseResource.RequiresEngagements = node.ConvertTo<bool>();
			break;
		case "TerminationDate":
			CheckBlockedSetProperty("TerminationDate", proxyContext);
			enterpriseResource.TerminationDate = node.ConvertTo<DateTime>();
			break;
		case "TimesheetManager":
			CheckBlockedSetProperty("TimesheetManager", proxyContext);
			enterpriseResource.TimesheetManager = node.ConvertTo<SPUser>();
			break;
		case "User":
			CheckBlockedSetProperty("User", proxyContext);
			enterpriseResource.User = node.ConvertTo<SPUser>();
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
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteObject",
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
			Name = "ForceCheckIn",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ForceCheckIn",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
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
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "Update",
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
			PropertyType = typeof(StatusAssignmentCollection),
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
			Name = "BaseCalendar",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Calendar),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BaseCalendar",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanLevel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanLevel",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Code",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Code",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostAccrual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(AccrueAt),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = AccrueAt.NotSpecified,
			OriginalName = "CostAccrual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostCenter",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CostCenter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostRateTables",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResourceCostRateTableCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CostRateTables",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Created",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Created",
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
			Name = "DefaultAssignmentOwner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultAssignmentOwner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultBookingType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(BookingType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = BookingType.NotSpecified,
			OriginalName = "DefaultBookingType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Email",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Email",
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
			PropertyType = typeof(ResourceEngagementCollection),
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
			Name = "ExternalId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ExternalId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Group",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Group",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HireDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "HireDate",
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
			Name = "Initials",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Initials",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsActive",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsActive",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsBudget",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsBudget",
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
			Name = "IsGeneric",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsGeneric",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsTeam",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsTeam",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaterialLabel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MaterialLabel",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Modified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Modified",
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
			Name = "Phonetics",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Phonetics",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequiresEngagements",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RequiresEngagements",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResourceCalendarExceptions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CalendarExceptionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ResourceCalendarExceptions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResourceIdentifier",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ResourceIdentifier",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResourceType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResourceType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = EnterpriseResourceType.NotSpecified,
			OriginalName = "ResourceType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Self",
			IsStatic = true,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Self",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TerminationDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "TerminationDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimesheetManager",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TimesheetManager",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "User",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "User",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
