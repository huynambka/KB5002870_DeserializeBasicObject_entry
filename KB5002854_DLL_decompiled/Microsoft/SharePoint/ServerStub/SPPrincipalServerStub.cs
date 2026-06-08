using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPPrincipal), TargetTypeId = "{8a76e712-17a1-4a40-b2df-cca7c060d78f}")]
internal class SPPrincipalServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[5] { "Id", "IsHiddenInUI", "LoginName", "Title", "PrincipalType" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{8a76e712-17a1-4a40-b2df-cca7c060d78f}");

	protected override Type TargetType => typeof(SPPrincipal);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Principal";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPPrincipal val = (SPPrincipal)((target is SPPrincipal) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return ((SPMember)val).ID;
		case "IsHiddenInUI":
			CheckBlockedGetProperty("IsHiddenInUI", proxyContext);
			return val.IsHiddenInUI;
		case "LoginName":
			CheckBlockedGetProperty("LoginName", proxyContext);
			return val.LoginName;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Name;
		case "PrincipalType":
			CheckBlockedGetProperty("PrincipalType", proxyContext);
			return val.PrincipalType;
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
		SPPrincipal val = (SPPrincipal)((target is SPPrincipal) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Title")
		{
			CheckBlockedSetProperty("Title", proxyContext);
			val.Name = DataConverter.ToString(node, proxyContext);
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPPrincipal val = (SPPrincipal)((target is SPPrincipal) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ((SPMember)val).ID, proxyContext);
			break;
		case "IsHiddenInUI":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsHiddenInUI", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsHiddenInUI, proxyContext);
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
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		case "PrincipalType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PrincipalType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPPrincipalType>(writer, val.PrincipalType, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		SPPrincipal val = (SPPrincipal)((target is SPPrincipal) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteInt32(writer, ((SPMember)val).ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsHiddenInUI", proxyContext);
			writer.WriteName("IsHiddenInUI");
			proxyContext.BeginPerformanceMarker("IsHiddenInUI");
			DataConverter.WriteBoolean(writer, val.IsHiddenInUI, proxyContext);
			proxyContext.EndPerformanceMarker("IsHiddenInUI");
			CheckBlockedGetProperty("LoginName", proxyContext);
			writer.WriteName("LoginName");
			proxyContext.BeginPerformanceMarker("LoginName");
			DataConverter.WriteString(writer, val.LoginName, proxyContext);
			proxyContext.EndPerformanceMarker("LoginName");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("PrincipalType", proxyContext);
			writer.WriteName("PrincipalType");
			proxyContext.BeginPerformanceMarker("PrincipalType");
			DataConverter.WriteEnum<SPPrincipalType>(writer, val.PrincipalType, proxyContext);
			proxyContext.EndPerformanceMarker("PrincipalType");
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
		SPPrincipal val = (SPPrincipal)((target is SPPrincipal) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Title")
		{
			CheckBlockedSetProperty("Title", proxyContext);
			val.Name = node.ConvertTo<string>();
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
	}
}
