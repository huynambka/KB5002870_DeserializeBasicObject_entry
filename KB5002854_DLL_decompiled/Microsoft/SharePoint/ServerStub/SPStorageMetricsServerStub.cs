using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPStorageMetrics), TargetTypeId = "{33c58b88-4af3-4ef1-a310-6ba3ef255058}")]
internal class SPStorageMetricsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[4] { "LastModified", "TotalFileCount", "TotalFileStreamSize", "TotalSize" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{33c58b88-4af3-4ef1-a310-6ba3ef255058}");

	protected override Type TargetType => typeof(SPStorageMetrics);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.StorageMetrics";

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
		SPStorageMetrics val = (SPStorageMetrics)((target is SPStorageMetrics) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "LastModified":
			CheckBlockedGetProperty("LastModified", proxyContext);
			return val.LastModified;
		case "TotalFileCount":
			CheckBlockedGetProperty("TotalFileCount", proxyContext);
			return val.TotalFileCount;
		case "TotalFileStreamSize":
			CheckBlockedGetProperty("TotalFileStreamSize", proxyContext);
			return val.TotalFileStreamSize;
		case "TotalSize":
			CheckBlockedGetProperty("TotalSize", proxyContext);
			return val.TotalSize;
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
		SPStorageMetrics val = (SPStorageMetrics)((target is SPStorageMetrics) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "LastModified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastModified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.LastModified, proxyContext);
			break;
		case "TotalFileCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalFileCount", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.TotalFileCount, proxyContext);
			break;
		case "TotalFileStreamSize":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalFileStreamSize", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.TotalFileStreamSize, proxyContext);
			break;
		case "TotalSize":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalSize", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.TotalSize, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPStorageMetrics val = (SPStorageMetrics)((target is SPStorageMetrics) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("LastModified", proxyContext);
			writer.WriteName("LastModified");
			proxyContext.BeginPerformanceMarker("LastModified");
			DataConverter.WriteDateTime(writer, val.LastModified, proxyContext);
			proxyContext.EndPerformanceMarker("LastModified");
			CheckBlockedGetProperty("TotalFileCount", proxyContext);
			writer.WriteName("TotalFileCount");
			proxyContext.BeginPerformanceMarker("TotalFileCount");
			DataConverter.WriteInt64(writer, val.TotalFileCount, proxyContext);
			proxyContext.EndPerformanceMarker("TotalFileCount");
			CheckBlockedGetProperty("TotalFileStreamSize", proxyContext);
			writer.WriteName("TotalFileStreamSize");
			proxyContext.BeginPerformanceMarker("TotalFileStreamSize");
			DataConverter.WriteInt64(writer, val.TotalFileStreamSize, proxyContext);
			proxyContext.EndPerformanceMarker("TotalFileStreamSize");
			CheckBlockedGetProperty("TotalSize", proxyContext);
			writer.WriteName("TotalSize");
			proxyContext.BeginPerformanceMarker("TotalSize");
			DataConverter.WriteInt64(writer, val.TotalSize, proxyContext);
			proxyContext.EndPerformanceMarker("TotalSize");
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
			Name = "LastModified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastModified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalFileCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "TotalFileCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalFileStreamSize",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "TotalFileStreamSize",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalSize",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "TotalSize",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
