using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes;

[ServerStub(typeof(LikedByInformation), TargetTypeId = "{d0a2024e-2cd7-4b35-815c-2e4e6c9a11d2}")]
internal class LikedByInformationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "isLikedByUser", "likeCount" };

	private static string[] s_refProperties = new string[1] { "likedBy" };

	private static Guid s_targetTypeId = new Guid("{d0a2024e-2cd7-4b35-815c-2e4e6c9a11d2}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(LikedByInformation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Likes.likedByInformation";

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
		LikedByInformation val = (LikedByInformation)((target is LikedByInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "isLikedByUser":
			CheckBlockedGetProperty("isLikedByUser", proxyContext);
			return val.IsLikedByUser;
		case "likeCount":
			CheckBlockedGetProperty("likeCount", proxyContext);
			return val.LikeCount;
		case "likedBy":
			CheckBlockedGetProperty("likedBy", proxyContext);
			return val.LikedBy;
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
		LikedByInformation val = (LikedByInformation)((target is LikedByInformation) ? target : null);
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
		case "isLikedByUser":
			CheckBlockedSetProperty("isLikedByUser", proxyContext);
			val.IsLikedByUser = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "likeCount":
			CheckBlockedSetProperty("likeCount", proxyContext);
			val.LikeCount = DataConverter.ToInt64(node, proxyContext);
			break;
		case "likedBy":
			CheckBlockedSetProperty("likedBy", proxyContext);
			val.LikedBy = DataConverter.GetObject<LikeEntitySet>(node, proxyContext);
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
		LikedByInformation val = (LikedByInformation)((target is LikedByInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "isLikedByUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("isLikedByUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsLikedByUser, proxyContext);
			break;
		case "likeCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("likeCount", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.LikeCount, proxyContext);
			break;
		case "likedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("likedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.LikedBy, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		LikedByInformation val = (LikedByInformation)((target is LikedByInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("isLikedByUser", proxyContext);
			writer.WriteName("isLikedByUser");
			proxyContext.BeginPerformanceMarker("isLikedByUser");
			DataConverter.WriteBoolean(writer, val.IsLikedByUser, proxyContext);
			proxyContext.EndPerformanceMarker("isLikedByUser");
			CheckBlockedGetProperty("likeCount", proxyContext);
			writer.WriteName("likeCount");
			proxyContext.BeginPerformanceMarker("likeCount");
			DataConverter.WriteInt64(writer, val.LikeCount, proxyContext);
			proxyContext.EndPerformanceMarker("likeCount");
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
		LikedByInformation val = (LikedByInformation)((target is LikedByInformation) ? target : null);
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
		case "isLikedByUser":
			CheckBlockedSetProperty("isLikedByUser", proxyContext);
			val.IsLikedByUser = node.ConvertTo<bool>();
			break;
		case "likeCount":
			CheckBlockedSetProperty("likeCount", proxyContext);
			val.LikeCount = node.ConvertTo<long>();
			break;
		case "likedBy":
			CheckBlockedSetProperty("likedBy", proxyContext);
			val.LikedBy = node.ConvertTo<LikeEntitySet>();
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
			Name = "isLikedByUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsLikedByUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "likeCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "LikeCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "likedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LikeEntitySet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LikedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
