using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(EmbedDataV1), TargetTypeId = "{67742ff3-8503-4ee9-9364-54673d9d73b4}")]
internal class EmbedDataV1ServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[18]
	{
		"AllowHttpsEmbed", "CreatorName", "DatePublishedAt", "Description", "EmbedServiceResponseCode", "ErrorMessage", "Html", "ListId", "PublisherName", "ResponseCode",
		"SiteId", "ThumbnailUrl", "Title", "Type", "UniqueId", "Url", "VideoId", "WebId"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{67742ff3-8503-4ee9-9364-54673d9d73b4}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(EmbedDataV1);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.EmbedDataV1";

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
		EmbedDataV1 val = (EmbedDataV1)((target is EmbedDataV1) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowHttpsEmbed":
			CheckBlockedGetProperty("AllowHttpsEmbed", proxyContext);
			return val.AllowHttpsEmbed;
		case "CreatorName":
			CheckBlockedGetProperty("CreatorName", proxyContext);
			return val.CreatorName;
		case "DatePublishedAt":
			CheckBlockedGetProperty("DatePublishedAt", proxyContext);
			return val.DatePublishedAt;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "EmbedServiceResponseCode":
			CheckBlockedGetProperty("EmbedServiceResponseCode", proxyContext);
			return val.EmbedServiceResponseCode;
		case "ErrorMessage":
			CheckBlockedGetProperty("ErrorMessage", proxyContext);
			return val.ErrorMessage;
		case "Html":
			CheckBlockedGetProperty("Html", proxyContext);
			return val.Html;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.ListId;
		case "PublisherName":
			CheckBlockedGetProperty("PublisherName", proxyContext);
			return val.PublisherName;
		case "ResponseCode":
			CheckBlockedGetProperty("ResponseCode", proxyContext);
			return val.ResponseCode;
		case "SiteId":
			CheckBlockedGetProperty("SiteId", proxyContext);
			return val.SiteId;
		case "ThumbnailUrl":
			CheckBlockedGetProperty("ThumbnailUrl", proxyContext);
			return val.ThumbnailUrl;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "Type":
			CheckBlockedGetProperty("Type", proxyContext);
			return val.Type;
		case "UniqueId":
			CheckBlockedGetProperty("UniqueId", proxyContext);
			return val.UniqueId;
		case "Url":
			CheckBlockedGetProperty("Url", proxyContext);
			return val.Url;
		case "VideoId":
			CheckBlockedGetProperty("VideoId", proxyContext);
			return val.VideoId;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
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
		EmbedDataV1 val = (EmbedDataV1)((target is EmbedDataV1) ? target : null);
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
		case "AllowHttpsEmbed":
			CheckBlockedSetProperty("AllowHttpsEmbed", proxyContext);
			val.AllowHttpsEmbed = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "CreatorName":
			CheckBlockedSetProperty("CreatorName", proxyContext);
			val.CreatorName = DataConverter.ToString(node, proxyContext);
			break;
		case "DatePublishedAt":
			CheckBlockedSetProperty("DatePublishedAt", proxyContext);
			val.DatePublishedAt = DataConverter.ToString(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "EmbedServiceResponseCode":
			CheckBlockedSetProperty("EmbedServiceResponseCode", proxyContext);
			val.EmbedServiceResponseCode = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ErrorMessage":
			CheckBlockedSetProperty("ErrorMessage", proxyContext);
			val.ErrorMessage = DataConverter.ToString(node, proxyContext);
			break;
		case "Html":
			CheckBlockedSetProperty("Html", proxyContext);
			val.Html = DataConverter.ToString(node, proxyContext);
			break;
		case "ListId":
			CheckBlockedSetProperty("ListId", proxyContext);
			val.ListId = DataConverter.ToString(node, proxyContext);
			break;
		case "PublisherName":
			CheckBlockedSetProperty("PublisherName", proxyContext);
			val.PublisherName = DataConverter.ToString(node, proxyContext);
			break;
		case "ResponseCode":
			CheckBlockedSetProperty("ResponseCode", proxyContext);
			val.ResponseCode = DataConverter.ToInt32(node, proxyContext);
			break;
		case "SiteId":
			CheckBlockedSetProperty("SiteId", proxyContext);
			val.SiteId = DataConverter.ToString(node, proxyContext);
			break;
		case "ThumbnailUrl":
			CheckBlockedSetProperty("ThumbnailUrl", proxyContext);
			val.ThumbnailUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "Type":
			CheckBlockedSetProperty("Type", proxyContext);
			val.Type = DataConverter.ToString(node, proxyContext);
			break;
		case "UniqueId":
			CheckBlockedSetProperty("UniqueId", proxyContext);
			val.UniqueId = DataConverter.ToString(node, proxyContext);
			break;
		case "Url":
			CheckBlockedSetProperty("Url", proxyContext);
			val.Url = DataConverter.ToString(node, proxyContext);
			break;
		case "VideoId":
			CheckBlockedSetProperty("VideoId", proxyContext);
			val.VideoId = DataConverter.ToString(node, proxyContext);
			break;
		case "WebId":
			CheckBlockedSetProperty("WebId", proxyContext);
			val.WebId = DataConverter.ToString(node, proxyContext);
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
		EmbedDataV1 val = (EmbedDataV1)((target is EmbedDataV1) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowHttpsEmbed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowHttpsEmbed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowHttpsEmbed, proxyContext);
			break;
		case "CreatorName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatorName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CreatorName, proxyContext);
			break;
		case "DatePublishedAt":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DatePublishedAt", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DatePublishedAt, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
			break;
		case "EmbedServiceResponseCode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EmbedServiceResponseCode", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.EmbedServiceResponseCode, proxyContext);
			break;
		case "ErrorMessage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ErrorMessage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ErrorMessage, proxyContext);
			break;
		case "Html":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Html", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Html, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ListId, proxyContext);
			break;
		case "PublisherName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PublisherName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PublisherName, proxyContext);
			break;
		case "ResponseCode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResponseCode", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ResponseCode, proxyContext);
			break;
		case "SiteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SiteId, proxyContext);
			break;
		case "ThumbnailUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ThumbnailUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ThumbnailUrl, proxyContext);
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
		case "Type":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Type", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Type, proxyContext);
			break;
		case "UniqueId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UniqueId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.UniqueId, proxyContext);
			break;
		case "Url":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Url", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Url, proxyContext);
			break;
		case "VideoId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VideoId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.VideoId, proxyContext);
			break;
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.WebId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		EmbedDataV1 val = (EmbedDataV1)((target is EmbedDataV1) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowHttpsEmbed", proxyContext);
			writer.WriteName("AllowHttpsEmbed");
			proxyContext.BeginPerformanceMarker("AllowHttpsEmbed");
			DataConverter.WriteBoolean(writer, val.AllowHttpsEmbed, proxyContext);
			proxyContext.EndPerformanceMarker("AllowHttpsEmbed");
			CheckBlockedGetProperty("CreatorName", proxyContext);
			writer.WriteName("CreatorName");
			proxyContext.BeginPerformanceMarker("CreatorName");
			DataConverter.WriteString(writer, val.CreatorName, proxyContext);
			proxyContext.EndPerformanceMarker("CreatorName");
			CheckBlockedGetProperty("DatePublishedAt", proxyContext);
			writer.WriteName("DatePublishedAt");
			proxyContext.BeginPerformanceMarker("DatePublishedAt");
			DataConverter.WriteString(writer, val.DatePublishedAt, proxyContext);
			proxyContext.EndPerformanceMarker("DatePublishedAt");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("EmbedServiceResponseCode", proxyContext);
			writer.WriteName("EmbedServiceResponseCode");
			proxyContext.BeginPerformanceMarker("EmbedServiceResponseCode");
			DataConverter.WriteInt32(writer, val.EmbedServiceResponseCode, proxyContext);
			proxyContext.EndPerformanceMarker("EmbedServiceResponseCode");
			CheckBlockedGetProperty("ErrorMessage", proxyContext);
			writer.WriteName("ErrorMessage");
			proxyContext.BeginPerformanceMarker("ErrorMessage");
			DataConverter.WriteString(writer, val.ErrorMessage, proxyContext);
			proxyContext.EndPerformanceMarker("ErrorMessage");
			CheckBlockedGetProperty("Html", proxyContext);
			writer.WriteName("Html");
			proxyContext.BeginPerformanceMarker("Html");
			DataConverter.WriteString(writer, val.Html, proxyContext);
			proxyContext.EndPerformanceMarker("Html");
			CheckBlockedGetProperty("ListId", proxyContext);
			writer.WriteName("ListId");
			proxyContext.BeginPerformanceMarker("ListId");
			DataConverter.WriteString(writer, val.ListId, proxyContext);
			proxyContext.EndPerformanceMarker("ListId");
			CheckBlockedGetProperty("PublisherName", proxyContext);
			writer.WriteName("PublisherName");
			proxyContext.BeginPerformanceMarker("PublisherName");
			DataConverter.WriteString(writer, val.PublisherName, proxyContext);
			proxyContext.EndPerformanceMarker("PublisherName");
			CheckBlockedGetProperty("ResponseCode", proxyContext);
			writer.WriteName("ResponseCode");
			proxyContext.BeginPerformanceMarker("ResponseCode");
			DataConverter.WriteInt32(writer, val.ResponseCode, proxyContext);
			proxyContext.EndPerformanceMarker("ResponseCode");
			CheckBlockedGetProperty("SiteId", proxyContext);
			writer.WriteName("SiteId");
			proxyContext.BeginPerformanceMarker("SiteId");
			DataConverter.WriteString(writer, val.SiteId, proxyContext);
			proxyContext.EndPerformanceMarker("SiteId");
			CheckBlockedGetProperty("ThumbnailUrl", proxyContext);
			writer.WriteName("ThumbnailUrl");
			proxyContext.BeginPerformanceMarker("ThumbnailUrl");
			DataConverter.WriteString(writer, val.ThumbnailUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ThumbnailUrl");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("Type", proxyContext);
			writer.WriteName("Type");
			proxyContext.BeginPerformanceMarker("Type");
			DataConverter.WriteString(writer, val.Type, proxyContext);
			proxyContext.EndPerformanceMarker("Type");
			CheckBlockedGetProperty("UniqueId", proxyContext);
			writer.WriteName("UniqueId");
			proxyContext.BeginPerformanceMarker("UniqueId");
			DataConverter.WriteString(writer, val.UniqueId, proxyContext);
			proxyContext.EndPerformanceMarker("UniqueId");
			CheckBlockedGetProperty("Url", proxyContext);
			writer.WriteName("Url");
			proxyContext.BeginPerformanceMarker("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("Url");
			CheckBlockedGetProperty("VideoId", proxyContext);
			writer.WriteName("VideoId");
			proxyContext.BeginPerformanceMarker("VideoId");
			DataConverter.WriteString(writer, val.VideoId, proxyContext);
			proxyContext.EndPerformanceMarker("VideoId");
			CheckBlockedGetProperty("WebId", proxyContext);
			writer.WriteName("WebId");
			proxyContext.BeginPerformanceMarker("WebId");
			DataConverter.WriteString(writer, val.WebId, proxyContext);
			proxyContext.EndPerformanceMarker("WebId");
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
		EmbedDataV1 val = (EmbedDataV1)((target is EmbedDataV1) ? target : null);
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
		case "AllowHttpsEmbed":
			CheckBlockedSetProperty("AllowHttpsEmbed", proxyContext);
			val.AllowHttpsEmbed = node.ConvertTo<bool>();
			break;
		case "CreatorName":
			CheckBlockedSetProperty("CreatorName", proxyContext);
			val.CreatorName = node.ConvertTo<string>();
			break;
		case "DatePublishedAt":
			CheckBlockedSetProperty("DatePublishedAt", proxyContext);
			val.DatePublishedAt = node.ConvertTo<string>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "EmbedServiceResponseCode":
			CheckBlockedSetProperty("EmbedServiceResponseCode", proxyContext);
			val.EmbedServiceResponseCode = node.ConvertTo<int>();
			break;
		case "ErrorMessage":
			CheckBlockedSetProperty("ErrorMessage", proxyContext);
			val.ErrorMessage = node.ConvertTo<string>();
			break;
		case "Html":
			CheckBlockedSetProperty("Html", proxyContext);
			val.Html = node.ConvertTo<string>();
			break;
		case "ListId":
			CheckBlockedSetProperty("ListId", proxyContext);
			val.ListId = node.ConvertTo<string>();
			break;
		case "PublisherName":
			CheckBlockedSetProperty("PublisherName", proxyContext);
			val.PublisherName = node.ConvertTo<string>();
			break;
		case "ResponseCode":
			CheckBlockedSetProperty("ResponseCode", proxyContext);
			val.ResponseCode = node.ConvertTo<int>();
			break;
		case "SiteId":
			CheckBlockedSetProperty("SiteId", proxyContext);
			val.SiteId = node.ConvertTo<string>();
			break;
		case "ThumbnailUrl":
			CheckBlockedSetProperty("ThumbnailUrl", proxyContext);
			val.ThumbnailUrl = node.ConvertTo<string>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
			break;
		case "Type":
			CheckBlockedSetProperty("Type", proxyContext);
			val.Type = node.ConvertTo<string>();
			break;
		case "UniqueId":
			CheckBlockedSetProperty("UniqueId", proxyContext);
			val.UniqueId = node.ConvertTo<string>();
			break;
		case "Url":
			CheckBlockedSetProperty("Url", proxyContext);
			val.Url = node.ConvertTo<string>();
			break;
		case "VideoId":
			CheckBlockedSetProperty("VideoId", proxyContext);
			val.VideoId = node.ConvertTo<string>();
			break;
		case "WebId":
			CheckBlockedSetProperty("WebId", proxyContext);
			val.WebId = node.ConvertTo<string>();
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
			Name = "AllowHttpsEmbed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowHttpsEmbed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CreatorName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CreatorName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DatePublishedAt",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DatePublishedAt",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EmbedServiceResponseCode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "EmbedServiceResponseCode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ErrorMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ErrorMessage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Html",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Html",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PublisherName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PublisherName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResponseCode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ResponseCode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThumbnailUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ThumbnailUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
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
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Type",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Type",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VideoId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VideoId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
