using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(EnterpriseProjectTypeCreationInformation), TargetTypeId = "{a6ab19cb-851d-4daf-b22c-dcbd221860bf}")]
internal class EnterpriseProjectTypeCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EnterpriseProjectTypeCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.EnterpriseProjectTypeCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		EnterpriseProjectTypeCreationInformation obj = new EnterpriseProjectTypeCreationInformation();
		return (EnterpriseProjectTypeCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		EnterpriseProjectTypeCreationInformation enterpriseProjectTypeCreationInformation = target as EnterpriseProjectTypeCreationInformation;
		if (enterpriseProjectTypeCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Description":
						enterpriseProjectTypeCreationInformation.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "Id":
						enterpriseProjectTypeCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "ImageUrl":
						enterpriseProjectTypeCreationInformation.ImageUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "IsDefault":
						enterpriseProjectTypeCreationInformation.IsDefault = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsManaged":
						enterpriseProjectTypeCreationInformation.IsManaged = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Name":
						enterpriseProjectTypeCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "Order":
						enterpriseProjectTypeCreationInformation.Order = DataConverter.ToInt32(item, proxyContext);
						break;
					case "PermissionSyncEnable":
						enterpriseProjectTypeCreationInformation.PermissionSyncEnable = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ProjectDetailPages":
						enterpriseProjectTypeCreationInformation.ProjectDetailPages = DataConverter.ToReadOnlyCollection<ProjectDetailPageCreationInformation>(item, proxyContext);
						break;
					case "ProjectIdMinDigit":
						enterpriseProjectTypeCreationInformation.ProjectIdMinDigit = DataConverter.ToInt32(item, proxyContext);
						break;
					case "ProjectIdPostfix":
						enterpriseProjectTypeCreationInformation.ProjectIdPostfix = DataConverter.ToString(item, proxyContext);
						break;
					case "ProjectIdPrefix":
						enterpriseProjectTypeCreationInformation.ProjectIdPrefix = DataConverter.ToString(item, proxyContext);
						break;
					case "ProjectIdSeed":
						enterpriseProjectTypeCreationInformation.ProjectIdSeed = DataConverter.ToInt32(item, proxyContext);
						break;
					case "ProjectPlanTemplateId":
						enterpriseProjectTypeCreationInformation.ProjectPlanTemplateId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "SiteCreationOption":
						enterpriseProjectTypeCreationInformation.SiteCreationOption = DataConverter.ToEnum<EnterpriseProjectTypeSiteCreationOptions>(item, proxyContext);
						break;
					case "SiteCreationURL":
						enterpriseProjectTypeCreationInformation.SiteCreationURL = DataConverter.ToString(item, proxyContext);
						break;
					case "TaskListSyncEnable":
						enterpriseProjectTypeCreationInformation.TaskListSyncEnable = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "WorkflowAssociationId":
						enterpriseProjectTypeCreationInformation.WorkflowAssociationId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "WorkflowAssociationName":
						enterpriseProjectTypeCreationInformation.WorkflowAssociationName = DataConverter.ToString(item, proxyContext);
						break;
					case "WorkspaceTemplateLCID":
						enterpriseProjectTypeCreationInformation.WorkspaceTemplateLCID = DataConverter.ToUInt32(item, proxyContext);
						break;
					case "WorkspaceTemplateName":
						enterpriseProjectTypeCreationInformation.WorkspaceTemplateName = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return enterpriseProjectTypeCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		EnterpriseProjectTypeCreationInformation target = new EnterpriseProjectTypeCreationInformation();
		return (EnterpriseProjectTypeCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseProjectTypeCreationInformation enterpriseProjectTypeCreationInformation))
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
			"Description" => enterpriseProjectTypeCreationInformation.Description, 
			"Id" => enterpriseProjectTypeCreationInformation.Id, 
			"ImageUrl" => enterpriseProjectTypeCreationInformation.ImageUrl, 
			"IsDefault" => enterpriseProjectTypeCreationInformation.IsDefault, 
			"IsManaged" => enterpriseProjectTypeCreationInformation.IsManaged, 
			"Name" => enterpriseProjectTypeCreationInformation.Name, 
			"Order" => enterpriseProjectTypeCreationInformation.Order, 
			"PermissionSyncEnable" => enterpriseProjectTypeCreationInformation.PermissionSyncEnable, 
			"ProjectDetailPages" => enterpriseProjectTypeCreationInformation.ProjectDetailPages, 
			"ProjectIdMinDigit" => enterpriseProjectTypeCreationInformation.ProjectIdMinDigit, 
			"ProjectIdPostfix" => enterpriseProjectTypeCreationInformation.ProjectIdPostfix, 
			"ProjectIdPrefix" => enterpriseProjectTypeCreationInformation.ProjectIdPrefix, 
			"ProjectIdSeed" => enterpriseProjectTypeCreationInformation.ProjectIdSeed, 
			"ProjectPlanTemplateId" => enterpriseProjectTypeCreationInformation.ProjectPlanTemplateId, 
			"SiteCreationOption" => enterpriseProjectTypeCreationInformation.SiteCreationOption, 
			"SiteCreationURL" => enterpriseProjectTypeCreationInformation.SiteCreationURL, 
			"TaskListSyncEnable" => enterpriseProjectTypeCreationInformation.TaskListSyncEnable, 
			"WorkflowAssociationId" => enterpriseProjectTypeCreationInformation.WorkflowAssociationId, 
			"WorkflowAssociationName" => enterpriseProjectTypeCreationInformation.WorkflowAssociationName, 
			"WorkspaceTemplateLCID" => enterpriseProjectTypeCreationInformation.WorkspaceTemplateLCID, 
			"WorkspaceTemplateName" => enterpriseProjectTypeCreationInformation.WorkspaceTemplateName, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseProjectTypeCreationInformation enterpriseProjectTypeCreationInformation))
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
		case "Description":
			enterpriseProjectTypeCreationInformation.Description = propValue.ConvertTo<string>();
			break;
		case "Id":
			enterpriseProjectTypeCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "ImageUrl":
			enterpriseProjectTypeCreationInformation.ImageUrl = propValue.ConvertTo<string>();
			break;
		case "IsDefault":
			enterpriseProjectTypeCreationInformation.IsDefault = propValue.ConvertTo<bool>();
			break;
		case "IsManaged":
			enterpriseProjectTypeCreationInformation.IsManaged = propValue.ConvertTo<bool>();
			break;
		case "Name":
			enterpriseProjectTypeCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "Order":
			enterpriseProjectTypeCreationInformation.Order = propValue.ConvertTo<int>();
			break;
		case "PermissionSyncEnable":
			enterpriseProjectTypeCreationInformation.PermissionSyncEnable = propValue.ConvertTo<bool>();
			break;
		case "ProjectDetailPages":
			enterpriseProjectTypeCreationInformation.ProjectDetailPages = propValue.ConvertTo<ReadOnlyCollection<ProjectDetailPageCreationInformation>>();
			break;
		case "ProjectIdMinDigit":
			enterpriseProjectTypeCreationInformation.ProjectIdMinDigit = propValue.ConvertTo<int>();
			break;
		case "ProjectIdPostfix":
			enterpriseProjectTypeCreationInformation.ProjectIdPostfix = propValue.ConvertTo<string>();
			break;
		case "ProjectIdPrefix":
			enterpriseProjectTypeCreationInformation.ProjectIdPrefix = propValue.ConvertTo<string>();
			break;
		case "ProjectIdSeed":
			enterpriseProjectTypeCreationInformation.ProjectIdSeed = propValue.ConvertTo<int>();
			break;
		case "ProjectPlanTemplateId":
			enterpriseProjectTypeCreationInformation.ProjectPlanTemplateId = propValue.ConvertTo<Guid>();
			break;
		case "SiteCreationOption":
			enterpriseProjectTypeCreationInformation.SiteCreationOption = propValue.ConvertTo<EnterpriseProjectTypeSiteCreationOptions>();
			break;
		case "SiteCreationURL":
			enterpriseProjectTypeCreationInformation.SiteCreationURL = propValue.ConvertTo<string>();
			break;
		case "TaskListSyncEnable":
			enterpriseProjectTypeCreationInformation.TaskListSyncEnable = propValue.ConvertTo<bool>();
			break;
		case "WorkflowAssociationId":
			enterpriseProjectTypeCreationInformation.WorkflowAssociationId = propValue.ConvertTo<Guid>();
			break;
		case "WorkflowAssociationName":
			enterpriseProjectTypeCreationInformation.WorkflowAssociationName = propValue.ConvertTo<string>();
			break;
		case "WorkspaceTemplateLCID":
			enterpriseProjectTypeCreationInformation.WorkspaceTemplateLCID = propValue.ConvertTo<uint>();
			break;
		case "WorkspaceTemplateName":
			enterpriseProjectTypeCreationInformation.WorkspaceTemplateName = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EnterpriseProjectTypeCreationInformation enterpriseProjectTypeCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.Description, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, enterpriseProjectTypeCreationInformation.Id, proxyContext);
			writer.WriteName("ImageUrl");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.ImageUrl, proxyContext);
			writer.WriteName("IsDefault");
			DataConverter.WriteBoolean(writer, enterpriseProjectTypeCreationInformation.IsDefault, proxyContext);
			writer.WriteName("IsManaged");
			DataConverter.WriteBoolean(writer, enterpriseProjectTypeCreationInformation.IsManaged, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.Name, proxyContext);
			writer.WriteName("Order");
			DataConverter.WriteInt32(writer, enterpriseProjectTypeCreationInformation.Order, proxyContext);
			writer.WriteName("PermissionSyncEnable");
			DataConverter.WriteBoolean(writer, enterpriseProjectTypeCreationInformation.PermissionSyncEnable, proxyContext);
			writer.WriteName("ProjectDetailPages");
			DataConverter.WriteAsJsonArray(writer, enterpriseProjectTypeCreationInformation.ProjectDetailPages, proxyContext);
			writer.WriteName("ProjectIdMinDigit");
			DataConverter.WriteInt32(writer, enterpriseProjectTypeCreationInformation.ProjectIdMinDigit, proxyContext);
			writer.WriteName("ProjectIdPostfix");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.ProjectIdPostfix, proxyContext);
			writer.WriteName("ProjectIdPrefix");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.ProjectIdPrefix, proxyContext);
			writer.WriteName("ProjectIdSeed");
			DataConverter.WriteInt32(writer, enterpriseProjectTypeCreationInformation.ProjectIdSeed, proxyContext);
			writer.WriteName("ProjectPlanTemplateId");
			DataConverter.WriteGuid(writer, enterpriseProjectTypeCreationInformation.ProjectPlanTemplateId, proxyContext);
			writer.WriteName("SiteCreationOption");
			DataConverter.WriteEnum(writer, enterpriseProjectTypeCreationInformation.SiteCreationOption, proxyContext);
			writer.WriteName("SiteCreationURL");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.SiteCreationURL, proxyContext);
			writer.WriteName("TaskListSyncEnable");
			DataConverter.WriteBoolean(writer, enterpriseProjectTypeCreationInformation.TaskListSyncEnable, proxyContext);
			writer.WriteName("WorkflowAssociationId");
			DataConverter.WriteGuid(writer, enterpriseProjectTypeCreationInformation.WorkflowAssociationId, proxyContext);
			writer.WriteName("WorkflowAssociationName");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.WorkflowAssociationName, proxyContext);
			writer.WriteName("WorkspaceTemplateLCID");
			DataConverter.WriteUInt32(writer, enterpriseProjectTypeCreationInformation.WorkspaceTemplateLCID, proxyContext);
			writer.WriteName("WorkspaceTemplateName");
			DataConverter.WriteString(writer, enterpriseProjectTypeCreationInformation.WorkspaceTemplateName, proxyContext);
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
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDefault",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDefault",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsManaged",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsManaged",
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
			Name = "Order",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Order",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionSyncEnable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PermissionSyncEnable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectDetailPages",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<ProjectDetailPageCreationInformation>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectDetailPages",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectIdMinDigit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ProjectIdMinDigit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectIdPostfix",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectIdPostfix",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectIdPrefix",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectIdPrefix",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectIdSeed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ProjectIdSeed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectPlanTemplateId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProjectPlanTemplateId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteCreationOption",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseProjectTypeSiteCreationOptions),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = EnterpriseProjectTypeSiteCreationOptions.NotSpecified,
			OriginalName = "SiteCreationOption",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteCreationURL",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteCreationURL",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskListSyncEnable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TaskListSyncEnable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowAssociationId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WorkflowAssociationId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowAssociationName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowAssociationName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkspaceTemplateLCID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "WorkspaceTemplateLCID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkspaceTemplateName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkspaceTemplateName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
