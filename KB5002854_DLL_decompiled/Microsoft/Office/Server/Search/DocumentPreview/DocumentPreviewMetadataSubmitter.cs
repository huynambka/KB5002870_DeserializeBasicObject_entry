using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.Ceres.External.ContentApi;
using Microsoft.Ceres.External.ContentApi.DocumentFeeder;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.AzureSearchService;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.DocumentPreview;

internal sealed class DocumentPreviewMetadataSubmitter
{
	[DataContract]
	private class PreviewImageMetadataJson
	{
		[DataMember]
		public readonly int w;

		[DataMember]
		public readonly int h;

		[DataMember]
		public readonly int src;

		public PreviewImageMetadataJson(int width, int height, int source)
		{
			w = width;
			h = height;
			src = source;
		}
	}

	[DataContract]
	private class PreviewImageListJson
	{
		[DataMember]
		public readonly PreviewImageMetadataJson[] previews;

		[DataMember]
		public readonly string token;

		public PreviewImageListJson(string token, PreviewImageMetadataJson[] previews)
		{
			this.previews = previews;
			this.token = token;
		}
	}

	private sealed class CTSDocumentFeeder : IDocumentFeeder, IDisposable
	{
		private readonly DocumentFeeder documentFeeder;

		public event EventHandler<DocumentFeederEventArgs> DocumentCompleted;

		public event EventHandler<DocumentFeederEventArgs> DocumentFailed;

		public CTSDocumentFeeder(DocumentFeeder documentFeeder)
		{
			this.documentFeeder = documentFeeder;
			this.documentFeeder.CompletedCallbackHandlers += OnDocumentCompleted;
			this.documentFeeder.FailedCallbackHandlers += OnDocumentFailed;
		}

		public void Dispose()
		{
			documentFeeder.CompletedCallbackHandlers -= OnDocumentCompleted;
			documentFeeder.FailedCallbackHandlers -= OnDocumentFailed;
			documentFeeder.Dispose();
		}

		public void SubmitDocument(Document document)
		{
			documentFeeder.SubmitDocument(document);
		}

		private void OnDocumentFailed(object sender, DocumentCallback e)
		{
			if (this.DocumentFailed != null)
			{
				this.DocumentFailed(this, new DocumentFeederEventArgs(e.DocumentID, e.Messages));
			}
		}

		private void OnDocumentCompleted(object sender, DocumentCallback e)
		{
			if (this.DocumentCompleted != null)
			{
				this.DocumentCompleted(this, new DocumentFeederEventArgs(e.DocumentID, e.Messages));
			}
		}
	}

	private sealed class ScsDocumentFeeder : IDocumentFeeder, IDisposable
	{
		private const string UpdateGroupsDocViz = "docviz";

		private AzureScs azureScs;

		public event EventHandler<DocumentFeederEventArgs> DocumentCompleted;

		public event EventHandler<DocumentFeederEventArgs> DocumentFailed;

		public ScsDocumentFeeder(AzureScs azureScs)
		{
			this.azureScs = azureScs;
		}

		public void Dispose()
		{
		}

