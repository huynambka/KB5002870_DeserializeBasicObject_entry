using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(IngestionTaskKey), TargetTypeId = "{3314041b-e208-4492-a0e9-a275fa3f6204}")]
internal class IngestionTaskKeyValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(IngestionTaskKey);

	protected override string TargetTypeScriptClientFullName => "SP.IngestionTaskKey";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		IngestionTaskKey obj = new IngestionTaskKey();
		return (object)(IngestionTaskKey)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		IngestionTaskKey val = (IngestionTaskKey)((target is IngestionTaskKey) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "IngestionTableAccountKey":
						val.IngestionTableAccountKey = DataConverter.ToString(item, proxyContext);
						break;
					case "IngestionTableAccountName":
						val.IngestionTableAccountName = DataConverter.ToString(item, proxyContext);
						break;
					case "JobId":
						val.JobId = DataConverter.ToString(item, proxyContext);
						break;
					case "TaskId":
						val.TaskId = DataConverter.ToString(item, proxyContext);
						break;
					case "TenantName":
						val.TenantName = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		IngestionTaskKey target = new IngestionTaskKey();
		return (object)(IngestionTaskKey)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		IngestionTaskKey val = (IngestionTaskKey)((target is IngestionTaskKey) ? target : null);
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
			"IngestionTableAccountKey" => val.IngestionTableAccountKey, 
			"IngestionTableAccountName" => val.IngestionTableAccountName, 
			"JobId" => val.JobId, 
			"TaskId" => val.TaskId, 
			"TenantName" => val.TenantName, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		IngestionTaskKey val = (IngestionTaskKey)((target is IngestionTaskKey) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (propValue == null)
		{
			throw new ArgumentNullException("propValue");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "IngestionTableAccountKey":
			val.IngestionTableAccountKey = propValue.ConvertTo<string>();
			break;
		case "IngestionTableAccountName":
			val.IngestionTableAccountName = propValue.ConvertTo<string>();
			break;
		case "JobId":
			val.JobId = propValue.ConvertTo<string>();
			break;
		case "TaskId":
			val.TaskId = propValue.ConvertTo<string>();
			break;
		case "TenantName":
			val.TenantName = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		IngestionTaskKey val = (IngestionTaskKey)((target is IngestionTaskKey) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("IngestionTableAccountKey");
			DataConverter.WriteString(writer, val.IngestionTableAccountKey, proxyContext);
			writer.WriteName("IngestionTableAccountName");
			DataConverter.WriteString(writer, val.IngestionTableAccountName, proxyContext);
			writer.WriteName("JobId");
			DataConverter.WriteString(writer, val.JobId, proxyContext);
			writer.WriteName("TaskId");
			DataConverter.WriteString(writer, val.TaskId, proxyContext);
			writer.WriteName("TenantName");
			DataConverter.WriteString(writer, val.TenantName, proxyContext);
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
			Name = "IngestionTableAccountKey",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IngestionTableAccountKey",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IngestionTableAccountName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IngestionTableAccountName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "JobId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "JobId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TenantName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TenantName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
