using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPDataLeakagePreventionStatusInfo), TargetTypeId = "{3d7f9e23-8100-41f1-96a8-d272093463f8}")]
internal class SPDataLeakagePreventionStatusInfoServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "ContainsConfidentialInfo", "ContainsConfidentialInfoLearnMoreUrl", "ExternalSharingTipsEnabled", "ExternalSharingTipsLearnMoreUrl" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{3d7f9e23-8100-41f1-96a8-d272093463f8}");

	protected override Type TargetType => typeof(SPDataLeakagePreventionStatusInfo);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.SPDataLeakagePreventionStatusInfo";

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
		SPDataLeakagePreventionStatusInfo val = (SPDataLeakagePreventionStatusInfo)((target is SPDataLeakagePreventionStatusInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ContainsConfidentialInfo":
			CheckBlockedGetProperty("ContainsConfidentialInfo", proxyContext);
			return val.ContainsConfidentialInfo;
		case "ContainsConfidentialInfoLearnMoreUrl":
			CheckBlockedGetProperty("ContainsConfidentialInfoLearnMoreUrl", proxyContext);
			return val.ContainsConfidentialInfoLearnMoreUrl;
		case "ExternalSharingTipsEnabled":
			CheckBlockedGetProperty("ExternalSharingTipsEnabled", proxyContext);
			return val.ExternalSharingTipsEnabled;
		case "ExternalSharingTipsLearnMoreUrl":
			CheckBlockedGetProperty("ExternalSharingTipsLearnMoreUrl", proxyContext);
			return val.ExternalSharingTipsLearnMoreUrl;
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
		SPDataLeakagePreventionStatusInfo val = (SPDataLeakagePreventionStatusInfo)((target is SPDataLeakagePreventionStatusInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ContainsConfidentialInfo":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContainsConfidentialInfo", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ContainsConfidentialInfo, proxyContext);
			break;
		case "ContainsConfidentialInfoLearnMoreUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContainsConfidentialInfoLearnMoreUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ContainsConfidentialInfoLearnMoreUrl, proxyContext);
			break;
		case "ExternalSharingTipsEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExternalSharingTipsEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExternalSharingTipsEnabled, proxyContext);
			break;
		case "ExternalSharingTipsLearnMoreUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExternalSharingTipsLearnMoreUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ExternalSharingTipsLearnMoreUrl, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPDataLeakagePreventionStatusInfo val = (SPDataLeakagePreventionStatusInfo)((target is SPDataLeakagePreventionStatusInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ContainsConfidentialInfo", proxyContext);
			writer.WriteName("ContainsConfidentialInfo");
			proxyContext.BeginPerformanceMarker("ContainsConfidentialInfo");
			DataConverter.WriteBoolean(writer, val.ContainsConfidentialInfo, proxyContext);
			proxyContext.EndPerformanceMarker("ContainsConfidentialInfo");
			CheckBlockedGetProperty("ContainsConfidentialInfoLearnMoreUrl", proxyContext);
			writer.WriteName("ContainsConfidentialInfoLearnMoreUrl");
			proxyContext.BeginPerformanceMarker("ContainsConfidentialInfoLearnMoreUrl");
			DataConverter.WriteString(writer, val.ContainsConfidentialInfoLearnMoreUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ContainsConfidentialInfoLearnMoreUrl");
			CheckBlockedGetProperty("ExternalSharingTipsEnabled", proxyContext);
			writer.WriteName("ExternalSharingTipsEnabled");
			proxyContext.BeginPerformanceMarker("ExternalSharingTipsEnabled");
			DataConverter.WriteBoolean(writer, val.ExternalSharingTipsEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ExternalSharingTipsEnabled");
			CheckBlockedGetProperty("ExternalSharingTipsLearnMoreUrl", proxyContext);
			writer.WriteName("ExternalSharingTipsLearnMoreUrl");
			proxyContext.BeginPerformanceMarker("ExternalSharingTipsLearnMoreUrl");
			DataConverter.WriteString(writer, val.ExternalSharingTipsLearnMoreUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ExternalSharingTipsLearnMoreUrl");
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
			Name = "ContainsConfidentialInfo",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ContainsConfidentialInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContainsConfidentialInfoLearnMoreUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContainsConfidentialInfoLearnMoreUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExternalSharingTipsEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExternalSharingTipsEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExternalSharingTipsLearnMoreUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ExternalSharingTipsLearnMoreUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
