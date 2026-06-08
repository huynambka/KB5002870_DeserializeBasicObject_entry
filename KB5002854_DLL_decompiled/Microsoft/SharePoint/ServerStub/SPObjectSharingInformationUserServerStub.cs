using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPObjectSharingInformationUser), TargetTypeId = "{f7b7fe66-58a7-4843-882d-99af0d97992b}")]
internal class SPObjectSharingInformationUserServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[16]
	{
		"CustomRoleNames", "Department", "Email", "HasEditPermission", "HasReviewPermission", "HasViewPermission", "Id", "IsDomainGroup", "IsExternalUser", "IsMemberOfGroup",
		"IsSiteAdmin", "JobTitle", "LoginName", "Name", "Picture", "SipAddress"
	};

	private static string[] s_refProperties = new string[2] { "Principal", "User" };

	private static Guid s_targetTypeId = new Guid("{f7b7fe66-58a7-4843-882d-99af0d97992b}");

	protected override Type TargetType => typeof(SPObjectSharingInformationUser);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ObjectSharingInformationUser";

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
		SPObjectSharingInformationUser val = (SPObjectSharingInformationUser)((target is SPObjectSharingInformationUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CustomRoleNames":
			CheckBlockedGetProperty("CustomRoleNames", proxyContext);
			return val.CustomRoleNames;
		case "Department":
			CheckBlockedGetProperty("Department", proxyContext);
			return val.Department;
		case "Email":
			CheckBlockedGetProperty("Email", proxyContext);
			return val.Email;
		case "HasEditPermission":
			CheckBlockedGetProperty("HasEditPermission", proxyContext);
			return val.HasEditPermission;
		case "HasReviewPermission":
			CheckBlockedGetProperty("HasReviewPermission", proxyContext);
			return val.HasReviewPermission;
		case "HasViewPermission":
			CheckBlockedGetProperty("HasViewPermission", proxyContext);
			return val.HasViewPermission;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "IsDomainGroup":
			CheckBlockedGetProperty("IsDomainGroup", proxyContext);
			return val.IsDomainGroup;
		case "IsExternalUser":
			CheckBlockedGetProperty("IsExternalUser", proxyContext);
			return val.IsExternalUser;
		case "IsMemberOfGroup":
			CheckBlockedGetProperty("IsMemberOfGroup", proxyContext);
			return val.IsMemberOfGroup;
		case "IsSiteAdmin":
			CheckBlockedGetProperty("IsSiteAdmin", proxyContext);
			return val.IsSiteAdmin;
		case "JobTitle":
			CheckBlockedGetProperty("JobTitle", proxyContext);
			return val.JobTitle;
		case "LoginName":
			CheckBlockedGetProperty("LoginName", proxyContext);
			return val.LoginName;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "Picture":
			CheckBlockedGetProperty("Picture", proxyContext);
			return val.Picture;
		case "Principal":
			CheckBlockedGetProperty("Principal", proxyContext);
			return val.Principal;
		case "SipAddress":
			CheckBlockedGetProperty("SipAddress", proxyContext);
			return val.SipAddress;
		case "User":
			CheckBlockedGetProperty("User", proxyContext);
			return val.User;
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
		SPObjectSharingInformationUser val = (SPObjectSharingInformationUser)((target is SPObjectSharingInformationUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CustomRoleNames":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomRoleNames", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CustomRoleNames, proxyContext);
			break;
		case "Department":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Department", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Department, proxyContext);
			break;
		case "Email":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Email", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Email, proxyContext);
			break;
		case "HasEditPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasEditPermission", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasEditPermission, proxyContext);
			break;
		case "HasReviewPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasReviewPermission", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasReviewPermission, proxyContext);
			break;
		case "HasViewPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasViewPermission", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasViewPermission, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ID, proxyContext);
			break;
		case "IsDomainGroup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDomainGroup", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsDomainGroup, proxyContext);
			break;
		case "IsExternalUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsExternalUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsExternalUser, proxyContext);
			break;
		case "IsMemberOfGroup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMemberOfGroup", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsMemberOfGroup, proxyContext);
			break;
		case "IsSiteAdmin":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSiteAdmin", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSiteAdmin, proxyContext);
			break;
		case "JobTitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("JobTitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.JobTitle, proxyContext);
			break;
		case "LoginName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LoginName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LoginName, proxyContext);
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
		case "Picture":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Picture", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Picture, proxyContext);
			break;
		case "Principal":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Principal", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Principal, field.ObjectQuery, proxyContext);
			break;
		case "SipAddress":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SipAddress", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SipAddress, proxyContext);
			break;
		case "User":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("User", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.User, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPObjectSharingInformationUser val = (SPObjectSharingInformationUser)((target is SPObjectSharingInformationUser) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CustomRoleNames", proxyContext);
			writer.WriteName("CustomRoleNames");
			proxyContext.BeginPerformanceMarker("CustomRoleNames");
			DataConverter.WriteString(writer, val.CustomRoleNames, proxyContext);
			proxyContext.EndPerformanceMarker("CustomRoleNames");
			CheckBlockedGetProperty("Department", proxyContext);
			writer.WriteName("Department");
			proxyContext.BeginPerformanceMarker("Department");
			DataConverter.WriteString(writer, val.Department, proxyContext);
			proxyContext.EndPerformanceMarker("Department");
			CheckBlockedGetProperty("Email", proxyContext);
			writer.WriteName("Email");
			proxyContext.BeginPerformanceMarker("Email");
			DataConverter.WriteString(writer, val.Email, proxyContext);
			proxyContext.EndPerformanceMarker("Email");
			CheckBlockedGetProperty("HasEditPermission", proxyContext);
			writer.WriteName("HasEditPermission");
			proxyContext.BeginPerformanceMarker("HasEditPermission");
			DataConverter.WriteBoolean(writer, val.HasEditPermission, proxyContext);
			proxyContext.EndPerformanceMarker("HasEditPermission");
			CheckBlockedGetProperty("HasReviewPermission", proxyContext);
			writer.WriteName("HasReviewPermission");
			proxyContext.BeginPerformanceMarker("HasReviewPermission");
			DataConverter.WriteBoolean(writer, val.HasReviewPermission, proxyContext);
			proxyContext.EndPerformanceMarker("HasReviewPermission");
			CheckBlockedGetProperty("HasViewPermission", proxyContext);
			writer.WriteName("HasViewPermission");
			proxyContext.BeginPerformanceMarker("HasViewPermission");
			DataConverter.WriteBoolean(writer, val.HasViewPermission, proxyContext);
			proxyContext.EndPerformanceMarker("HasViewPermission");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteInt32(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsDomainGroup", proxyContext);
			writer.WriteName("IsDomainGroup");
			proxyContext.BeginPerformanceMarker("IsDomainGroup");
			DataConverter.WriteBoolean(writer, val.IsDomainGroup, proxyContext);
			proxyContext.EndPerformanceMarker("IsDomainGroup");
			CheckBlockedGetProperty("IsExternalUser", proxyContext);
			writer.WriteName("IsExternalUser");
			proxyContext.BeginPerformanceMarker("IsExternalUser");
			DataConverter.WriteBoolean(writer, val.IsExternalUser, proxyContext);
			proxyContext.EndPerformanceMarker("IsExternalUser");
			CheckBlockedGetProperty("IsMemberOfGroup", proxyContext);
			writer.WriteName("IsMemberOfGroup");
			proxyContext.BeginPerformanceMarker("IsMemberOfGroup");
			DataConverter.WriteBoolean(writer, val.IsMemberOfGroup, proxyContext);
			proxyContext.EndPerformanceMarker("IsMemberOfGroup");
			CheckBlockedGetProperty("IsSiteAdmin", proxyContext);
			writer.WriteName("IsSiteAdmin");
			proxyContext.BeginPerformanceMarker("IsSiteAdmin");
			DataConverter.WriteBoolean(writer, val.IsSiteAdmin, proxyContext);
			proxyContext.EndPerformanceMarker("IsSiteAdmin");
			CheckBlockedGetProperty("JobTitle", proxyContext);
			writer.WriteName("JobTitle");
			proxyContext.BeginPerformanceMarker("JobTitle");
			DataConverter.WriteString(writer, val.JobTitle, proxyContext);
			proxyContext.EndPerformanceMarker("JobTitle");
			CheckBlockedGetProperty("LoginName", proxyContext);
			writer.WriteName("LoginName");
			proxyContext.BeginPerformanceMarker("LoginName");
			DataConverter.WriteString(writer, val.LoginName, proxyContext);
			proxyContext.EndPerformanceMarker("LoginName");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Picture", proxyContext);
			writer.WriteName("Picture");
			proxyContext.BeginPerformanceMarker("Picture");
			DataConverter.WriteString(writer, val.Picture, proxyContext);
			proxyContext.EndPerformanceMarker("Picture");
			CheckBlockedGetProperty("SipAddress", proxyContext);
			writer.WriteName("SipAddress");
			proxyContext.BeginPerformanceMarker("SipAddress");
			DataConverter.WriteString(writer, val.SipAddress, proxyContext);
			proxyContext.EndPerformanceMarker("SipAddress");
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
			Name = "CustomRoleNames",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomRoleNames",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Department",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Department",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Email",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Email",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasEditPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasEditPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasReviewPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasReviewPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasViewPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasViewPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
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
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDomainGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDomainGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsExternalUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsExternalUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMemberOfGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMemberOfGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSiteAdmin",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSiteAdmin",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "JobTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "JobTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LoginName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LoginName",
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
			Name = "Picture",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Picture",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Principal",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPrincipal),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Principal",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SipAddress",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SipAddress",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "User",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "User",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
