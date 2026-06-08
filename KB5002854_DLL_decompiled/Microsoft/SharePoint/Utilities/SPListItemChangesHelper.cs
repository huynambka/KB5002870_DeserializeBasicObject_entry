using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.SoapServer;
using Microsoft.Synchronization;

namespace Microsoft.SharePoint.Utilities;

internal class SPListItemChangesHelper
{
	private enum GlobalProp
	{
		attributeName,
		propertyName,
		defaultValue
	}

	private class SPGetListItemChangesTelemetry
	{
		public string Method { get; set; }

		public string Result { get; set; }

		public Guid ListId { get; set; }

		public string ChangeToken { get; set; }

		public long NumGLCSAddUpdates { get; set; }

		public long NumGLCSDeletes { get; set; }

		public long NumRawChanges { get; set; }

		public long NumRawAdds { get; set; }

		public long NumRawUpdates { get; set; }

		public long NumRawDeletes { get; set; }

		public long MaxChangeNumberSeen { get; set; }

		public void AddRawChanges(SPChangeCollection changes)
		{
			NumRawChanges += changes.Count;
			foreach (SPChange change in changes)
			{
				MaxChangeNumberSeen = Math.Max(MaxChangeNumberSeen, change.ChangeNumber);
				switch (change.ChangeType)
				{
				case SPChangeType.Add:
				case SPChangeType.MoveInto:
				case SPChangeType.Restore:
					NumRawAdds++;
					break;
				case SPChangeType.Update:
				case SPChangeType.Rename:
					NumRawUpdates++;
					break;
				case SPChangeType.Delete:
				case SPChangeType.MoveAway:
					NumRawDeletes++;
					break;
				}
			}
		}

		public void Log()
		{
			try
			{
				ULS.SendTraceTag(833666u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "GetListItemChangesSince [Method={0}][Result={1}][ListId={2}][ChangeToken={3}][MaxChgNumSeen={4}][NumRawChanges={5}][NumRawAdds={6}][NumRawUpds={7}][NumRawDels={8}][NumGLCSAddUpds={9}][NumGLCSDels={10}]", Method, Result, ListId, ChangeToken, MaxChangeNumberSeen, NumRawChanges, NumRawAdds, NumRawUpdates, NumRawDeletes, NumGLCSAddUpdates, NumGLCSDeletes);
			}
			catch
			{
			}
		}
	}

	internal const string GuidFormat = "B";

	internal const string KnowledgeSchemaUrl = "http://schemas.microsoft.com/2008/03/sync/";

	private HttpContext m_context;

	private SPList m_list;

	private string m_viewId = "";

	private SPView m_view;

	private static string[][] s_globalProperties = new string[4][]
	{
		new string[3] { "MinTimeBetweenSyncs", "min-time-between-syncs", "0" },
		new string[3] { "RecommendedTimeBetweenSyncs", "recommended-time-between-syncs", "180" },
		new string[3] { "MaxBulkDocumentSyncSize", "max-bulk-document-sync-size", "500" },
		new string[3] { "MaxRecommendedEmbeddedFileSize", "max-recommended-embedded-file-size", "500" }
	};

	private static SPUrlZone[] s_alternateUrlZoneOrder = new SPUrlZone[5]
	{
		SPUrlZone.Intranet,
		SPUrlZone.Default,
		SPUrlZone.Extranet,
		SPUrlZone.Internet,
		SPUrlZone.Custom
	};

	private SPListItemCollection m_itemsFetched;

	internal HttpContext Context
	{
		get
		{
			if (m_context == null)
			{
				m_context = HttpContext.Current;
			}
			return m_context;
		}
	}

	internal SPWeb Web => List.ParentWeb;

	internal SPList List => m_list;

	internal SPSite Site => List.ParentWeb.Site;

	internal SPView View
	{
		get
		{
			if (List == null)
			{
				throw new ArgumentException("list is null.");
			}
			try
			{
				SPViewCollection views = List.Views;
				if (!string.IsNullOrEmpty(m_viewId) && SPUtility.IsGuid(m_viewId))
				{
					m_view = views[new Guid(m_viewId)];
				}
				else
				{
					m_view = List.DefaultView;
				}
				return m_view;
			}
			catch (ArgumentException)
			{
				throw SoapErrors.MakeCOMException(SoapErrors.SoapErrorsEnum.ViewGone, new object[0]);
			}
		}
	}

