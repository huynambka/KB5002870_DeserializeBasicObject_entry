using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SharingResult), TargetTypeId = "{aeb0dda7-3371-4e99-8063-9aff83bb44e6}")]
internal class SharingResultServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[9] { "ErrorMessage", "IconUrl", "InvitedUsers", "Name", "PermissionsPageRelativeUrl", "StatusCode", "UniquelyPermissionedUsers", "Url", "UsersAddedToGroup" };

	private static string[] s_refProperties = new string[3] { "GroupsSharedWith", "GroupUsersAddedTo", "UsersWithAccessRequests" };

	private static Guid s_targetTypeId = new Guid("{aeb0dda7-3371-4e99-8063-9aff83bb44e6}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharingResult);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.SharingResult";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingResult val = (SharingResult)((target is SharingResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ErrorMessage":
			CheckBlockedGetProperty("ErrorMessage", proxyContext);
			return val.ErrorMessage;
		case "GroupsSharedWith":
			CheckBlockedGetProperty("GroupsSharedWith", proxyContext);
			return val.GroupsSharedWith;
		case "GroupUsersAddedTo":
			CheckBlockedGetProperty("GroupUsersAddedTo", proxyContext);
			return val.GroupUsersAddedTo;
		case "IconUrl":
			CheckBlockedGetProperty("IconUrl", proxyContext);
			return val.IconUrl;
		case "InvitedUsers":
			CheckBlockedGetProperty("InvitedUsers", proxyContext);
			return val.InvitedUsers;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "PermissionsPageRelativeUrl":
			CheckBlockedGetProperty("PermissionsPageRelativeUrl", proxyContext);
			return val.PermissionsPageRelativeUrl;
		case "StatusCode":
			CheckBlockedGetProperty("StatusCode", proxyContext);
			return val.StatusCode;
		case "UniquelyPermissionedUsers":
			CheckBlockedGetProperty("UniquelyPermissionedUsers", proxyContext);
			return val.UniquelyPermissionedUsers;
		case "Url":
			CheckBlockedGetProperty("Url", proxyContext);
			return val.Url;
		case "UsersAddedToGroup":
			CheckBlockedGetProperty("UsersAddedToGroup", proxyContext);
			return val.UsersAddedToGroup;
		case "UsersWithAccessRequests":
			CheckBlockedGetProperty("UsersWithAccessRequests", proxyContext);
			return val.UsersWithAccessRequests;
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
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SharingResult val = (SharingResult)((target is SharingResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ErrorMessage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ErrorMessage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ErrorMessage, proxyContext);
			break;
		case "GroupsSharedWith":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupsSharedWith", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.GroupsSharedWith, field.ObjectQuery, proxyContext);
			break;
		case "GroupUsersAddedTo":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupUsersAddedTo", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.GroupUsersAddedTo, field.ObjectQuery, proxyContext);
			break;
		case "IconUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IconUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.IconUrl, proxyContext);
			break;
		case "InvitedUsers":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InvitedUsers", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.InvitedUsers, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		case "PermissionsPageRelativeUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionsPageRelativeUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PermissionsPageRelativeUrl, proxyContext);
			break;
		case "StatusCode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusCode", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SharingOperationStatusCode>(writer, val.StatusCode, proxyContext);
			break;
		case "UniquelyPermissionedUsers":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UniquelyPermissionedUsers", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.UniquelyPermissionedUsers, proxyContext);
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
		case "UsersAddedToGroup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UsersAddedToGroup", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.UsersAddedToGroup, proxyContext);
			break;
		case "UsersWithAccessRequests":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UsersWithAccessRequests", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.UsersWithAccessRequests, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		SharingResult val = (SharingResult)((target is SharingResult) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ErrorMessage", proxyContext);
			writer.WriteName("ErrorMessage");
			proxyContext.BeginPerformanceMarker("ErrorMessage");
			DataConverter.WriteString(writer, val.ErrorMessage, proxyContext);
			proxyContext.EndPerformanceMarker("ErrorMessage");
			CheckBlockedGetProperty("IconUrl", proxyContext);
			writer.WriteName("IconUrl");
			proxyContext.BeginPerformanceMarker("IconUrl");
			DataConverter.WriteString(writer, val.IconUrl, proxyContext);
			proxyContext.EndPerformanceMarker("IconUrl");
			CheckBlockedGetProperty("InvitedUsers", proxyContext);
			writer.WriteName("InvitedUsers");
			proxyContext.BeginPerformanceMarker("InvitedUsers");
			DataConverter.WriteList(writer, val.InvitedUsers, proxyContext);
			proxyContext.EndPerformanceMarker("InvitedUsers");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("PermissionsPageRelativeUrl", proxyContext);
			writer.WriteName("PermissionsPageRelativeUrl");
			proxyContext.BeginPerformanceMarker("PermissionsPageRelativeUrl");
			DataConverter.WriteString(writer, val.PermissionsPageRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionsPageRelativeUrl");
			CheckBlockedGetProperty("StatusCode", proxyContext);
			writer.WriteName("StatusCode");
			proxyContext.BeginPerformanceMarker("StatusCode");
			DataConverter.WriteEnum<SharingOperationStatusCode>(writer, val.StatusCode, proxyContext);
			proxyContext.EndPerformanceMarker("StatusCode");
			CheckBlockedGetProperty("UniquelyPermissionedUsers", proxyContext);
			writer.WriteName("UniquelyPermissionedUsers");
			proxyContext.BeginPerformanceMarker("UniquelyPermissionedUsers");
			DataConverter.WriteList(writer, val.UniquelyPermissionedUsers, proxyContext);
			proxyContext.EndPerformanceMarker("UniquelyPermissionedUsers");
			CheckBlockedGetProperty("Url", proxyContext);
			writer.WriteName("Url");
			proxyContext.BeginPerformanceMarker("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("Url");
			CheckBlockedGetProperty("UsersAddedToGroup", proxyContext);
			writer.WriteName("UsersAddedToGroup");
			proxyContext.BeginPerformanceMarker("UsersAddedToGroup");
			DataConverter.WriteList(writer, val.UsersAddedToGroup, proxyContext);
			proxyContext.EndPerformanceMarker("UsersAddedToGroup");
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
			Name = "ErrorMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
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
			Name = "GroupsSharedWith",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroupCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupsSharedWith",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupUsersAddedTo",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroup),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupUsersAddedTo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IconUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IconUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InvitedUsers",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<SPInvitationCreationResult>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InvitedUsers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionsPageRelativeUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PermissionsPageRelativeUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StatusCode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingOperationStatusCode),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingOperationStatusCode)0,
			OriginalName = "StatusCode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UniquelyPermissionedUsers",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<UserSharingResult>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UniquelyPermissionedUsers",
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
			ReadOnly = true,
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
			Name = "UsersAddedToGroup",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<UserSharingResult>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UsersAddedToGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UsersWithAccessRequests",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPSharingUserCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UsersWithAccessRequests",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
