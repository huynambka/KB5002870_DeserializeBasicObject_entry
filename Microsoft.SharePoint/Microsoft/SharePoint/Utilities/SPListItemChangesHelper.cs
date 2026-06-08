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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200206D RID: 8301
	internal class SPListItemChangesHelper
	{
		// Token: 0x170061D8 RID: 25048
		// (get) Token: 0x06014683 RID: 83587 RVA: 0x007E5946 File Offset: 0x007E3B46
		internal HttpContext Context
		{
			get
			{
				if (this.m_context == null)
				{
					this.m_context = HttpContext.Current;
				}
				return this.m_context;
			}
		}

		// Token: 0x170061D9 RID: 25049
		// (get) Token: 0x06014684 RID: 83588 RVA: 0x007E5961 File Offset: 0x007E3B61
		internal SPWeb Web
		{
			get
			{
				return this.List.ParentWeb;
			}
		}

		// Token: 0x170061DA RID: 25050
		// (get) Token: 0x06014685 RID: 83589 RVA: 0x007E596E File Offset: 0x007E3B6E
		internal SPList List
		{
			get
			{
				return this.m_list;
			}
		}

		// Token: 0x170061DB RID: 25051
		// (get) Token: 0x06014686 RID: 83590 RVA: 0x007E5976 File Offset: 0x007E3B76
		internal SPSite Site
		{
			get
			{
				return this.List.ParentWeb.Site;
			}
		}

		// Token: 0x170061DC RID: 25052
		// (get) Token: 0x06014687 RID: 83591 RVA: 0x007E5988 File Offset: 0x007E3B88
		internal SPView View
		{
			get
			{
				if (this.List == null)
				{
					throw new ArgumentException("list is null.");
				}
				SPView view;
				try
				{
					SPViewCollection views = this.List.Views;
					if (!string.IsNullOrEmpty(this.m_viewId) && SPUtility.IsGuid(this.m_viewId))
					{
						this.m_view = views[new Guid(this.m_viewId)];
					}
					else
					{
						this.m_view = this.List.DefaultView;
					}
					view = this.m_view;
				}
				catch (ArgumentException)
				{
					throw SoapErrors.MakeCOMException(SoapErrors.SoapErrorsEnum.ViewGone, new object[0]);
				}
				return view;
			}
		}

		// Token: 0x06014688 RID: 83592 RVA: 0x007E5A20 File Offset: 0x007E3C20
		internal SPListItemChangesHelper(HttpContext context, SPList list, string viewId)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			this.m_context = context;
			this.m_list = list;
			this.m_viewId = viewId;
		}

		// Token: 0x06014689 RID: 83593 RVA: 0x007E5A58 File Offset: 0x007E3C58
		internal static string ExtractPagingAttribute(XmlDocument doc)
		{
			if (doc == null)
			{
				return null;
			}
			XmlNode xmlNode = doc.SelectSingleNode("//Paging");
			if (xmlNode != null)
			{
				foreach (object obj in xmlNode.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					if (xmlAttribute.Name == "ListItemCollectionPositionNext")
					{
						return xmlAttribute.Value;
					}
				}
			}
			return null;
		}

		// Token: 0x0601468A RID: 83594 RVA: 0x007E5AE0 File Offset: 0x007E3CE0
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

		// Token: 0x0601468B RID: 83595 RVA: 0x007E5B0C File Offset: 0x007E3D0C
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

		// Token: 0x0601468C RID: 83596 RVA: 0x007E5B40 File Offset: 0x007E3D40
		internal DateTime ExtractCalendarDateRecurrence(XmlDocument doc)
		{
			DateTime dateTime = DateTime.MinValue;
			if (doc != null)
			{
				XmlNode xmlNode = doc.SelectSingleNode("//CalendarDate");
				if (xmlNode != null)
				{
					try
					{
						dateTime = Convert.ToDateTime(xmlNode.InnerXml, CultureInfo.CurrentCulture);
					}
					catch (FormatException)
					{
						dateTime = DateTime.MinValue;
					}
				}
			}
			return dateTime;
		}

		// Token: 0x0601468D RID: 83597 RVA: 0x007E5B94 File Offset: 0x007E3D94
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

		// Token: 0x0601468E RID: 83598 RVA: 0x007E5BC8 File Offset: 0x007E3DC8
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

		// Token: 0x0601468F RID: 83599 RVA: 0x007E5BF4 File Offset: 0x007E3DF4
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

		// Token: 0x06014690 RID: 83600 RVA: 0x007E5C20 File Offset: 0x007E3E20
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

		// Token: 0x06014691 RID: 83601 RVA: 0x007E5C4C File Offset: 0x007E3E4C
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

		// Token: 0x06014692 RID: 83602 RVA: 0x007E5C74 File Offset: 0x007E3E74
		internal SPResourcePath ExtractRootFolder(XmlDocument doc)
		{
			if (doc != null)
			{
				XmlNode xmlNode = doc.SelectSingleNode("//Folder");
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null)
				{
					bool flag = string.Equals(xmlElement.GetAttribute("IsPath"), bool.TrueString, StringComparison.OrdinalIgnoreCase);
					if (flag)
					{
						return SPResourcePath.FromDecodedUrl(xmlElement.InnerText);
					}
					return SPResourcePath.FromLegacyUrl(xmlElement.InnerText);
				}
			}
			return null;
		}

		// Token: 0x06014693 RID: 83603 RVA: 0x007E5CD0 File Offset: 0x007E3ED0
		internal int ExtractMeetingInstanceId(XmlDocument doc)
		{
			if (doc == null)
			{
				return -3;
			}
			int num = -3;
			XmlNode xmlNode = doc.SelectSingleNode("//MeetingInstanceID");
			if (xmlNode != null)
			{
				num = Convert.ToInt32(xmlNode.InnerXml);
			}
			return num;
		}

		// Token: 0x06014694 RID: 83604 RVA: 0x007E5D04 File Offset: 0x007E3F04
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

		// Token: 0x06014695 RID: 83605 RVA: 0x007E5D30 File Offset: 0x007E3F30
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

		// Token: 0x06014696 RID: 83606 RVA: 0x007E5D64 File Offset: 0x007E3F64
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

		// Token: 0x06014697 RID: 83607 RVA: 0x007E5D90 File Offset: 0x007E3F90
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

		// Token: 0x06014698 RID: 83608 RVA: 0x007E5DBC File Offset: 0x007E3FBC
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

		// Token: 0x06014699 RID: 83609 RVA: 0x007E5DE4 File Offset: 0x007E3FE4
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

		// Token: 0x0601469A RID: 83610 RVA: 0x007E5E0C File Offset: 0x007E400C
		internal SPQuery.SPQueryOpt ExtractOptimizations(XmlDocument doc)
		{
			SPQuery.SPQueryOpt spqueryOpt = SPQuery.SPQueryOpt.None;
			if (doc != null)
			{
				XmlNode xmlNode = doc.SelectSingleNode("//OptimizeLookups");
				if (xmlNode != null && Convert.ToBoolean(xmlNode.InnerXml, CultureInfo.InvariantCulture))
				{
					spqueryOpt |= SPQuery.SPQueryOpt.OptimizeLookups;
				}
				xmlNode = doc.SelectSingleNode("//OptimizeFor");
				string innerXml;
				if (xmlNode != null && (innerXml = xmlNode.InnerXml) != null)
				{
					if (!(innerXml == "ItemIds"))
					{
						if (innerXml == "FolderUrls")
						{
							spqueryOpt = spqueryOpt | SPQuery.SPQueryOpt.ManyFolders | SPQuery.SPQueryOpt.IgnoreCollation;
						}
					}
					else
					{
						spqueryOpt = spqueryOpt | SPQuery.SPQueryOpt.ItemId | SPQuery.SPQueryOpt.ManyItemIds;
					}
				}
			}
			return spqueryOpt;
		}

		// Token: 0x0601469B RID: 83611 RVA: 0x007E5E8C File Offset: 0x007E408C
		private SyncId GetReplicaId(string syncId, bool useKnowledge, SyncKnowledge knowledge, out long changeLogNum)
		{
			bool flag = SPListItemChangesHelper.EnableExtraGrooveInvalidation();
			changeLogNum = 0L;
			if (useKnowledge && knowledge != null)
			{
				ULS.SendTraceTag(17339170U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetReplicaId: Flight={0}, knowledge={1}", new object[]
				{
					flag,
					knowledge.ToString()
				});
			}
			if (!useKnowledge || knowledge == null)
			{
				return this.GetReplicaIdCore(syncId, flag, false);
			}
			SyncId replicaIdCore = this.GetReplicaIdCore(syncId, flag, false);
			changeLogNum = (long)this.GetChangeNumberFromKnowledge(knowledge, replicaIdCore);
			if (changeLogNum != 0L)
			{
				ULS.SendTraceTag(17339201U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Located change log number in knowledge using replicaId. ReplicaId={0}", new object[] { replicaIdCore.GetGuidId() });
				return replicaIdCore;
			}
			Guid guid = SPListItemChangesHelper.ReplicaIdFromKnowledge(knowledge);
			ULS.SendTraceTag(17339202U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find change log number in knowledge using replicaId. ReplicaId={0}, KnowledgeReplicaId={1}", new object[]
			{
				replicaIdCore.GetGuidId(),
				guid
			});
			SyncId replicaIdCore2 = this.GetReplicaIdCore(syncId, true, true);
			changeLogNum = (long)this.GetChangeNumberFromKnowledge(knowledge, replicaIdCore2);
			if (changeLogNum != 0L)
			{
				ULS.SendTraceTag(17339203U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Located change log number in knowledge using replicaIdInverted. ReplicaId={0}", new object[] { replicaIdCore2.GetGuidId() });
				return replicaIdCore2;
			}
			ULS.SendTraceTag(17339204U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find change log number in knowledge using replicaIdInverted. ReplicaId={0}, KnowledgeReplicaId={1}", new object[]
			{
				replicaIdCore2.GetGuidId(),
				guid
			});
			SyncId replicaIdCore3 = this.GetReplicaIdCore(syncId, !flag, false);
			changeLogNum = (long)this.GetChangeNumberFromKnowledge(knowledge, replicaIdCore3);
			if (changeLogNum != 0L)
			{
				ULS.SendTraceTag(17339205U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Located change log number in knowledge using replicaIdOriginal. ReplicaId={0}", new object[] { replicaIdCore3.GetGuidId() });
				return replicaIdCore3;
			}
			ULS.SendTraceTag(17339206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find change log number in knowledge using replicaIdOriginal. ReplicaId={0}, KnowledgeReplicaId={1}", new object[]
			{
				replicaIdCore3.GetGuidId(),
				guid
			});
			return replicaIdCore;
		}

		// Token: 0x0601469C RID: 83612 RVA: 0x007E6098 File Offset: 0x007E4298
		private SyncId GetReplicaIdCore(string syncId, bool bExtraGrooveInvalidation, bool bInvertParser)
		{
			Guid guid = Guid.Empty;
			if (syncId != null && !Guid.TryParse(syncId, out guid))
			{
				guid = Guid.Empty;
			}
			if (guid == Guid.Empty)
			{
				guid = this.Site.ContentDatabase.DatabaseId;
			}
			byte[] array = guid.ToByteArray();
			DateTime lastModifiedTimeForSync = this.Site.ContentDatabase.LastModifiedTimeForSync;
			if (bExtraGrooveInvalidation)
			{
				byte b = 0;
				byte[] array2 = new byte[16];
				byte[] bytes = BitConverter.GetBytes(lastModifiedTimeForSync.Ticks / 10000000L);
				bytes.CopyTo(array2, 0);
				BitArray bitArray = new BitArray(array2);
				b += 40;
				bitArray.Set((int)b, true);
				b += 1;
				bitArray.Set((int)b, bInvertParser ? (!this.m_list.ParserDisabled) : this.m_list.ParserDisabled);
				b += 1;
				BitArray bitArray2 = new BitArray(array);
				bitArray2.Xor(bitArray);
				bitArray2.CopyTo(array, 0);
				guid = new Guid(array);
			}
			else if (lastModifiedTimeForSync != DateTime.MinValue)
			{
				string text = lastModifiedTimeForSync.ToString("yyyyMMdd  HHmmss", CultureInfo.InvariantCulture);
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				byte[] bytes2 = asciiencoding.GetBytes(text);
				int num = bytes2.Length;
				if (num > array.Length)
				{
					num = array.Length;
				}
				for (int i = 0; i < num; i++)
				{
					byte[] array3 = array;
					int num2 = i;
					array3[num2] ^= bytes2[i];
				}
				guid = new Guid(array);
			}
			return new SyncId(guid);
		}

		// Token: 0x0601469D RID: 83613 RVA: 0x007E621C File Offset: 0x007E441C
		private static Guid ReplicaIdFromKnowledge(SyncKnowledge knowledge)
		{
			try
			{
				if (knowledge != null && knowledge.ReplicaKeyMap != null)
				{
					SyncId syncId = knowledge.ReplicaKeyMap.LookupReplicaId(1U);
					if (syncId != null)
					{
						return syncId.GetGuidId();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17339207U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ReplicaIdFromKnowledge threw an Exception. Message : {0}", new object[] { ex.Message });
			}
			return Guid.Empty;
		}

		// Token: 0x0601469E RID: 83614 RVA: 0x007E6298 File Offset: 0x007E4498
		private static bool EnableExtraGrooveInvalidation()
		{
			return SPFarm.CheckFlag(ServerDebugFlags.EnableExtraGrooveInvalidation) || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableExtraGrooveInvalidation));
		}

		// Token: 0x0601469F RID: 83615 RVA: 0x007E62C0 File Offset: 0x007E44C0
		private static string FormatGuidForXmlOutput(Guid g)
		{
			return g.ToString("B").ToUpperInvariant();
		}

		// Token: 0x060146A0 RID: 83616 RVA: 0x007E62D4 File Offset: 0x007E44D4
		private void AppendConfigProperties(SPChunkedStringBuffer buf)
		{
			Hashtable properties = SPFarm.Local.Properties;
			foreach (string[] array2 in SPListItemChangesHelper.s_globalProperties)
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

		// Token: 0x060146A1 RID: 83617 RVA: 0x007E6364 File Offset: 0x007E4564
		internal static void AppendAlternateUrls(SPChunkedStringBuffer buf, SPSite site, bool includeAttributeName)
		{
			if (site.HostHeaderIsSiteName)
			{
				return;
			}
			bool flag = true;
			SPAlternateUrlCollection alternateUrls = site.WebApplication.AlternateUrls;
			foreach (SPUrlZone spurlZone in SPListItemChangesHelper.s_alternateUrlZoneOrder)
			{
				SPAlternateUrl responseUrl = alternateUrls.GetResponseUrl(spurlZone, false);
				if (responseUrl != null)
				{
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
			}
			if (!flag && includeAttributeName)
			{
				buf.Append("'");
			}
		}

		// Token: 0x060146A2 RID: 83618 RVA: 0x007E63F6 File Offset: 0x007E45F6
		private ulong GetChangeNumberFromKnowledge(SyncKnowledge knowledge, SyncId syncId)
		{
			return knowledge.FindMinTickCountForReplica(syncId);
		}

		// Token: 0x060146A3 RID: 83619 RVA: 0x007E6400 File Offset: 0x007E4600
		private bool KnowledgeContainsChange(SyncId replicaId, SyncKnowledge knowledge, Guid itemId, long changeNumber)
		{
			if (knowledge == null)
			{
				return false;
			}
			bool flag;
			try
			{
				uint num = knowledge.ReplicaKeyMap.LookupReplicaKey(replicaId);
				SyncVersion syncVersion = new SyncVersion(num, (ulong)changeNumber);
				flag = knowledge.Contains(replicaId, new SyncId(itemId), syncVersion);
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5563352U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Knowledge contains check threw an Exception. Message : {0}", new object[] { ex.Message });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060146A4 RID: 83620 RVA: 0x007E648C File Offset: 0x007E468C
		private void OutputXmlForChange(SPListItemChangesHelper.SPGetListItemChangesTelemetry telemetry, SPChange ch, SPChangeType changeType, string strFarmId, SPChunkedStringBuffer itemIds, bool useKnowledge)
		{
			bool flag = false;
			SPChangeItem spchangeItem = ch as SPChangeItem;
			SPChangeFile spchangeFile = ch as SPChangeFile;
			SPChangeFolder spchangeFolder = ch as SPChangeFolder;
			SPChangeView spchangeView = ch as SPChangeView;
			SPChangeFileFragment spchangeFileFragment = ch as SPChangeFileFragment;
			bool flag2 = spchangeItem != null;
			bool flag3 = spchangeFile != null;
			bool flag4 = spchangeFolder != null;
			bool flag5 = spchangeView != null;
			bool flag6 = spchangeFileFragment != null;
			Guid empty = Guid.Empty;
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
				telemetry.NumGLCSAddUpdates += 1L;
				goto IL_01BE;
			case SPChangeType.Update:
				itemIds.Append(" ChangeType=\"Update");
				telemetry.NumGLCSAddUpdates += 1L;
				goto IL_01BE;
			case SPChangeType.Delete:
				itemIds.Append(" ChangeType=\"Delete");
				telemetry.NumGLCSDeletes += 1L;
				goto IL_01BE;
			case SPChangeType.Rename:
				itemIds.Append(" ChangeType=\"Rename");
				telemetry.NumGLCSAddUpdates += 1L;
				goto IL_01BE;
			case SPChangeType.MoveAway:
				itemIds.Append(" ChangeType=\"MoveAway");
				telemetry.NumGLCSDeletes += 1L;
				flag = true;
				goto IL_01BE;
			case SPChangeType.MoveInto:
				break;
			case SPChangeType.Restore:
				itemIds.Append(" ChangeType=\"Restore");
				telemetry.NumGLCSAddUpdates += 1L;
				goto IL_01BE;
			default:
				if (changeType == SPChangeType.SystemUpdate)
				{
					itemIds.Append(" ChangeType=\"SystemUpdate");
					goto IL_01BE;
				}
				break;
			}
			itemIds.Append(" ChangeType=\"Unknown");
			IL_01BE:
			if (flag && flag2)
			{
				itemIds.Append("\" AfterListId=\"");
				itemIds.Append(spchangeItem.AfterListId.ToString());
				itemIds.Append("\" AfterItemId=\"");
				itemIds.Append(spchangeItem.AfterId.ToString(CultureInfo.InvariantCulture));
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
				text = SPListItemChangesHelper.FormatGuidForXmlOutput(spchangeItem.UniqueId);
				if (spchangeItem.TryGetClientId(out empty))
				{
					text2 = SPListItemChangesHelper.FormatGuidForXmlOutput(empty);
				}
			}
			else
			{
				if (flag3)
				{
					text = SPListItemChangesHelper.FormatGuidForXmlOutput(spchangeFile.UniqueId);
					if (spchangeFile.TryGetClientId(out empty))
					{
						text2 = SPListItemChangesHelper.FormatGuidForXmlOutput(empty);
					}
					try
					{
						SPFile file = this.Web.GetFile(spchangeFile.ServerRelativeUrl);
						bool flag7 = true;
						string serverRelativeUrl = spchangeFile.ServerRelativeUrl;
						if (serverRelativeUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
						{
							flag7 = false;
						}
						if (file.CanOpenFile(flag7))
						{
							text3 = serverRelativeUrl;
						}
						goto IL_041C;
					}
					catch (NotSupportedException)
					{
						ULS.SendTraceTag(833670U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning file url since it is NULL");
						goto IL_041C;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(833671U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning file url {0} in results because of exception - {1}", new object[] { spchangeFile.ServerRelativeUrl, ex.Message });
						goto IL_041C;
					}
				}
				if (flag6)
				{
					text = SPListItemChangesHelper.FormatGuidForXmlOutput(spchangeFileFragment.DocId);
				}
				else if (flag4)
				{
					text = SPListItemChangesHelper.FormatGuidForXmlOutput(spchangeFolder.UniqueId);
					if (spchangeFolder.TryGetClientId(out empty))
					{
						text2 = SPListItemChangesHelper.FormatGuidForXmlOutput(empty);
					}
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							SPFolder folder = this.Web.GetFolder(spchangeFolder.ServerRelativeUrl);
							if (folder.Exists)
							{
								text3 = spchangeFolder.ServerRelativeUrl;
							}
						}
						catch (NotSupportedException)
						{
							ULS.SendTraceTag(833672U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning folder url since it is NULL");
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(833673U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetListItemChangesWithKnowledge: Not returning folder url {0} in results because of exception - {1}", new object[] { spchangeFolder.ServerRelativeUrl, ex2.Message });
						}
					}
				}
			}
			IL_041C:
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
				itemIds.Append(SPListItemChangesHelper.FormatGuidForXmlOutput(spchangeView.Id));
			}
			if (flag2)
			{
				itemIds.Append("\">");
				itemIds.Append(spchangeItem.Id.ToString(CultureInfo.InvariantCulture));
				itemIds.Append("</Id>\r\n");
				return;
			}
			if (string.IsNullOrEmpty(text3))
			{
				itemIds.Append("\" /> \r\n");
				return;
			}
			itemIds.Append("\">");
			itemIds.AppendXmlValueEncode(text3, true);
			if (flag3)
			{
				itemIds.Append("</File>\r\n");
				return;
			}
			if (flag4)
			{
				itemIds.Append("</Folder>\r\n");
				return;
			}
			if (flag6)
			{
				itemIds.Append("</FileFragment>\r\n");
			}
		}

		// Token: 0x060146A5 RID: 83621 RVA: 0x007E69EC File Offset: 0x007E4BEC
		private string RemoveXmlNode(string xml, string nodeName)
		{
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(xml);
			this.RemoveXmlNode(spchunkedStringBuffer, nodeName);
			return spchunkedStringBuffer.ToString();
		}

		// Token: 0x060146A6 RID: 83622 RVA: 0x007E6A10 File Offset: 0x007E4C10
		private void RemoveXmlNode(SPChunkedStringBuffer xml, string nodeName)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableOfficeMain423445Fix))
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
					}
					else
					{
						if (xml[num - 1] != '/')
						{
							throw new Exception("Invalid xml or node");
						}
						num3--;
					}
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
			else
			{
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
				if (num5 <= 0)
				{
					return;
				}
				int num8 = num5;
				xml.Remove(num6, num8 - num6 + 1);
				return;
			}
		}

		// Token: 0x060146A7 RID: 83623 RVA: 0x007E6B80 File Offset: 0x007E4D80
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

		// Token: 0x060146A8 RID: 83624 RVA: 0x007E6C28 File Offset: 0x007E4E28
		private string ParticipantsFieldConvert(string strContains)
		{
			int num = strContains.IndexOf("#");
			int num2 = strContains.IndexOf(";");
			if (num == -1 || num2 == -1 || num > num2)
			{
				ULS.SendTraceTag(833674U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unexpected Contains parameter has been passed, unable to determine the userid : {0}", new object[] { strContains });
				throw new ArgumentException("Unable to proceed the operation because the userid could not be resolved.");
			}
			num++;
			int num3 = int.Parse(strContains.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			SPUser byIDNoThrow = this.Web.SiteUsers.GetByIDNoThrow(num3);
			if (byIDNoThrow == null)
			{
				ULS.SendTraceTag(833675U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unable to find the specified userid: {0}", new object[] { num3 });
				throw new ArgumentException("Unable to proceed the operation because the userid is not valid.");
			}
			SPGroupCollection groups = byIDNoThrow.Groups;
			List<string> list = new List<string>(byIDNoThrow.Groups.Count + 1);
			foreach (object obj in groups)
			{
				SPGroup spgroup = (SPGroup)obj;
				list.Add(string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef LookupId=\"True\" Name=\"ParticipantsPicker\"/><Value Type=\"Integer\">{0}</Value></Eq>", new object[] { spgroup.ID }));
			}
			list.Add(string.Format(CultureInfo.InvariantCulture, "<Eq><FieldRef LookupId=\"True\" Name=\"ParticipantsPicker\"/><Value Type=\"Integer\">{0}</Value></Eq>", new object[] { byIDNoThrow.ID }));
			StringBuilder stringBuilder = new StringBuilder();
			this.BuildOrQuery(stringBuilder, 0, list.Count, list);
			return stringBuilder.ToString();
		}

		// Token: 0x060146A9 RID: 83625 RVA: 0x007E6DD0 File Offset: 0x007E4FD0
		private void BuildOrQuery(StringBuilder sb, int start, int len, List<string> list)
		{
			if (len == 1)
			{
				sb.Append(list[start]);
				return;
			}
			int num = len / 2;
			sb.Append("<Or>");
			this.BuildOrQuery(sb, start, num, list);
			this.BuildOrQuery(sb, start + num, len - num, list);
			sb.Append("</Or>");
		}

		// Token: 0x060146AA RID: 83626 RVA: 0x007E6E28 File Offset: 0x007E5028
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
			int num4 = -1;
			if (num != -1 && num2 != -1)
			{
				num2 += "<rs:data ItemCount=\"".Length;
				int num5 = oldResults.IndexOf("\"", num2);
				if (num5 != -1 && num5 >= num2 && !int.TryParse(oldResults.Substring(num2, num5 - num2), out num4))
				{
					num4 = -1;
				}
			}
			if (num4 == -1 || num4 == 0)
			{
				return newResults;
			}
			int num6 = newResults.IndexOf("<z:row ");
			int num7 = newResults.IndexOf("<rs:data ItemCount=\"");
			int num8 = -1;
			int num9 = -1;
			if (num6 != -1 && num7 != -1)
			{
				num7 += "<rs:data ItemCount=\"".Length;
				num8 = newResults.IndexOf("\"", num7);
				if (num8 != -1 && num8 >= num7 && !int.TryParse(newResults.Substring(num7, num8 - num7), out num9))
				{
					num9 = -1;
				}
			}
			if (num9 == -1 || num9 == 0)
			{
				return oldResults;
			}
			num9 += num4;
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(oldResults.Length + newResults.Length);
			spchunkedStringBuffer.Append(newResults, 0, num7);
			spchunkedStringBuffer.Append(num9.ToString(CultureInfo.InvariantCulture));
			spchunkedStringBuffer.Append(newResults, num8, num6 - num8);
			spchunkedStringBuffer.Append(oldResults, num, num3 - num);
			spchunkedStringBuffer.Append(newResults, num6, newResults.Length - num6);
			return spchunkedStringBuffer;
		}

		// Token: 0x060146AB RID: 83627 RVA: 0x007E6F99 File Offset: 0x007E5199
		private bool IsUserInfoList(SPList list)
		{
			return list.IsUserInformationList;
		}

		// Token: 0x060146AC RID: 83628 RVA: 0x007E6FA4 File Offset: 0x007E51A4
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
					using (StreamReader streamReader = new StreamReader(memoryStream))
					{
						text = streamReader.ReadToEnd();
					}
				}
			}
			finally
			{
				if (xmlTextWriter != null)
				{
					xmlTextWriter.Close();
				}
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
			}
			return text;
		}

		// Token: 0x060146AD RID: 83629 RVA: 0x007E70C4 File Offset: 0x007E52C4
		private void RenameXmlTagName(SPChunkedStringBuffer bufData)
		{
			string text = "<xml";
			int num = bufData.IndexOf(text);
			bufData.Remove(num, 4);
			bufData.Insert(num, "<listitems");
			int num2 = bufData.LastIndexOf("</xml>");
			bufData.Remove(num2, 6);
			bufData.Insert(num2, "</listitems>");
			bufData.Truncate(num2 + "</listitems>".Length);
		}

		// Token: 0x060146AE RID: 83630 RVA: 0x007E7125 File Offset: 0x007E5325
		private void RemoveNodesWithPrefix(XmlTextReader reader, XmlTextWriter writer, string prefix)
		{
			while (reader.Read())
			{
				if (reader.Prefix != prefix)
				{
					writer.WriteNode(reader, true);
				}
			}
		}

		// Token: 0x060146AF RID: 83631 RVA: 0x007E7148 File Offset: 0x007E5348
		internal SPChunkedStringBuffer ExecuteQueryOnItems(SPChunkedStringBuffer oldResults, Hashtable updates, Hashtable deletes, Hashtable extras, string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strContains, SPQuery.SPQueryOpt queryOpts, bool useKnowledge)
		{
			SPChunkedStringBuffer spchunkedStringBuffer = null;
			string text = null;
			if (XmlUtil.AssertNotEmpty(strQuery))
			{
				strContains = XmlUtil.GetElementInnerXml(strQuery, "Where");
				text = this.RemoveXmlNode(strQuery, "Where");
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
			if (updates != null && updates.Count > 0)
			{
				strQuery = SPListItemChangesHelper.AddIndividualItemsToQuery(updates, null);
			}
			else
			{
				strQuery = null;
			}
			if (strContains != null && strContains.Length > 0)
			{
				if (strContains.StartsWith("<Contains><FieldRef Name=\"Participants\" /><Value Type=\"Note\">") && strContains.EndsWith("</Value></Contains>"))
				{
					strContains = this.ParticipantsFieldConvert(strContains);
				}
				if (string.IsNullOrEmpty(strQuery))
				{
					strQuery = strContains;
				}
				else
				{
					strQuery = "<And>" + strContains + strQuery + "</And>";
				}
			}
			if (extras != null && extras.Count > 0)
			{
				strQuery = SPListItemChangesHelper.AddIndividualItemsToQuery(extras, strQuery);
			}
			if (!string.IsNullOrEmpty(strQuery))
			{
				strQuery = string.Concat(new string[] { "<Query>", text, "<Where>", strQuery, "</Where></Query>" });
			}
			else
			{
				if (string.IsNullOrEmpty(text))
				{
					bool flag = false;
					if (!string.IsNullOrEmpty(strQueryOptions) && !SPFarm.CheckFlag(ServerDebugFlags.DisableRecurrenceOrderByFix))
					{
						string elementInnerXml = XmlUtil.GetElementInnerXml(strQueryOptions, "RecurrenceOrderBy");
						bool flag2;
						if (!string.IsNullOrEmpty(elementInnerXml) && bool.TryParse(elementInnerXml, out flag2))
						{
							flag = flag2;
						}
					}
					if (!flag)
					{
						text = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
					}
					else
					{
						text = string.Empty;
					}
				}
				strQuery = "<Query>" + text + "</Query>";
			}
			try
			{
				spchunkedStringBuffer = this.ExecuteQuery(false, null, strListName, strViewName, strQuery, strViewFields, strRowLimit, null, strQueryOptions, strContains, null, queryOpts, useKnowledge ? updates : null);
			}
			catch (FileNotFoundException)
			{
				throw SoapErrors.MakeCOMException(SoapErrors.SoapErrorsEnum.ListGone, new object[0]);
			}
			if (updates != null && updates.Count > 0 && ((deletes != null && deletes.Count > 0) || (extras != null && extras.Count > 0)))
			{
				foreach (object obj in this.m_itemsFetched)
				{
					SPListItem splistItem = (SPListItem)obj;
					if (deletes != null)
					{
						deletes.Remove(splistItem.ID);
					}
					if (extras != null)
					{
						extras.Remove(splistItem.ID);
					}
				}
			}
			if (oldResults != null)
			{
				SPChunkedStringBuffer spchunkedStringBuffer2 = null;
				try
				{
					spchunkedStringBuffer2 = this.MergeQueryResults(oldResults, spchunkedStringBuffer);
				}
				finally
				{
					spchunkedStringBuffer.Dispose();
					spchunkedStringBuffer = spchunkedStringBuffer2;
				}
			}
			return spchunkedStringBuffer;
		}

		// Token: 0x060146B0 RID: 83632 RVA: 0x007E73EC File Offset: 0x007E55EC
		internal SPChunkedStringBuffer ExecuteQuery(bool bUseDefaultViewQueryWhenEmpty, string strRootFolder, string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strSince, string strQueryOptions, string strContains, SPWeb web, SPQuery.SPQueryOpt queryOpts, Hashtable updates)
		{
			SPWeb spweb = null;
			SPList splist = null;
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			bool flag9 = false;
			bool flag10 = false;
			int num = -3;
			SPListItemCollectionPosition splistItemCollectionPosition = null;
			string text = null;
			DateTime dateTime = DateTime.MinValue;
			bool flag11 = false;
			SPResourcePath spresourcePath = SPResourcePath.FromLegacyUrl(strRootFolder);
			splist = this.List;
			spweb = ((web != null) ? web : this.Web);
			bool flag12 = this.IsUserInfoList(splist);
			SPQuery spquery = new SPQuery();
			uint num2;
			if (!XmlUtil.AssertNotEmpty(strRowLimit))
			{
				if (this.View != null)
				{
					num2 = this.View.RowLimit;
				}
				else
				{
					num2 = spquery.RowLimit;
				}
			}
			else
			{
				num2 = Convert.ToUInt32(strRowLimit);
			}
			string text2;
			if (!XmlUtil.AssertNotEmpty(strViewFields))
			{
				if (this.View != null)
				{
					text2 = this.View.ViewFields.SchemaXml;
				}
				else
				{
					text2 = spquery.ViewFields;
				}
			}
			else
			{
				text2 = this.GetViewFields(strViewFields, this.List);
				if (XmlUtil.GetElementAttrXml(strViewFields, "ViewFields", "Properties") != null)
				{
					flag5 = true;
				}
			}
			string text3;
			if (!XmlUtil.AssertNotEmpty(strQuery))
			{
				if (bUseDefaultViewQueryWhenEmpty && this.View != null)
				{
					text3 = this.View.Query;
				}
				else
				{
					text3 = spquery.Query;
				}
			}
			else
			{
				text3 = XmlUtil.GetElementInnerXml(strQuery, "Query");
				if (!XmlUtil.AssertNotEmpty(text3) && bUseDefaultViewQueryWhenEmpty && this.View != null)
				{
					text3 = this.View.Query;
				}
			}
			string text4 = "";
			if (strSince != null)
			{
				TimeSpan timeSpan = new TimeSpan(0, 1, 30);
				text4 = SPUtility.CreateISO8601DateTimeFromSystemDateTime(SPUtility.GetServerNow(spweb).Subtract(timeSpan));
			}
			if (strQueryOptions != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				StringReader stringReader = new StringReader(strQueryOptions);
				XmlReader xmlReader = XmlReader.Create(stringReader);
				xmlDocument.Load(xmlReader);
				string text5 = SPListItemChangesHelper.ExtractPagingAttribute(xmlDocument);
				if (text5 != null)
				{
					splistItemCollectionPosition = new SPListItemCollectionPosition(text5);
				}
				if (spresourcePath == null)
				{
					spresourcePath = this.ExtractRootFolder(xmlDocument);
				}
				if (text == null)
				{
					text = this.ExtractViewAttributes(xmlDocument);
				}
				flag10 = this.ExtractExpandRecurrence(xmlDocument);
				flag = SPListItemChangesHelper.ExtractMandatoryColumns(xmlDocument);
				flag3 = this.ExtractExpandUserField(xmlDocument);
				flag4 = this.ExtractDatesInUtc(xmlDocument);
				num = this.ExtractMeetingInstanceId(xmlDocument);
				flag2 = this.ExtractRecurrenceOrderBy(xmlDocument);
				flag6 = this.ExtractPermissions(xmlDocument);
				flag7 = this.ExtractIncludeAttachmentUrls(xmlDocument);
				flag8 = this.ExtractIncludeAttachmentVersion(xmlDocument);
				flag9 = this.ExtractRecurrencePatternXMLVersion(xmlDocument) == "v3";
				dateTime = this.ExtractCalendarDateRecurrence(xmlDocument);
				flag11 = this.ExtractRemoveInvalidXmlChars(xmlDocument);
			}
			if (num == -3 && (this.Context == null || this.Context.Request.Cookies == null || this.Context.Request.Cookies.Count == 0))
			{
				num = -1;
			}
			if (flag12)
			{
				flag6 = false;
			}
			if (splist.HasExternalDataSource && this.View != null && XmlUtil.AssertNotEmpty(this.View.Method))
			{
				spquery.Method = this.View.Method;
			}
			spquery.ViewFields = text2;
			spquery.Query = text3;
			spquery.RowLimit = num2;
			spquery.ListItemCollectionPosition = splistItemCollectionPosition;
			spquery.MeetingInstanceId = num;
			spquery.RecurrenceOrderBy = flag2;
			spquery.ExpandUserField = flag3;
			spquery.DatesInUtc = flag4;
			spquery.IndividualProperties = flag5;
			spquery.IncludePermissions = flag6;
			if (flag6)
			{
				spquery.IncludeAllUserPermissions = true;
			}
			spquery.IncludeAttachmentUrls = flag7;
			spquery.IncludeAttachmentVersion = flag8;
			if (flag10)
			{
				spquery.ExpandRecurrence = flag10;
				if (dateTime != DateTime.MinValue)
				{
					spquery.CalendarDate = dateTime;
				}
			}
			spquery.QueryOpt = queryOpts;
			if (text == null && bUseDefaultViewQueryWhenEmpty && this.View != null)
			{
				text = this.View.SchemaXml;
			}
			if (text != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (StringWriter stringWriter = new StringWriter(stringBuilder))
				{
					using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
					{
						if (XmlUtil.CopyXmlElementStartTag2Writer(xmlTextWriter, text, false))
						{
							xmlTextWriter.Flush();
							spquery.ViewAttributes = stringBuilder.ToString();
						}
					}
				}
			}
			spquery.IncludeMandatoryColumns = flag;
			if (spresourcePath != null)
			{
				spquery.Folder = spweb.GetFolder(spresourcePath);
			}
			this.m_itemsFetched = this.List.GetItems(spquery);
			this.m_itemsFetched.IsRecurrencePatternV3 = flag9;
			XmlHelperFlags xmlHelperFlags = XmlHelperFlags.AllowRichText;
			xmlHelperFlags = xmlHelperFlags.SetFlag(XmlHelperFlags.RemoveInvalidXmlChars, flag11);
			SPChunkedStringBuffer spchunkedStringBuffer = this.m_itemsFetched.GetXmlInternal(updates, xmlHelperFlags);
			if (strSince != null)
			{
				this.RenameXmlTagName(spchunkedStringBuffer);
				SPXmlTextReader spxmlTextReader = null;
				SPXmlTextWriter spxmlTextWriter = null;
				SPChunkedStringBuffer spchunkedStringBuffer2 = null;
				try
				{
					spxmlTextReader = new SPXmlTextReader(spchunkedStringBuffer);
					spxmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
					spchunkedStringBuffer2 = new SPChunkedStringBuffer(spchunkedStringBuffer.Length);
					spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer2);
					spxmlTextReader.MoveToContent();
					if (spxmlTextReader.NodeType == XmlNodeType.Element && spxmlTextReader.IsStartElement())
					{
						spxmlTextWriter.WriteStartElement(spxmlTextReader.Name);
						spxmlTextWriter.WriteAttributes(spxmlTextReader, true);
						spxmlTextWriter.WriteAttributeString("TimeStamp", text4);
						this.RemoveNodesWithPrefix(spxmlTextReader, spxmlTextWriter, "s");
						DateTime dateTime2 = DateTime.Parse(strSince).ToUniversalTime();
						DateTime lastItemDeletedDate = splist.LastItemDeletedDate;
						if (lastItemDeletedDate > dateTime2)
						{
							SPQuery spquery2 = new SPQuery();
							spquery2.ViewFields = "<FieldRef Name=\"ID\" />";
							if (strContains == null)
							{
								spquery2.Query = "<OrderBy><FieldRef Name=\"ID\" /></OrderBy>";
							}
							else
							{
								spquery2.Query = "<Where>" + strContains + "</Where><OrderBy><FieldRef Name=\"ID\" /></OrderBy>";
							}
							spquery2.RowLimit = 0U;
							spquery2.DatesInUtc = strSince != null;
							spquery2.ListItemCollectionPosition = null;
							spquery2.ViewAttributes = spquery.ViewAttributes;
							using (SPChunkedStringBuffer xmlInternal = this.List.GetItems(spquery2).GetXmlInternal(null, xmlHelperFlags))
							{
								using (SPXmlTextReader spxmlTextReader2 = new SPXmlTextReader(xmlInternal))
								{
									spxmlTextReader2.WhitespaceHandling = WhitespaceHandling.Significant;
									spxmlTextReader2.MoveToContent();
									if (spxmlTextReader2.NodeType == XmlNodeType.Element && spxmlTextReader2.IsStartElement())
									{
										this.RemoveNodesWithPrefix(spxmlTextReader2, spxmlTextWriter, "s");
									}
								}
							}
						}
						spxmlTextWriter.WriteEndElement();
					}
					spxmlTextWriter.Flush();
				}
				finally
				{
					if (spxmlTextWriter != null)
					{
						spxmlTextWriter.Close();
					}
					if (spxmlTextReader != null)
					{
						spxmlTextReader.Close();
					}
					if (spchunkedStringBuffer != null)
					{
						spchunkedStringBuffer.Dispose();
					}
				}
				spchunkedStringBuffer = spchunkedStringBuffer2;
			}
			else
			{
				this.RemoveXmlNode(spchunkedStringBuffer, "s:Schema");
				this.RenameXmlTagName(spchunkedStringBuffer);
			}
			return spchunkedStringBuffer;
		}

		// Token: 0x060146B1 RID: 83633 RVA: 0x007E7AB4 File Offset: 0x007E5CB4
		private bool ReadXmlNode(XmlReader xrdr, string strName, XmlNodeType type = XmlNodeType.Element)
		{
			bool flag = xrdr.Read();
			if (flag)
			{
				flag = xrdr.NodeType == type && xrdr.Name == strName;
			}
			return flag;
		}

		// Token: 0x060146B2 RID: 83634 RVA: 0x007E7AE8 File Offset: 0x007E5CE8
		private bool SetChangeQueryScope(SPChangeQuery query, string strQuery)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableOneNoteChangeQueryScope))
			{
				return false;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || httpContext.Request == null)
			{
				return false;
			}
			string userAgent = httpContext.Request.UserAgent;
			if (userAgent == null || userAgent.Length == 0 || 0 > userAgent.IndexOf("OneNote", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (strQuery == null || strQuery.Length == 0)
			{
				return false;
			}
			bool flag = false;
			StringReader stringReader = new StringReader(strQuery);
			XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
			try
			{
				XmlNodeType xmlNodeType = xmlReader.MoveToContent();
				bool flag2 = xmlNodeType == XmlNodeType.Element && xmlReader.Name == "Query";
				if (flag2)
				{
					flag2 = this.ReadXmlNode(xmlReader, "Where", XmlNodeType.Element);
					if (flag2)
					{
						flag2 = this.ReadXmlNode(xmlReader, "BeginsWith", XmlNodeType.Element);
						if (flag2)
						{
							flag2 = this.ReadXmlNode(xmlReader, "FieldRef", XmlNodeType.Element);
							if (flag2 && !(xmlReader["Name"] != "FileRef"))
							{
								if (!xmlReader.IsEmptyElement)
								{
									flag2 = this.ReadXmlNode(xmlReader, "FieldRef", XmlNodeType.EndElement);
									if (!flag2)
									{
										goto IL_01E0;
									}
								}
								flag2 = this.ReadXmlNode(xmlReader, "Value", XmlNodeType.Element);
								if (flag2)
								{
									string text = xmlReader.ReadElementContentAsString();
									if (text != null && text.Length != 0 && xmlReader.NodeType == XmlNodeType.EndElement && !(xmlReader.Name != "BeginsWith"))
									{
										flag2 = this.ReadXmlNode(xmlReader, "Where", XmlNodeType.EndElement);
										if (flag2)
										{
											string text2 = this.Web.GetServerRelativeUrlFromUrl(text);
											if (text2 != null && text2.Length != 0)
											{
												if (text2.StartsWith("/", StringComparison.Ordinal))
												{
													text2 = text2.Substring(1);
													if (text2.Length == 0)
													{
														goto IL_01E0;
													}
												}
												query.PathLike = text2;
												query.RecursiveAll = true;
												query.RequireSecurityTrim = false;
												flag = true;
											}
										}
									}
								}
							}
						}
					}
				}
				IL_01E0:;
			}
			catch
			{
			}
			finally
			{
				xmlReader.Close();
				stringReader.Close();
			}
			return flag;
		}

		// Token: 0x060146B3 RID: 83635 RVA: 0x007E7D20 File Offset: 0x007E5F20
		public SPChunkedStringBuffer GetListItemChangesSinceTokenCore(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strChangeToken, string strContains, SyncKnowledge knowledge, string strSyncScope, bool useKnowledge)
		{
			SPListItemChangesHelper.SPGetListItemChangesTelemetry spgetListItemChangesTelemetry = new SPListItemChangesHelper.SPGetListItemChangesTelemetry();
			SPChunkedStringBuffer spchunkedStringBuffer = null;
			SPList splist = null;
			SPChunkedStringBuffer spchunkedStringBuffer2 = null;
			SPChunkedStringBuffer spchunkedStringBuffer3 = null;
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			SPQuery.SPQueryOpt spqueryOpt = SPQuery.SPQueryOpt.None;
			Hashtable hashtable = null;
			Hashtable hashtable2 = null;
			Hashtable hashtable3 = null;
			bool flag4 = false;
			string text = "<listitems xmlns:rs='urn:schemas-microsoft-com:rowset'>\r\n<Changes>\r\n<Id ChangeType=\"Restore\"/>\r\n</Changes>\r\n<rs:data ItemCount=\"0\">\r\n</rs:data>\r\n</listitems>";
			Dictionary<Guid, SPChange> dictionary = null;
			bool flag5 = false;
			uint num = 40U;
			try
			{
				string databaseInformation = this.Site.ContentDatabase.GetDatabaseInformation("SyncId_For_SplitDB");
				long num2 = 0L;
				SyncId replicaId = this.GetReplicaId(databaseInformation, useKnowledge, knowledge, out num2);
				string text2 = SPListItemChangesHelper.FormatGuidForXmlOutput(replicaId.GetGuidId());
				bool flag6;
				if (XmlUtil.AssertNotEmpty(strQueryOptions))
				{
					XmlDocument xmlDocument = new XmlDocument();
					StringReader stringReader = new StringReader(strQueryOptions);
					XmlReader xmlReader = XmlReader.Create(stringReader);
					xmlDocument.Load(xmlReader);
					string text3 = SPListItemChangesHelper.ExtractPagingAttribute(xmlDocument);
					if (text3 != null)
					{
						flag3 = true;
					}
					if (flag3 && useKnowledge && knowledge != null)
					{
						throw new ArgumentException(SPResource.GetString("SoapMethodKnowledgePagingError", new object[0]));
					}
					string text4 = this.ExtractExtraIds(xmlDocument);
					if (text4 != null)
					{
						hashtable3 = new Hashtable();
						foreach (string text5 in text4.Split(new char[] { ',' }))
						{
							hashtable3[int.Parse(text5)] = true;
						}
					}
					spqueryOpt = this.ExtractOptimizations(xmlDocument);
					if (spqueryOpt == SPQuery.SPQueryOpt.None && !XmlUtil.AssertNotEmpty(strQuery) && !this.ExtractRecurrenceOrderBy(xmlDocument))
					{
						spqueryOpt = SPQuery.SPQueryOpt.ItemId | SPQuery.SPQueryOpt.ManyItemIds;
					}
					flag6 = SPListItemChangesHelper.ExtractIncludeFragments(xmlDocument);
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
					flag6 = false;
				}
				if (string.IsNullOrEmpty(strRowLimit))
				{
					strRowLimit = "0";
				}
				if (!flag3)
				{
					spchunkedStringBuffer2 = new SPChunkedStringBuffer(1024);
					spchunkedStringBuffer3 = new SPChunkedStringBuffer(4096);
					this.AppendConfigProperties(spchunkedStringBuffer2);
					SPListItemChangesHelper.AppendAlternateUrls(spchunkedStringBuffer2, this.Site, true);
				}
				SPChangeToken spchangeToken = null;
				bool flag7 = false;
				SPChangeCollection spchangeCollection = null;
				if (strChangeToken == null && knowledge == null)
				{
					splist = this.List;
					spchangeToken = splist.CurrentChangeToken;
					if (!useKnowledge)
					{
						flag2 = true;
					}
					if (splist.ItemCount > 0)
					{
						flag = false;
					}
					spgetListItemChangesTelemetry.Method = "FullSync-NoChangeToken-NoKnowledge";
					spgetListItemChangesTelemetry.ListId = splist.ID;
					SQM.DpIncrementOne(SQMDP.DATAID_REQUESTINITIALSYNC);
					flag5 = true;
				}
				else
				{
					if (!useKnowledge)
					{
						spchangeToken = new SPChangeToken(strChangeToken);
						spgetListItemChangesTelemetry.Method = "SyncFromChangeToken";
						spgetListItemChangesTelemetry.ChangeToken = spchangeToken.ToString();
					}
					bool flag8 = false;
					Guid guid;
					if (SPUtility.TryParseGuid(strListName, out guid))
					{
						flag8 = true;
					}
					if (!flag8)
					{
						splist = this.List;
						spgetListItemChangesTelemetry.ListId = splist.ID;
					}
					else
					{
						spgetListItemChangesTelemetry.ListId = guid;
					}
					if (useKnowledge)
					{
						if (num2 == 0L)
						{
							ULS.SendTraceTag(3248970U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to find change log number. Content Database [{0}] may have been restored. Url: [{1}]", new object[]
							{
								this.Site.ContentDatabase.Name,
								this.Site.Url
							});
							spgetListItemChangesTelemetry.Method = "FullSync-RestoreFromKnowledge1";
							SPChunkedStringBuffer spchunkedStringBuffer4 = new SPChunkedStringBuffer(text.Length);
							spchunkedStringBuffer4.Append(text);
							return spchunkedStringBuffer4;
						}
						spchangeToken = new SPChangeToken(SPChangeCollection.CollectionScope.List, flag8 ? guid : splist.ID, num2);
						spgetListItemChangesTelemetry.Method = "SyncFromKnowledge";
						spgetListItemChangesTelemetry.ChangeToken = spchangeToken.ToString();
					}
					bool flag9 = false;
					SPChangeQuery spchangeQuery;
					try
					{
						spchangeQuery = new SPChangeQuery(false, true);
						spchangeQuery.Item = true;
						spchangeQuery.List = true;
						spchangeQuery.FileFragment = flag6;
						spchangeQuery.FetchLimit = 80L;
						if (useKnowledge)
						{
							spchangeQuery.File = true;
							spchangeQuery.Folder = true;
							spchangeQuery.View = true;
						}
						else
						{
							flag9 = this.SetChangeQueryScope(spchangeQuery, strQuery);
						}
						spchangeQuery.ChangeTokenStart = spchangeToken;
						spchangeCollection = new SPChangeCollection(this.Site, flag8 ? guid : splist.ID, spchangeQuery);
						flag7 = spchangeCollection.Count > 0;
					}
					catch (SPException ex)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_REQUESTSYNCNOCHANGE);
						string text6 = "<listitems xmlns:rs='urn:schemas-microsoft-com:rowset'>\r\n<Changes>\r\n<Id ChangeType=\"InvalidToken\"";
						SPInvalidChangeTokenException ex2 = ex as SPInvalidChangeTokenException;
						if (ex2 != null && ex.ErrorCode == -2130575172)
						{
							text6 = text6 + " MinimumChangeNumber=\"" + ex2.MinimumChangeNumber.ToString() + "\"";
						}
						spgetListItemChangesTelemetry.Method = "Resync";
						text6 += "/>\r\n</Changes>\r\n<rs:data ItemCount=\"0\">\r\n</rs:data>\r\n</listitems>";
						if (spchunkedStringBuffer != null)
						{
							spchunkedStringBuffer.Clear();
						}
						else
						{
							spchunkedStringBuffer = new SPChunkedStringBuffer(text6.Length);
						}
						spchunkedStringBuffer.Append(text6);
						return spchunkedStringBuffer;
					}
					if (flag7)
					{
						if (flag8)
						{
							splist = this.List;
						}
						hashtable = new Hashtable();
						hashtable2 = new Hashtable();
						dictionary = new Dictionary<Guid, SPChange>();
						uint num3 = Convert.ToUInt32(strRowLimit);
						if (num3 > 0U)
						{
							if (hashtable3 != null)
							{
								if (num3 <= (uint)hashtable3.Count)
								{
									flag7 = false;
								}
								else
								{
									num3 -= (uint)hashtable3.Count;
								}
							}
							if (num3 < num)
							{
								num = num3;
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
						spgetListItemChangesTelemetry.AddRawChanges(spchangeCollection);
						foreach (object obj in spchangeCollection)
						{
							SPChange spchange = (SPChange)obj;
							if (spchange is SPChangeItem)
							{
								SPChangeItem spchangeItem = (SPChangeItem)spchange;
								if (!useKnowledge || !this.KnowledgeContainsChange(replicaId, knowledge, spchangeItem.UniqueId, spchangeItem.ChangeNumber))
								{
									int num4 = -1;
									try
									{
										num4 = spchangeItem.Id;
									}
									catch (NotSupportedException ex3)
									{
										ULS.SendTraceTag(4581206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to process a change. Change = {0}. {1}", new object[]
										{
											spchangeItem.ChangeNumber.ToString(CultureInfo.InvariantCulture),
											ex3.ToString()
										}));
									}
									if (num4 != -1)
									{
										flag5 = true;
										SPChangeType changeType = spchangeItem.ChangeType;
										switch (changeType)
										{
										case SPChangeType.Update:
											if (!useKnowledge)
											{
												hashtable[spchangeItem.Id] = spchange;
											}
											break;
										case SPChangeType.Delete:
											hashtable[spchangeItem.Id] = spchange;
											continue;
										case SPChangeType.Rename:
											if (!flag3)
											{
												this.OutputXmlForChange(spgetListItemChangesTelemetry, spchangeItem, spchangeItem.ChangeType, text2, spchunkedStringBuffer3, useKnowledge);
											}
											if (!useKnowledge)
											{
												hashtable[spchangeItem.Id] = spchange;
											}
											break;
										case SPChangeType.MoveAway:
											if (!flag3)
											{
												this.OutputXmlForChange(spgetListItemChangesTelemetry, spchangeItem, spchangeItem.ChangeType, text2, spchunkedStringBuffer3, useKnowledge);
											}
											hashtable.Remove(spchangeItem.Id);
											continue;
										case SPChangeType.MoveInto:
											break;
										case SPChangeType.Restore:
											if (!flag3)
											{
												this.OutputXmlForChange(spgetListItemChangesTelemetry, spchangeItem, spchangeItem.ChangeType, text2, spchunkedStringBuffer3, useKnowledge);
											}
											if (!useKnowledge)
											{
												hashtable[spchangeItem.Id] = spchange;
											}
											break;
										default:
											if (changeType == SPChangeType.SystemUpdate)
											{
												if (!flag3)
												{
													this.OutputXmlForChange(spgetListItemChangesTelemetry, spchangeItem, spchangeItem.ChangeType, text2, spchunkedStringBuffer3, useKnowledge);
												}
												if (!useKnowledge)
												{
													hashtable[spchangeItem.Id] = spchange;
												}
											}
											break;
										}
										hashtable2[spchangeItem.Id] = spchange;
										if ((long)hashtable2.Count == (long)((ulong)num))
										{
											int num5 = 0;
											if (hashtable3 != null)
											{
												num5 = hashtable3.Count;
											}
											spgetListItemChangesTelemetry.NumGLCSAddUpdates += (long)hashtable2.Count;
											if (hashtable3 != null)
											{
												spgetListItemChangesTelemetry.NumGLCSAddUpdates += (long)hashtable3.Count;
											}
											SPChunkedStringBuffer spchunkedStringBuffer5 = spchunkedStringBuffer;
											spchunkedStringBuffer = this.ExecuteQueryOnItems(spchunkedStringBuffer5, hashtable2, hashtable, hashtable3, strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strContains, spqueryOpt, useKnowledge);
											if (spchunkedStringBuffer5 != null)
											{
												spchunkedStringBuffer5.Dispose();
											}
											hashtable2.Clear();
											if (hashtable3 != null)
											{
												num5 -= hashtable3.Count;
												hashtable3 = null;
											}
											flag = true;
											if (this.m_itemsFetched.Count > num5 || (this.m_itemsFetched.ListItemCollectionPosition != null && this.m_itemsFetched.ListItemCollectionPosition.PagingInfo != null))
											{
												spchangeToken = spchange.ChangeToken;
												goto IL_0A8C;
											}
										}
										else
										{
											flag = false;
										}
									}
								}
							}
							else if (spchange is SPChangeFile || spchange is SPChangeFolder || spchange is SPChangeView)
							{
								Guid guid2;
								if (spchange is SPChangeFile)
								{
									guid2 = ((SPChangeFile)spchange).UniqueId;
								}
								else if (spchange is SPChangeFolder)
								{
									guid2 = ((SPChangeFolder)spchange).UniqueId;
								}
								else if (spchange is SPChangeView)
								{
									guid2 = ((SPChangeView)spchange).Id;
								}
								else
								{
									guid2 = Guid.NewGuid();
								}
								if (useKnowledge && !this.KnowledgeContainsChange(replicaId, knowledge, guid2, spchange.ChangeNumber))
								{
									if (spchange is SPChangeView && (spchange.ChangeType == SPChangeType.Add || spchange.ChangeType == SPChangeType.Update || spchange.ChangeType == SPChangeType.Rename || spchange.ChangeType == SPChangeType.SystemUpdate))
									{
										bool flag10 = true;
										try
										{
											if (splist.LightweightViews[guid2] == null)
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
									flag5 = true;
									dictionary[guid2] = spchange;
								}
							}
							else if (spchange is SPChangeFileFragment)
							{
								dictionary[Guid.NewGuid()] = spchange;
							}
							else if (spchange is SPChangeList)
							{
								if (spchange.ChangeType == SPChangeType.Update)
								{
									if (!flag2 && !useKnowledge)
									{
										flag2 = true;
									}
									flag5 = true;
									if (useKnowledge)
									{
										flag4 = true;
									}
								}
								else if (spchange.ChangeType == SPChangeType.Restore)
								{
									ULS.SendTraceTag(3248971U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPChangeType.Restore was found. Content Database: [{0}], Url: [{1}]", new object[]
									{
										this.Site.ContentDatabase.Name,
										this.Site.Url
									});
									if (useKnowledge)
									{
										spgetListItemChangesTelemetry.Method = "FullSync-RestoreFromKnowledge2";
									}
									else
									{
										spgetListItemChangesTelemetry.Method = "FullSync-RestoreFromChangeToken2";
									}
									SPChunkedStringBuffer spchunkedStringBuffer6 = new SPChunkedStringBuffer(text.Length);
									spchunkedStringBuffer6.Append(text);
									return spchunkedStringBuffer6;
								}
							}
						}
						spchangeToken = spchangeCollection.LastChangeToken;
						if (spchangeCollection.Count > 0)
						{
							if (flag9)
							{
								spchangeQuery.ChangeTokenStart = spchangeToken;
								spchangeCollection = new SPChangeCollection(this.Site, flag8 ? guid : splist.ID, spchangeQuery);
							}
							else
							{
								spchangeCollection = splist.GetChanges(spchangeToken);
							}
							flag7 = spchangeCollection.Count > 0;
						}
						else
						{
							flag7 = false;
						}
					}
				}
				IL_0A8C:
				if (dictionary != null && dictionary.Count > 0)
				{
					foreach (SPChange spchange2 in dictionary.Values)
					{
						this.OutputXmlForChange(spgetListItemChangesTelemetry, spchange2, spchange2.ChangeType, text2, spchunkedStringBuffer3, useKnowledge);
					}
				}
				if (flag)
				{
					if (spchunkedStringBuffer == null)
					{
						string text7 = "<listitems xmlns:rs='urn:schemas-microsoft-com:rowset'><rs:data ItemCount=\"0\"></rs:data></listitems>";
						spchunkedStringBuffer = new SPChunkedStringBuffer(text7.Length);
						spchunkedStringBuffer.Append(text7);
					}
				}
				else
				{
					if (hashtable2 != null)
					{
						spgetListItemChangesTelemetry.NumGLCSAddUpdates += (long)hashtable2.Count;
					}
					if (hashtable3 != null)
					{
						spgetListItemChangesTelemetry.NumGLCSAddUpdates += (long)hashtable3.Count;
					}
					SPChunkedStringBuffer spchunkedStringBuffer7 = spchunkedStringBuffer;
					spchunkedStringBuffer = this.ExecuteQueryOnItems(spchunkedStringBuffer7, hashtable2, hashtable, hashtable3, strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strContains, spqueryOpt, useKnowledge);
					if (spchunkedStringBuffer7 != null)
					{
						spchunkedStringBuffer7.Dispose();
					}
				}
				if (!flag3)
				{
					if (splist != null && !this.IsUserInfoList(splist))
					{
						spchunkedStringBuffer2.Append(" EffectivePermMask='" + splist.EffectiveBasePermissions.ToString() + "'");
					}
					if (flag2)
					{
						using (SPChunkedStringBuffer spchunkedStringBuffer8 = new SPChunkedStringBuffer())
						{
							using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer8))
							{
								splist.GetSchemaXml(spxmlTextWriter, false);
								spxmlTextWriter.Flush();
							}
							spchunkedStringBuffer3.Append(spchunkedStringBuffer8);
						}
					}
					if (hashtable != null && hashtable.Count > 0)
					{
						IDictionaryEnumerator enumerator3 = hashtable.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							SPChangeItem spchangeItem2 = (SPChangeItem)enumerator3.Value;
							if (spchangeItem2.ChangeType == SPChangeType.Delete)
							{
								this.OutputXmlForChange(spgetListItemChangesTelemetry, spchangeItem2, spchangeItem2.ChangeType, text2, spchunkedStringBuffer3, useKnowledge);
							}
							else if (!useKnowledge)
							{
								this.OutputXmlForChange(spgetListItemChangesTelemetry, spchangeItem2, SPChangeType.Delete, text2, spchunkedStringBuffer3, useKnowledge);
							}
						}
					}
					spchunkedStringBuffer3.Insert(0, ">\r\n");
					if (flag7)
					{
						spchunkedStringBuffer3.Insert(0, " MoreChanges=\"TRUE\"");
					}
					if (spchangeCollection != null && useKnowledge)
					{
						spchunkedStringBuffer3.Insert(0, " ServerTime=\"" + SPUtility.CreateSqlStringFromDateTime(spchangeCollection.ChangesReadTime) + "\"");
					}
					if (spchangeToken != null && !useKnowledge)
					{
						spchunkedStringBuffer3.Insert(0, " LastChangeToken=\"" + spchangeToken.ToString() + "\"");
					}
					if (flag4)
					{
						spchunkedStringBuffer3.Insert(0, " SchemaChanged=\"TRUE\" ");
					}
					spchunkedStringBuffer3.Insert(0, "<Changes");
					if (useKnowledge && flag5)
					{
						SyncKnowledge syncKnowledge = this.GenerateNewKnowledge(replicaId, null, spchangeToken);
						this.AppendMadeWithKnowledge(syncKnowledge, spchunkedStringBuffer3);
					}
					spchunkedStringBuffer3.Append("</Changes>\r\n");
					int num6 = spchunkedStringBuffer.IndexOf("<rs:data");
					if (num6 == -1)
					{
						num6 = spchunkedStringBuffer.LastIndexOf("</listitems>");
					}
					int length = "<listitems".Length;
					SPChunkedStringBuffer spchunkedStringBuffer9 = null;
					try
					{
						spchunkedStringBuffer9 = new SPChunkedStringBuffer(spchunkedStringBuffer.Length + spchunkedStringBuffer3.Length + spchunkedStringBuffer2.Length);
						spchunkedStringBuffer9.Append(spchunkedStringBuffer, 0, length);
						spchunkedStringBuffer9.Append(spchunkedStringBuffer2);
						spchunkedStringBuffer9.Append(spchunkedStringBuffer, length, num6 - length);
						spchunkedStringBuffer9.Append(spchunkedStringBuffer3);
						spchunkedStringBuffer9.Append(spchunkedStringBuffer, num6, spchunkedStringBuffer.Length - num6);
					}
					finally
					{
						if (spchunkedStringBuffer != null)
						{
							spchunkedStringBuffer.Dispose();
						}
						spchunkedStringBuffer = spchunkedStringBuffer9;
					}
				}
			}
			catch (Exception ex4)
			{
				spgetListItemChangesTelemetry.Result = ex4.ToString();
				throw;
			}
			finally
			{
				if (spchunkedStringBuffer2 != null)
				{
					spchunkedStringBuffer2.Dispose();
				}
				if (spchunkedStringBuffer3 != null)
				{
					spchunkedStringBuffer3.Dispose();
				}
				spgetListItemChangesTelemetry.Log();
			}
			return spchunkedStringBuffer;
		}

		// Token: 0x060146B4 RID: 83636 RVA: 0x007E8BF8 File Offset: 0x007E6DF8
		private void AppendMadeWithKnowledge(SyncKnowledge knowledge, SPChunkedStringBuffer buf)
		{
			if (knowledge == null)
			{
				return;
			}
			buf.Append("<MadeWithKnowledge>");
			StringBuilder stringBuilder = new StringBuilder(1024);
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				OmitXmlDeclaration = true,
				ConformanceLevel = ConformanceLevel.Fragment
			}))
			{
				xmlWriter.WriteStartElement("sync", "syncKnowledge", "http://schemas.microsoft.com/2008/03/sync/");
				xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/2008/03/sync/");
				knowledge.WriteXml(xmlWriter);
				xmlWriter.WriteEndElement();
			}
			buf.Append(stringBuilder.ToString());
			buf.Append("</MadeWithKnowledge>\r\n");
		}

		// Token: 0x060146B5 RID: 83637 RVA: 0x007E8CA0 File Offset: 0x007E6EA0
		internal static SyncIdFormatGroup GetIdFormatGroup()
		{
			return new SyncIdFormatGroup
			{
				ItemIdFormat = 
				{
					IsVariableLength = false,
					Length = 16
				},
				ReplicaIdFormat = 
				{
					IsVariableLength = false,
					Length = 16
				}
			};
		}

		// Token: 0x060146B6 RID: 83638 RVA: 0x007E8CE8 File Offset: 0x007E6EE8
		private SyncKnowledge GenerateNewKnowledge(SyncId syncId, SyncKnowledge oldKnowledge, SPChangeToken changeToken)
		{
			SyncKnowledge syncKnowledge = null;
			if (changeToken.ChangeNumber != SPChangeToken.InvalidChangeNumber)
			{
				syncKnowledge = new SyncKnowledge(SPListItemChangesHelper.GetIdFormatGroup(), syncId, (ulong)changeToken.ChangeNumber);
			}
			if (oldKnowledge != null)
			{
				syncKnowledge.Combine(oldKnowledge);
			}
			return syncKnowledge;
		}

		// Token: 0x0400D587 RID: 54663
		internal const string GuidFormat = "B";

		// Token: 0x0400D588 RID: 54664
		internal const string KnowledgeSchemaUrl = "http://schemas.microsoft.com/2008/03/sync/";

		// Token: 0x0400D589 RID: 54665
		private HttpContext m_context;

		// Token: 0x0400D58A RID: 54666
		private SPList m_list;

		// Token: 0x0400D58B RID: 54667
		private string m_viewId = "";

		// Token: 0x0400D58C RID: 54668
		private SPView m_view;

		// Token: 0x0400D58D RID: 54669
		private static string[][] s_globalProperties = new string[][]
		{
			new string[] { "MinTimeBetweenSyncs", "min-time-between-syncs", "0" },
			new string[] { "RecommendedTimeBetweenSyncs", "recommended-time-between-syncs", "180" },
			new string[] { "MaxBulkDocumentSyncSize", "max-bulk-document-sync-size", "500" },
			new string[] { "MaxRecommendedEmbeddedFileSize", "max-recommended-embedded-file-size", "500" }
		};

		// Token: 0x0400D58E RID: 54670
		private static SPUrlZone[] s_alternateUrlZoneOrder = new SPUrlZone[]
		{
			SPUrlZone.Intranet,
			SPUrlZone.Default,
			SPUrlZone.Extranet,
			SPUrlZone.Internet,
			SPUrlZone.Custom
		};

		// Token: 0x0400D58F RID: 54671
		private SPListItemCollection m_itemsFetched;

		// Token: 0x0200206E RID: 8302
		private enum GlobalProp
		{
			// Token: 0x0400D591 RID: 54673
			attributeName,
			// Token: 0x0400D592 RID: 54674
			propertyName,
			// Token: 0x0400D593 RID: 54675
			defaultValue
		}

		// Token: 0x0200206F RID: 8303
		private class SPGetListItemChangesTelemetry
		{
			// Token: 0x170061DD RID: 25053
			// (get) Token: 0x060146B8 RID: 83640 RVA: 0x007E8DF2 File Offset: 0x007E6FF2
			// (set) Token: 0x060146B9 RID: 83641 RVA: 0x007E8DFA File Offset: 0x007E6FFA
			public string Method { get; set; }

			// Token: 0x170061DE RID: 25054
			// (get) Token: 0x060146BA RID: 83642 RVA: 0x007E8E03 File Offset: 0x007E7003
			// (set) Token: 0x060146BB RID: 83643 RVA: 0x007E8E0B File Offset: 0x007E700B
			public string Result { get; set; }

			// Token: 0x170061DF RID: 25055
			// (get) Token: 0x060146BC RID: 83644 RVA: 0x007E8E14 File Offset: 0x007E7014
			// (set) Token: 0x060146BD RID: 83645 RVA: 0x007E8E1C File Offset: 0x007E701C
			public Guid ListId { get; set; }

			// Token: 0x170061E0 RID: 25056
			// (get) Token: 0x060146BE RID: 83646 RVA: 0x007E8E25 File Offset: 0x007E7025
			// (set) Token: 0x060146BF RID: 83647 RVA: 0x007E8E2D File Offset: 0x007E702D
			public string ChangeToken { get; set; }

			// Token: 0x170061E1 RID: 25057
			// (get) Token: 0x060146C0 RID: 83648 RVA: 0x007E8E36 File Offset: 0x007E7036
			// (set) Token: 0x060146C1 RID: 83649 RVA: 0x007E8E3E File Offset: 0x007E703E
			public long NumGLCSAddUpdates { get; set; }

			// Token: 0x170061E2 RID: 25058
			// (get) Token: 0x060146C2 RID: 83650 RVA: 0x007E8E47 File Offset: 0x007E7047
			// (set) Token: 0x060146C3 RID: 83651 RVA: 0x007E8E4F File Offset: 0x007E704F
			public long NumGLCSDeletes { get; set; }

			// Token: 0x170061E3 RID: 25059
			// (get) Token: 0x060146C4 RID: 83652 RVA: 0x007E8E58 File Offset: 0x007E7058
			// (set) Token: 0x060146C5 RID: 83653 RVA: 0x007E8E60 File Offset: 0x007E7060
			public long NumRawChanges { get; set; }

			// Token: 0x170061E4 RID: 25060
			// (get) Token: 0x060146C6 RID: 83654 RVA: 0x007E8E69 File Offset: 0x007E7069
			// (set) Token: 0x060146C7 RID: 83655 RVA: 0x007E8E71 File Offset: 0x007E7071
			public long NumRawAdds { get; set; }

			// Token: 0x170061E5 RID: 25061
			// (get) Token: 0x060146C8 RID: 83656 RVA: 0x007E8E7A File Offset: 0x007E707A
			// (set) Token: 0x060146C9 RID: 83657 RVA: 0x007E8E82 File Offset: 0x007E7082
			public long NumRawUpdates { get; set; }

			// Token: 0x170061E6 RID: 25062
			// (get) Token: 0x060146CA RID: 83658 RVA: 0x007E8E8B File Offset: 0x007E708B
			// (set) Token: 0x060146CB RID: 83659 RVA: 0x007E8E93 File Offset: 0x007E7093
			public long NumRawDeletes { get; set; }

			// Token: 0x170061E7 RID: 25063
			// (get) Token: 0x060146CC RID: 83660 RVA: 0x007E8E9C File Offset: 0x007E709C
			// (set) Token: 0x060146CD RID: 83661 RVA: 0x007E8EA4 File Offset: 0x007E70A4
			public long MaxChangeNumberSeen { get; set; }

			// Token: 0x060146CE RID: 83662 RVA: 0x007E8EB0 File Offset: 0x007E70B0
			public void AddRawChanges(SPChangeCollection changes)
			{
				this.NumRawChanges += (long)changes.Count;
				foreach (object obj in changes)
				{
					SPChange spchange = (SPChange)obj;
					this.MaxChangeNumberSeen = Math.Max(this.MaxChangeNumberSeen, spchange.ChangeNumber);
					switch (spchange.ChangeType)
					{
					case SPChangeType.Add:
					case SPChangeType.MoveInto:
					case SPChangeType.Restore:
						this.NumRawAdds += 1L;
						break;
					case SPChangeType.Update:
					case SPChangeType.Rename:
						this.NumRawUpdates += 1L;
						break;
					case SPChangeType.Delete:
					case SPChangeType.MoveAway:
						this.NumRawDeletes += 1L;
						break;
					}
				}
			}

			// Token: 0x060146CF RID: 83663 RVA: 0x007E8F8C File Offset: 0x007E718C
			public void Log()
			{
				try
				{
					ULS.SendTraceTag(833666U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "GetListItemChangesSince [Method={0}][Result={1}][ListId={2}][ChangeToken={3}][MaxChgNumSeen={4}][NumRawChanges={5}][NumRawAdds={6}][NumRawUpds={7}][NumRawDels={8}][NumGLCSAddUpds={9}][NumGLCSDels={10}]", new object[]
					{
						this.Method, this.Result, this.ListId, this.ChangeToken, this.MaxChangeNumberSeen, this.NumRawChanges, this.NumRawAdds, this.NumRawUpdates, this.NumRawDeletes, this.NumGLCSAddUpdates,
						this.NumGLCSDeletes
					});
				}
				catch
				{
				}
			}
		}
	}
}
