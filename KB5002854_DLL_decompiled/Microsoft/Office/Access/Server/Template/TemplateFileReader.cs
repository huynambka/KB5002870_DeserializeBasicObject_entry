using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Template;

internal sealed class TemplateFileReader
{
	internal static class RelationshipType
	{
		private const string RA = "http://schemas.microsoft.com/office/access/2005/04/template/";

		private const string R14 = "http://schemas.microsoft.com/office/2007/relationships/";

		internal const string Start = "http://schemas.microsoft.com/office/access/2005/04/template/start";

		internal const string NavigationPane = "http://schemas.microsoft.com/office/access/2005/04/template/nav-pane";

		internal const string ClientObject = "http://schemas.microsoft.com/office/access/2005/04/template/object";

		internal const string Metadata = "http://schemas.microsoft.com/office/access/2005/04/template/object-metadata";

		internal const string SampleData = "http://schemas.microsoft.com/office/access/2005/04/template/table-data";

		internal const string VbaReferences = "http://schemas.microsoft.com/office/access/2005/04/template/vba-references";

		internal const string Theme = "http://schemas.microsoft.com/office/2007/relationships/shared-theme";

		internal const string Image = "http://schemas.microsoft.com/office/2007/relationships/shared-image";

		internal const string ResourceName = "http://schemas.microsoft.com/office/2007/relationships/resource-name";

		internal const string Cluster = "http://schemas.microsoft.com/office/2007/relationships/image-cluster";

		internal const string Table = "http://schemas.microsoft.com/office/2007/relationships/ListInstanceDefinition";

		internal const string Query = "http://schemas.microsoft.com/office/2007/relationships/Query";

		internal const string Form = "http://schemas.microsoft.com/office/2007/relationships/Form";

		internal const string Report = "http://schemas.microsoft.com/office/2007/relationships/Report";

		internal const string Macro = "http://schemas.microsoft.com/office/2007/relationships/Macro";

		internal const string DBProps = "http://schemas.microsoft.com/office/2007/relationships/Properties";

		internal const string Link = "http://schemas.microsoft.com/office/2007/relationships/Link";

		internal const string DataMacros = "http://schemas.microsoft.com/office/2007/relationships/DataMacros";

		internal const string ObjectProperties = "http://schemas.microsoft.com/office/2007/relationships/ObjectProperties";
	}

	private static class AccessXmlElement
	{
		internal const string AccessObject = "AccessObject";

		internal const string CollatingOrder = "CollatingOrder";

		internal const string DataLocale = "DataLocale";

		internal const string Name = "Name";

		internal const string RequiredAccessVersion = "RequiredAccessVersion";

		internal const string AccessServicesVersion = "AccessServicesVersion";

		internal const string Template = "Template";

		internal const string Type = "Type";
	}

	private static class CamlAttribute
	{
		internal const string Description = "Description";

		internal const string Direction = "Direction";

		internal const string DisplayName = "DisplayName";

		internal const string EnableAttachments = "EnableAttachments";

		internal const string EnableVersioning = "EnableVersioning";

		internal const string EnforceDataValidation = "EnforceDataValidation";

		internal const string Lookup = "Lookup";

		internal const string LookupMulti = "LookupMulti";

		internal const string Message = "Message";

		internal const string Name = "Name";

		internal const string PreserveEmptyValues = "PreserveEmptyValues";

		internal const string StrictTypeCoercion = "StrictTypeCoercion";

		internal const string Title = "Title";

		internal const string Type = "Type";
	}

	private static class CamlElement
	{
		internal const string Field = "Field";

		internal const string Fields = "Fields";

		internal const string List = "List";

		internal const string Validation = "Validation";
	}

	private static class SoapElement
	{
		internal const string AddList = "AddList";

		internal const string Body = "Body";

		internal const string ListName = "listName";

		internal const string ListProperties = "listProperties";

		internal const string Method = "Method";

		internal const string NewFields = "newFields";

		internal const string TemplateId = "templateID";

		internal const string UpdateFields = "updateFields";

		internal const string UpdateList = "UpdateList";
	}

	private static class MetadataTypeString
	{
		internal const string Form = "Form";

		internal const string Macro = "Macro";

		internal const string Module = "Module";

