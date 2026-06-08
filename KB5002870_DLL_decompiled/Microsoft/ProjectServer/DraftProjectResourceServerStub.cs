using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(DraftProjectResource), TargetTypeId = "{7c605b45-1710-4752-822b-92d287a5265b}")]
internal class DraftProjectResourceServerStub : ProjectResourceServerStub
{
	private static string[] s_valueProperties = new string[17]
	{
		"CanLevel", "Code", "CostAccrual", "CostCenter", "CostPerUse", "DefaultBookingType", "Email", "Group", "Initials", "MaterialLabel",
		"MaximumCapacity", "Name", "OvertimeRate", "OvertimeRateUnits", "Phonetics", "StandardRate", "StandardRateUnits"
	};

	private static string[] s_refProperties = new string[2] { "Assignments", "DefaultAssignmentOwner" };

	private static Guid s_targetTypeId = new Guid("{7c605b45-1710-4752-822b-92d287a5265b}");

	protected override Type TargetType => typeof(DraftProjectResource);

	protected override Type TargetBaseType => typeof(ProjectResource);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.DraftProjectResource";

	protected override bool HasExpandoFields => true;

	protected override string PutUpdateMethodName => "RESTfulUpdate";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetCustomFieldValue_MethodProxy(DraftProjectResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = DataConverter.ToObject(argument, proxyContext);
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void RESTfulUpdate_MethodProxy(DraftProjectResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void DeleteObject_MethodProxy(DraftProjectResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(DraftProjectResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftProjectResource target2))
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
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is DraftProjectResource draftProjectResource))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return draftProjectResource.Assignments;
		case "CanLevel":
			CheckBlockedGetProperty("CanLevel", proxyContext);
			return draftProjectResource.CanLevel;
		case "Code":
			CheckBlockedGetProperty("Code", proxyContext);
			return draftProjectResource.Code;
		case "CostAccrual":
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			return draftProjectResource.CostAccrual;
		case "CostCenter":
			CheckBlockedGetProperty("CostCenter", proxyContext);
			return draftProjectResource.CostCenter;
		case "CostPerUse":
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			return draftProjectResource.CostPerUse;
		case "DefaultAssignmentOwner":
			CheckBlockedGetProperty("DefaultAssignmentOwner", proxyContext);
			return draftProjectResource.DefaultAssignmentOwner;
		case "DefaultBookingType":
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			return draftProjectResource.DefaultBookingType;
		case "Email":
			CheckBlockedGetProperty("Email", proxyContext);
			return draftProjectResource.Email;
		case "Group":
			CheckBlockedGetProperty("Group", proxyContext);
			return draftProjectResource.Group;
		case "Initials":
			CheckBlockedGetProperty("Initials", proxyContext);
			return draftProjectResource.Initials;
		case "MaterialLabel":
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			return draftProjectResource.MaterialLabel;
		case "MaximumCapacity":
			CheckBlockedGetProperty("MaximumCapacity", proxyContext);
			return draftProjectResource.MaximumCapacity;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return draftProjectResource.Name;
		case "OvertimeRate":
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			return draftProjectResource.OvertimeRate;
		case "OvertimeRateUnits":
			CheckBlockedGetProperty("OvertimeRateUnits", proxyContext);
			return draftProjectResource.OvertimeRateUnits;
		case "Phonetics":
			CheckBlockedGetProperty("Phonetics", proxyContext);
			return draftProjectResource.Phonetics;
		case "StandardRate":
			CheckBlockedGetProperty("StandardRate", proxyContext);
			return draftProjectResource.StandardRate;
		case "StandardRateUnits":
			CheckBlockedGetProperty("StandardRateUnits", proxyContext);
			return draftProjectResource.StandardRateUnits;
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
		if (!(target is DraftProjectResource draftProjectResource))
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
		case "CanLevel":
			CheckBlockedSetProperty("CanLevel", proxyContext);
			draftProjectResource.CanLevel = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Code":
			CheckBlockedSetProperty("Code", proxyContext);
			draftProjectResource.Code = DataConverter.ToString(node, proxyContext);
			break;
		case "CostAccrual":
			CheckBlockedSetProperty("CostAccrual", proxyContext);
			draftProjectResource.CostAccrual = DataConverter.ToEnum<AccrueAt>(node, proxyContext);
			break;
		case "CostCenter":
			CheckBlockedSetProperty("CostCenter", proxyContext);
			draftProjectResource.CostCenter = DataConverter.ToString(node, proxyContext);
			break;
		case "CostPerUse":
			CheckBlockedSetProperty("CostPerUse", proxyContext);
			draftProjectResource.CostPerUse = DataConverter.ToDouble(node, proxyContext);
			break;
		case "DefaultAssignmentOwner":
			CheckBlockedSetProperty("DefaultAssignmentOwner", proxyContext);
			draftProjectResource.DefaultAssignmentOwner = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "DefaultBookingType":
			CheckBlockedSetProperty("DefaultBookingType", proxyContext);
			draftProjectResource.DefaultBookingType = DataConverter.ToEnum<BookingType>(node, proxyContext);
			break;
		case "Email":
			CheckBlockedSetProperty("Email", proxyContext);
			draftProjectResource.Email = DataConverter.ToString(node, proxyContext);
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			draftProjectResource.Group = DataConverter.ToString(node, proxyContext);
			break;
		case "Initials":
			CheckBlockedSetProperty("Initials", proxyContext);
			draftProjectResource.Initials = DataConverter.ToString(node, proxyContext);
			break;
		case "MaterialLabel":
			CheckBlockedSetProperty("MaterialLabel", proxyContext);
			draftProjectResource.MaterialLabel = DataConverter.ToString(node, proxyContext);
			break;
		case "MaximumCapacity":
			CheckBlockedSetProperty("MaximumCapacity", proxyContext);
			draftProjectResource.MaximumCapacity = DataConverter.ToDouble(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			draftProjectResource.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "OvertimeRate":
			CheckBlockedSetProperty("OvertimeRate", proxyContext);
			draftProjectResource.OvertimeRate = DataConverter.ToDouble(node, proxyContext);
			break;
		case "OvertimeRateUnits":
			CheckBlockedSetProperty("OvertimeRateUnits", proxyContext);
			draftProjectResource.OvertimeRateUnits = DataConverter.ToEnum<Resource.OvertimeRateFormat>(node, proxyContext);
			break;
		case "Phonetics":
			CheckBlockedSetProperty("Phonetics", proxyContext);
			draftProjectResource.Phonetics = DataConverter.ToString(node, proxyContext);
			break;
		case "StandardRate":
			CheckBlockedSetProperty("StandardRate", proxyContext);
			draftProjectResource.StandardRate = DataConverter.ToDouble(node, proxyContext);
			break;
		case "StandardRateUnits":
			CheckBlockedSetProperty("StandardRateUnits", proxyContext);
			draftProjectResource.StandardRateUnits = DataConverter.ToEnum<Resource.StandardRateFormat>(node, proxyContext);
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		if (!(target is DraftProjectResource draftProjectResource))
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
			WriteQueryResult(writer, draftProjectResource.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "CanLevel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanLevel", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftProjectResource.CanLevel, proxyContext);
			break;
		case "Code":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Code", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.Code, proxyContext);
			break;
		case "CostAccrual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProjectResource.CostAccrual, proxyContext);
			break;
		case "CostCenter":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostCenter", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.CostCenter, proxyContext);
			break;
		case "CostPerUse":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftProjectResource.CostPerUse, proxyContext);
			break;
		case "DefaultAssignmentOwner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultAssignmentOwner", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftProjectResource.DefaultAssignmentOwner, field.ObjectQuery, proxyContext);
			break;
		case "DefaultBookingType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProjectResource.DefaultBookingType, proxyContext);
			break;
		case "Email":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Email", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.Email, proxyContext);
			break;
		case "Group":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Group", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.Group, proxyContext);
			break;
		case "Initials":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Initials", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.Initials, proxyContext);
			break;
		case "MaterialLabel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.MaterialLabel, proxyContext);
			break;
		case "MaximumCapacity":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaximumCapacity", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftProjectResource.MaximumCapacity, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.Name, proxyContext);
			break;
		case "OvertimeRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftProjectResource.OvertimeRate, proxyContext);
			break;
		case "OvertimeRateUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeRateUnits", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProjectResource.OvertimeRateUnits, proxyContext);
			break;
		case "Phonetics":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Phonetics", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftProjectResource.Phonetics, proxyContext);
			break;
		case "StandardRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StandardRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftProjectResource.StandardRate, proxyContext);
			break;
		case "StandardRateUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StandardRateUnits", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftProjectResource.StandardRateUnits, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is DraftProjectResource draftProjectResource)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CanLevel", proxyContext);
			writer.WriteName("CanLevel");
			proxyContext.BeginPerformanceMarker("CanLevel");
			DataConverter.WriteBoolean(writer, draftProjectResource.CanLevel, proxyContext);
			proxyContext.EndPerformanceMarker("CanLevel");
			CheckBlockedGetProperty("Code", proxyContext);
			writer.WriteName("Code");
			proxyContext.BeginPerformanceMarker("Code");
			DataConverter.WriteString(writer, draftProjectResource.Code, proxyContext);
			proxyContext.EndPerformanceMarker("Code");
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			writer.WriteName("CostAccrual");
			proxyContext.BeginPerformanceMarker("CostAccrual");
			DataConverter.WriteEnum(writer, draftProjectResource.CostAccrual, proxyContext);
			proxyContext.EndPerformanceMarker("CostAccrual");
			CheckBlockedGetProperty("CostCenter", proxyContext);
			writer.WriteName("CostCenter");
			proxyContext.BeginPerformanceMarker("CostCenter");
			DataConverter.WriteString(writer, draftProjectResource.CostCenter, proxyContext);
			proxyContext.EndPerformanceMarker("CostCenter");
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			writer.WriteName("CostPerUse");
			proxyContext.BeginPerformanceMarker("CostPerUse");
			DataConverter.WriteDouble(writer, draftProjectResource.CostPerUse, proxyContext);
			proxyContext.EndPerformanceMarker("CostPerUse");
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			writer.WriteName("DefaultBookingType");
			proxyContext.BeginPerformanceMarker("DefaultBookingType");
			DataConverter.WriteEnum(writer, draftProjectResource.DefaultBookingType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultBookingType");
			CheckBlockedGetProperty("Email", proxyContext);
			writer.WriteName("Email");
			proxyContext.BeginPerformanceMarker("Email");
			DataConverter.WriteString(writer, draftProjectResource.Email, proxyContext);
			proxyContext.EndPerformanceMarker("Email");
			CheckBlockedGetProperty("Group", proxyContext);
			writer.WriteName("Group");
			proxyContext.BeginPerformanceMarker("Group");
			DataConverter.WriteString(writer, draftProjectResource.Group, proxyContext);
			proxyContext.EndPerformanceMarker("Group");
			CheckBlockedGetProperty("Initials", proxyContext);
			writer.WriteName("Initials");
			proxyContext.BeginPerformanceMarker("Initials");
			DataConverter.WriteString(writer, draftProjectResource.Initials, proxyContext);
			proxyContext.EndPerformanceMarker("Initials");
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			writer.WriteName("MaterialLabel");
			proxyContext.BeginPerformanceMarker("MaterialLabel");
			DataConverter.WriteString(writer, draftProjectResource.MaterialLabel, proxyContext);
			proxyContext.EndPerformanceMarker("MaterialLabel");
			CheckBlockedGetProperty("MaximumCapacity", proxyContext);
			writer.WriteName("MaximumCapacity");
			proxyContext.BeginPerformanceMarker("MaximumCapacity");
			DataConverter.WriteDouble(writer, draftProjectResource.MaximumCapacity, proxyContext);
			proxyContext.EndPerformanceMarker("MaximumCapacity");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, draftProjectResource.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			writer.WriteName("OvertimeRate");
			proxyContext.BeginPerformanceMarker("OvertimeRate");
			DataConverter.WriteDouble(writer, draftProjectResource.OvertimeRate, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeRate");
			CheckBlockedGetProperty("OvertimeRateUnits", proxyContext);
			writer.WriteName("OvertimeRateUnits");
			proxyContext.BeginPerformanceMarker("OvertimeRateUnits");
			DataConverter.WriteEnum(writer, draftProjectResource.OvertimeRateUnits, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeRateUnits");
			CheckBlockedGetProperty("Phonetics", proxyContext);
			writer.WriteName("Phonetics");
			proxyContext.BeginPerformanceMarker("Phonetics");
			DataConverter.WriteString(writer, draftProjectResource.Phonetics, proxyContext);
			proxyContext.EndPerformanceMarker("Phonetics");
			CheckBlockedGetProperty("StandardRate", proxyContext);
			writer.WriteName("StandardRate");
			proxyContext.BeginPerformanceMarker("StandardRate");
			DataConverter.WriteDouble(writer, draftProjectResource.StandardRate, proxyContext);
			proxyContext.EndPerformanceMarker("StandardRate");
			CheckBlockedGetProperty("StandardRateUnits", proxyContext);
			writer.WriteName("StandardRateUnits");
			proxyContext.BeginPerformanceMarker("StandardRateUnits");
			DataConverter.WriteEnum(writer, draftProjectResource.StandardRateUnits, proxyContext);
			proxyContext.EndPerformanceMarker("StandardRateUnits");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is DraftProjectResource draftProjectResource))
		{
			return null;
		}
		return "74d0d979-0e6b-41a9-a8e5-1dfa14395f75:" + draftProjectResource.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is DraftProjectResource draftProjectResource))
		{
			return null;
		}
		return draftProjectResource.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is DraftProjectResource draftProjectResource))
		{
			return null;
		}
		return draftProjectResource.ObjectVersion;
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
		if (!(target is DraftProjectResource draftProjectResource))
		{
			return null;
		}
		return draftProjectResource.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is DraftProjectResource draftProjectResource))
		{
			return null;
		}
		return draftProjectResource.GetCustomFieldValue(fieldName);
	}

	private static void SetCustomFieldValue_MethodProxy(DraftProjectResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = argument.ConvertTo<object>();
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void RESTfulUpdate_MethodProxy(DraftProjectResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void DeleteObject_MethodProxy(DraftProjectResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(DraftProjectResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftProjectResource target2))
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
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is DraftProjectResource draftProjectResource))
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
		case "CanLevel":
			CheckBlockedSetProperty("CanLevel", proxyContext);
			draftProjectResource.CanLevel = node.ConvertTo<bool>();
			break;
		case "Code":
			CheckBlockedSetProperty("Code", proxyContext);
			draftProjectResource.Code = node.ConvertTo<string>();
			break;
		case "CostAccrual":
			CheckBlockedSetProperty("CostAccrual", proxyContext);
			draftProjectResource.CostAccrual = node.ConvertTo<AccrueAt>();
			break;
		case "CostCenter":
			CheckBlockedSetProperty("CostCenter", proxyContext);
			draftProjectResource.CostCenter = node.ConvertTo<string>();
			break;
		case "CostPerUse":
			CheckBlockedSetProperty("CostPerUse", proxyContext);
			draftProjectResource.CostPerUse = node.ConvertTo<double>();
			break;
		case "DefaultAssignmentOwner":
			CheckBlockedSetProperty("DefaultAssignmentOwner", proxyContext);
			draftProjectResource.DefaultAssignmentOwner = node.ConvertTo<SPUser>();
			break;
		case "DefaultBookingType":
			CheckBlockedSetProperty("DefaultBookingType", proxyContext);
			draftProjectResource.DefaultBookingType = node.ConvertTo<BookingType>();
			break;
		case "Email":
			CheckBlockedSetProperty("Email", proxyContext);
			draftProjectResource.Email = node.ConvertTo<string>();
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			draftProjectResource.Group = node.ConvertTo<string>();
			break;
		case "Initials":
			CheckBlockedSetProperty("Initials", proxyContext);
			draftProjectResource.Initials = node.ConvertTo<string>();
			break;
		case "MaterialLabel":
			CheckBlockedSetProperty("MaterialLabel", proxyContext);
			draftProjectResource.MaterialLabel = node.ConvertTo<string>();
			break;
		case "MaximumCapacity":
			CheckBlockedSetProperty("MaximumCapacity", proxyContext);
			draftProjectResource.MaximumCapacity = node.ConvertTo<double>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			draftProjectResource.Name = node.ConvertTo<string>();
			break;
		case "OvertimeRate":
			CheckBlockedSetProperty("OvertimeRate", proxyContext);
			draftProjectResource.OvertimeRate = node.ConvertTo<double>();
			break;
		case "OvertimeRateUnits":
			CheckBlockedSetProperty("OvertimeRateUnits", proxyContext);
			draftProjectResource.OvertimeRateUnits = node.ConvertTo<Resource.OvertimeRateFormat>();
			break;
		case "Phonetics":
			CheckBlockedSetProperty("Phonetics", proxyContext);
			draftProjectResource.Phonetics = node.ConvertTo<string>();
			break;
		case "StandardRate":
			CheckBlockedSetProperty("StandardRate", proxyContext);
			draftProjectResource.StandardRate = node.ConvertTo<double>();
			break;
		case "StandardRateUnits":
			CheckBlockedSetProperty("StandardRateUnits", proxyContext);
			draftProjectResource.StandardRateUnits = node.ConvertTo<Resource.StandardRateFormat>();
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
			Name = "CostPerUse",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CostPerUse",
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
			Name = "MaximumCapacity",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "MaximumCapacity",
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
			Name = "OvertimeRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "OvertimeRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeRateUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Resource.OvertimeRateFormat),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Resource.OvertimeRateFormat)0,
			OriginalName = "OvertimeRateUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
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
			Name = "StandardRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "StandardRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StandardRateUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Resource.StandardRateFormat),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Resource.StandardRateFormat)0,
			OriginalName = "StandardRateUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
