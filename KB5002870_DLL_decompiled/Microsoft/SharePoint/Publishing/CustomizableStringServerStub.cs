using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(CustomizableString), TargetTypeId = "{13ebb0d0-559a-4248-ba69-c57d5fabf4c4}")]
internal class CustomizableStringServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[3] { "DefaultValue", "UsesDefaultValue", "Value" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{13ebb0d0-559a-4248-ba69-c57d5fabf4c4}");

	protected override Type TargetType => typeof(CustomizableString);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.CustomizableString";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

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
		CustomizableString val = (CustomizableString)((target is CustomizableString) ? target : null);
		if (val == (CustomizableString)null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DefaultValue":
			CheckBlockedGetProperty("DefaultValue", proxyContext);
			return val.DefaultValue;
		case "UsesDefaultValue":
			CheckBlockedGetProperty("UsesDefaultValue", proxyContext);
			return val.UsesDefaultValue;
		case "Value":
			CheckBlockedGetProperty("Value", proxyContext);
			return val.Value;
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
		CustomizableString val = (CustomizableString)((target is CustomizableString) ? target : null);
		if (val == (CustomizableString)null)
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
		case "UsesDefaultValue":
			CheckBlockedSetProperty("UsesDefaultValue", proxyContext);
			val.UsesDefaultValue = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Value":
			CheckBlockedSetProperty("Value", proxyContext);
			val.Value = DataConverter.ToString(node, proxyContext);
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
		CustomizableString val = (CustomizableString)((target is CustomizableString) ? target : null);
		if (val == (CustomizableString)null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DefaultValue":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultValue", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultValue, proxyContext);
			break;
		case "UsesDefaultValue":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UsesDefaultValue", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.UsesDefaultValue, proxyContext);
			break;
		case "Value":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Value", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Value, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		CustomizableString val = (CustomizableString)((target is CustomizableString) ? target : null);
		if (!(val == (CustomizableString)null))
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DefaultValue", proxyContext);
			writer.WriteName("DefaultValue");
			proxyContext.BeginPerformanceMarker("DefaultValue");
			DataConverter.WriteString(writer, val.DefaultValue, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultValue");
			CheckBlockedGetProperty("UsesDefaultValue", proxyContext);
			writer.WriteName("UsesDefaultValue");
			proxyContext.BeginPerformanceMarker("UsesDefaultValue");
			DataConverter.WriteBoolean(writer, val.UsesDefaultValue, proxyContext);
			proxyContext.EndPerformanceMarker("UsesDefaultValue");
			CheckBlockedGetProperty("Value", proxyContext);
			writer.WriteName("Value");
			proxyContext.BeginPerformanceMarker("Value");
			DataConverter.WriteString(writer, val.Value, proxyContext);
			proxyContext.EndPerformanceMarker("Value");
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

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CustomizableString val = (CustomizableString)((target is CustomizableString) ? target : null);
		if (val == (CustomizableString)null)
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
		case "UsesDefaultValue":
			CheckBlockedSetProperty("UsesDefaultValue", proxyContext);
			val.UsesDefaultValue = node.ConvertTo<bool>();
			break;
		case "Value":
			CheckBlockedSetProperty("Value", proxyContext);
			val.Value = node.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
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
			Name = "DefaultValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UsesDefaultValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UsesDefaultValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Value",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Value",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
