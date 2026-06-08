using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ServerStub.Workflow;

[ServerStub(typeof(SPWorkflowTemplate), TargetTypeId = "{36de6dbb-60d6-4131-b47f-e895798e1e93}")]
internal class SPWorkflowTemplateServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[9] { "AllowManual", "AssociationUrl", "AutoStartChange", "AutoStartCreate", "Description", "Id", "IsDeclarative", "Name", "PermissionsManual" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{36de6dbb-60d6-4131-b47f-e895798e1e93}");

	protected override Type TargetType => typeof(SPWorkflowTemplate);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Workflow.WorkflowTemplate";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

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
		SPWorkflowTemplate val = (SPWorkflowTemplate)((target is SPWorkflowTemplate) ? target : null);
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
		case "AssociationUrl":
			CheckBlockedGetProperty("AssociationUrl", proxyContext);
			return val.AssociationUrl;
		case "AutoStartChange":
			CheckBlockedGetProperty("AutoStartChange", proxyContext);
			return val.AutoStartChange;
		case "AutoStartCreate":
			CheckBlockedGetProperty("AutoStartCreate", proxyContext);
			return val.AutoStartCreate;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "IsDeclarative":
			CheckBlockedGetProperty("IsDeclarative", proxyContext);
			return val.IsDeclarative;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "PermissionsManual":
			CheckBlockedGetProperty("PermissionsManual", proxyContext);
			return val.PermissionsManual_Client;
		default:
			return base.GetProperty(target, propName, proxyContext);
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
		SPWorkflowTemplate val = (SPWorkflowTemplate)((target is SPWorkflowTemplate) ? target : null);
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
		case "AssociationUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssociationUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AssociationUrl, proxyContext);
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
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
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
		case "IsDeclarative":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDeclarative", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsDeclarative, proxyContext);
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
		case "PermissionsManual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionsManual", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.PermissionsManual_Client, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWorkflowTemplate val = (SPWorkflowTemplate)((target is SPWorkflowTemplate) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowManual", proxyContext);
			writer.WriteName("AllowManual");
			proxyContext.BeginPerformanceMarker("AllowManual");
			DataConverter.WriteBoolean(writer, val.AllowManual, proxyContext);
			proxyContext.EndPerformanceMarker("AllowManual");
			CheckBlockedGetProperty("AssociationUrl", proxyContext);
			writer.WriteName("AssociationUrl");
			proxyContext.BeginPerformanceMarker("AssociationUrl");
			DataConverter.WriteString(writer, val.AssociationUrl, proxyContext);
			proxyContext.EndPerformanceMarker("AssociationUrl");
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
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsDeclarative", proxyContext);
			writer.WriteName("IsDeclarative");
			proxyContext.BeginPerformanceMarker("IsDeclarative");
			DataConverter.WriteBoolean(writer, val.IsDeclarative, proxyContext);
			proxyContext.EndPerformanceMarker("IsDeclarative");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("PermissionsManual", proxyContext);
			writer.WriteName("PermissionsManual");
			proxyContext.BeginPerformanceMarker("PermissionsManual");
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.PermissionsManual_Client, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionsManual");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPWorkflowTemplate val = (SPWorkflowTemplate)((target is SPWorkflowTemplate) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPWorkflowTemplate val = (SPWorkflowTemplate)((target is SPWorkflowTemplate) ? target : null);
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
			ReadOnly = true,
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
			Name = "AssociationUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssociationUrl",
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
			ReadOnly = true,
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
			ReadOnly = true,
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
			Name = "PermissionsManual",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPBasePermissions_Client),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PermissionsManual_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