		internal const string Query = "Query";

		internal const string Report = "Report";
	}

	private static class MSysAsoRowName
	{
		internal const string DBProps = "DBProps";

		internal const string NavigationPane = "Navigation Pane";

		internal const string VbaReferences = "VBA References";
	}

	private struct ObjectMetadata
	{
		internal string Type;

		internal string Name;
	}

	private struct PropertyFileInfo
	{
		internal AccessServerObjectType Type;

		internal string Name;

		internal bool IsServerObject;
	}

	public const int NoTemplateSizeLimit = -1;

	private static readonly Dictionary<string, AccessServerObjectType> RelationshipToTypeMap = new Dictionary<string, AccessServerObjectType>
	{
		{
			"http://schemas.microsoft.com/office/access/2005/04/template/object",
			AccessServerObjectType.Unknown
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/Query",
			AccessServerObjectType.Query
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/Form",
			AccessServerObjectType.Form
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/Report",
			AccessServerObjectType.Report
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/Macro",
			AccessServerObjectType.Macro
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/Link",
			AccessServerObjectType.Link
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/shared-image",
			AccessServerObjectType.Image
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/shared-theme",
			AccessServerObjectType.Theme
		},
		{
			"http://schemas.microsoft.com/office/2007/relationships/image-cluster",
			AccessServerObjectType.Cluster
		}
	};

	private static readonly Dictionary<string, AccessServerObjectType> MetadataTypeMap = new Dictionary<string, AccessServerObjectType>
	{
		{
			"Query",
			AccessServerObjectType.Query
		},
		{
			"Form",
			AccessServerObjectType.Form
		},
		{
			"Report",
			AccessServerObjectType.Report
		},
		{
			"Macro",
			AccessServerObjectType.Macro
		},
		{
			"Module",
			AccessServerObjectType.Module
		}
	};

	private static readonly Dictionary<string, PropertyFileInfo> PropertyFileInfoMap = new Dictionary<string, PropertyFileInfo>
	{
		{
			"http://schemas.microsoft.com/office/2007/relationships/Properties",
			new PropertyFileInfo
			{
				Type = AccessServerObjectType.DBProps,
				Name = "DBProps",
				IsServerObject = true
			}
		},
		{
			"http://schemas.microsoft.com/office/access/2005/04/template/nav-pane",
			new PropertyFileInfo
			{
				Type = AccessServerObjectType.NavigationPane,
				Name = "Navigation Pane",
				IsServerObject = false
			}
		},
		{
			"http://schemas.microsoft.com/office/access/2005/04/template/vba-references",
			new PropertyFileInfo
			{
				Type = AccessServerObjectType.VbaReferences,
				Name = "VBA References",
				IsServerObject = false
			}
		}
	};

	private readonly int MaxBytesToRead;

	private Template m_template;

	private Package m_package;

	private PackagePart m_templatePart;

	private Stream m_stream;

	private string m_filename;

	private int m_bytesRead;

	internal TemplateFileReader(Stream stream, string filename, Template template, int maxBytesToRead)
	{
		MaxBytesToRead = maxBytesToRead;
		m_stream = stream;
		m_filename = filename;
		m_template = template;
	}

