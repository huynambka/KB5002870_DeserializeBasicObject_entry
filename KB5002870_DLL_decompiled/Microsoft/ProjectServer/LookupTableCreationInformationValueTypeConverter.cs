using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ValueTypeConverter(typeof(LookupTableCreationInformation), TargetTypeId = "{65b9287a-3a7e-4477-a18b-f116bf2716f1}")]
internal class LookupTableCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(LookupTableCreationInformation);

	protected override string TargetTypeScriptClientFullName => "PS.LookupTableCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		LookupTableCreationInformation obj = new LookupTableCreationInformation();
		return (LookupTableCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		LookupTableCreationInformation lookupTableCreationInformation = target as LookupTableCreationInformation;
		if (lookupTableCreationInformation != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Entries":
						lookupTableCreationInformation.Entries = DataConverter.ToReadOnlyCollection<LookupEntryCreationInformation>(item, proxyContext);
						break;
					case "Id":
						lookupTableCreationInformation.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Masks":
						lookupTableCreationInformation.Masks = DataConverter.ToReadOnlyCollection<LookupMask>(item, proxyContext);
						break;
					case "Name":
						lookupTableCreationInformation.Name = DataConverter.ToString(item, proxyContext);
						break;
					case "SortOrder":
						lookupTableCreationInformation.SortOrder = DataConverter.ToEnum<LookupTables.SortOrder>(item, proxyContext);
						break;
					}
				}
			}
		}
		return lookupTableCreationInformation;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		LookupTableCreationInformation target = new LookupTableCreationInformation();
		return (LookupTableCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupTableCreationInformation lookupTableCreationInformation))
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
			"Entries" => lookupTableCreationInformation.Entries, 
			"Id" => lookupTableCreationInformation.Id, 
			"Masks" => lookupTableCreationInformation.Masks, 
			"Name" => lookupTableCreationInformation.Name, 
			"SortOrder" => lookupTableCreationInformation.SortOrder, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupTableCreationInformation lookupTableCreationInformation))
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
		case "Entries":
			lookupTableCreationInformation.Entries = propValue.ConvertTo<ReadOnlyCollection<LookupEntryCreationInformation>>();
			break;
		case "Id":
			lookupTableCreationInformation.Id = propValue.ConvertTo<Guid>();
			break;
		case "Masks":
			lookupTableCreationInformation.Masks = propValue.ConvertTo<ReadOnlyCollection<LookupMask>>();
			break;
		case "Name":
			lookupTableCreationInformation.Name = propValue.ConvertTo<string>();
			break;
		case "SortOrder":
			lookupTableCreationInformation.SortOrder = propValue.ConvertTo<LookupTables.SortOrder>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupTableCreationInformation lookupTableCreationInformation)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Entries");
			DataConverter.WriteAsJsonArray(writer, lookupTableCreationInformation.Entries, proxyContext);
			writer.WriteName("Id");
			DataConverter.WriteGuid(writer, lookupTableCreationInformation.Id, proxyContext);
			writer.WriteName("Masks");
			DataConverter.WriteAsJsonArray(writer, lookupTableCreationInformation.Masks, proxyContext);
			writer.WriteName("Name");
			DataConverter.WriteString(writer, lookupTableCreationInformation.Name, proxyContext);
			writer.WriteName("SortOrder");
			DataConverter.WriteEnum(writer, lookupTableCreationInformation.SortOrder, proxyContext);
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
			Name = "Entries",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<LookupEntryCreationInformation>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Entries",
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
			Name = "Masks",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<LookupMask>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Masks",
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
			Name = "SortOrder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupTables.SortOrder),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = LookupTables.SortOrder.UserDefined,
			OriginalName = "SortOrder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
