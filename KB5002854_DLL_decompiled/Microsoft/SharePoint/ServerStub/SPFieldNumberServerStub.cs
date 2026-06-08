using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldNumber), TargetTypeId = "{e32d2a19-d2a8-428c-b056-ea71ede547ce}")]
internal class SPFieldNumberServerStub : SPFieldServerStub
{
	private static string[] s_valueProperties = new string[4] { "DisplayFormat", "MaximumValue", "MinimumValue", "ShowAsPercentage" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{e32d2a19-d2a8-428c-b056-ea71ede547ce}");

	protected override Type TargetType => typeof(SPFieldNumber);

	protected override Type TargetBaseType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldNumber";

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
		SPFieldNumber val = (SPFieldNumber)((target is SPFieldNumber) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DisplayFormat":
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			return val.DisplayFormat_client;
		case "MaximumValue":
			CheckBlockedGetProperty("MaximumValue", proxyContext);
			return val.MaximumValue;
		case "MinimumValue":
			CheckBlockedGetProperty("MinimumValue", proxyContext);
			return val.MinimumValue;
		case "ShowAsPercentage":
			CheckBlockedGetProperty("ShowAsPercentage", proxyContext);
			return val.ShowAsPercentage;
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
		SPFieldNumber val = (SPFieldNumber)((target is SPFieldNumber) ? target : null);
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
		case "MaximumValue":
			CheckBlockedSetProperty("MaximumValue", proxyContext);
			val.MaximumValue = DataConverter.ToDouble(node, proxyContext);
			break;
		case "MinimumValue":
			CheckBlockedSetProperty("MinimumValue", proxyContext);
			val.MinimumValue = DataConverter.ToDouble(node, proxyContext);
			break;
		case "ShowAsPercentage":
			CheckBlockedSetProperty("ShowAsPercentage", proxyContext);
			val.ShowAsPercentage = DataConverter.ToBoolean(node, proxyContext);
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
		SPFieldNumber val = (SPFieldNumber)((target is SPFieldNumber) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DisplayFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.DisplayFormat_client, proxyContext);
			break;
		case "MaximumValue":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaximumValue", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, val.MaximumValue, proxyContext);
			break;
		case "MinimumValue":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MinimumValue", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, val.MinimumValue, proxyContext);
			break;
		case "ShowAsPercentage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowAsPercentage", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowAsPercentage, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldNumber val = (SPFieldNumber)((target is SPFieldNumber) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DisplayFormat", proxyContext);
			writer.WriteName("DisplayFormat");
			proxyContext.BeginPerformanceMarker("DisplayFormat");
			DataConverter.WriteInt32(writer, val.DisplayFormat_client, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayFormat");
			CheckBlockedGetProperty("MaximumValue", proxyContext);
			writer.WriteName("MaximumValue");
			proxyContext.BeginPerformanceMarker("MaximumValue");
			DataConverter.WriteDouble(writer, val.MaximumValue, proxyContext);
			proxyContext.EndPerformanceMarker("MaximumValue");
			CheckBlockedGetProperty("MinimumValue", proxyContext);
			writer.WriteName("MinimumValue");
			proxyContext.BeginPerformanceMarker("MinimumValue");
			DataConverter.WriteDouble(writer, val.MinimumValue, proxyContext);
			proxyContext.EndPerformanceMarker("MinimumValue");
			CheckBlockedGetProperty("ShowAsPercentage", proxyContext);
			writer.WriteName("ShowAsPercentage");
			proxyContext.BeginPerformanceMarker("ShowAsPercentage");
			DataConverter.WriteBoolean(writer, val.ShowAsPercentage, proxyContext);
			proxyContext.EndPerformanceMarker("ShowAsPercentage");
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
		SPFieldNumber val = (SPFieldNumber)((target is SPFieldNumber) ? target : null);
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
		case "MaximumValue":
			CheckBlockedSetProperty("MaximumValue", proxyContext);
			val.MaximumValue = node.ConvertTo<double>();
			break;
		case "MinimumValue":
			CheckBlockedSetProperty("MinimumValue", proxyContext);
			val.MinimumValue = node.ConvertTo<double>();
			break;
		case "ShowAsPercentage":
			CheckBlockedSetProperty("ShowAsPercentage", proxyContext);
			val.ShowAsPercentage = node.ConvertTo<bool>();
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
			Name = "DisplayFormat",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DisplayFormat_client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaximumValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "MaximumValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MinimumValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "MinimumValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowAsPercentage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowAsPercentage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
