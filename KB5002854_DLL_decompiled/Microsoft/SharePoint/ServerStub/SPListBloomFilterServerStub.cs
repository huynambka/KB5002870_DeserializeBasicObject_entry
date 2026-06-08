using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPListBloomFilter), TargetTypeId = "{987c1fdf-b1ce-4e29-893f-16727d0d154c}")]
internal class SPListBloomFilterServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[8] { "BloomFilterSize", "FalsePositiveRate", "HashedValueSet", "IndexMap", "ItemProcessedCount", "K", "LastListItemIdProcessed", "MaxItemCount" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{987c1fdf-b1ce-4e29-893f-16727d0d154c}");

	protected override Type TargetType => typeof(SPListBloomFilter);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ListBloomFilter";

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
		SPListBloomFilter val = (SPListBloomFilter)((target is SPListBloomFilter) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "BloomFilterSize":
			CheckBlockedGetProperty("BloomFilterSize", proxyContext);
			return val.BloomFilterSize;
		case "FalsePositiveRate":
			CheckBlockedGetProperty("FalsePositiveRate", proxyContext);
			return val.FalsePositiveRate;
		case "HashedValueSet":
			CheckBlockedGetProperty("HashedValueSet", proxyContext);
			return val.HashedValueSet;
		case "IndexMap":
			CheckBlockedGetProperty("IndexMap", proxyContext);
			return val.IndexMap;
		case "ItemProcessedCount":
			CheckBlockedGetProperty("ItemProcessedCount", proxyContext);
			return val.ItemProcessedCount;
		case "K":
			CheckBlockedGetProperty("K", proxyContext);
			return val.K;
		case "LastListItemIdProcessed":
			CheckBlockedGetProperty("LastListItemIdProcessed", proxyContext);
			return val.LastListItemIdProcessed;
		case "MaxItemCount":
			CheckBlockedGetProperty("MaxItemCount", proxyContext);
			return val.MaxItemCount;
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
		SPListBloomFilter val = (SPListBloomFilter)((target is SPListBloomFilter) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "BloomFilterSize":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BloomFilterSize", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.BloomFilterSize, proxyContext);
			break;
		case "FalsePositiveRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FalsePositiveRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, val.FalsePositiveRate, proxyContext);
			break;
		case "HashedValueSet":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HashedValueSet", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.HashedValueSet, proxyContext);
			break;
		case "IndexMap":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IndexMap", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.IndexMap, proxyContext);
			break;
		case "ItemProcessedCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemProcessedCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ItemProcessedCount, proxyContext);
			break;
		case "K":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("K", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.K, proxyContext);
			break;
		case "LastListItemIdProcessed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastListItemIdProcessed", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.LastListItemIdProcessed, proxyContext);
			break;
		case "MaxItemCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaxItemCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.MaxItemCount, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPListBloomFilter val = (SPListBloomFilter)((target is SPListBloomFilter) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("BloomFilterSize", proxyContext);
			writer.WriteName("BloomFilterSize");
			proxyContext.BeginPerformanceMarker("BloomFilterSize");
			DataConverter.WriteInt32(writer, val.BloomFilterSize, proxyContext);
			proxyContext.EndPerformanceMarker("BloomFilterSize");
			CheckBlockedGetProperty("FalsePositiveRate", proxyContext);
			writer.WriteName("FalsePositiveRate");
			proxyContext.BeginPerformanceMarker("FalsePositiveRate");
			DataConverter.WriteDouble(writer, val.FalsePositiveRate, proxyContext);
			proxyContext.EndPerformanceMarker("FalsePositiveRate");
			CheckBlockedGetProperty("HashedValueSet", proxyContext);
			writer.WriteName("HashedValueSet");
			proxyContext.BeginPerformanceMarker("HashedValueSet");
			DataConverter.WriteList(writer, val.HashedValueSet, proxyContext);
			proxyContext.EndPerformanceMarker("HashedValueSet");
			CheckBlockedGetProperty("IndexMap", proxyContext);
			writer.WriteName("IndexMap");
			proxyContext.BeginPerformanceMarker("IndexMap");
			DataConverter.WriteList(writer, val.IndexMap, proxyContext);
			proxyContext.EndPerformanceMarker("IndexMap");
			CheckBlockedGetProperty("ItemProcessedCount", proxyContext);
			writer.WriteName("ItemProcessedCount");
			proxyContext.BeginPerformanceMarker("ItemProcessedCount");
			DataConverter.WriteInt32(writer, val.ItemProcessedCount, proxyContext);
			proxyContext.EndPerformanceMarker("ItemProcessedCount");
			CheckBlockedGetProperty("K", proxyContext);
			writer.WriteName("K");
			proxyContext.BeginPerformanceMarker("K");
			DataConverter.WriteInt32(writer, val.K, proxyContext);
			proxyContext.EndPerformanceMarker("K");
			CheckBlockedGetProperty("LastListItemIdProcessed", proxyContext);
			writer.WriteName("LastListItemIdProcessed");
			proxyContext.BeginPerformanceMarker("LastListItemIdProcessed");
			DataConverter.WriteInt32(writer, val.LastListItemIdProcessed, proxyContext);
			proxyContext.EndPerformanceMarker("LastListItemIdProcessed");
			CheckBlockedGetProperty("MaxItemCount", proxyContext);
			writer.WriteName("MaxItemCount");
			proxyContext.BeginPerformanceMarker("MaxItemCount");
			DataConverter.WriteInt32(writer, val.MaxItemCount, proxyContext);
			proxyContext.EndPerformanceMarker("MaxItemCount");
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
			Name = "BloomFilterSize",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "BloomFilterSize",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FalsePositiveRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "FalsePositiveRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HashedValueSet",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HashedValueSet",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IndexMap",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<int>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IndexMap",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemProcessedCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ItemProcessedCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "K",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "K",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastListItemIdProcessed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "LastListItemIdProcessed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaxItemCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MaxItemCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
