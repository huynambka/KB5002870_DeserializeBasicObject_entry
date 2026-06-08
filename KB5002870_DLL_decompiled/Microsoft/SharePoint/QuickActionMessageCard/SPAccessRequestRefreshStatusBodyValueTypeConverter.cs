using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.QuickActionMessageCard;

[ValueTypeConverter(typeof(SPAccessRequestRefreshStatusBody), TargetTypeId = "{a02b2338-c933-4364-98f1-d3d9be85b3be}")]
internal class SPAccessRequestRefreshStatusBodyValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPAccessRequestRefreshStatusBody);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.QuickActionMessageCard.SPAccessRequestRefreshStatusBody";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPAccessRequestRefreshStatusBody obj = new SPAccessRequestRefreshStatusBody();
		return (object)(SPAccessRequestRefreshStatusBody)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPAccessRequestRefreshStatusBody val = (SPAccessRequestRefreshStatusBody)((target is SPAccessRequestRefreshStatusBody) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					string text;
					if ((text = value) != null && text == "refreshStatus")
					{
						val.RefreshStatus = DataConverter.GetObject<SPAccessRequestRefreshStatus>(item, proxyContext);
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
		SPAccessRequestRefreshStatusBody target = new SPAccessRequestRefreshStatusBody();
		return (object)(SPAccessRequestRefreshStatusBody)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAccessRequestRefreshStatusBody val = (SPAccessRequestRefreshStatusBody)((target is SPAccessRequestRefreshStatusBody) ? target : null);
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
		if ((text = propName) != null && text == "refreshStatus")
		{
			return val.RefreshStatus;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAccessRequestRefreshStatusBody val = (SPAccessRequestRefreshStatusBody)((target is SPAccessRequestRefreshStatusBody) ? target : null);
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
		string text;
		if ((text = propName) != null && text == "refreshStatus")
		{
			val.RefreshStatus = propValue.ConvertTo<SPAccessRequestRefreshStatus>();
		}
		else
		{
			base.SetProperty(target, propName, propValue, proxyContext);
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPAccessRequestRefreshStatusBody val = (SPAccessRequestRefreshStatusBody)((target is SPAccessRequestRefreshStatusBody) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("refreshStatus");
			DataConverter.WriteAsJson<SPAccessRequestRefreshStatus>(writer, val.RefreshStatus, proxyContext);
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
			Name = "refreshStatus",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAccessRequestRefreshStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RefreshStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
