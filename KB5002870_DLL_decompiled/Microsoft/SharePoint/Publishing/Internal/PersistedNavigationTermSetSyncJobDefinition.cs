using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("CDC2D22A-0786-4B9A-A14F-BA83B85A4BB6")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class PersistedNavigationTermSetSyncJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string TimerJobName = "PersistedNavTermSetSyncJob";

	private const string PropertyBagTimeStampKey = "TimeOfLastNavTermSetSync";

	internal const string FolderName = "TaxonomyLocalData";

	private const string AttributeNameProxyId = "ProxyId";

	private const string AttributeNameVersion = "Version";

	private static HashSet<Tuple<Guid, Guid, Guid, Guid>> alreadyAttemptedPersistedTermSets = new HashSet<Tuple<Guid, Guid, Guid, Guid>>();

	public override bool EnableBackup => true;

	public override string DisplayName => Resources.GetString("PersistedNavTermSetSyncTimerJobDisplayName");

	public override string Description => Resources.GetString("PersistedNavTermSetSyncTimerJobDescription");

	public PersistedNavigationTermSetSyncJobDefinition()
	{
	}

	internal PersistedNavigationTermSetSyncJobDefinition(SPWebApplication webApplication)
		: base("PersistedNavTermSetSyncJob", webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(jobState, "jobState");
		CommonUtilities.ConfirmNotNull(contentDatabase, "contentDatabase");
		ULS.SendTraceTag(1417889u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PersistedNavigationTermSetSync timer job starts");
		if (!ShouldRun(contentDatabase))
		{
			return;
		}
		foreach (MetadataWebServiceApplicationProxy proxy in MetadataWebServiceApplicationProxy.GetProxies(contentDatabase.WebApplication))
		{
			if ((int)((SPPersistedObject)proxy).Status != 0)
			{
				ULS.SendTraceTag(1417890u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Skipped proxy {0} because it is not online", ((SPPersistedObject)proxy).Name);
				continue;
			}
			DateTime lastUpdate = GetLastUpdate(((SPPersistedObject)proxy).Id);
			DateTime dateTime = UpdateLocalTermSets(proxy, contentDatabase, lastUpdate);
			if (dateTime > lastUpdate)
			{
				SetLastUpdate(((SPPersistedObject)proxy).Id, dateTime);
			}
		}
		ULS.SendTraceTag(1417891u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PersistedNavigationTermSetSync timer job ends.");
	}

	private static bool ShouldRun(SPContentDatabase contentDatabase)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SPWebApplication webApplication = contentDatabase.WebApplication;
		if ((int)((SPPersistedObject)webApplication).Status != 0)
		{
			ULS.SendTraceTag(1857747u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Skip PersistedNavigationTermSetSyncJob because web application {0} is not online", ((SPPersistedObject)webApplication).Name);
			return false;
		}
		return TaxonomyNavigation.CacheConfig.UsePersistedTermSets;
	}

	private DateTime GetLastUpdate(Guid proxyId)
	{
		DateTime result = DateTime.MinValue;
		PersistedTimeStamp child = ((SPPersistedObject)((SPPersistedObject)this).Farm).GetChild<PersistedTimeStamp>(GetTimeStampPropertyKey(proxyId));
		if ((SPPersistedObject)(object)child != (SPPersistedObject)null)
		{
			result = child.LastUpdate;
		}
		return result;
	}

	private void SetLastUpdate(Guid proxyId, DateTime lastUpdate)
	{
		PersistedTimeStamp persistedTimeStamp = ((SPPersistedObject)((SPPersistedObject)this).Farm).GetChild<PersistedTimeStamp>(GetTimeStampPropertyKey(proxyId));
		if ((SPPersistedObject)(object)persistedTimeStamp == (SPPersistedObject)null)
		{
			persistedTimeStamp = new PersistedTimeStamp(GetTimeStampPropertyKey(proxyId), (SPPersistedObject)(object)((SPPersistedObject)this).Farm, Guid.NewGuid());
		}
		if (lastUpdate > persistedTimeStamp.LastUpdate)
		{
			persistedTimeStamp.LastUpdate = lastUpdate;
			((SPPersistedObject)persistedTimeStamp).Update();
		}
	}

	private static string GetTimeStampPropertyKey(Guid proxyId)
	{
		return proxyId.ToString("N") + "TimeOfLastNavTermSetSync";
	}

	private static Dictionary<Guid, PartitionAccess> GetChangedTermSetsFromAllPartitions(MetadataWebServiceApplicationProxy proxy, DateTime lastUpdate)
	{
		Dictionary<Guid, PartitionAccess> dictionary = new Dictionary<Guid, PartitionAccess>();
		DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
		List<DataAccessManager.TermSetChange> changedTermSets = dataAccessManager.GetChangedTermSets(lastUpdate, "_Sys_Nav_AttachedWeb_WebId", string.Empty);
		foreach (DataAccessManager.TermSetChange item in changedTermSets)
		{
			PartitionAccess value = null;
			if (!dictionary.TryGetValue(item.PartitionId, out value))
			{
				value = new PartitionAccess(proxy, item.PartitionId);
				dictionary[item.PartitionId] = value;
			}
			value.TermSetIds.Add(item.TermSetId);
			if (value.LastModifiedTime < item.ChangedTime)
			{
				value.LastModifiedTime = item.ChangedTime;
			}
		}
		return dictionary;
	}

	private static DateTime UpdateLocalTermSets(MetadataWebServiceApplicationProxy proxy, SPContentDatabase contentDatabase, DateTime lastUpdate)
	{
		DateTime dateTime = lastUpdate;
		if (lastUpdate == DateTime.MinValue)
		{
			lastUpdate = DateTime.UtcNow.AddDays(-1.0);
		}
		Dictionary<Guid, PartitionAccess> changedTermSetsFromAllPartitions = GetChangedTermSetsFromAllPartitions(proxy, lastUpdate);
		foreach (KeyValuePair<Guid, PartitionAccess> item2 in changedTermSetsFromAllPartitions)
		{
			PartitionAccess value = item2.Value;
			if (dateTime < value.LastModifiedTime)
			{
				dateTime = value.LastModifiedTime;
			}
			DataAccessManager dataAccessManager = value.DataAccessManager;
			if (dataAccessManager == null)
			{
				ULS.SendTraceTag(1417920u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Data access manager should not be null for {0}", item2.Key);
				continue;
			}
			value.SerializedTermStore = dataAccessManager.GetSessionData(out var termStoreId);
			value.TermStoreId = termStoreId;
			TaxonomyProxyAccess taxonomyProxyAccess = value.TaxonomyProxyAccess;
			string data = (value.SerializedTermSetData = taxonomyProxyAccess.GetTermSets(value.PartitionId, item2.Value.TermSetIds));
			List<SharedItem> termSetsFromString = DataAccessManager.GetTermSetsFromString(data);
			HashSet<SharedTermSet> hashSet = new HashSet<SharedTermSet>();
			foreach (SharedItem item3 in termSetsFromString)
			{
				if (item3 is SharedTermSet item)
				{
					hashSet.Add(item);
				}
			}
			foreach (SharedTermSet item4 in hashSet)
			{
				NavigationTermSetAttachedWeb attachedWebFromPropertyBag = EditableNavigationTermSet.GetAttachedWebFromPropertyBag(item4.CustomProperties);
				if (attachedWebFromPropertyBag != null)
				{
					try
					{
						UpdateWeb(contentDatabase, value, item4, attachedWebFromPropertyBag);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1857748u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Failed to update web {0} in site {1} for term set {2}: {3}", attachedWebFromPropertyBag.WebId, attachedWebFromPropertyBag.SiteId, item4.UniqueId, ex.ToString());
					}
				}
			}
		}
		return dateTime;
	}

	private static bool UpdateWeb(SPContentDatabase contentDatabase, PartitionAccess partitionAccess, SharedTermSet termSet, NavigationTermSetAttachedWeb navWeb)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		bool result = false;
		SPSite val = new SPSite(navWeb.SiteId);
		try
		{
			if (((SPPersistedObject)val.ContentDatabase).Id == ((SPPersistedObject)contentDatabase).Id && !val.ReadOnly)
			{
				SPWeb val2 = val.OpenWeb(navWeb.WebId);
				try
				{
					WebNavigationSettings webNavigationSettings = new WebNavigationSettings(val2);
					HashSet<Tuple<Guid, Guid>> termSetReferences = webNavigationSettings.GetTermSetReferences();
					bool flag = false;
					foreach (Tuple<Guid, Guid> item in termSetReferences)
					{
						if (item.Item2 == termSet.UniqueId)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						UpdateLocalFile(partitionAccess, termSet, val2);
						result = true;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else
			{
				ULS.SendTraceTag(1857749u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Skip site {0} that do not belong to this content database {1} or is readonly {2}", val.Url, ((SPPersistedObject)contentDatabase).Name, val.ReadOnly);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	private static void UpdateLocalFile(PartitionAccess partitionAccess, SharedTermSet termSet, SPWeb web)
	{
		string s = GenerateFileContent(partitionAccess, termSet);
		string localFileName = GetLocalFileName(partitionAccess.TermStoreId, termSet.UniqueId);
		SPFolder folder = GetFolder(web);
		folder.Files.Add(localFileName, Encoding.UTF8.GetBytes(s), true);
	}

	private static string GenerateFileContent(PartitionAccess partitionAccess, SharedTermSet termSet)
	{
		string text = null;
		if (partitionAccess.TermSetIds.Count == 1)
		{
			text = partitionAccess.SerializedTermSetData;
		}
		else
		{
			List<Guid> list = new List<Guid>();
			list.Add(termSet.UniqueId);
			text = partitionAccess.TaxonomyProxyAccess.GetTermSets(partitionAccess.PartitionId, list);
		}
		string termSetWithAllTerms = partitionAccess.TaxonomyProxyAccess.GetTermSetWithAllTerms(partitionAccess.PartitionId, termSet.UniqueId, includeDeprecated: false);
		string text2 = null;
		StringBuilder stringBuilder = new StringBuilder();
		using XmlTextWriter w = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		XmlDocument xmlDocument = LoadDocument(partitionAccess.SerializedTermStore);
		AdjustSerializedTermStore(xmlDocument, partitionAccess);
		XmlDocument doc = LoadDocument(text);
		XmlDocument doc2 = LoadDocument(termSetWithAllTerms);
		MergeXml(xmlDocument, doc);
		MergeXml(xmlDocument, doc2);
		xmlDocument.WriteTo(w);
		return stringBuilder.ToString();
	}

	private static XmlDocument LoadDocument(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		return xmlDocument;
	}

	private static void MergeXml(XmlDocument doc1, XmlDocument doc2)
	{
		foreach (XmlNode childNode in doc2.DocumentElement.ChildNodes)
		{
			XmlNode newChild = doc1.ImportNode(childNode, deep: true);
			doc1.DocumentElement.AppendChild(newChild);
		}
	}

	private static void AdjustSerializedTermStore(XmlDocument xmlDoc, PartitionAccess partitionAccess)
	{
		XmlAttribute xmlAttribute = xmlDoc.CreateAttribute("ProxyId");
		xmlAttribute.Value = ((SPPersistedObject)partitionAccess.Proxy).Id.ToString();
		xmlDoc.DocumentElement.Attributes.Append(xmlAttribute);
		XmlAttribute xmlAttribute2 = xmlDoc.CreateAttribute("Version");
		xmlAttribute2.Value = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion;
		xmlDoc.DocumentElement.Attributes.Append(xmlAttribute2);
		XmlNodeList xmlNodeList = xmlDoc.SelectNodes("//Root/GIds|//Root/P");
		checked
		{
			for (int num = xmlNodeList.Count - 1; num >= 0; num--)
			{
				XmlNode nextSibling = xmlNodeList[num].NextSibling;
				if (nextSibling != null && nextSibling.Name.Equals("NextResult", StringComparison.OrdinalIgnoreCase))
				{
					nextSibling.ParentNode.RemoveChild(nextSibling);
				}
				xmlNodeList[num].ParentNode.RemoveChild(xmlNodeList[num]);
			}
		}
	}

	private static SPFolder GetFolder(SPWeb web)
	{
		SPFolder val = null;
		SPList val2 = null;
		val2 = web.GetCatalog((SPListTemplateType)116);
		SPDocumentLibrary val3 = (SPDocumentLibrary)(object)((val2 is SPDocumentLibrary) ? val2 : null);
		if (val3 != null)
		{
			try
			{
				val = ((SPList)val3).RootFolder.SubFolders["TaxonomyLocalData"];
			}
			catch (ArgumentException)
			{
				if (val == null)
				{
					val = ((SPList)val3).RootFolder.SubFolders.Add("TaxonomyLocalData");
					((SPSecurableObject)val.Item).BreakRoleInheritance(false);
					val.Item.SystemUpdate(false);
					val.SetProperty((object)"vti_winfileattribs", (object)"00000012");
					val.Update();
				}
			}
		}
		return val;
	}

	private static string GetLocalFileName(Guid termStoreId, Guid termSetId)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		stringBuilder.Append("TermSet");
		stringBuilder.Append(termStoreId.ToString("N"));
		stringBuilder.Append(termSetId.ToString("N"));
		stringBuilder.Append(".dat");
		return stringBuilder.ToString();
	}

	internal static TermSet TryLoadPersistedTermSet(TaxonomySession taxonomySession, Guid termStoreId, Guid termSetId, SPSite contextSite, Guid contextWebId)
	{
		ULS.SendTraceTag(1857750u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TryLoadPersistedTermSet termStoreId {0} termSetId {1} site url {2} webId {3}", termSetId, termSetId, contextSite.Url, contextWebId);
		lock (alreadyAttemptedPersistedTermSets)
		{
			Tuple<Guid, Guid, Guid, Guid> item = Tuple.Create(contextSite.ID, contextWebId, termStoreId, termSetId);
			if (alreadyAttemptedPersistedTermSets.Contains(item))
			{
				return null;
			}
			alreadyAttemptedPersistedTermSets.Add(item);
		}
		ULS.SendTraceTag(1417921u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TryLoadPersistedTermSet(): checking for persisted version for termStoreId {0}, termSetId {1}, web Id {0}", termStoreId, termSetId, contextWebId);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("_catalogs/masterpage");
		stringBuilder.Append("/");
		stringBuilder.Append("TaxonomyLocalData");
		stringBuilder.Append("/");
		stringBuilder.Append(GetLocalFileName(termStoreId, termSetId));
		string text = stringBuilder.ToString();
		try
		{
			SPWeb val = contextSite.OpenWeb(contextWebId);
			try
			{
				SPFile file = val.GetFile(text);
				if (file.Exists)
				{
					ULS.SendTraceTag(1417922u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TryLoadPersistedTermSet(): Loading persisted Termset from file \"" + text + "\"");
					byte[] bytes = file.OpenBinary();
					string data = Encoding.UTF8.GetString(bytes);
					TermSet termSet = LoadPersistedTermSet(taxonomySession, termStoreId, data, val);
					if (termSet != null)
					{
						return termSet;
					}
					ULS.SendTraceTag(1417923u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TryLoadPersistedTermSet(): The file \"{0}\" did not contain TermSetId={1}", text, termSetId.ToString());
				}
				else
				{
					ULS.SendTraceTag(1417924u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TryLoadPersistedTermSet(): The file \"" + text + "\" does not exist");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1417925u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TryLoadPersistedTermSet(): Error loading persisted TermSet file \"{0}\": {1}", text, ex.Message);
		}
		return null;
	}

	private static TermSet LoadPersistedTermSet(TaxonomySession taxonomySession, Guid termStoreId, string data, SPWeb contextWeb)
	{
		XmlDocument xmlDocument = LoadDocument(data);
		XmlAttribute xmlAttribute = xmlDocument.DocumentElement.Attributes["ProxyId"];
		if (xmlAttribute == null || !Guid.TryParse(xmlAttribute.Value, out var result))
		{
			result = Guid.Empty;
		}
		TermStore termStore = null;
		termStore = taxonomySession.TermStores.GetItem(termStoreId);
		if (termStore == null && result != Guid.Empty)
		{
			ULS.SendTraceTag(1857751u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TryLoadPersistedTermSet(): trying to find a term store with proxy ID= {0}", result);
			termStore = taxonomySession.GetTermStore(result);
		}
		if (termStore == null)
		{
			ULS.SendTraceTag(1857752u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TryLoadPersistedTermSet(): finding the first offline term store", result);
			termStore = taxonomySession.TermStores.FirstOrDefault((TermStore t) => !t.IsOnline && !t.IsInitialized);
		}
		if (termStore == null)
		{
			ULS.SendTraceTag(1857753u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TryLoadPersistedTermSet(): Unable to find a offline term store for web {0}", contextWeb.ID);
			return null;
		}
		return termStore.LoadTermSet(termStoreId, contextWeb, data);
	}
}
