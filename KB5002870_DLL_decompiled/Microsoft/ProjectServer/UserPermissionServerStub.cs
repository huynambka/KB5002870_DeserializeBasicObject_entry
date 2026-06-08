using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(UserPermission), TargetTypeId = "{f5ff3d1f-e2e9-4079-87ab-b1962389d091}")]
internal class UserPermissionServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[2] { "HasPermission", "Permission" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{f5ff3d1f-e2e9-4079-87ab-b1962389d091}");

	protected override Type TargetType => typeof(UserPermission);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.UserPermission";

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
		if (!(target is UserPermission userPermission))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "HasPermission":
			CheckBlockedGetProperty("HasPermission", proxyContext);
			return userPermission.HasPermission;
		case "Permission":
			CheckBlockedGetProperty("Permission", proxyContext);
			return userPermission.Permission;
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
		if (!(target is UserPermission userPermission))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "HasPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasPermission", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, userPermission.HasPermission, proxyContext);
			break;
		case "Permission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Permission", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, userPermission.Permission, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is UserPermission userPermission)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("HasPermission", proxyContext);
			writer.WriteName("HasPermission");
			proxyContext.BeginPerformanceMarker("HasPermission");
			DataConverter.WriteBoolean(writer, userPermission.HasPermission, proxyContext);
			proxyContext.EndPerformanceMarker("HasPermission");
			CheckBlockedGetProperty("Permission", proxyContext);
			writer.WriteName("Permission");
			proxyContext.BeginPerformanceMarker("Permission");
			DataConverter.WriteString(writer, userPermission.Permission, proxyContext);
			proxyContext.EndPerformanceMarker("Permission");
		}
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is UserPermission userPermission))
		{
			return null;
		}
		return userPermission.UrlPath;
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
			Name = "HasPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Permission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Permission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