		public void SubmitDocument(Document document)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = document.GetValue("DocumentPreviewMetadata") as string;
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\"{0}\":{{\"type\":\"string\",\"value\":\"{1}\"}}", new object[2]
				{
					"DocumentPreviewMetadata",
					text.Replace("\\", "\\\\").Replace("\"", "\\\"")
				}));
			}
			long value = (long)document.GetValue("externalId");
			uint docID = Convert.ToUInt32(value);
			string text2 = (string)document.GetValue("crawlUrl");
			string docIDString = docID.ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				using SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
				byte[] array = sHA256CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(text2));
				docIDString = BitConverter.ToString(array).Replace("-", string.Empty).ToLower();
			}
			sSubmitDocument sSubmitDocument = new sSubmitDocument
			{
				TenantID = GetGuid("tenantId", document),
				DocID = docID,
				WebID = GetGuid("webId", document),
				SiteCollectionID = GetGuid("siteId", document),
				ListID = GetGuid("listId", document),
				ParsedContent = string.Empty,
				LastModifiedDateTime = DateTimeOffset.UtcNow.ToString("u"),
				SubmitDateTime = DateTimeOffset.UtcNow.ToString("u"),
				IsDocumentTraceEnabled = false,
				IsDocumentContentTraceEnabled = false,
				UpdateGroup = "docviz",
				Operation = 2u,
				CorrelationID = Guid.NewGuid().ToString(),
				Priority = 2u,
				CrawlProperties = stringBuilder.ToString(),
				UniqueID = string.Empty,
				UserProfileID = string.Empty,
				DocIDString = docIDString
			};
			if (Guid.Parse(sSubmitDocument.SiteCollectionID) != Guid.Empty)
			{
				sSubmitDocument.SPOIndexTypeName = "sp-site/" + sSubmitDocument.SiteCollectionID;
			}
			else
			{
				sSubmitDocument.SPOIndexTypeName = "sp";
			}
			sSubmitDocument.IsExternalContent = false;
			Stopwatch stopwatch = Stopwatch.StartNew();
			sDocumentResult[] results;
			sAzureRequestInfo RequestInfo;
			ulong num = azureScs.Proxy.SubmitDocuments(azureScs.PushLocation, azureScs.AuthRealm, azureScs.SpoServiceTenantId, azureScs.ContentFarmId, azureScs.PortalUrl, azureScs.TestId, azureScs.FarmLabel, azureScs.EncryptionCert, azureScs.AllowUnencryptedSubmit, new sSubmitDocument[1] { sSubmitDocument }, out results, out RequestInfo);
			stopwatch.Stop();
			ULS.SendTraceTag(19445216u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.CurrentCulture, "DocumentPreviewMetadataSubmitter:: Sending to SCS {0} - result {1}, took {2} ms", new object[3] { sSubmitDocument.DocIDString, num, stopwatch.ElapsedMilliseconds }));
		}

		private string GetGuid(string id, Document doc)
		{
			return ((Guid?)doc.GetValue(id)).GetValueOrDefault().ToString();
		}

		private void OnDocumentFailed(object sender, DocumentCallback e)
		{
			if (this.DocumentFailed != null)
			{
				this.DocumentFailed(this, new DocumentFeederEventArgs(e.DocumentID, e.Messages));
			}
		}

		private void OnDocumentCompleted(object sender, DocumentCallback e)
		{
			if (this.DocumentCompleted != null)
			{
				this.DocumentCompleted(this, new DocumentFeederEventArgs(e.DocumentID, e.Messages));
			}
		}
	}

	private class AzureScs
	{
		internal AzureServiceProxy Proxy { get; set; }

		internal string PushLocation { get; set; }

		internal string ContentFarmId { get; set; }

		internal string SpoServiceTenantId { get; set; }

		internal string TestId { get; set; }

		internal string PortalUrl { get; set; }

		internal string AuthRealm { get; set; }

		internal string FarmLabel { get; set; }

		internal string EncryptionCert { get; set; }

		internal bool AllowUnencryptedSubmit { get; set; }
	}

	private const string ULSPrefix = "DocumentPreviewMetadataSubmitter::";

	private const string ManagedProperty_DocId = "DocId";

	private const string ManagedProperty_UniqueId = "UniqueId";

	private const string KeywordQueryClientType = "DocVizUrlMapping";

	private const string DocumentPreviewMetadataField = "DocumentPreviewMetadata";

	internal const int NumFailuresBeforeRecreateDocumentFeeder = 25;

	internal const int NumMaxAllowedOutstandingSubmissions = 100;

	private readonly Func<SearchServiceApplication, IDocumentFeeder> feederConstructor;

	private IDocumentFeeder documentFeeder;

	private int numConsequtiveFailedSubmissions;

	private int numOutstandingSubmissions;

	private static readonly Lazy<DocumentPreviewMetadataSubmitter> Instance = new Lazy<DocumentPreviewMetadataSubmitter>(GetDocumentDocumentPreviewMetadataSubmitter);

	internal static IDocumentFeeder GetCTSDocumentFeeder(SearchServiceApplication ssa)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		string[] cssNodeList = (from uri in ssa.GetCtsEndpointAddresses()
			select uri.AbsoluteUri).ToArray();
		DocumentFeederOptions val = new DocumentFeederOptions();
		val.CssNodeList = cssNodeList;
		val.Name = "DocumentPreviewMetadataFeeder";
		val.Flow = "Microsoft.DocumentPreviewMetadataFeederFlow";
		val.StandAlone = false;
		val.NumberOfSessions = 1;
		DocumentFeeder val2 = new DocumentFeeder(val);
		val2.MaxRetries = 3;
		val2.MaxConnectRetries = 3;
		return new CTSDocumentFeeder(val2);
	}

	internal static IDocumentFeeder GetScsDocumentFeeder(SearchServiceApplication ssa)
	{
		SPFarm local = SPFarm.Local;
		string farmLabel = string.Empty;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPPersistedObject)local).Properties != null && ((SPPersistedObject)local).Properties.ContainsKey("FarmLabel"))
		{
			farmLabel = ((SPPersistedObject)local).Properties["FarmLabel"] as string;
		}
		AzureScs azureScs = new AzureScs();
		azureScs.Proxy = new AzureServiceProxy();
		azureScs.PushLocation = GetPropertyFromSsa(ssa, "PushServiceLocation");
		azureScs.ContentFarmId = GetPropertyFromSsa(ssa, "SearchContentService_ContentFarmId");
		azureScs.SpoServiceTenantId = GetPropertyFromSsa(ssa, "SPOServiceTenantID");
		azureScs.TestId = GetPropertyFromSsa(ssa, "TestID");
		azureScs.PortalUrl = GetPropertyFromSsa(ssa, "CertServerURL");
		azureScs.AuthRealm = GetPropertyFromSsa(ssa, "AuthRealm");
		azureScs.FarmLabel = farmLabel;
		azureScs.EncryptionCert = GetPropertyFromSsa(ssa, "EncryptionCert");
		azureScs.AllowUnencryptedSubmit = false;
		AzureScs azureScs2 = azureScs;
		return new ScsDocumentFeeder(azureScs2);
	}

	private static string GetPropertyFromSsa(SearchServiceApplication ssa, string propertyName, string defaultValue = "")
	{
		try
		{
			object property = ssa.GetProperty(propertyName);
			return Convert.ToString(property, CultureInfo.InvariantCulture);
		}
		catch
		{
			ULS.SendTraceTag(19445217u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::GetPropertyFromSsa, defaults on " + propertyName);
			return defaultValue;
		}
	}

	private static DocumentPreviewMetadataSubmitter GetDocumentDocumentPreviewMetadataSubmitter()
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SearchDocVizUseScs))
		{
			return new DocumentPreviewMetadataSubmitter(GetScsDocumentFeeder);
		}
		return new DocumentPreviewMetadataSubmitter(GetCTSDocumentFeeder);
	}

	private void EnsureDocumentFeeder(SearchServiceApplication ssa)
	{
		lock (this)
		{
			if (documentFeeder == null)
			{
				ULS.SendTraceTag(4796418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::No DocumentFeeder when submitting a document, will try to create one");
			}
			else
			{
				if (Interlocked.CompareExchange(ref numConsequtiveFailedSubmissions, 0, 25) != 25)
				{
					return;
				}
				ULS.SendTraceTag(4796419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::Reached the max number of submission failures, re-creating the DocumentFeeder");
			}
			if (documentFeeder != null)
			{
				ULS.SendTraceTag(4796420u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::Disposing the previous DocumentFeeder");
				documentFeeder.DocumentCompleted -= DocumentFeederOnCompletedCallbackHandler;
				documentFeeder.DocumentFailed -= DocumentFeederOnFailedCallbackHandler;
				documentFeeder.Dispose();
				documentFeeder = null;
			}
			Interlocked.Exchange(ref numOutstandingSubmissions, 0);
			try
			{
				documentFeeder = feederConstructor(ssa);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4796421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::Failed to create a document feeder:{0}", ex.GetType());
			}
			if (documentFeeder != null)
			{
				documentFeeder.DocumentCompleted += DocumentFeederOnCompletedCallbackHandler;
				documentFeeder.DocumentFailed += DocumentFeederOnFailedCallbackHandler;
			}
		}
	}

	private void DocumentFeederOnFailedCallbackHandler(object sender, DocumentFeederEventArgs documentFeederEventArgs)
	{
		int num = Interlocked.Increment(ref numConsequtiveFailedSubmissions);
		int num2 = Interlocked.Decrement(ref numOutstandingSubmissions);
		ULS.SendTraceTag(4796422u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::Document failed callback, docId: {0}, failed: {1}, outstanding:{2}, details: {3}", documentFeederEventArgs.DocumentID, num, num2, documentFeederEventArgs.Messages.Aggregate("", (string s, Message message) => s + "\n" + message));
	}

	private void DocumentFeederOnCompletedCallbackHandler(object sender, DocumentFeederEventArgs documentFeederEventArgs)
	{
		int num = Interlocked.Exchange(ref numConsequtiveFailedSubmissions, 0);
		int num2 = Interlocked.Decrement(ref numOutstandingSubmissions);
		ULS.SendTraceTag(4796423u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::Document completed callback, docId: {0}, failed: {1}, outstanding:{2}", documentFeederEventArgs.DocumentID, num, num2);
	}

	internal static bool ValidateSearchDocIdAgainstDocumentId(SearchServiceApplication ssa, Guid tenantId, Guid documentId, long searchDocumentId)
	{
		KeywordQueryProperties keywordQueryProperties = new KeywordQueryProperties();
		keywordQueryProperties.SelectProperties.AddRange(new string[2] { "DocId", "UniqueId" });
		keywordQueryProperties.QueryText = "indexdocid=" + searchDocumentId;
		keywordQueryProperties.ClientType = "DocVizUrlMapping";
		keywordQueryProperties.MaxKeywordQueryTextLength = ssa.MaxKeywordQueryTextLength;
		keywordQueryProperties.PartitionId = tenantId;
		keywordQueryProperties.CorrelationId = ULS.CorrelationGet();
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(5285842u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, running a keyword query");
		}
		ResultTableCollection resultTableCollection = ssa.Execute(keywordQueryProperties);
		resultTableCollection.EnsureDeserialized();
		if (!resultTableCollection.Exists(ResultType.RelevantResults))
		{
			ULS.SendTraceTag(5285843u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, query returned no relevant results");
			return false;
		}
		ResultTable resultTable = resultTableCollection[ResultType.RelevantResults];
		int count = resultTable.ResultRows.Count;
		if (count == 0)
		{
			ULS.SendTraceTag(5285844u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, Found no documents by docId {0}", searchDocumentId);
			return false;
		}
		if (count > 1)
		{
			ULS.SendTraceTag(5285845u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, Found multiple ({1}) documents by docId {0}", searchDocumentId, count);
			return false;
		}
		foreach (DataRow resultRow in resultTable.ResultRows)
		{
			string text = resultRow["UniqueId"] as string;
			object obj = resultRow["DocId"];
			if (text == null || obj == null || !(obj is long num))
			{
				ULS.SendTraceTag(5285846u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, Unexpected types of columns. Values: uniqueid:{0}, docid:{1}", text, obj);
				continue;
			}
			ULS.SendTraceTag(5285847u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, Crawled uniqueid: {0}, id: {1}", text, searchDocumentId);
			if (num != searchDocumentId)
			{
				ULS.SendTraceTag(5285848u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, Doc IDs in query and result don't match. Query:{0}, result:{1}", searchDocumentId, num);
				return false;
			}
			Guid guid;
			try
			{
				guid = new Guid(text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5285849u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, Failed to create GUID from '{0}'. Exception: {1}", text, ex.GetType());
				return false;
			}
			ULS.SendTraceTag(5285850u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::ValidateSearchDocIdAgainstDocumentId, Comparing GUIDs. Original:{0}, query result:{1}", documentId, guid);
			return documentId == guid;
		}
		return false;
	}

	private static string GetJson(PreviewMetadataInfo previewImageMetadataInfo)
	{
		PreviewImageListJson data = new PreviewImageListJson(previewImageMetadataInfo.MetadataToken, previewImageMetadataInfo.PreviewImages.Select((PreviewImageMetadataInfo p) => new PreviewImageMetadataJson(p.PreviewImageWidth, p.PreviewImageHeight, (int)p.PreviewImageSource)).ToArray());
		return data.ToJson();
	}

	private void SubmitDocument(SearchServiceApplication ssa, Guid tenantId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long docId, PreviewMetadataInfo previewImageMetadataInfo)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		ULS.SendTraceTag(4796424u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::Submitting document, id:{0}, tenantId:{1}", docId, tenantId);
		int num = numOutstandingSubmissions;
		if (num > 100)
		{
			ULS.SendTraceTag(5903705u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::NOT submitting document, bailing out because the max number of outstanding submissions is reached: {0}", num);
			return;
		}
		Document val = new Document(Convert.ToString(docId, CultureInfo.InvariantCulture), Operation.Update);
		string json = GetJson(previewImageMetadataInfo);
		ULS.SendTraceTag(4796425u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DocumentPreviewMetadataSubmitter::JSON data for preview:{0}", json);
		val.SetString("DocumentPreviewMetadata", json);
		val.SetGuid("tenantId", tenantId);
		val.SetGuid("webId", webId);
		val.SetGuid("siteId", siteId);
		val.SetGuid("listId", listId);
		val.SetString("crawlUrl", crawlUrl);
		val.SetLong("externalId", (long?)docId);
		lock (this)
		{
			EnsureDocumentFeeder(ssa);
			if (documentFeeder != null)
			{
				documentFeeder.SubmitDocument(val);
				Interlocked.Increment(ref numOutstandingSubmissions);
				ULS.SendTraceTag(5903706u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::Submitted document, id:{0}, tenantId:{1}, oustanding:{2}", docId, tenantId, numOutstandingSubmissions);
			}
			else
			{
				ULS.SendTraceTag(4796426u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::No feeder, ignoring the document, json data:{0}", json);
			}
		}
	}

	internal static DocumentPreviewMetadataSubmitter GetInstance()
	{
		return Instance.Value;
	}

	public static void SubmitDocumentPreviewMetadata(SearchServiceApplication ssa, Guid documentId, Guid tenantId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		if (!ValidateSearchDocIdAgainstDocumentId(ssa, tenantId, documentId, searchDocumentId))
		{
			ULS.SendTraceTag(5285851u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewMetadataSubmitter::Validation of docId against the GUID failed. docId:{0}, uniqueId:{1}", searchDocumentId, documentId);
		}
		else
		{
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				GetInstance().SubmitDocument(ssa, tenantId, webId, siteId, listId, crawlUrl, searchDocumentId, previewMetadataInfo);
			});
		}
	}

	internal DocumentPreviewMetadataSubmitter(Func<SearchServiceApplication, IDocumentFeeder> feederConstructor)
	{
		ULS.SendTraceTag(5903707u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewMetadataSubmitter::DocumentPreviewMetadataSubmitter constructor, id:{0}", Guid.NewGuid());
		if (feederConstructor == null)
		{
			throw new ArgumentNullException("feederConstructor");
		}
		this.feederConstructor = feederConstructor;
	}
}
