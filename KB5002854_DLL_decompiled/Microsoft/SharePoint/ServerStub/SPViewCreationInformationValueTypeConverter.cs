using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPViewCreationInformation), TargetTypeId = "{a3547807-7266-42f3-b055-afa6e840e458}")]
internal class SPViewCreationInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPViewCreationInformation);

	protected override string TargetTypeScriptClientFullName => "SP.ViewCreationInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPViewCreationInformation obj = new SPViewCreationInformation();
		return (object)(SPViewCreationInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPViewCreationInformation val = (SPViewCreationInformation)((target is SPViewCreationInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "baseViewId":
						val.baseViewId = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Paged":
						val.Paged = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "PersonalView":
						val.PersonalView = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Query":
						val.Query = DataConverter.ToString(item, proxyContext);
						break;
					case "RowLimit":
						val.RowLimit = DataConverter.ToUInt32(item, proxyContext);
						break;
					case "SetAsDefaultView":
						val.SetAsDefaultView = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewFields":
						val.ViewFields = DataConverter.ToStringCollection(item, proxyContext);
						break;
					case "ViewTypeKind":
						val.ViewType = DataConverter.ToEnum<SPViewType>(item, proxyContext);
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
		SPViewCreationInformation target = new SPViewCreationInformation();
		return (object)(SPViewCreationInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPViewCreationInformation val = (SPViewCreationInformation)((target is SPViewCreationInformation) ? target : null);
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
			"baseViewId" => val.baseViewId, 
			"Paged" => val.Paged, 
			"PersonalView" => val.PersonalView, 
			"Query" => val.Query, 
			"RowLimit" => val.RowLimit, 
			"SetAsDefaultView" => val.SetAsDefaultView, 
			"Title" => val.Title, 
			"ViewFields" => val.ViewFields, 
			"ViewTypeKind" => val.ViewType, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPViewCreationInformation val = (SPViewCreationInformation)((target is SPViewCreationInformation) ? target : null);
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
		case "baseViewId":
			val.baseViewId = propValue.ConvertTo<int>();
			break;
		case "Paged":
			val.Paged = propValue.ConvertTo<bool>();
			break;
		case "PersonalView":
			val.PersonalView = propValue.ConvertTo<bool>();
			break;
		case "Query":
			val.Query = propValue.ConvertTo<string>();
			break;
		case "RowLimit":
			val.RowLimit = propValue.ConvertTo<uint>();
			break;
		case "SetAsDefaultView":
			val.SetAsDefaultView = propValue.ConvertTo<bool>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "ViewFields":
			val.ViewFields = propValue.ConvertTo<StringCollection>();
			break;
		case "ViewTypeKind":
			val.ViewType = propValue.ConvertTo<SPViewType>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		SPViewCreationInformation val = (SPViewCreationInformation)((target is SPViewCreationInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("baseViewId");
			DataConverter.WriteInt32(writer, val.baseViewId, proxyContext);
			writer.WriteName("Paged");
			DataConverter.WriteBoolean(writer, val.Paged, proxyContext);
			writer.WriteName("PersonalView");
			DataConverter.WriteBoolean(writer, val.PersonalView, proxyContext);
			writer.WriteName("Query");
			DataConverter.WriteString(writer, val.Query, proxyContext);
			writer.WriteName("RowLimit");
			DataConverter.WriteUInt32(writer, val.RowLimit, proxyContext);
			writer.WriteName("SetAsDefaultView");
			DataConverter.WriteBoolean(writer, val.SetAsDefaultView, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("ViewFields");
			DataConverter.WriteStringCollection(writer, val.ViewFields, proxyContext);
			writer.WriteName("ViewTypeKind");
			DataConverter.WriteEnum<SPViewType>(writer, val.ViewType, proxyContext);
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
			Name = "baseViewId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "baseViewId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Paged",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Paged",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PersonalView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PersonalView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Query",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Query",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RowLimit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 30u,
			OriginalName = "RowLimit",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SetAsDefaultView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SetAsDefaultView",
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
			Name = "ViewFields",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StringCollection),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewTypeKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPViewType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPViewType)0,
			OriginalName = "ViewType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
