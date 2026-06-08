using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(VariationLabel), TargetTypeId = "{fd2e4d24-40a9-4e14-9233-05afe7bca149}")]
internal class VariationLabelServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[6] { "DisplayName", "IsSource", "Language", "Locale", "Title", "TopWebUrl" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{fd2e4d24-40a9-4e14-9233-05afe7bca149}");

	protected override Type TargetType => typeof(VariationLabel);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.VariationLabel";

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
		VariationLabel val = (VariationLabel)((target is VariationLabel) ? target : null);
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
		case "IsSource":
			CheckBlockedGetProperty("IsSource", proxyContext);
			return val.IsSource;
		case "Language":
			CheckBlockedGetProperty("Language", proxyContext);
			return val.Language;
		case "Locale":
			CheckBlockedGetProperty("Locale", proxyContext);
			return val.Locale;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "TopWebUrl":
			CheckBlockedGetProperty("TopWebUrl", proxyContext);
			return val.TopWebUrl;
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
		VariationLabel val = (VariationLabel)((target is VariationLabel) ? target : null);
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
		case "IsSource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSource", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSource, proxyContext);
			break;
		case "Language":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Language", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Language, proxyContext);
			break;
		case "Locale":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Locale", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Locale, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title, proxyContext);
			break;
		case "TopWebUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TopWebUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TopWebUrl, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		VariationLabel val = (VariationLabel)((target is VariationLabel) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DisplayName", proxyContext);
			writer.WriteName("DisplayName");
			proxyContext.BeginPerformanceMarker("DisplayName");
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayName");
			CheckBlockedGetProperty("IsSource", proxyContext);
			writer.WriteName("IsSource");
			proxyContext.BeginPerformanceMarker("IsSource");
			DataConverter.WriteBoolean(writer, val.IsSource, proxyContext);
			proxyContext.EndPerformanceMarker("IsSource");
			CheckBlockedGetProperty("Language", proxyContext);
			writer.WriteName("Language");
			proxyContext.BeginPerformanceMarker("Language");
			DataConverter.WriteString(writer, val.Language, proxyContext);
			proxyContext.EndPerformanceMarker("Language");
			CheckBlockedGetProperty("Locale", proxyContext);
			writer.WriteName("Locale");
			proxyContext.BeginPerformanceMarker("Locale");
			DataConverter.WriteString(writer, val.Locale, proxyContext);
			proxyContext.EndPerformanceMarker("Locale");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("TopWebUrl", proxyContext);
			writer.WriteName("TopWebUrl");
			proxyContext.BeginPerformanceMarker("TopWebUrl");
			DataConverter.WriteString(writer, val.TopWebUrl, proxyContext);
			proxyContext.EndPerformanceMarker("TopWebUrl");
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
			RequiredRight = ResourceRight.None,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.None,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Language",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Language",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.None,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Locale",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Locale",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.None,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.None,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TopWebUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TopWebUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.None,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
