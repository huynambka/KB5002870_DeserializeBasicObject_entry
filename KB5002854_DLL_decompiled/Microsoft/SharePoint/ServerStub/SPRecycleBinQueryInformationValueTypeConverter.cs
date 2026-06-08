using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPRecycleBinQueryInformation), TargetTypeId = "{d525b376-6849-48db-b9d3-7a58f1b00bdf}")]
internal class SPRecycleBinQueryInformationValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPRecycleBinQueryInformation);

	protected override string TargetTypeScriptClientFullName => "SP.RecycleBinQueryInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPRecycleBinQueryInformation obj = new SPRecycleBinQueryInformation();
		return (object)(SPRecycleBinQueryInformation)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPRecycleBinQueryInformation val = (SPRecycleBinQueryInformation)((target is SPRecycleBinQueryInformation) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "IsAscending":
						val.IsAscending = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "ItemState":
						val.ItemState = DataConverter.ToEnum<SPRecycleBinItemState>(item, proxyContext);
						break;
					case "OrderBy":
						val.OrderBy = DataConverter.ToEnum<SPRecycleBinOrderBy>(item, proxyContext);
						break;
					case "PagingInfo":
						val.PagingInfo = DataConverter.ToString(item, proxyContext);
						break;
					case "RowLimit":
						val.RowLimit = DataConverter.ToInt32(item, proxyContext);
						break;
					case "ShowOnlyMyItems":
						val.ShowOnlyMyItems = DataConverter.ToBoolean(item, proxyContext);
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
		SPRecycleBinQueryInformation target = new SPRecycleBinQueryInformation();
		return (object)(SPRecycleBinQueryInformation)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRecycleBinQueryInformation val = (SPRecycleBinQueryInformation)((target is SPRecycleBinQueryInformation) ? target : null);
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
			"IsAscending" => val.IsAscending, 
			"ItemState" => val.ItemState, 
			"OrderBy" => val.OrderBy, 
			"PagingInfo" => val.PagingInfo, 
			"RowLimit" => val.RowLimit, 
			"ShowOnlyMyItems" => val.ShowOnlyMyItems, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRecycleBinQueryInformation val = (SPRecycleBinQueryInformation)((target is SPRecycleBinQueryInformation) ? target : null);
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
		case "IsAscending":
			val.IsAscending = propValue.ConvertTo<bool>();
			break;
		case "ItemState":
			val.ItemState = propValue.ConvertTo<SPRecycleBinItemState>();
			break;
		case "OrderBy":
			val.OrderBy = propValue.ConvertTo<SPRecycleBinOrderBy>();
			break;
		case "PagingInfo":
			val.PagingInfo = propValue.ConvertTo<string>();
			break;
		case "RowLimit":
			val.RowLimit = propValue.ConvertTo<int>();
			break;
		case "ShowOnlyMyItems":
			val.ShowOnlyMyItems = propValue.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SPRecycleBinQueryInformation val = (SPRecycleBinQueryInformation)((target is SPRecycleBinQueryInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("IsAscending");
			DataConverter.WriteBoolean(writer, val.IsAscending, proxyContext);
			writer.WriteName("ItemState");
			DataConverter.WriteEnum<SPRecycleBinItemState>(writer, val.ItemState, proxyContext);
			writer.WriteName("OrderBy");
			DataConverter.WriteEnum<SPRecycleBinOrderBy>(writer, val.OrderBy, proxyContext);
			writer.WriteName("PagingInfo");
			DataConverter.WriteString(writer, val.PagingInfo, proxyContext);
			writer.WriteName("RowLimit");
			DataConverter.WriteInt32(writer, val.RowLimit, proxyContext);
			writer.WriteName("ShowOnlyMyItems");
			DataConverter.WriteBoolean(writer, val.ShowOnlyMyItems, proxyContext);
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
			Name = "IsAscending",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsAscending",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRecycleBinItemState),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRecycleBinItemState)0,
			OriginalName = "ItemState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OrderBy",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRecycleBinOrderBy),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRecycleBinOrderBy)0,
			OriginalName = "OrderBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PagingInfo",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PagingInfo",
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
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RowLimit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowOnlyMyItems",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowOnlyMyItems",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
