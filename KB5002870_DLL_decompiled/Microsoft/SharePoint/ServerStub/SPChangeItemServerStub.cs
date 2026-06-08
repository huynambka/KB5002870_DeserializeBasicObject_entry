using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPChangeItem), TargetTypeId = "{3e4716ac-a622-4d48-bc14-3fecabd52e21}")]
internal class SPChangeItemServerStub : SPChangeServerStub
{
	private static string[] s_valueProperties = new string[19]
	{
		"ActivityType", "ContentTypeId", "Editor", "EditorEmailHint", "EditorLoginName", "FileSystemObjectType", "FileType", "Hashtag", "Hidden", "ItemId",
		"ListId", "ListTemplate", "ListTitle", "ServerRelativeUrl", "SharedByUser", "SharedWithUsers", "Title", "UniqueId", "WebId"
	};

	private static string[] s_refProperties = new string[0];

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[10] { "ActivityType", "ContentTypeId", "EditorLoginName", "FileSystemObjectType", "FileType", "Hashtag", "Hidden", "ListTemplate", "ListTitle", "Title" };

	private static Guid s_targetTypeId = new Guid("{3e4716ac-a622-4d48-bc14-3fecabd52e21}");

	protected override Type TargetType => typeof(SPChangeItem);

	protected override Type TargetBaseType => typeof(SPChange);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ChangeItem";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPChangeItem val = (SPChangeItem)((target is SPChangeItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActivityType":
			CheckBlockedGetProperty("ActivityType", proxyContext);
			return val.ActivityType;
		case "ContentTypeId":
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			return val.ContentTypeId;
		case "Editor":
			CheckBlockedGetProperty("Editor", proxyContext);
			return val.Editor;
		case "EditorEmailHint":
			CheckBlockedGetProperty("EditorEmailHint", proxyContext);
			return val.EditorEmailHint;
		case "EditorLoginName":
			CheckBlockedGetProperty("EditorLoginName", proxyContext);
			return val.EditorLoginName;
		case "FileSystemObjectType":
			CheckBlockedGetProperty("FileSystemObjectType", proxyContext);
			return val.FileSystemObjectType;
		case "FileType":
			CheckBlockedGetProperty("FileType", proxyContext);
			return val.FileType;
		case "Hashtag":
			CheckBlockedGetProperty("Hashtag", proxyContext);
			return val.Hashtag;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "ItemId":
			CheckBlockedGetProperty("ItemId", proxyContext);
			return val.Id;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.ListId;
		case "ListTemplate":
			CheckBlockedGetProperty("ListTemplate", proxyContext);
			return val.ListTemplate;
		case "ListTitle":
			CheckBlockedGetProperty("ListTitle", proxyContext);
			return val.ListTitle;
		case "ServerRelativeUrl":
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			return val.ServerRelativeUrl;
		case "SharedByUser":
			CheckBlockedGetProperty("SharedByUser", proxyContext);
			return val.SharedByUser;
		case "SharedWithUsers":
			CheckBlockedGetProperty("SharedWithUsers", proxyContext);
			return val.SharedWithUsers;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "UniqueId":
			CheckBlockedGetProperty("UniqueId", proxyContext);
			return val.UniqueId_Client;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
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
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPChangeItem val = (SPChangeItem)((target is SPChangeItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ActivityType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActivityType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPChangeActivityType>(writer, val.ActivityType, proxyContext);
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
			DataConverter.WriteString(writer, val.Editor, proxyContext);
			break;
		case "EditorEmailHint":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EditorEmailHint", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EditorEmailHint, proxyContext);
			break;
		case "EditorLoginName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EditorLoginName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EditorLoginName, proxyContext);
			break;
		case "FileSystemObjectType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileSystemObjectType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFileSystemObjectType>(writer, val.FileSystemObjectType, proxyContext);
			break;
		case "FileType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FileType, proxyContext);
			break;
		case "Hashtag":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hashtag", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Hashtag, proxyContext);
			break;
		case "Hidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			break;
		case "ItemId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemId", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.Id, proxyContext);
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
		case "ListTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListTemplate", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPListTemplateType>(writer, val.ListTemplate, proxyContext);
			break;
		case "ListTitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListTitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ListTitle, proxyContext);
			break;
		case "ServerRelativeUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			break;
		case "SharedByUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharedByUser", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SharedWithUser>(writer, val.SharedByUser, proxyContext);
			break;
		case "SharedWithUsers":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharedWithUsers", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SharedWithUserCollection>(writer, val.SharedWithUsers, proxyContext);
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
			DataConverter.WriteGuid(writer, val.UniqueId_Client, proxyContext);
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
		SPChangeItem val = (SPChangeItem)((target is SPChangeItem) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Editor", proxyContext);
			writer.WriteName("Editor");
			proxyContext.BeginPerformanceMarker("Editor");
			DataConverter.WriteString(writer, val.Editor, proxyContext);
			proxyContext.EndPerformanceMarker("Editor");
			CheckBlockedGetProperty("EditorEmailHint", proxyContext);
			writer.WriteName("EditorEmailHint");
			proxyContext.BeginPerformanceMarker("EditorEmailHint");
			DataConverter.WriteString(writer, val.EditorEmailHint, proxyContext);
			proxyContext.EndPerformanceMarker("EditorEmailHint");
			CheckBlockedGetProperty("ItemId", proxyContext);
			writer.WriteName("ItemId");
			proxyContext.BeginPerformanceMarker("ItemId");
			DataConverter.WriteInt32(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("ItemId");
			CheckBlockedGetProperty("ListId", proxyContext);
			writer.WriteName("ListId");
			proxyContext.BeginPerformanceMarker("ListId");
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			proxyContext.EndPerformanceMarker("ListId");
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			writer.WriteName("ServerRelativeUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeUrl");
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeUrl");
			CheckBlockedGetProperty("SharedByUser", proxyContext);
			writer.WriteName("SharedByUser");
			proxyContext.BeginPerformanceMarker("SharedByUser");
			DataConverter.WriteAsJson<SharedWithUser>(writer, val.SharedByUser, proxyContext);
			proxyContext.EndPerformanceMarker("SharedByUser");
			CheckBlockedGetProperty("SharedWithUsers", proxyContext);
			writer.WriteName("SharedWithUsers");
			proxyContext.BeginPerformanceMarker("SharedWithUsers");
			DataConverter.WriteAsJson<SharedWithUserCollection>(writer, val.SharedWithUsers, proxyContext);
			proxyContext.EndPerformanceMarker("SharedWithUsers");
			CheckBlockedGetProperty("UniqueId", proxyContext);
			writer.WriteName("UniqueId");
			proxyContext.BeginPerformanceMarker("UniqueId");
			DataConverter.WriteGuid(writer, val.UniqueId_Client, proxyContext);
			proxyContext.EndPerformanceMarker("UniqueId");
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
			Name = "ActivityType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPChangeActivityType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPChangeActivityType)0,
			OriginalName = "ActivityType",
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
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPContentTypeId),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)default(SPContentTypeId),
			OriginalName = "ContentTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Editor",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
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
			Name = "EditorEmailHint",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EditorEmailHint",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EditorLoginName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EditorLoginName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FileSystemObjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPFileSystemObjectType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFileSystemObjectType)0,
			OriginalName = "FileSystemObjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FileType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FileType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hashtag",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Hashtag",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Hidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemId",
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
			Name = "ListTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPListTemplateType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPListTemplateType)0,
			OriginalName = "ListTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativeUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativeUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharedByUser",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharedWithUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharedByUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharedWithUsers",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharedWithUserCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharedWithUsers",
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
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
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
			OriginalName = "UniqueId_Client",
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
			PropertyType = typeof(Guid),
			ReadOnly = true,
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
