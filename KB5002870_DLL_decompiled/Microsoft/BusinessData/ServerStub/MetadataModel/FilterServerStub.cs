using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.MetadataModel;

[ServerStub(typeof(Filter), TargetTypeId = "{ea36af83-3d6a-4ae3-9eb1-4ed8e85eb176}")]
internal class FilterServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "DefaultDisplayName", "FilterField", "FilterType", "LocalizedDisplayName", "Name", "ValueCount" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{ea36af83-3d6a-4ae3-9eb1-4ed8e85eb176}");

	protected override Type TargetType => typeof(Filter);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.Filter";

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
		Filter val = (Filter)((target is Filter) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DefaultDisplayName":
			CheckBlockedGetProperty("DefaultDisplayName", proxyContext);
			return val.DefaultDisplayName;
		case "FilterField":
			CheckBlockedGetProperty("FilterField", proxyContext);
			return val.FilterField;
		case "FilterType":
			CheckBlockedGetProperty("FilterType", proxyContext);
			return val.FilterType;
		case "LocalizedDisplayName":
			CheckBlockedGetProperty("LocalizedDisplayName", proxyContext);
			return val.LocalizedDisplayName;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "ValueCount":
			CheckBlockedGetProperty("ValueCount", proxyContext);
			return val.ValueCount;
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
		Filter val = (Filter)((target is Filter) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DefaultDisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultDisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultDisplayName, proxyContext);
			break;
		case "FilterField":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FilterField", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FilterField, proxyContext);
			break;
		case "FilterType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FilterType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FilterType, proxyContext);
			break;
		case "LocalizedDisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LocalizedDisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LocalizedDisplayName, proxyContext);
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
		case "ValueCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValueCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ValueCount, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		Filter val = (Filter)((target is Filter) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DefaultDisplayName", proxyContext);
			writer.WriteName("DefaultDisplayName");
			proxyContext.BeginPerformanceMarker("DefaultDisplayName");
			DataConverter.WriteString(writer, val.DefaultDisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultDisplayName");
			CheckBlockedGetProperty("FilterField", proxyContext);
			writer.WriteName("FilterField");
			proxyContext.BeginPerformanceMarker("FilterField");
			DataConverter.WriteString(writer, val.FilterField, proxyContext);
			proxyContext.EndPerformanceMarker("FilterField");
			CheckBlockedGetProperty("FilterType", proxyContext);
			writer.WriteName("FilterType");
			proxyContext.BeginPerformanceMarker("FilterType");
			DataConverter.WriteString(writer, val.FilterType, proxyContext);
			proxyContext.EndPerformanceMarker("FilterType");
			CheckBlockedGetProperty("LocalizedDisplayName", proxyContext);
			writer.WriteName("LocalizedDisplayName");
			proxyContext.BeginPerformanceMarker("LocalizedDisplayName");
			DataConverter.WriteString(writer, val.LocalizedDisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("LocalizedDisplayName");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("ValueCount", proxyContext);
			writer.WriteName("ValueCount");
			proxyContext.BeginPerformanceMarker("ValueCount");
			DataConverter.WriteInt32(writer, val.ValueCount, proxyContext);
			proxyContext.EndPerformanceMarker("ValueCount");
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
			Name = "DefaultDisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultDisplayName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FilterField",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FilterType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LocalizedDisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LocalizedDisplayName",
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
			Name = "ValueCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ValueCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
