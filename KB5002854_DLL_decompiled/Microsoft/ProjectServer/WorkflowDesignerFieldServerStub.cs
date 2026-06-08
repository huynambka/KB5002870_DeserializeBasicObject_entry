using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(WorkflowDesignerField), TargetTypeId = "{e7d8c5b4-02b6-42b7-9699-3689cd3f394f}")]
internal class WorkflowDesignerFieldServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[5] { "DisplayName", "Id", "IsLookupField", "IsReadOnly", "SPFieldType" };

	private static string[] s_refProperties = new string[1] { "LookupEntries" };

	private static Guid s_targetTypeId = new Guid("{e7d8c5b4-02b6-42b7-9699-3689cd3f394f}");

	protected override Type TargetType => typeof(WorkflowDesignerField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.WorkflowDesignerField";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is WorkflowDesignerField workflowDesignerField))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DisplayName":
			CheckBlockedGetProperty("DisplayName", proxyContext);
			return workflowDesignerField.DisplayName;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return workflowDesignerField.Id;
		case "IsLookupField":
			CheckBlockedGetProperty("IsLookupField", proxyContext);
			return workflowDesignerField.IsLookupField;
		case "IsReadOnly":
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			return workflowDesignerField.IsReadOnly;
		case "LookupEntries":
			CheckBlockedGetProperty("LookupEntries", proxyContext);
			return workflowDesignerField.LookupEntries;
		case "SPFieldType":
			CheckBlockedGetProperty("SPFieldType", proxyContext);
			return workflowDesignerField.SPFieldType;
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
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!(target is WorkflowDesignerField workflowDesignerField))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, workflowDesignerField.DisplayName, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, workflowDesignerField.Id, proxyContext);
			break;
		case "IsLookupField":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsLookupField", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, workflowDesignerField.IsLookupField, proxyContext);
			break;
		case "IsReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, workflowDesignerField.IsReadOnly, proxyContext);
			break;
		case "LookupEntries":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupEntries", proxyContext);
			flag = true;
			WriteQueryResult(writer, workflowDesignerField.LookupEntries, field.ObjectQuery, proxyContext);
			break;
		case "SPFieldType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SPFieldType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFieldType>(writer, workflowDesignerField.SPFieldType, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (target is WorkflowDesignerField workflowDesignerField)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DisplayName", proxyContext);
			writer.WriteName("DisplayName");
			proxyContext.BeginPerformanceMarker("DisplayName");
			DataConverter.WriteString(writer, workflowDesignerField.DisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayName");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteString(writer, workflowDesignerField.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsLookupField", proxyContext);
			writer.WriteName("IsLookupField");
			proxyContext.BeginPerformanceMarker("IsLookupField");
			DataConverter.WriteBoolean(writer, workflowDesignerField.IsLookupField, proxyContext);
			proxyContext.EndPerformanceMarker("IsLookupField");
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			writer.WriteName("IsReadOnly");
			proxyContext.BeginPerformanceMarker("IsReadOnly");
			DataConverter.WriteBoolean(writer, workflowDesignerField.IsReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("IsReadOnly");
			CheckBlockedGetProperty("SPFieldType", proxyContext);
			writer.WriteName("SPFieldType");
			proxyContext.BeginPerformanceMarker("SPFieldType");
			DataConverter.WriteEnum<SPFieldType>(writer, workflowDesignerField.SPFieldType, proxyContext);
			proxyContext.EndPerformanceMarker("SPFieldType");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is WorkflowDesignerField workflowDesignerField))
		{
			return null;
		}
		return "c1e1d2dd-6f35-4187-8d5b-edb8abad787f:" + workflowDesignerField.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is WorkflowDesignerField workflowDesignerField))
		{
			return null;
		}
		return workflowDesignerField.UrlPath;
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
			Name = "DisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayName",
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
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsLookupField",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsLookupField",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsReadOnly",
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
			Name = "SPFieldType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFieldType)0,
			OriginalName = "SPFieldType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
