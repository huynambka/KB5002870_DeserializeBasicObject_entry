using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Client;

[ServerStub(typeof(TypeInformation), TargetTypeId = "{0246b1ac-a881-4041-8588-6e17eba328d3}")]
internal class TypeInformationServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[5] { "BaseTypeFullName", "FullName", "IsValueObject", "Methods", "Properties" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{0246b1ac-a881-4041-8588-6e17eba328d3}");

	protected internal override Type TargetType => typeof(TypeInformation);

	protected internal override Guid TargetTypeId => s_targetTypeId;

	protected internal override string TargetTypeScriptClientFullName => "SP.TypeInformation";

	protected internal override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected internal override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TypeInformation typeInformation))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "BaseTypeFullName":
			CheckBlockedGetProperty("BaseTypeFullName", proxyContext);
			return typeInformation.BaseTypeFullName;
		case "FullName":
			CheckBlockedGetProperty("FullName", proxyContext);
			return typeInformation.FullName;
		case "IsValueObject":
			CheckBlockedGetProperty("IsValueObject", proxyContext);
			return typeInformation.IsValueObject;
		case "Methods":
			CheckBlockedGetProperty("Methods", proxyContext);
			return typeInformation.Methods;
		case "Properties":
			CheckBlockedGetProperty("Properties", proxyContext);
			return typeInformation.Properties;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected internal override bool HasProperty(string propName, bool valueObject)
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

	protected internal override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		if (!(target is TypeInformation typeInformation))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "BaseTypeFullName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseTypeFullName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, typeInformation.BaseTypeFullName, proxyContext);
			break;
		case "FullName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FullName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, typeInformation.FullName, proxyContext);
			break;
		case "IsValueObject":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsValueObject", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, typeInformation.IsValueObject, proxyContext);
			break;
		case "Methods":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Methods", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, typeInformation.Methods, proxyContext);
			break;
		case "Properties":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Properties", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, typeInformation.Properties, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected internal override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TypeInformation typeInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("BaseTypeFullName", proxyContext);
			writer.WriteName("BaseTypeFullName");
			proxyContext.BeginPerformanceMarker("BaseTypeFullName");
			DataConverter.WriteString(writer, typeInformation.BaseTypeFullName, proxyContext);
			proxyContext.EndPerformanceMarker("BaseTypeFullName");
			CheckBlockedGetProperty("FullName", proxyContext);
			writer.WriteName("FullName");
			proxyContext.BeginPerformanceMarker("FullName");
			DataConverter.WriteString(writer, typeInformation.FullName, proxyContext);
			proxyContext.EndPerformanceMarker("FullName");
			CheckBlockedGetProperty("IsValueObject", proxyContext);
			writer.WriteName("IsValueObject");
			proxyContext.BeginPerformanceMarker("IsValueObject");
			DataConverter.WriteBoolean(writer, typeInformation.IsValueObject, proxyContext);
			proxyContext.EndPerformanceMarker("IsValueObject");
			CheckBlockedGetProperty("Methods", proxyContext);
			writer.WriteName("Methods");
			proxyContext.BeginPerformanceMarker("Methods");
			DataConverter.WriteAsJsonArray(writer, typeInformation.Methods, proxyContext);
			proxyContext.EndPerformanceMarker("Methods");
			CheckBlockedGetProperty("Properties", proxyContext);
			writer.WriteName("Properties");
			proxyContext.BeginPerformanceMarker("Properties");
			DataConverter.WriteAsJsonArray(writer, typeInformation.Properties, proxyContext);
			proxyContext.EndPerformanceMarker("Properties");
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
			Name = "BaseTypeFullName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BaseTypeFullName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FullName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FullName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsValueObject",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsValueObject",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Methods",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Collection<MethodInformation>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Methods",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Properties",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Collection<PropertyInformation>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Properties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
