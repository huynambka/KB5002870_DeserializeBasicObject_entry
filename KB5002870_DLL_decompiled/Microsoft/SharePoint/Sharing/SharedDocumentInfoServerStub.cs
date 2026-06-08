using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ServerStub(typeof(SharedDocumentInfo), TargetTypeId = "{69b0b2dd-3d9b-4657-a913-20b3fb8a33f2}")]
internal class SharedDocumentInfoServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[29]
	{
		"Author", "CallerStack", "ContentTypeId", "Editor", "Extension", "FileLeafRef", "FileRef", "IsContainer", "LinkingUrl", "ListId",
		"ListItemId", "MediaBaseUrl", "Modified", "OfficeBundleGenerate", "OfficeBundleGetFragment", "PdfConversionUrl", "ProgId", "ServerRedirectedEmbedUrl", "ServerRedirectedPreviewUrl", "ServerRedirectedUrl",
		"SiteId", "SiteUrl", "SpResourceUrl", "ThumbnailUrl", "Title", "UniqueId", "UrlPath", "VideoManifestUrl", "WebId"
	};

	private static string[] s_refProperties = new string[0];

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[8] { "CallerStack", "MediaBaseUrl", "OfficeBundleGenerate", "OfficeBundleGetFragment", "PdfConversionUrl", "SpResourceUrl", "ThumbnailUrl", "VideoManifestUrl" };

	private static Guid s_targetTypeId = new Guid("{69b0b2dd-3d9b-4657-a913-20b3fb8a33f2}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharedDocumentInfo);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SharedDocumentInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharedDocumentInfo val = (SharedDocumentInfo)((target is SharedDocumentInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Author":
			CheckBlockedGetProperty("Author", proxyContext);
			return val.Author;
		case "CallerStack":
			CheckBlockedGetProperty("CallerStack", proxyContext);
			return val.CallerStack;
		case "ContentTypeId":
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			return val.ContentTypeId;
		case "Editor":
			CheckBlockedGetProperty("Editor", proxyContext);
			return val.Editor;
		case "Extension":
			CheckBlockedGetProperty("Extension", proxyContext);
			return val.Extension;
		case "FileLeafRef":
			CheckBlockedGetProperty("FileLeafRef", proxyContext);
			return val.FileLeafRef;
		case "FileRef":
			CheckBlockedGetProperty("FileRef", proxyContext);
			return val.FileRef;
		case "IsContainer":
			CheckBlockedGetProperty("IsContainer", proxyContext);
			return val.IsContainer;
		case "LinkingUrl":
			CheckBlockedGetProperty("LinkingUrl", proxyContext);
			return val.LinkingUrl;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.ListId;
		case "ListItemId":
			CheckBlockedGetProperty("ListItemId", proxyContext);
			return val.ListItemId;
		case "MediaBaseUrl":
			CheckBlockedGetProperty("MediaBaseUrl", proxyContext);
			return val.MediaBaseUrl;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return val.Modified;
		case "OfficeBundleGenerate":
			CheckBlockedGetProperty("OfficeBundleGenerate", proxyContext);
			return val.OfficeBundleGenerate;
		case "OfficeBundleGetFragment":
			CheckBlockedGetProperty("OfficeBundleGetFragment", proxyContext);
			return val.OfficeBundleGetFragment;
		case "PdfConversionUrl":
			CheckBlockedGetProperty("PdfConversionUrl", proxyContext);
			return val.PdfConversionUrl;
		case "ProgId":
			CheckBlockedGetProperty("ProgId", proxyContext);
			return val.ProgId;
		case "ServerRedirectedEmbedUrl":
			CheckBlockedGetProperty("ServerRedirectedEmbedUrl", proxyContext);
			return val.ServerRedirectedEmbedUrl;
		case "ServerRedirectedPreviewUrl":
			CheckBlockedGetProperty("ServerRedirectedPreviewUrl", proxyContext);
			return val.ServerRedirectedPreviewUrl;
		case "ServerRedirectedUrl":
			CheckBlockedGetProperty("ServerRedirectedUrl", proxyContext);
			return val.ServerRedirectedUrl;
		case "SiteId":
			CheckBlockedGetProperty("SiteId", proxyContext);
			return val.SiteId;
		case "SiteUrl":
			CheckBlockedGetProperty("SiteUrl", proxyContext);
			return val.SiteUrl;
		case "SpResourceUrl":
			CheckBlockedGetProperty("SpResourceUrl", proxyContext);
			return val.SpResourceUrl;
		case "ThumbnailUrl":
			CheckBlockedGetProperty("ThumbnailUrl", proxyContext);
			return val.ThumbnailUrl;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "UniqueId":
			CheckBlockedGetProperty("UniqueId", proxyContext);
			return val.UniqueId;
		case "UrlPath":
			CheckBlockedGetProperty("UrlPath", proxyContext);
			return val.UrlPath;
		case "VideoManifestUrl":
			CheckBlockedGetProperty("VideoManifestUrl", proxyContext);
			return val.VideoManifestUrl;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharedDocumentInfo val = (SharedDocumentInfo)((target is SharedDocumentInfo) ? target : null);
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
		case "Author":
			CheckBlockedSetProperty("Author", proxyContext);
			val.Author = DataConverter.GetObject<Principal>(node, proxyContext);
			break;
		case "ContentTypeId":
			CheckBlockedSetProperty("ContentTypeId", proxyContext);
			val.ContentTypeId = DataConverter.GetObject<SPContentTypeId>(node, proxyContext);
			break;
		case "Editor":
			CheckBlockedSetProperty("Editor", proxyContext);
			val.Editor = DataConverter.GetObject<Principal>(node, proxyContext);
			break;
		case "Extension":
			CheckBlockedSetProperty("Extension", proxyContext);
			val.Extension = DataConverter.ToString(node, proxyContext);
			break;
		case "FileLeafRef":
			CheckBlockedSetProperty("FileLeafRef", proxyContext);
			val.FileLeafRef = DataConverter.ToString(node, proxyContext);
			break;
		case "FileRef":
			CheckBlockedSetProperty("FileRef", proxyContext);
			val.FileRef = DataConverter.ToString(node, proxyContext);
			break;
		case "IsContainer":
			CheckBlockedSetProperty("IsContainer", proxyContext);
			val.IsContainer = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "LinkingUrl":
			CheckBlockedSetProperty("LinkingUrl", proxyContext);
			val.LinkingUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "ListId":
			CheckBlockedSetProperty("ListId", proxyContext);
			val.ListId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "ListItemId":
			CheckBlockedSetProperty("ListItemId", proxyContext);
			val.ListItemId = DataConverter.ToInt32(node, proxyContext);
			break;
		case "Modified":
			CheckBlockedSetProperty("Modified", proxyContext);
			val.Modified = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ProgId":
			CheckBlockedSetProperty("ProgId", proxyContext);
			val.ProgId = DataConverter.ToString(node, proxyContext);
			break;
		case "ServerRedirectedEmbedUrl":
			CheckBlockedSetProperty("ServerRedirectedEmbedUrl", proxyContext);
			val.ServerRedirectedEmbedUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "ServerRedirectedPreviewUrl":
			CheckBlockedSetProperty("ServerRedirectedPreviewUrl", proxyContext);
			val.ServerRedirectedPreviewUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "ServerRedirectedUrl":
			CheckBlockedSetProperty("ServerRedirectedUrl", proxyContext);
			val.ServerRedirectedUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "SiteId":
			CheckBlockedSetProperty("SiteId", proxyContext);
			val.SiteId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "SiteUrl":
			CheckBlockedSetProperty("SiteUrl", proxyContext);
			val.SiteUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "UniqueId":
			CheckBlockedSetProperty("UniqueId", proxyContext);
			val.UniqueId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "UrlPath":
			CheckBlockedSetProperty("UrlPath", proxyContext);
			val.UrlPath = DataConverter.ToString(node, proxyContext);
			break;
		case "WebId":
			CheckBlockedSetProperty("WebId", proxyContext);
			val.WebId = DataConverter.ToGuid(node, proxyContext);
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

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SharedDocumentInfo val = (SharedDocumentInfo)((target is SharedDocumentInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Author":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Author", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<Principal>(writer, val.Author, proxyContext);
			break;
		case "CallerStack":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CallerStack", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CallerStack, proxyContext);
			break;
		case "ContentTypeId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPContentTypeId>(writer, val.ContentTypeId, proxyContext);
			break;
		case "Editor":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Editor", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<Principal>(writer, val.Editor, proxyContext);
			break;
		case "Extension":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Extension", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Extension, proxyContext);
			break;
		case "FileLeafRef":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileLeafRef", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FileLeafRef, proxyContext);
			break;
		case "FileRef":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileRef", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FileRef, proxyContext);
			break;
		case "IsContainer":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsContainer", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsContainer, proxyContext);
			break;
		case "LinkingUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkingUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LinkingUrl, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			break;
		case "ListItemId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListItemId", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ListItemId, proxyContext);
			break;
		case "MediaBaseUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MediaBaseUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.MediaBaseUrl, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Modified, proxyContext);
			break;
		case "OfficeBundleGenerate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OfficeBundleGenerate", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.OfficeBundleGenerate, proxyContext);
			break;
		case "OfficeBundleGetFragment":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OfficeBundleGetFragment", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.OfficeBundleGetFragment, proxyContext);
			break;
		case "PdfConversionUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PdfConversionUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PdfConversionUrl, proxyContext);
			break;
		case "ProgId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProgId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ProgId, proxyContext);
			break;
		case "ServerRedirectedEmbedUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRedirectedEmbedUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRedirectedEmbedUrl, proxyContext);
			break;
		case "ServerRedirectedPreviewUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRedirectedPreviewUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRedirectedPreviewUrl, proxyContext);
			break;
		case "ServerRedirectedUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRedirectedUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRedirectedUrl, proxyContext);
			break;
		case "SiteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			break;
		case "SiteUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SiteUrl, proxyContext);
			break;
		case "SpResourceUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SpResourceUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SpResourceUrl, proxyContext);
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
		case "UniqueId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UniqueId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.UniqueId, proxyContext);
			break;
		case "UrlPath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UrlPath", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.UrlPath, proxyContext);
			break;
		case "VideoManifestUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VideoManifestUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.VideoManifestUrl, proxyContext);
			break;
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SharedDocumentInfo val = (SharedDocumentInfo)((target is SharedDocumentInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Author", proxyContext);
			writer.WriteName("Author");
			proxyContext.BeginPerformanceMarker("Author");
			DataConverter.WriteAsJson<Principal>(writer, val.Author, proxyContext);
			proxyContext.EndPerformanceMarker("Author");
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			writer.WriteName("ContentTypeId");
			proxyContext.BeginPerformanceMarker("ContentTypeId");
			DataConverter.WriteAsJson<SPContentTypeId>(writer, val.ContentTypeId, proxyContext);
			proxyContext.EndPerformanceMarker("ContentTypeId");
			CheckBlockedGetProperty("Editor", proxyContext);
			writer.WriteName("Editor");
			proxyContext.BeginPerformanceMarker("Editor");
			DataConverter.WriteAsJson<Principal>(writer, val.Editor, proxyContext);
			proxyContext.EndPerformanceMarker("Editor");
			CheckBlockedGetProperty("Extension", proxyContext);
			writer.WriteName("Extension");
			proxyContext.BeginPerformanceMarker("Extension");
			DataConverter.WriteString(writer, val.Extension, proxyContext);
			proxyContext.EndPerformanceMarker("Extension");
			CheckBlockedGetProperty("FileLeafRef", proxyContext);
			writer.WriteName("FileLeafRef");
			proxyContext.BeginPerformanceMarker("FileLeafRef");
			DataConverter.WriteString(writer, val.FileLeafRef, proxyContext);
			proxyContext.EndPerformanceMarker("FileLeafRef");
			CheckBlockedGetProperty("FileRef", proxyContext);
			writer.WriteName("FileRef");
			proxyContext.BeginPerformanceMarker("FileRef");
			DataConverter.WriteString(writer, val.FileRef, proxyContext);
			proxyContext.EndPerformanceMarker("FileRef");
			CheckBlockedGetProperty("IsContainer", proxyContext);
			writer.WriteName("IsContainer");
			proxyContext.BeginPerformanceMarker("IsContainer");
			DataConverter.WriteBoolean(writer, val.IsContainer, proxyContext);
			proxyContext.EndPerformanceMarker("IsContainer");
			CheckBlockedGetProperty("LinkingUrl", proxyContext);
			writer.WriteName("LinkingUrl");
			proxyContext.BeginPerformanceMarker("LinkingUrl");
			DataConverter.WriteString(writer, val.LinkingUrl, proxyContext);
			proxyContext.EndPerformanceMarker("LinkingUrl");
			CheckBlockedGetProperty("ListId", proxyContext);
			writer.WriteName("ListId");
			proxyContext.BeginPerformanceMarker("ListId");
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			proxyContext.EndPerformanceMarker("ListId");
			CheckBlockedGetProperty("ListItemId", proxyContext);
			writer.WriteName("ListItemId");
			proxyContext.BeginPerformanceMarker("ListItemId");
			DataConverter.WriteInt32(writer, val.ListItemId, proxyContext);
			proxyContext.EndPerformanceMarker("ListItemId");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, val.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("ProgId", proxyContext);
			writer.WriteName("ProgId");
			proxyContext.BeginPerformanceMarker("ProgId");
			DataConverter.WriteString(writer, val.ProgId, proxyContext);
			proxyContext.EndPerformanceMarker("ProgId");
			CheckBlockedGetProperty("ServerRedirectedEmbedUrl", proxyContext);
			writer.WriteName("ServerRedirectedEmbedUrl");
			proxyContext.BeginPerformanceMarker("ServerRedirectedEmbedUrl");
			DataConverter.WriteString(writer, val.ServerRedirectedEmbedUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRedirectedEmbedUrl");
			CheckBlockedGetProperty("ServerRedirectedPreviewUrl", proxyContext);
			writer.WriteName("ServerRedirectedPreviewUrl");
			proxyContext.BeginPerformanceMarker("ServerRedirectedPreviewUrl");
			DataConverter.WriteString(writer, val.ServerRedirectedPreviewUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRedirectedPreviewUrl");
			CheckBlockedGetProperty("ServerRedirectedUrl", proxyContext);
			writer.WriteName("ServerRedirectedUrl");
			proxyContext.BeginPerformanceMarker("ServerRedirectedUrl");
			DataConverter.WriteString(writer, val.ServerRedirectedUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRedirectedUrl");
			CheckBlockedGetProperty("SiteId", proxyContext);
			writer.WriteName("SiteId");
			proxyContext.BeginPerformanceMarker("SiteId");
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			proxyContext.EndPerformanceMarker("SiteId");
			CheckBlockedGetProperty("SiteUrl", proxyContext);
			writer.WriteName("SiteUrl");
			proxyContext.BeginPerformanceMarker("SiteUrl");
			DataConverter.WriteString(writer, val.SiteUrl, proxyContext);
			proxyContext.EndPerformanceMarker("SiteUrl");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("UniqueId", proxyContext);
			writer.WriteName("UniqueId");
			proxyContext.BeginPerformanceMarker("UniqueId");
			DataConverter.WriteGuid(writer, val.UniqueId, proxyContext);
			proxyContext.EndPerformanceMarker("UniqueId");
			CheckBlockedGetProperty("UrlPath", proxyContext);
			writer.WriteName("UrlPath");
			proxyContext.BeginPerformanceMarker("UrlPath");
			DataConverter.WriteString(writer, val.UrlPath, proxyContext);
			proxyContext.EndPerformanceMarker("UrlPath");
			CheckBlockedGetProperty("WebId", proxyContext);
			writer.WriteName("WebId");
			proxyContext.BeginPerformanceMarker("WebId");
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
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
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharedDocumentInfo val = (SharedDocumentInfo)((target is SharedDocumentInfo) ? target : null);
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
		case "Author":
			CheckBlockedSetProperty("Author", proxyContext);
			val.Author = node.ConvertTo<Principal>();
			break;
		case "ContentTypeId":
			CheckBlockedSetProperty("ContentTypeId", proxyContext);
			val.ContentTypeId = node.ConvertTo<SPContentTypeId>();
			break;
		case "Editor":
			CheckBlockedSetProperty("Editor", proxyContext);
			val.Editor = node.ConvertTo<Principal>();
			break;
		case "Extension":
			CheckBlockedSetProperty("Extension", proxyContext);
			val.Extension = node.ConvertTo<string>();
			break;
		case "FileLeafRef":
			CheckBlockedSetProperty("FileLeafRef", proxyContext);
			val.FileLeafRef = node.ConvertTo<string>();
			break;
		case "FileRef":
			CheckBlockedSetProperty("FileRef", proxyContext);
			val.FileRef = node.ConvertTo<string>();
			break;
		case "IsContainer":
			CheckBlockedSetProperty("IsContainer", proxyContext);
			val.IsContainer = node.ConvertTo<bool>();
			break;
		case "LinkingUrl":
			CheckBlockedSetProperty("LinkingUrl", proxyContext);
			val.LinkingUrl = node.ConvertTo<string>();
			break;
		case "ListId":
			CheckBlockedSetProperty("ListId", proxyContext);
			val.ListId = node.ConvertTo<Guid>();
			break;
		case "ListItemId":
			CheckBlockedSetProperty("ListItemId", proxyContext);
			val.ListItemId = node.ConvertTo<int>();
			break;
		case "Modified":
			CheckBlockedSetProperty("Modified", proxyContext);
			val.Modified = node.ConvertTo<DateTime>();
			break;
		case "ProgId":
			CheckBlockedSetProperty("ProgId", proxyContext);
			val.ProgId = node.ConvertTo<string>();
			break;
		case "ServerRedirectedEmbedUrl":
			CheckBlockedSetProperty("ServerRedirectedEmbedUrl", proxyContext);
			val.ServerRedirectedEmbedUrl = node.ConvertTo<string>();
			break;
		case "ServerRedirectedPreviewUrl":
			CheckBlockedSetProperty("ServerRedirectedPreviewUrl", proxyContext);
			val.ServerRedirectedPreviewUrl = node.ConvertTo<string>();
			break;
		case "ServerRedirectedUrl":
			CheckBlockedSetProperty("ServerRedirectedUrl", proxyContext);
			val.ServerRedirectedUrl = node.ConvertTo<string>();
			break;
		case "SiteId":
			CheckBlockedSetProperty("SiteId", proxyContext);
			val.SiteId = node.ConvertTo<Guid>();
			break;
		case "SiteUrl":
			CheckBlockedSetProperty("SiteUrl", proxyContext);
			val.SiteUrl = node.ConvertTo<string>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
			break;
		case "UniqueId":
			CheckBlockedSetProperty("UniqueId", proxyContext);
			val.UniqueId = node.ConvertTo<Guid>();
			break;
		case "UrlPath":
			CheckBlockedSetProperty("UrlPath", proxyContext);
			val.UrlPath = node.ConvertTo<string>();
			break;
		case "WebId":
			CheckBlockedSetProperty("WebId", proxyContext);
			val.WebId = node.ConvertTo<Guid>();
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
			Name = "Author",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Principal),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Author",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CallerStack",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CallerStack",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPContentTypeId),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)default(SPContentTypeId),
			OriginalName = "ContentTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Editor",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Principal),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Editor",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Extension",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Extension",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FileLeafRef",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FileLeafRef",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FileRef",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FileRef",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsContainer",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsContainer",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkingUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkingUrl",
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
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListItemId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ListItemId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MediaBaseUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MediaBaseUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Modified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Modified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OfficeBundleGenerate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OfficeBundleGenerate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OfficeBundleGetFragment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OfficeBundleGetFragment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PdfConversionUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PdfConversionUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProgId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProgId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRedirectedEmbedUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRedirectedEmbedUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRedirectedPreviewUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRedirectedPreviewUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRedirectedUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRedirectedUrl",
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
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SpResourceUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SpResourceUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThumbnailUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ThumbnailUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "UniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "UniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UrlPath",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UrlPath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VideoManifestUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VideoManifestUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
