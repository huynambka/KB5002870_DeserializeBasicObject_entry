using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ServerStub.Workflow;

[ServerStub(typeof(SPWorkflowAssociation), TargetTypeId = "{5b590642-3966-4f67-b937-c1db8528a1d3}")]
internal class SPWorkflowAssociationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[18]
	{
		"AllowManual", "AssociationData", "AutoStartChange", "AutoStartCreate", "BaseId", "Created", "Description", "Enabled", "HistoryListTitle", "Id",
		"InstantiationUrl", "InternalName", "IsDeclarative", "ListId", "Modified", "Name", "TaskListTitle", "WebId"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{5b590642-3966-4f67-b937-c1db8528a1d3}");

	protected override Type TargetType => typeof(SPWorkflowAssociation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Workflow.WorkflowAssociation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPWorkflowAssociation target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPWorkflowAssociation target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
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
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowManual":
			CheckBlockedGetProperty("AllowManual", proxyContext);
			return val.AllowManual;
		case "AssociationData":
			CheckBlockedGetProperty("AssociationData", proxyContext);
			return val.AssociationData;
		case "AutoStartChange":
			CheckBlockedGetProperty("AutoStartChange", proxyContext);
			return val.AutoStartChange;
		case "AutoStartCreate":
			CheckBlockedGetProperty("AutoStartCreate", proxyContext);
			return val.AutoStartCreate;
		case "BaseId":
			CheckBlockedGetProperty("BaseId", proxyContext);
			return val.BaseId;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return val.Created;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "Enabled":
			CheckBlockedGetProperty("Enabled", proxyContext);
			return val.Enabled;
		case "HistoryListTitle":
			CheckBlockedGetProperty("HistoryListTitle", proxyContext);
			return val.HistoryListTitle;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "InstantiationUrl":
			CheckBlockedGetProperty("InstantiationUrl", proxyContext);
			return val.InstantiationUrl;
		case "InternalName":
			CheckBlockedGetProperty("InternalName", proxyContext);
			return val.InternalName;
		case "IsDeclarative":
			CheckBlockedGetProperty("IsDeclarative", proxyContext);
			return val.IsDeclarative;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.ListId;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return val.Modified;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "TaskListTitle":
			CheckBlockedGetProperty("TaskListTitle", proxyContext);
			return val.TaskListTitle;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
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
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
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
		case "AllowManual":
			CheckBlockedSetProperty("AllowManual", proxyContext);
			val.AllowManual = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AssociationData":
			CheckBlockedSetProperty("AssociationData", proxyContext);
			val.AssociationData = DataConverter.ToString(node, proxyContext);
			break;
		case "AutoStartChange":
			CheckBlockedSetProperty("AutoStartChange", proxyContext);
			val.AutoStartChange = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AutoStartCreate":
			CheckBlockedSetProperty("AutoStartCreate", proxyContext);
			val.AutoStartCreate = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Enabled":
			CheckBlockedSetProperty("Enabled", proxyContext);
			val.Enabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "HistoryListTitle":
			CheckBlockedSetProperty("HistoryListTitle", proxyContext);
			val.HistoryListTitle = DataConverter.ToString(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "TaskListTitle":
			CheckBlockedSetProperty("TaskListTitle", proxyContext);
			val.TaskListTitle = DataConverter.ToString(node, proxyContext);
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
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowManual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowManual", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowManual, proxyContext);
			break;
		case "AssociationData":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssociationData", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AssociationData, proxyContext);
			break;
		case "AutoStartChange":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AutoStartChange", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AutoStartChange, proxyContext);
			break;
		case "AutoStartCreate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AutoStartCreate", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AutoStartCreate, proxyContext);
			break;
		case "BaseId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.BaseId, proxyContext);
			break;
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Created, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
			break;
		case "Enabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Enabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Enabled, proxyContext);
			break;
		case "HistoryListTitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HistoryListTitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.HistoryListTitle, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			break;
		case "InstantiationUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InstantiationUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.InstantiationUrl, proxyContext);
			break;
		case "InternalName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InternalName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.InternalName, proxyContext);
			break;
		case "IsDeclarative":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDeclarative", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsDeclarative, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Modified, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		case "TaskListTitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskListTitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TaskListTitle, proxyContext);
			break;
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowManual", proxyContext);
			writer.WriteName("AllowManual");
			proxyContext.BeginPerformanceMarker("AllowManual");
			DataConverter.WriteBoolean(writer, val.AllowManual, proxyContext);
			proxyContext.EndPerformanceMarker("AllowManual");
			CheckBlockedGetProperty("AssociationData", proxyContext);
			writer.WriteName("AssociationData");
			proxyContext.BeginPerformanceMarker("AssociationData");
			DataConverter.WriteString(writer, val.AssociationData, proxyContext);
			proxyContext.EndPerformanceMarker("AssociationData");
			CheckBlockedGetProperty("AutoStartChange", proxyContext);
			writer.WriteName("AutoStartChange");
			proxyContext.BeginPerformanceMarker("AutoStartChange");
			DataConverter.WriteBoolean(writer, val.AutoStartChange, proxyContext);
			proxyContext.EndPerformanceMarker("AutoStartChange");
			CheckBlockedGetProperty("AutoStartCreate", proxyContext);
			writer.WriteName("AutoStartCreate");
			proxyContext.BeginPerformanceMarker("AutoStartCreate");
			DataConverter.WriteBoolean(writer, val.AutoStartCreate, proxyContext);
			proxyContext.EndPerformanceMarker("AutoStartCreate");
			CheckBlockedGetProperty("BaseId", proxyContext);
			writer.WriteName("BaseId");
			proxyContext.BeginPerformanceMarker("BaseId");
			DataConverter.WriteGuid(writer, val.BaseId, proxyContext);
			proxyContext.EndPerformanceMarker("BaseId");
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, val.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Enabled", proxyContext);
			writer.WriteName("Enabled");
			proxyContext.BeginPerformanceMarker("Enabled");
			DataConverter.WriteBoolean(writer, val.Enabled, proxyContext);
			proxyContext.EndPerformanceMarker("Enabled");
			CheckBlockedGetProperty("HistoryListTitle", proxyContext);
			writer.WriteName("HistoryListTitle");
			proxyContext.BeginPerformanceMarker("HistoryListTitle");
			DataConverter.WriteString(writer, val.HistoryListTitle, proxyContext);
			proxyContext.EndPerformanceMarker("HistoryListTitle");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("InstantiationUrl", proxyContext);
			writer.WriteName("InstantiationUrl");
			proxyContext.BeginPerformanceMarker("InstantiationUrl");
			DataConverter.WriteString(writer, val.InstantiationUrl, proxyContext);
			proxyContext.EndPerformanceMarker("InstantiationUrl");
			CheckBlockedGetProperty("InternalName", proxyContext);
			writer.WriteName("InternalName");
			proxyContext.BeginPerformanceMarker("InternalName");
			DataConverter.WriteString(writer, val.InternalName, proxyContext);
			proxyContext.EndPerformanceMarker("InternalName");
			CheckBlockedGetProperty("IsDeclarative", proxyContext);
			writer.WriteName("IsDeclarative");
			proxyContext.BeginPerformanceMarker("IsDeclarative");
			DataConverter.WriteBoolean(writer, val.IsDeclarative, proxyContext);
			proxyContext.EndPerformanceMarker("IsDeclarative");
			CheckBlockedGetProperty("ListId", proxyContext);
			writer.WriteName("ListId");
			proxyContext.BeginPerformanceMarker("ListId");
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			proxyContext.EndPerformanceMarker("ListId");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, val.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("TaskListTitle", proxyContext);
			writer.WriteName("TaskListTitle");
			proxyContext.BeginPerformanceMarker("TaskListTitle");
			DataConverter.WriteString(writer, val.TaskListTitle, proxyContext);
			proxyContext.EndPerformanceMarker("TaskListTitle");
			CheckBlockedGetProperty("WebId", proxyContext);
			writer.WriteName("WebId");
			proxyContext.BeginPerformanceMarker("WebId");
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			proxyContext.EndPerformanceMarker("WebId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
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

	private static void Update_MethodProxy(SPWorkflowAssociation target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPWorkflowAssociation target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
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
		SPWorkflowAssociation val = (SPWorkflowAssociation)((target is SPWorkflowAssociation) ? target : null);
		if (val == null)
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
		case "AllowManual":
			CheckBlockedSetProperty("AllowManual", proxyContext);
			val.AllowManual = node.ConvertTo<bool>();
			break;
		case "AssociationData":
			CheckBlockedSetProperty("AssociationData", proxyContext);
			val.AssociationData = node.ConvertTo<string>();
			break;
		case "AutoStartChange":
			CheckBlockedSetProperty("AutoStartChange", proxyContext);
			val.AutoStartChange = node.ConvertTo<bool>();
			break;
		case "AutoStartCreate":
			CheckBlockedSetProperty("AutoStartCreate", proxyContext);
			val.AutoStartCreate = node.ConvertTo<bool>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "Enabled":
			CheckBlockedSetProperty("Enabled", proxyContext);
			val.Enabled = node.ConvertTo<bool>();
			break;
		case "HistoryListTitle":
			CheckBlockedSetProperty("HistoryListTitle", proxyContext);
			val.HistoryListTitle = node.ConvertTo<string>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = node.ConvertTo<string>();
			break;
		case "TaskListTitle":
			CheckBlockedSetProperty("TaskListTitle", proxyContext);
			val.TaskListTitle = node.ConvertTo<string>();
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
			OriginalName = "Delete",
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
			Name = "AllowManual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowManual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AssociationData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssociationData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AutoStartChange",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AutoStartChange",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AutoStartCreate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AutoStartCreate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaseId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "BaseId",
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
			Name = "Enabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Enabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HistoryListTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HistoryListTitle",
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
			Name = "InstantiationUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InstantiationUrl",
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
			Name = "IsDeclarative",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDeclarative",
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
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ListId",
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
			Name = "TaskListTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskListTitle",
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
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
