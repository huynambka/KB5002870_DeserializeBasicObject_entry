using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Packaging;

[ServerStub(typeof(SPAppDetails), TargetTypeId = "{393dbb05-a6c5-4159-83a7-dd70055ad640}")]
internal class SPAppDetailsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[5] { "EulaUrl", "PrivacyUrl", "Publisher", "ShortDescription", "SupportUrl" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{393dbb05-a6c5-4159-83a7-dd70055ad640}");

	protected override Type TargetType => typeof(SPAppDetails);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Packaging.AppDetails";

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
		SPAppDetails val = (SPAppDetails)((target is SPAppDetails) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "EulaUrl":
			CheckBlockedGetProperty("EulaUrl", proxyContext);
			return val.EulaUrl;
		case "PrivacyUrl":
			CheckBlockedGetProperty("PrivacyUrl", proxyContext);
			return val.PrivacyUrl;
		case "Publisher":
			CheckBlockedGetProperty("Publisher", proxyContext);
			return val.Publisher;
		case "ShortDescription":
			CheckBlockedGetProperty("ShortDescription", proxyContext);
			return val.ShortDescription;
		case "SupportUrl":
			CheckBlockedGetProperty("SupportUrl", proxyContext);
			return val.SupportUrl;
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
		SPAppDetails val = (SPAppDetails)((target is SPAppDetails) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "EulaUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EulaUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EulaUrl, proxyContext);
			break;
		case "PrivacyUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PrivacyUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PrivacyUrl, proxyContext);
			break;
		case "Publisher":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Publisher", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Publisher, proxyContext);
			break;
		case "ShortDescription":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShortDescription", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ShortDescription, proxyContext);
			break;
		case "SupportUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SupportUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SupportUrl, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPAppDetails val = (SPAppDetails)((target is SPAppDetails) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("EulaUrl", proxyContext);
			writer.WriteName("EulaUrl");
			proxyContext.BeginPerformanceMarker("EulaUrl");
			DataConverter.WriteString(writer, val.EulaUrl, proxyContext);
			proxyContext.EndPerformanceMarker("EulaUrl");
			CheckBlockedGetProperty("PrivacyUrl", proxyContext);
			writer.WriteName("PrivacyUrl");
			proxyContext.BeginPerformanceMarker("PrivacyUrl");
			DataConverter.WriteString(writer, val.PrivacyUrl, proxyContext);
			proxyContext.EndPerformanceMarker("PrivacyUrl");
			CheckBlockedGetProperty("Publisher", proxyContext);
			writer.WriteName("Publisher");
			proxyContext.BeginPerformanceMarker("Publisher");
			DataConverter.WriteString(writer, val.Publisher, proxyContext);
			proxyContext.EndPerformanceMarker("Publisher");
			CheckBlockedGetProperty("ShortDescription", proxyContext);
			writer.WriteName("ShortDescription");
			proxyContext.BeginPerformanceMarker("ShortDescription");
			DataConverter.WriteString(writer, val.ShortDescription, proxyContext);
			proxyContext.EndPerformanceMarker("ShortDescription");
			CheckBlockedGetProperty("SupportUrl", proxyContext);
			writer.WriteName("SupportUrl");
			proxyContext.BeginPerformanceMarker("SupportUrl");
			DataConverter.WriteString(writer, val.SupportUrl, proxyContext);
			proxyContext.EndPerformanceMarker("SupportUrl");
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
			Name = "EulaUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EulaUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PrivacyUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PrivacyUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Publisher",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Publisher",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShortDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ShortDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SupportUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SupportUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
