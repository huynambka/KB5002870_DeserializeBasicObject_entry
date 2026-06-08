using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPUsageInfo_Client), TargetTypeId = "{7ec28504-35f9-4fcf-a09f-401024417292}")]
internal class SPUsageInfo_ClientValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPUsageInfo_Client);

	protected override string TargetTypeScriptClientFullName => "SP.UsageInfo";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPUsageInfo_Client obj = new SPUsageInfo_Client();
		return (object)(SPUsageInfo_Client)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPUsageInfo_Client target = new SPUsageInfo_Client();
		return (object)(SPUsageInfo_Client)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUsageInfo_Client val = (SPUsageInfo_Client)((target is SPUsageInfo_Client) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		return propName switch
		{
			"Bandwidth" => val.Bandwidth, 
			"DiscussionStorage" => val.DiscussionStorage, 
			"Hits" => val.Hits, 
			"Storage" => val.Storage, 
			"StoragePercentageUsed" => val.StoragePercentageUsed, 
			"Visits" => val.Visits, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPUsageInfo_Client val = (SPUsageInfo_Client)((target is SPUsageInfo_Client) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Bandwidth");
			DataConverter.WriteInt64(writer, val.Bandwidth, proxyContext);
			writer.WriteName("DiscussionStorage");
			DataConverter.WriteInt64(writer, val.DiscussionStorage, proxyContext);
			writer.WriteName("Hits");
			DataConverter.WriteInt64(writer, val.Hits, proxyContext);
			writer.WriteName("Storage");
			DataConverter.WriteInt64(writer, val.Storage, proxyContext);
			writer.WriteName("StoragePercentageUsed");
			DataConverter.WriteDouble(writer, val.StoragePercentageUsed, proxyContext);
			writer.WriteName("Visits");
			DataConverter.WriteInt64(writer, val.Visits, proxyContext);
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
			Name = "Bandwidth",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "Bandwidth",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DiscussionStorage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "DiscussionStorage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "Hits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Storage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "Storage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StoragePercentageUsed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "StoragePercentageUsed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Visits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "Visits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