	internal SPListItemChangesHelper(HttpContext context, SPList list, string viewId)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_context = context;
		m_list = list;
		m_viewId = viewId;
	}

	internal static string ExtractPagingAttribute(XmlDocument doc)
	{
		if (doc == null)
		{
			return null;
		}
		XmlNode xmlNode = doc.SelectSingleNode("//Paging");
		if (xmlNode != null)
		{
			foreach (XmlAttribute attribute in xmlNode.Attributes)
			{
				if (attribute.Name == "ListItemCollectionPositionNext")
				{
					return attribute.Value;
				}
			}
		}
		return null;
	}

	internal static bool ExtractMandatoryColumns(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//IncludeMandatoryColumns");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml);
			}
		}
		return true;
	}

	internal bool ExtractExpandRecurrence(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//ExpandRecurrence");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml, CultureInfo.InvariantCulture);
			}
		}
		return false;
	}

	internal DateTime ExtractCalendarDateRecurrence(XmlDocument doc)
	{
		DateTime result = DateTime.MinValue;
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//CalendarDate");
			if (xmlNode != null)
			{
				try
				{
					result = Convert.ToDateTime(xmlNode.InnerXml, CultureInfo.CurrentCulture);
				}
				catch (FormatException)
				{
					result = DateTime.MinValue;
				}
			}
		}
		return result;
	}

	internal static bool ExtractIncludeFragments(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//IncludeFragmentChanges");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml, CultureInfo.InvariantCulture);
			}
		}
		return false;
	}

	internal bool ExtractRecurrenceOrderBy(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//RecurrenceOrderBy");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml);
			}
		}
		return false;
	}

	internal bool ExtractExpandUserField(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//ExpandUserField");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml);
			}
		}
		return false;
	}

	internal bool ExtractDatesInUtc(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//DateInUtc");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml);
			}
		}
		return false;
	}

	internal string ExtractViewAttributes(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//ViewAttributes");
			if (xmlNode != null)
			{
				return xmlNode.OuterXml;
			}
		}
		return null;
	}

	internal SPResourcePath ExtractRootFolder(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//Folder");
			if (xmlNode is XmlElement xmlElement)
			{
				if (string.Equals(xmlElement.GetAttribute("IsPath"), bool.TrueString, StringComparison.OrdinalIgnoreCase))
				{
					return SPResourcePath.FromDecodedUrl(xmlElement.InnerText);
				}
				return SPResourcePath.FromLegacyUrl(xmlElement.InnerText);
			}
		}
		return null;
	}

	internal int ExtractMeetingInstanceId(XmlDocument doc)
	{
		if (doc == null)
		{
			return -3;
		}
		int result = -3;
		XmlNode xmlNode = doc.SelectSingleNode("//MeetingInstanceID");
		if (xmlNode != null)
		{
			result = Convert.ToInt32(xmlNode.InnerXml);
		}
		return result;
	}

	internal bool ExtractPermissions(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//IncludePermissions");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml);
			}
		}
		return false;
	}

	internal bool ExtractRemoveInvalidXmlChars(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//RemoveInvalidXmlCharacters");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml, CultureInfo.InvariantCulture);
			}
		}
		return false;
	}

	internal bool ExtractIncludeAttachmentUrls(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//IncludeAttachmentUrls");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml);
			}
		}
		return false;
	}

	internal bool ExtractIncludeAttachmentVersion(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//IncludeAttachmentVersion");
			if (xmlNode != null)
			{
				return Convert.ToBoolean(xmlNode.InnerXml);
			}
		}
		return false;
	}

	internal string ExtractRecurrencePatternXMLVersion(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//RecurrencePatternXMLVersion");
			if (xmlNode != null)
			{
				return xmlNode.InnerXml;
			}
		}
		return null;
	}

	internal string ExtractExtraIds(XmlDocument doc)
	{
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//ExtraIds");
			if (xmlNode != null)
			{
				return xmlNode.InnerXml;
			}
		}
		return null;
	}

	internal SPQuery.SPQueryOpt ExtractOptimizations(XmlDocument doc)
	{
		SPQuery.SPQueryOpt sPQueryOpt = SPQuery.SPQueryOpt.None;
		if (doc != null)
		{
			XmlNode xmlNode = doc.SelectSingleNode("//OptimizeLookups");
			if (xmlNode != null && Convert.ToBoolean(xmlNode.InnerXml, CultureInfo.InvariantCulture))
			{
				sPQueryOpt |= SPQuery.SPQueryOpt.OptimizeLookups;
			}
			xmlNode = doc.SelectSingleNode("//OptimizeFor");
			if (xmlNode != null)
			{
				switch (xmlNode.InnerXml)
				{
				case "ItemIds":
					sPQueryOpt = sPQueryOpt | SPQuery.SPQueryOpt.ItemId | SPQuery.SPQueryOpt.ManyItemIds;
					break;
				case "FolderUrls":
					sPQueryOpt = sPQueryOpt | SPQuery.SPQueryOpt.ManyFolders | SPQuery.SPQueryOpt.IgnoreCollation;
					break;
				}
			}
		}
		return sPQueryOpt;
	}

	private SyncId GetReplicaId(string syncId, bool useKnowledge, SyncKnowledge knowledge, out long changeLogNum)
	{
		bool flag = EnableExtraGrooveInvalidation();
		changeLogNum = 0L;
		if (useKnowledge && knowledge != null)
		{
			ULS.SendTraceTag(17339170u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetReplicaId: Flight={0}, knowledge={1}", flag, ((object)knowledge).ToString());
		}
		if (!useKnowledge || knowledge == null)
		{
			return GetReplicaIdCore(syncId, flag, bInvertParser: false);
		}
		SyncId replicaIdCore = GetReplicaIdCore(syncId, flag, bInvertParser: false);
		changeLogNum = (long)GetChangeNumberFromKnowledge(knowledge, replicaIdCore);
		if (changeLogNum != 0)
		{
			ULS.SendTraceTag(17339201u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Located change log number in knowledge using replicaId. ReplicaId={0}", replicaIdCore.GetGuidId());
			return replicaIdCore;
		}
		Guid guid = ReplicaIdFromKnowledge(knowledge);
		ULS.SendTraceTag(17339202u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find change log number in knowledge using replicaId. ReplicaId={0}, KnowledgeReplicaId={1}", replicaIdCore.GetGuidId(), guid);
		SyncId replicaIdCore2 = GetReplicaIdCore(syncId, bExtraGrooveInvalidation: true, bInvertParser: true);
		changeLogNum = (long)GetChangeNumberFromKnowledge(knowledge, replicaIdCore2);
		if (changeLogNum != 0)
		{
			ULS.SendTraceTag(17339203u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Located change log number in knowledge using replicaIdInverted. ReplicaId={0}", replicaIdCore2.GetGuidId());
			return replicaIdCore2;
		}
		ULS.SendTraceTag(17339204u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find change log number in knowledge using replicaIdInverted. ReplicaId={0}, KnowledgeReplicaId={1}", replicaIdCore2.GetGuidId(), guid);
		SyncId replicaIdCore3 = GetReplicaIdCore(syncId, !flag, bInvertParser: false);
		changeLogNum = (long)GetChangeNumberFromKnowledge(knowledge, replicaIdCore3);
		if (changeLogNum != 0)
		{
			ULS.SendTraceTag(17339205u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Located change log number in knowledge using replicaIdOriginal. ReplicaId={0}", replicaIdCore3.GetGuidId());
			return replicaIdCore3;
		}
		ULS.SendTraceTag(17339206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find change log number in knowledge using replicaIdOriginal. ReplicaId={0}, KnowledgeReplicaId={1}", replicaIdCore3.GetGuidId(), guid);
		return replicaIdCore;
	}

	private SyncId GetReplicaIdCore(string syncId, bool bExtraGrooveInvalidation, bool bInvertParser)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		Guid result = Guid.Empty;
		if (syncId != null && !Guid.TryParse(syncId, out result))
		{
			result = Guid.Empty;
		}
		if (result == Guid.Empty)
		{
			result = Site.ContentDatabase.DatabaseId;
		}
		byte[] array = result.ToByteArray();
		DateTime lastModifiedTimeForSync = Site.ContentDatabase.LastModifiedTimeForSync;
		if (bExtraGrooveInvalidation)
		{
			byte b = 0;
			byte[] array2 = new byte[16];
			byte[] bytes = BitConverter.GetBytes(lastModifiedTimeForSync.Ticks / 10000000);
			bytes.CopyTo(array2, 0);
			BitArray bitArray = new BitArray(array2);
			b += 40;
			bitArray.Set(b, value: true);
			b++;
			bitArray.Set(b, bInvertParser ? (!m_list.ParserDisabled) : m_list.ParserDisabled);
			b++;
			BitArray bitArray2 = new BitArray(array);
			bitArray2.Xor(bitArray);
			bitArray2.CopyTo(array, 0);
			result = new Guid(array);
		}
		else if (lastModifiedTimeForSync != DateTime.MinValue)
		{
			string s = lastModifiedTimeForSync.ToString("yyyyMMdd  HHmmss", CultureInfo.InvariantCulture);
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			byte[] bytes2 = aSCIIEncoding.GetBytes(s);
			int num = bytes2.Length;
			if (num > array.Length)
			{
				num = array.Length;
			}
			for (int i = 0; i < num; i++)
			{
				array[i] ^= bytes2[i];
			}
			result = new Guid(array);
		}
		return new SyncId(result);
	}

	private static Guid ReplicaIdFromKnowledge(SyncKnowledge knowledge)
	{
		try
		{
			if (knowledge != null && knowledge.ReplicaKeyMap != null)
			{
				SyncId val = knowledge.ReplicaKeyMap.LookupReplicaId(1u);
				if (val != (SyncId)null)
				{
					return val.GetGuidId();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17339207u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ReplicaIdFromKnowledge threw an Exception. Message : {0}", ex.Message);
		}
		return Guid.Empty;
	}

	private static bool EnableExtraGrooveInvalidation()
	{
		if (!SPFarm.CheckFlag((ServerDebugFlags)2017))
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableExtraGrooveInvalidation);
			}
			return false;
		}
		return true;
	}

	private static string FormatGuidForXmlOutput(Guid g)
	{
		return g.ToString("B").ToUpperInvariant();
	}

	private void AppendConfigProperties(SPChunkedStringBuffer buf)
	{
		Hashtable properties = SPFarm.Local.Properties;
		string[][] array = s_globalProperties;
		foreach (string[] array2 in array)
		{
			buf.Append(" ");
			buf.Append(array2[0]);
			buf.Append("='");
			if (properties.ContainsKey(array2[1]))
			{
				buf.Append(properties[array2[1]].ToString());
			}
			else
			{
				buf.Append(array2[2].ToString(CultureInfo.InvariantCulture));
			}
			buf.Append("'");
		}
	}

	internal static void AppendAlternateUrls(SPChunkedStringBuffer buf, SPSite site, bool includeAttributeName)
	{
		if (site.HostHeaderIsSiteName)
		{
			return;
		}
		bool flag = true;
		SPAlternateUrlCollection alternateUrls = site.WebApplication.AlternateUrls;
		SPUrlZone[] array = s_alternateUrlZoneOrder;
		foreach (SPUrlZone zone in array)
		{
			SPAlternateUrl responseUrl = alternateUrls.GetResponseUrl(zone, withFallback: false);
			if (responseUrl == null)
			{
				continue;
			}
			if (flag)
			{
				flag = false;
				if (includeAttributeName)
				{
					buf.Append(" AlternateUrls='");
				}
			}
			else
			{
				buf.Append(",");
			}
			buf.Append(responseUrl.Uri.ToString());
		}
		if (!flag && includeAttributeName)
		{
			buf.Append("'");
		}
	}

	private ulong GetChangeNumberFromKnowledge(SyncKnowledge knowledge, SyncId syncId)
	{
		return knowledge.FindMinTickCountForReplica(syncId);
	}

	private bool KnowledgeContainsChange(SyncId replicaId, SyncKnowledge knowledge, Guid itemId, long changeNumber)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (knowledge == null)
		{
			return false;
		}
		try
		{
			uint num = knowledge.ReplicaKeyMap.LookupReplicaKey(replicaId);
			SyncVersion val = new SyncVersion(num, (ulong)changeNumber);
			return knowledge.Contains(replicaId, new SyncId(itemId), val);
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(5563352u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Knowledge contains check threw an Exception. Message : {0}", ex2.Message);
			return false;
		}
	}

	private void OutputXmlForChange(SPGetListItemChangesTelemetry telemetry, SPChange ch, SPChangeType changeType, string strFarmId, SPChunkedStringBuffer itemIds, bool useKnowledge)
	{
		bool flag = false;
		SPChangeItem sPChangeItem = ch as SPChangeItem;
		SPChangeFile sPChangeFile = ch as SPChangeFile;
		SPChangeFolder sPChangeFolder = ch as SPChangeFolder;
		SPChangeView sPChangeView = ch as SPChangeView;
		SPChangeFileFragment sPChangeFileFragment = ch as SPChangeFileFragment;
		bool flag2 = sPChangeItem != null;
		bool flag3 = sPChangeFile != null;
		bool flag4 = sPChangeFolder != null;
		bool flag5 = sPChangeView != null;
		bool flag6 = sPChangeFileFragment != null;
		Guid g = Guid.Empty;
		if (flag2)
		{
			itemIds.Append("<Id");
		}
		else if (flag3)
		{
			itemIds.Append("<File");
		}
		else if (flag4)
		{
			itemIds.Append("<Folder");
		}
		else if (flag5)
		{
			itemIds.Append("<View");
		}
		else
		{
			if (!flag6)
			{
				return;
			}
			itemIds.Append("<FileFragment");
		}
		switch (changeType)
		{
		case SPChangeType.Add:
			itemIds.Append(" ChangeType=\"Add");
			telemetry.NumGLCSAddUpdates++;
			break;
		case SPChangeType.Update:
			itemIds.Append(" ChangeType=\"Update");
			telemetry.NumGLCSAddUpdates++;
			break;
		case SPChangeType.Delete:
			itemIds.Append(" ChangeType=\"Delete");
			telemetry.NumGLCSDeletes++;
			break;
		case SPChangeType.Rename:
			itemIds.Append(" ChangeType=\"Rename");
			telemetry.NumGLCSAddUpdates++;
			break;
		case SPChangeType.MoveAway:
			itemIds.Append(" ChangeType=\"MoveAway");
			telemetry.NumGLCSDeletes++;
			flag = true;
			break;
		case SPChangeType.Restore:
			itemIds.Append(" ChangeType=\"Restore");
			telemetry.NumGLCSAddUpdates++;
			break;
		case SPChangeType.SystemUpdate:
			itemIds.Append(" ChangeType=\"SystemUpdate");
			break;
		default:
			itemIds.Append(" ChangeType=\"Unknown");
			break;
		}
		if (flag && flag2)
		{
			itemIds.Append("\" AfterListId=\"");
			itemIds.Append(sPChangeItem.AfterListId.ToString());
			itemIds.Append("\" AfterItemId=\"");
			itemIds.Append(sPChangeItem.AfterId.ToString(CultureInfo.InvariantCulture));
		}
		if (useKnowledge)
		{
			itemIds.Append("\" ServerChangeUnit=\"");
			itemIds.Append(strFarmId + ':' + ch.ChangeNumber.ToString(NumberFormatInfo.InvariantInfo));
		}
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (flag2)
		{
			text = FormatGuidForXmlOutput(sPChangeItem.UniqueId);
			if (sPChangeItem.TryGetClientId(out g))
			{
				text2 = FormatGuidForXmlOutput(g);
			}
		}
		else if (flag3)
		{
			text = FormatGuidForXmlOutput(sPChangeFile.UniqueId);
			if (sPChangeFile.TryGetClientId(out g))
			{
				text2 = FormatGuidForXmlOutput(g);
			}
			try
			{
				SPFile file = Web.GetFile(sPChangeFile.ServerRelativeUrl);
				bool checkCanGetFileSource = true;
				string serverRelativeUrl = sPChangeFile.ServerRelativeUrl;
				if (serverRelativeUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					checkCanGetFileSource = false;
				}
				if (file.CanOpenFile(checkCanGetFileSource))
				{
					text3 = serverRelativeUrl;
				}
			}
			catch (NotSupportedException)
			{
				ULS.SendTraceTag(833670u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning file url since it is NULL");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(833671u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning file url {0} in results because of exception - {1}", sPChangeFile.ServerRelativeUrl, ex2.Message);
			}
		}
		else if (flag6)
		{
			text = FormatGuidForXmlOutput(sPChangeFileFragment.DocId);
		}
		else if (flag4)
		{
			text = FormatGuidForXmlOutput(sPChangeFolder.UniqueId);
			if (sPChangeFolder.TryGetClientId(out g))
			{
				text2 = FormatGuidForXmlOutput(g);
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPFolder folder = Web.GetFolder(sPChangeFolder.ServerRelativeUrl);
					if (folder.Exists)
					{
						text3 = sPChangeFolder.ServerRelativeUrl;
					}
				}
				catch (NotSupportedException)
				{
					ULS.SendTraceTag(833672u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning folder url since it is NULL");
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(833673u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning folder url {0} in results because of exception - {1}", sPChangeFolder.ServerRelativeUrl, ex4.Message);
				}
			}
		}
		if (text.Length > 0)
		{
			itemIds.Append("\" UniqueId=\"");
			itemIds.Append(text);
		}
		if (text2.Length > 0)
		{
			itemIds.Append("\" MetaInfo_vti_clientid=\"");
			itemIds.Append(text2);
		}
		if (flag5)
		{
			itemIds.Append("\" Id=\"");
			itemIds.Append(FormatGuidForXmlOutput(sPChangeView.Id));
		}
		if (flag2)
		{
			itemIds.Append("\">");
			itemIds.Append(sPChangeItem.Id.ToString(CultureInfo.InvariantCulture));
			itemIds.Append("</Id>\r\n");
			return;
		}
		if (string.IsNullOrEmpty(text3))
		{
			itemIds.Append("\" /> \r\n");
			return;
		}
		itemIds.Append("\">");
		itemIds.AppendXmlValueEncode(text3, removeInvalidXmlChars: true);
		if (flag3)
		{
			itemIds.Append("</File>\r\n");
		}
		else if (flag4)
		{
			itemIds.Append("</Folder>\r\n");
		}
		else if (flag6)
		{
			itemIds.Append("</FileFragment>\r\n");
		}
	}

	private string RemoveXmlNode(string xml, string nodeName)
	{
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer(xml);
		RemoveXmlNode(sPChunkedStringBuffer, nodeName);
		return sPChunkedStringBuffer.ToString();
	}

	private void RemoveXmlNode(SPChunkedStringBuffer xml, string nodeName)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)423445))
		{
			int num = -1;
			num = xml.IndexOf(nodeName, num + 1);
			if (num <= 0)
			{
				return;
			}
			int num2 = num - 1;
			if (xml[num2] != '<')
			{
				throw new Exception("Invalid node");
			}
			int num3 = 1;
			while (num3 != 0)
			{
				num = xml.IndexOf(nodeName, num + 1);
				if (num <= 0)
				{
					throw new Exception("Invalid xml or node");
				}
				if (xml[num - 1] == '<')
				{
					num3++;
					continue;
				}
				if (xml[num - 1] == '/')
				{
					num3--;
					continue;
				}
				throw new Exception("Invalid xml or node");
			}
			num = xml.IndexOf(">", num + 1);
			if (num <= 0)
			{
				throw new Exception("Invalid xml or node");
			}
			int num4 = num;
			xml.Remove(num2, num4 - num2 + 1);
			return;
		}
		int num5 = -1;
		num5 = xml.IndexOf("<" + nodeName, num5 + 1);
		if (num5 <= 0)
		{
			return;
		}
		int num6 = num5;
		num5++;
		int num7 = 1;
		while (num7 != 0)
		{
			num5 = xml.IndexOf(nodeName, num5 + 1);
			if (num5 <= 1)
			{
				return;
			}
			if (xml[num5 - 1] == '<')
			{
				num7++;
			}
			else if (xml[num5 - 1] == '/' && xml[num5 - 2] == '<')
			{
				num7--;
			}
		}
		num5 = xml.IndexOf(">", num5 + 1);
		if (num5 > 0)
		{
			int num8 = num5;
			xml.Remove(num6, num8 - num6 + 1);
		}
	}

	private static string AddIndividualItemsToQuery(Hashtable items, string strQuery)
	{
		StringBuilder stringBuilder = new StringBuilder(items.Count * 75);
		int num = 0;
		bool flag = false;
		IDictionaryEnumerator enumerator = items.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (num == 0)
			{
				if (strQuery != null)
				{
					stringBuilder.Append("<Or>");
					flag = true;
				}
				stringBuilder.Append("<In><FieldRef Name=\"ID\"/><Values>");
			}
			stringBuilder.Append("<Value Type=\"Number\">");
			stringBuilder.Append(enumerator.Key);
			stringBuilder.Append("</Value>");
			num++;
		}
		if (num > 0)
		{
			stringBuilder.Append("</Values></In>");
			if (flag)
			{
				stringBuilder.Append(strQuery);
				stringBuilder.Append("</Or>");
			}
		}
		return stringBuilder.ToString();
	}

	private string ParticipantsFieldConvert(string strContains)
	{
		int num = strContains.IndexOf("#");
		int num2 = strContains.IndexOf(";");
		if (num == -1 || num2 == -1 || num > num2)
		{
			ULS.SendTraceTag(833674u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unexpected Contains parameter has been passed, unable to determine the userid : {0}", strContains);
			throw new ArgumentException("Unable to proceed the operation because the userid could not be resolved.");
		}
		num++;
		int num3 = int.Parse(strContains.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		SPUser byIDNoThrow = Web.SiteUsers.GetByIDNoThrow(num3);
		if (byIDNoThrow == null)
		{
			ULS.SendTraceTag(833675u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unable to find the specified userid: {0}", num3);
			throw new ArgumentException("Unable to proceed the operation because the userid is not valid.");
		}
		SPGroupCollection groups = byIDNoThrow.Groups;
		List<string> list = new List<string>(byIDNoThrow.Groups.Count + 1);
		foreach (SPGroup item in groups)
		{
			list.Add(string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef LookupId=\"True\" Name=\"ParticipantsPicker\"/><Value Type=\"Integer\">{0}</Value></Eq>", new object[1] { item.ID }));
		}
		list.Add(string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef LookupId=\"True\" Name=\"ParticipantsPicker\"/><Value Type=\"Integer\">{0}</Value></Eq>", new object[1] { byIDNoThrow.ID }));
		StringBuilder stringBuilder = new StringBuilder();
		BuildOrQuery(stringBuilder, 0, list.Count, list);
		return stringBuilder.ToString();
	}

	private void BuildOrQuery(StringBuilder sb, int start, int len, List<string> list)
	{
		if (len == 1)
		{
			sb.Append(list[start]);
			return;
		}
		int num = len / 2;
		sb.Append("<Or>");
		BuildOrQuery(sb, start, num, list);
		BuildOrQuery(sb, start + num, len - num, list);
		sb.Append("</Or>");
	}

	private SPChunkedStringBuffer MergeQueryResults(SPChunkedStringBuffer oldResults, SPChunkedStringBuffer newResults)
	{
		if (oldResults == null)
		{
			throw SPUtility.GetStandardArgumentNullException("oldResults");
		}
		if (newResults == null)
		{
			return oldResults;
		}
		int num = oldResults.IndexOf("<z:row ");
		int num2 = oldResults.IndexOf("<rs:data ItemCount=\"");
		int num3 = oldResults.LastIndexOf("</rs:data>");
		int result = -1;
		if (num != -1 && num2 != -1)
		{
			num2 += "<rs:data ItemCount=\"".Length;
			int num4 = oldResults.IndexOf("\"", num2);
			if (num4 != -1 && num4 >= num2 && !int.TryParse(oldResults.Substring(num2, num4 - num2), out result))
			{
				result = -1;
			}
		}
		if (result == -1 || result == 0)
		{
			return newResults;
		}
		int num5 = newResults.IndexOf("<z:row ");
		int num6 = newResults.IndexOf("<rs:data ItemCount=\"");
		int num7 = -1;
		int result2 = -1;
		if (num5 != -1 && num6 != -1)
		{
			num6 += "<rs:data ItemCount=\"".Length;
			num7 = newResults.IndexOf("\"", num6);
			if (num7 != -1 && num7 >= num6 && !int.TryParse(newResults.Substring(num6, num7 - num6), out result2))
			{
				result2 = -1;
			}
		}
		if (result2 == -1 || result2 == 0)
		{
			return oldResults;
		}
		result2 += result;
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer(oldResults.Length + newResults.Length);
		sPChunkedStringBuffer.Append(newResults, 0, num6);
		sPChunkedStringBuffer.Append(result2.ToString(CultureInfo.InvariantCulture));
		sPChunkedStringBuffer.Append(newResults, num7, num5 - num7);
		sPChunkedStringBuffer.Append(oldResults, num, num3 - num);
		sPChunkedStringBuffer.Append(newResults, num5, newResults.Length - num5);
		return sPChunkedStringBuffer;
	}

	private bool IsUserInfoList(SPList list)
	{
		return list.IsUserInformationList;
	}

	private string GetViewFields(string strViewFields, SPList list)
	{
		MemoryStream memoryStream = new MemoryStream();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.Unicode);
		string text;
		try
		{
			if (list == null || !XmlUtil.AssertNotEmpty(strViewFields))
			{
				return null;
			}
			text = XmlUtil.GetElementInnerXml(strViewFields, "ViewFields");
			if (!XmlUtil.AssertNotEmpty(text))
			{
				SPFieldCollection fields = list.Fields;
				for (int i = 0; i < fields.Count; i++)
				{
					string internalName = fields[i].InternalName;
					if (internalName != "Edit" && internalName != "InstanceID" && internalName != "LinkToTemplateURL")
					{
						xmlTextWriter.WriteStartElement("FieldRef");
						xmlTextWriter.WriteAttributeString(null, "Name", null, internalName);
						xmlTextWriter.WriteEndElement();
					}
				}
				xmlTextWriter.Flush();
				memoryStream.Position = 0L;
				using StreamReader streamReader = new StreamReader(memoryStream);
				text = streamReader.ReadToEnd();
			}
		}
		finally
		{
			xmlTextWriter?.Close();
			memoryStream?.Close();
		}
		return text;
	}

	private void RenameXmlTagName(SPChunkedStringBuffer bufData)
	{
		string value = "<xml";
		int num = bufData.IndexOf(value);
		bufData.Remove(num, 4);
		bufData.Insert(num, "<listitems");
		int num2 = bufData.LastIndexOf("</xml>");
		bufData.Remove(num2, 6);
		bufData.Insert(num2, "</listitems>");
		bufData.Truncate(num2 + "</listitems>".Length);
	}

	private void RemoveNodesWithPrefix(XmlTextReader reader, XmlTextWriter writer, string prefix)
	{
		while (reader.Read())
		{
			if (reader.Prefix != prefix)
			{
				writer.WriteNode(reader, defattr: true);
			}
		}
	}

	internal SPChunkedStringBuffer ExecuteQueryOnItems(SPChunkedStringBuffer oldResults, Hashtable updates, Hashtable deletes, Hashtable extras, string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strContains, SPQuery.SPQueryOpt queryOpts, bool useKnowledge)
	{
		SPChunkedStringBuffer sPChunkedStringBuffer = null;
		string text = null;
		if (XmlUtil.AssertNotEmpty(strQuery))
		{
			strContains = XmlUtil.GetElementInnerXml(strQuery, "Where");
			text = RemoveXmlNode(strQuery, "Where");
			text = XmlUtil.GetElementInnerXml(text, "Query");
		}
		else if ((queryOpts & (SPQuery.SPQueryOpt.ItemId | SPQuery.SPQueryOpt.ManyItemIds)) == (SPQuery.SPQueryOpt.ItemId | SPQuery.SPQueryOpt.ManyItemIds))
		{
			text = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
		}
		else if ((queryOpts & (SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.ManyFolders)) == (SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.ManyFolders))
		{
			text = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"FileLeafRef\" /></OrderBy>";
		}
		strQuery = ((updates == null || updates.Count <= 0) ? null : AddIndividualItemsToQuery(updates, null));
		if (strContains != null && strContains.Length > 0)
		{
			if (strContains.StartsWith("<Contains><FieldRef Name=\"Participants\" /><Value Type=\"Note\">") && strContains.EndsWith("</Value></Contains>"))
			{
				strContains = ParticipantsFieldConvert(strContains);
			}
			strQuery = ((!string.IsNullOrEmpty(strQuery)) ? ("<And>" + strContains + strQuery + "</And>") : strContains);
		}
		if (extras != null && extras.Count > 0)
		{
			strQuery = AddIndividualItemsToQuery(extras, strQuery);
		}
		if (!string.IsNullOrEmpty(strQuery))
		{
			strQuery = "<Query>" + text + "<Where>" + strQuery + "</Where></Query>";
		}
		else
		{
			if (string.IsNullOrEmpty(text))
			{
				bool flag = false;
				if (!string.IsNullOrEmpty(strQueryOptions) && !SPFarm.CheckFlag((ServerDebugFlags)5009))
				{
					string elementInnerXml = XmlUtil.GetElementInnerXml(strQueryOptions, "RecurrenceOrderBy");
					if (!string.IsNullOrEmpty(elementInnerXml) && bool.TryParse(elementInnerXml, out var result))
					{
						flag = result;
					}
				}
				text = (flag ? string.Empty : "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>");
			}
			strQuery = "<Query>" + text + "</Query>";
		}
		try
		{
			sPChunkedStringBuffer = ExecuteQuery(bUseDefaultViewQueryWhenEmpty: false, null, strListName, strViewName, strQuery, strViewFields, strRowLimit, null, strQueryOptions, strContains, null, queryOpts, useKnowledge ? updates : null);
		}
		catch (FileNotFoundException)
		{
			throw SoapErrors.MakeCOMException(SoapErrors.SoapErrorsEnum.ListGone, new object[0]);
		}
		if (updates != null && updates.Count > 0 && ((deletes != null && deletes.Count > 0) || (extras != null && extras.Count > 0)))
		{
			foreach (SPListItem item in m_itemsFetched)
			{
				deletes?.Remove(item.ID);
				extras?.Remove(item.ID);
			}
		}
		if (oldResults != null)
		{
			SPChunkedStringBuffer sPChunkedStringBuffer2 = null;
			try
			{
				sPChunkedStringBuffer2 = MergeQueryResults(oldResults, sPChunkedStringBuffer);
			}
			finally
			{
				sPChunkedStringBuffer.Dispose();
				sPChunkedStringBuffer = sPChunkedStringBuffer2;
			}
		}
		return sPChunkedStringBuffer;
	}

	internal SPChunkedStringBuffer ExecuteQuery(bool bUseDefaultViewQueryWhenEmpty, string strRootFolder, string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strSince, string strQueryOptions, string strContains, SPWeb web, SPQuery.SPQueryOpt queryOpts, Hashtable updates)
	{
		SPWeb sPWeb = null;
		SPList sPList = null;
		uint num = 0u;
		string text = "";
		string text2 = "";
		bool includeMandatoryColumns = true;
		bool recurrenceOrderBy = false;
		bool expandUserField = false;
		bool datesInUtc = false;
		bool individualProperties = false;
		bool flag = false;
		bool includeAttachmentUrls = false;
		bool includeAttachmentVersion = false;
		bool isRecurrencePatternV = false;
		bool flag2 = false;
		int num2 = -3;
		SPListItemCollectionPosition listItemCollectionPosition = null;
		string text3 = null;
		DateTime dateTime = DateTime.MinValue;
		bool set = false;
		SPResourcePath sPResourcePath = SPResourcePath.FromLegacyUrl(strRootFolder);
		sPList = List;
		sPWeb = ((web != null) ? web : Web);
		bool flag3 = IsUserInfoList(sPList);
		SPQuery sPQuery = new SPQuery();
		num = (XmlUtil.AssertNotEmpty(strRowLimit) ? Convert.ToUInt32(strRowLimit) : ((View == null) ? sPQuery.RowLimit : View.RowLimit));
		if (!XmlUtil.AssertNotEmpty(strViewFields))
		{
			text = ((View == null) ? sPQuery.ViewFields : View.ViewFields.SchemaXml);
		}
		else
		{
			text = GetViewFields(strViewFields, List);
			if (XmlUtil.GetElementAttrXml(strViewFields, "ViewFields", "Properties") != null)
			{
				individualProperties = true;
			}
		}
		if (!XmlUtil.AssertNotEmpty(strQuery))
		{
			text2 = ((!bUseDefaultViewQueryWhenEmpty || View == null) ? sPQuery.Query : View.Query);
		}
		else
		{
			text2 = XmlUtil.GetElementInnerXml(strQuery, "Query");
			if (!XmlUtil.AssertNotEmpty(text2) && bUseDefaultViewQueryWhenEmpty && View != null)
			{
				text2 = View.Query;
			}
		}
		string value = "";
		if (strSince != null)
		{
			TimeSpan value2 = new TimeSpan(0, 1, 30);
			value = SPUtility.CreateISO8601DateTimeFromSystemDateTime(SPUtility.GetServerNow(sPWeb).Subtract(value2));
		}
		if (strQueryOptions != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			StringReader input = new StringReader(strQueryOptions);
			XmlReader reader = XmlReader.Create(input);
			xmlDocument.Load(reader);
			string text4 = ExtractPagingAttribute(xmlDocument);
			if (text4 != null)
			{
				listItemCollectionPosition = new SPListItemCollectionPosition(text4);
			}
			if (sPResourcePath == null)
			{
				sPResourcePath = ExtractRootFolder(xmlDocument);
			}
			if (text3 == null)
			{
				text3 = ExtractViewAttributes(xmlDocument);
			}
			flag2 = ExtractExpandRecurrence(xmlDocument);
			includeMandatoryColumns = ExtractMandatoryColumns(xmlDocument);
			expandUserField = ExtractExpandUserField(xmlDocument);
			datesInUtc = ExtractDatesInUtc(xmlDocument);
			num2 = ExtractMeetingInstanceId(xmlDocument);
			recurrenceOrderBy = ExtractRecurrenceOrderBy(xmlDocument);
			flag = ExtractPermissions(xmlDocument);
			includeAttachmentUrls = ExtractIncludeAttachmentUrls(xmlDocument);
			includeAttachmentVersion = ExtractIncludeAttachmentVersion(xmlDocument);
			isRecurrencePatternV = ExtractRecurrencePatternXMLVersion(xmlDocument) == "v3";
			dateTime = ExtractCalendarDateRecurrence(xmlDocument);
			set = ExtractRemoveInvalidXmlChars(xmlDocument);
		}
		if (num2 == -3 && (Context == null || Context.Request.Cookies == null || Context.Request.Cookies.Count == 0))
		{
			num2 = -1;
		}
		if (flag3)
		{
			flag = false;
		}
		if (sPList.HasExternalDataSource && View != null && XmlUtil.AssertNotEmpty(View.Method))
		{
			sPQuery.Method = View.Method;
		}
		sPQuery.ViewFields = text;
		sPQuery.Query = text2;
		sPQuery.RowLimit = num;
		sPQuery.ListItemCollectionPosition = listItemCollectionPosition;
		sPQuery.MeetingInstanceId = num2;
		sPQuery.RecurrenceOrderBy = recurrenceOrderBy;
		sPQuery.ExpandUserField = expandUserField;
		sPQuery.DatesInUtc = datesInUtc;
		sPQuery.IndividualProperties = individualProperties;
		sPQuery.IncludePermissions = flag;
		if (flag)
		{
			sPQuery.IncludeAllUserPermissions = true;
		}
		sPQuery.IncludeAttachmentUrls = includeAttachmentUrls;
		sPQuery.IncludeAttachmentVersion = includeAttachmentVersion;
		if (flag2)
		{
			sPQuery.ExpandRecurrence = flag2;
			if (dateTime != DateTime.MinValue)
			{
				sPQuery.CalendarDate = dateTime;
			}
		}
		sPQuery.QueryOpt = queryOpts;
		if (text3 == null && bUseDefaultViewQueryWhenEmpty && View != null)
		{
			text3 = View.SchemaXml;
		}
		if (text3 != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using StringWriter w = new StringWriter(stringBuilder);
			using XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
			if (XmlUtil.CopyXmlElementStartTag2Writer(xmlTextWriter, text3, bIncStartTag: false))
			{
				xmlTextWriter.Flush();
				sPQuery.ViewAttributes = stringBuilder.ToString();
			}
		}
		sPQuery.IncludeMandatoryColumns = includeMandatoryColumns;
		if (sPResourcePath != null)
		{
			sPQuery.Folder = sPWeb.GetFolder(sPResourcePath);
		}
		m_itemsFetched = List.GetItems(sPQuery);
		m_itemsFetched.IsRecurrencePatternV3 = isRecurrencePatternV;
		XmlHelperFlags target = XmlHelperFlags.AllowRichText;
		target = target.SetFlag(XmlHelperFlags.RemoveInvalidXmlChars, set);
		SPChunkedStringBuffer sPChunkedStringBuffer = m_itemsFetched.GetXmlInternal(updates, target);
		if (strSince != null)
		{
			RenameXmlTagName(sPChunkedStringBuffer);
			SPXmlTextReader sPXmlTextReader = null;
			SPXmlTextWriter sPXmlTextWriter = null;
			SPChunkedStringBuffer sPChunkedStringBuffer2 = null;
			try
			{
				sPXmlTextReader = new SPXmlTextReader(sPChunkedStringBuffer);
				sPXmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
				sPChunkedStringBuffer2 = new SPChunkedStringBuffer(sPChunkedStringBuffer.Length);
				sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer2);
				sPXmlTextReader.MoveToContent();
				if (sPXmlTextReader.NodeType == XmlNodeType.Element && sPXmlTextReader.IsStartElement())
				{
					sPXmlTextWriter.WriteStartElement(sPXmlTextReader.Name);
					sPXmlTextWriter.WriteAttributes(sPXmlTextReader, defattr: true);
					sPXmlTextWriter.WriteAttributeString("TimeStamp", value);
					RemoveNodesWithPrefix(sPXmlTextReader, sPXmlTextWriter, "s");
					DateTime dateTime2 = DateTime.Parse(strSince).ToUniversalTime();
					DateTime lastItemDeletedDate = sPList.LastItemDeletedDate;
					if (lastItemDeletedDate > dateTime2)
					{
						SPQuery sPQuery2 = new SPQuery();
						sPQuery2.ViewFields = "<FieldRef Name=\"ID\" />";
						if (strContains == null)
						{
							sPQuery2.Query = "<OrderBy><FieldRef Name=\"ID\" /></OrderBy>";
						}
						else
						{
							sPQuery2.Query = "<Where>" + strContains + "</Where><OrderBy><FieldRef Name=\"ID\" /></OrderBy>";
						}
						sPQuery2.RowLimit = 0u;
						sPQuery2.DatesInUtc = strSince != null;
						sPQuery2.ListItemCollectionPosition = null;
						sPQuery2.ViewAttributes = sPQuery.ViewAttributes;
						using SPChunkedStringBuffer buf = List.GetItems(sPQuery2).GetXmlInternal(null, target);
						using SPXmlTextReader sPXmlTextReader2 = new SPXmlTextReader(buf);
						sPXmlTextReader2.WhitespaceHandling = WhitespaceHandling.Significant;
						sPXmlTextReader2.MoveToContent();
						if (sPXmlTextReader2.NodeType == XmlNodeType.Element && sPXmlTextReader2.IsStartElement())
						{
							RemoveNodesWithPrefix(sPXmlTextReader2, sPXmlTextWriter, "s");
						}
					}
					sPXmlTextWriter.WriteEndElement();
				}
				sPXmlTextWriter.Flush();
			}
			finally
			{
				sPXmlTextWriter?.Close();
				sPXmlTextReader?.Close();
				sPChunkedStringBuffer?.Dispose();
			}
			sPChunkedStringBuffer = sPChunkedStringBuffer2;
		}
		else
		{
			RemoveXmlNode(sPChunkedStringBuffer, "s:Schema");
			RenameXmlTagName(sPChunkedStringBuffer);
		}
		return sPChunkedStringBuffer;
	}

	private bool ReadXmlNode(XmlReader xrdr, string strName, XmlNodeType type = XmlNodeType.Element)
	{
		bool flag = xrdr.Read();
		if (flag)
		{
			flag = xrdr.NodeType == type && xrdr.Name == strName;
		}
		return flag;
	}

	private bool SetChangeQueryScope(SPChangeQuery query, string strQuery)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)5015))
		{
			return false;
		}
		HttpContext current = HttpContext.Current;
		if (current == null || current.Request == null)
		{
			return false;
		}
		string userAgent = current.Request.UserAgent;
		if (userAgent == null || userAgent.Length == 0 || 0 > userAgent.IndexOf("OneNote", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (strQuery == null || strQuery.Length == 0)
		{
			return false;
		}
		bool result = false;
		StringReader stringReader = new StringReader(strQuery);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		XmlReader xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
		try
		{
			XmlNodeType xmlNodeType = xmlReader.MoveToContent();
			string text2;
			if (xmlNodeType == XmlNodeType.Element && xmlReader.Name == "Query" && ReadXmlNode(xmlReader, "Where") && ReadXmlNode(xmlReader, "BeginsWith") && ReadXmlNode(xmlReader, "FieldRef") && !(xmlReader["Name"] != "FileRef") && (xmlReader.IsEmptyElement || ReadXmlNode(xmlReader, "FieldRef", XmlNodeType.EndElement)) && ReadXmlNode(xmlReader, "Value"))
			{
				string text = xmlReader.ReadElementContentAsString();
				if (text != null && text.Length != 0 && xmlReader.NodeType == XmlNodeType.EndElement && !(xmlReader.Name != "BeginsWith") && ReadXmlNode(xmlReader, "Where", XmlNodeType.EndElement))
				{
					text2 = Web.GetServerRelativeUrlFromUrl(text);
					if (text2 != null && text2.Length != 0)
					{
						if (!text2.StartsWith("/", StringComparison.Ordinal))
						{
							goto IL_01c8;
						}
						text2 = text2.Substring(1);
						if (text2.Length != 0)
						{
							goto IL_01c8;
						}
					}
				}
			}
			goto end_IL_0078;
			IL_01c8:
			query.PathLike = text2;
			query.RecursiveAll = true;
			query.RequireSecurityTrim = false;
			result = true;
			end_IL_0078:;
		}
		catch
		{
		}
		finally
		{
			xmlReader.Close();
			stringReader.Close();
		}
		return result;
	}

	public SPChunkedStringBuffer GetListItemChangesSinceTokenCore(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strChangeToken, string strContains, SyncKnowledge knowledge, string strSyncScope, bool useKnowledge)
	{
		SPGetListItemChangesTelemetry sPGetListItemChangesTelemetry = new SPGetListItemChangesTelemetry();
		SPChunkedStringBuffer sPChunkedStringBuffer = null;
		SPList sPList = null;
		SPChunkedStringBuffer sPChunkedStringBuffer2 = null;
		SPChunkedStringBuffer sPChunkedStringBuffer3 = null;
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		SPQuery.SPQueryOpt sPQueryOpt = SPQuery.SPQueryOpt.None;
		Hashtable hashtable = null;
		Hashtable hashtable2 = null;
		Hashtable hashtable3 = null;
		bool flag4 = false;
		bool flag5 = false;
		string text = "<listitems xmlns:rs='urn:schemas-microsoft-com:rowset'>\r\n<Changes>\r\n<Id ChangeType=\"Restore\"/>\r\n</Changes>\r\n<rs:data ItemCount=\"0\">\r\n</rs:data>\r\n</listitems>";
		Dictionary<Guid, SPChange> dictionary = null;
		bool flag6 = false;
		SyncKnowledge val = null;
		uint num = 40u;
		try
		{
			string databaseInformation = Site.ContentDatabase.GetDatabaseInformation("SyncId_For_SplitDB");
			long changeLogNum = 0L;
			SyncId replicaId = GetReplicaId(databaseInformation, useKnowledge, knowledge, out changeLogNum);
			string strFarmId = FormatGuidForXmlOutput(replicaId.GetGuidId());
			if (XmlUtil.AssertNotEmpty(strQueryOptions))
			{
				XmlDocument xmlDocument = new XmlDocument();
				StringReader input = new StringReader(strQueryOptions);
				XmlReader reader = XmlReader.Create(input);
				xmlDocument.Load(reader);
				string text2 = ExtractPagingAttribute(xmlDocument);
				if (text2 != null)
				{
					flag3 = true;
				}
				if (flag3 && useKnowledge && knowledge != null)
				{
					throw new ArgumentException(SPResource.GetString("SoapMethodKnowledgePagingError"));
				}
				string text3 = ExtractExtraIds(xmlDocument);
				if (text3 != null)
				{
					hashtable3 = new Hashtable();
					string[] array = text3.Split(',');
					foreach (string s in array)
					{
						hashtable3[int.Parse(s)] = true;
					}
				}
				sPQueryOpt = ExtractOptimizations(xmlDocument);
				if (sPQueryOpt == SPQuery.SPQueryOpt.None && !XmlUtil.AssertNotEmpty(strQuery) && !ExtractRecurrenceOrderBy(xmlDocument))
				{
					sPQueryOpt = SPQuery.SPQueryOpt.ItemId | SPQuery.SPQueryOpt.ManyItemIds;
				}
				flag4 = ExtractIncludeFragments(xmlDocument);
			}
			else
			{
				strQueryOptions = "<QueryOptions>";
				strQueryOptions += "<RecurrenceOrderBy>TRUE</RecurrenceOrderBy>";
				strQueryOptions += "<ViewAttributes Scope=\"RecursiveAll\" />";
				strQueryOptions += "<DateInUtc>TRUE</DateInUtc>";
				strQueryOptions += "<IncludePermissions>TRUE</IncludePermissions>";
				strQueryOptions += "<IncludeAttachmentUrls>TRUE</IncludeAttachmentUrls>";
				strQueryOptions += "<IncludeAttachmentVersion>TRUE</IncludeAttachmentVersion>";
				strQueryOptions += "<RecurrencePatternXMLVersion>v3</RecurrencePatternXMLVersion>";
				strQueryOptions += "<ExpandUserField>TRUE</ExpandUserField>";
				strQueryOptions += "<MeetingInstanceID>-1</MeetingInstanceID>";
				strQueryOptions += "</QueryOptions>";
				flag4 = false;
			}
			if (string.IsNullOrEmpty(strRowLimit))
			{
				strRowLimit = "0";
			}
			if (!flag3)
			{
				sPChunkedStringBuffer2 = new SPChunkedStringBuffer(1024);
				sPChunkedStringBuffer3 = new SPChunkedStringBuffer(4096);
				AppendConfigProperties(sPChunkedStringBuffer2);
				AppendAlternateUrls(sPChunkedStringBuffer2, Site, includeAttributeName: true);
			}
			SPChangeToken sPChangeToken = null;
			bool flag7 = false;
			SPChangeCollection sPChangeCollection = null;
			if (strChangeToken == null && knowledge == null)
			{
				sPList = List;
				sPChangeToken = sPList.CurrentChangeToken;
				if (!useKnowledge)
				{
					flag2 = true;
				}
				if (sPList.ItemCount > 0)
				{
					flag = false;
				}
				sPGetListItemChangesTelemetry.Method = "FullSync-NoChangeToken-NoKnowledge";
				sPGetListItemChangesTelemetry.ListId = sPList.ID;
				SQM.DpIncrementOne(SQMDP.DATAID_REQUESTINITIALSYNC);
				flag6 = true;
			}
			else
			{
				if (!useKnowledge)
				{
					sPChangeToken = new SPChangeToken(strChangeToken);
					sPGetListItemChangesTelemetry.Method = "SyncFromChangeToken";
					sPGetListItemChangesTelemetry.ChangeToken = sPChangeToken.ToString();
				}
				bool flag8 = false;
				if (SPUtility.TryParseGuid(strListName, out var guid))
				{
					flag8 = true;
				}
				if (!flag8)
				{
					sPList = List;
					sPGetListItemChangesTelemetry.ListId = sPList.ID;
				}
				else
				{
					sPGetListItemChangesTelemetry.ListId = guid;
				}
				if (useKnowledge)
				{
					if (changeLogNum == 0)
					{
						ULS.SendTraceTag(3248970u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to find change log number. Content Database [{0}] may have been restored. Url: [{1}]", Site.ContentDatabase.Name, Site.Url);
						sPGetListItemChangesTelemetry.Method = "FullSync-RestoreFromKnowledge1";
						SPChunkedStringBuffer sPChunkedStringBuffer4 = new SPChunkedStringBuffer(text.Length);
						sPChunkedStringBuffer4.Append(text);
						return sPChunkedStringBuffer4;
					}
					sPChangeToken = new SPChangeToken(SPChangeCollection.CollectionScope.List, flag8 ? guid : sPList.ID, changeLogNum);
					sPGetListItemChangesTelemetry.Method = "SyncFromKnowledge";
					sPGetListItemChangesTelemetry.ChangeToken = sPChangeToken.ToString();
				}
				bool flag9 = false;
				SPChangeQuery sPChangeQuery;
				try
				{
					sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: false, AllChangeTypes: true);
					sPChangeQuery.Item = true;
					sPChangeQuery.List = true;
					sPChangeQuery.FileFragment = flag4;
					sPChangeQuery.FetchLimit = 80L;
					if (useKnowledge)
					{
						sPChangeQuery.File = true;
						sPChangeQuery.Folder = true;
						sPChangeQuery.View = true;
					}
					else
					{
						flag9 = SetChangeQueryScope(sPChangeQuery, strQuery);
					}
					sPChangeQuery.ChangeTokenStart = sPChangeToken;
					sPChangeCollection = new SPChangeCollection(Site, flag8 ? guid : sPList.ID, sPChangeQuery);
					flag7 = sPChangeCollection.Count > 0;
				}
				catch (SPException ex)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_REQUESTSYNCNOCHANGE);
					string text4 = "<listitems xmlns:rs='urn:schemas-microsoft-com:rowset'>\r\n<Changes>\r\n<Id ChangeType=\"InvalidToken\"";
					if (ex is SPInvalidChangeTokenException ex2 && ex.ErrorCode == -2130575172)
					{
						text4 = text4 + " MinimumChangeNumber=\"" + ex2.MinimumChangeNumber + "\"";
					}
					sPGetListItemChangesTelemetry.Method = "Resync";
					text4 += "/>\r\n</Changes>\r\n<rs:data ItemCount=\"0\">\r\n</rs:data>\r\n</listitems>";
					if (sPChunkedStringBuffer != null)
					{
						sPChunkedStringBuffer.Clear();
					}
					else
					{
						sPChunkedStringBuffer = new SPChunkedStringBuffer(text4.Length);
					}
					sPChunkedStringBuffer.Append(text4);
					return sPChunkedStringBuffer;
				}
				if (flag7)
				{
					if (flag8)
					{
						sPList = List;
					}
					hashtable = new Hashtable();
					hashtable2 = new Hashtable();
					dictionary = new Dictionary<Guid, SPChange>();
					uint num2 = Convert.ToUInt32(strRowLimit);
					if (num2 != 0)
					{
						if (hashtable3 != null)
						{
							if (num2 <= (uint)hashtable3.Count)
							{
								flag7 = false;
							}
							else
							{
								num2 -= (uint)hashtable3.Count;
							}
						}
						if (num2 < num)
						{
							num = num2;
						}
					}
					SQM.DpIncrementOne(SQMDP.DATAID_REQUESTSYNCWITHCHANGE);
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_REQUESTSYNCNOCHANGE);
				}
				while (flag7)
				{
					sPGetListItemChangesTelemetry.AddRawChanges(sPChangeCollection);
					foreach (SPChange item in sPChangeCollection)
					{
						if (item is SPChangeItem)
						{
							SPChangeItem sPChangeItem = (SPChangeItem)item;
							if (useKnowledge && KnowledgeContainsChange(replicaId, knowledge, sPChangeItem.UniqueId, sPChangeItem.ChangeNumber))
							{
								continue;
							}
							int num3 = -1;
							try
							{
								num3 = sPChangeItem.Id;
							}
							catch (NotSupportedException ex3)
							{
								ULS.SendTraceTag(4581206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to process a change. Change = {0}. {1}", new object[2]
								{
									sPChangeItem.ChangeNumber.ToString(CultureInfo.InvariantCulture),
									ex3.ToString()
								}));
							}
							if (num3 == -1)
							{
								continue;
							}
							flag6 = true;
							switch (sPChangeItem.ChangeType)
							{
							case SPChangeType.Delete:
								hashtable[sPChangeItem.Id] = item;
								continue;
							case SPChangeType.MoveAway:
								if (!flag3)
								{
									OutputXmlForChange(sPGetListItemChangesTelemetry, sPChangeItem, sPChangeItem.ChangeType, strFarmId, sPChunkedStringBuffer3, useKnowledge);
								}
								hashtable.Remove(sPChangeItem.Id);
								continue;
							case SPChangeType.Restore:
								if (!flag3)
								{
									OutputXmlForChange(sPGetListItemChangesTelemetry, sPChangeItem, sPChangeItem.ChangeType, strFarmId, sPChunkedStringBuffer3, useKnowledge);
								}
								if (!useKnowledge)
								{
									hashtable[sPChangeItem.Id] = item;
								}
								break;
							case SPChangeType.SystemUpdate:
								if (!flag3)
								{
									OutputXmlForChange(sPGetListItemChangesTelemetry, sPChangeItem, sPChangeItem.ChangeType, strFarmId, sPChunkedStringBuffer3, useKnowledge);
								}
								if (!useKnowledge)
								{
									hashtable[sPChangeItem.Id] = item;
								}
								break;
							case SPChangeType.Rename:
								if (!flag3)
								{
									OutputXmlForChange(sPGetListItemChangesTelemetry, sPChangeItem, sPChangeItem.ChangeType, strFarmId, sPChunkedStringBuffer3, useKnowledge);
								}
								if (!useKnowledge)
								{
									hashtable[sPChangeItem.Id] = item;
								}
								break;
							case SPChangeType.Update:
								if (!useKnowledge)
								{
									hashtable[sPChangeItem.Id] = item;
								}
								break;
							}
							hashtable2[sPChangeItem.Id] = item;
							if (hashtable2.Count == num)
							{
								int num4 = 0;
								if (hashtable3 != null)
								{
									num4 = hashtable3.Count;
								}
								sPGetListItemChangesTelemetry.NumGLCSAddUpdates += hashtable2.Count;
								if (hashtable3 != null)
								{
									sPGetListItemChangesTelemetry.NumGLCSAddUpdates += hashtable3.Count;
								}
								SPChunkedStringBuffer sPChunkedStringBuffer5 = sPChunkedStringBuffer;
								sPChunkedStringBuffer = ExecuteQueryOnItems(sPChunkedStringBuffer5, hashtable2, hashtable, hashtable3, strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strContains, sPQueryOpt, useKnowledge);
								sPChunkedStringBuffer5?.Dispose();
								hashtable2.Clear();
								if (hashtable3 != null)
								{
									num4 -= hashtable3.Count;
									hashtable3 = null;
								}
								flag = true;
								if (m_itemsFetched.Count > num4 || (m_itemsFetched.ListItemCollectionPosition != null && m_itemsFetched.ListItemCollectionPosition.PagingInfo != null))
								{
									sPChangeToken = item.ChangeToken;
									goto end_IL_0a85;
								}
							}
							else
							{
								flag = false;
							}
						}
						else if (item is SPChangeFile || item is SPChangeFolder || item is SPChangeView)
						{
							Guid guid2 = ((item is SPChangeFile) ? ((SPChangeFile)item).UniqueId : ((item is SPChangeFolder) ? ((SPChangeFolder)item).UniqueId : ((!(item is SPChangeView)) ? Guid.NewGuid() : ((SPChangeView)item).Id)));
							if (!useKnowledge || KnowledgeContainsChange(replicaId, knowledge, guid2, item.ChangeNumber))
							{
								continue;
							}
							if (item is SPChangeView && (item.ChangeType == SPChangeType.Add || item.ChangeType == SPChangeType.Update || item.ChangeType == SPChangeType.Rename || item.ChangeType == SPChangeType.SystemUpdate))
							{
								bool flag10 = true;
								try
								{
									SPView sPView = sPList.LightweightViews[guid2];
									if (sPView == null)
									{
										flag10 = false;
									}
								}
								catch
								{
									flag10 = false;
								}
								if (!flag10)
								{
									continue;
								}
							}
							flag6 = true;
							dictionary[guid2] = item;
						}
						else if (item is SPChangeFileFragment)
						{
							dictionary[Guid.NewGuid()] = item;
						}
						else
						{
							if (!(item is SPChangeList))
							{
								continue;
							}
							if (item.ChangeType == SPChangeType.Update)
							{
								if (!flag2 && !useKnowledge)
								{
									flag2 = true;
								}
								flag6 = true;
								if (useKnowledge)
								{
									flag5 = true;
								}
							}
							else if (item.ChangeType == SPChangeType.Restore)
							{
								ULS.SendTraceTag(3248971u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPChangeType.Restore was found. Content Database: [{0}], Url: [{1}]", Site.ContentDatabase.Name, Site.Url);
								if (useKnowledge)
								{
									sPGetListItemChangesTelemetry.Method = "FullSync-RestoreFromKnowledge2";
								}
								else
								{
									sPGetListItemChangesTelemetry.Method = "FullSync-RestoreFromChangeToken2";
								}
								SPChunkedStringBuffer sPChunkedStringBuffer6 = new SPChunkedStringBuffer(text.Length);
								sPChunkedStringBuffer6.Append(text);
								return sPChunkedStringBuffer6;
							}
						}
					}
					sPChangeToken = sPChangeCollection.LastChangeToken;
					if (sPChangeCollection.Count > 0)
					{
						if (flag9)
						{
							sPChangeQuery.ChangeTokenStart = sPChangeToken;
							sPChangeCollection = new SPChangeCollection(Site, flag8 ? guid : sPList.ID, sPChangeQuery);
						}
						else
						{
							sPChangeCollection = sPList.GetChanges(sPChangeToken);
						}
						flag7 = sPChangeCollection.Count > 0;
					}
					else
					{
						flag7 = false;
					}
					continue;
					end_IL_0a85:
					break;
				}
			}
			if (dictionary != null && dictionary.Count > 0)
			{
				foreach (SPChange value in dictionary.Values)
				{
					OutputXmlForChange(sPGetListItemChangesTelemetry, value, value.ChangeType, strFarmId, sPChunkedStringBuffer3, useKnowledge);
				}
			}
			if (flag)
			{
				if (sPChunkedStringBuffer == null)
				{
					string text5 = "<listitems xmlns:rs='urn:schemas-microsoft-com:rowset'><rs:data ItemCount=\"0\"></rs:data></listitems>";
					sPChunkedStringBuffer = new SPChunkedStringBuffer(text5.Length);
					sPChunkedStringBuffer.Append(text5);
				}
			}
			else
			{
				if (hashtable2 != null)
				{
					sPGetListItemChangesTelemetry.NumGLCSAddUpdates += hashtable2.Count;
				}
				if (hashtable3 != null)
				{
					sPGetListItemChangesTelemetry.NumGLCSAddUpdates += hashtable3.Count;
				}
				SPChunkedStringBuffer sPChunkedStringBuffer7 = sPChunkedStringBuffer;
				sPChunkedStringBuffer = ExecuteQueryOnItems(sPChunkedStringBuffer7, hashtable2, hashtable, hashtable3, strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strContains, sPQueryOpt, useKnowledge);
				sPChunkedStringBuffer7?.Dispose();
			}
			if (!flag3)
			{
				if (sPList != null && !IsUserInfoList(sPList))
				{
					sPChunkedStringBuffer2.Append(" EffectivePermMask='" + sPList.EffectiveBasePermissions.ToString() + "'");
				}
				if (flag2)
				{
					using SPChunkedStringBuffer buf = new SPChunkedStringBuffer();
					using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(buf))
					{
						sPList.GetSchemaXml(sPXmlTextWriter, bLocalizeUsingWebUICulture: false);
						sPXmlTextWriter.Flush();
					}
					sPChunkedStringBuffer3.Append(buf);
				}
				if (hashtable != null && hashtable.Count > 0)
				{
					IDictionaryEnumerator enumerator3 = hashtable.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						SPChangeItem sPChangeItem2 = (SPChangeItem)enumerator3.Value;
						if (sPChangeItem2.ChangeType == SPChangeType.Delete)
						{
							OutputXmlForChange(sPGetListItemChangesTelemetry, sPChangeItem2, sPChangeItem2.ChangeType, strFarmId, sPChunkedStringBuffer3, useKnowledge);
						}
						else if (!useKnowledge)
						{
							OutputXmlForChange(sPGetListItemChangesTelemetry, sPChangeItem2, SPChangeType.Delete, strFarmId, sPChunkedStringBuffer3, useKnowledge);
						}
					}
				}
				sPChunkedStringBuffer3.Insert(0, ">\r\n");
				if (flag7)
				{
					sPChunkedStringBuffer3.Insert(0, " MoreChanges=\"TRUE\"");
				}
				if (sPChangeCollection != null && useKnowledge)
				{
					sPChunkedStringBuffer3.Insert(0, " ServerTime=\"" + SPUtility.CreateSqlStringFromDateTime(sPChangeCollection.ChangesReadTime) + "\"");
				}
				if (sPChangeToken != null && !useKnowledge)
				{
					sPChunkedStringBuffer3.Insert(0, " LastChangeToken=\"" + sPChangeToken.ToString() + "\"");
				}
				if (flag5)
				{
					sPChunkedStringBuffer3.Insert(0, " SchemaChanged=\"TRUE\" ");
				}
				sPChunkedStringBuffer3.Insert(0, "<Changes");
				if (useKnowledge && flag6)
				{
					val = GenerateNewKnowledge(replicaId, null, sPChangeToken);
					AppendMadeWithKnowledge(val, sPChunkedStringBuffer3);
				}
				sPChunkedStringBuffer3.Append("</Changes>\r\n");
				int num5 = sPChunkedStringBuffer.IndexOf("<rs:data");
				if (num5 == -1)
				{
					num5 = sPChunkedStringBuffer.LastIndexOf("</listitems>");
				}
				int length = "<listitems".Length;
				SPChunkedStringBuffer sPChunkedStringBuffer8 = null;
				try
				{
					sPChunkedStringBuffer8 = new SPChunkedStringBuffer(sPChunkedStringBuffer.Length + sPChunkedStringBuffer3.Length + sPChunkedStringBuffer2.Length);
					sPChunkedStringBuffer8.Append(sPChunkedStringBuffer, 0, length);
					sPChunkedStringBuffer8.Append(sPChunkedStringBuffer2);
					sPChunkedStringBuffer8.Append(sPChunkedStringBuffer, length, num5 - length);
					sPChunkedStringBuffer8.Append(sPChunkedStringBuffer3);
					sPChunkedStringBuffer8.Append(sPChunkedStringBuffer, num5, sPChunkedStringBuffer.Length - num5);
				}
				finally
				{
					sPChunkedStringBuffer?.Dispose();
					sPChunkedStringBuffer = sPChunkedStringBuffer8;
				}
			}
		}
		catch (Exception ex4)
		{
			sPGetListItemChangesTelemetry.Result = ex4.ToString();
			throw;
		}
		finally
		{
			sPChunkedStringBuffer2?.Dispose();
			sPChunkedStringBuffer3?.Dispose();
			sPGetListItemChangesTelemetry.Log();
		}
		return sPChunkedStringBuffer;
	}

	private void AppendMadeWithKnowledge(SyncKnowledge knowledge, SPChunkedStringBuffer buf)
	{
		if (knowledge != null)
		{
			buf.Append("<MadeWithKnowledge>");
			StringBuilder stringBuilder = new StringBuilder(1024);
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
			{
				xmlWriter.WriteStartElement("sync", "syncKnowledge", "http://schemas.microsoft.com/2008/03/sync/");
				xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/2008/03/sync/");
				knowledge.WriteXml(xmlWriter);
				xmlWriter.WriteEndElement();
			}
			buf.Append(stringBuilder.ToString());
			buf.Append("</MadeWithKnowledge>\r\n");
		}
	}

	internal static SyncIdFormatGroup GetIdFormatGroup()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SyncIdFormatGroup val = new SyncIdFormatGroup();
		val.ItemIdFormat.IsVariableLength = false;
		val.ItemIdFormat.Length = 16;
		val.ReplicaIdFormat.IsVariableLength = false;
		val.ReplicaIdFormat.Length = 16;
		return val;
	}

	private SyncKnowledge GenerateNewKnowledge(SyncId syncId, SyncKnowledge oldKnowledge, SPChangeToken changeToken)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SyncKnowledge val = null;
		if (changeToken.ChangeNumber != SPChangeToken.InvalidChangeNumber)
		{
			val = new SyncKnowledge(GetIdFormatGroup(), syncId, (ulong)changeToken.ChangeNumber);
		}
		if (oldKnowledge != null)
		{
			val.Combine(oldKnowledge);
		}
		return val;
	}
}
