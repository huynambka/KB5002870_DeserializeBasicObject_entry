using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ValueTypeConverter(typeof(SPActivityRequest), TargetTypeId = "{65927107-94a9-49b6-ad5c-ed3661b580eb}")]
internal class SPActivityRequestValueTypeConverter : ValueTypeConverter
{
	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPActivityRequest);

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Activities.ActivityClientRequest";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPActivityRequest obj = new SPActivityRequest();
		return (object)(SPActivityRequest)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPActivityRequest val = (SPActivityRequest)((target is SPActivityRequest) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "comment":
						val.Comment = DataConverter.GetObject<CommentFacet>(item, proxyContext);
						break;
					case "contentAction":
						val.ContentAction = DataConverter.ToString(item, proxyContext);
						break;
					case "contentId":
						val.ContentId = DataConverter.ToString(item, proxyContext);
						break;
					case "contentOrigin":
						val.ContentOrigin = DataConverter.ToString(item, proxyContext);
						break;
					case "created":
						val.Created = DataConverter.ToString(item, proxyContext);
						break;
					case "id":
						val.Id = DataConverter.ToGuid(item, proxyContext);
						break;
					case "mention":
						val.Mention = DataConverter.GetObject<MentionFacet>(item, proxyContext);
						break;
					case "navigationId":
						val.NavigationId = DataConverter.ToString(item, proxyContext);
						break;
					case "revisionSet":
						val.RevisionSet = DataConverter.GetObject<RevisionSetFacet>(item, proxyContext);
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
		SPActivityRequest target = new SPActivityRequest();
		return (object)(SPActivityRequest)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPActivityRequest val = (SPActivityRequest)((target is SPActivityRequest) ? target : null);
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
			"comment" => val.Comment, 
			"contentAction" => val.ContentAction, 
			"contentId" => val.ContentId, 
			"contentOrigin" => val.ContentOrigin, 
			"created" => val.Created, 
			"id" => val.Id, 
			"mention" => val.Mention, 
			"navigationId" => val.NavigationId, 
			"revisionSet" => val.RevisionSet, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPActivityRequest val = (SPActivityRequest)((target is SPActivityRequest) ? target : null);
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
		case "comment":
			val.Comment = propValue.ConvertTo<CommentFacet>();
			break;
		case "contentAction":
			val.ContentAction = propValue.ConvertTo<string>();
			break;
		case "contentId":
			val.ContentId = propValue.ConvertTo<string>();
			break;
		case "contentOrigin":
			val.ContentOrigin = propValue.ConvertTo<string>();
			break;
		case "created":
			val.Created = propValue.ConvertTo<string>();
			break;
		case "id":
			val.Id = propValue.ConvertTo<Guid>();
			break;
		case "mention":
			val.Mention = propValue.ConvertTo<MentionFacet>();
			break;
		case "navigationId":
			val.NavigationId = propValue.ConvertTo<string>();
			break;
		case "revisionSet":
			val.RevisionSet = propValue.ConvertTo<RevisionSetFacet>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPActivityRequest val = (SPActivityRequest)((target is SPActivityRequest) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("comment");
			DataConverter.WriteAsJson<CommentFacet>(writer, val.Comment, proxyContext);
			writer.WriteName("contentAction");
			DataConverter.WriteString(writer, val.ContentAction, proxyContext);
			writer.WriteName("contentId");
			DataConverter.WriteString(writer, val.ContentId, proxyContext);
			writer.WriteName("contentOrigin");
			DataConverter.WriteString(writer, val.ContentOrigin, proxyContext);
			writer.WriteName("created");
			DataConverter.WriteString(writer, val.Created, proxyContext);
			writer.WriteName("id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			writer.WriteName("mention");
			DataConverter.WriteAsJson<MentionFacet>(writer, val.Mention, proxyContext);
			writer.WriteName("navigationId");
			DataConverter.WriteString(writer, val.NavigationId, proxyContext);
			writer.WriteName("revisionSet");
			DataConverter.WriteAsJson<RevisionSetFacet>(writer, val.RevisionSet, proxyContext);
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
			Name = "comment",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CommentFacet),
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
			Name = "contentAction",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentAction",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "contentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "contentOrigin",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentOrigin",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "created",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Created",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "id",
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
			Name = "mention",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(MentionFacet),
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
			Name = "navigationId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NavigationId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "revisionSet",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(RevisionSetFacet),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RevisionSet",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
