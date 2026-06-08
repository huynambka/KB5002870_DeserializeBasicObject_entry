using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ValueTypeConverter(typeof(ActionFacet), TargetTypeId = "{04005b67-4c09-433b-8d7a-0f8037ceb7a5}")]
internal class ActionFacetValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(ActionFacet);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Activities.ActionFacet";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		ActionFacet obj = new ActionFacet();
		return (object)(ActionFacet)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		ActionFacet val = (ActionFacet)((target is ActionFacet) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "checkin":
						val.Checkin = DataConverter.GetObject<CheckinFacet>(item, proxyContext);
						break;
					case "checkout":
						val.Checkout = DataConverter.GetObject<CheckoutFacet>(item, proxyContext);
						break;
					case "comment":
						val.Comment = DataConverter.GetObject<GetCommentFacet>(item, proxyContext);
						break;
					case "create":
						val.Create = DataConverter.GetObject<CreateFacet>(item, proxyContext);
						break;
					case "delete":
						val.Delete = DataConverter.GetObject<DeleteFacet>(item, proxyContext);
						break;
					case "discardCheckout":
						val.DiscardCheckout = DataConverter.GetObject<DiscardCheckoutFacet>(item, proxyContext);
						break;
					case "edit":
						val.Edit = DataConverter.GetObject<EditFacet>(item, proxyContext);
						break;
					case "mention":
						val.Mention = DataConverter.GetObject<GetMentionFacet>(item, proxyContext);
						break;
					case "move":
						val.Move = DataConverter.GetObject<MoveFacet>(item, proxyContext);
						break;
					case "rename":
						val.Rename = DataConverter.GetObject<RenameFacet>(item, proxyContext);
						break;
					case "restore":
						val.Restore = DataConverter.GetObject<RestoreFacet>(item, proxyContext);
						break;
					case "share":
						val.Share = DataConverter.GetObject<SharingFacet>(item, proxyContext);
						break;
					case "version":
						val.Version = DataConverter.GetObject<VersionFacet>(item, proxyContext);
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
		ActionFacet target = new ActionFacet();
		return (object)(ActionFacet)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ActionFacet val = (ActionFacet)((target is ActionFacet) ? target : null);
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
			"checkin" => val.Checkin, 
			"checkout" => val.Checkout, 
			"comment" => val.Comment, 
			"create" => val.Create, 
			"delete" => val.Delete, 
			"discardCheckout" => val.DiscardCheckout, 
			"edit" => val.Edit, 
			"mention" => val.Mention, 
			"move" => val.Move, 
			"rename" => val.Rename, 
			"restore" => val.Restore, 
			"share" => val.Share, 
			"version" => val.Version, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ActionFacet val = (ActionFacet)((target is ActionFacet) ? target : null);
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
		case "checkin":
			val.Checkin = propValue.ConvertTo<CheckinFacet>();
			break;
		case "checkout":
			val.Checkout = propValue.ConvertTo<CheckoutFacet>();
			break;
		case "comment":
			val.Comment = propValue.ConvertTo<GetCommentFacet>();
			break;
		case "create":
			val.Create = propValue.ConvertTo<CreateFacet>();
			break;
		case "delete":
			val.Delete = propValue.ConvertTo<DeleteFacet>();
			break;
		case "discardCheckout":
			val.DiscardCheckout = propValue.ConvertTo<DiscardCheckoutFacet>();
			break;
		case "edit":
			val.Edit = propValue.ConvertTo<EditFacet>();
			break;
		case "mention":
			val.Mention = propValue.ConvertTo<GetMentionFacet>();
			break;
		case "move":
			val.Move = propValue.ConvertTo<MoveFacet>();
			break;
		case "rename":
			val.Rename = propValue.ConvertTo<RenameFacet>();
			break;
		case "restore":
			val.Restore = propValue.ConvertTo<RestoreFacet>();
			break;
		case "share":
			val.Share = propValue.ConvertTo<SharingFacet>();
			break;
		case "version":
			val.Version = propValue.ConvertTo<VersionFacet>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		ActionFacet val = (ActionFacet)((target is ActionFacet) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("checkin");
			DataConverter.WriteAsJson<CheckinFacet>(writer, val.Checkin, proxyContext);
			writer.WriteName("checkout");
			DataConverter.WriteAsJson<CheckoutFacet>(writer, val.Checkout, proxyContext);
			writer.WriteName("comment");
			DataConverter.WriteAsJson<GetCommentFacet>(writer, val.Comment, proxyContext);
			writer.WriteName("create");
			DataConverter.WriteAsJson<CreateFacet>(writer, val.Create, proxyContext);
			writer.WriteName("delete");
			DataConverter.WriteAsJson<DeleteFacet>(writer, val.Delete, proxyContext);
			writer.WriteName("discardCheckout");
			DataConverter.WriteAsJson<DiscardCheckoutFacet>(writer, val.DiscardCheckout, proxyContext);
			writer.WriteName("edit");
			DataConverter.WriteAsJson<EditFacet>(writer, val.Edit, proxyContext);
			writer.WriteName("mention");
			DataConverter.WriteAsJson<GetMentionFacet>(writer, val.Mention, proxyContext);
			writer.WriteName("move");
			DataConverter.WriteAsJson<MoveFacet>(writer, val.Move, proxyContext);
			writer.WriteName("rename");
			DataConverter.WriteAsJson<RenameFacet>(writer, val.Rename, proxyContext);
			writer.WriteName("restore");
			DataConverter.WriteAsJson<RestoreFacet>(writer, val.Restore, proxyContext);
			writer.WriteName("share");
			DataConverter.WriteAsJson<SharingFacet>(writer, val.Share, proxyContext);
			writer.WriteName("version");
			DataConverter.WriteAsJson<VersionFacet>(writer, val.Version, proxyContext);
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
			Name = "checkin",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CheckinFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Checkin",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "checkout",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CheckoutFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Checkout",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "comment",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(GetCommentFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Comment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "create",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CreateFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Create",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "delete",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DeleteFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Delete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "discardCheckout",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DiscardCheckoutFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DiscardCheckout",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "edit",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EditFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Edit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "mention",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(GetMentionFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Mention",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "move",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(MoveFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Move",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "rename",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(RenameFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Rename",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "restore",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(RestoreFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Restore",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "share",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Share",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "version",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(VersionFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Version",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
