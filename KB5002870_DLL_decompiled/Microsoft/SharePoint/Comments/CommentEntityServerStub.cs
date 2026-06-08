using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments.Client;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.Comments;

[ServerStub(typeof(CommentEntity), TargetTypeId = "{cf92a455-8511-4d0f-a0c2-22f4406cd04b}")]
internal class CommentEntityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[12]
	{
		"author", "createdDate", "id", "isLikedByUser", "isReply", "itemId", "likeCount", "listId", "mentions", "parentId",
		"replyCount", "text"
	};

	private static string[] s_refProperties = new string[2] { "likedBy", "replies" };

	private static Guid s_targetTypeId = new Guid("{cf92a455-8511-4d0f-a0c2-22f4406cd04b}");

	private static string[] s_keyProperties = new string[1] { "id" };

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(CommentEntity);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Comments.comment";

	protected override string DeleteMethodName => "DeleteComment";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static void Like_MethodProxy(CommentEntity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Like();
	}

	private static void Unlike_MethodProxy(CommentEntity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Unlike();
	}

	private static void DeleteComment_MethodProxy(CommentEntity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteComment();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommentEntity val = (CommentEntity)((target is CommentEntity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Like":
			isVoid = true;
			CheckBlockedMethod("Like", proxyContext);
			Like_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Unlike":
			isVoid = true;
			CheckBlockedMethod("Unlike", proxyContext);
			Unlike_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteComment":
			isVoid = true;
			CheckBlockedMethod("DeleteComment", proxyContext);
			DeleteComment_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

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
		CommentEntity val = (CommentEntity)((target is CommentEntity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "author":
			CheckBlockedGetProperty("author", proxyContext);
			return val.Author;
		case "createdDate":
			CheckBlockedGetProperty("createdDate", proxyContext);
			return val.CreatedDate;
		case "id":
			CheckBlockedGetProperty("id", proxyContext);
			return val.Id;
		case "isLikedByUser":
			CheckBlockedGetProperty("isLikedByUser", proxyContext);
			return val.IsLikedByUser;
		case "isReply":
			CheckBlockedGetProperty("isReply", proxyContext);
			return val.IsReply;
		case "itemId":
			CheckBlockedGetProperty("itemId", proxyContext);
			return val.ItemId;
		case "likeCount":
			CheckBlockedGetProperty("likeCount", proxyContext);
			return val.LikeCount;
		case "likedBy":
			CheckBlockedGetProperty("likedBy", proxyContext);
			return val.LikedBy;
		case "listId":
			CheckBlockedGetProperty("listId", proxyContext);
			return val.ListId;
		case "mentions":
			CheckBlockedGetProperty("mentions", proxyContext);
			return val.Mentions;
		case "parentId":
			CheckBlockedGetProperty("parentId", proxyContext);
			return val.ParentId;
		case "replies":
			CheckBlockedGetProperty("replies", proxyContext);
			return val.Replies;
		case "replyCount":
			CheckBlockedGetProperty("replyCount", proxyContext);
			return val.ReplyCount;
		case "text":
			CheckBlockedGetProperty("text", proxyContext);
			return val.Text;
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
		CommentEntity val = (CommentEntity)((target is CommentEntity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "author":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("author", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<Principal>(writer, val.Author, proxyContext);
			break;
		case "createdDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("createdDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.CreatedDate, proxyContext);
			break;
		case "id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("id", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Id, proxyContext);
			break;
		case "isLikedByUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("isLikedByUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsLikedByUser, proxyContext);
			break;
		case "isReply":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("isReply", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsReply, proxyContext);
			break;
		case "itemId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("itemId", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ItemId, proxyContext);
			break;
		case "likeCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("likeCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.LikeCount, proxyContext);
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
		case "listId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("listId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			break;
		case "mentions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("mentions", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.Mentions, proxyContext);
			break;
		case "parentId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("parentId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ParentId, proxyContext);
			break;
		case "replies":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("replies", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Replies, field.ObjectQuery, proxyContext);
			break;
		case "replyCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("replyCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ReplyCount, proxyContext);
			break;
		case "text":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("text", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Text, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		CommentEntity val = (CommentEntity)((target is CommentEntity) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("author", proxyContext);
			writer.WriteName("author");
			proxyContext.BeginPerformanceMarker("author");
			DataConverter.WriteAsJson<Principal>(writer, val.Author, proxyContext);
			proxyContext.EndPerformanceMarker("author");
			CheckBlockedGetProperty("createdDate", proxyContext);
			writer.WriteName("createdDate");
			proxyContext.BeginPerformanceMarker("createdDate");
			DataConverter.WriteDateTime(writer, val.CreatedDate, proxyContext);
			proxyContext.EndPerformanceMarker("createdDate");
			CheckBlockedGetProperty("id", proxyContext);
			writer.WriteName("id");
			proxyContext.BeginPerformanceMarker("id");
			DataConverter.WriteString(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("id");
			CheckBlockedGetProperty("isLikedByUser", proxyContext);
			writer.WriteName("isLikedByUser");
			proxyContext.BeginPerformanceMarker("isLikedByUser");
			DataConverter.WriteBoolean(writer, val.IsLikedByUser, proxyContext);
			proxyContext.EndPerformanceMarker("isLikedByUser");
			CheckBlockedGetProperty("isReply", proxyContext);
			writer.WriteName("isReply");
			proxyContext.BeginPerformanceMarker("isReply");
			DataConverter.WriteBoolean(writer, val.IsReply, proxyContext);
			proxyContext.EndPerformanceMarker("isReply");
			CheckBlockedGetProperty("itemId", proxyContext);
			writer.WriteName("itemId");
			proxyContext.BeginPerformanceMarker("itemId");
			DataConverter.WriteInt32(writer, val.ItemId, proxyContext);
			proxyContext.EndPerformanceMarker("itemId");
			CheckBlockedGetProperty("likeCount", proxyContext);
			writer.WriteName("likeCount");
			proxyContext.BeginPerformanceMarker("likeCount");
			DataConverter.WriteInt32(writer, val.LikeCount, proxyContext);
			proxyContext.EndPerformanceMarker("likeCount");
			CheckBlockedGetProperty("listId", proxyContext);
			writer.WriteName("listId");
			proxyContext.BeginPerformanceMarker("listId");
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			proxyContext.EndPerformanceMarker("listId");
			CheckBlockedGetProperty("mentions", proxyContext);
			writer.WriteName("mentions");
			proxyContext.BeginPerformanceMarker("mentions");
			DataConverter.WriteAsJsonArray(writer, val.Mentions, proxyContext);
			proxyContext.EndPerformanceMarker("mentions");
			CheckBlockedGetProperty("parentId", proxyContext);
			writer.WriteName("parentId");
			proxyContext.BeginPerformanceMarker("parentId");
			DataConverter.WriteString(writer, val.ParentId, proxyContext);
			proxyContext.EndPerformanceMarker("parentId");
			CheckBlockedGetProperty("replyCount", proxyContext);
			writer.WriteName("replyCount");
			proxyContext.BeginPerformanceMarker("replyCount");
			DataConverter.WriteInt32(writer, val.ReplyCount, proxyContext);
			proxyContext.EndPerformanceMarker("replyCount");
			CheckBlockedGetProperty("text", proxyContext);
			writer.WriteName("text");
			proxyContext.BeginPerformanceMarker("text");
			DataConverter.WriteString(writer, val.Text, proxyContext);
			proxyContext.EndPerformanceMarker("text");
		}
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		CommentEntity val = (CommentEntity)((target is CommentEntity) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.UrlPath;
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

	private static void Like_MethodProxy(CommentEntity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Like();
	}

	private static void Unlike_MethodProxy(CommentEntity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Unlike();
	}

	private static void DeleteComment_MethodProxy(CommentEntity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteComment();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CommentEntity val = (CommentEntity)((target is CommentEntity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Like":
			isVoid = true;
			CheckBlockedMethod("Like", proxyContext);
			Like_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Unlike":
			isVoid = true;
			CheckBlockedMethod("Unlike", proxyContext);
			Unlike_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteComment":
			isVoid = true;
			CheckBlockedMethod("DeleteComment", proxyContext);
			DeleteComment_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		yield return new MethodInformation
		{
			Name = "DeleteComment",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "DeleteComment",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "Like",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Like",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "Unlike",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Unlike",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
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
			Name = "author",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Principal),
			ReadOnly = true,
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
			Name = "createdDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "CreatedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "isLikedByUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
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
			Name = "isReply",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsReply",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "itemId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ItemId",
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
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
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
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LikedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "listId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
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
			Name = "mentions",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Identity[]),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Mentions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "parentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParentId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "replies",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReplyEntitySet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Replies",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "replyCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ReplyCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "text",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Text",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
