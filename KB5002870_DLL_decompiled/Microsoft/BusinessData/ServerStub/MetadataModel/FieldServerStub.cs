using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.MetadataModel;

[ServerStub(typeof(Field), TargetTypeId = "{2ea29bd5-5a5e-407c-a956-ba7babc6dcc7}")]
internal class FieldServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "ContainsLocalizedDisplayName", "DefaultDisplayName", "LocalizedDisplayName", "Name" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{2ea29bd5-5a5e-407c-a956-ba7babc6dcc7}");

	protected override Type TargetType => typeof(Field);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.EntityField";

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
		Field val = (Field)((target is Field) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ContainsLocalizedDisplayName":
			CheckBlockedGetProperty("ContainsLocalizedDisplayName", proxyContext);
			return val.ContainsLocalizedDisplayName;
		case "DefaultDisplayName":
			CheckBlockedGetProperty("DefaultDisplayName", proxyContext);
			return val.DefaultDisplayName;
		case "LocalizedDisplayName":
			CheckBlockedGetProperty("LocalizedDisplayName", proxyContext);
			return val.LocalizedDisplayName_Client;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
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
		Field val = (Field)((target is Field) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ContainsLocalizedDisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContainsLocalizedDisplayName", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ContainsLocalizedDisplayName, proxyContext);
			break;
		case "DefaultDisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultDisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultDisplayName, proxyContext);
			break;
		case "LocalizedDisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LocalizedDisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LocalizedDisplayName_Client, proxyContext);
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
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		Field val = (Field)((target is Field) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ContainsLocalizedDisplayName", proxyContext);
			writer.WriteName("ContainsLocalizedDisplayName");
			proxyContext.BeginPerformanceMarker("ContainsLocalizedDisplayName");
			DataConverter.WriteBoolean(writer, val.ContainsLocalizedDisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("ContainsLocalizedDisplayName");
			CheckBlockedGetProperty("DefaultDisplayName", proxyContext);
			writer.WriteName("DefaultDisplayName");
			proxyContext.BeginPerformanceMarker("DefaultDisplayName");
			DataConverter.WriteString(writer, val.DefaultDisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultDisplayName");
			CheckBlockedGetProperty("LocalizedDisplayName", proxyContext);
			writer.WriteName("LocalizedDisplayName");
			proxyContext.BeginPerformanceMarker("LocalizedDisplayName");
			DataConverter.WriteString(writer, val.LocalizedDisplayName_Client, proxyContext);
			proxyContext.EndPerformanceMarker("LocalizedDisplayName");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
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
			Name = "ContainsLocalizedDisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ContainsLocalizedDisplayName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
			Name = "LocalizedDisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LocalizedDisplayName_Client",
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
	}
}
