using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal sealed class MetroHandler
{
	public const string CommentsRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/comments";

	private const string DocumentAppRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties";

	private const string DocumentCoreRelationshipType = "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties";

	private const string DocumentCustomRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties";

	private const string DocumentRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/document";

	private const string MacroDocumentContentType = "application/vnd.ms-visio.drawing.macroEnabled.main+xml";

	private const string MastersRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/masters";

	private const string PagesRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/pages";

	private const string DataConnectionsRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/connections";

	private const string DataRecordsetsRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/recordsets";

	private const string VbaProjectRelationshipType = "http://schemas.microsoft.com/office/2006/relationships/vbaProject";

	private const string ExtensionsRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/extensions";

	private const string ThemeRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme";

	private const string DocumentContentType = "application/vnd.ms-visio.drawing.main+xml";

	private const string MastersContentType = "application/vnd.ms-visio.masters+xml";

	private const string PagesContentType = "application/vnd.ms-visio.pages+xml";

	private const string DocumentCoreContentType = "application/vnd.openxmlformats-package.core-properties+xml";

	private const string DocumentAppContentType = "application/vnd.openxmlformats-officedocument.extended-properties+xml";

	private const string DocumentCustomContentType = "application/vnd.openxmlformats-officedocument.custom-properties+xml";

	private const string PageContentType = "application/vnd.ms-visio.page+xml";

	private const string CommentsContentType = "application/vnd.ms-visio.comments+xml";

	private const string ConnectionsContentType = "application/vnd.ms-visio.connections+xml";

	private const string DataRecordsetsContentType = "application/vnd.ms-visio.recordsets+xml";

	private const string ExtensionsContentType = "application/vnd.ms-visio.extensions+xml";

	private const string ThemeContentType = "application/vnd.openxmlformats-officedocument.theme+xml";

	private const string CoreRootElementName = "cp:coreProperties";

	private const string AppOrCustomRootElementName = "Properties";

	private const string ServerExtensionVsdx = ".vsdx";

	public static readonly Uri CommentsPartUri = new Uri("/visio/comments.xml", UriKind.Relative);

	public static readonly string MasterContentType = "application/vnd.ms-visio.master+xml";

	public static readonly string MasterRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/master";

	public static readonly string PageRelationshipType = "http://schemas.microsoft.com/visio/2010/relationships/page";

	public static void LoadDocument(Stream stream, Document document)
	{
		Logger.Current.LogMessageTag(1435860u, LogCategory.FileHandler, LogTraceLevel.Verbose, "Begin load document {0}", document.Info.Url);
		using (Package package = Package.Open(stream))
		{
			Document.Current = document;
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
				LoadDocumentCore(package, document, loadAllPages: true);
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
		}
		Logger.Current.LogMessageTag(1435861u, LogCategory.FileHandler, LogTraceLevel.Verbose, "End load document {0}", document.Info.Url);
	}

	public static void SaveDocument(Document document, string filePath)
	{
		DomSerializer.SaveDOMToFile(document, filePath);
	}

	public static Document LoadDocumentSlim(string etag, string fileLocation, Package package)
	{
		Logger.Current.LogMessageTag(1435862u, LogCategory.FileHandler, LogTraceLevel.Medium, "MetroHanlder.LoadDocumentSlim('{0}')", fileLocation);
		Document document = (Document.Current = Document.Create(etag));
		document.Info.Url = fileLocation;
		LoadDocumentCore(package, document, loadAllPages: false);
		Logger.Current.LogMessageTag(23651744u, LogCategory.FileHandler, LogTraceLevel.Medium, "MetroHanlder.LoadDocumentSlim complete");
		return document;
	}

	public static void LoadMaster(Package package, Master master)
	{
		Logger.Current.LogMessageTag(1435863u, LogCategory.FileHandler, LogTraceLevel.Verbose, "Load Master {0} of file '{1}'", master.ID, master.OwnerDocument.Info.Url);
		if (!object.ReferenceEquals(master.Shapes, ShapeContainer.Empty))
		{
			return;
		}
		string message;
		if (master.ETag == null)
		{
			message = string.Format(CultureInfo.InvariantCulture, "Failed to load the page sheet of Master '{0}' in 'Masters.xml' part of file '{1}'", new object[2]
			{
				master.Name,
				master.OwnerDocument.Info.Url
			});
			XmlLoadUtility.OnMetroPartLoadError(null, message, optionalPart: false);
			return;
		}
		Document.Current = master.OwnerDocument;
		Uri uniqueMetroPartUriFromRelationshipType = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(package, "http://schemas.microsoft.com/visio/2010/relationships/document");
		PackagePart part = package.GetPart(uniqueMetroPartUriFromRelationshipType);
		Uri uniqueMetroPartUriFromRelationshipType2 = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(part, "http://schemas.microsoft.com/visio/2010/relationships/masters");
		PackagePart part2 = package.GetPart(uniqueMetroPartUriFromRelationshipType2);
		PackageRelationshipCollection relationships = part2.GetRelationships();
		foreach (PackageRelationship item in relationships)
		{
			if (string.Compare(item.Id, master.ETag, StringComparison.Ordinal) == 0)
			{
				Uri targetUri = PackUriHelper.ResolvePartUri(part2.Uri, item.TargetUri);
				ResolveMetroPart(new MetroPartInfo(master.OwnerDocument, package, MasterContentType, null, targetUri), out var vsdxPart);
				if (vsdxPart != null)
				{
					LoadXmlPart(vsdxPart, master, optionalPart: false);
					return;
				}
			}
		}
		message = string.Format(CultureInfo.InvariantCulture, XmlLoadUtility.MetroPartNotFoundErrorFormat, new object[3]
		{
			"master '" + master.Name + "'",
			master.OwnerDocument.Info.Url,
			"none"
		});
		XmlLoadUtility.OnMetroPartLoadError(null, message, optionalPart: false);
	}

	public static void LoadPage(Package package, Page page)
	{
		Logger.Current.LogMessageTag(1435864u, LogCategory.FileHandler, LogTraceLevel.Medium, "Load page {0} of file '{1}'", page.ID, page.OwnerDocument.Info.Url);
		if (!object.ReferenceEquals(page.Shapes, ShapeContainer.Empty))
		{
			return;
		}
		if (page.ETag == null)
		{
			page.Shapes = new ShapeContainer();
		}
		else
		{
			if (!ShouldLoadPageContent(page))
			{
				return;
			}
			Document.Current = page.OwnerDocument;
			Uri uniqueMetroPartUriFromRelationshipType = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(package, "http://schemas.microsoft.com/visio/2010/relationships/document");
			PackagePart part = package.GetPart(uniqueMetroPartUriFromRelationshipType);
			Uri uniqueMetroPartUriFromRelationshipType2 = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(part, "http://schemas.microsoft.com/visio/2010/relationships/pages");
			PackagePart part2 = package.GetPart(uniqueMetroPartUriFromRelationshipType2);
			PackageRelationshipCollection relationships = part2.GetRelationships();
			foreach (PackageRelationship item in relationships)
			{
				if (string.Compare(item.Id, page.ETag, StringComparison.Ordinal) == 0)
				{
					Uri targetUri = PackUriHelper.ResolvePartUri(part2.Uri, item.TargetUri);
					ResolveMetroPart(new MetroPartInfo(page.OwnerDocument, package, "application/vnd.ms-visio.page+xml", null, targetUri), out var vsdxPart);
					if (vsdxPart != null)
					{
						LoadXmlPart(vsdxPart, page, optionalPart: false);
						return;
					}
				}
			}
			string message = string.Format(CultureInfo.InvariantCulture, XmlLoadUtility.MetroPartNotFoundErrorFormat, new object[3]
			{
				"page '" + page.Name + "'",
				page.OwnerDocument.Info.Url,
				"none"
			});
			XmlLoadUtility.OnMetroPartLoadError(null, message, optionalPart: false);
		}
	}

	public static void ResolveMetroParts(MetroPartInfo info, out List<VsdxMetroPart> vsdxParts)
	{
		vsdxParts = new List<VsdxMetroPart>();
		try
		{
			List<Uri> metroPartUrisFromRelationshipType = XmlLoadUtility.GetMetroPartUrisFromRelationshipType(info.PackageOrParentPart, info.RelationshipType);
			for (int i = 0; i < metroPartUrisFromRelationshipType.Count; i = checked(i + 1))
			{
				if (info.TargetUri == null)
				{
					info.TargetUri = metroPartUrisFromRelationshipType[i];
				}
				if (!GetMetroPart(ref info, out var part))
				{
					break;
				}
				vsdxParts.Add(new VsdxMetroPart(part, info.MastersOrPagesPart));
				info.TargetUri = null;
			}
		}
		catch (ArgumentException exception)
		{
			OnMetroPartRetrieveError(exception, info);
		}
		catch (UriFormatException exception2)
		{
			OnMetroPartRetrieveError(exception2, info);
		}
		catch (InvalidOperationException exception3)
		{
			OnMetroPartRetrieveError(exception3, info);
		}
		catch (IOException exception4)
		{
			OnMetroPartRetrieveError(exception4, info);
		}
	}

	private static bool GetMetroPart(ref MetroPartInfo info, out PackagePart part)
	{
		Package package = ((!(info.PackageOrParentPart is PackagePart packagePart)) ? ((Package)info.PackageOrParentPart) : packagePart.Package);
		if (info.OptionalPart && (info.TargetUri == null || !package.PartExists(info.TargetUri)))
		{
			part = null;
			return false;
		}
		part = package.GetPart(info.TargetUri);
		XmlLoadUtility.ValidateMetroPartContentType(info.Document, part, info.ContentType, info.IsDocumentPart);
		return true;
	}

	public static void ResolveMetroPart(MetroPartInfo info, out VsdxMetroPart vsdxPart)
	{
		vsdxPart = null;
		try
		{
			if (info.TargetUri == null)
			{
				info.TargetUri = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(info.PackageOrParentPart, info.RelationshipType);
			}
			if (GetMetroPart(ref info, out var part))
			{
				vsdxPart = new VsdxMetroPart(part, info.MastersOrPagesPart);
			}
		}
		catch (ArgumentException exception)
		{
			OnMetroPartRetrieveError(exception, info);
		}
		catch (UriFormatException exception2)
		{
			OnMetroPartRetrieveError(exception2, info);
		}
		catch (InvalidOperationException exception3)
		{
			OnMetroPartRetrieveError(exception3, info);
		}
		catch (IOException exception4)
		{
			OnMetroPartRetrieveError(exception4, info);
		}
	}

	public static void LoadXmlPart(VsdxMetroPart vsdxPart, VObject root, bool optionalPart)
	{
		XmlReaderController xmlReaderController = null;
		try
		{
			xmlReaderController = new XmlReaderController(vsdxPart, root);
			DateTime utcNow = DateTime.UtcNow;
			Logger.Current.LogMessageTag(1435865u, LogCategory.FileHandler, LogTraceLevel.Verbose, "Begin loading metro part '{0}' of file '{1}'", vsdxPart.Part.Uri.OriginalString, root.OwnerDocument.Info.Url);
			XmlLoadMain.LoadChildElements(vsdxPart.TargetModel, xmlReaderController);
			Logger.Current.LogMessageTag(1435866u, LogCategory.FileHandler, LogTraceLevel.Verbose, "End loading metro part '{0}' of file '{1}'", vsdxPart.Part.Uri.OriginalString, root.OwnerDocument.Info.Url);
			TimeSpan timeSpan = DateTime.UtcNow - utcNow;
			Logger.Current.LogMessageTag(23651745u, LogCategory.FileHandler, LogTraceLevel.Medium, "Time taken to load metro part '{0}' is {1} ms", vsdxPart.Part.Uri.OriginalString, timeSpan.TotalMilliseconds);
		}
		catch (VsdxFileParseException ex)
		{
			if (optionalPart)
			{
				Logger.Current.LogMessageTag(1435867u, LogCategory.FileHandler, LogTraceLevel.Medium, ex.Message);
				return;
			}
			Logger.Current.LogMessageTag(1435868u, LogCategory.FileHandler, LogTraceLevel.High, ex.Message);
			throw;
		}
		catch (Exception ex2)
		{
			string message = string.Format(CultureInfo.InvariantCulture, XmlLoadUtility.FileParsingErrorFormat, new object[2]
			{
				XmlLoadUtility.BuildFileParsePositionString(xmlReaderController),
				ex2.Message
			});
			XmlLoadUtility.OnMetroPartLoadError(ex2, message, optionalPart);
		}
		finally
		{
			xmlReaderController?.Close();
			vsdxPart.Close();
		}
	}

	private static void LoadDocumentCore(Package package, Document document, bool loadAllPages)
	{
		LoadDocumentProperties(document, package);
		string contentType = (document.Info.Url.EndsWith(".vsdx", StringComparison.OrdinalIgnoreCase) ? "application/vnd.ms-visio.drawing.main+xml" : "application/vnd.ms-visio.drawing.macroEnabled.main+xml");
		ResolveMetroPart(new MetroPartInfo(document, package, contentType, "http://schemas.microsoft.com/visio/2010/relationships/document", null, mastersOrPagesPart: false, optionalPart: false, isDocumentPart: true), out var vsdxPart);
		VsdxMetroPart vsdxPart2 = null;
		ResolveMetroPart(new MetroPartInfo(document, vsdxPart.Part, "application/vnd.ms-visio.extensions+xml", "http://schemas.microsoft.com/visio/2010/relationships/extensions", null, mastersOrPagesPart: true, optionalPart: true), out vsdxPart2);
		if (vsdxPart2 != null)
		{
			LoadXmlPart(vsdxPart2, document, optionalPart: true);
		}
		List<VsdxMetroPart> vsdxParts = null;
		ResolveMetroParts(new MetroPartInfo(document, vsdxPart.Part, "application/vnd.openxmlformats-officedocument.theme+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme", null, mastersOrPagesPart: false, optionalPart: true), out vsdxParts);
		if (vsdxParts.Count == 0)
		{
			document.SchemeManager.PrepareBuiltInSchemes();
		}
		else
		{
			for (int i = 0; i < vsdxParts.Count; i = checked(i + 1))
			{
				LoadXmlPart(vsdxParts[i], document, optionalPart: true);
			}
		}
		List<long> publishedForegoundPageIds = new List<long>();
		List<long> refreshableDataIds = new List<long>();
		vsdxPart.PublishedForegoundPageIds = publishedForegoundPageIds;
		vsdxPart.RefreshableDataIds = refreshableDataIds;
		LoadXmlPart(vsdxPart, document, optionalPart: false);
		if (HasVbaProject(document, vsdxPart.Part))
		{
			document.Info.AddUnsupportFeature(UnsupportedFeatures.Macro);
		}
		if (vsdxPart.NoPublishedForegroundPage)
		{
			return;
		}
		VsdxMetroPart vsdxPart3 = null;
		ResolveMetroPart(new MetroPartInfo(document, vsdxPart.Part, "application/vnd.ms-visio.masters+xml", "http://schemas.microsoft.com/visio/2010/relationships/masters", null, mastersOrPagesPart: true, optionalPart: true), out vsdxPart3);
		if (vsdxPart3 != null)
		{
			LoadXmlPart(vsdxPart3, document, optionalPart: true);
		}
		if (vsdxPart3 != null)
		{
			foreach (KeyValuePair<VObject, Uri> item in vsdxPart3.MasterOrPageToPartUriMap)
			{
				Master master = (Master)item.Key;
				if (master.IsUseFunctionReferenceType)
				{
					ResolveMetroPart(new MetroPartInfo(document, vsdxPart.Part, MasterContentType, null, item.Value), out var vsdxPart4);
					LoadXmlPart(vsdxPart4, master, optionalPart: false);
				}
			}
		}
		ResolveMetroPart(new MetroPartInfo(document, vsdxPart.Part, "application/vnd.ms-visio.pages+xml", "http://schemas.microsoft.com/visio/2010/relationships/pages", null, mastersOrPagesPart: true), out var vsdxPart5);
		vsdxPart5.PublishedForegoundPageIds = publishedForegoundPageIds;
		LoadXmlPart(vsdxPart5, document, optionalPart: false);
		if (loadAllPages)
		{
			foreach (KeyValuePair<VObject, Uri> item2 in vsdxPart5.MasterOrPageToPartUriMap)
			{
				Page page = (Page)item2.Key;
				if (ShouldLoadPageContent(page))
				{
					ResolveMetroPart(new MetroPartInfo(document, vsdxPart.Part, "application/vnd.ms-visio.page+xml", null, item2.Value), out var vsdxPart6);
					LoadXmlPart(vsdxPart6, (Page)item2.Key, optionalPart: false);
				}
			}
		}
		if (!vsdxPart.NoRefreshableData)
		{
			ResolveMetroPart(new MetroPartInfo(document, vsdxPart.Part, "application/vnd.ms-visio.connections+xml", "http://schemas.microsoft.com/visio/2010/relationships/connections", null, mastersOrPagesPart: false, optionalPart: true), out var vsdxPart7);
			if (vsdxPart7 != null)
			{
				LoadXmlPart(vsdxPart7, document, optionalPart: true);
			}
			ResolveMetroPart(new MetroPartInfo(document, vsdxPart.Part, "application/vnd.ms-visio.recordsets+xml", "http://schemas.microsoft.com/visio/2010/relationships/recordsets", null, mastersOrPagesPart: false, optionalPart: true), out var vsdxPart8);
			if (vsdxPart8 != null)
			{
				vsdxPart8.RefreshableDataIds = refreshableDataIds;
				LoadXmlPart(vsdxPart8, document, optionalPart: true);
			}
		}
	}

	private static void LoadDocumentProperties(Document document, Package package)
	{
		XmlLoadUtility.LoadDocumentProperties(document, package, "application/vnd.openxmlformats-package.core-properties+xml", "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties", "cp:coreProperties", DocumentPropPartType.Core);
		XmlLoadUtility.LoadDocumentProperties(document, package, "application/vnd.openxmlformats-officedocument.extended-properties+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties", "Properties", DocumentPropPartType.App);
		XmlLoadUtility.LoadDocumentProperties(document, package, "application/vnd.openxmlformats-officedocument.custom-properties+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties", "Properties", DocumentPropPartType.Custom);
	}

	public static CommentManager LoadCommentsPart(string etag, Package package, Document document, string documentPath)
	{
		Uri uniqueMetroPartUriFromRelationshipType = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(package, "http://schemas.microsoft.com/visio/2010/relationships/document");
		if (document == null)
		{
			document = Document.Create(0L);
			document.Info.Url = documentPath;
		}
		CommentManager commentManager = new CommentManager(etag);
		try
		{
			PackagePart part = package.GetPart(uniqueMetroPartUriFromRelationshipType);
			ResolveMetroPart(new MetroPartInfo(document, part, "application/vnd.ms-visio.comments+xml", "http://schemas.microsoft.com/visio/2010/relationships/comments", null, mastersOrPagesPart: false, optionalPart: true), out var vsdxPart);
			if (vsdxPart != null)
			{
				vsdxPart.TargetModel = commentManager;
				LoadXmlPart(vsdxPart, document, optionalPart: true);
			}
			CommentManager result = commentManager;
			commentManager = null;
			return result;
		}
		finally
		{
			commentManager?.Dispose();
		}
	}

	public static void SaveCommentsPart(CommentManager manager, Package package)
	{
		Uri uniqueMetroPartUriFromRelationshipType = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(package, "http://schemas.microsoft.com/visio/2010/relationships/document");
		PackagePart part = package.GetPart(uniqueMetroPartUriFromRelationshipType);
		Uri uniqueMetroPartUriFromRelationshipType2 = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(part, "http://schemas.microsoft.com/visio/2010/relationships/comments");
		bool flag = uniqueMetroPartUriFromRelationshipType2 != null && package.PartExists(uniqueMetroPartUriFromRelationshipType2);
		if (manager.HasAnyComments())
		{
			PackagePart packagePart;
			if (flag)
			{
				packagePart = package.GetPart(uniqueMetroPartUriFromRelationshipType2);
			}
			else
			{
				part.CreateRelationship(CommentsPartUri, TargetMode.Internal, "http://schemas.microsoft.com/visio/2010/relationships/comments");
				packagePart = package.CreatePart(CommentsPartUri, "application/vnd.ms-visio.comments+xml", CompressionOption.Maximum);
			}
			Stream stream = packagePart.GetStream(FileMode.Create, FileAccess.Write);
			try
			{
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Indent = true;
				xmlWriterSettings.CloseOutput = true;
				using XmlWriter writer = XmlWriter.Create(stream, xmlWriterSettings);
				stream = null;
				SaveCommentingData(manager, writer);
				return;
			}
			finally
			{
				stream?.Dispose();
			}
		}
		if (flag)
		{
			package.DeletePart(CommentsPartUri);
		}
	}

	public static string SaveCommentsPartToString(CommentManager manager)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (manager.HasAnyComments())
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			using XmlWriter writer = XmlWriter.Create(stringBuilder, xmlWriterSettings);
			SaveCommentingData(manager, writer);
		}
		return stringBuilder.ToString();
	}

	public static void SaveCommentingData(CommentManager manager, XmlWriter writer)
	{
		if (manager.HasAnyComments())
		{
			writer.WriteStartElement("Comments", "http://schemas.microsoft.com/office/visio/2012/main");
			writer.WriteAttributeString("xml", "space", null, "preserve");
			writer.WriteStartElement("AuthorList", "http://schemas.microsoft.com/office/visio/2012/main");
			manager.IterateAuthors(delegate(Author author)
			{
				SaveAuthorEntry(author, writer);
			});
			writer.WriteEndElement();
			writer.WriteStartElement("CommentList", "http://schemas.microsoft.com/office/visio/2012/main");
			manager.IterateComments(delegate(Comment comment)
			{
				SaveCommentEntry(comment, writer);
			});
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}

	public static void SaveAuthorEntry(Author author, XmlWriter writer)
	{
		writer.WriteStartElement("AuthorEntry", "http://schemas.microsoft.com/office/visio/2012/main");
		SaveAttributeIfNotEmpty(writer, "Name", author.FriendlyName);
		SaveAttributeIfNotEmpty(writer, "Initials", author.Initials);
		SaveAttributeIfNotEmpty(writer, "SIP", author.SIPAddress);
		SaveAttributeIfNotEmpty(writer, "SMTP", author.SMTPAddress);
		SaveAttributeIfNotEmpty(writer, "ResolutionID", author.ResolutionID);
		SaveAttributeIfNotEmpty(writer, "ID", author.AuthorID.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
	}

	public static void SaveCommentEntry(Comment comment, XmlWriter writer)
	{
		writer.WriteStartElement("CommentEntry", "http://schemas.microsoft.com/office/visio/2012/main");
		writer.WriteAttributeString("AuthorID", comment.AuthorID.ToString(CultureInfo.InvariantCulture));
		writer.WriteAttributeString("PageID", comment.PageID.ToString(CultureInfo.InvariantCulture));
		long shapeID = comment.ShapeID;
		if (shapeID > 0)
		{
			writer.WriteAttributeString("ShapeID", shapeID.ToString(CultureInfo.InvariantCulture));
		}
		writer.WriteAttributeString("Date", comment.CreationDate.ToString("s", CultureInfo.InvariantCulture));
		writer.WriteAttributeString("EditDate", comment.ModifiedDate.ToString("s", CultureInfo.InvariantCulture));
		if (comment.Completed)
		{
			writer.WriteAttributeString("Done", "1");
		}
		writer.WriteAttributeString("CommentID", comment.CommentID.ToString(CultureInfo.InvariantCulture));
		writer.WriteString(comment.CommentPlainText);
		writer.WriteEndElement();
	}

	private static void SaveAttributeIfNotEmpty(XmlWriter writer, string attributeName, string value)
	{
		if (!string.IsNullOrEmpty(attributeName) && !string.IsNullOrEmpty(value))
		{
			writer.WriteAttributeString(attributeName, value);
		}
	}

	private static void OnMetroPartRetrieveError(Exception exception, MetroPartInfo info)
	{
		string message = string.Format(CultureInfo.InvariantCulture, XmlLoadUtility.MetroPartNotFoundErrorFormat, new object[3]
		{
			info.TargetUri,
			info.Document.Info.Url,
			exception.Message
		});
		XmlLoadUtility.OnMetroPartLoadError(exception, message, info.OptionalPart);
	}

	private static bool HasVbaProject(Document document, PackagePart documentPart)
	{
		try
		{
			Uri uniqueMetroPartUriFromRelationshipType = XmlLoadUtility.GetUniqueMetroPartUriFromRelationshipType(documentPart, "http://schemas.microsoft.com/office/2006/relationships/vbaProject");
			if (uniqueMetroPartUriFromRelationshipType != null)
			{
				return documentPart.Package.PartExists(uniqueMetroPartUriFromRelationshipType);
			}
		}
		catch (Exception ex)
		{
			Logger.Current.LogMessageTag(1435869u, LogCategory.FileHandler, LogTraceLevel.Medium, "Failed to check VBAProject in the file {0} with exception: {1}", document.Info.Url, ex.Message);
			return false;
		}
		return false;
	}

	private static bool ShouldLoadPageContent(Page page)
	{
		if (!page.IsBackground)
		{
			if (page.IsPublished)
			{
				return page.Visible;
			}
			return false;
		}
		return true;
	}
}
