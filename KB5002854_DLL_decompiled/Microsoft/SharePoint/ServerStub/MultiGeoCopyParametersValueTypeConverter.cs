using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(MultiGeoCopyParameters), TargetTypeId = "{b9902d98-ef0e-4212-bfaa-0274917287d3}")]
internal class MultiGeoCopyParametersValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(MultiGeoCopyParameters);

	protected override string TargetTypeScriptClientFullName => "SP.MultiGeoCopyParameters";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		MultiGeoCopyParameters obj = new MultiGeoCopyParameters();
		return (object)(MultiGeoCopyParameters)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		MultiGeoCopyParameters val = (MultiGeoCopyParameters)((target is MultiGeoCopyParameters) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "binaryPayload":
						val.binaryPayload = DataConverter.ToByteArray(item, proxyContext);
						break;
					case "jobId":
						val.jobId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "userId":
						val.userId = DataConverter.ToInt32(item, proxyContext);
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
		MultiGeoCopyParameters target = new MultiGeoCopyParameters();
		return (object)(MultiGeoCopyParameters)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		MultiGeoCopyParameters val = (MultiGeoCopyParameters)((target is MultiGeoCopyParameters) ? target : null);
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
			"binaryPayload" => val.binaryPayload, 
			"jobId" => val.jobId, 
			"userId" => val.userId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		MultiGeoCopyParameters val = (MultiGeoCopyParameters)((target is MultiGeoCopyParameters) ? target : null);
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
		case "binaryPayload":
			val.binaryPayload = propValue.ConvertTo<byte[]>();
			break;
		case "jobId":
			val.jobId = propValue.ConvertTo<Guid>();
			break;
		case "userId":
			val.userId = propValue.ConvertTo<int>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		MultiGeoCopyParameters val = (MultiGeoCopyParameters)((target is MultiGeoCopyParameters) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("binaryPayload");
			DataConverter.WriteByteArray(writer, val.binaryPayload, proxyContext);
			writer.WriteName("jobId");
			DataConverter.WriteGuid(writer, val.jobId, proxyContext);
			writer.WriteName("userId");
			DataConverter.WriteInt32(writer, val.userId, proxyContext);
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
			Name = "binaryPayload",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(byte[]),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "binaryPayload",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "jobId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "jobId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "userId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "userId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
