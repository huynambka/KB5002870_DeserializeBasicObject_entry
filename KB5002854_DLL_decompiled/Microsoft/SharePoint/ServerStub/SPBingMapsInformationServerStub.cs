using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPBingMapsInformation), TargetTypeId = "{9c6e38ad-bbfe-472e-a5cb-7f9dd9f60ee3}")]
internal class SPBingMapsInformationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "IsBlockedInCurrentRegion", "Key" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{9c6e38ad-bbfe-472e-a5cb-7f9dd9f60ee3}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPBingMapsInformation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.SPBingMapsInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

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
		SPBingMapsInformation val = (SPBingMapsInformation)((target is SPBingMapsInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "IsBlockedInCurrentRegion":
			CheckBlockedGetProperty("IsBlockedInCurrentRegion", proxyContext);
			return val.IsBlockedInCurrentRegion;
		case "Key":
			CheckBlockedGetProperty("Key", proxyContext);
			return val.Key;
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
		SPBingMapsInformation val = (SPBingMapsInformation)((target is SPBingMapsInformation) ? target : null);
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
		case "IsBlockedInCurrentRegion":
			CheckBlockedSetProperty("IsBlockedInCurrentRegion", proxyContext);
			val.IsBlockedInCurrentRegion = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Key":
			CheckBlockedSetProperty("Key", proxyContext);
			val.Key = DataConverter.ToString(node, proxyContext);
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
		SPBingMapsInformation val = (SPBingMapsInformation)((target is SPBingMapsInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "IsBlockedInCurrentRegion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsBlockedInCurrentRegion", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsBlockedInCurrentRegion, proxyContext);
			break;
		case "Key":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Key", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Key, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPBingMapsInformation val = (SPBingMapsInformation)((target is SPBingMapsInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("IsBlockedInCurrentRegion", proxyContext);
			writer.WriteName("IsBlockedInCurrentRegion");
			proxyContext.BeginPerformanceMarker("IsBlockedInCurrentRegion");
			DataConverter.WriteBoolean(writer, val.IsBlockedInCurrentRegion, proxyContext);
			proxyContext.EndPerformanceMarker("IsBlockedInCurrentRegion");
			CheckBlockedGetProperty("Key", proxyContext);
			writer.WriteName("Key");
			proxyContext.BeginPerformanceMarker("Key");
			DataConverter.WriteString(writer, val.Key, proxyContext);
			proxyContext.EndPerformanceMarker("Key");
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
		SPBingMapsInformation val = (SPBingMapsInformation)((target is SPBingMapsInformation) ? target : null);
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
		case "IsBlockedInCurrentRegion":
			CheckBlockedSetProperty("IsBlockedInCurrentRegion", proxyContext);
			val.IsBlockedInCurrentRegion = node.ConvertTo<bool>();
			break;
		case "Key":
			CheckBlockedSetProperty("Key", proxyContext);
			val.Key = node.ConvertTo<string>();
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
			Name = "IsBlockedInCurrentRegion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsBlockedInCurrentRegion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Key",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Key",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
