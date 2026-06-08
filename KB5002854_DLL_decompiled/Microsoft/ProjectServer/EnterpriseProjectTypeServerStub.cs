using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(EnterpriseProjectType), TargetTypeId = "{ad51dec6-6566-49ce-adea-04b9cf609aa8}")]
internal class EnterpriseProjectTypeServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[16]
	{
		"Description", "Id", "ImageUrl", "IsDefault", "IsManaged", "Name", "Order", "PermissionSyncEnable", "ProjectPlanTemplateId", "SiteCreationOption",
		"SiteCreationURL", "TaskListSyncEnable", "WorkflowAssociationId", "WorkflowAssociationName", "WorkspaceTemplateLCID", "WorkspaceTemplateName"
	};

	private static string[] s_refProperties = new string[1] { "ProjectDetailPages" };

	private static Guid s_targetTypeId = new Guid("{ad51dec6-6566-49ce-adea-04b9cf609aa8}");

	protected override Type TargetType => typeof(EnterpriseProjectType);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.EnterpriseProjectType";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(EnterpriseProjectType target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(EnterpriseProjectType target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseProjectType target2))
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
		if (!(target is EnterpriseProjectType enterpriseProjectType))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return enterpriseProjectType.Description;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return enterpriseProjectType.Id;
		case "ImageUrl":
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			return enterpriseProjectType.ImageUrl;
		case "IsDefault":
			CheckBlockedGetProperty("IsDefault", proxyContext);
			return enterpriseProjectType.IsDefault;
		case "IsManaged":
			CheckBlockedGetProperty("IsManaged", proxyContext);
			return enterpriseProjectType.IsManaged;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return enterpriseProjectType.Name;
		case "Order":
			CheckBlockedGetProperty("Order", proxyContext);
			return enterpriseProjectType.Order;
		case "PermissionSyncEnable":
			CheckBlockedGetProperty("PermissionSyncEnable", proxyContext);
			return enterpriseProjectType.PermissionSyncEnable;
		case "ProjectDetailPages":
			CheckBlockedGetProperty("ProjectDetailPages", proxyContext);
			return enterpriseProjectType.ProjectDetailPages;
		case "ProjectPlanTemplateId":
			CheckBlockedGetProperty("ProjectPlanTemplateId", proxyContext);
			return enterpriseProjectType.ProjectPlanTemplateId;
		case "SiteCreationOption":
			CheckBlockedGetProperty("SiteCreationOption", proxyContext);
			return enterpriseProjectType.SiteCreationOption;
		case "SiteCreationURL":
			CheckBlockedGetProperty("SiteCreationURL", proxyContext);
			return enterpriseProjectType.SiteCreationURL;
		case "TaskListSyncEnable":
			CheckBlockedGetProperty("TaskListSyncEnable", proxyContext);
			return enterpriseProjectType.TaskListSyncEnable;
		case "WorkflowAssociationId":
			CheckBlockedGetProperty("WorkflowAssociationId", proxyContext);
			return enterpriseProjectType.WorkflowAssociationId;
		case "WorkflowAssociationName":
			CheckBlockedGetProperty("WorkflowAssociationName", proxyContext);
			return enterpriseProjectType.WorkflowAssociationName;
		case "WorkspaceTemplateLCID":
			CheckBlockedGetProperty("WorkspaceTemplateLCID", proxyContext);
			return enterpriseProjectType.WorkspaceTemplateLCID;
		case "WorkspaceTemplateName":
			CheckBlockedGetProperty("WorkspaceTemplateName", proxyContext);
			return enterpriseProjectType.WorkspaceTemplateName;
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
		if (!(target is EnterpriseProjectType enterpriseProjectType))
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
			enterpriseProjectType.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "ImageUrl":
			CheckBlockedSetProperty("ImageUrl", proxyContext);
			enterpriseProjectType.ImageUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "IsDefault":
			CheckBlockedSetProperty("IsDefault", proxyContext);
			enterpriseProjectType.IsDefault = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsManaged":
			CheckBlockedSetProperty("IsManaged", proxyContext);
			enterpriseProjectType.IsManaged = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			enterpriseProjectType.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "Order":
			CheckBlockedSetProperty("Order", proxyContext);
			enterpriseProjectType.Order = DataConverter.ToInt32(node, proxyContext);
			break;
		case "PermissionSyncEnable":
			CheckBlockedSetProperty("PermissionSyncEnable", proxyContext);
			enterpriseProjectType.PermissionSyncEnable = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ProjectPlanTemplateId":
			CheckBlockedSetProperty("ProjectPlanTemplateId", proxyContext);
			enterpriseProjectType.ProjectPlanTemplateId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "SiteCreationOption":
			CheckBlockedSetProperty("SiteCreationOption", proxyContext);
			enterpriseProjectType.SiteCreationOption = DataConverter.ToEnum<EnterpriseProjectTypeSiteCreationOptions>(node, proxyContext);
			break;
		case "SiteCreationURL":
			CheckBlockedSetProperty("SiteCreationURL", proxyContext);
			enterpriseProjectType.SiteCreationURL = DataConverter.ToString(node, proxyContext);
			break;
		case "TaskListSyncEnable":
			CheckBlockedSetProperty("TaskListSyncEnable", proxyContext);
			enterpriseProjectType.TaskListSyncEnable = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "WorkflowAssociationId":
			CheckBlockedSetProperty("WorkflowAssociationId", proxyContext);
			enterpriseProjectType.WorkflowAssociationId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "WorkflowAssociationName":
			CheckBlockedSetProperty("WorkflowAssociationName", proxyContext);
			enterpriseProjectType.WorkflowAssociationName = DataConverter.ToString(node, proxyContext);
			break;
		case "WorkspaceTemplateLCID":
			CheckBlockedSetProperty("WorkspaceTemplateLCID", proxyContext);
			enterpriseProjectType.WorkspaceTemplateLCID = DataConverter.ToInt32(node, proxyContext);
			break;
		case "WorkspaceTemplateName":
			CheckBlockedSetProperty("WorkspaceTemplateName", proxyContext);
			enterpriseProjectType.WorkspaceTemplateName = DataConverter.ToString(node, proxyContext);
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
		if (!(target is EnterpriseProjectType enterpriseProjectType))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseProjectType.Description, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, enterpriseProjectType.Id, proxyContext);
			break;
		case "ImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseProjectType.ImageUrl, proxyContext);
			break;
		case "IsDefault":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDefault", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseProjectType.IsDefault, proxyContext);
			break;
		case "IsManaged":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsManaged", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseProjectType.IsManaged, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseProjectType.Name, proxyContext);
			break;
		case "Order":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Order", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, enterpriseProjectType.Order, proxyContext);
			break;
		case "PermissionSyncEnable":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionSyncEnable", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseProjectType.PermissionSyncEnable, proxyContext);
			break;
		case "ProjectDetailPages":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectDetailPages", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseProjectType.ProjectDetailPages, field.ObjectQuery, proxyContext);
			break;
		case "ProjectPlanTemplateId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectPlanTemplateId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, enterpriseProjectType.ProjectPlanTemplateId, proxyContext);
			break;
		case "SiteCreationOption":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteCreationOption", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, enterpriseProjectType.SiteCreationOption, proxyContext);
			break;
		case "SiteCreationURL":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteCreationURL", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseProjectType.SiteCreationURL, proxyContext);
			break;
		case "TaskListSyncEnable":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskListSyncEnable", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, enterpriseProjectType.TaskListSyncEnable, proxyContext);
			break;
		case "WorkflowAssociationId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowAssociationId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, enterpriseProjectType.WorkflowAssociationId, proxyContext);
			break;
		case "WorkflowAssociationName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowAssociationName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseProjectType.WorkflowAssociationName, proxyContext);
			break;
		case "WorkspaceTemplateLCID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkspaceTemplateLCID", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, enterpriseProjectType.WorkspaceTemplateLCID, proxyContext);
			break;
		case "WorkspaceTemplateName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkspaceTemplateName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, enterpriseProjectType.WorkspaceTemplateName, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EnterpriseProjectType enterpriseProjectType)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, enterpriseProjectType.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, enterpriseProjectType.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			writer.WriteName("ImageUrl");
			proxyContext.BeginPerformanceMarker("ImageUrl");
			DataConverter.WriteString(writer, enterpriseProjectType.ImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageUrl");
			CheckBlockedGetProperty("IsDefault", proxyContext);
			writer.WriteName("IsDefault");
			proxyContext.BeginPerformanceMarker("IsDefault");
			DataConverter.WriteBoolean(writer, enterpriseProjectType.IsDefault, proxyContext);
			proxyContext.EndPerformanceMarker("IsDefault");
			CheckBlockedGetProperty("IsManaged", proxyContext);
			writer.WriteName("IsManaged");
			proxyContext.BeginPerformanceMarker("IsManaged");
			DataConverter.WriteBoolean(writer, enterpriseProjectType.IsManaged, proxyContext);
			proxyContext.EndPerformanceMarker("IsManaged");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, enterpriseProjectType.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Order", proxyContext);
			writer.WriteName("Order");
			proxyContext.BeginPerformanceMarker("Order");
			DataConverter.WriteInt32(writer, enterpriseProjectType.Order, proxyContext);
			proxyContext.EndPerformanceMarker("Order");
			CheckBlockedGetProperty("PermissionSyncEnable", proxyContext);
			writer.WriteName("PermissionSyncEnable");
			proxyContext.BeginPerformanceMarker("PermissionSyncEnable");
			DataConverter.WriteBoolean(writer, enterpriseProjectType.PermissionSyncEnable, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionSyncEnable");
			CheckBlockedGetProperty("ProjectPlanTemplateId", proxyContext);
			writer.WriteName("ProjectPlanTemplateId");
			proxyContext.BeginPerformanceMarker("ProjectPlanTemplateId");
			DataConverter.WriteGuid(writer, enterpriseProjectType.ProjectPlanTemplateId, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectPlanTemplateId");
			CheckBlockedGetProperty("SiteCreationOption", proxyContext);
			writer.WriteName("SiteCreationOption");
			proxyContext.BeginPerformanceMarker("SiteCreationOption");
			DataConverter.WriteEnum(writer, enterpriseProjectType.SiteCreationOption, proxyContext);
			proxyContext.EndPerformanceMarker("SiteCreationOption");
			CheckBlockedGetProperty("SiteCreationURL", proxyContext);
			writer.WriteName("SiteCreationURL");
			proxyContext.BeginPerformanceMarker("SiteCreationURL");
			DataConverter.WriteString(writer, enterpriseProjectType.SiteCreationURL, proxyContext);
			proxyContext.EndPerformanceMarker("SiteCreationURL");
			CheckBlockedGetProperty("TaskListSyncEnable", proxyContext);
			writer.WriteName("TaskListSyncEnable");
			proxyContext.BeginPerformanceMarker("TaskListSyncEnable");
			DataConverter.WriteBoolean(writer, enterpriseProjectType.TaskListSyncEnable, proxyContext);
			proxyContext.EndPerformanceMarker("TaskListSyncEnable");
			CheckBlockedGetProperty("WorkflowAssociationId", proxyContext);
			writer.WriteName("WorkflowAssociationId");
			proxyContext.BeginPerformanceMarker("WorkflowAssociationId");
			DataConverter.WriteGuid(writer, enterpriseProjectType.WorkflowAssociationId, proxyContext);
			proxyContext.EndPerformanceMarker("WorkflowAssociationId");
			CheckBlockedGetProperty("WorkflowAssociationName", proxyContext);
			writer.WriteName("WorkflowAssociationName");
			proxyContext.BeginPerformanceMarker("WorkflowAssociationName");
			DataConverter.WriteString(writer, enterpriseProjectType.WorkflowAssociationName, proxyContext);
			proxyContext.EndPerformanceMarker("WorkflowAssociationName");
			CheckBlockedGetProperty("WorkspaceTemplateLCID", proxyContext);
			writer.WriteName("WorkspaceTemplateLCID");
			proxyContext.BeginPerformanceMarker("WorkspaceTemplateLCID");
			DataConverter.WriteInt32(writer, enterpriseProjectType.WorkspaceTemplateLCID, proxyContext);
			proxyContext.EndPerformanceMarker("WorkspaceTemplateLCID");
			CheckBlockedGetProperty("WorkspaceTemplateName", proxyContext);
			writer.WriteName("WorkspaceTemplateName");
			proxyContext.BeginPerformanceMarker("WorkspaceTemplateName");
			DataConverter.WriteString(writer, enterpriseProjectType.WorkspaceTemplateName, proxyContext);
			proxyContext.EndPerformanceMarker("WorkspaceTemplateName");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is EnterpriseProjectType enterpriseProjectType))
		{
			return null;
		}
		return "d713fe75-4f7a-450f-8bb1-9a836ff80518:" + enterpriseProjectType.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is EnterpriseProjectType enterpriseProjectType))
		{
			return null;
		}
		return enterpriseProjectType.UrlPath;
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

	private static void Update_MethodProxy(EnterpriseProjectType target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(EnterpriseProjectType target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseProjectType target2))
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
		if (!(target is EnterpriseProjectType enterpriseProjectType))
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
			enterpriseProjectType.Description = node.ConvertTo<string>();
			break;
		case "ImageUrl":
			CheckBlockedSetProperty("ImageUrl", proxyContext);
			enterpriseProjectType.ImageUrl = node.ConvertTo<string>();
			break;
		case "IsDefault":
			CheckBlockedSetProperty("IsDefault", proxyContext);
			enterpriseProjectType.IsDefault = node.ConvertTo<bool>();
			break;
		case "IsManaged":
			CheckBlockedSetProperty("IsManaged", proxyContext);
			enterpriseProjectType.IsManaged = node.ConvertTo<bool>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			enterpriseProjectType.Name = node.ConvertTo<string>();
			break;
		case "Order":
			CheckBlockedSetProperty("Order", proxyContext);
			enterpriseProjectType.Order = node.ConvertTo<int>();
			break;
		case "PermissionSyncEnable":
			CheckBlockedSetProperty("PermissionSyncEnable", proxyContext);
			enterpriseProjectType.PermissionSyncEnable = node.ConvertTo<bool>();
			break;
		case "ProjectPlanTemplateId":
			CheckBlockedSetProperty("ProjectPlanTemplateId", proxyContext);
			enterpriseProjectType.ProjectPlanTemplateId = node.ConvertTo<Guid>();
			break;
		case "SiteCreationOption":
			CheckBlockedSetProperty("SiteCreationOption", proxyContext);
			enterpriseProjectType.SiteCreationOption = node.ConvertTo<EnterpriseProjectTypeSiteCreationOptions>();
			break;
		case "SiteCreationURL":
			CheckBlockedSetProperty("SiteCreationURL", proxyContext);
			enterpriseProjectType.SiteCreationURL = node.ConvertTo<string>();
			break;
		case "TaskListSyncEnable":
			CheckBlockedSetProperty("TaskListSyncEnable", proxyContext);
			enterpriseProjectType.TaskListSyncEnable = node.ConvertTo<bool>();
			break;
		case "WorkflowAssociationId":
			CheckBlockedSetProperty("WorkflowAssociationId", proxyContext);
			enterpriseProjectType.WorkflowAssociationId = node.ConvertTo<Guid>();
			break;
		case "WorkflowAssociationName":
			CheckBlockedSetProperty("WorkflowAssociationName", proxyContext);
			enterpriseProjectType.WorkflowAssociationName = node.ConvertTo<string>();
			break;
		case "WorkspaceTemplateLCID":
			CheckBlockedSetProperty("WorkspaceTemplateLCID", proxyContext);
			enterpriseProjectType.WorkspaceTemplateLCID = node.ConvertTo<int>();
			break;
		case "WorkspaceTemplateName":
			CheckBlockedSetProperty("WorkspaceTemplateName", proxyContext);
			enterpriseProjectType.WorkspaceTemplateName = node.ConvertTo<string>();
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
			Name = "ImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDefault",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDefault",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsManaged",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsManaged",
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
			Name = "Order",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Order",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionSyncEnable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PermissionSyncEnable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectDetailPages",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectDetailPageCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectDetailPages",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectPlanTemplateId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProjectPlanTemplateId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteCreationOption",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseProjectTypeSiteCreationOptions),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = EnterpriseProjectTypeSiteCreationOptions.NotSpecified,
			OriginalName = "SiteCreationOption",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteCreationURL",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteCreationURL",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskListSyncEnable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TaskListSyncEnable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowAssociationId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WorkflowAssociationId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowAssociationName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowAssociationName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkspaceTemplateLCID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "WorkspaceTemplateLCID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkspaceTemplateName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkspaceTemplateName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
