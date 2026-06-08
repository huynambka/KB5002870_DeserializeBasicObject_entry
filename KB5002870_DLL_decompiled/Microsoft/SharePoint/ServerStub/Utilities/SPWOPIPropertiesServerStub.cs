using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(SPWOPIProperties), TargetTypeId = "{690c6ecd-195f-4ed8-b282-04dfda883845}")]
internal class SPWOPIPropertiesServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "AccessToken", "AccessTokenTtl", "AppIconUrl", "ErrorMessageToDisplay", "RedirectUrl", "WebApplicationUrl" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{690c6ecd-195f-4ed8-b282-04dfda883845}");

	protected override Type TargetType => typeof(SPWOPIProperties);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.WopiProperties";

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
		SPWOPIProperties val = (SPWOPIProperties)((target is SPWOPIProperties) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AccessToken":
			CheckBlockedGetProperty("AccessToken", proxyContext);
			return val.AccessToken;
		case "AccessTokenTtl":
			CheckBlockedGetProperty("AccessTokenTtl", proxyContext);
			return val.AccessTokenTtl;
		case "AppIconUrl":
			CheckBlockedGetProperty("AppIconUrl", proxyContext);
			return val.AppIconUrl;
		case "ErrorMessageToDisplay":
			CheckBlockedGetProperty("ErrorMessageToDisplay", proxyContext);
			return val.ErrorMessageToDisplay;
		case "RedirectUrl":
			CheckBlockedGetProperty("RedirectUrl", proxyContext);
			return val.RedirectUrl;
		case "WebApplicationUrl":
			CheckBlockedGetProperty("WebApplicationUrl", proxyContext);
			return val.WebApplicationUrl;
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
		SPWOPIProperties val = (SPWOPIProperties)((target is SPWOPIProperties) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AccessToken":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AccessToken", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AccessToken, proxyContext);
			break;
		case "AccessTokenTtl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AccessTokenTtl", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.AccessTokenTtl, proxyContext);
			break;
		case "AppIconUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppIconUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AppIconUrl, proxyContext);
			break;
		case "ErrorMessageToDisplay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ErrorMessageToDisplay", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ErrorMessageToDisplay, proxyContext);
			break;
		case "RedirectUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RedirectUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RedirectUrl, proxyContext);
			break;
		case "WebApplicationUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebApplicationUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.WebApplicationUrl, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWOPIProperties val = (SPWOPIProperties)((target is SPWOPIProperties) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AccessToken", proxyContext);
			writer.WriteName("AccessToken");
			proxyContext.BeginPerformanceMarker("AccessToken");
			DataConverter.WriteString(writer, val.AccessToken, proxyContext);
			proxyContext.EndPerformanceMarker("AccessToken");
			CheckBlockedGetProperty("AccessTokenTtl", proxyContext);
			writer.WriteName("AccessTokenTtl");
			proxyContext.BeginPerformanceMarker("AccessTokenTtl");
			DataConverter.WriteInt64(writer, val.AccessTokenTtl, proxyContext);
			proxyContext.EndPerformanceMarker("AccessTokenTtl");
			CheckBlockedGetProperty("AppIconUrl", proxyContext);
			writer.WriteName("AppIconUrl");
			proxyContext.BeginPerformanceMarker("AppIconUrl");
			DataConverter.WriteString(writer, val.AppIconUrl, proxyContext);
			proxyContext.EndPerformanceMarker("AppIconUrl");
			CheckBlockedGetProperty("ErrorMessageToDisplay", proxyContext);
			writer.WriteName("ErrorMessageToDisplay");
			proxyContext.BeginPerformanceMarker("ErrorMessageToDisplay");
			DataConverter.WriteString(writer, val.ErrorMessageToDisplay, proxyContext);
			proxyContext.EndPerformanceMarker("ErrorMessageToDisplay");
			CheckBlockedGetProperty("RedirectUrl", proxyContext);
			writer.WriteName("RedirectUrl");
			proxyContext.BeginPerformanceMarker("RedirectUrl");
			DataConverter.WriteString(writer, val.RedirectUrl, proxyContext);
			proxyContext.EndPerformanceMarker("RedirectUrl");
			CheckBlockedGetProperty("WebApplicationUrl", proxyContext);
			writer.WriteName("WebApplicationUrl");
			proxyContext.BeginPerformanceMarker("WebApplicationUrl");
			DataConverter.WriteString(writer, val.WebApplicationUrl, proxyContext);
			proxyContext.EndPerformanceMarker("WebApplicationUrl");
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
			Name = "AccessToken",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AccessToken",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AccessTokenTtl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "AccessTokenTtl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppIconUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppIconUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ErrorMessageToDisplay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ErrorMessageToDisplay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RedirectUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RedirectUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebApplicationUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebApplicationUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
