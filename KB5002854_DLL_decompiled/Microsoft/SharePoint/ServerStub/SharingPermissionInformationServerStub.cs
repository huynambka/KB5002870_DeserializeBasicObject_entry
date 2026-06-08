using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SharingPermissionInformation), TargetTypeId = "{1a97a9b7-5f9f-4da3-9402-48324bcb9d9f}")]
internal class SharingPermissionInformationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[6] { "IsDefaultPermission", "PermissionDescription", "PermissionId", "PermissionKind", "PermissionName", "PermissionRoleType" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{1a97a9b7-5f9f-4da3-9402-48324bcb9d9f}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharingPermissionInformation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.SharingPermissionInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingPermissionInformation val = (SharingPermissionInformation)((target is SharingPermissionInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "IsDefaultPermission":
			CheckBlockedGetProperty("IsDefaultPermission", proxyContext);
			return val.IsDefaultPermission;
		case "PermissionDescription":
			CheckBlockedGetProperty("PermissionDescription", proxyContext);
			return val.PermissionDescription;
		case "PermissionId":
			CheckBlockedGetProperty("PermissionId", proxyContext);
			return val.PermissionId;
		case "PermissionKind":
			CheckBlockedGetProperty("PermissionKind", proxyContext);
			return val.PermissionKind;
		case "PermissionName":
			CheckBlockedGetProperty("PermissionName", proxyContext);
			return val.PermissionName;
		case "PermissionRoleType":
			CheckBlockedGetProperty("PermissionRoleType", proxyContext);
			return val.PermissionRoleType;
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
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SharingPermissionInformation val = (SharingPermissionInformation)((target is SharingPermissionInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "IsDefaultPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDefaultPermission", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsDefaultPermission, proxyContext);
			break;
		case "PermissionDescription":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionDescription", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PermissionDescription, proxyContext);
			break;
		case "PermissionId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PermissionId, proxyContext);
			break;
		case "PermissionKind":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionKind", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SharingPermissionKind>(writer, val.PermissionKind, proxyContext);
			break;
		case "PermissionName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PermissionName, proxyContext);
			break;
		case "PermissionRoleType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionRoleType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPRoleType>(writer, val.PermissionRoleType, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		SharingPermissionInformation val = (SharingPermissionInformation)((target is SharingPermissionInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("IsDefaultPermission", proxyContext);
			writer.WriteName("IsDefaultPermission");
			proxyContext.BeginPerformanceMarker("IsDefaultPermission");
			DataConverter.WriteBoolean(writer, val.IsDefaultPermission, proxyContext);
			proxyContext.EndPerformanceMarker("IsDefaultPermission");
			CheckBlockedGetProperty("PermissionDescription", proxyContext);
			writer.WriteName("PermissionDescription");
			proxyContext.BeginPerformanceMarker("PermissionDescription");
			DataConverter.WriteString(writer, val.PermissionDescription, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionDescription");
			CheckBlockedGetProperty("PermissionId", proxyContext);
			writer.WriteName("PermissionId");
			proxyContext.BeginPerformanceMarker("PermissionId");
			DataConverter.WriteString(writer, val.PermissionId, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionId");
			CheckBlockedGetProperty("PermissionKind", proxyContext);
			writer.WriteName("PermissionKind");
			proxyContext.BeginPerformanceMarker("PermissionKind");
			DataConverter.WriteEnum<SharingPermissionKind>(writer, val.PermissionKind, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionKind");
			CheckBlockedGetProperty("PermissionName", proxyContext);
			writer.WriteName("PermissionName");
			proxyContext.BeginPerformanceMarker("PermissionName");
			DataConverter.WriteString(writer, val.PermissionName, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionName");
			CheckBlockedGetProperty("PermissionRoleType", proxyContext);
			writer.WriteName("PermissionRoleType");
			proxyContext.BeginPerformanceMarker("PermissionRoleType");
			DataConverter.WriteEnum<SPRoleType>(writer, val.PermissionRoleType, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionRoleType");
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
			Name = "IsDefaultPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDefaultPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PermissionDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PermissionId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingPermissionKind),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingPermissionKind)0,
			OriginalName = "PermissionKind",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PermissionName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionRoleType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRoleType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRoleType)0,
			OriginalName = "PermissionRoleType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
