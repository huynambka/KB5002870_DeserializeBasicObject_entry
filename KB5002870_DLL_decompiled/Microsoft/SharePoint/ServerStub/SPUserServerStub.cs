using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPUser), TargetTypeId = "{ae70d2a4-ec46-4ed9-9b1e-9d0245754463}")]
internal class SPUserServerStub : SPPrincipalServerStub
{
	private static string[] s_valueProperties = new string[5] { "Email", "IsEmailAuthenticationGuestUser", "IsShareByEmailGuestUser", "IsSiteAdmin", "UserId" };

	private static string[] s_refProperties = new string[2] { "Alerts", "Groups" };

	private static Guid s_targetTypeId = new Guid("{ae70d2a4-ec46-4ed9-9b1e-9d0245754463}");

	private static string[] s_keyProperties = new string[1] { "LoginName" };

	protected override Type TargetType => typeof(SPUser);

	protected override Type TargetBaseType => typeof(SPPrincipal);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.User";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPUser target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPUser target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete_Client();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUser val = (SPUser)((target is SPUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUser val = (SPUser)((target is SPUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Alerts":
			CheckBlockedGetProperty("Alerts", proxyContext);
			return val.Alerts;
		case "Email":
			CheckBlockedGetProperty("Email", proxyContext);
			return val.Email;
		case "Groups":
			CheckBlockedGetProperty("Groups", proxyContext);
			return val.Groups;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return ((SPMember)val).ID;
		case "IsEmailAuthenticationGuestUser":
			CheckBlockedGetProperty("IsEmailAuthenticationGuestUser", proxyContext);
			return val.IsEmailAuthenticationGuestUser;
		case "IsHiddenInUI":
			CheckBlockedGetProperty("IsHiddenInUI", proxyContext);
			return ((SPPrincipal)val).IsHiddenInUI;
		case "IsShareByEmailGuestUser":
			CheckBlockedGetProperty("IsShareByEmailGuestUser", proxyContext);
			return val.IsShareByEmailGuestUser;
		case "IsSiteAdmin":
			CheckBlockedGetProperty("IsSiteAdmin", proxyContext);
			return val.IsSiteAdmin;
		case "LoginName":
			CheckBlockedGetProperty("LoginName", proxyContext);
			return ((SPPrincipal)val).LoginName;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return ((SPPrincipal)val).Name;
		case "PrincipalType":
			CheckBlockedGetProperty("PrincipalType", proxyContext);
			return ((SPPrincipal)val).PrincipalType;
		case "UserId":
			CheckBlockedGetProperty("UserId", proxyContext);
			return val.UserId;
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
		SPUser val = (SPUser)((target is SPUser) ? target : null);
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
		case "Email":
			CheckBlockedSetProperty("Email", proxyContext);
			val.Email = DataConverter.ToString(node, proxyContext);
			break;
		case "IsSiteAdmin":
			CheckBlockedSetProperty("IsSiteAdmin", proxyContext);
			val.IsSiteAdmin = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			((SPPrincipal)val).Name = DataConverter.ToString(node, proxyContext);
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
		SPUser val = (SPUser)((target is SPUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Alerts":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Alerts", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Alerts, field.ObjectQuery, proxyContext);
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
		case "Groups":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Groups", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Groups, field.ObjectQuery, proxyContext);
			break;
		case "IsEmailAuthenticationGuestUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsEmailAuthenticationGuestUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsEmailAuthenticationGuestUser, proxyContext);
			break;
		case "IsShareByEmailGuestUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsShareByEmailGuestUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsShareByEmailGuestUser, proxyContext);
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
		case "UserId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserId", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPUserIdInfo>(writer, val.UserId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPUser val = (SPUser)((target is SPUser) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Email", proxyContext);
			writer.WriteName("Email");
			proxyContext.BeginPerformanceMarker("Email");
			DataConverter.WriteString(writer, val.Email, proxyContext);
			proxyContext.EndPerformanceMarker("Email");
			CheckBlockedGetProperty("IsEmailAuthenticationGuestUser", proxyContext);
			writer.WriteName("IsEmailAuthenticationGuestUser");
			proxyContext.BeginPerformanceMarker("IsEmailAuthenticationGuestUser");
			DataConverter.WriteBoolean(writer, val.IsEmailAuthenticationGuestUser, proxyContext);
			proxyContext.EndPerformanceMarker("IsEmailAuthenticationGuestUser");
			CheckBlockedGetProperty("IsShareByEmailGuestUser", proxyContext);
			writer.WriteName("IsShareByEmailGuestUser");
			proxyContext.BeginPerformanceMarker("IsShareByEmailGuestUser");
			DataConverter.WriteBoolean(writer, val.IsShareByEmailGuestUser, proxyContext);
			proxyContext.EndPerformanceMarker("IsShareByEmailGuestUser");
			CheckBlockedGetProperty("IsSiteAdmin", proxyContext);
			writer.WriteName("IsSiteAdmin");
			proxyContext.BeginPerformanceMarker("IsSiteAdmin");
			DataConverter.WriteBoolean(writer, val.IsSiteAdmin, proxyContext);
			proxyContext.EndPerformanceMarker("IsSiteAdmin");
			CheckBlockedGetProperty("UserId", proxyContext);
			writer.WriteName("UserId");
			proxyContext.BeginPerformanceMarker("UserId");
			DataConverter.WriteAsJson<SPUserIdInfo>(writer, val.UserId, proxyContext);
			proxyContext.EndPerformanceMarker("UserId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPUser val = (SPUser)((target is SPUser) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPUser val = (SPUser)((target is SPUser) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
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

	private static void Update_MethodProxy(SPUser target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPUser target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete_Client();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUser val = (SPUser)((target is SPUser) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUser val = (SPUser)((target is SPUser) ? target : null);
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
		case "Email":
			CheckBlockedSetProperty("Email", proxyContext);
			val.Email = node.ConvertTo<string>();
			break;
		case "IsSiteAdmin":
			CheckBlockedSetProperty("IsSiteAdmin", proxyContext);
			val.IsSiteAdmin = node.ConvertTo<bool>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			((SPPrincipal)val).Name = node.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "Delete_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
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
			Name = "Alerts",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPAlertCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Alerts",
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
			ReadOnly = false,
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
			Name = "Groups",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroupCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Groups",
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
			Name = "IsEmailAuthenticationGuestUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsEmailAuthenticationGuestUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsHiddenInUI",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsHiddenInUI",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsShareByEmailGuestUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsShareByEmailGuestUser",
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
			ReadOnly = false,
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
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
			Name = "PrincipalType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPrincipalType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPPrincipalType)0,
			OriginalName = "PrincipalType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UserId",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserIdInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UserId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
