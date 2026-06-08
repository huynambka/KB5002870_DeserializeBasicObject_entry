using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPForm), TargetTypeId = "{50aaca3c-fa54-47d2-b946-a2839ee956a9}")]
internal class SPFormServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "Id", "ResourcePath", "ServerRelativeUrl", "FormType" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{50aaca3c-fa54-47d2-b946-a2839ee956a9}");

	protected override Type TargetType => typeof(SPForm);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Form";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPForm val = (SPForm)((target is SPForm) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "ResourcePath":
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			return val.Path;
		case "ServerRelativeUrl":
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			return val.ServerRelativeUrl;
		case "FormType":
			CheckBlockedGetProperty("FormType", proxyContext);
			return val.Type;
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
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPForm val = (SPForm)((target is SPForm) ? target : null);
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
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			break;
		case "ResourcePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.Path, proxyContext);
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
		case "FormType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FormType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<PAGETYPE>(writer, val.Type, proxyContext);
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
		SPForm val = (SPForm)((target is SPForm) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			writer.WriteName("ResourcePath");
			proxyContext.BeginPerformanceMarker("ResourcePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.Path, proxyContext);
			proxyContext.EndPerformanceMarker("ResourcePath");
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			writer.WriteName("ServerRelativeUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeUrl");
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeUrl");
			CheckBlockedGetProperty("FormType", proxyContext);
			writer.WriteName("FormType");
			proxyContext.BeginPerformanceMarker("FormType");
			DataConverter.WriteEnum<PAGETYPE>(writer, val.Type, proxyContext);
			proxyContext.EndPerformanceMarker("FormType");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPForm val = (SPForm)((target is SPForm) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPForm val = (SPForm)((target is SPForm) ? target : null);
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
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResourcePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Path",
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
			Name = "FormType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PAGETYPE),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(PAGETYPE)0,
			OriginalName = "Type",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
