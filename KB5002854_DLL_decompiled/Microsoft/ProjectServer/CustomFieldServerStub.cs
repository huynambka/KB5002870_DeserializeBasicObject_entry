using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(CustomField), TargetTypeId = "{02ae9608-fbbc-43bc-8576-dc07dcf4c8d5}")]
internal class CustomFieldServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[22]
	{
		"AppAlternateId", "DepartmentId", "Description", "EntityTypeId", "FieldType", "Formula", "GraphicalIndicatorNonSummary", "GraphicalIndicatorProjectSummary", "GraphicalIndicatorSummary", "Id",
		"InternalName", "IsEditableInVisibility", "IsMultilineText", "IsRequired", "IsWorkflowControlled", "LookupAllowMultiSelect", "LookupDefaultValue", "LookupTableId", "Name", "RollsDownToAssignments",
		"RollupType", "ShowToolTip"
	};

	private static string[] s_refProperties = new string[3] { "EntityType", "LookupEntries", "LookupTable" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[2] { "EntityTypeId", "LookupTableId" };

	private static Guid s_targetTypeId = new Guid("{02ae9608-fbbc-43bc-8576-dc07dcf4c8d5}");

	protected override Type TargetType => typeof(CustomField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.CustomField";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(CustomField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(CustomField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CustomField target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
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
		if (!(target is CustomField customField))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AppAlternateId":
			CheckBlockedGetProperty("AppAlternateId", proxyContext);
			return customField.AppAlternateId;
		case "DepartmentId":
			CheckBlockedGetProperty("DepartmentId", proxyContext);
			return customField.DepartmentId;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return customField.Description;
		case "EntityType":
			CheckBlockedGetProperty("EntityType", proxyContext);
			return customField.EntityType;
		case "EntityTypeId":
			CheckBlockedGetProperty("EntityTypeId", proxyContext);
			return customField.EntityTypeId;
		case "FieldType":
			CheckBlockedGetProperty("FieldType", proxyContext);
			return customField.FieldType;
		case "Formula":
			CheckBlockedGetProperty("Formula", proxyContext);
			return customField.Formula;
		case "GraphicalIndicatorNonSummary":
			CheckBlockedGetProperty("GraphicalIndicatorNonSummary", proxyContext);
			return customField.GraphicalIndicatorNonSummary;
		case "GraphicalIndicatorProjectSummary":
			CheckBlockedGetProperty("GraphicalIndicatorProjectSummary", proxyContext);
			return customField.GraphicalIndicatorProjectSummary;
		case "GraphicalIndicatorSummary":
			CheckBlockedGetProperty("GraphicalIndicatorSummary", proxyContext);
			return customField.GraphicalIndicatorSummary;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return customField.Id;
		case "InternalName":
			CheckBlockedGetProperty("InternalName", proxyContext);
			return customField.InternalName;
		case "IsEditableInVisibility":
			CheckBlockedGetProperty("IsEditableInVisibility", proxyContext);
			return customField.IsEditableInVisibility;
		case "IsMultilineText":
			CheckBlockedGetProperty("IsMultilineText", proxyContext);
			return customField.IsMultilineText;
		case "IsRequired":
			CheckBlockedGetProperty("IsRequired", proxyContext);
			return customField.IsRequired;
		case "IsWorkflowControlled":
			CheckBlockedGetProperty("IsWorkflowControlled", proxyContext);
			return customField.IsWorkflowControlled;
		case "LookupAllowMultiSelect":
			CheckBlockedGetProperty("LookupAllowMultiSelect", proxyContext);
			return customField.LookupAllowMultiSelect;
		case "LookupDefaultValue":
			CheckBlockedGetProperty("LookupDefaultValue", proxyContext);
			return customField.LookupDefaultValue;
		case "LookupEntries":
			CheckBlockedGetProperty("LookupEntries", proxyContext);
			return customField.LookupEntries;
		case "LookupTable":
			CheckBlockedGetProperty("LookupTable", proxyContext);
			return customField.LookupTable;
		case "LookupTableId":
			CheckBlockedGetProperty("LookupTableId", proxyContext);
			return customField.LookupTableId;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return customField.Name;
		case "RollsDownToAssignments":
			CheckBlockedGetProperty("RollsDownToAssignments", proxyContext);
			return customField.RollsDownToAssignments;
		case "RollupType":
			CheckBlockedGetProperty("RollupType", proxyContext);
			return customField.RollupType;
		case "ShowToolTip":
			CheckBlockedGetProperty("ShowToolTip", proxyContext);
			return customField.ShowToolTip;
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
		if (!(target is CustomField customField))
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
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			customField.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Formula":
			CheckBlockedSetProperty("Formula", proxyContext);
			customField.Formula = DataConverter.ToString(node, proxyContext);
			break;
		case "GraphicalIndicatorNonSummary":
			CheckBlockedSetProperty("GraphicalIndicatorNonSummary", proxyContext);
			customField.GraphicalIndicatorNonSummary = DataConverter.ToString(node, proxyContext);
			break;
		case "GraphicalIndicatorProjectSummary":
			CheckBlockedSetProperty("GraphicalIndicatorProjectSummary", proxyContext);
			customField.GraphicalIndicatorProjectSummary = DataConverter.ToString(node, proxyContext);
			break;
		case "GraphicalIndicatorSummary":
			CheckBlockedSetProperty("GraphicalIndicatorSummary", proxyContext);
			customField.GraphicalIndicatorSummary = DataConverter.ToString(node, proxyContext);
			break;
		case "IsEditableInVisibility":
			CheckBlockedSetProperty("IsEditableInVisibility", proxyContext);
			customField.IsEditableInVisibility = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsMultilineText":
			CheckBlockedSetProperty("IsMultilineText", proxyContext);
			customField.IsMultilineText = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsRequired":
			CheckBlockedSetProperty("IsRequired", proxyContext);
			customField.IsRequired = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsWorkflowControlled":
			CheckBlockedSetProperty("IsWorkflowControlled", proxyContext);
			customField.IsWorkflowControlled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "LookupDefaultValue":
			CheckBlockedSetProperty("LookupDefaultValue", proxyContext);
			customField.LookupDefaultValue = DataConverter.ToGuid(node, proxyContext);
			break;
		case "LookupTable":
			CheckBlockedSetProperty("LookupTable", proxyContext);
			customField.LookupTable = DataConverter.GetObject<LookupTable>(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			customField.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "RollsDownToAssignments":
			CheckBlockedSetProperty("RollsDownToAssignments", proxyContext);
			customField.RollsDownToAssignments = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "RollupType":
			CheckBlockedSetProperty("RollupType", proxyContext);
			customField.RollupType = DataConverter.ToEnum<CustomFieldRollupType>(node, proxyContext);
			break;
		case "ShowToolTip":
			CheckBlockedSetProperty("ShowToolTip", proxyContext);
			customField.ShowToolTip = DataConverter.ToBoolean(node, proxyContext);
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
		if (!(target is CustomField customField))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AppAlternateId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppAlternateId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, customField.AppAlternateId, proxyContext);
			break;
		case "DepartmentId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DepartmentId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, customField.DepartmentId, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, customField.Description, proxyContext);
			break;
		case "EntityType":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntityType", proxyContext);
			flag = true;
			WriteQueryResult(writer, customField.EntityType, field.ObjectQuery, proxyContext);
			break;
		case "EntityTypeId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntityTypeId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, customField.EntityTypeId, proxyContext);
			break;
		case "FieldType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, customField.FieldType, proxyContext);
			break;
		case "Formula":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Formula", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, customField.Formula, proxyContext);
			break;
		case "GraphicalIndicatorNonSummary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GraphicalIndicatorNonSummary", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, customField.GraphicalIndicatorNonSummary, proxyContext);
			break;
		case "GraphicalIndicatorProjectSummary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GraphicalIndicatorProjectSummary", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, customField.GraphicalIndicatorProjectSummary, proxyContext);
			break;
		case "GraphicalIndicatorSummary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GraphicalIndicatorSummary", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, customField.GraphicalIndicatorSummary, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, customField.Id, proxyContext);
			break;
		case "InternalName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InternalName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, customField.InternalName, proxyContext);
			break;
		case "IsEditableInVisibility":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsEditableInVisibility", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, customField.IsEditableInVisibility, proxyContext);
			break;
		case "IsMultilineText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMultilineText", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, customField.IsMultilineText, proxyContext);
			break;
		case "IsRequired":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsRequired", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, customField.IsRequired, proxyContext);
			break;
		case "IsWorkflowControlled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsWorkflowControlled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, customField.IsWorkflowControlled, proxyContext);
			break;
		case "LookupAllowMultiSelect":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupAllowMultiSelect", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, customField.LookupAllowMultiSelect, proxyContext);
			break;
		case "LookupDefaultValue":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupDefaultValue", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, customField.LookupDefaultValue, proxyContext);
			break;
		case "LookupEntries":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupEntries", proxyContext);
			flag = true;
			WriteQueryResult(writer, customField.LookupEntries, field.ObjectQuery, proxyContext);
			break;
		case "LookupTable":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupTable", proxyContext);
			flag = true;
			WriteQueryResult(writer, customField.LookupTable, field.ObjectQuery, proxyContext);
			break;
		case "LookupTableId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupTableId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, customField.LookupTableId, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, customField.Name, proxyContext);
			break;
		case "RollsDownToAssignments":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RollsDownToAssignments", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, customField.RollsDownToAssignments, proxyContext);
			break;
		case "RollupType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RollupType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, customField.RollupType, proxyContext);
			break;
		case "ShowToolTip":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowToolTip", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, customField.ShowToolTip, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is CustomField customField)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AppAlternateId", proxyContext);
			writer.WriteName("AppAlternateId");
			proxyContext.BeginPerformanceMarker("AppAlternateId");
			DataConverter.WriteGuid(writer, customField.AppAlternateId, proxyContext);
			proxyContext.EndPerformanceMarker("AppAlternateId");
			CheckBlockedGetProperty("DepartmentId", proxyContext);
			writer.WriteName("DepartmentId");
			proxyContext.BeginPerformanceMarker("DepartmentId");
			DataConverter.WriteGuid(writer, customField.DepartmentId, proxyContext);
			proxyContext.EndPerformanceMarker("DepartmentId");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, customField.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("FieldType", proxyContext);
			writer.WriteName("FieldType");
			proxyContext.BeginPerformanceMarker("FieldType");
			DataConverter.WriteEnum(writer, customField.FieldType, proxyContext);
			proxyContext.EndPerformanceMarker("FieldType");
			CheckBlockedGetProperty("Formula", proxyContext);
			writer.WriteName("Formula");
			proxyContext.BeginPerformanceMarker("Formula");
			DataConverter.WriteString(writer, customField.Formula, proxyContext);
			proxyContext.EndPerformanceMarker("Formula");
			CheckBlockedGetProperty("GraphicalIndicatorNonSummary", proxyContext);
			writer.WriteName("GraphicalIndicatorNonSummary");
			proxyContext.BeginPerformanceMarker("GraphicalIndicatorNonSummary");
			DataConverter.WriteString(writer, customField.GraphicalIndicatorNonSummary, proxyContext);
			proxyContext.EndPerformanceMarker("GraphicalIndicatorNonSummary");
			CheckBlockedGetProperty("GraphicalIndicatorProjectSummary", proxyContext);
			writer.WriteName("GraphicalIndicatorProjectSummary");
			proxyContext.BeginPerformanceMarker("GraphicalIndicatorProjectSummary");
			DataConverter.WriteString(writer, customField.GraphicalIndicatorProjectSummary, proxyContext);
			proxyContext.EndPerformanceMarker("GraphicalIndicatorProjectSummary");
			CheckBlockedGetProperty("GraphicalIndicatorSummary", proxyContext);
			writer.WriteName("GraphicalIndicatorSummary");
			proxyContext.BeginPerformanceMarker("GraphicalIndicatorSummary");
			DataConverter.WriteString(writer, customField.GraphicalIndicatorSummary, proxyContext);
			proxyContext.EndPerformanceMarker("GraphicalIndicatorSummary");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, customField.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("InternalName", proxyContext);
			writer.WriteName("InternalName");
			proxyContext.BeginPerformanceMarker("InternalName");
			DataConverter.WriteString(writer, customField.InternalName, proxyContext);
			proxyContext.EndPerformanceMarker("InternalName");
			CheckBlockedGetProperty("IsEditableInVisibility", proxyContext);
			writer.WriteName("IsEditableInVisibility");
			proxyContext.BeginPerformanceMarker("IsEditableInVisibility");
			DataConverter.WriteBoolean(writer, customField.IsEditableInVisibility, proxyContext);
			proxyContext.EndPerformanceMarker("IsEditableInVisibility");
			CheckBlockedGetProperty("IsMultilineText", proxyContext);
			writer.WriteName("IsMultilineText");
			proxyContext.BeginPerformanceMarker("IsMultilineText");
			DataConverter.WriteBoolean(writer, customField.IsMultilineText, proxyContext);
			proxyContext.EndPerformanceMarker("IsMultilineText");
			CheckBlockedGetProperty("IsRequired", proxyContext);
			writer.WriteName("IsRequired");
			proxyContext.BeginPerformanceMarker("IsRequired");
			DataConverter.WriteBoolean(writer, customField.IsRequired, proxyContext);
			proxyContext.EndPerformanceMarker("IsRequired");
			CheckBlockedGetProperty("IsWorkflowControlled", proxyContext);
			writer.WriteName("IsWorkflowControlled");
			proxyContext.BeginPerformanceMarker("IsWorkflowControlled");
			DataConverter.WriteBoolean(writer, customField.IsWorkflowControlled, proxyContext);
			proxyContext.EndPerformanceMarker("IsWorkflowControlled");
			CheckBlockedGetProperty("LookupAllowMultiSelect", proxyContext);
			writer.WriteName("LookupAllowMultiSelect");
			proxyContext.BeginPerformanceMarker("LookupAllowMultiSelect");
			DataConverter.WriteBoolean(writer, customField.LookupAllowMultiSelect, proxyContext);
			proxyContext.EndPerformanceMarker("LookupAllowMultiSelect");
			CheckBlockedGetProperty("LookupDefaultValue", proxyContext);
			writer.WriteName("LookupDefaultValue");
			proxyContext.BeginPerformanceMarker("LookupDefaultValue");
			DataConverter.WriteGuid(writer, customField.LookupDefaultValue, proxyContext);
			proxyContext.EndPerformanceMarker("LookupDefaultValue");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, customField.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("RollsDownToAssignments", proxyContext);
			writer.WriteName("RollsDownToAssignments");
			proxyContext.BeginPerformanceMarker("RollsDownToAssignments");
			DataConverter.WriteBoolean(writer, customField.RollsDownToAssignments, proxyContext);
			proxyContext.EndPerformanceMarker("RollsDownToAssignments");
			CheckBlockedGetProperty("RollupType", proxyContext);
			writer.WriteName("RollupType");
			proxyContext.BeginPerformanceMarker("RollupType");
			DataConverter.WriteEnum(writer, customField.RollupType, proxyContext);
			proxyContext.EndPerformanceMarker("RollupType");
			CheckBlockedGetProperty("ShowToolTip", proxyContext);
			writer.WriteName("ShowToolTip");
			proxyContext.BeginPerformanceMarker("ShowToolTip");
			DataConverter.WriteBoolean(writer, customField.ShowToolTip, proxyContext);
			proxyContext.EndPerformanceMarker("ShowToolTip");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is CustomField customField))
		{
			return null;
		}
		return "91c02122-5355-4f3e-a9ce-06f6dab08510:" + customField.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is CustomField customField))
		{
			return null;
		}
		return customField.UrlPath;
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

	private static void Update_MethodProxy(CustomField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(CustomField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is CustomField target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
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
		if (!(target is CustomField customField))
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
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			customField.Description = node.ConvertTo<string>();
			break;
		case "Formula":
			CheckBlockedSetProperty("Formula", proxyContext);
			customField.Formula = node.ConvertTo<string>();
			break;
		case "GraphicalIndicatorNonSummary":
			CheckBlockedSetProperty("GraphicalIndicatorNonSummary", proxyContext);
			customField.GraphicalIndicatorNonSummary = node.ConvertTo<string>();
			break;
		case "GraphicalIndicatorProjectSummary":
			CheckBlockedSetProperty("GraphicalIndicatorProjectSummary", proxyContext);
			customField.GraphicalIndicatorProjectSummary = node.ConvertTo<string>();
			break;
		case "GraphicalIndicatorSummary":
			CheckBlockedSetProperty("GraphicalIndicatorSummary", proxyContext);
			customField.GraphicalIndicatorSummary = node.ConvertTo<string>();
			break;
		case "IsEditableInVisibility":
			CheckBlockedSetProperty("IsEditableInVisibility", proxyContext);
			customField.IsEditableInVisibility = node.ConvertTo<bool>();
			break;
		case "IsMultilineText":
			CheckBlockedSetProperty("IsMultilineText", proxyContext);
			customField.IsMultilineText = node.ConvertTo<bool>();
			break;
		case "IsRequired":
			CheckBlockedSetProperty("IsRequired", proxyContext);
			customField.IsRequired = node.ConvertTo<bool>();
			break;
		case "IsWorkflowControlled":
			CheckBlockedSetProperty("IsWorkflowControlled", proxyContext);
			customField.IsWorkflowControlled = node.ConvertTo<bool>();
			break;
		case "LookupDefaultValue":
			CheckBlockedSetProperty("LookupDefaultValue", proxyContext);
			customField.LookupDefaultValue = node.ConvertTo<Guid>();
			break;
		case "LookupTable":
			CheckBlockedSetProperty("LookupTable", proxyContext);
			customField.LookupTable = node.ConvertTo<LookupTable>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			customField.Name = node.ConvertTo<string>();
			break;
		case "RollsDownToAssignments":
			CheckBlockedSetProperty("RollsDownToAssignments", proxyContext);
			customField.RollsDownToAssignments = node.ConvertTo<bool>();
			break;
		case "RollupType":
			CheckBlockedSetProperty("RollupType", proxyContext);
			customField.RollupType = node.ConvertTo<CustomFieldRollupType>();
			break;
		case "ShowToolTip":
			CheckBlockedSetProperty("ShowToolTip", proxyContext);
			customField.ShowToolTip = node.ConvertTo<bool>();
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
			Name = "AppAlternateId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "AppAlternateId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DepartmentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "DepartmentId",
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
			Name = "EntityType",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Entity),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EntityType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EntityTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "EntityTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.CustomField.Type),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Microsoft.Office.Project.Server.Library.CustomField.Type)0,
			OriginalName = "FieldType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Formula",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Formula",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GraphicalIndicatorNonSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GraphicalIndicatorNonSummary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GraphicalIndicatorProjectSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GraphicalIndicatorProjectSummary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GraphicalIndicatorSummary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GraphicalIndicatorSummary",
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
			Name = "InternalName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InternalName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsEditableInVisibility",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsEditableInVisibility",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMultilineText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMultilineText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsRequired",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRequired",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsWorkflowControlled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsWorkflowControlled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupAllowMultiSelect",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "LookupAllowMultiSelect",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupDefaultValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "LookupDefaultValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupEntries",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupEntryCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupEntries",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupTable",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupTable),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupTable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupTableId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "LookupTableId",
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
			Name = "RollsDownToAssignments",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RollsDownToAssignments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RollupType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomFieldRollupType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = CustomFieldRollupType.NotSpecified,
			OriginalName = "RollupType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowToolTip",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowToolTip",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
