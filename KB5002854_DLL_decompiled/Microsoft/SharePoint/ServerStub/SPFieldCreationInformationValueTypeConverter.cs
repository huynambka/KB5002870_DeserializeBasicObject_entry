using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPFieldCreationInformation), TargetTypeId = "{46c21c03-8e93-4e5a-bf90-228366397c9a}")]
internal class SPFieldCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPFieldCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.FieldCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPFieldCreationInformation obj = new SPFieldCreationInformation();
		return (object)(SPFieldCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPFieldCreationInformation val = (SPFieldCreationInformation)((target is SPFieldCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "Choices":
						val.Choices = DataConverter.ToStringCollection(item, proxyContext);
						break;
					case "IsCompactName":
						val.IsCompactName = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "LookupFieldName":
						val.LookupFieldName = DataConverter.ToString(item, proxyContext);
						break;
					case "LookupListId":
						val.LookupListId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "LookupWebId":
						val.LookupWebId = DataConverter.ToGuid(item, proxyContext);
						break;
					case "Required":
						val.Required = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "FieldTypeKind":
						val.Type = DataConverter.ToInt32(item, proxyContext);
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
		SPFieldCreationInformation target = new SPFieldCreationInformation();
		return (object)(SPFieldCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCreationInformation val = (SPFieldCreationInformation)((target is SPFieldCreationInformation) ? target : null);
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
			"Choices" => val.Choices, 
			"IsCompactName" => val.IsCompactName, 
			"LookupFieldName" => val.LookupFieldName, 
			"LookupListId" => val.LookupListId, 
			"LookupWebId" => val.LookupWebId, 
			"Required" => val.Required, 
			"Title" => val.Title, 
			"FieldTypeKind" => val.Type, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCreationInformation val = (SPFieldCreationInformation)((target is SPFieldCreationInformation) ? target : null);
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
		case "Choices":
			val.Choices = propValue.ConvertTo<StringCollection>();
			break;
		case "IsCompactName":
			val.IsCompactName = propValue.ConvertTo<bool>();
			break;
		case "LookupFieldName":
			val.LookupFieldName = propValue.ConvertTo<string>();
			break;
		case "LookupListId":
			val.LookupListId = propValue.ConvertTo<Guid>();
			break;
		case "LookupWebId":
			val.LookupWebId = propValue.ConvertTo<Guid>();
			break;
		case "Required":
			val.Required = propValue.ConvertTo<bool>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "FieldTypeKind":
			val.Type = propValue.ConvertTo<int>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldCreationInformation val = (SPFieldCreationInformation)((target is SPFieldCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("Choices");
			DataConverter.WriteStringCollection(writer, val.Choices, proxyContext);
			writer.WriteName("IsCompactName");
			DataConverter.WriteBoolean(writer, val.IsCompactName, proxyContext);
			writer.WriteName("LookupFieldName");
			DataConverter.WriteString(writer, val.LookupFieldName, proxyContext);
			writer.WriteName("LookupListId");
			DataConverter.WriteGuid(writer, val.LookupListId, proxyContext);
			writer.WriteName("LookupWebId");
			DataConverter.WriteGuid(writer, val.LookupWebId, proxyContext);
			writer.WriteName("Required");
			DataConverter.WriteBoolean(writer, val.Required, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("FieldTypeKind");
			DataConverter.WriteInt32(writer, val.Type, proxyContext);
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
			Name = "Choices",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StringCollection),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Choices",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCompactName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCompactName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupFieldName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupFieldName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "LookupListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupWebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "LookupWebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Required",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Required",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldTypeKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Type",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
