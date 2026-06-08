using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPChangeQuery), TargetTypeId = "{887a7218-1232-4cfc-b78f-88d54e9d8ec7}")]
internal class SPChangeQueryValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPChangeQuery);

	protected override string TargetTypeScriptClientFullName => "SP.ChangeQuery";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPChangeQuery obj = new SPChangeQuery();
		return (object)(SPChangeQuery)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPChangeQuery val = (SPChangeQuery)((target is SPChangeQuery) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Activity":
						val.Activity = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Add":
						val.Add = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Alert":
						val.Alert = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ChangeTokenEnd":
						val.ChangeTokenEnd = DataConverter.GetObject<SPChangeToken>(item, proxyContext);
						break;
					case "ChangeTokenStart":
						val.ChangeTokenStart = DataConverter.GetObject<SPChangeToken>(item, proxyContext);
						break;
					case "ContentType":
						val.ContentType = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "DeleteObject":
						val.Delete = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "FetchLimit":
						val.FetchLimit = DataConverter.ToInt64(item, proxyContext);
						break;
					case "Field":
						val.Field = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "File":
						val.File = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Folder":
						val.Folder = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Group":
						val.Group = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "GroupMembershipAdd":
						val.GroupMembershipAdd = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "GroupMembershipDelete":
						val.GroupMembershipDelete = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Item":
						val.Item = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "LatestFirst":
						val.LatestFirst = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "List":
						val.List = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Move":
						val.Move = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Navigation":
						val.Navigation = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RecursiveAll":
						val.RecursiveAll = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Rename":
						val.Rename = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RequireSecurityTrim":
						val.RequireSecurityTrim = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Restore":
						val.Restore = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RoleAssignmentAdd":
						val.RoleAssignmentAdd = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RoleAssignmentDelete":
						val.RoleAssignmentDelete = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RoleDefinitionAdd":
						val.RoleDefinitionAdd = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RoleDefinitionDelete":
						val.RoleDefinitionDelete = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "RoleDefinitionUpdate":
						val.RoleDefinitionUpdate = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "SecurityPolicy":
						val.SecurityPolicy = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Site":
						val.Site = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "SystemUpdate":
						val.SystemUpdate = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Update":
						val.Update = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "User":
						val.User = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "View":
						val.View = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Web":
						val.Web = DataConverter.ToBoolean(item, proxyContext);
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
		SPChangeQuery target = new SPChangeQuery();
		return (object)(SPChangeQuery)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPChangeQuery val = (SPChangeQuery)((target is SPChangeQuery) ? target : null);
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
			"Activity" => val.Activity, 
			"Add" => val.Add, 
			"Alert" => val.Alert, 
			"ChangeTokenEnd" => val.ChangeTokenEnd, 
			"ChangeTokenStart" => val.ChangeTokenStart, 
			"ContentType" => val.ContentType, 
			"DeleteObject" => val.Delete, 
			"FetchLimit" => val.FetchLimit, 
			"Field" => val.Field, 
			"File" => val.File, 
			"Folder" => val.Folder, 
			"Group" => val.Group, 
			"GroupMembershipAdd" => val.GroupMembershipAdd, 
			"GroupMembershipDelete" => val.GroupMembershipDelete, 
			"Item" => val.Item, 
			"LatestFirst" => val.LatestFirst, 
			"List" => val.List, 
			"Move" => val.Move, 
			"Navigation" => val.Navigation, 
			"RecursiveAll" => val.RecursiveAll, 
			"Rename" => val.Rename, 
			"RequireSecurityTrim" => val.RequireSecurityTrim, 
			"Restore" => val.Restore, 
			"RoleAssignmentAdd" => val.RoleAssignmentAdd, 
			"RoleAssignmentDelete" => val.RoleAssignmentDelete, 
			"RoleDefinitionAdd" => val.RoleDefinitionAdd, 
			"RoleDefinitionDelete" => val.RoleDefinitionDelete, 
			"RoleDefinitionUpdate" => val.RoleDefinitionUpdate, 
			"SecurityPolicy" => val.SecurityPolicy, 
			"Site" => val.Site, 
			"SystemUpdate" => val.SystemUpdate, 
			"Update" => val.Update, 
			"User" => val.User, 
			"View" => val.View, 
			"Web" => val.Web, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPChangeQuery val = (SPChangeQuery)((target is SPChangeQuery) ? target : null);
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
		case "Activity":
			val.Activity = propValue.ConvertTo<bool>();
			break;
		case "Add":
			val.Add = propValue.ConvertTo<bool>();
			break;
		case "Alert":
			val.Alert = propValue.ConvertTo<bool>();
			break;
		case "ChangeTokenEnd":
			val.ChangeTokenEnd = propValue.ConvertTo<SPChangeToken>();
			break;
		case "ChangeTokenStart":
			val.ChangeTokenStart = propValue.ConvertTo<SPChangeToken>();
			break;
		case "ContentType":
			val.ContentType = propValue.ConvertTo<bool>();
			break;
		case "DeleteObject":
			val.Delete = propValue.ConvertTo<bool>();
			break;
		case "FetchLimit":
			val.FetchLimit = propValue.ConvertTo<long>();
			break;
		case "Field":
			val.Field = propValue.ConvertTo<bool>();
			break;
		case "File":
			val.File = propValue.ConvertTo<bool>();
			break;
		case "Folder":
			val.Folder = propValue.ConvertTo<bool>();
			break;
		case "Group":
			val.Group = propValue.ConvertTo<bool>();
			break;
		case "GroupMembershipAdd":
			val.GroupMembershipAdd = propValue.ConvertTo<bool>();
			break;
		case "GroupMembershipDelete":
			val.GroupMembershipDelete = propValue.ConvertTo<bool>();
			break;
		case "Item":
			val.Item = propValue.ConvertTo<bool>();
			break;
		case "LatestFirst":
			val.LatestFirst = propValue.ConvertTo<bool>();
			break;
		case "List":
			val.List = propValue.ConvertTo<bool>();
			break;
		case "Move":
			val.Move = propValue.ConvertTo<bool>();
			break;
		case "Navigation":
			val.Navigation = propValue.ConvertTo<bool>();
			break;
		case "RecursiveAll":
			val.RecursiveAll = propValue.ConvertTo<bool>();
			break;
		case "Rename":
			val.Rename = propValue.ConvertTo<bool>();
			break;
		case "RequireSecurityTrim":
			val.RequireSecurityTrim = propValue.ConvertTo<bool>();
			break;
		case "Restore":
			val.Restore = propValue.ConvertTo<bool>();
			break;
		case "RoleAssignmentAdd":
			val.RoleAssignmentAdd = propValue.ConvertTo<bool>();
			break;
		case "RoleAssignmentDelete":
			val.RoleAssignmentDelete = propValue.ConvertTo<bool>();
			break;
		case "RoleDefinitionAdd":
			val.RoleDefinitionAdd = propValue.ConvertTo<bool>();
			break;
		case "RoleDefinitionDelete":
			val.RoleDefinitionDelete = propValue.ConvertTo<bool>();
			break;
		case "RoleDefinitionUpdate":
			val.RoleDefinitionUpdate = propValue.ConvertTo<bool>();
			break;
		case "SecurityPolicy":
			val.SecurityPolicy = propValue.ConvertTo<bool>();
			break;
		case "Site":
			val.Site = propValue.ConvertTo<bool>();
			break;
		case "SystemUpdate":
			val.SystemUpdate = propValue.ConvertTo<bool>();
			break;
		case "Update":
			val.Update = propValue.ConvertTo<bool>();
			break;
		case "User":
			val.User = propValue.ConvertTo<bool>();
			break;
		case "View":
			val.View = propValue.ConvertTo<bool>();
			break;
		case "Web":
			val.Web = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPChangeQuery val = (SPChangeQuery)((target is SPChangeQuery) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Activity");
			DataConverter.WriteBoolean(writer, val.Activity, proxyContext);
			writer.WriteName("Add");
			DataConverter.WriteBoolean(writer, val.Add, proxyContext);
			writer.WriteName("Alert");
			DataConverter.WriteBoolean(writer, val.Alert, proxyContext);
			writer.WriteName("ChangeTokenEnd");
			DataConverter.WriteAsJson<SPChangeToken>(writer, val.ChangeTokenEnd, proxyContext);
			writer.WriteName("ChangeTokenStart");
			DataConverter.WriteAsJson<SPChangeToken>(writer, val.ChangeTokenStart, proxyContext);
			writer.WriteName("ContentType");
			DataConverter.WriteBoolean(writer, val.ContentType, proxyContext);
			writer.WriteName("DeleteObject");
			DataConverter.WriteBoolean(writer, val.Delete, proxyContext);
			writer.WriteName("FetchLimit");
			DataConverter.WriteInt64(writer, val.FetchLimit, proxyContext);
			writer.WriteName("Field");
			DataConverter.WriteBoolean(writer, val.Field, proxyContext);
			writer.WriteName("File");
			DataConverter.WriteBoolean(writer, val.File, proxyContext);
			writer.WriteName("Folder");
			DataConverter.WriteBoolean(writer, val.Folder, proxyContext);
			writer.WriteName("Group");
			DataConverter.WriteBoolean(writer, val.Group, proxyContext);
			writer.WriteName("GroupMembershipAdd");
			DataConverter.WriteBoolean(writer, val.GroupMembershipAdd, proxyContext);
			writer.WriteName("GroupMembershipDelete");
			DataConverter.WriteBoolean(writer, val.GroupMembershipDelete, proxyContext);
			writer.WriteName("Item");
			DataConverter.WriteBoolean(writer, val.Item, proxyContext);
			writer.WriteName("LatestFirst");
			DataConverter.WriteBoolean(writer, val.LatestFirst, proxyContext);
			writer.WriteName("List");
			DataConverter.WriteBoolean(writer, val.List, proxyContext);
			writer.WriteName("Move");
			DataConverter.WriteBoolean(writer, val.Move, proxyContext);
			writer.WriteName("Navigation");
			DataConverter.WriteBoolean(writer, val.Navigation, proxyContext);
			writer.WriteName("RecursiveAll");
			DataConverter.WriteBoolean(writer, val.RecursiveAll, proxyContext);
			writer.WriteName("Rename");
			DataConverter.WriteBoolean(writer, val.Rename, proxyContext);
			writer.WriteName("RequireSecurityTrim");
			DataConverter.WriteBoolean(writer, val.RequireSecurityTrim, proxyContext);
			writer.WriteName("Restore");
			DataConverter.WriteBoolean(writer, val.Restore, proxyContext);
			writer.WriteName("RoleAssignmentAdd");
			DataConverter.WriteBoolean(writer, val.RoleAssignmentAdd, proxyContext);
			writer.WriteName("RoleAssignmentDelete");
			DataConverter.WriteBoolean(writer, val.RoleAssignmentDelete, proxyContext);
			writer.WriteName("RoleDefinitionAdd");
			DataConverter.WriteBoolean(writer, val.RoleDefinitionAdd, proxyContext);
			writer.WriteName("RoleDefinitionDelete");
			DataConverter.WriteBoolean(writer, val.RoleDefinitionDelete, proxyContext);
			writer.WriteName("RoleDefinitionUpdate");
			DataConverter.WriteBoolean(writer, val.RoleDefinitionUpdate, proxyContext);
			writer.WriteName("SecurityPolicy");
			DataConverter.WriteBoolean(writer, val.SecurityPolicy, proxyContext);
			writer.WriteName("Site");
			DataConverter.WriteBoolean(writer, val.Site, proxyContext);
			writer.WriteName("SystemUpdate");
			DataConverter.WriteBoolean(writer, val.SystemUpdate, proxyContext);
			writer.WriteName("Update");
			DataConverter.WriteBoolean(writer, val.Update, proxyContext);
			writer.WriteName("User");
			DataConverter.WriteBoolean(writer, val.User, proxyContext);
			writer.WriteName("View");
			DataConverter.WriteBoolean(writer, val.View, proxyContext);
			writer.WriteName("Web");
			DataConverter.WriteBoolean(writer, val.Web, proxyContext);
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
			Name = "Activity",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Activity",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Add",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Add",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Alert",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Alert",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ChangeTokenEnd",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPChangeToken),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ChangeTokenEnd",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ChangeTokenStart",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPChangeToken),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ChangeTokenStart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ContentType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Delete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FetchLimit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 1000L,
			OriginalName = "FetchLimit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Field",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Field",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "File",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "File",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Folder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Folder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Group",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Group",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupMembershipAdd",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "GroupMembershipAdd",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupMembershipDelete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "GroupMembershipDelete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Item",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Item",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LatestFirst",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "LatestFirst",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "List",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "List",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Move",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Move",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Navigation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Navigation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecursiveAll",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RecursiveAll",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Rename",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Rename",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequireSecurityTrim",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RequireSecurityTrim",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Restore",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Restore",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RoleAssignmentAdd",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RoleAssignmentAdd",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RoleAssignmentDelete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RoleAssignmentDelete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RoleDefinitionAdd",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RoleDefinitionAdd",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RoleDefinitionDelete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RoleDefinitionDelete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RoleDefinitionUpdate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RoleDefinitionUpdate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SecurityPolicy",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SecurityPolicy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Site",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Site",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SystemUpdate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SystemUpdate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Update",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Update",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "User",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "User",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "View",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "View",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Web",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Web",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
