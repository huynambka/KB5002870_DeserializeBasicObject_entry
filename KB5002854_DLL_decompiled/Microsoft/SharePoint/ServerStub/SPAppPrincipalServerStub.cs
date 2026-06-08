using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPAppPrincipal), TargetTypeId = "{a19a4c61-d4c0-4100-9d47-a04be33af6f1}")]
internal class SPAppPrincipalServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "DisplayName", "EndpointAuthorities", "NameIdentifier", "RedirectAddresses" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{a19a4c61-d4c0-4100-9d47-a04be33af6f1}");

	protected override Type TargetType => typeof(SPAppPrincipal);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppPrincipal";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework;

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
		SPAppPrincipal val = (SPAppPrincipal)((target is SPAppPrincipal) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DisplayName":
			CheckBlockedGetProperty("DisplayName", proxyContext);
			return val.DisplayName;
		case "EndpointAuthorities":
			CheckBlockedGetProperty("EndpointAuthorities", proxyContext);
			return val.EndpointAuthorities;
		case "NameIdentifier":
			CheckBlockedGetProperty("NameIdentifier", proxyContext);
			return val.NameIdentifier;
		case "RedirectAddresses":
			CheckBlockedGetProperty("RedirectAddresses", proxyContext);
			return val.RedirectAddresses;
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
		SPAppPrincipal val = (SPAppPrincipal)((target is SPAppPrincipal) ? target : null);
		if (val == null)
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
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			break;
		case "EndpointAuthorities":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EndpointAuthorities", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.EndpointAuthorities, proxyContext);
			break;
		case "NameIdentifier":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NameIdentifier", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.NameIdentifier, proxyContext);
			break;
		case "RedirectAddresses":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RedirectAddresses", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.RedirectAddresses, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPAppPrincipal val = (SPAppPrincipal)((target is SPAppPrincipal) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DisplayName", proxyContext);
			writer.WriteName("DisplayName");
			proxyContext.BeginPerformanceMarker("DisplayName");
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayName");
			CheckBlockedGetProperty("EndpointAuthorities", proxyContext);
			writer.WriteName("EndpointAuthorities");
			proxyContext.BeginPerformanceMarker("EndpointAuthorities");
			DataConverter.WriteAsJsonArray(writer, val.EndpointAuthorities, proxyContext);
			proxyContext.EndPerformanceMarker("EndpointAuthorities");
			CheckBlockedGetProperty("NameIdentifier", proxyContext);
			writer.WriteName("NameIdentifier");
			proxyContext.BeginPerformanceMarker("NameIdentifier");
			DataConverter.WriteString(writer, val.NameIdentifier, proxyContext);
			proxyContext.EndPerformanceMarker("NameIdentifier");
			CheckBlockedGetProperty("RedirectAddresses", proxyContext);
			writer.WriteName("RedirectAddresses");
			proxyContext.BeginPerformanceMarker("RedirectAddresses");
			DataConverter.WriteAsJsonArray(writer, val.RedirectAddresses, proxyContext);
			proxyContext.EndPerformanceMarker("RedirectAddresses");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPAppPrincipal val = (SPAppPrincipal)((target is SPAppPrincipal) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + SPObjectFactory.GetCanonicalId(val);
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
			Name = "EndpointAuthorities",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EndpointAuthorities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NameIdentifier",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NameIdentifier",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RedirectAddresses",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<Uri>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RedirectAddresses",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
