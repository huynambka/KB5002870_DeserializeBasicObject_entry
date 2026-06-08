using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ServerStub.WebParts;

[ValueTypeConverter(typeof(TileData), TargetTypeId = "{9786d53b-4147-4e57-9d94-1d9f335d42b3}")]
internal class TileDataValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(TileData);

	protected override string TargetTypeScriptClientFullName => "SP.WebParts.TileData";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		TileData obj = new TileData();
		return (object)(TileData)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		TileData val = (TileData)((target is TileData) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "BackgroundCollageImageLocations":
						val.BackgroundCollageImageLocations = DataConverter.ToReadOnlyCollection<string>(item, proxyContext);
						break;
					case "BackgroundImageLocation":
						val.BackgroundImageLocation = DataConverter.ToString(item, proxyContext);
						break;
					case "BackgroundImageRendersAsIcon":
						val.BackgroundImageRendersAsIcon = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "BodyText":
						val.BodyText = DataConverter.ToString(item, proxyContext);
						break;
					case "Description":
						val.Description = DataConverter.ToString(item, proxyContext);
						break;
					case "HoverDisabled":
						val.HoverDisabled = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ID":
						val.ID = DataConverter.ToInt32(item, proxyContext);
						break;
					case "IsWide":
						val.IsWide = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "LinkLocation":
						val.LinkLocation = DataConverter.ToString(item, proxyContext);
						break;
					case "TileOrder":
						val.TileOrder = DataConverter.ToInt32(item, proxyContext);
						break;
					case "Title":
						val.Title = DataConverter.ToString(item, proxyContext);
						break;
					case "TransparentOverlay":
						val.TransparentOverlay = DataConverter.ToBoolean(item, proxyContext);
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
		TileData target = new TileData();
		return (object)(TileData)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		TileData val = (TileData)((target is TileData) ? target : null);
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
			"BackgroundCollageImageLocations" => val.BackgroundCollageImageLocations, 
			"BackgroundImageLocation" => val.BackgroundImageLocation, 
			"BackgroundImageRendersAsIcon" => val.BackgroundImageRendersAsIcon, 
			"BodyText" => val.BodyText, 
			"Description" => val.Description, 
			"HoverDisabled" => val.HoverDisabled, 
			"ID" => val.ID, 
			"IsWide" => val.IsWide, 
			"LinkLocation" => val.LinkLocation, 
			"TileOrder" => val.TileOrder, 
			"Title" => val.Title, 
			"TransparentOverlay" => val.TransparentOverlay, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		TileData val = (TileData)((target is TileData) ? target : null);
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
		case "BackgroundCollageImageLocations":
			val.BackgroundCollageImageLocations = propValue.ConvertTo<IEnumerable<string>>();
			break;
		case "BackgroundImageLocation":
			val.BackgroundImageLocation = propValue.ConvertTo<string>();
			break;
		case "BackgroundImageRendersAsIcon":
			val.BackgroundImageRendersAsIcon = propValue.ConvertTo<bool>();
			break;
		case "BodyText":
			val.BodyText = propValue.ConvertTo<string>();
			break;
		case "Description":
			val.Description = propValue.ConvertTo<string>();
			break;
		case "HoverDisabled":
			val.HoverDisabled = propValue.ConvertTo<bool>();
			break;
		case "ID":
			val.ID = propValue.ConvertTo<int>();
			break;
		case "IsWide":
			val.IsWide = propValue.ConvertTo<bool>();
			break;
		case "LinkLocation":
			val.LinkLocation = propValue.ConvertTo<string>();
			break;
		case "TileOrder":
			val.TileOrder = propValue.ConvertTo<int>();
			break;
		case "Title":
			val.Title = propValue.ConvertTo<string>();
			break;
		case "TransparentOverlay":
			val.TransparentOverlay = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		TileData val = (TileData)((target is TileData) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("BackgroundCollageImageLocations");
			DataConverter.WriteAsJsonArray(writer, val.BackgroundCollageImageLocations, proxyContext);
			writer.WriteName("BackgroundImageLocation");
			DataConverter.WriteString(writer, val.BackgroundImageLocation, proxyContext);
			writer.WriteName("BackgroundImageRendersAsIcon");
			DataConverter.WriteBoolean(writer, val.BackgroundImageRendersAsIcon, proxyContext);
			writer.WriteName("BodyText");
			DataConverter.WriteString(writer, val.BodyText, proxyContext);
			writer.WriteName("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			writer.WriteName("HoverDisabled");
			DataConverter.WriteBoolean(writer, val.HoverDisabled, proxyContext);
			writer.WriteName("ID");
			DataConverter.WriteInt32(writer, val.ID, proxyContext);
			writer.WriteName("IsWide");
			DataConverter.WriteBoolean(writer, val.IsWide, proxyContext);
			writer.WriteName("LinkLocation");
			DataConverter.WriteString(writer, val.LinkLocation, proxyContext);
			writer.WriteName("TileOrder");
			DataConverter.WriteInt32(writer, val.TileOrder, proxyContext);
			writer.WriteName("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			writer.WriteName("TransparentOverlay");
			DataConverter.WriteBoolean(writer, val.TransparentOverlay, proxyContext);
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
			Name = "BackgroundCollageImageLocations",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BackgroundCollageImageLocations",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BackgroundImageLocation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BackgroundImageLocation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BackgroundImageRendersAsIcon",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "BackgroundImageRendersAsIcon",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BodyText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BodyText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
			Name = "HoverDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HoverDisabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsWide",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsWide",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkLocation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkLocation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TileOrder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TileOrder",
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
			Name = "TransparentOverlay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TransparentOverlay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
