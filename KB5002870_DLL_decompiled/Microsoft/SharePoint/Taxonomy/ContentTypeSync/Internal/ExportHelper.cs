using System;
using System.Xml;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class ExportHelper
{
	internal const string PRIMENamespace = "urn:deployment-manifest-schema";

	internal const string SystemDataNameSpace = "urn:deployment-systemdata-schema";

	private SPSite hubSite;

	private string targetFolder;

	private MetadataWebServiceApplicationProxy proxy;

	internal MetadataWebServiceApplicationProxy Proxy => proxy;

	internal SPSite HubSite => hubSite;

	internal string TargetFolder => targetFolder;

	internal ExportHelper(MetadataWebServiceApplicationProxy metadataProxy, SPSite hubSite, string targetFolder)
	{
		this.hubSite = hubSite;
		this.targetFolder = targetFolder;
		proxy = metadataProxy;
	}

	internal string Export(SPContentType contentType)
	{
		ContentTypeExportHelper contentTypeExportHelper = new ContentTypeExportHelper(this, contentType);
		return contentTypeExportHelper.Export();
	}

	internal static void StartObjectsEnvelope(XmlTextWriter writer)
	{
		writer.WriteStartElement("SPObjects", "urn:deployment-manifest-schema");
	}

	internal static void StartObjectEnvelope(XmlTextWriter writer, string id, Type objectType, Guid parentId, Guid parentWebId, string parentWebUrl, string serverRelativeUrl)
	{
		writer.WriteStartElement("SPObject");
		writer.WriteAttributeString("Id", id);
		writer.WriteAttributeString("ObjectType", GetXmlTypeFromSPObjectType(objectType));
		writer.WriteAttributeString("ParentId", XmlConvert.ToString(parentId));
		writer.WriteAttributeString("ParentWebId", XmlConvert.ToString(parentWebId));
		if (!string.IsNullOrEmpty(parentWebUrl))
		{
			writer.WriteAttributeString("ParentWebUrl", parentWebUrl);
		}
		if (!string.IsNullOrEmpty(serverRelativeUrl))
		{
			writer.WriteAttributeString("Url", serverRelativeUrl);
		}
	}

	internal static void EndEnvelope(XmlTextWriter writer)
	{
		writer.WriteEndElement();
	}

	private static string GetXmlTypeFromSPObjectType(Type objectType)
	{
		string text = null;
		if (objectType == typeof(SPField))
		{
			return "DeploymentFieldTemplate";
		}
		if (objectType == typeof(SPContentType))
		{
			return "SPContentType";
		}
		if (objectType == typeof(SPWeb))
		{
			return "SPWeb";
		}
		throw new InvalidOperationException();
	}
}
