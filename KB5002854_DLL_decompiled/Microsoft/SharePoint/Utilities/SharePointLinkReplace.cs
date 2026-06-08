using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.Cab;

namespace Microsoft.SharePoint.Utilities;

[Guid("0C62AD30-C217-437e-8309-BBC16724A8F4")]
internal class SharePointLinkReplace : SPPersistedObject
{
	private enum OperationLevel
	{
		WebApplication,
		ContentDatabase,
		SiteCollection,
		File
	}

	internal static class Manifest
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition";

		internal const string Prefix = "xsf";
	}

	internal static class ManifestExtensions
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions";

		internal const string Prefix = "xsf2";
	}

	internal static class ManifestExtensions3
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions";

		internal const string Prefix = "xsf3";
	}

	internal static class UDC
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/udc";

		internal const string Prefix = "udc";
	}

	private sealed class Entry
	{
		public bool _fIsUrl;

		public string _entryXPath;

		public Entry(bool fIsUrl, string entryXPath)
		{
			_fIsUrl = fIsUrl;
			_entryXPath = entryXPath;
		}
	}

	[Serializable]
	public class IRMException : ApplicationException
	{
		public IRMException()
		{
		}

		protected IRMException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}

	[Serializable]
	public class LinkReplaceException : ApplicationException
	{
		public LinkReplaceException()
		{
		}

		public LinkReplaceException(string message)
			: base(message)
		{
		}

		protected LinkReplaceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}

	private sealed class CabinetCreatorHelper : ICabinetCreateStreamContext
	{
		private Stream _newCabStream;

		private Stream _newManifestStream;

		private Stream _originalCabStream;

		private Dictionary<string, CabinetFileInfo> _cabFilesInfo;

		private CabinetExtractor _cabinetExtractor;

		internal CabinetCreatorHelper(Stream newCabStream, Stream newManifestStream, Stream originalCabStream, Dictionary<string, CabinetFileInfo> cabFilesInfo, CabinetExtractor cabinetExtractor)
		{
			_newCabStream = newCabStream;
			_newManifestStream = newManifestStream;
			_originalCabStream = originalCabStream;
			_cabFilesInfo = cabFilesInfo;
			_cabinetExtractor = cabinetExtractor;
		}

		public string GetCabinetName(int cabinetNumber)
		{
			return string.Empty;
		}

		public Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName)
		{
			return _newCabStream;
		}

		public void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream)
		{
			if (_newCabStream != null)
			{
				_newCabStream.Flush();
			}
		}

		public Stream OpenFileReadStream(string name, out FileAttributes attributes, out DateTime lastWriteTime)
		{
			CabinetFileInfo cabinetFileInfo = _cabFilesInfo[name];
			attributes = cabinetFileInfo.Attributes;
			lastWriteTime = cabinetFileInfo.LastWriteTime;
			if (string.Compare(name, "manifest.xsf", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return _newManifestStream;
			}
			return _cabinetExtractor.Extract(_originalCabStream, name);
		}

		public void CloseFileReadStream(string path, Stream stream)
		{
		}
	}

	private const string ManifestFileName = "manifest.xsf";

	private const string SolutionFormatVersionCheckValue = "4.0.0.0";

	private const string BaseUrl = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:baseUrl/@relativeUrlBase";

	private const string FilePropTempUri = "LinkReplaceTemporaryUri";

	private const string FilePropPermUri = "LinkReplacePermanentUri";

	private static readonly ULSCat UlsCategory = ULSCat.msoulscat_WSS_General;

	[Persisted]
	private Uri _findUri;

	[Persisted]
	private Uri _replaceUri;

	[Persisted]
	private bool _scan;

	private Dictionary<string, string> _processedXsnList;

	[Persisted]
	private OperationLevel _level;

	private SPWebApplication _contextWebApp;

	[Persisted]
	private Guid _target = Guid.Empty;

	private static Entry[] XSFEntryNeedtoFix = new Entry[27]
	{
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataAdapters/xsf:davAdapter/xsf:folderURL/@value"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:sharepointListAdapter/@siteUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:sharepointListAdapterRW/@siteUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:query/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:query/xsf:webServiceAdapter/@wsdlUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:query/xsf:sharepointListAdapterRW/@siteUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:submit/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:submit/xsf:webServiceAdapter/@wsdlUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:submit/xsf:davAdapter/xsf:folderURL/@value"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataAdapters/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataAdapters/xsf:webServiceAdapter/@wsdlUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:webServiceAdapter/xsf:operation/@serviceUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:webServiceAdapter/@wsdlUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:webServiceAdapterExtension/xsf2:connectoid/@siteCollection"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:useHttpHandlerExtension/xsf2:connectoid/@siteCollection"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterExtension/xsf2:connectoid/@siteCollection"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:davAdapterExtension/xsf2:connectoid/@siteCollection"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:xmlFileAdapterExtension/xsf2:connectoid/@siteCollection"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:adoAdapterExtension/xsf2:connectoid/@siteCollection"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:submit/xsf:useHttpHandler/@href"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:dataObjects/xsf:dataObject/xsf:query/xsf:xmlFileAdapter/@fileUrl"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:taskpane/@href"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:ruleSets/xsf:ruleSet/xsf:rule/xsf:openNewDocumentAction/@solutionURI"),
		new Entry(fIsUrl: false, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:webServiceAdapterExtension/@queryKey"),
		new Entry(fIsUrl: false, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterExtension/@queryKey"),
		new Entry(fIsUrl: false, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:xmlFileAdapterExtension/@queryKey"),
		new Entry(fIsUrl: true, "/xsf:xDocumentClass/xsf:extensions/xsf:extention[@name='SolutionMode']/xsf3:solutionMode/@originalPublishUrl")
	};

	private static Entry[] UDCEntryNeedtoFix = new Entry[7]
	{
		new Entry(fIsUrl: true, "/udc:DataSource/udc:ConnectionInfo/udc:WsdlUrl"),
		new Entry(fIsUrl: true, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ServiceUrl"),
		new Entry(fIsUrl: true, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl"),
		new Entry(fIsUrl: true, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query"),
		new Entry(fIsUrl: true, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:Submit"),
		new Entry(fIsUrl: true, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName"),
		new Entry(fIsUrl: true, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:WebUrl")
	};

	internal bool Scan
	{
		get
		{
			return _scan;
		}
		set
		{
			_scan = value;
		}
	}

	public SharePointLinkReplace()
		: this(null, null)
	{
	}

	public SharePointLinkReplace(Uri findUrl, Uri replaceUrl)
		: base("LinkReplace", SPFarm.Local)
	{
		_findUri = findUrl;
		_replaceUri = replaceUrl;
	}

	internal void StartTimerJob(SPWebApplication webApp)
	{
		if (webApp == null)
		{
			throw new ArgumentNullException();
		}
		_level = OperationLevel.WebApplication;
		_contextWebApp = webApp;
		StartTimerInternal();
	}

	internal void StartTimerJob(SPContentDatabase contentDB)
	{
		if (contentDB == null)
		{
			throw new ArgumentNullException();
		}
		_level = OperationLevel.ContentDatabase;
		_target = contentDB.Id;
		_contextWebApp = contentDB.WebApplication;
		StartTimerInternal();
	}

	internal void StartTimerJob(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException();
		}
		_level = OperationLevel.SiteCollection;
		_target = site.ID;
		_contextWebApp = site.WebApplication;
		StartTimerInternal();
	}

	private void StartTimerInternal()
	{
		string text = SPResource.GetString("LinkReplaceTimerJobName");
		IEnumerator<SPJobDefinition> enumerator = _contextWebApp.JobDefinitions.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(946697314u, UlsCategory, ULSTraceLevel.Medium, "Cannot perform the action request because an existing Form Library URL Repair timer job is still running. You can manage timer jobs from Central Administration or by using SPTimerJob cmdlets.");
				throw new LinkReplaceException("Cannot perform the action request because an existing Form Library URL Repair timer job is still running. You can manage timer jobs from Central Administration or by using SPTimerJob cmdlets.");
			}
		}
		SharePointLinkReplace sharePointLinkReplace = (SharePointLinkReplace)SPFarm.Local.GetObject("LinkReplace", SPFarm.Local.Id, Type.GetType(TypeName));
		if (sharePointLinkReplace != null)
		{
			sharePointLinkReplace.Delete();
		}
		Update();
		LinkReplaceTimerJob linkReplaceTimerJob = new LinkReplaceTimerJob(text, _contextWebApp, base.Id);
		linkReplaceTimerJob.Schedule = new SPOneTimeSchedule(DateTime.Now);
		if (_scan)
		{
			ULS.SendTraceTag(946697315u, UlsCategory, ULSTraceLevel.Medium, "Form Library URL Repair Tool running in SCAN mode - no files will be modified. Finding instances of {0} that would be replaced with {1}.", _findUri.ToString(), _replaceUri.ToString());
		}
		else
		{
			ULS.SendTraceTag(946697316u, UlsCategory, ULSTraceLevel.Medium, "Form Library URL Repair Tool running in FIX mode - updating all instances of {0} to {1}.", _findUri.ToString(), _replaceUri.ToString());
		}
		linkReplaceTimerJob.Update();
	}

	internal bool ShouldSkipContentDatabase(SPContentDatabase contentDB)
	{
		if (_level switch
		{
			OperationLevel.WebApplication => contentDB, 
			OperationLevel.ContentDatabase => (SPContentDatabase)SPFarm.Local.GetObject(_target), 
			OperationLevel.SiteCollection => new SPSite(_target).ContentDatabase, 
			_ => null, 
		} == contentDB)
		{
			return false;
		}
		return true;
	}

	internal bool ShouldSkipSite(SPSite site)
	{
		if (site.WebApplication.IsAdministrationWebApplication)
		{
			return true;
		}
		if (ShouldSkipContentDatabase(site.ContentDatabase))
		{
			return true;
		}
		if (_level == OperationLevel.SiteCollection && site.ID != _target)
		{
			return true;
		}
		return false;
	}

	internal bool DoReplaceInternal(SPSite site)
	{
		ULS.SendTraceTag(946697271u, UlsCategory, ULSTraceLevel.Medium, "Processing site collection {0}", site.Url);
		_processedXsnList = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (SPWeb allWeb in site.AllWebs)
		{
			using (allWeb)
			{
				try
				{
					ProcessWeb(allWeb);
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(1651270195u, UlsCategory, ULSTraceLevel.Medium, "Skipping web {0} due to insufficient permissions.", allWeb.Url);
				}
			}
		}
		return true;
	}

	private void ProcessWeb(SPWeb web)
	{
		ULS.SendTraceTag(1651270196u, UlsCategory, ULSTraceLevel.Medium, "Processing site {0}", web.Url);
		foreach (SPList list in web.Lists)
		{
			FixList(list);
			foreach (SPContentType contentType3 in list.ContentTypes)
			{
				FixContentType(contentType3);
			}
		}
		foreach (SPContentType contentType4 in web.ContentTypes)
		{
			FixContentType(contentType4);
		}
	}

	internal void FixList(SPList list)
	{
		try
		{
			if (list.BaseTemplate == SPListTemplateType.XMLForm || list.BaseTemplate == SPListTemplateType.DocumentLibrary)
			{
				string documentTemplateUrl = ((SPDocumentLibrary)list).DocumentTemplateUrl;
				if (documentTemplateUrl != null && documentTemplateUrl.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
				{
					SPFile file = list.ParentWeb.GetFile(documentTemplateUrl);
					FixXSNFile(file);
				}
			}
			else
			{
				if (list.BaseTemplate != SPListTemplateType.DataConnectionLibrary)
				{
					return;
				}
				Stack stack = new Stack();
				stack.Push(list.RootFolder);
				while (stack.Count > 0)
				{
					SPFolder sPFolder = (SPFolder)stack.Pop();
					foreach (SPFolder subFolder in sPFolder.SubFolders)
					{
						stack.Push(subFolder);
					}
					foreach (SPFile file2 in sPFolder.Files)
					{
						if (string.Compare(Path.GetExtension(file2.Url), ".aspx", StringComparison.OrdinalIgnoreCase) != 0)
						{
							FixUDCFile(file2);
						}
					}
				}
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(946697317u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex.Message);
		}
	}

	private void FixXSNFile(SPFile fileTemplate)
	{
		string text = null;
		try
		{
			if (fileTemplate == null || !fileTemplate.Url.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase) || fileTemplate.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
			{
				return;
			}
			text = SPUtility.ConcatUrls(fileTemplate.ParentFolder.ParentWeb.Url, fileTemplate.Url);
			if (_processedXsnList.ContainsKey(text))
			{
				return;
			}
			ULS.SendTraceTag(946697318u, UlsCategory, ULSTraceLevel.Medium, "Processing form template {0}", text);
			byte[] array = fileTemplate.OpenBinary();
			if (BinaryHasDigitalSig(array))
			{
				ULS.SendTraceTag(946697320u, UlsCategory, ULSTraceLevel.Medium, "Skipping signed form template {0}", text);
				return;
			}
			byte[] array2 = null;
			bool fChanged = false;
			string empty = string.Empty;
			empty = fileTemplate.ServerRelativeUrl;
			try
			{
				array2 = FixXSNBinary(array, empty, ref fChanged);
			}
			catch (IRMException)
			{
				ULS.SendTraceTag(946697322u, UlsCategory, ULSTraceLevel.Medium, "The following form template is protected by using Information Rights Management and will be skipped: {0}", text);
				return;
			}
			if (fChanged && !_scan)
			{
				try
				{
					fileTemplate.SaveBinary(array2);
				}
				catch (SPException ex2)
				{
					ULS.SendTraceTag(946697325u, UlsCategory, ULSTraceLevel.Unexpected, "The following form template could not be updated: {0}. The system returned the following error: {1}", text, ex2.Message);
				}
			}
		}
		catch (IOException ex3)
		{
			ULS.SendTraceTag(1681157733u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex3.Message);
		}
		catch (SPException ex4)
		{
			ULS.SendTraceTag(946697327u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex4.Message);
		}
		catch (LinkReplaceException ex5)
		{
			ULS.SendTraceTag(1681157734u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex5.Message);
		}
		if (!string.IsNullOrEmpty(text))
		{
			_processedXsnList.Add(text, string.Empty);
		}
	}

	private void FixUDCFile(SPFile udcFile)
	{
		Stream stream = null;
		bool fChanged = false;
		Stream stream2 = null;
		try
		{
			SPModerationStatusType sPModerationStatusType = SPModerationStatusType.Pending;
			string text = "";
			string text2 = SPUtility.ConcatUrls(udcFile.ParentFolder.ParentWeb.Url, udcFile.Url);
			ULS.SendTraceTag(946697334u, UlsCategory, ULSTraceLevel.Medium, "Processing data connection file {0}", text2);
			if (udcFile.Item.ModerationInformation != null)
			{
				sPModerationStatusType = udcFile.Item.ModerationInformation.Status;
				text = udcFile.Item.ModerationInformation.Comment;
			}
			try
			{
				stream = udcFile.OpenBinaryStream();
				stream2 = FixUdcXML(stream, text2, ref fChanged);
			}
			catch (IRMException)
			{
				ULS.SendTraceTag(1681157736u, UlsCategory, ULSTraceLevel.Medium, "The following form template is protected by using Information Rights Management and will be skipped: {0}", text2);
				return;
			}
			if (_scan || !fChanged || stream2 == null)
			{
				return;
			}
			if (udcFile.CheckOutType == SPFile.SPCheckOutType.None)
			{
				bool forceCheckout = udcFile.Item.ParentList.ForceCheckout;
				if (forceCheckout)
				{
					udcFile.CheckOut();
				}
				udcFile.SaveBinary(stream2);
				SPListItem itemById = udcFile.Item.ParentList.GetItemById(udcFile.Item.ID);
				if (itemById != null && itemById.ModerationInformation != null && (itemById.ModerationInformation.Status != sPModerationStatusType || text != itemById.ModerationInformation.Comment))
				{
					itemById.ModerationInformation.Status = sPModerationStatusType;
					itemById.ModerationInformation.Comment = text;
					itemById.Update();
				}
				if (forceCheckout)
				{
					udcFile.CheckIn(string.Empty);
				}
			}
			else
			{
				ULS.SendTraceTag(1651270197u, UlsCategory, ULSTraceLevel.Verbose, "Skipping file {0} since it is currently checked out.", udcFile.Name);
			}
		}
		catch (IOException ex2)
		{
			ULS.SendTraceTag(1681157737u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex2.Message);
		}
		catch (SPException ex3)
		{
			ULS.SendTraceTag(946697328u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex3.Message);
		}
		catch (LinkReplaceException ex4)
		{
			ULS.SendTraceTag(1681157738u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex4.Message);
		}
		finally
		{
			stream2?.Close();
			stream?.Close();
		}
	}

	private static bool IsContentTypeInCorrectSiteCollection(SPContentType contentType, string templateUrl)
	{
		string value = null;
		try
		{
			using SPSite sPSite = new SPSite(templateUrl);
			value = sPSite.Url;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (SPException)
		{
			return false;
		}
		string url;
		if (contentType.ParentList != null)
		{
			url = contentType.ParentList.ParentWeb.Site.Url;
		}
		else
		{
			if (contentType.ParentWeb == null)
			{
				throw new LinkReplaceException();
			}
			url = contentType.ParentWeb.Site.Url;
		}
		if (!url.Equals(value))
		{
			return false;
		}
		return true;
	}

	internal void FixContentType(SPContentType contentType)
	{
		bool flag = false;
		try
		{
			if (contentType == null || string.IsNullOrEmpty(contentType.DocumentTemplateUrl))
			{
				return;
			}
			if (contentType.Parent.Id.Equals(SPBuiltInContentTypeId.XMLDocument) && string.Compare(Path.GetExtension(contentType.DocumentTemplateUrl), ".xsn", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (contentType.ParentList == null)
				{
					ULS.SendTraceTag(946697329u, UlsCategory, ULSTraceLevel.Medium, "Processing content type {0} on site {1}", contentType.Name, contentType.ParentWeb.Url);
				}
				else if (ULS.ShouldTrace(UlsCategory, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(946697330u, UlsCategory, ULSTraceLevel.Medium, "Processing content type {0} on list {1}", contentType.Name, contentType.ParentList.ParentWebUrl + "/" + contentType.ParentList.RootFolder);
				}
				string text = contentType.DocumentTemplateUrl;
				string text2 = text;
				if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					bool fChanged = false;
					text = PerformReplace(text, fIsUrl: true, ref fChanged);
					string documentTemplate = MakeRelative(text, ref fChanged);
					flag = IsContentTypeInCorrectSiteCollection(contentType, text);
					if (fChanged && flag && !_scan)
					{
						try
						{
							contentType.DocumentTemplate = documentTemplate;
							contentType.Update(contentType.ParentList == null);
						}
						catch (SPException ex)
						{
							ULS.SendTraceTag(946697331u, UlsCategory, ULSTraceLevel.Unexpected, "The following form template could not be updated: {0}. The system returned the following error: {1}", text2, ex.Message);
						}
					}
				}
				else if (text.StartsWith("/", StringComparison.Ordinal))
				{
					text = contentType.ParentWeb.Site.MakeFullUrl(text);
					flag = IsContentTypeInCorrectSiteCollection(contentType, text);
				}
				if (!string.IsNullOrEmpty(text) && flag && !_processedXsnList.ContainsKey(text))
				{
					FixXSN(text, contentType.ParentWeb.Site);
				}
			}
			string text3 = contentType.XmlDocuments["http://schemas.microsoft.com/office/2006/metadata/customXsn"];
			if (string.IsNullOrEmpty(text3))
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text3)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			if (xmlDocument == null)
			{
				return;
			}
			bool fChanged2 = false;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("cust", "http://schemas.microsoft.com/office/2006/metadata/customXsn");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/cust:customXsn/cust:xsnLocation", xmlNamespaceManager);
			if (xmlNode != null)
			{
				string innerText = xmlNode.InnerText;
				innerText = PerformReplace(innerText, fIsUrl: true, ref fChanged2);
				flag = IsContentTypeInCorrectSiteCollection(contentType, innerText);
				if (fChanged2 && flag && !_scan)
				{
					xmlNode.InnerText = innerText;
					contentType.XmlDocuments.Delete("http://schemas.microsoft.com/office/2006/metadata/customXsn");
					contentType.XmlDocuments.Add(xmlDocument);
					contentType.Update();
				}
				if (!string.IsNullOrEmpty(innerText) && flag && !_processedXsnList.ContainsKey(innerText))
				{
					FixXSN(innerText, contentType.ParentWeb.Site);
				}
			}
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(946697332u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex2.Message);
		}
		catch (LinkReplaceException ex3)
		{
			ULS.SendTraceTag(1681157739u, UlsCategory, ULSTraceLevel.Unexpected, "Unexpected error: {0}", ex3.Message);
		}
	}

	private void FixXSN(string xsnLocation, SPSite contextSite)
	{
		if (string.IsNullOrEmpty(xsnLocation))
		{
			return;
		}
		try
		{
			Uri uri = null;
			uri = ((!xsnLocation.StartsWith("/", StringComparison.Ordinal)) ? new Uri(xsnLocation) : new Uri(contextSite.MakeFullUrl(xsnLocation)));
			using SPSite sPSite = new SPSite(uri.ToString());
			using SPWeb sPWeb = sPSite.OpenWeb();
			SPFile file = sPWeb.GetFile(xsnLocation);
			if (file != null && file.Exists)
			{
				FixXSNFile(file);
			}
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(1681157740u, UlsCategory, ULSTraceLevel.Unexpected, "Invalid Url {0} for accessing SPFile.", xsnLocation);
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(946697333u, UlsCategory, ULSTraceLevel.Unexpected, "The following form template does not exist or could not be opened: {0}. The system returned the following error: {1}", xsnLocation, ex2.Message);
		}
	}

	private byte[] FixXSNBinary(byte[] originalCabBinary, string fileRelativeUrl, ref bool fChanged)
	{
		Stream stream = new MemoryStream(originalCabBinary, writable: false);
		Stream fileStream = null;
		using (CabinetExtractor cabinetExtractor = new CabinetExtractor())
		{
			fileStream = cabinetExtractor.Extract(stream, "manifest.xsf");
		}
		Stream stream2 = FixManifestXML(fileStream, fileRelativeUrl, ref fChanged);
		if (!_scan && fChanged && stream2 != null)
		{
			Stream stream3 = GenenerateFixedXSNCab(stream, stream2);
			stream2.Close();
			stream3.Seek(0L, SeekOrigin.Begin);
			byte[] array = new byte[stream3.Length];
			BinaryReader binaryReader = new BinaryReader(stream3);
			binaryReader.Read(array, 0, Convert.ToInt32(stream3.Length));
			stream3.Close();
			return array;
		}
		stream2?.Close();
		return null;
	}

	private static Stream GenenerateFixedXSNCab(Stream originalCabStream, Stream newManifestStream)
	{
		MemoryStream memoryStream = new MemoryStream();
		using CabinetExtractor cabinetExtractor = new CabinetExtractor();
		IList<CabinetFileInfo> fileInfo = cabinetExtractor.GetFileInfo(originalCabStream);
		List<string> list = new List<string>(fileInfo.Count);
		Dictionary<string, CabinetFileInfo> dictionary = new Dictionary<string, CabinetFileInfo>(fileInfo.Count, StringComparer.OrdinalIgnoreCase);
		foreach (CabinetFileInfo item in fileInfo)
		{
			dictionary.Add(item.Name, item);
			list.Add(item.Name);
		}
		using CabinetCreator cabinetCreator = new CabinetCreator();
		cabinetCreator.Create(new CabinetCreatorHelper(memoryStream, newManifestStream, originalCabStream, dictionary, cabinetExtractor), list.ToArray());
		return memoryStream;
	}

	private Stream FixManifestXML(Stream fileStream, string fileRelativeUrl, ref bool fChanged)
	{
		return FixXML(fileStream, fManifest: true, fileRelativeUrl, ref fChanged);
	}

	private Stream FixUdcXML(Stream fileStream, string udcFilePath, ref bool fChanged)
	{
		return FixXML(fileStream, fManifest: false, udcFilePath, ref fChanged);
	}

	private Stream FixXML(Stream fileStream, bool fManifest, string filePath, ref bool fChanged)
	{
		fChanged = false;
		XmlDocument xmlDocument = new XmlDocument();
		fileStream.Seek(0L, SeekOrigin.Begin);
		xmlDocument.PreserveWhitespace = true;
		XmlReader reader = XmlReader.Create(fileStream);
		try
		{
			xmlDocument.Load(reader);
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(0u, UlsCategory, ULSTraceLevel.Verbose, "Invalid XML document at {0}. Cannot fix this file.", filePath);
			return null;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		if (fManifest)
		{
			xmlNamespaceManager.AddNamespace("xsf", "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition");
			xmlNamespaceManager.AddNamespace("xsf2", "http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions");
			xmlNamespaceManager.AddNamespace("xsf3", "http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions");
		}
		else
		{
			xmlNamespaceManager.AddNamespace("udc", "http://schemas.microsoft.com/office/infopath/2006/udc");
		}
		if (!PerformChecksOnXMLDocument(xmlDocument, fManifest, xmlNamespaceManager, filePath))
		{
			return null;
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		int num = (fManifest ? XSFEntryNeedtoFix.Length : UDCEntryNeedtoFix.Length);
		for (int i = 0; i < num; i++)
		{
			Entry entry = (fManifest ? XSFEntryNeedtoFix[i] : UDCEntryNeedtoFix[i]);
			XmlNodeList xmlNodeList = documentElement.SelectNodes(entry._entryXPath, xmlNamespaceManager);
			foreach (XmlNode item in xmlNodeList)
			{
				if (item != null && item.InnerText != null && item.InnerText.Length != 0)
				{
					bool fChanged2 = false;
					string innerText = PerformReplace(item.InnerText, entry._fIsUrl, ref fChanged2);
					if (fChanged2)
					{
						item.InnerText = innerText;
						fChanged = true;
					}
				}
			}
		}
		if (fChanged)
		{
			ULS.SendTraceTag(946697326u, UlsCategory, ULSTraceLevel.Medium, "Replacing all instances of {0} in file {1} with {2}", _findUri.ToString(), filePath, _replaceUri.ToString());
			if (!_scan)
			{
				MemoryStream memoryStream = new MemoryStream();
				xmlDocument.Save(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				return memoryStream;
			}
		}
		return null;
	}

	private static bool PerformChecksOnXMLDocument(XmlDocument xmlDocument, bool fManifest, XmlNamespaceManager nsmgr, string filePath)
	{
		if (fManifest)
		{
			if (ManifestHasIRM(xmlDocument, nsmgr))
			{
				throw new IRMException();
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsf:xDocumentClass/@solutionFormatVersion", nsmgr);
			if (xmlNode != null && new Version(xmlNode.Value) >= new Version("4.0.0.0"))
			{
				ULS.SendTraceTag(946697335u, UlsCategory, ULSTraceLevel.Verbose, "Form template found exceeding known file format versions at {0}. Cannot fix this form template.", filePath);
				return false;
			}
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:baseUrl/@relativeUrlBase", nsmgr);
			if (xmlNode2 != null && !string.IsNullOrEmpty(xmlNode2.Value))
			{
				ULS.SendTraceTag(1668968248u, UlsCategory, ULSTraceLevel.Medium, "The following form template uses relative URL data connections and will be skipped: {0}.", filePath);
				return false;
			}
		}
		else
		{
			XmlNode xmlNode3 = xmlDocument.SelectSingleNode("/udc:DataSource/@MajorVersion", nsmgr);
			XmlNode xmlNode4 = xmlDocument.SelectSingleNode("/udc:DataSource/@MinorVersion", nsmgr);
			if (xmlNode3 == null || xmlNode4 == null)
			{
				ULS.SendTraceTag(0u, UlsCategory, ULSTraceLevel.Verbose, "The file found is not a UDC file and will be skipped at {0}.", filePath);
				return false;
			}
			if ((!xmlNode3.Value.Equals("2", StringComparison.OrdinalIgnoreCase) || !xmlNode4.Value.Equals("0", StringComparison.OrdinalIgnoreCase)) && (!xmlNode3.Value.Equals("1", StringComparison.OrdinalIgnoreCase) || !xmlNode4.Value.Equals("0", StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(946697336u, UlsCategory, ULSTraceLevel.Verbose, "Data connection file found exceeding known file format versions at {0}. Cannot fix this data connection file.", filePath);
				return false;
			}
		}
		return true;
	}

	private static string MakeRelative(string url, ref bool fChanged)
	{
		Uri uri = new Uri(url);
		string result = url;
		fChanged = false;
		if (uri != null && uri.IsAbsoluteUri)
		{
			result = uri.PathAndQuery;
			fChanged = true;
		}
		else if (uri == null)
		{
			throw new LinkReplaceException();
		}
		return result;
	}

	private string PerformReplace(string url, bool fIsUrl, ref bool fChanged)
	{
		if (_findUri == null || _replaceUri == null)
		{
			return url;
		}
		string result = url;
		string path = _findUri.ToString();
		string path2 = _replaceUri.ToString();
		try
		{
			path = FixTrailingSlash(path);
			path2 = FixTrailingSlash(path2);
			string empty = string.Empty;
			if (fIsUrl)
			{
				Uri uri = new Uri(url);
				empty = uri.ToString();
			}
			else
			{
				empty = url;
			}
			if (empty.StartsWith(path, StringComparison.OrdinalIgnoreCase))
			{
				result = path2 + empty.Substring(path.Length, empty.Length - path.Length);
				fChanged = true;
			}
			else if (string.Compare(empty.Trim('/', '\\'), path.Trim('/', '\\'), StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = path2.Trim('/', '\\');
				fChanged = true;
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(1681157741u, UlsCategory, ULSTraceLevel.Unexpected, "Error while performing Url replace: {0}.", ex.Message);
			fChanged = false;
			result = url;
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(1681157742u, UlsCategory, ULSTraceLevel.Unexpected, "Invalid Url {0} for performing replace.", url);
			fChanged = false;
			result = url;
		}
		return result;
	}

	private static string FixTrailingSlash(string path)
	{
		string text = path;
		if (!text.EndsWith("/", StringComparison.Ordinal) && !text.EndsWith("\\", StringComparison.Ordinal))
		{
			text += "/";
		}
		return text;
	}

	private static bool HasDigitalSig(string path)
	{
		try
		{
			X509Certificate.CreateFromSignedFile(path);
		}
		catch (CryptographicException)
		{
			return false;
		}
		return true;
	}

	private static bool BinaryHasDigitalSig(byte[] binaryData)
	{
		bool flag = false;
		string tempFileName = Path.GetTempFileName();
		SaveBinaryIntoFile(binaryData, tempFileName);
		flag = HasDigitalSig(tempFileName);
		File.Delete(tempFileName);
		return flag;
	}

	private static void SaveBinaryIntoFile(byte[] binaryData, string fileName)
	{
		using FileStream output = new FileStream(fileName, FileMode.Create);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(binaryData);
	}

	private static bool ManifestHasIRM(XmlDocument manifestXML, XmlNamespaceManager nsmgr)
	{
		XmlElement documentElement = manifestXML.DocumentElement;
		XmlNode xmlNode = documentElement.SelectSingleNode("/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file[@name='irm_template']", nsmgr);
		if (xmlNode != null)
		{
			return true;
		}
		return false;
	}
}
