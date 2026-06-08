using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(SPFileHandlerWOPIProperties), TargetTypeId = "{d5f6d0c5-4056-4951-b565-f3e558d37289}")]
internal class SPFileHandlerWOPIPropertiesServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "FileGetUrl", "FileId", "FilePutUrl", "ResourceId" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{d5f6d0c5-4056-4951-b565-f3e558d37289}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPFileHandlerWOPIProperties);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.FileHandlerWopiProperties";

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
		SPFileHandlerWOPIProperties val = (SPFileHandlerWOPIProperties)((target is SPFileHandlerWOPIProperties) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "FileGetUrl":
			CheckBlockedGetProperty("FileGetUrl", proxyContext);
			return val.FileGetUrl;
		case "FileId":
			CheckBlockedGetProperty("FileId", proxyContext);
			return val.FileId;
		case "FilePutUrl":
			CheckBlockedGetProperty("FilePutUrl", proxyContext);
			return val.FilePutUrl;
		case "ResourceId":
			CheckBlockedGetProperty("ResourceId", proxyContext);
			return val.ResourceId;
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
		SPFileHandlerWOPIProperties val = (SPFileHandlerWOPIProperties)((target is SPFileHandlerWOPIProperties) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "FileGetUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileGetUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FileGetUrl, proxyContext);
			break;
		case "FileId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FileId, proxyContext);
			break;
		case "FilePutUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FilePutUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FilePutUrl, proxyContext);
			break;
		case "ResourceId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourceId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ResourceId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFileHandlerWOPIProperties val = (SPFileHandlerWOPIProperties)((target is SPFileHandlerWOPIProperties) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("FileGetUrl", proxyContext);
			writer.WriteName("FileGetUrl");
			proxyContext.BeginPerformanceMarker("FileGetUrl");
			DataConverter.WriteString(writer, val.FileGetUrl, proxyContext);
			proxyContext.EndPerformanceMarker("FileGetUrl");
			CheckBlockedGetProperty("FileId", proxyContext);
			writer.WriteName("FileId");
			proxyContext.BeginPerformanceMarker("FileId");
			DataConverter.WriteString(writer, val.FileId, proxyContext);
			proxyContext.EndPerformanceMarker("FileId");
			CheckBlockedGetProperty("FilePutUrl", proxyContext);
			writer.WriteName("FilePutUrl");
			proxyContext.BeginPerformanceMarker("FilePutUrl");
			DataConverter.WriteString(writer, val.FilePutUrl, proxyContext);
			proxyContext.EndPerformanceMarker("FilePutUrl");
			CheckBlockedGetProperty("ResourceId", proxyContext);
			writer.WriteName("ResourceId");
			proxyContext.BeginPerformanceMarker("ResourceId");
			DataConverter.WriteString(writer, val.ResourceId, proxyContext);
			proxyContext.EndPerformanceMarker("ResourceId");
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
			Name = "FileGetUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FileGetUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FileId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FileId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FilePutUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilePutUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResourceId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ResourceId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
