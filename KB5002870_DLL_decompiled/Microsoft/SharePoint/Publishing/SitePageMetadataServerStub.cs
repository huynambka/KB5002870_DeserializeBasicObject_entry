using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(SitePageMetadata), TargetTypeId = "{47b3a86a-7f8a-4af8-8d31-c6064b62e03b}")]
internal class SitePageMetadataServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[24]
	{
		"AbsoluteUrl", "BannerImageUrl", "CommentsDisabled", "ContentTypeId", "Description", "DoesUserHaveEditPermission", "FileName", "FirstPublished", "FirstPublishedRelativeTime", "Id",
		"IsPageCheckedOutToCurrentUser", "IsWebWelcomePage", "ListId", "Modified", "ModifiedRelativeTime", "PageLayoutType", "Path", "PromotedState", "SocialBarOnSitePagesDisabled", "Title",
		"UniqueId", "Url", "Version", "VersionInfo"
	};

	private static string[] s_refProperties = new string[2] { "CreatedBy", "LastModifiedBy" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[5] { "CommentsDisabled", "FirstPublishedRelativeTime", "ListId", "ModifiedRelativeTime", "SocialBarOnSitePagesDisabled" };

	private static Guid s_targetTypeId = new Guid("{47b3a86a-7f8a-4af8-8d31-c6064b62e03b}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SitePageMetadata);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.SitePageMetadata";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SitePageMetadata val = (SitePageMetadata)((target is SitePageMetadata) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AbsoluteUrl":
			CheckBlockedGetProperty("AbsoluteUrl", proxyContext);
			return val.AbsoluteUrl;
		case "BannerImageUrl":
			CheckBlockedGetProperty("BannerImageUrl", proxyContext);
			return val.BannerImageUrl;
		case "CommentsDisabled":
			CheckBlockedGetProperty("CommentsDisabled", proxyContext);
			return val.CommentsDisabled;
		case "ContentTypeId":
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			return val.ContentTypeId;
		case "CreatedBy":
			CheckBlockedGetProperty("CreatedBy", proxyContext);
			return val.CreatedBy;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "DoesUserHaveEditPermission":
			CheckBlockedGetProperty("DoesUserHaveEditPermission", proxyContext);
			return val.DoesUserHaveEditPermission;
		case "FileName":
			CheckBlockedGetProperty("FileName", proxyContext);
			return val.FileName;
		case "FirstPublished":
			CheckBlockedGetProperty("FirstPublished", proxyContext);
			return val.FirstPublished;
		case "FirstPublishedRelativeTime":
			CheckBlockedGetProperty("FirstPublishedRelativeTime", proxyContext);
			return val.FirstPublishedRelativeTime;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "IsPageCheckedOutToCurrentUser":
			CheckBlockedGetProperty("IsPageCheckedOutToCurrentUser", proxyContext);
			return val.IsPageCheckedOutToCurrentUser;
		case "IsWebWelcomePage":
			CheckBlockedGetProperty("IsWebWelcomePage", proxyContext);
			return val.IsWebWelcomePage;
		case "LastModifiedBy":
			CheckBlockedGetProperty("LastModifiedBy", proxyContext);
			return val.LastModifiedBy;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.ListId;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return val.Modified;
		case "ModifiedRelativeTime":
			CheckBlockedGetProperty("ModifiedRelativeTime", proxyContext);
			return val.ModifiedRelativeTime;
		case "PageLayoutType":
			CheckBlockedGetProperty("PageLayoutType", proxyContext);
			return val.PageLayoutType;
		case "Path":
			CheckBlockedGetProperty("Path", proxyContext);
			return val.Path;
		case "PromotedState":
			CheckBlockedGetProperty("PromotedState", proxyContext);
			return val.PromotedState;
		case "SocialBarOnSitePagesDisabled":
			CheckBlockedGetProperty("SocialBarOnSitePagesDisabled", proxyContext);
			return val.SocialBarOnSitePagesDisabled;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "UniqueId":
			CheckBlockedGetProperty("UniqueId", proxyContext);
			return val.UniqueId;
		case "Url":
			CheckBlockedGetProperty("Url", proxyContext);
			return val.Url;
		case "Version":
			CheckBlockedGetProperty("Version", proxyContext);
			return val.Version;
		case "VersionInfo":
			CheckBlockedGetProperty("VersionInfo", proxyContext);
			return val.VersionInfo;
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
		SitePageMetadata val = (SitePageMetadata)((target is SitePageMetadata) ? target : null);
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
		case "BannerImageUrl":
			CheckBlockedSetProperty("BannerImageUrl", proxyContext);
			val.BannerImageUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "ContentTypeId":
			CheckBlockedSetProperty("ContentTypeId", proxyContext);
			val.ContentTypeId = DataConverter.ToString(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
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
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SitePageMetadata val = (SitePageMetadata)((target is SitePageMetadata) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AbsoluteUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AbsoluteUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AbsoluteUrl, proxyContext);
			break;
		case "BannerImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BannerImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.BannerImageUrl, proxyContext);
			break;
		case "CommentsDisabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CommentsDisabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CommentsDisabled, proxyContext);
			break;
		case "ContentTypeId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ContentTypeId, proxyContext);
			break;
		case "CreatedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CreatedBy, field.ObjectQuery, proxyContext);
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
		case "DoesUserHaveEditPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DoesUserHaveEditPermission", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DoesUserHaveEditPermission, proxyContext);
			break;
		case "FileName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FileName, proxyContext);
			break;
		case "FirstPublished":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FirstPublished", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.FirstPublished, proxyContext);
			break;
		case "FirstPublishedRelativeTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FirstPublishedRelativeTime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FirstPublishedRelativeTime, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.Id, proxyContext);
			break;
		case "IsPageCheckedOutToCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsPageCheckedOutToCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsPageCheckedOutToCurrentUser, proxyContext);
			break;
		case "IsWebWelcomePage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsWebWelcomePage", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsWebWelcomePage, proxyContext);
			break;
		case "LastModifiedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastModifiedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.LastModifiedBy, field.ObjectQuery, proxyContext);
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
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Modified, proxyContext);
			break;
		case "ModifiedRelativeTime":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ModifiedRelativeTime", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ModifiedRelativeTime, proxyContext);
			break;
		case "PageLayoutType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PageLayoutType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PageLayoutType, proxyContext);
			break;
		case "Path":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Path", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.Path, proxyContext);
			break;
		case "PromotedState":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PromotedState", proxyContext);
			flag = true;
			DataConverter.WriteEnum<PromotedState>(writer, val.PromotedState, proxyContext);
			break;
		case "SocialBarOnSitePagesDisabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SocialBarOnSitePagesDisabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.SocialBarOnSitePagesDisabled, proxyContext);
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
		case "Url":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Url", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Url, proxyContext);
			break;
		case "Version":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Version", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Version, proxyContext);
			break;
		case "VersionInfo":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VersionInfo", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SitePageVersionInfo>(writer, val.VersionInfo, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		SitePageMetadata val = (SitePageMetadata)((target is SitePageMetadata) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AbsoluteUrl", proxyContext);
			writer.WriteName("AbsoluteUrl");
			proxyContext.BeginPerformanceMarker("AbsoluteUrl");
			DataConverter.WriteString(writer, val.AbsoluteUrl, proxyContext);
			proxyContext.EndPerformanceMarker("AbsoluteUrl");
			CheckBlockedGetProperty("BannerImageUrl", proxyContext);
			writer.WriteName("BannerImageUrl");
			proxyContext.BeginPerformanceMarker("BannerImageUrl");
			DataConverter.WriteString(writer, val.BannerImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("BannerImageUrl");
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			writer.WriteName("ContentTypeId");
			proxyContext.BeginPerformanceMarker("ContentTypeId");
			DataConverter.WriteString(writer, val.ContentTypeId, proxyContext);
			proxyContext.EndPerformanceMarker("ContentTypeId");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("DoesUserHaveEditPermission", proxyContext);
			writer.WriteName("DoesUserHaveEditPermission");
			proxyContext.BeginPerformanceMarker("DoesUserHaveEditPermission");
			DataConverter.WriteBoolean(writer, val.DoesUserHaveEditPermission, proxyContext);
			proxyContext.EndPerformanceMarker("DoesUserHaveEditPermission");
			CheckBlockedGetProperty("FileName", proxyContext);
			writer.WriteName("FileName");
			proxyContext.BeginPerformanceMarker("FileName");
			DataConverter.WriteString(writer, val.FileName, proxyContext);
			proxyContext.EndPerformanceMarker("FileName");
			CheckBlockedGetProperty("FirstPublished", proxyContext);
			writer.WriteName("FirstPublished");
			proxyContext.BeginPerformanceMarker("FirstPublished");
			DataConverter.WriteDateTime(writer, val.FirstPublished, proxyContext);
			proxyContext.EndPerformanceMarker("FirstPublished");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteInt32(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsPageCheckedOutToCurrentUser", proxyContext);
			writer.WriteName("IsPageCheckedOutToCurrentUser");
			proxyContext.BeginPerformanceMarker("IsPageCheckedOutToCurrentUser");
			DataConverter.WriteBoolean(writer, val.IsPageCheckedOutToCurrentUser, proxyContext);
			proxyContext.EndPerformanceMarker("IsPageCheckedOutToCurrentUser");
			CheckBlockedGetProperty("IsWebWelcomePage", proxyContext);
			writer.WriteName("IsWebWelcomePage");
			proxyContext.BeginPerformanceMarker("IsWebWelcomePage");
			DataConverter.WriteBoolean(writer, val.IsWebWelcomePage, proxyContext);
			proxyContext.EndPerformanceMarker("IsWebWelcomePage");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, val.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("PageLayoutType", proxyContext);
			writer.WriteName("PageLayoutType");
			proxyContext.BeginPerformanceMarker("PageLayoutType");
			DataConverter.WriteString(writer, val.PageLayoutType, proxyContext);
			proxyContext.EndPerformanceMarker("PageLayoutType");
			CheckBlockedGetProperty("Path", proxyContext);
			writer.WriteName("Path");
			proxyContext.BeginPerformanceMarker("Path");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.Path, proxyContext);
			proxyContext.EndPerformanceMarker("Path");
			CheckBlockedGetProperty("PromotedState", proxyContext);
			writer.WriteName("PromotedState");
			proxyContext.BeginPerformanceMarker("PromotedState");
			DataConverter.WriteEnum<PromotedState>(writer, val.PromotedState, proxyContext);
			proxyContext.EndPerformanceMarker("PromotedState");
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
			CheckBlockedGetProperty("Url", proxyContext);
			writer.WriteName("Url");
			proxyContext.BeginPerformanceMarker("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("Url");
			CheckBlockedGetProperty("Version", proxyContext);
			writer.WriteName("Version");
			proxyContext.BeginPerformanceMarker("Version");
			DataConverter.WriteString(writer, val.Version, proxyContext);
			proxyContext.EndPerformanceMarker("Version");
			CheckBlockedGetProperty("VersionInfo", proxyContext);
			writer.WriteName("VersionInfo");
			proxyContext.BeginPerformanceMarker("VersionInfo");
			DataConverter.WriteAsJson<SitePageVersionInfo>(writer, val.VersionInfo, proxyContext);
			proxyContext.EndPerformanceMarker("VersionInfo");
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
		SitePageMetadata val = (SitePageMetadata)((target is SitePageMetadata) ? target : null);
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
		case "BannerImageUrl":
			CheckBlockedSetProperty("BannerImageUrl", proxyContext);
			val.BannerImageUrl = node.ConvertTo<string>();
			break;
		case "ContentTypeId":
			CheckBlockedSetProperty("ContentTypeId", proxyContext);
			val.ContentTypeId = node.ConvertTo<string>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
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
			Name = "AbsoluteUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AbsoluteUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BannerImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BannerImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CommentsDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CommentsDisabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CreatedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(UserInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CreatedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DoesUserHaveEditPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DoesUserHaveEditPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FileName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FileName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FirstPublished",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "FirstPublished",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FirstPublishedRelativeTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FirstPublishedRelativeTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsPageCheckedOutToCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsPageCheckedOutToCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsWebWelcomePage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsWebWelcomePage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastModifiedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(UserInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LastModifiedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ListId",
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
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Modified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ModifiedRelativeTime",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ModifiedRelativeTime",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PageLayoutType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PageLayoutType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Path",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Path",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PromotedState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PromotedState),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(PromotedState)0,
			OriginalName = "PromotedState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SocialBarOnSitePagesDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SocialBarOnSitePagesDisabled",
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "UniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Version",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Version",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VersionInfo",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SitePageVersionInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VersionInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
