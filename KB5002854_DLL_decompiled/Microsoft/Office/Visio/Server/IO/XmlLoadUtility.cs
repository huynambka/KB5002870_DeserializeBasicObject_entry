using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Xml;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal static class XmlLoadUtility
{
	private const string FileParsePositionStringFormat = "in line {0}, position {1} of metro part \"{2}\" of file \"{3}\"";

	private const int DelStatusDeleted = 1;

	private const string AttributeErrorFormat = "\"{0}\" element's {1} attribute is missed or has invalid value";

	private const string ImageRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";

	public const long InvalidID = -1L;

	public const int InvalidIndex = -1;

	public const int UnimplementedIndex = -2;

	public const string TitleElementName = "dc:title";

	public const string SubjectElementName = "dc:subject";

	public const string CreatorElementName = "dc:creator";

	public const string KeywordsElementName = "cp:keywords";

	public const string DescriptionElementName = "dc:description";

	public const string LastPrintedElementName = "cp:lastPrinted";

	public const string TimeCreatedElementName = "dcterms:created";

	public const string TimeSavedElementName = "dcterms:modified";

	public const string LanguageElementName = "dc:language";

	public const string CategoryElementName = "cp:category";

	public const string ManagerElementName = "Manager";

	public const string CompanyElementName = "Company";

	public const string HyperlinkBaseElementName = "HyperlinkBase";

	public const string AppVersionElementName = "AppVersion";

	public const string PropertyElementNmae = "property";

	public const string PropertyNameAttribute = "name";

	public const string CustomPropertyAttributeIsMetric = "IsMetric";

	public const string CustomPropertyAttributeBuildNumberEdited = "BuildNumberEdited";

	public const string IsMetricValueElementName = "vt:bool";

	public const string BuildNumberEditedValueName = "vt:i4";

	public const string XmlAttributeColorValue = "RGB";

	public const string XmlAttributeFaceNamePanose = "Panose";

	public const string XmlAttributeFaceNamePanos_old = "Panos";

	public const string XmlAttributeFaceNameUnicodeRanges = "UnicodeRanges";

	public const string XmlAttributeFaceNameCharSets = "CharSets";

	public const string XmlAttributeFaceNameFlags = "Flags";

	public const string XmlAttributeLineStyle = "LineStyle";

	public const string XmlAttributeFillStyle = "FillStyle";

	public const string XmlAttributeTextStyle = "TextStyle";

	public const string XmlAttributeShapeMasterShapeID = "MasterShape";

	public const string XmlAttributeShapeMasterID = "Master";

	public const string XmlAttributeShapeType = "Type";

	public const string XmlAttributePageBackPage = "BackPage";

	public const string XmlAttributePageBackground = "Background";

	public const string XmlAttributePageReviewerID = "ReviewerID";

	public const string XmlAttributeMasterPatternFlags = "PatternFlags";

	public const string XmlAttributeForeignType = "ForeignType";

	public const string XmlAttributeCompressionType = "CompressionType";

	public const string XmlAttributeCompressionLevel = "CompressionLevel";

	public const string XmlAttributeMetafileMappingMode = "MappingMode";

	public const string XmlAttributeMetafileExtentX = "ExtentX";

	public const string XmlAttributeMetafileExtentY = "ExtentY";

	public const string XmlAttributeCellValue = "V";

	public const string XmlAttributeCellUnit = "U";

	public const string XmlAttributeCellFormula = "F";

	public const string XmlAttributeCellErr = "E";

	public const string XmlAttributeDataConnectionFileName = "FileName";

	public const string XmlAttributeDataConnectionString = "ConnectionString";

	public const string XmlAttributeDataCommand = "Command";

	public const string XmlAttributeAlwaysUseConnectionFile = "AlwaysUseConnectionFile";

	public const string XmlAttributeDataRecordsetConnectionID = "ConnectionID";

	public const string XmlAttributeDataRecordsetTimeRefreshed = "TimeRefreshed";

	public const string XmlAttributeDataRecordsetOptions = "Options";

	public const string XmlAttributeDataRecordsetRowOrder = "RowOrder";

	public const string XmlAttributeDataRecordsetRefreshOverwriteAll = "RefreshOverwriteAll";

	public const string XmlAttributeDataColumnNameID = "ColumnNameID";

	public const string XmlAttributeDataColumnLabel = "Label";

	public const string XmlAttributeDataColumnLangID = "LangID";

	public const string XmlAttributeDataColumnCurrency = "Currency";

	public const string XmlAttributeDataColumnOrigLabel = "OrigLabel";

	public const string XmlAttributeDataColumnCalendar = "Calendar";

	public const string XmlAttributeDataColumnDegree = "Degree";

	public const string XmlAttributeDataColumnUnitType = "UnitType";

	public const string XmlAttributeDataColumnMapped = "Mapped";

	public const string XmlAttributeDataColumnHyperlink = "Hyperlink";

	public const string XmlAttributeDataColumnType = "DataType";

	public const string XmlAttributeDataRowID = "RowID";

	public const string XmlAttributeDataRowKeyValue = "Value";

	public const string XmlAttributeFromSheet = "FromSheet";

	public const string XmlAttributeToSheet = "ToSheet";

	internal const string XmlAttributeRequires = "Requires";

	public const string XmlAttributeInitials = "Initials";

	public const string XmlAttributeSIPAddress = "SIP";

	public const string XmlAttributeSMTPAddress = "SMTP";

	public const string XmlAttributeResolutionID = "ResolutionID";

	public const string XmlAttributeAuthorID = "AuthorID";

	public const string XmlAttributeDate = "Date";

	public const string XmlAttributeEditDate = "EditDate";

	public const string XmlAttributeDone = "Done";

	public const string XmlAttributeCommentID = "CommentID";

	public const string XmlAttributeIndex = "IX";

	public const string XmlAttributeDeletedLocally = "Del";

	public const string XmlAttributeID = "ID";

	public const string XmlAttributeName = "Name";

	public const string XmlAttributeUniversalName = "NameU";

	public const string XmlAttributeMetroRelationshipID = "r:id";

	public const string XmlAttributeGUID = "UniqueID";

	public const string XmlAttributePageID = "PageID";

	public const string XmlAttributeShapeID = "ShapeID";

	internal const string XmlAttributeShortName = "N";

	internal const string XmlAttributeT = "T";

	public static readonly string InvalidParentErrorFormat = "XML element \"{0}\" has invalid parent element \"{1}\"";

	public static readonly string FileParsingErrorFormat = "Failed to parse the XML stream {0} with exception \"{1}\"";

	public static readonly string MetroPartNotFoundErrorFormat = "Failed to find the metro part \"{0}\" of file \"{1}\" with exception \"{2}\"";

	public static void LoadDocumentProperties(Document document, Package package, string contentType, string relationshipType, string rootElementName, DocumentPropPartType partType)
	{
		Logger.Current.LogMessageTag(1435870u, LogCategory.FileHandler, LogTraceLevel.Verbose, "Load '{0}.xml' part of file '{1}'", partType, document.Info.Url);
		XmlTextReader xmlTextReader = null;
		Stream stream = null;
		Uri uri = null;
		try
		{
			uri = GetUniqueMetroPartUriFromRelationshipType(package, relationshipType);
			PackagePart part = package.GetPart(uri);
			ValidateMetroPartContentType(document, part, contentType, isDocumentPart: false);
			stream = part.GetStream();
			xmlTextReader = new XmlTextReader(stream);
			stream = null;
			xmlTextReader.XmlResolver = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (!xmlTextReader.ReadToFollowing(rootElementName))
			{
				return;
			}
			while (!xmlTextReader.EOF)
			{
				xmlTextReader.Read();
				if (xmlTextReader.NodeType != XmlNodeType.Element)
				{
					continue;
				}
				string name = xmlTextReader.Name;
				if (partType != DocumentPropPartType.Custom)
				{
					xmlTextReader.Read();
					if (xmlTextReader.NodeType == XmlNodeType.Text)
					{
						SetDocumentProperties(document, xmlTextReader, partType, name, xmlTextReader.Value);
					}
				}
				else
				{
					SetDocumentProperties(document, xmlTextReader, partType, name, null);
				}
			}
		}
		catch (Exception ex)
		{
			string text = null;
			string text2 = partType.ToString() + ".xml";
			text = ((xmlTextReader == null) ? string.Format(CultureInfo.InvariantCulture, MetroPartNotFoundErrorFormat, new object[3]
			{
				text2,
				document.Info.Url,
				ex.Message
			}) : string.Format(CultureInfo.InvariantCulture, FileParsingErrorFormat, new object[2]
			{
				BuildFileParsePositionString(xmlTextReader, text2, document.Info.Url),
				ex.Message
			}));
			OnMetroPartLoadError(ex, text, optionalPart: true);
		}
		finally
		{
			xmlTextReader?.Close();
			stream?.Close();
		}
	}

	public static Uri GetUniqueMetroPartUriFromRelationshipType(object parent, string relationshipType)
	{
		PrepareRelationshipForMetroPart(parent, relationshipType, out var relationships, out var sourcePartUri);
		using (IEnumerator<PackageRelationship> enumerator = relationships.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				PackageRelationship current = enumerator.Current;
				return PackUriHelper.ResolvePartUri(sourcePartUri, current.TargetUri);
			}
		}
		return null;
	}

	public static List<Uri> GetMetroPartUrisFromRelationshipType(object parent, string relationshipType)
	{
		List<Uri> list = new List<Uri>();
		PrepareRelationshipForMetroPart(parent, relationshipType, out var relationships, out var sourcePartUri);
		foreach (PackageRelationship item in relationships)
		{
			list.Add(PackUriHelper.ResolvePartUri(sourcePartUri, item.TargetUri));
		}
		return list;
	}

	private static void PrepareRelationshipForMetroPart(object parent, string relationshipType, out PackageRelationshipCollection relationships, out Uri sourcePartUri)
	{
		PackagePart packagePart = parent as PackagePart;
		relationships = ((packagePart == null) ? ((Package)parent).GetRelationshipsByType(relationshipType) : packagePart.GetRelationshipsByType(relationshipType));
		sourcePartUri = ((packagePart == null) ? new Uri("/", UriKind.Relative) : packagePart.Uri);
	}

	public static void ValidateMetroPartContentType(Document document, PackagePart part, string contentType, bool isDocumentPart)
	{
		if (!part.ContentType.Equals(contentType, StringComparison.Ordinal))
		{
			if (isDocumentPart)
			{
				throw new InvalidOperationException("Document metro part's content type is wrong");
			}
			string output = string.Format(CultureInfo.InvariantCulture, "Metro part \"{0}\" of file \"{1}\" has incorrect content type \"{2}\"", new object[3]
			{
				part.Uri,
				document.Info.Url,
				part.ContentType
			});
			Logger.Current.LogMessageTag(1435871u, LogCategory.FileHandler, LogTraceLevel.Medium, output);
		}
	}

	public static void OnMetroPartLoadError(Exception exception, string message, bool optionalPart)
	{
		if (optionalPart)
		{
			Logger.Current.LogMessageTag(1435872u, LogCategory.FileHandler, LogTraceLevel.Medium, message);
			return;
		}
		Logger.Current.LogMessageTag(1435873u, LogCategory.FileHandler, LogTraceLevel.High, message);
		throw new VsdxFileParseException(message, exception);
	}

	public static Author LoadAuthorEntryAttributes(XmlReaderController readerController)
	{
		long outValue = -1L;
		if (!readerController.GetAttributeAsLong("ID", ref outValue) || outValue < 0)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "AuthorEntry has invalid ID attribute in line {0} of this XML stream", new object[1] { readerController.CurrentXmlLineNumber });
			throw new InvalidOperationException(message);
		}
		Author author = Author.Create();
		author.FriendlyName = readerController.GetAttribute("Name");
		author.Initials = readerController.GetAttribute("Initials");
		author.SIPAddress = readerController.GetAttribute("SIP");
		author.SMTPAddress = readerController.GetAttribute("SMTP");
		author.ResolutionID = readerController.GetAttribute("ResolutionID");
		author.AuthorID = outValue;
		return author;
	}

	public static Comment LoadCommentEntryAttributes(XmlReaderController readerController)
	{
		string text = string.Empty;
		Comment comment = Comment.Create();
		long outValue = -1L;
		if (!readerController.GetAttributeAsLong("AuthorID", ref outValue) || Comment.InvalidAuthorID(outValue))
		{
			text = "AuthorID";
		}
		else
		{
			comment.AuthorID = outValue;
		}
		if (string.IsNullOrEmpty(text))
		{
			long outValue2 = -1L;
			if (!readerController.GetAttributeAsLong("PageID", ref outValue2) || Comment.InvalidPageID(outValue2))
			{
				text = "PageID";
			}
			else
			{
				comment.PageID = outValue2;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			long outValue3 = Comment.DefaultID;
			if (readerController.GetAttributeAsLong("ShapeID", ref outValue3) && Comment.InvalidShapeID(outValue3))
			{
				text = "ShapeID";
			}
			else
			{
				comment.ShapeID = outValue3;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			comment.CreationDate = ParseDateTime(readerController.GetAttribute("Date"));
			comment.ModifiedDate = ParseDateTime(readerController.GetAttribute("EditDate"));
			if (comment.ModifiedDate == DateTime.MinValue)
			{
				comment.ModifiedDate = comment.CreationDate;
			}
			bool outValue4 = false;
			if (readerController.GetAttributeAsBool("Done", ref outValue4))
			{
				comment.Completed = outValue4;
			}
			long outValue5 = -1L;
			if (!readerController.GetAttributeAsLong("CommentID", ref outValue5) || outValue5 < 0)
			{
				text = "CommentID";
			}
			else
			{
				comment.CommentID = outValue5;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "CommentEntry has invalid {0} attribute in line {1} of this XML stream", new object[2] { text, readerController.CurrentXmlLineNumber });
			throw new InvalidOperationException(message);
		}
		return comment;
	}

	public static void LoadColorEntryAttributes(object theParent, XmlReaderController readerController)
	{
		bool flag = false;
		int outValue = 0;
		if (readerController.GetAttributeAsInt("IX", ref outValue))
		{
			string attribute = readerController.GetAttribute("RGB");
			if (attribute != null)
			{
				ColorTable colorTable = (ColorTable)theParent;
				if (Color.TryParse(attribute, out var color))
				{
					colorTable.SetColor(outValue, color);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			OnAttributeLoadError("ColorEntry", "IX or RGB");
		}
	}

	public static void LoadFaceNameAttributes(object theParent, XmlReaderController readerController)
	{
		bool flag = false;
		FontTable fontTable = (FontTable)theParent;
		string attribute = readerController.GetAttribute("NameU");
		if (attribute != null)
		{
			Font font = new Font(attribute);
			font.UnicodeRanges = Font.ParseUnicodeRanges(readerController.GetAttribute("UnicodeRanges"));
			font.CharSets = Font.ParseCharSets(readerController.GetAttribute("CharSets"));
			string attribute2 = readerController.GetAttribute("Panose");
			if (attribute2 == null)
			{
				attribute2 = readerController.GetAttribute("Panos");
			}
			font.Panose = Font.ParsePanose(attribute2);
			string attribute3 = readerController.GetAttribute("Flags");
			if (attribute3 != null)
			{
				font.Flags = uint.Parse(attribute3, CultureInfo.InvariantCulture);
			}
			fontTable.Add(font);
			flag = true;
		}
		if (!flag)
		{
			OnAttributeLoadError("FaceName", "NameU");
		}
	}

	public static Style LoadStyleSheetAttributes(object parent, XmlReaderController readerController)
	{
		Style style = null;
		bool flag = false;
		long outValue = 0L;
		if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue >= 0)
		{
			Document document = (Document)parent;
			style = document.AddStyle(outValue);
			style.DisplayName = readerController.GetAttribute("Name");
			string attribute = readerController.GetAttribute("NameU");
			SetVObjectName(style, attribute, document.Styles.NameTable, out var duplicatedName);
			if (duplicatedName)
			{
				Logger.Current.LogMessageTag(1644501u, LogCategory.FileHandler, LogTraceLevel.Medium, "Style {0} in document '{1}' doesn't have unique NameU", outValue, document.Info.Url);
			}
			LinkedStyleIDs item = default(LinkedStyleIDs);
			item.Style = style;
			item.LineStyle = GetSheetStyleIDBy("LineStyle", readerController);
			if (item.LineStyle == -1)
			{
				item.LineStyle = 0L;
			}
			item.FillStyle = GetSheetStyleIDBy("FillStyle", readerController);
			if (item.FillStyle == -1)
			{
				item.FillStyle = 0L;
			}
			item.TextStyle = GetSheetStyleIDBy("TextStyle", readerController);
			if (item.TextStyle == -1)
			{
				item.TextStyle = 0L;
			}
			readerController.VsdxPart.LinkedStyleIDsList.Add(item);
			flag = true;
		}
		if (!flag)
		{
			OnAttributeLoadError("StyleSheet", "ID");
		}
		return style;
	}

	public static void LoadDocumentSheetAttribute(XmlReaderController readerController)
	{
		Document document = (Document)readerController.Root;
		string attribute = readerController.GetAttribute("NameU");
		if (attribute != null)
		{
			document.Name = attribute;
		}
		document.DisplayName = readerController.GetAttribute("Name");
		document.LineStyle = GetSheetStyleBy("LineStyle", document, readerController, IgnoreBadStyleReference: true);
		document.FillStyle = GetSheetStyleBy("FillStyle", document, readerController, IgnoreBadStyleReference: true);
		document.TextStyle = GetSheetStyleBy("TextStyle", document, readerController, IgnoreBadStyleReference: true);
		Guid outValue = Guid.Empty;
		if (readerController.GetAttributeAsGuid("UniqueID", ref outValue))
		{
			document.Guid = outValue;
		}
	}

	public static void LoadPublishedPageAttributes(XmlReaderController readerController)
	{
		long outValue = -1L;
		if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue >= 0)
		{
			readerController.VsdxPart.AddPublishedPage(outValue);
		}
		else
		{
			OnAttributeLoadError("PublishedPage", "ID");
		}
	}

	public static void LoadRefreshableDataAttributes(XmlReaderController readerController)
	{
		long outValue = -1L;
		if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue >= 0)
		{
			readerController.VsdxPart.AddRefreshableData(outValue);
		}
		else
		{
			OnAttributeLoadError("RefreshableData", "ID");
		}
	}

	public static Master LoadMasterStubAttributes(XmlReaderController readerController)
	{
		Master master = null;
		bool flag = false;
		long outValue = 0L;
		if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue >= 0)
		{
			Document document = (Document)readerController.Root;
			master = document.AddMaster(outValue);
			master.DisplayName = readerController.GetAttribute("Name");
			string attribute = readerController.GetAttribute("NameU");
			if (attribute != null)
			{
				master.Name = attribute;
			}
			int outValue2 = 0;
			if (readerController.GetAttributeAsInt("PatternFlags", ref outValue2) && outValue2 >= 0)
			{
				master.CustomPatternFlags = outValue2;
			}
			Guid outValue3 = Guid.Empty;
			if (readerController.GetAttributeAsGuid("UniqueID", ref outValue3))
			{
				master.Guid = outValue3;
			}
			flag = true;
		}
		if (!flag)
		{
			OnAttributeLoadError("Master", "ID");
		}
		return master;
	}

	public static Page LoadPageStubAttributes(XmlReaderController readerController)
	{
		Page page = null;
		bool flag = false;
		long outValue = 0L;
		if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue >= 0)
		{
			Document document = (Document)readerController.Root;
			page = document.AddPage(outValue);
			string attribute = readerController.GetAttribute("NameU");
			page.DisplayName = readerController.GetAttribute("Name");
			SetVObjectName(page, attribute, document.Pages.NameTable, out var duplicatedName);
			if (duplicatedName)
			{
				Logger.Current.LogMessageTag(1644502u, LogCategory.FileHandler, LogTraceLevel.Medium, "Page {0} in document '{1}' doesn't have unique NameU", outValue, document.Info.Url);
			}
			string attribute2 = readerController.GetAttribute("BackPage");
			if (attribute2 != null)
			{
				long outValue2 = -1L;
				try
				{
					readerController.GetAttributeAsLong("BackPage", ref outValue2);
				}
				catch (FormatException)
				{
				}
				if (outValue2 != -1)
				{
					readerController.VsdxPart.BackgroundPageList.Add(new Tuple<Page, long>(page, outValue2));
				}
			}
			bool outValue3 = false;
			if (readerController.GetAttributeAsBool("Background", ref outValue3))
			{
				page.IsBackground = outValue3;
			}
			if (page.IsBackground)
			{
				page.IsPublished = true;
			}
			else
			{
				page.IsPublished = readerController.VsdxPart.IsForegoundPagePublished(page);
				if (!page.IsPublished)
				{
					return null;
				}
			}
			if (!string.IsNullOrEmpty(readerController.GetAttribute("ReviewerID")))
			{
				readerController.Document.Info.AddUnsupportFeature(UnsupportedFeatures.ReviewerPage);
				return null;
			}
			flag = true;
		}
		if (!flag)
		{
			OnAttributeLoadError("Page", "ID");
		}
		return page;
	}

	public static void LoadMetroRelationshipAttributes(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		bool flag = false;
		string attribute = readerController.GetAttribute("r:id");
		if (attribute != null)
		{
			switch (XmlNameMap.GetXmlNameID(parentXmlElementName))
			{
			case XmlNameID.Master:
			case XmlNameID.Page:
			{
				Uri contentMetroPartUriBy = readerController.VsdxPart.GetContentMetroPartUriBy(attribute);
				if (contentMetroPartUriBy != null)
				{
					readerController.VsdxPart.AddMasterOrPageToMetroPartUriPair((VObject)theObject, contentMetroPartUriBy);
					((PageBase)theObject).ETag = attribute;
					flag = true;
				}
				break;
			}
			case XmlNameID.ForeignData:
			{
				ForeignData foreignData = (ForeignData)theObject;
				PackagePart packagePart = null;
				switch (foreignData.Type)
				{
				case ForeignDataType.MetaFile:
				case ForeignDataType.Bitmap:
				case ForeignDataType.EnhancedMetaFile:
					packagePart = readerController.VsdxPart.GetRelatedPart(attribute);
					if (packagePart == null)
					{
						LogIgnorableRelatedPartResolveError(readerController, "image", attribute);
					}
					break;
				case ForeignDataType.Object:
				{
					PackagePart relatedPart = readerController.VsdxPart.GetRelatedPart(attribute);
					if (relatedPart != null)
					{
						packagePart = GetRelatedPart(relatedPart, null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image");
						if (packagePart != null)
						{
							if (packagePart.Uri.OriginalString.EndsWith(".emf", StringComparison.OrdinalIgnoreCase))
							{
								foreignData.Type = ForeignDataType.EnhancedMetaFile;
							}
							else
							{
								foreignData.Type = ForeignDataType.Bitmap;
							}
						}
					}
					else
					{
						LogIgnorableRelatedPartResolveError(readerController, "OLE", attribute);
					}
					break;
				}
				}
				if (packagePart != null)
				{
					Stream stream = packagePart.GetStream();
					foreignData.DataStream = new byte[stream.Length];
					int num = stream.Read(foreignData.DataStream, 0, foreignData.DataStream.Length);
					if (num != stream.Length)
					{
						throw new InvalidOperationException("Cannot copy the image stream");
					}
				}
				flag = true;
				break;
			}
			default:
				return;
			}
		}
		if (!flag)
		{
			OnAttributeLoadError("Rel", "r:id");
		}
	}

	public static PackagePart GetRelatedPart(PackagePart sourePart, string relationshipID, string relationshipType)
	{
		try
		{
			PackageRelationshipCollection packageRelationshipCollection = ((relationshipID == null) ? sourePart.GetRelationshipsByType(relationshipType) : sourePart.GetRelationships());
			foreach (PackageRelationship item in packageRelationshipCollection)
			{
				if (relationshipID == null || item.Id.Equals(relationshipID))
				{
					Uri partUri = PackUriHelper.ResolvePartUri(sourePart.Uri, item.TargetUri);
					if (sourePart.Package.PartExists(partUri))
					{
						return sourePart.Package.GetPart(partUri);
					}
					break;
				}
			}
			return null;
		}
		catch (ArgumentException ex)
		{
			Logger.Current.LogMessageTag(1435874u, LogCategory.FileHandler, LogTraceLevel.Verbose, "Cannot find the metro part by ID {0} with exception: {1}", relationshipID, ex.Message);
			return null;
		}
	}

	public static bool IsShapeMarkedAsDeleted(XmlReaderController readerController)
	{
		int outValue = 0;
		if (readerController.GetAttributeAsInt("Del", ref outValue))
		{
			return outValue == 1;
		}
		return false;
	}

	public static Shape LoadShapeAttributes(object theObject, Document document, XmlReaderController readerController)
	{
		bool flag = false;
		Shape newShape = null;
		Master master = theObject as Master;
		Page page = theObject as Page;
		Shape shape = theObject as Shape;
		if (master != null || page != null || shape != null)
		{
			long outValue = 0L;
			if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue >= 0)
			{
				if (master != null)
				{
					if (!master.TryAddShape(outValue, out newShape))
					{
						return null;
					}
				}
				else
				{
					VObject prototype = null;
					long outValue2 = 0L;
					long outValue3 = 0L;
					if (readerController.GetAttributeAsLong("Master", ref outValue2) && outValue2 >= 0)
					{
						if (!document.Masters.IdTable.TryGetItem(outValue2, out var item))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot find shape {0}'s master with ID {1}", new object[2] { outValue, outValue2 }));
						}
						if (item.Shapes.Count == 0)
						{
							readerController.VsdxPart.LoadMasterContentOnDemand(item);
							item.Sheet.EnsureRoot();
						}
						prototype = item;
					}
					else if (readerController.GetAttributeAsLong("MasterShape", ref outValue3) && outValue3 >= 0 && shape != null && shape.Prototype != null)
					{
						Master masterBy = Helper.GetMasterBy(shape.Prototype);
						if (masterBy != null)
						{
							if (!masterBy.Shapes.IdTable.TryGetItem(outValue3, out var item2))
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot find subshape {0}'s master shape with shape ID {1}", new object[2] { outValue, outValue3 }));
							}
							prototype = item2;
						}
					}
					if (page != null)
					{
						if (!page.TryAddShape(outValue, prototype, out newShape))
						{
							return null;
						}
					}
					else if (shape != null && !shape.TryAddShape(outValue, prototype, out newShape))
					{
						return null;
					}
				}
				if (newShape != null)
				{
					string attribute = readerController.GetAttribute("NameU");
					newShape.DisplayName = readerController.GetAttribute("Name");
					SetVObjectName(newShape, attribute, newShape.NameContext.LookupTable, out var duplicatedName);
					if (duplicatedName)
					{
						Logger.Current.LogMessageTag(1644503u, LogCategory.FileHandler, LogTraceLevel.Medium, "Shape {0} in document '{1}' doesn't have unique NameU", outValue, document.Info.Url);
					}
					newShape.ShapeType = GetShapeType(readerController);
					newShape.LineStyle = GetSheetStyleBy("LineStyle", document, readerController);
					newShape.FillStyle = GetSheetStyleBy("FillStyle", document, readerController);
					newShape.TextStyle = GetSheetStyleBy("TextStyle", document, readerController);
					Guid outValue4 = Guid.Empty;
					if (readerController.GetAttributeAsGuid("UniqueID", ref outValue4))
					{
						newShape.Guid = outValue4;
					}
					flag = true;
				}
			}
		}
		if (!flag)
		{
			OnAttributeLoadError("Shape", "ID");
		}
		return newShape;
	}

	public static void LoadPageSheetAttributes(PageBase pageBase, XmlReaderController readerController)
	{
		Document document = (Document)readerController.Root;
		if (pageBase != null)
		{
			pageBase.LineStyle = GetSheetStyleBy("LineStyle", document, readerController);
			pageBase.FillStyle = GetSheetStyleBy("FillStyle", document, readerController);
			pageBase.TextStyle = GetSheetStyleBy("TextStyle", document, readerController);
			return;
		}
		string message = string.Format(CultureInfo.InvariantCulture, "The \"PageSheet\" element's parent XML element is wrong");
		throw new InvalidOperationException(message);
	}

	public static void LoadTextCPAttributes(object theObject, XmlReaderController readerController)
	{
		int outValue = -1;
		if (readerController.GetAttributeAsInt("IX", ref outValue) && outValue >= 0)
		{
			RichTextStream richTextStream = (RichTextStream)theObject;
			CharacterFormatToken token = new CharacterFormatToken(outValue);
			richTextStream.Append(token);
		}
		else
		{
			OnAttributeLoadError("CP", "IX");
		}
	}

	public static void LoadTextPPAttributes(object theObject, XmlReaderController readerController)
	{
		int outValue = -1;
		if (readerController.GetAttributeAsInt("IX", ref outValue) && outValue >= 0)
		{
			RichTextStream richTextStream = (RichTextStream)theObject;
			ParagraphFormatToken token = new ParagraphFormatToken(outValue);
			richTextStream.Append(token);
		}
		else
		{
			OnAttributeLoadError("PP", "IX");
		}
	}

	public static void LoadTextTPAttributes(object theObject, XmlReaderController readerController)
	{
		int outValue = -1;
		if (readerController.GetAttributeAsInt("IX", ref outValue) && outValue >= 0)
		{
			RichTextStream richTextStream = (RichTextStream)theObject;
			TabFormatToken token = new TabFormatToken(outValue);
			richTextStream.Append(token);
		}
		else
		{
			OnAttributeLoadError("TP", "IX");
		}
	}

	public static TextFieldToken LoadTextFieldAttributes(object theObject, XmlReaderController readerController)
	{
		int outValue = -1;
		if (readerController.GetAttributeAsInt("IX", ref outValue) && outValue >= 0)
		{
			RichTextStream richTextStream = (RichTextStream)theObject;
			TextFieldToken textFieldToken = new TextFieldToken(outValue);
			richTextStream.Append(textFieldToken);
			return textFieldToken;
		}
		OnAttributeLoadError("FLD", "IX");
		return null;
	}

	public static ForeignData LoadForeignDataAttributes(VObject vobject, XmlReaderController readerController)
	{
		if (vobject.GetTypeCode() != VObject.TypeCode.Shape)
		{
			return null;
		}
		Shape shape = (Shape)vobject;
		string attribute = readerController.GetAttribute("ForeignType");
		ForeignData foreignData = null;
		if (attribute != null)
		{
			foreignData = new ForeignData(ForeignData.ParseForeignDataType(attribute), shape);
			switch (foreignData.Type)
			{
			case ForeignDataType.Ink:
				readerController.Document.Info.AddUnsupportFeature(UnsupportedFeatures.LegacyInk);
				return null;
			case ForeignDataType.Object:
				readerController.Document.Info.AddUnsupportFeature(UnsupportedFeatures.Ole);
				break;
			case ForeignDataType.MetaFile:
			case ForeignDataType.EnhancedMetaFile:
			{
				MetaFileInfo metaFileInfo = default(MetaFileInfo);
				int outValue2 = 0;
				if (readerController.GetAttributeAsInt("MappingMode", ref outValue2) && outValue2 >= 0 && outValue2 <= 32767)
				{
					metaFileInfo.MapMode = checked((short)outValue2);
				}
				double outValue3 = 0.0;
				if (readerController.GetAttributeAsDouble("ExtentX", ref outValue3))
				{
					metaFileInfo.XExtension = outValue3;
				}
				double outValue4 = 0.0;
				if (readerController.GetAttributeAsDouble("ExtentY", ref outValue4))
				{
					metaFileInfo.YExtension = outValue4;
				}
				foreignData.Info = metaFileInfo;
				break;
			}
			case ForeignDataType.Bitmap:
			{
				BitmapInfo bitmapInfo = default(BitmapInfo);
				string attribute2 = readerController.GetAttribute("CompressionType");
				bitmapInfo.CompressionType = ForeignData.ParseBitmapCompressionType(attribute2);
				double outValue = 0.0;
				if (readerController.GetAttributeAsDouble("CompressionLevel", ref outValue))
				{
					bitmapInfo.CompressionLevel = outValue;
				}
				foreignData.Info = bitmapInfo;
				break;
			}
			}
		}
		if (foreignData.Info != null || foreignData.Type == ForeignDataType.Object)
		{
			shape.ForeignData = foreignData;
			shape.HasLocalValue = true;
		}
		else
		{
			OnAttributeLoadError("ForeignData", "ForeignType");
		}
		return foreignData;
	}

	public static ValueNode LoadSectionAtrributes(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		VObject vObject = (VObject)theObject;
		ValidateSectCellParent(vObject, readerController, parentXmlElementName);
		readerController.CurrentVObject = vObject;
		Shape shape = theObject as Shape;
		string attribute = readerController.GetAttribute("N");
		object obj = null;
		int metaTypeId = -1;
		bool flag = false;
		switch (XmlNameMap.GetXmlNameID(attribute))
		{
		case XmlNameID.Geometry:
			if (shape != null)
			{
				int outValue = -1;
				bool attributeAsInt = readerController.GetAttributeAsInt("IX", ref outValue);
				if (!attributeAsInt || outValue >= 0)
				{
					metaTypeId = Geometry.MetaTypeId;
					obj = GetGeometrySectionNodeID(attributeAsInt, outValue, shape);
				}
				break;
			}
			return null;
		case XmlNameID.Paragraph:
			if (shape != null || vObject.GetTypeCode() == VObject.TypeCode.Style)
			{
				metaTypeId = ParagraphFormatList.MetaTypeId;
				obj = VisSectionIndices.visSectionParagraph;
				break;
			}
			return null;
		case XmlNameID.Scratch:
			if (vObject.GetTypeCode() != VObject.TypeCode.Style)
			{
				metaTypeId = ScratchItemList.MetaTypeId;
				obj = VisSectionIndices.visSectionScratch;
				break;
			}
			return null;
		case XmlNameID.Connection:
			if (shape != null)
			{
				metaTypeId = ConnectionPointList.MetaTypeId;
				obj = VisSectionIndices.visSectionConnectionPts;
				break;
			}
			return null;
		case XmlNameID.Character:
			if (shape != null || vObject.GetTypeCode() == VObject.TypeCode.Style)
			{
				metaTypeId = CharacterFormatList.MetaTypeId;
				obj = VisSectionIndices.visSectionCharacter;
				break;
			}
			return null;
		case XmlNameID.Field:
			if (shape != null)
			{
				metaTypeId = TextFieldList.MetaTypeId;
				obj = VisSectionIndices.visSectionTextField;
				break;
			}
			return null;
		case XmlNameID.Tabs:
			if (shape != null || vObject.GetTypeCode() == VObject.TypeCode.Style)
			{
				metaTypeId = TabFormatList.MetaTypeId;
				obj = VisSectionIndices.visSectionTab;
				break;
			}
			return null;
		case XmlNameID.Control:
			if (shape != null)
			{
				metaTypeId = ControlPointList.MetaTypeId;
				obj = VisSectionIndices.visSectionControls;
				break;
			}
			return null;
		case XmlNameID.Layer:
			if (vObject.GetTypeCode() == VObject.TypeCode.Page || vObject.GetTypeCode() == VObject.TypeCode.Master)
			{
				metaTypeId = LayerList.MetaTypeId;
				obj = VisSectionIndices.visSectionLayer;
				break;
			}
			return null;
		case XmlNameID.User:
			if (vObject.GetTypeCode() != VObject.TypeCode.Style)
			{
				metaTypeId = UserItemList.MetaTypeId;
				obj = VisSectionIndices.visSectionUser;
				break;
			}
			return null;
		case XmlNameID.Property:
			if (vObject.GetTypeCode() != VObject.TypeCode.Style && vObject.GetTypeCode() != VObject.TypeCode.Document)
			{
				obj = VisSectionIndices.visSectionProp;
				metaTypeId = DataItemList.MetaTypeId;
				break;
			}
			return null;
		case XmlNameID.Actions:
			if (vObject.GetTypeCode() != VObject.TypeCode.Style && vObject.GetTypeCode() != VObject.TypeCode.Document)
			{
				obj = VisSectionIndices.visSectionAction;
				metaTypeId = ActionList.MetaTypeId;
				break;
			}
			return null;
		case XmlNameID.ActionTag:
			if (vObject.GetTypeCode() != VObject.TypeCode.Style && vObject.GetTypeCode() != VObject.TypeCode.Document)
			{
				obj = VisSectionIndices.visSectionActionTag;
				metaTypeId = ActionTagList.MetaTypeId;
				break;
			}
			return null;
		case XmlNameID.Hyperlink:
			if (vObject.GetTypeCode() != VObject.TypeCode.Style)
			{
				obj = VisSectionIndices.visSectionHyperlink;
				metaTypeId = HyperlinkList.MetaTypeId;
				break;
			}
			return null;
		case XmlNameID.LineGradient:
			if (shape != null || vObject.GetTypeCode() == VObject.TypeCode.Style)
			{
				obj = VisSectionIndices.visSectionLineGradientStops;
				metaTypeId = LineGradientStopList.MetaTypeId;
				break;
			}
			return null;
		case XmlNameID.FillGradient:
			if (shape != null || vObject.GetTypeCode() == VObject.TypeCode.Style)
			{
				obj = VisSectionIndices.visSectionFillGradientStops;
				metaTypeId = FillGradientStopList.MetaTypeId;
				break;
			}
			return null;
		case XmlNameID.Reviewer:
			if (vObject.GetTypeCode() == VObject.TypeCode.Document)
			{
				metaTypeId = ReviewerList.MetaTypeId;
				obj = VisSectionIndices.visSectionReviewer;
				break;
			}
			return null;
		case XmlNameID.Annotation:
			if (vObject.GetTypeCode() == VObject.TypeCode.Page)
			{
				metaTypeId = AnnotationList.MetaTypeId;
				obj = VisSectionIndices.visSectionAnnotation;
				break;
			}
			return null;
		default:
			flag = true;
			break;
		}
		if (flag)
		{
			if (!readerController.HasExtensionCellDefs)
			{
				return null;
			}
			int index = 0;
			if (!ExtensionHelper.TryGetExtensionSectionByName(attribute, vObject, ref metaTypeId, ref index))
			{
				return null;
			}
			obj = index;
		}
		ValueNode result = null;
		if (obj != null && metaTypeId != -1)
		{
			result = CreateSectionNode(vObject, obj, metaTypeId, readerController);
			if (shape != null)
			{
				shape.HasLocalValue = true;
			}
		}
		else
		{
			OnAttributeLoadError("Section", "N or IX");
		}
		return result;
	}

	public static ValueNode LoadRowAtrributes(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		VObject vObject = theObject as VObject;
		ValueNode valueNode = null;
		if (vObject == null)
		{
			valueNode = (ValueNode)theObject;
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Section);
			ValueNode rowNode = null;
			bool flag = false;
			if (valueNode != null)
			{
				Position rowPosition = Position.Invalid;
				int outValue = -1;
				bool attributeAsInt = readerController.GetAttributeAsInt("IX", ref outValue);
				if (!attributeAsInt || outValue >= 0)
				{
					string attribute = readerController.GetAttribute("N");
					if (valueNode != null)
					{
						bool flag2 = false;
						if (valueNode.GetMetaType().SystemType == null)
						{
							flag2 = true;
						}
						else
						{
							switch (valueNode.GetMetaType().SystemType.Name)
							{
							case "Geometry":
								rowNode = CreateGeometryRowNode(readerController, valueNode, outValue, out rowPosition);
								break;
							case "DataItemList":
								if (attribute != null)
								{
									rowPosition = GetSheetNamedRowPosition(readerController, VisSectionIndices.visSectionProp, attribute, DataItemList.DataItemProperty);
									rowNode = valueNode.EnsureNodeAtPosition(rowPosition, DataItem.MetaTypeId, attribute);
								}
								break;
							case "UserItemList":
								if (attribute != null)
								{
									rowPosition = GetSheetNamedRowPosition(readerController, VisSectionIndices.visSectionUser, attribute, UserItemList.UserItemProperty);
									rowNode = valueNode.EnsureNodeAtPosition(rowPosition, UserItem.MetaTypeId, attribute);
									if (string.CompareOrdinal(attribute, "visDGCalloutItem") == 0)
									{
										readerController.CurrentVObject.SetFlags(ValueTreeFlags.DataGraphic);
									}
								}
								break;
							case "HyperlinkList":
								if (attribute != null)
								{
									rowPosition = GetSheetNamedRowPosition(readerController, VisSectionIndices.visSectionHyperlink, attribute, HyperlinkList.HyperlinkProperty);
									rowNode = valueNode.EnsureNodeAtPosition(rowPosition, Hyperlink.MetaTypeId, attribute);
								}
								break;
							case "ControlPointList":
								if (attribute != null)
								{
									rowPosition = GetSheetNamedRowPosition(readerController, VisSectionIndices.visSectionControls, attribute, ControlPointList.ControlPointProperty);
									rowNode = valueNode.EnsureNodeAtPosition(rowPosition, ControlPoint.MetaTypeId, attribute);
								}
								break;
							case "ActionList":
								if (attribute != null)
								{
									rowPosition = GetSheetNamedRowPosition(readerController, VisSectionIndices.visSectionAction, attribute, ActionList.ActionItemProperty);
									rowNode = valueNode.EnsureNodeAtPosition(rowPosition, ActionItem.MetaTypeId, attribute);
								}
								break;
							case "ActionTagList":
								if (attribute != null)
								{
									rowPosition = GetSheetNamedRowPosition(readerController, VisSectionIndices.visSectionActionTag, attribute, ActionTagList.ActionTagProperty);
									rowNode = valueNode.EnsureNodeAtPosition(rowPosition, ActionTag.MetaTypeId, attribute);
								}
								break;
							case "ConnectionPointList":
								rowPosition = ((attribute == null) ? GetSheetIndexedRowPosition(valueNode, ConnectionPointList.ConnectionPointProperty, attributeAsInt, outValue) : GetSheetNamedRowPosition(readerController, VisSectionIndices.visSectionConnectionPts, attribute, ConnectionPointList.ConnectionPointProperty));
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, ConnectionPoint.MetaTypeId, attribute);
								break;
							case "ScratchItemList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, ScratchItemList.ScratchItemProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, ScratchItem.MetaTypeId);
								break;
							case "CharacterFormatList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, CharacterFormatList.CharacterFormatProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, CharacterFormat.MetaTypeId);
								break;
							case "ParagraphFormatList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, ParagraphFormatList.ParagraphFormatProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, ParagraphFormat.MetaTypeId);
								break;
							case "TabFormatList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, TabFormatList.TabFormatProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, TabFormat.MetaTypeId);
								break;
							case "TextFieldList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, TextFieldList.TextFieldProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, TextField.MetaTypeId);
								break;
							case "LayerList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, LayerList.LayerProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, Layer.MetaTypeId);
								break;
							case "LineGradientStopList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, LineGradientStopList.GradientStopProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, GradientStop.MetaTypeId);
								break;
							case "FillGradientStopList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, FillGradientStopList.GradientStopProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, GradientStop.MetaTypeId);
								break;
							case "ReviewerList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, ReviewerList.ReviewerProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, Reviewer.MetaTypeId);
								break;
							case "AnnotationList":
								rowPosition = GetSheetIndexedRowPosition(valueNode, AnnotationList.AnnotationProperty, attributeAsInt, outValue);
								rowNode = valueNode.EnsureNodeAtPosition(rowPosition, Annotation.MetaTypeId);
								break;
							default:
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							if (!readerController.HasExtensionCellDefs)
							{
								return null;
							}
							if (!TryEnsureExtensionRow(valueNode, attribute, readerController, attributeAsInt, outValue, out rowNode, out rowPosition))
							{
								return null;
							}
						}
						int outValue2 = 0;
						if (rowNode != null && valueNode != null && readerController.GetAttributeAsInt("Del", ref outValue2) && outValue2 == 1)
						{
							valueNode.PrimitiveSetValue(rowPosition, DeletedValue.Instance);
							return null;
						}
					}
					flag = rowNode != null;
				}
			}
			if (!flag)
			{
				OnAttributeLoadError("Row", "N or IX");
			}
			return rowNode;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InvalidParentErrorFormat, new object[2]
		{
			"Row",
			vObject.GetTypeCode()
		}));
	}

	public static bool LoadCellAttributes(object theObject, XmlReaderController readerController, string parentXmlElementName, string cellName, string cellValue, string cellUnit, string cellFormula, string cellErr)
	{
		VObject vObject = theObject as VObject;
		ValueNode valueNode = null;
		if (vObject == null)
		{
			valueNode = (ValueNode)theObject;
			if (valueNode == null)
			{
				throw new InvalidOperationException("This cell should be under some <Sect> or <Row> element.");
			}
		}
		else
		{
			ValidateSectCellParent(vObject, readerController, parentXmlElementName);
		}
		bool flag = false;
		if (cellName != null)
		{
			ValueNode valueNode2 = null;
			MetaProperty property = null;
			int index = 0;
			if (valueNode == null)
			{
				if (PropertySheet.TryResolveName(vObject, cellName, out TreePath path))
				{
					valueNode2 = EnsureCellNode(vObject, path, out property);
				}
				else if (readerController.HasExtensionCellDefs)
				{
					valueNode2 = ExtensionHelper.TryEnsureExtensionSingletonCellNode(vObject, cellName, ref property);
				}
				if (property == null)
				{
					return false;
				}
			}
			else
			{
				valueNode2 = valueNode;
				if (valueNode.GetMetaType().SystemType == typeof(Geometry))
				{
					valueNode2 = valueNode.EnsureNodeAtIndex(0, GeometryCore.MetaTypeId);
				}
				property = ((valueNode.GetMetaType().SystemType == typeof(TabFormat)) ? GetTabCellProperty(cellName, out index) : ((!(valueNode.GetMetaType().SystemType == typeof(GradientStop))) ? valueNode2.GetMetaType().TryGetProperty(cellName) : GetGradientStopCellProperty(valueNode2, cellName)));
				if (property == null)
				{
					if (readerController.HasExtensionCellDefs && XmlNameMap.GetXmlNameID(parentXmlElementName) == XmlNameID.Section)
					{
						valueNode2 = ExtensionHelper.TryEnsureExtensionCoreRow(valueNode2, cellName, ref property);
					}
					if (property == null)
					{
						return false;
					}
				}
			}
			if (valueNode2 == null || property == null)
			{
				return false;
			}
			XmlNameID xmlNameID = XmlNameMap.GetXmlNameID(cellName);
			if (cellValue == null)
			{
				return false;
			}
			if (valueNode == null && xmlNameID == XmlNameID.DocLangID)
			{
				string languageID = readerController.Document.Info.LanguageID;
				if (!string.IsNullOrEmpty(languageID))
				{
					cellValue = languageID;
				}
			}
			else if (valueNode == null && xmlNameID == XmlNameID.TextBkgnd && cellValue[0] != '#')
			{
				int num = Convert.ToInt16(cellValue, CultureInfo.InvariantCulture);
				cellValue = ((num != 0) ? checked(num - 1) : 255).ToString(CultureInfo.InvariantCulture);
			}
			FormulaToken formulaToken = TokenFactory.ParseValueToken(cellUnit, cellValue, EntryContext.Current);
			if (!formulaToken.IsError())
			{
				Position position = (property.IsIndexer ? property.CreatePosition(index) : property.Position);
				valueNode2.PrimitiveSetToken(position, (ValueToken)formulaToken);
				ErrorCode errorCode = ErrorToken.ErrorCodeFromString(cellErr);
				if (errorCode != ErrorCode.NoError)
				{
					valueNode2.PrimitiveSetErrorCode(position, errorCode);
				}
				FormulaBase formulaBase = TextFormula.FromString(cellFormula);
				if (formulaBase != null)
				{
					valueNode2.PrimitiveSetFormula(position, formulaBase);
				}
				if (vObject is Shape shape && xmlNameID != XmlNameID.LayerMember)
				{
					shape.HasLocalValue = true;
				}
				flag = true;
			}
			else
			{
				flag = false;
			}
		}
		if (!flag)
		{
			OnAttributeLoadError("Cell", "N");
		}
		return true;
	}

	public static void LoadConnectAttributes(Connects connects, XmlReaderController readerController)
	{
		bool flag = false;
		long outValue = 0L;
		long outValue2 = 0L;
		if (readerController.GetAttributeAsLong("FromSheet", ref outValue) && readerController.GetAttributeAsLong("ToSheet", ref outValue2))
		{
			Page page = (Page)readerController.Root;
			if (page.Shapes.IdTable.TryGetItem(outValue, out var item) && page.Shapes.IdTable.TryGetItem(outValue2, out var item2))
			{
				Connect connect = new Connect(item, item2);
				connects.Add(connect);
			}
			else
			{
				string error = string.Format(CultureInfo.InvariantCulture, "Cannot resolve Connect element's FromShapeID {0} or ToShapeID {1}", new object[2] { outValue, outValue2 });
				LogIgnorableReferenceResolveError(readerController, error);
			}
			flag = true;
		}
		if (!flag)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Connect FromSheet or ToSheet attribute is invalid in line {0} of this XML stream", new object[1] { readerController.CurrentXmlLineNumber });
			throw new InvalidOperationException(message);
		}
	}

	public static DataConnection LoadDataConnectionAttributes(object theObject, XmlReaderController readerController)
	{
		bool flag = false;
		Document document = (Document)theObject;
		long outValue = 0L;
		DataConnection dataConnection = null;
		if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue > 0)
		{
			dataConnection = document.AddDataConnection(outValue);
			string attribute = readerController.GetAttribute("Command");
			if (!string.IsNullOrEmpty(attribute))
			{
				dataConnection.Command = attribute;
			}
			string attribute2 = readerController.GetAttribute("FileName");
			if (!string.IsNullOrEmpty(attribute2))
			{
				dataConnection.FilePath = attribute2;
			}
			string attribute3 = readerController.GetAttribute("ConnectionString");
			if (!string.IsNullOrEmpty(attribute3))
			{
				dataConnection.ConnectionString = attribute3;
			}
			flag = !string.IsNullOrEmpty(attribute2) || !string.IsNullOrEmpty(attribute3);
		}
		if (!flag)
		{
			OnAttributeLoadError("DataConnection", "ID or FileName");
		}
		return dataConnection;
	}

	internal static DataRecordset LoadDataRecordsetAttributes(object theObject, XmlReaderController readerController)
	{
		bool flag = false;
		Document document = (Document)theObject;
		long outValue = 0L;
		DataRecordset dataRecordset = null;
		if (readerController.GetAttributeAsLong("ID", ref outValue) && outValue > 0)
		{
			if (!readerController.VsdxPart.IsDataRefreshable(outValue))
			{
				return null;
			}
			int outValue2 = 0;
			flag = true;
			readerController.GetAttributeAsInt("Options", ref outValue2);
			if (!DataRecordset.HiddenFlagInOptions(outValue2))
			{
				string attribute = readerController.GetAttribute("Command");
				long outValue3 = 0L;
				DataConnection item = null;
				if (readerController.GetAttributeAsLong("ConnectionID", ref outValue3) && outValue3 > 0)
				{
					if (!document.DataConnections.IdTable.TryGetItem(outValue3, out item))
					{
						string error = string.Format(CultureInfo.InvariantCulture, "Cannot resolve DataRecordset {0}'s ConnectionID {1}", new object[2] { outValue, outValue3 });
						LogIgnorableReferenceResolveError(readerController, error);
					}
				}
				else if (string.IsNullOrEmpty(attribute))
				{
					return null;
				}
				dataRecordset = document.AddDataRecordset(outValue);
				dataRecordset.Command = attribute;
				dataRecordset.Name = readerController.GetAttribute("Name");
				if (item != null)
				{
					dataRecordset.Connection = item;
				}
				else
				{
					CreateAddonDataConnection(dataRecordset);
				}
				string attribute2 = readerController.GetAttribute("TimeRefreshed");
				if (attribute2 != null)
				{
					DateTime lastRefreshTime = XmlConvert.ToDateTime(attribute2, XmlDateTimeSerializationMode.Utc);
					dataRecordset.LastRefreshTime = lastRefreshTime;
				}
				bool outValue4 = false;
				readerController.GetAttributeAsBool("RowOrder", ref outValue4);
				if (outValue4)
				{
					dataRecordset.RefreshKeyType = RefreshKeyTypes.RowOrder;
				}
				else
				{
					dataRecordset.RefreshKeyType = RefreshKeyTypes.PrimaryKey;
				}
				bool outValue5 = false;
				if (readerController.GetAttributeAsBool("RefreshOverwriteAll", ref outValue5))
				{
					dataRecordset.OverwriteUserChanges = outValue5;
				}
			}
		}
		if (!flag)
		{
			OnAttributeLoadError("DataRecordset", "ID");
		}
		return dataRecordset;
	}

	private static void CreateAddonDataConnection(DataRecordset dataRecordset)
	{
		if (dataRecordset.Connection != null)
		{
			return;
		}
		int num = 0;
		checked
		{
			foreach (DataConnection dataConnection2 in dataRecordset.OwnerDocument.DataConnections)
			{
				if (dataConnection2.ID > num)
				{
					num = (int)dataConnection2.ID;
				}
			}
			num++;
			DataConnection dataConnection = dataRecordset.OwnerDocument.AddDataConnection(num);
			dataConnection.ConnectionString = dataRecordset.Command;
			dataConnection.Command = string.Empty;
			dataConnection.FilePath = string.Empty;
			dataRecordset.Connection = dataConnection;
		}
	}

	internal static PrimaryKeyEntry LoadPrimaryKeyAttributes(object theObject, XmlReaderController readerController)
	{
		bool flag = false;
		DataRecordset dataRecordset = (DataRecordset)theObject;
		PrimaryKeyEntry result = null;
		if (dataRecordset.RefreshKeyType == RefreshKeyTypes.PrimaryKey)
		{
			string attribute = readerController.GetAttribute("ColumnNameID");
			if (attribute != null)
			{
				result = dataRecordset.AddPrimaryKeyEntry(attribute);
				flag = true;
			}
		}
		if (!flag)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Unexpected primary key on row order DataRecordset");
			throw new InvalidOperationException(message);
		}
		return result;
	}

	internal static void LoadRecordsetRowKeyValueAttributes(object theObject, XmlReaderController readerController)
	{
		bool flag = false;
		PrimaryKeyEntry primaryKeyEntry = (PrimaryKeyEntry)theObject;
		string attribute = readerController.GetAttribute("Value");
		if (attribute != null)
		{
			long outValue = 0L;
			if (readerController.GetAttributeAsLong("RowID", ref outValue))
			{
				primaryKeyEntry.AddRowColumnValue(outValue, attribute);
				flag = true;
			}
		}
		if (!flag)
		{
			OnAttributeLoadError("RowValuekey", "RowID or Value");
		}
	}

	internal static void LoadRecordsetRowMapAttributes(object theObject, XmlReaderController readerController)
	{
		bool flag = false;
		DataRecordset dataRecordset = (DataRecordset)theObject;
		long outValue = 0L;
		long outValue2 = 0L;
		long outValue3 = 0L;
		if (readerController.GetAttributeAsLong("RowID", ref outValue) && readerController.GetAttributeAsLong("PageID", ref outValue2) && readerController.GetAttributeAsLong("ShapeID", ref outValue3) && outValue > 0 && outValue2 >= 0 && outValue3 > 0 && dataRecordset.OwnerDocument.Pages.IdTable.ContainsKey(outValue2))
		{
			dataRecordset.AddShapeDataBinding(outValue2, outValue3, outValue);
			flag = true;
		}
		if (!flag)
		{
			OnAttributeLoadError("RowMap", "RowID, PageID or ShapeID");
		}
	}

	internal static void LoadDataColumnAttributes(object theObject, XmlReaderController readerController)
	{
		bool flag = false;
		DataRecordset dataRecordset = (DataRecordset)theObject;
		DataColumn dataColumn = null;
		string attribute = readerController.GetAttribute("ColumnNameID");
		if (attribute != null)
		{
			dataColumn = dataRecordset.AddDataColumn(attribute);
			string attribute2 = readerController.GetAttribute("Label");
			if (attribute2 != null)
			{
				dataColumn.Label = attribute2;
				string attribute3 = readerController.GetAttribute("Name");
				if (attribute3 != null)
				{
					dataColumn.RowName = attribute3;
					flag = true;
				}
			}
		}
		if (flag)
		{
			string attribute4 = readerController.GetAttribute("LangID");
			if (attribute4 != null)
			{
				Result<int> result = Lcid.ValueFromString(attribute4, EntryContext.Empty);
				dataColumn.LanguageID = ((result.ErrorCode == ErrorCode.NoError) ? result.Value : Lcid.EnUS.Value);
			}
			int outValue = 0;
			if (readerController.GetAttributeAsInt("Currency", ref outValue))
			{
				dataColumn.Currency = outValue;
			}
			int outValue2 = 0;
			readerController.GetAttributeAsInt("Calendar", ref outValue2);
			if (outValue2 < 255 && outValue2 >= 0)
			{
				dataColumn.Calendar = checked((byte)outValue2);
			}
			string attribute5 = readerController.GetAttribute("OrigLabel");
			if (attribute5 != null)
			{
				dataColumn.OriginalLabel = attribute5;
			}
			string attribute6 = readerController.GetAttribute("UnitType");
			if (attribute6 != null)
			{
				dataColumn.UnitString = attribute6;
				Unit unit = UnitUtility.ParseUnitString(attribute6);
				int outValue3 = 0;
				if (readerController.GetAttributeAsInt("Degree", ref outValue3))
				{
					Result<sbyte> result2 = ConvertHelper.DoubleToSByte(outValue3);
					if (result2.ErrorCode == ErrorCode.NoError)
					{
						unit.Dimension = result2.Value;
					}
				}
				dataColumn.SetUnit(unit.UnitCode, unit.Dimension);
			}
			bool outValue4 = true;
			if (readerController.GetAttributeAsBool("Mapped", ref outValue4))
			{
				dataColumn.MappedToDataRow = outValue4;
			}
			bool outValue5 = false;
			if (readerController.GetAttributeAsBool("Hyperlink", ref outValue5))
			{
				dataColumn.MappedToHyperlink = outValue5;
			}
			int outValue6 = 0;
			if (readerController.GetAttributeAsInt("DataType", ref outValue6))
			{
				dataColumn.DataType = (DataItemType)outValue6;
			}
		}
		else
		{
			OnAttributeLoadError("DataColumn", "ColumnNameID, Label or Name");
		}
	}

	internal static ExtensionSectionInfo LoadSectionDefAttributes(object theObject, XmlReaderController readerController)
	{
		Document document = (Document)theObject;
		string attribute = readerController.GetAttribute("N");
		ExtensionSectionInfo result = default(ExtensionSectionInfo);
		if (attribute != null)
		{
			bool namedSection = false;
			string attribute2 = readerController.GetAttribute("T");
			if (attribute2 != null && attribute2.Equals("Named", StringComparison.Ordinal))
			{
				namedSection = true;
			}
			Type builtInSectionType = ExtensionHelper.GetBuiltInSectionType(attribute, ref namedSection);
			if (builtInSectionType == typeof(TabFormatList))
			{
				throw new InvalidOperationException("Cannot extend tab section");
			}
			result.NamedSection = namedSection;
			if (builtInSectionType != null)
			{
				result.MetaType = document.Metadata.InternalRegisterTypeEx(builtInSectionType);
				result.IsBuiltIn = true;
			}
			else
			{
				result.MetaType = ExtensionHelper.RegisterExtensionSection(document, attribute);
				result.IsBuiltIn = false;
			}
		}
		else
		{
			OnAttributeLoadError("SectionRef", "N");
		}
		return result;
	}

	internal static void LoadCellDefAttributes(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		bool flag = theObject is Document;
		ExtensionSectionInfo extensionSectionInfo = default(ExtensionSectionInfo);
		if (flag)
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.Extensions);
		}
		else if (readerController.VsdxPart.LoadingRowDef)
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.RowDef);
		}
		else
		{
			readerController.ValidateParentXmlElement(parentXmlElementName, XmlNameID.SectionDef);
			extensionSectionInfo = (ExtensionSectionInfo)theObject;
			if (extensionSectionInfo.NamedSection)
			{
				throw new InvalidOperationException("Named <SectionDef> cannot have direct <CellDef> child element");
			}
		}
		string attribute = readerController.GetAttribute("T");
		Type type = ExtensionHelper.ParseCellValueType(attribute);
		string attribute2 = readerController.GetAttribute("N");
		string attribute3 = readerController.GetAttribute("F");
		if (attribute2 != null && attribute3 != null && type != null)
		{
			Document ownerDocument = readerController.Root.OwnerDocument;
			ownerDocument.Info.HasExtensionCellDefs = true;
			if (flag)
			{
				int[] array = ExtensionHelper.EnsureRegisterSingletonExtensionRows(ownerDocument);
				int[] array2 = array;
				foreach (int ownerTypeId in array2)
				{
					MetaProperty.RegisterEx(attribute2, type, ownerTypeId);
				}
			}
			else
			{
				int ownerTypeId2 = ((!readerController.VsdxPart.LoadingRowDef) ? ExtensionHelper.EnsureRegisterSectionExtensionCoreRow(ownerDocument, extensionSectionInfo) : ((ExtensionRowInfo)theObject).MetaTypeId);
				MetaProperty.RegisterEx(attribute2, type, ownerTypeId2);
			}
		}
		else
		{
			OnAttributeLoadError("CellDef", "N, T or F");
		}
	}

	internal static void LoadFunctionDefAttributes(object theObject, XmlReaderController readerController)
	{
		ExtensionFunctions extensionFunctions = ((Document)theObject).Info.ExtensionFunctions;
		string attribute = readerController.GetAttribute("N");
		if (attribute != null)
		{
			extensionFunctions.AddExtensionFunctionDef(attribute);
		}
		else
		{
			OnAttributeLoadError("FunctionDef", "N");
		}
	}

	public static void LogIgnorableReferenceResolveError(XmlReaderController readerController, string error)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "Ignorable reference resolve error {0} with error \"{1}\"", new object[2]
		{
			BuildFileParsePositionString(readerController),
			error
		});
		Logger.Current.LogMessageTag(1435875u, LogCategory.FileHandler, LogTraceLevel.Medium, output);
	}

	public static string BuildFileParsePositionString(XmlReaderController readerController)
	{
		return string.Format(CultureInfo.InvariantCulture, "in line {0}, position {1} of metro part \"{2}\" of file \"{3}\"", readerController.CurrentXmlLineNumber, readerController.CurrentXmlLinePosition, readerController.VsdxPart.Part.Uri, readerController.Document.Info.Url);
	}

	public static string BuildFileParsePositionString(XmlTextReader reader, string partUri, string fileUrl)
	{
		return string.Format(CultureInfo.InvariantCulture, "in line {0}, position {1} of metro part \"{2}\" of file \"{3}\"", reader.LineNumber, reader.LinePosition, partUri, fileUrl);
	}

	public static DateTime ParseDateTime(string value)
	{
		DateTime result = DateTime.MinValue;
		try
		{
			result = XmlConvert.ToDateTime(value, XmlDateTimeSerializationMode.Utc);
		}
		catch (FormatException)
		{
		}
		return result;
	}

	private static object GetGeometrySectionNodeID(bool hasIndex, int index, Shape shape)
	{
		int num = ((shape.Sheet.RootEntry != null) ? shape.Sheet.RootEntry.ValueNode.GetEntryCount(Shape.GeometryProperty.Position.Group) : 0);
		object obj = null;
		if (hasIndex)
		{
			if (index >= num)
			{
				return (VisSectionIndices)checked(10 + index);
			}
			throw new InvalidOperationException("Geometry section index is not in order");
		}
		index = num;
		return (VisSectionIndices)checked(10 + index);
	}

	private static ValueNode CreateSectionNode(VObject sheet, object nodeID, int metaTypeId, XmlReaderController readerController)
	{
		ValueNode valueNode = sheet.Sheet.EnsureRoot();
		ValueNode result = valueNode.EnsureNodeById(nodeID, metaTypeId);
		int outValue = 0;
		if (readerController.GetAttributeAsInt("Del", ref outValue) && outValue == 1 && valueNode.TryResolveIndex((int)nodeID, out var position))
		{
			valueNode.PrimitiveSetValue(position, DeletedValue.Instance);
			return null;
		}
		return result;
	}

	private static ValueNode CreateGeometryRowNode(XmlReaderController readerController, ValueNode sectionNode, int index, out Position rowPosition)
	{
		rowPosition = Position.Invalid;
		string attribute = readerController.GetAttribute("T");
		int num = -1;
		if (attribute != null)
		{
			num = XmlNameMap.GetXmlNameID(attribute) switch
			{
				XmlNameID.MoveTo => MoveCmd.MetaTypeId, 
				XmlNameID.LineTo => LineCmd.MetaTypeId, 
				XmlNameID.EllipticalArcTo => EllipticalArcCmd.MetaTypeId, 
				XmlNameID.ArcTo => ArcCmd.MetaTypeId, 
				XmlNameID.InfiniteLine => InfiniteLineCmd.MetaTypeId, 
				XmlNameID.Ellipse => EllipseCmd.MetaTypeId, 
				XmlNameID.SplineStart => SplineStartCmd.MetaTypeId, 
				XmlNameID.SplineKnot => SplineKnotCmd.MetaTypeId, 
				XmlNameID.PolylineTo => PolyLineCmd.MetaTypeId, 
				XmlNameID.NURBSTo => NurbsCmd.MetaTypeId, 
				XmlNameID.RelMoveTo => RelativeMoveCmd.MetaTypeId, 
				XmlNameID.RelLineTo => RelativeLineCmd.MetaTypeId, 
				XmlNameID.RelEllipticalArcTo => RelativeEllipticalArcCmd.MetaTypeId, 
				XmlNameID.RelCubBezTo => RelativeCubicBezierCmd.MetaTypeId, 
				XmlNameID.RelQuadBezTo => RelativeQuadraticBezierCmd.MetaTypeId, 
				_ => throw new FormatException("Unsupported Geometry row tag"), 
			};
			int num2 = Geometry.CommandProperty.Position.Group;
			rowPosition = new Position(num2, checked(index - Geometry.CommandProperty.Index));
			return sectionNode.EnsureNodeAtPosition(rowPosition, num);
		}
		throw new FormatException("Geometry row doesn't have tag attribute");
	}

	private static Position GetSheetNamedRowPosition(XmlReaderController readerController, VisSectionIndices sectionIndex, string rowName, MetaProperty property)
	{
		TreePath treePath = new TreePath(sectionIndex);
		Position position = readerController.CurrentVObject.Sheet.ResolveName(treePath, rowName);
		if (!Position.IsValid(position))
		{
			int index = readerController.CurrentVObject.CountEntries(treePath, property.Position.Group);
			return new Position(property.Position.Group, index);
		}
		if (position.Group == property.Position.Group)
		{
			return position;
		}
		throw new InvalidOperationException("Bad named row");
	}

	private static Position GetSheetIndexedRowPosition(ValueNode sectionNode, MetaProperty property, bool hasIndex, int index)
	{
		int entryCount = sectionNode.GetEntryCount(property.Position.Group);
		if (!hasIndex)
		{
			return new Position(property.Position.Group, entryCount);
		}
		int num = checked(index - property.Index);
		if (num >= 0)
		{
			if (num < entryCount)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Section {0}'s row index is not in order or the row index must start from 1 if this section has direct cells", new object[1] { sectionNode.GetMetaProperty().Name });
				throw new InvalidOperationException(message);
			}
			return new Position(property.Position.Group, num);
		}
		throw new InvalidOperationException("Cannot resolve indexed row property position from the index");
	}

	private static ValueNode EnsureCellNode(VObject vobject, ITreePath path, out MetaProperty property)
	{
		property = null;
		if (path.Length != 3)
		{
			throw new ArgumentException("Function EnsureCellNode's input TreePath parameter doesn't have exact 3 items");
		}
		ValueNode node = vobject.Sheet.EnsureRoot();
		node = node.EnsureNodeById(path[0]);
		node = node.EnsureNodeById(path[1]);
		property = node.GetMetaType().TryGetProperty(path[2]);
		if (property == null)
		{
			throw new ArgumentException("Function EnsureCellNode's input TreePath doesn't have the right cell index");
		}
		return node;
	}

	private static Style GetSheetStyleBy(string styleAttributeName, Document document, XmlReaderController readerController, bool IgnoreBadStyleReference = false)
	{
		long sheetStyleIDBy = GetSheetStyleIDBy(styleAttributeName, readerController);
		if (sheetStyleIDBy != -1)
		{
			if (!document.Styles.IdTable.TryGetItem(sheetStyleIDBy, out var item))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Cannot resolve style reference for ID {0}", new object[1] { sheetStyleIDBy });
				if (!IgnoreBadStyleReference)
				{
					throw new InvalidOperationException(text);
				}
				LogIgnorableReferenceResolveError(readerController, text);
			}
			return item;
		}
		return null;
	}

	private static long GetSheetStyleIDBy(string styleAttributeName, XmlReaderController readerController)
	{
		long outValue = -1L;
		readerController.GetAttributeAsLong(styleAttributeName, ref outValue);
		return outValue;
	}

	private static ShapeType GetShapeType(XmlReaderController readerController)
	{
		string attribute = readerController.GetAttribute("Type");
		ShapeType result = ShapeType.Shape;
		if (attribute != null)
		{
			switch (attribute)
			{
			case "Group":
				result = ShapeType.Group;
				break;
			case "Guide":
				result = ShapeType.Guide;
				break;
			case "Foreign":
				result = ShapeType.Foreign;
				break;
			}
		}
		return result;
	}

	private static void SetDocumentProperties(Document document, XmlReader reader, DocumentPropPartType partType, string name, string value)
	{
		switch (partType)
		{
		case DocumentPropPartType.Core:
			SetDocumentCoreProperties(document, name, value);
			break;
		case DocumentPropPartType.App:
			SetDocumentAppProperties(document, name, value);
			break;
		case DocumentPropPartType.Custom:
			SetDocumentCustomProperties(document, reader, name);
			break;
		}
	}

	private static void SetDocumentCoreProperties(Document document, string name, string value)
	{
		switch (name)
		{
		case "dc:title":
			document.Info.Title = value;
			break;
		case "dc:subject":
			document.Info.Subject = value;
			break;
		case "dc:creator":
			document.Info.Creator = value;
			break;
		case "cp:keywords":
			document.Info.Keywords = value;
			break;
		case "dc:description":
			document.Info.Description = value;
			break;
		case "cp:lastPrinted":
			document.Info.TimePrinted = ParseDateTime(value);
			break;
		case "dcterms:created":
			document.Info.TimeCreated = ParseDateTime(value);
			break;
		case "dcterms:modified":
			document.Info.TimeSaved = ParseDateTime(value);
			break;
		case "cp:category":
			document.Info.Category = value;
			break;
		case "dc:language":
			document.Info.LanguageID = value;
			break;
		}
	}

	private static void SetDocumentAppProperties(Document document, string name, string value)
	{
		switch (name)
		{
		case "Manager":
			document.Info.Manager = value;
			break;
		case "Company":
			document.Info.Company = value;
			break;
		case "HyperlinkBase":
			document.Settings.HyperlinkBase = value;
			break;
		case "AppVersion":
			document.Info.AppVersion = TryGetVersionFromString(value);
			break;
		}
	}

	private static void SetDocumentCustomProperties(Document document, XmlReader reader, string name)
	{
		if (!name.Equals("property", StringComparison.Ordinal))
		{
			return;
		}
		string attribute = reader.GetAttribute("name");
		if (attribute.Equals("IsMetric", StringComparison.Ordinal))
		{
			if (reader.ReadToDescendant("vt:bool"))
			{
				reader.Read();
				document.Info.IsMetric = bool.Parse(reader.Value);
			}
		}
		else if (attribute.Equals("BuildNumberEdited", StringComparison.Ordinal) && reader.ReadToDescendant("vt:i4"))
		{
			reader.Read();
			document.Info.BuildLabel = (ushort)uint.Parse(reader.Value, CultureInfo.InvariantCulture);
		}
	}

	private static Version TryGetVersionFromString(string value)
	{
		Version result = null;
		try
		{
			result = new Version(value);
		}
		catch (ArgumentException)
		{
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		return result;
	}

	private static MetaProperty GetTabCellProperty(string tabCellName, out int index)
	{
		MetaProperty result;
		string text;
		if (tabCellName.StartsWith("Position", StringComparison.Ordinal))
		{
			result = TabFormat.PositionProperty;
			text = tabCellName.Substring("Position".Length);
		}
		else if (tabCellName.StartsWith("Alignment", StringComparison.Ordinal))
		{
			result = TabFormat.AlignmentProperty;
			text = tabCellName.Substring("Alignment".Length);
		}
		else if (tabCellName.StartsWith("Leader", StringComparison.Ordinal))
		{
			result = TabFormat.LeaderProperty;
			text = tabCellName.Substring("Leader".Length);
		}
		else
		{
			result = null;
			text = null;
		}
		if (string.IsNullOrEmpty(text) || !int.TryParse(text, out index) || index < 0)
		{
			throw new ArgumentException(null, "tabCellName");
		}
		return result;
	}

	private static MetaProperty GetGradientStopCellProperty(ValueNode parentNode, string cellName)
	{
		return cellName switch
		{
			"GradientStopColor" => parentNode.GetMetaType().TryGetProperty("Color"), 
			"GradientStopColorTrans" => parentNode.GetMetaType().TryGetProperty("ColorTrans"), 
			"GradientStopPosition" => parentNode.GetMetaType().TryGetProperty("Position"), 
			_ => parentNode.GetMetaType().TryGetProperty(cellName), 
		};
	}

	private static void ValidateSectCellParent(VObject vobject, XmlReaderController readerController, string parentXmlElementName)
	{
		XmlNameID expectedParent;
		switch (vobject.GetTypeCode())
		{
		case VObject.TypeCode.Document:
			expectedParent = XmlNameID.DocumentSheet;
			break;
		case VObject.TypeCode.Master:
		case VObject.TypeCode.Page:
			expectedParent = XmlNameID.PageSheet;
			break;
		case VObject.TypeCode.Style:
			expectedParent = XmlNameID.StyleSheet;
			break;
		default:
			expectedParent = XmlNameID.Shape;
			break;
		}
		readerController.ValidateParentXmlElement(parentXmlElementName, expectedParent);
	}

	internal static void OnAttributeLoadError(string xmlElement, string attributes)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "\"{0}\" element's {1} attribute is missed or has invalid value", new object[2] { xmlElement, attributes });
		throw new InvalidOperationException(message);
	}

	private static void LogIgnorableRelatedPartResolveError(XmlReaderController readerController, string partCategory, string metroRelationshipID)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "Failed to resolve ignorable {0} metro part with ID \"{1}\" {2}", new object[3]
		{
			partCategory,
			metroRelationshipID,
			BuildFileParsePositionString(readerController)
		});
		Logger.Current.LogMessageTag(1437696u, LogCategory.FileHandler, LogTraceLevel.Medium, output);
	}

	private static bool TryEnsureExtensionRow(ValueNode sectionNode, string rowName, XmlReaderController readerController, bool hasIndex, int index, out ValueNode rowNode, out Position rowPosition)
	{
		rowNode = null;
		rowPosition = Position.Invalid;
		MetaProperty metaProperty = sectionNode.GetMetaProperty();
		if (metaProperty == null || !metaProperty.IsExtension)
		{
			return false;
		}
		MetaProperty metaProperty2 = sectionNode.GetMetaType().TryGetPropertyByName("RowEx");
		if (metaProperty2 != null)
		{
			if (metaProperty2.IsNameIndexer)
			{
				if (rowName == null)
				{
					return false;
				}
				rowPosition = GetSheetNamedRowPosition(readerController, (VisSectionIndices)metaProperty.Index, rowName, metaProperty2);
			}
			else
			{
				rowPosition = GetSheetIndexedRowPosition(sectionNode, metaProperty2, hasIndex, index);
			}
			rowNode = sectionNode.EnsureNodeAtPosition(rowPosition, metaProperty2.MetaTypeId, rowName);
			return true;
		}
		return false;
	}

	private static void SetVObjectName(VObject vobject, string name, ILookupTable nameTable, out bool duplicatedName)
	{
		duplicatedName = false;
		if (name != null)
		{
			if (nameTable != null && nameTable.ContainsKey(name))
			{
				duplicatedName = true;
				name = ((vobject.DisplayName == null || nameTable.ContainsKey(vobject.DisplayName)) ? null : vobject.DisplayName);
			}
			if (name != null)
			{
				vobject.Name = name;
			}
		}
	}
}