	internal void Read()
	{
		try
		{
			using (m_package = Package.Open(m_stream, FileMode.Open, FileAccess.Read))
			{
				ProcessTemplatePart();
			}
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(880440170u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateFileReader.Read: File contains invalid XML: {0}", ex);
			ULSEvent.eventAccSrv14InvalidTemplateFile_ss.Send(BrandStrings.AccessServices, ex.Message);
			throw NewInvalidFileException();
		}
		catch (FileFormatException ex2)
		{
			ULS.SendTraceTag(880440171u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateFileReader.Read: File is not in valid Metro format.");
			ULSEvent.eventAccSrv14InvalidTemplateFile_ss.Send(BrandStrings.AccessServices, ex2.Message);
			throw NewInvalidFileException();
		}
		catch (IOException ex3)
		{
			ULS.SendTraceTag(1680945770u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.Read: IOException occurred: {0}", ex3);
			ULSEvent.eventAccSrv14TemplateIOException_ss.Send(BrandStrings.AccessServices, m_filename);
			throw;
		}
		finally
		{
			m_package = null;
		}
	}

	private void ProcessTemplatePart()
	{
		PackageRelationship packageRel = m_package.GetRelationshipsByType("http://schemas.microsoft.com/office/access/2005/04/template/start").Single();
		m_templatePart = m_package.GetRootPackagePart(packageRel);
		ProcessTemplateContents();
		foreach (PackageRelationship relationship in m_templatePart.GetRelationships())
		{
			PackagePart packagePart = GetPackagePart(m_templatePart, relationship);
			string relationshipType = relationship.RelationshipType;
			switch (relationshipType)
			{
			case "http://schemas.microsoft.com/office/2007/relationships/ListInstanceDefinition":
				ProcessTable(packagePart);
				break;
			case "http://schemas.microsoft.com/office/2007/relationships/Form":
			case "http://schemas.microsoft.com/office/2007/relationships/Query":
			case "http://schemas.microsoft.com/office/2007/relationships/Report":
			case "http://schemas.microsoft.com/office/2007/relationships/Macro":
				ProcessAxlObject(packagePart, RelationshipToTypeMap[relationshipType]);
				break;
			case "http://schemas.microsoft.com/office/access/2005/04/template/object":
			case "http://schemas.microsoft.com/office/2007/relationships/Link":
				ProcessClientObject(packagePart, RelationshipToTypeMap[relationshipType]);
				break;
			case "http://schemas.microsoft.com/office/2007/relationships/Properties":
			case "http://schemas.microsoft.com/office/access/2005/04/template/nav-pane":
			case "http://schemas.microsoft.com/office/access/2005/04/template/vba-references":
				ProcessPropertiesFile(packagePart, PropertyFileInfoMap[relationshipType]);
				break;
			case "http://schemas.microsoft.com/office/2007/relationships/shared-theme":
			case "http://schemas.microsoft.com/office/2007/relationships/shared-image":
			case "http://schemas.microsoft.com/office/2007/relationships/image-cluster":
				ProcessResource(packagePart, RelationshipToTypeMap[relationshipType]);
				break;
			}
		}
	}

	private void ProcessTemplateContents()
	{
		string markup = m_templatePart.ReadAsText(MaxBytesToRead, ref m_bytesRead);
		using XmlReader xmlReader = XmlUtilities.CreateXmlReader(markup, null, validate: false);
		string text = null;
		string text2 = null;
		int? num = null;
		int? num2 = null;
		xmlReader.ReadToFollowingOrFail("Template");
		xmlReader.Read();
		while (!xmlReader.EOF)
		{
			switch (xmlReader.LocalName)
			{
			case "RequiredAccessVersion":
				text = xmlReader.ReadElementContentAsString();
				break;
			case "AccessServicesVersion":
				text2 = xmlReader.ReadElementContentAsString();
				break;
			case "CollatingOrder":
				num = xmlReader.ReadElementContentAsInt();
				break;
			case "DataLocale":
				num2 = xmlReader.ReadElementContentAsInt();
				break;
			default:
				xmlReader.Skip();
				break;
			}
			if (text != null && text2 != null && num.HasValue && num2.HasValue)
			{
				break;
			}
		}
		try
		{
			if (num.HasValue)
			{
				m_template.CollationCulture = new CultureInfo(num.Value);
			}
			if (num2.HasValue)
			{
				m_template.DataCulture = new CultureInfo(num2.Value);
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1718366515u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "TemplateFileReader.ProcessTemplateContents: Bad LCID found in template: Data LCID = {0}, Collation LCID = {1}", num2.Value, num.Value);
			throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_filename);
		}
		if (text != null && int.TryParse(text, out var result) && result >= 12)
		{
			AccessServicesVersion accessServicesVersion;
			if (text2 != null)
			{
				Version version = new Version(text2);
				accessServicesVersion = new AccessServicesVersion(version.Major, version.Minor);
			}
			else
			{
				accessServicesVersion = new AccessServicesVersion(0, 0);
			}
			if (!VersioningUtilities.IsSupportedVersion(accessServicesVersion))
			{
				ULS.SendTraceTag(1701655662u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateFileReader.ProcessTemplateContents: unsupported AccessServicesVersion in template: {0}", accessServicesVersion);
				throw new TemplateInstantiationException(AccessServerMessageId.InvalidTemplateVersion);
			}
			m_template.AccessServicesVersion = accessServicesVersion;
			return;
		}
		ULS.SendTraceTag(880440172u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateFileReader.CheckRequiredAccessVersion: Invalid version: {0}", text);
		throw new TemplateInstantiationException(AccessServerMessageId.InvalidAccessVersion, m_filename);
	}

	private void ProcessAxlObject(PackagePart part, AccessServerObjectType type)
	{
		string content = part.ReadAsText(MaxBytesToRead, ref m_bytesRead);
		ObjectMetadata objectMetadata = GetObjectMetadata(part);
		m_template.AddServerObject(objectMetadata.Name, type, content);
	}

	private void ProcessClientObject(PackagePart part, AccessServerObjectType type)
	{
		string content = part.ReadAsText(MaxBytesToRead, ref m_bytesRead);
		ObjectMetadata objectMetadata = GetObjectMetadata(part);
		if (type != AccessServerObjectType.Unknown || MetadataTypeMap.TryGetValue(objectMetadata.Type, out type))
		{
			m_template.AddClientObject(objectMetadata.Name, type, content);
		}
	}

	private void ProcessPropertiesFile(PackagePart part, PropertyFileInfo info)
	{
		string text = part.ReadAsText(MaxBytesToRead, ref m_bytesRead);
		if (info.Type == AccessServerObjectType.DBProps)
		{
			try
			{
				using ApplicationReader applicationReader = new ApplicationReader(text);
				applicationReader.Read();
				if (!applicationReader.WebDesignMode)
				{
					throw new TemplateInstantiationException(AccessServerMessageId.TemplateNotWebCompatible, m_filename);
				}
			}
			catch (FormException ex)
			{
				ULS.SendTraceTag(1698000432u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "TemplateFileReader.ProcessPropertiesFile: Exception processing DBProps: {0}", ex);
				throw NewInvalidFileException();
			}
		}
		m_template.AddTextDatabaseObject(info.Name, info.Type, text, info.IsServerObject);
	}

	private void ProcessTable(PackagePart part)
	{
		Table table = new Table();
		using (Stream stream = part.GetStream())
		{
			XmlReader reader = XmlUtilities.CreateXmlReader(stream);
			ParseListCaml(reader, table);
		}
		table.ClientProperties = ReadOptionalPackagePart(part, "http://schemas.microsoft.com/office/2007/relationships/ObjectProperties", Encoding.Unicode);
		table.DataMacroAxl = ReadOptionalPackagePart(part, "http://schemas.microsoft.com/office/2007/relationships/DataMacros", Encoding.UTF8);
		ProcessSampleData(part, table);
		m_template.AddTable(table);
	}

	private void ParseListCaml(XmlReader reader, Table table)
	{
		while (reader.ReadToFollowing("Body", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			reader.Read();
			switch (reader.Name)
			{
			case "AddList":
				reader.ReadToDescendantOrFail("listName");
				table.Name = reader.ReadElementContentAsString();
				reader.ReadToFollowingOrFail("templateID");
				table.TemplateId = reader.ReadElementContentAsInt();
				break;
			case "UpdateList":
			{
				UpdateListCaml updateListCaml = new UpdateListCaml();
				reader.ReadToDescendantOrFail("listProperties");
				if (reader.IsEmptyElement)
				{
					reader.Read();
				}
				else
				{
					reader.ReadStartElement();
					ParseListPropertiesCaml(reader, updateListCaml);
					reader.ReadEndElement();
				}
				reader.ReadStartElement("newFields", "http://schemas.microsoft.com/sharepoint/soap/");
				reader.ReadStartElement("Fields", "http://schemas.microsoft.com/sharepoint/soap/");
				while (reader.IsStartElement("Method", "http://schemas.microsoft.com/sharepoint/soap/"))
				{
					reader.Read();
					if (!reader.IsStartElement("Field", "http://schemas.microsoft.com/sharepoint/soap/"))
					{
						ULS.SendTraceTag(1647801713u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.ParseListCaml: Expected Field element inside Method element.  Table: '{0}'", table.Name);
						throw NewInvalidFileException();
					}
					string text = reader["Type"];
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(1647801714u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.ParseListCaml: Field element for table '{0}' is missing Type attribute: {1}", table.Name, reader.ReadOuterXml());
						throw NewInvalidFileException();
					}
					string caml = reader.ReadOuterXml();
					bool isLookup = text.Equals("Lookup", StringComparison.Ordinal) || text.Equals("LookupMulti", StringComparison.Ordinal);
					updateListCaml.AddNewField(caml, isLookup);
					reader.ReadEndElement();
				}
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadStartElement("updateFields", "http://schemas.microsoft.com/sharepoint/soap/");
				reader.ReadStartElement("Fields", "http://schemas.microsoft.com/sharepoint/soap/");
				while (reader.IsStartElement("Method", "http://schemas.microsoft.com/sharepoint/soap/"))
				{
					reader.Read();
					if (!reader.IsStartElement("Field", "http://schemas.microsoft.com/sharepoint/soap/"))
					{
						ULS.SendTraceTag(1634235190u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.ParseListCaml: Expected Field element inside Method element. Table: '{0}'", table.Name);
						throw NewInvalidFileException();
					}
					string text2 = reader["DisplayName"];
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(1634235191u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.ParseListCaml: Field element for table '{0}' is missing DisplayName attribute: {1}", table.Name, reader.ReadOuterXml());
						throw NewInvalidFileException();
					}
					string internalName = reader["Name"];
					string text3 = reader["Type"];
					if (string.IsNullOrEmpty(text3))
					{
						ULS.SendTraceTag(1647801715u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.ParseListCaml: Field element for table '{0}' is missing Type attribute: {1}", table.Name, reader.ReadOuterXml());
						throw NewInvalidFileException();
					}
					string schemaXml = reader.ReadOuterXml();
					FieldUpdate update = new FieldUpdate(text2, internalName, schemaXml);
					updateListCaml.AddFieldUpdate(update, text3.Equals("Lookup", StringComparison.Ordinal));
					reader.ReadEndElement();
				}
				reader.ReadEndElement();
				reader.ReadEndElement();
				table.AddUpdateListCommand(updateListCaml);
				break;
			}
			default:
				ULS.SendTraceTag(929131109u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.ParseListCaml: Unexpected element for table '{0}': '{1}'", table.Name, reader.Name);
				throw NewInvalidFileException();
			}
		}
	}

	private static void ParseListPropertiesCaml(XmlReader reader, UpdateListCaml listCaml)
	{
		if (reader.NodeType == XmlNodeType.EndElement)
		{
			return;
		}
		while (reader.MoveToNextAttribute())
		{
			string value = reader.Value;
			switch (reader.Name)
			{
			case "Title":
				listCaml.Title = value;
				break;
			case "Description":
				listCaml.Description = value;
				break;
			case "Direction":
				listCaml.Direction = value;
				break;
			case "EnableAttachments":
				listCaml.EnableAttachments = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				break;
			case "EnableVersioning":
				listCaml.EnableVersioning = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				break;
			case "PreserveEmptyValues":
				listCaml.PreserveEmptyValues = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				break;
			case "StrictTypeCoercion":
				listCaml.StrictTypeCoercion = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				break;
			case "EnforceDataValidation":
				listCaml.EnforceDataValidation = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				break;
			default:
				ULS.SendTraceTag(1634235192u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "TemplateFileReader.ParseListPropertiesCaml: Unexpected list property in CAML: '{0}'", reader.Name);
				break;
			}
		}
		reader.Read();
		if (reader.IsStartElement("Validation", "http://schemas.microsoft.com/sharepoint/soap/"))
		{
			listCaml.ValidationMessage = reader["Message"];
			listCaml.ValidationFormula = reader.ReadElementContentAsString();
		}
		if (reader.LocalName == "List" && reader.NodeType == XmlNodeType.EndElement)
		{
			reader.ReadEndElement();
		}
	}

	private void ProcessSampleData(PackagePart tablePart, Table table)
	{
		PackagePart uniquePackagePart = GetUniquePackagePart(tablePart, "http://schemas.microsoft.com/office/access/2005/04/template/table-data", mustExist: false);
		if (uniquePackagePart != null)
		{
			DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			using (Stream stream = uniquePackagePart.GetStream())
			{
				dataSet.ReadXml(stream, XmlReadMode.ReadSchema);
			}
			DataTable sampleData = dataSet.Tables[table.Name];
			table.SampleData = sampleData;
		}
	}

	private void ProcessResource(PackagePart part, AccessServerObjectType type)
	{
		string resourceName = GetResourceName(part);
		string fileName = Path.GetFileName(part.Uri.ToString());
		byte[] content = part.ReadAsBinary(MaxBytesToRead, ref m_bytesRead);
		BinaryDatabaseObject resource = new BinaryDatabaseObject(resourceName, fileName, type, content);
		m_template.AddBinaryObject(resource);
	}

	private PackagePart GetPackagePart(PackagePart source, PackageRelationship rel)
	{
		Uri uri = PackUriHelper.ResolvePartUri(source.Uri, rel.TargetUri);
		if (!m_package.PartExists(uri))
		{
			ULS.SendTraceTag(926445162u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateFileReader.GetPackagePart: Package part not found at URI: {0}", uri);
			throw NewInvalidFileException();
		}
		return m_package.GetPart(uri);
	}

	private PackagePart GetUniquePackagePart(PackagePart sourcePart, string relationshipType, bool mustExist)
	{
		PackageRelationshipCollection relationshipsByType = sourcePart.GetRelationshipsByType(relationshipType);
		PackageRelationship packageRelationship;
		try
		{
			if (mustExist)
			{
				packageRelationship = relationshipsByType.Single();
			}
			else
			{
				packageRelationship = relationshipsByType.SingleOrDefault();
				if (packageRelationship == null)
				{
					return null;
				}
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(930314346u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "TemplateFileReader.GetUniquePackagePart: Exception retrieving part: URI: {0}. Relationship: {1}. Required: {2}. Exception: {3}", sourcePart.Uri, relationshipType, mustExist, ex);
			throw NewInvalidFileException();
		}
		return GetPackagePart(sourcePart, packageRelationship);
	}

	private string ReadOptionalPackagePart(PackagePart sourcePart, string relationshipType, Encoding encoding)
	{
		return GetUniquePackagePart(sourcePart, relationshipType, mustExist: false)?.ReadAsText(encoding, MaxBytesToRead, ref m_bytesRead);
	}

	private ObjectMetadata GetObjectMetadata(PackagePart objectPart)
	{
		PackagePart uniquePackagePart = GetUniquePackagePart(objectPart, "http://schemas.microsoft.com/office/access/2005/04/template/object-metadata", mustExist: true);
		using Stream stream = uniquePackagePart.GetStream();
		string text = null;
		string text2 = null;
		XmlReader xmlReader = XmlUtilities.CreateXmlReader(stream);
		xmlReader.ReadToFollowingOrFail("AccessObject");
		xmlReader.Read();
		while (!xmlReader.EOF)
		{
			switch (xmlReader.LocalName)
			{
			case "Type":
				text = xmlReader.ReadElementContentAsString();
				break;
			case "Name":
				text2 = xmlReader.ReadElementContentAsString();
				break;
			case "AccessObject":
				xmlReader.ReadEndElement();
				break;
			default:
				xmlReader.Skip();
				break;
			}
		}
		if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(964309045u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateFileReader.GetObjectMetadata: Missing name or type for object at '{0}'. Name = '{1}', Type = '{2}'", objectPart.Uri, text2, text);
			throw NewInvalidFileException();
		}
		return new ObjectMetadata
		{
			Type = text,
			Name = text2
		};
	}

	private string GetResourceName(PackagePart resourcePart)
	{
		PackagePart uniquePackagePart = GetUniquePackagePart(resourcePart, "http://schemas.microsoft.com/office/2007/relationships/resource-name", mustExist: true);
		string text = uniquePackagePart.ReadAsText(Encoding.Unicode, MaxBytesToRead, ref m_bytesRead);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1681027949u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateFileReader.GetResourceName: Missing name for resource at '{0}'.", resourcePart.Uri);
			throw NewInvalidFileException();
		}
		return text;
	}

	private TemplateInstantiationException NewInvalidFileException()
	{
		return new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_filename);
	}
}
