using System;
using System.Collections.Generic;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt.OpcSchema;

internal static class RelationshipsXml
{
	public const string RelationshipsFolderName = "_rels";

	public const string RelationshipsFileExtension = ".rels";

	private const string XmlDeclarationText = "version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"";

	private const string RelationshipsNamespace = "http://schemas.openxmlformats.org/package/2006/relationships";

	private const string RootNodeName = "Relationships";

	private const string RelationshipElementName = "Relationship";

	private const string IdAttributeName = "Id";

	private const string TypeAttributeName = "Type";

	private const string TargetAttributeName = "Target";

	private const string NullTargetValue = "NULL";

	private const string TargetModeAttributeName = "TargetMode";

	private const string TargetModeExternalName = "External";

	private const string TargetModeInternalName = "Internal";

	public static readonly PartUri PackageRootRelationshipsPartUri = PartUri.Create("/_rels/.rels");

	public static Atom BuildRelationshipsXml(RelationshipSource relSource)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(atomBuilder))
		{
			xmlWriter.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"");
			xmlWriter.WriteWhitespace("\r\n");
			xmlWriter.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
			foreach (Relationship relationship in relSource.Relationships)
			{
				WriteRelationshipElement(xmlWriter, relSource, relationship);
			}
			xmlWriter.WriteEndElement();
		}
		return atomBuilder.FinishBuild();
	}

	public static PartUri BuildRelationshipsUri(PartRoot partRoot)
	{
		List<string> list = partRoot.Uri.SplitIntoPathSegments();
		int index = checked(list.Count - 1);
		list[index] += ".rels";
		list.Insert(index, "_rels");
		return PartUri.CreateFromPathSegments(list);
	}

	private static void WriteRelationshipElement(XmlWriter xmlWriter, RelationshipSource relSource, Relationship rel)
	{
		xmlWriter.WriteStartElement("Relationship", "http://schemas.openxmlformats.org/package/2006/relationships");
		xmlWriter.WriteAttributeString("Id", rel.Id);
		xmlWriter.WriteAttributeString("Type", rel.RelationshipType);
		if (rel is InternalRelationship)
		{
			InternalRelationship internalRelationship = rel as InternalRelationship;
			string value;
			if (internalRelationship.TargetPart != null)
			{
				if (relSource is PartRoot)
				{
					value = internalRelationship.TargetPart.Uri.MakeRelativePath(((PartRoot)relSource).Uri);
				}
				else
				{
					if (!(relSource is PackageRoot))
					{
						throw new MissingCodeException("Unknown subclass of RelationshipSource.");
					}
					value = internalRelationship.TargetPart.Uri.MakePathRelativeToPackageRoot();
				}
			}
			else
			{
				value = "NULL";
			}
			xmlWriter.WriteAttributeString("Target", value);
		}
		else
		{
			if (!(rel is ExternalRelationship))
			{
				throw new MissingCodeException("Unknown subclass of Relationship.");
			}
			ExternalRelationship externalRelationship = rel as ExternalRelationship;
			xmlWriter.WriteAttributeString("Target", externalRelationship.TargetUri.ToString());
			xmlWriter.WriteAttributeString("TargetMode", "External");
		}
		xmlWriter.WriteEndElement();
	}

	public static void UpdateRelationshipsFromXml(RelationshipSource relSource, Bytes relXml, PartRootDictionary targetParts)
	{
		if (relSource == null)
		{
			throw new ArgumentNullException("relSource");
		}
		if (relXml == null)
		{
			throw new ArgumentNullException("relXml");
		}
		if (targetParts == null)
		{
			throw new ArgumentNullException("targetParts");
		}
		HashSet<Relationship> hashSet = new HashSet<Relationship>(relSource.Relationships);
		using (XmlReader xmlReader = XmlReader.Create(new StreamFromBytes(relXml)))
		{
			while (xmlReader.ReadToFollowing("Relationship", "http://schemas.openxmlformats.org/package/2006/relationships"))
			{
				Relationship item;
				using (XmlReader xmlRelationshipReader = xmlReader.ReadSubtree())
				{
					item = CreateOrUpdateRelationshipFromXmlElement(xmlRelationshipReader, relSource, targetParts);
				}
				hashSet.Remove(item);
			}
		}
		foreach (Relationship item2 in hashSet)
		{
			relSource.DeleteRelationship(item2);
		}
	}

	public static PartUri GetSourcePartUri(PartUri relationshipsPartUri)
	{
		List<string> list = relationshipsPartUri.SplitIntoPathSegments();
		checked
		{
			int num = list.Count - 1;
			int index = num - 1;
			if (!list[num].EndsWith(".rels"))
			{
				throw new ArgumentException("The given URI is not a Relationships Part URI.", "relationshipsPartUri");
			}
			if (list[index] != "_rels")
			{
				throw new ArgumentException("The given URI is not a Relationships Part URI.", "relationshipsPartUri");
			}
			list[num] = list[num].Substring(0, list[num].Length - ".rels".Length);
			list.RemoveAt(index);
			return PartUri.CreateFromPathSegments(list);
		}
	}

	private static Relationship CreateOrUpdateRelationshipFromXmlElement(XmlReader xmlRelationshipReader, RelationshipSource relSource, PartRootDictionary targetParts)
	{
		xmlRelationshipReader.Read();
		if (xmlRelationshipReader.NodeType != XmlNodeType.Element || xmlRelationshipReader.LocalName != "Relationship" || xmlRelationshipReader.NamespaceURI != "http://schemas.openxmlformats.org/package/2006/relationships")
		{
			throw new ErrorExceptionTag(23660386u, ErrorValue.FdaSchemaInvalid);
		}
		string attribute = xmlRelationshipReader.GetAttribute("Id");
		string attribute2 = xmlRelationshipReader.GetAttribute("Type");
		string attribute3 = xmlRelationshipReader.GetAttribute("Target");
		string text = xmlRelationshipReader.GetAttribute("TargetMode") ?? "Internal";
		if (attribute == null || attribute2 == null || attribute3 == null)
		{
			throw new ErrorExceptionTag(23660387u, ErrorValue.FdaSchemaInvalid);
		}
		PartUri partUri = null;
		Uri uri = null;
		if (text == "Internal")
		{
			if (attribute3 != "NULL")
			{
				if (relSource is PartRoot)
				{
					partUri = PartUri.CreateFromRelativePath(((PartRoot)relSource).Uri, attribute3);
				}
				else
				{
					if (!(relSource is PackageRoot))
					{
						throw new MissingCodeException("Unknown subclass of RelationshipSource.");
					}
					partUri = PartUri.CreateFromPathRelativeToPackageRoot(attribute3);
				}
			}
		}
		else
		{
			if (!(text == "External"))
			{
				throw new Exception($"Encountered invalid Relationship XML: unknown TargetMode {text}.");
			}
			uri = new Uri(attribute3, UriKind.RelativeOrAbsolute);
		}
		Relationship relationship = relSource.GetRelationship(attribute);
		if (relationship == null)
		{
			relationship = ((!(text == "Internal")) ? CreateExternalRelationship(attribute, uri) : CreateInternalRelationship(attribute, partUri, targetParts));
			relSource.AddRelationship(relationship);
		}
		else if (text == "Internal")
		{
			UpdateInternalRelationship(relationship, partUri, targetParts);
		}
		else
		{
			UpdateExternalRelationship(relationship, uri);
		}
		if (relationship.RelationshipType != attribute2)
		{
			relationship.RelationshipType = attribute2;
		}
		return relationship;
	}

	private static Relationship CreateInternalRelationship(string relId, PartUri targetUri, PartRootDictionary targetParts)
	{
		PartRoot partRoot;
		if (targetUri != null)
		{
			if (!targetParts.TryGetPartRoot(targetUri, out partRoot))
			{
				throw new Exception($"Relationship '{relId}' points to unknown target '{targetUri}'.");
			}
		}
		else
		{
			partRoot = null;
		}
		InternalRelationship internalRelationship = new InternalRelationship();
		internalRelationship.Id = relId;
		internalRelationship.TargetPart = partRoot;
		return internalRelationship;
	}

	private static void UpdateInternalRelationship(Relationship relationship, PartUri newTargetUri, PartRootDictionary targetParts)
	{
		if (!(relationship is InternalRelationship internalRelationship))
		{
			throw new ArgumentException("The relationship type changed; is that possible?", "relationship");
		}
		if (newTargetUri == null && internalRelationship.TargetPart != null)
		{
			internalRelationship.TargetPart = null;
			return;
		}
		if (!targetParts.TryGetPartRoot(newTargetUri, out var partRoot))
		{
			throw new Exception($"Relationship '{internalRelationship.Id}' cannot be changed to point to unknown target '{newTargetUri}'.");
		}
		if (internalRelationship.TargetPart != partRoot)
		{
			internalRelationship.TargetPart = partRoot;
		}
	}

	private static Relationship CreateExternalRelationship(string relId, Uri targetUri)
	{
		ExternalRelationship externalRelationship = new ExternalRelationship();
		externalRelationship.Id = relId;
		externalRelationship.TargetUri = targetUri;
		return externalRelationship;
	}

	private static void UpdateExternalRelationship(Relationship relationship, Uri newTargetUri)
	{
		if (!(relationship is ExternalRelationship externalRelationship))
		{
			throw new ArgumentException("The relationship type changed; is that possible?", "relationship");
		}
		if (externalRelationship.TargetUri.ToString() != newTargetUri.ToString())
		{
			externalRelationship.TargetUri = newTargetUri;
		}
	}
}
