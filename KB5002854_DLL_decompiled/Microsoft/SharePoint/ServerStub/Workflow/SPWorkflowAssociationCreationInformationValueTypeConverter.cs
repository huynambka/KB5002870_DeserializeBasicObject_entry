using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ServerStub.Workflow;

[ValueTypeConverter(typeof(SPWorkflowAssociationCreationInformation), TargetTypeId = "{3c812f4f-8465-41cb-b298-bd33b2604a51}")]
internal class SPWorkflowAssociationCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPWorkflowAssociationCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.Workflow.WorkflowAssociationCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPWorkflowAssociationCreationInformation obj = new SPWorkflowAssociationCreationInformation();
		return (object)(SPWorkflowAssociationCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPWorkflowAssociationCreationInformation val = (SPWorkflowAssociationCreationInformation)((target is SPWorkflowAssociationCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "ContentTypeAssociationHistoryListName":
						val.ContentTypeAssociationHistoryListName = DataConverter.ToString(item, proxyContext);
						break;
					case "ContentTypeAssociationTaskListName":
						val.ContentTypeAssociationTaskListName = DataConverter.ToString(item, proxyContext);
						break;
					case "HistoryList":
						val.HistoryList = DataConverter.GetObject<SPList>(item, proxyContext);
						break;
					case "Name":
						val.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "TaskList":
						val.TaskList = DataConverter.GetObject<SPList>(item, proxyContext);
						break;
					case "Template":
						val.Template = DataConverter.GetObject<SPWorkflowTemplate>(item, proxyContext);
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
		SPWorkflowAssociationCreationInformation target = new SPWorkflowAssociationCreationInformation();
		return (object)(SPWorkflowAssociationCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWorkflowAssociationCreationInformation val = (SPWorkflowAssociationCreationInformation)((target is SPWorkflowAssociationCreationInformation) ? target : null);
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
			"ContentTypeAssociationHistoryListName" => val.ContentTypeAssociationHistoryListName, 
			"ContentTypeAssociationTaskListName" => val.ContentTypeAssociationTaskListName, 
			"HistoryList" => val.HistoryList, 
			"Name" => val.Name, 
			"TaskList" => val.TaskList, 
			"Template" => val.Template, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWorkflowAssociationCreationInformation val = (SPWorkflowAssociationCreationInformation)((target is SPWorkflowAssociationCreationInformation) ? target : null);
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
		case "ContentTypeAssociationHistoryListName":
			val.ContentTypeAssociationHistoryListName = propValue.ConvertTo<string>();
			break;
		case "ContentTypeAssociationTaskListName":
			val.ContentTypeAssociationTaskListName = propValue.ConvertTo<string>();
			break;
		case "HistoryList":
			val.HistoryList = propValue.ConvertTo<SPList>();
			break;
		case "Name":
			val.Name = propValue.ConvertTo<string>();
			break;
		case "TaskList":
			val.TaskList = propValue.ConvertTo<SPList>();
			break;
		case "Template":
			val.Template = propValue.ConvertTo<SPWorkflowTemplate>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWorkflowAssociationCreationInformation val = (SPWorkflowAssociationCreationInformation)((target is SPWorkflowAssociationCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ContentTypeAssociationHistoryListName");
			DataConverter.WriteString(writer, val.ContentTypeAssociationHistoryListName, proxyContext);
			writer.WriteName("ContentTypeAssociationTaskListName");
			DataConverter.WriteString(writer, val.ContentTypeAssociationTaskListName, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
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
			Name = "ContentTypeAssociationHistoryListName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTypeAssociationHistoryListName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTypeAssociationTaskListName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTypeAssociationTaskListName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HistoryList",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPList),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HistoryList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskList",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPList),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Template",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWorkflowTemplate),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Template",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
