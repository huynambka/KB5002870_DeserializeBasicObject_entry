using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ServerStub(typeof(SPApp), TargetTypeId = "{7b3e0c67-45c1-423c-af60-240bd774adc0}")]
internal class SPAppServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[3] { "AssetId", "ContentMarket", "VersionString" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{7b3e0c67-45c1-423c-af60-240bd774adc0}");

	protected override Type TargetType => typeof(SPApp);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.App";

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
		SPApp val = (SPApp)((target is SPApp) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AssetId":
			CheckBlockedGetProperty("AssetId", proxyContext);
			return val.AssetId;
		case "ContentMarket":
			CheckBlockedGetProperty("ContentMarket", proxyContext);
			return val.ContentMarket;
		case "VersionString":
			CheckBlockedGetProperty("VersionString", proxyContext);
			return val.VersionString;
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
		SPApp val = (SPApp)((target is SPApp) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AssetId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssetId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AssetId, proxyContext);
			break;
		case "ContentMarket":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentMarket", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ContentMarket, proxyContext);
			break;
		case "VersionString":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VersionString", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.VersionString, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPApp val = (SPApp)((target is SPApp) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AssetId", proxyContext);
			writer.WriteName("AssetId");
			proxyContext.BeginPerformanceMarker("AssetId");
			DataConverter.WriteString(writer, val.AssetId, proxyContext);
			proxyContext.EndPerformanceMarker("AssetId");
			CheckBlockedGetProperty("ContentMarket", proxyContext);
			writer.WriteName("ContentMarket");
			proxyContext.BeginPerformanceMarker("ContentMarket");
			DataConverter.WriteString(writer, val.ContentMarket, proxyContext);
			proxyContext.EndPerformanceMarker("ContentMarket");
			CheckBlockedGetProperty("VersionString", proxyContext);
			writer.WriteName("VersionString");
			proxyContext.BeginPerformanceMarker("VersionString");
			DataConverter.WriteString(writer, val.VersionString, proxyContext);
			proxyContext.EndPerformanceMarker("VersionString");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPApp val = (SPApp)((target is SPApp) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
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
			Name = "AssetId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssetId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentMarket",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentMarket",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VersionString",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VersionString",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
