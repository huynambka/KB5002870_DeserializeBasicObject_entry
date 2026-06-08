using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPGroup), TargetTypeId = "{e54ad5f1-ce4e-453b-b7f7-aea6556c9c40}")]
internal class SPGroupServerStub : SPPrincipalServerStub
{
	private static string[] s_valueProperties = new string[10] { "AllowMembersEditMembership", "AllowRequestToJoinLeave", "AutoAcceptRequestToJoinLeave", "CanCurrentUserEditMembership", "CanCurrentUserManageGroup", "CanCurrentUserViewMembership", "Description", "OnlyAllowMembersViewMembership", "OwnerTitle", "RequestToJoinLeaveEmailSetting" };

	private static string[] s_refProperties = new string[2] { "Owner", "Users" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[3] { "CanCurrentUserEditMembership", "CanCurrentUserManageGroup", "CanCurrentUserViewMembership" };

	private static Guid s_targetTypeId = new Guid("{e54ad5f1-ce4e-453b-b7f7-aea6556c9c40}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPGroup);

	protected override Type TargetBaseType => typeof(SPPrincipal);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Group";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPGroup target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowMembersEditMembership":
			CheckBlockedGetProperty("AllowMembersEditMembership", proxyContext);
			return val.AllowMembersEditMembership;
		case "AllowRequestToJoinLeave":
			CheckBlockedGetProperty("AllowRequestToJoinLeave", proxyContext);
			return val.AllowRequestToJoinLeave;
		case "AutoAcceptRequestToJoinLeave":
			CheckBlockedGetProperty("AutoAcceptRequestToJoinLeave", proxyContext);
			return val.AutoAcceptRequestToJoinLeave;
		case "CanCurrentUserEditMembership":
			CheckBlockedGetProperty("CanCurrentUserEditMembership", proxyContext);
			return val.CanCurrentUserEditMembership;
		case "CanCurrentUserManageGroup":
			CheckBlockedGetProperty("CanCurrentUserManageGroup", proxyContext);
			return val.CanCurrentUserManageGroup;
		case "CanCurrentUserViewMembership":
			CheckBlockedGetProperty("CanCurrentUserViewMembership", proxyContext);
			return val.CanCurrentUserViewMembership;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return ((SPMember)val).ID;
		case "LoginName":
			CheckBlockedGetProperty("LoginName", proxyContext);
			return ((SPPrincipal)val).LoginName;
		case "OnlyAllowMembersViewMembership":
			CheckBlockedGetProperty("OnlyAllowMembersViewMembership", proxyContext);
			return val.OnlyAllowMembersViewMembership;
		case "Owner":
			CheckBlockedGetProperty("Owner", proxyContext);
			return val.Owner_Client;
		case "OwnerTitle":
			CheckBlockedGetProperty("OwnerTitle", proxyContext);
			return val.OwnerTitle;
		case "RequestToJoinLeaveEmailSetting":
			CheckBlockedGetProperty("RequestToJoinLeaveEmailSetting", proxyContext);
			return val.RequestToJoinLeaveEmailSetting;
		case "Users":
			CheckBlockedGetProperty("Users", proxyContext);
			return val.Users;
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
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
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
		case "AllowMembersEditMembership":
			CheckBlockedSetProperty("AllowMembersEditMembership", proxyContext);
			val.AllowMembersEditMembership = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowRequestToJoinLeave":
			CheckBlockedSetProperty("AllowRequestToJoinLeave", proxyContext);
			val.AllowRequestToJoinLeave = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AutoAcceptRequestToJoinLeave":
			CheckBlockedSetProperty("AutoAcceptRequestToJoinLeave", proxyContext);
			val.AutoAcceptRequestToJoinLeave = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "OnlyAllowMembersViewMembership":
			CheckBlockedSetProperty("OnlyAllowMembersViewMembership", proxyContext);
			val.OnlyAllowMembersViewMembership = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			val.Owner_Client = DataConverter.GetObject<SPPrincipal>(node, proxyContext);
			break;
		case "RequestToJoinLeaveEmailSetting":
			CheckBlockedSetProperty("RequestToJoinLeaveEmailSetting", proxyContext);
			val.RequestToJoinLeaveEmailSetting = DataConverter.ToString(node, proxyContext);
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
		bool flag = false;
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowMembersEditMembership":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowMembersEditMembership", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowMembersEditMembership, proxyContext);
			break;
		case "AllowRequestToJoinLeave":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowRequestToJoinLeave", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowRequestToJoinLeave, proxyContext);
			break;
		case "AutoAcceptRequestToJoinLeave":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AutoAcceptRequestToJoinLeave", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AutoAcceptRequestToJoinLeave, proxyContext);
			break;
		case "CanCurrentUserEditMembership":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserEditMembership", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserEditMembership, proxyContext);
			break;
		case "CanCurrentUserManageGroup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserManageGroup", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageGroup, proxyContext);
			break;
		case "CanCurrentUserViewMembership":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserViewMembership", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserViewMembership, proxyContext);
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
		case "OnlyAllowMembersViewMembership":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OnlyAllowMembersViewMembership", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.OnlyAllowMembersViewMembership, proxyContext);
			break;
		case "Owner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Owner", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Owner_Client, field.ObjectQuery, proxyContext);
			break;
		case "OwnerTitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OwnerTitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.OwnerTitle, proxyContext);
			break;
		case "RequestToJoinLeaveEmailSetting":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestToJoinLeaveEmailSetting", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RequestToJoinLeaveEmailSetting, proxyContext);
			break;
		case "Users":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Users", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Users, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowMembersEditMembership", proxyContext);
			writer.WriteName("AllowMembersEditMembership");
			proxyContext.BeginPerformanceMarker("AllowMembersEditMembership");
			DataConverter.WriteBoolean(writer, val.AllowMembersEditMembership, proxyContext);
			proxyContext.EndPerformanceMarker("AllowMembersEditMembership");
			CheckBlockedGetProperty("AllowRequestToJoinLeave", proxyContext);
			writer.WriteName("AllowRequestToJoinLeave");
			proxyContext.BeginPerformanceMarker("AllowRequestToJoinLeave");
			DataConverter.WriteBoolean(writer, val.AllowRequestToJoinLeave, proxyContext);
			proxyContext.EndPerformanceMarker("AllowRequestToJoinLeave");
			CheckBlockedGetProperty("AutoAcceptRequestToJoinLeave", proxyContext);
			writer.WriteName("AutoAcceptRequestToJoinLeave");
			proxyContext.BeginPerformanceMarker("AutoAcceptRequestToJoinLeave");
			DataConverter.WriteBoolean(writer, val.AutoAcceptRequestToJoinLeave, proxyContext);
			proxyContext.EndPerformanceMarker("AutoAcceptRequestToJoinLeave");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("OnlyAllowMembersViewMembership", proxyContext);
			writer.WriteName("OnlyAllowMembersViewMembership");
			proxyContext.BeginPerformanceMarker("OnlyAllowMembersViewMembership");
			DataConverter.WriteBoolean(writer, val.OnlyAllowMembersViewMembership, proxyContext);
			proxyContext.EndPerformanceMarker("OnlyAllowMembersViewMembership");
			CheckBlockedGetProperty("OwnerTitle", proxyContext);
			writer.WriteName("OwnerTitle");
			proxyContext.BeginPerformanceMarker("OwnerTitle");
			DataConverter.WriteString(writer, val.OwnerTitle, proxyContext);
			proxyContext.EndPerformanceMarker("OwnerTitle");
			CheckBlockedGetProperty("RequestToJoinLeaveEmailSetting", proxyContext);
			writer.WriteName("RequestToJoinLeaveEmailSetting");
			proxyContext.BeginPerformanceMarker("RequestToJoinLeaveEmailSetting");
			DataConverter.WriteString(writer, val.RequestToJoinLeaveEmailSetting, proxyContext);
			proxyContext.EndPerformanceMarker("RequestToJoinLeaveEmailSetting");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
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

	private static void Update_MethodProxy(SPGroup target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPGroup val = (SPGroup)((target is SPGroup) ? target : null);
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
		case "AllowMembersEditMembership":
			CheckBlockedSetProperty("AllowMembersEditMembership", proxyContext);
			val.AllowMembersEditMembership = node.ConvertTo<bool>();
			break;
		case "AllowRequestToJoinLeave":
			CheckBlockedSetProperty("AllowRequestToJoinLeave", proxyContext);
			val.AllowRequestToJoinLeave = node.ConvertTo<bool>();
			break;
		case "AutoAcceptRequestToJoinLeave":
			CheckBlockedSetProperty("AutoAcceptRequestToJoinLeave", proxyContext);
			val.AutoAcceptRequestToJoinLeave = node.ConvertTo<bool>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "OnlyAllowMembersViewMembership":
			CheckBlockedSetProperty("OnlyAllowMembersViewMembership", proxyContext);
			val.OnlyAllowMembersViewMembership = node.ConvertTo<bool>();
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			val.Owner_Client = node.ConvertTo<SPPrincipal>();
			break;
		case "RequestToJoinLeaveEmailSetting":
			CheckBlockedSetProperty("RequestToJoinLeaveEmailSetting", proxyContext);
			val.RequestToJoinLeaveEmailSetting = node.ConvertTo<string>();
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
			Name = "AllowMembersEditMembership",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowMembersEditMembership",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowRequestToJoinLeave",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowRequestToJoinLeave",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AutoAcceptRequestToJoinLeave",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AutoAcceptRequestToJoinLeave",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserEditMembership",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserEditMembership",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserManageGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserManageGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserViewMembership",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserViewMembership",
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
			Name = "OnlyAllowMembersViewMembership",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "OnlyAllowMembersViewMembership",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Owner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPrincipal),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Owner_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OwnerTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OwnerTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestToJoinLeaveEmailSetting",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RequestToJoinLeaveEmailSetting",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Users",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Users",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
