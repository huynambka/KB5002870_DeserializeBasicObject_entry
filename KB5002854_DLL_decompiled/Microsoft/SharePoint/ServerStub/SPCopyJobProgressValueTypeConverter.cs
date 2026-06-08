using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPCopyJobProgress), TargetTypeId = "{bc64b0db-1450-44be-9add-f15b09e8cfca}")]
internal class SPCopyJobProgressValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPCopyJobProgress);

	protected override string TargetTypeScriptClientFullName => "SP.CopyJobProgress";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPCopyJobProgress obj = new SPCopyJobProgress();
		return (object)(SPCopyJobProgress)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPCopyJobProgress val = (SPCopyJobProgress)((target is SPCopyJobProgress) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "JobState":
						val.JobState = DataConverter.ToEnum<SPMigrationJobState>(item, proxyContext);
						break;
					case "Logs":
						val.Logs = DataConverter.ToList<string>(item, proxyContext);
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
		SPCopyJobProgress target = new SPCopyJobProgress();
		return (object)(SPCopyJobProgress)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCopyJobProgress val = (SPCopyJobProgress)((target is SPCopyJobProgress) ? target : null);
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
			"JobState" => val.JobState, 
			"Logs" => val.Logs, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCopyJobProgress val = (SPCopyJobProgress)((target is SPCopyJobProgress) ? target : null);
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
		case "JobState":
			val.JobState = propValue.ConvertTo<SPMigrationJobState>();
			break;
		case "Logs":
			val.Logs = propValue.ConvertTo<List<string>>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SPCopyJobProgress val = (SPCopyJobProgress)((target is SPCopyJobProgress) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("JobState");
			DataConverter.WriteEnum<SPMigrationJobState>(writer, val.JobState, proxyContext);
			writer.WriteName("Logs");
			DataConverter.WriteList(writer, val.Logs, proxyContext);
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
			Name = "JobState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPMigrationJobState),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPMigrationJobState)0,
			OriginalName = "JobState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Logs",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Logs",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
