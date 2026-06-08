using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(ProjectEngagementCreationInformation), TargetTypeId = "{f16468f3-36d1-4840-9ead-b271168a7870}")]
internal class ProjectEngagementCreationInformationValueTypeConverter : EngagementCreationInformationValueTypeConverter
{
	protected override Type TargetType => typeof(ProjectEngagementCreationInformation);

	protected override Type TargetBaseType => typeof(EngagementCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.ProjectEngagementCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		ProjectEngagementCreationInformation obj = new ProjectEngagementCreationInformation();
		return (ProjectEngagementCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		ProjectEngagementCreationInformation projectEngagementCreationInformation = target as ProjectEngagementCreationInformation;
		if (projectEngagementCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					string text;
					if ((text = value) != null && text == "Resource")
					{
						projectEngagementCreationInformation.Resource = DataConverter.GetObject<EnterpriseResource>(item, proxyContext);
					}
				}
			}
		}
		return projectEngagementCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		ProjectEngagementCreationInformation target = new ProjectEngagementCreationInformation();
		return (ProjectEngagementCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectEngagementCreationInformation projectEngagementCreationInformation))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Resource")
		{
			return projectEngagementCreationInformation.Resource;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectEngagementCreationInformation projectEngagementCreationInformation))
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
		if ((text = propName) != null && text == "Resource")
		{
			projectEngagementCreationInformation.Resource = propValue.ConvertTo<EnterpriseResource>();
		}
		else
		{
			base.SetProperty(target, propName, propValue, proxyContext);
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
			Name = "Resource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResource),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Resource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
