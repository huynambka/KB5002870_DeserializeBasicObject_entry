using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BEE RID: 7150
	internal class SPSiteTrackedItemUpdateHelper
	{
		// Token: 0x06011C37 RID: 72759 RVA: 0x006DF207 File Offset: 0x006DD407
		internal SPSiteTrackedItemUpdateHelper(SPSite parentSite)
			: this(parentSite, 60U)
		{
		}

		// Token: 0x06011C38 RID: 72760 RVA: 0x006DF214 File Offset: 0x006DD414
		internal SPSiteTrackedItemUpdateHelper(SPSite parentSite, uint batchSize)
		{
			if (parentSite == null)
			{
				throw new ArgumentNullException("parentSite");
			}
			if (batchSize > 60U || batchSize == 0U)
			{
				throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "BatchSize must be between 1 and {0}", new object[] { 60U }));
			}
			this.parentSite = parentSite;
			this.batchSize = batchSize;
		}

		// Token: 0x170056C1 RID: 22209
		// (get) Token: 0x06011C39 RID: 72761 RVA: 0x006DF278 File Offset: 0x006DD478
		private HashSet<string> ReferenceCompositeKeyFieldSet
		{
			get
			{
				if (this.referenceCompositeKeyFieldSet == null)
				{
					this.referenceCompositeKeyFieldSet = new HashSet<string>();
					foreach (string text in SPIRReference.CompositeKeyFields)
					{
						this.referenceCompositeKeyFieldSet.Add(text);
					}
				}
				return this.referenceCompositeKeyFieldSet;
			}
		}

		// Token: 0x170056C2 RID: 22210
		// (get) Token: 0x06011C3A RID: 72762 RVA: 0x006DF2C4 File Offset: 0x006DD4C4
		private string ViewFieldsXml
		{
			get
			{
				if (this.viewFieldsXml == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (!SPKillSwitch.IsActivated(SPSiteTrackedItemUpdateHelper.RetrieveParentUniqueIdKillswitch, "3/28/2018", "Explicitly retrieve field ParentUniqueId"))
					{
						foreach (string text in SPSiteTrackedItemUpdateHelper.ViewFieldNames)
						{
							stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", text);
						}
					}
					else
					{
						foreach (string text2 in SPSiteTrackedItemUpdateHelper.ViewFieldNamesOld)
						{
							stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", text2);
						}
					}
					this.viewFieldsXml = stringBuilder.ToString();
				}
				return this.viewFieldsXml;
			}
		}

		// Token: 0x06011C3B RID: 72763 RVA: 0x006DF363 File Offset: 0x006DD563
		internal static bool ShouldDeleteReference(IRReference reference, DateTime syncDateTime)
		{
			return reference.Inaccessible && reference.InaccessibleDateTime < syncDateTime - SPSiteTrackedItemUpdateHelper.InaccessibleReferenceTTL;
		}

		// Token: 0x06011C3C RID: 72764 RVA: 0x006DF390 File Offset: 0x006DD590
		private static string[] GetFieldsToCheckUpdate()
		{
			IRReference reference = new IRReference();
			return new string[]
			{
				ItemReferenceUtil.GetMemberName<DateTime>(() => reference.InaccessibleDateTime),
				ItemReferenceUtil.GetMemberName<bool>(() => reference.Inaccessible),
				ItemReferenceUtil.GetMemberName<string>(() => reference.Title),
				ItemReferenceUtil.GetMemberName<int>(() => reference.ChildCount),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemFileSystemObjectType),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemFileType),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemPath),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemProgId),
				ItemReferenceUtil.GetMemberName<double>(() => reference.RemoteItemSize),
				ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemParentUniqueId),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemWebTemplate),
				ItemReferenceUtil.GetMemberName<int>(() => reference.RemoteItemWebTemplateId),
				ItemReferenceUtil.GetMemberName<DateTime>(() => reference.RemoteItemModifiedDateTime),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemModifierDisplayName),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemModifierID),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemModifierSipAddress),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemLinkingUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemListUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemParentListViewUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRedirectedEmbedUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRedirectedPreviewUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRedirectedUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRelativeUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemSiteUrl),
				ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemWebUrl)
			};
		}

		// Token: 0x06011C3D RID: 72765 RVA: 0x006DFA0C File Offset: 0x006DDC0C
		internal static List<IRReference> GetUpdatesForUserByLogin(SPSite contextSite, string userLogin, IList<IRReference> references, DateTime syncDateTime, out string siteRedirectUrl)
		{
			return SPSiteTrackedItemUpdateHelper.GetUpdatesForUser(contextSite, references, syncDateTime, out siteRedirectUrl, delegate(SPSite site)
			{
				SPUser byLoginNoThrow = contextSite.RootWeb.AllUsers.GetByLoginNoThrow(userLogin);
				if (byLoginNoThrow == null)
				{
					ULS.SendTraceTag(36545884U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user with login '{0}' on site '{1}'.", new object[] { userLogin, site.Url });
				}
				return byLoginNoThrow;
			});
		}

		// Token: 0x06011C3E RID: 72766 RVA: 0x006DFAAC File Offset: 0x006DDCAC
		internal static List<IRReference> GetUpdatesForUserByEmail(SPSite contextSite, string email, IList<IRReference> references, DateTime syncDateTime, out string siteRedirectUrl)
		{
			return SPSiteTrackedItemUpdateHelper.GetUpdatesForUser(contextSite, references, syncDateTime, out siteRedirectUrl, delegate(SPSite site)
			{
				SPUser byEmailCore = site.RootWeb.AllUsers.GetByEmailCore(email, true);
				if (byEmailCore == null)
				{
					ULS.SendTraceTag(36545885U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user with email '{0}' on site '{1}'.", new object[] { email, site.Url });
				}
				return byEmailCore;
			});
		}

		// Token: 0x06011C3F RID: 72767 RVA: 0x006DFADC File Offset: 0x006DDCDC
		internal static List<IRReference> GetUpdatesForUser(SPSite contextSite, IList<IRReference> references, DateTime syncDateTime, out string siteRedirectUrl, Func<SPSite, SPUser> getUserFunc)
		{
			if (contextSite == null)
			{
				throw new ArgumentNullException("contextSite");
			}
			if (references == null)
			{
				throw new ArgumentNullException("references");
			}
			siteRedirectUrl = null;
			if (references.Count == 0)
			{
				return new List<IRReference>();
			}
			Guid remoteItemSiteId = references[0].RemoteItemSiteId;
			foreach (IRReference irreference in references)
			{
				if (remoteItemSiteId != irreference.RemoteItemSiteId)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Not all tracked items are in the same site: {0}, {1}", new object[] { remoteItemSiteId, irreference.RemoteItemSiteId }));
				}
				if (irreference.OwnerTenantId != contextSite.SafeSubScriptionId)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Tracked item is not in curent tenant. Tracked Item tenant Id: {0}, Current Tenant Id: {1} ", new object[] { irreference.OwnerTenantId, contextSite.SafeSubScriptionId }));
				}
			}
			SPSite spsite = null;
			List<IRReference> list;
			try
			{
				if (SPSiteTrackedItemUpdateHelper.LookupSite(remoteItemSiteId, out spsite, out siteRedirectUrl))
				{
					SPUser spuser = getUserFunc(spsite);
					if (spuser == null)
					{
						ULS.SendTraceTag(36545886U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot found user on target site '{0}'. Mark all items inaccessible.", new object[] { spsite.Url });
						return SPSiteTrackedItemUpdateHelper.CreateUpdatesForInaccessibleItems(references, syncDateTime);
					}
					using (SPSite spsite2 = new SPSite(remoteItemSiteId, spuser.UserToken))
					{
						SPSiteTrackedItemUpdateHelper spsiteTrackedItemUpdateHelper = new SPSiteTrackedItemUpdateHelper(spsite2);
						return spsiteTrackedItemUpdateHelper.GetUpdates(references, syncDateTime);
					}
				}
				ULS.SendTraceTag(36545887U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The site has been moved to new location '{0}'", new object[] { siteRedirectUrl });
				list = new List<IRReference>();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36545888U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed to check tracked item updates on site '{0}'. Error: {1}", new object[] { remoteItemSiteId, ex });
				throw;
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
			return list;
		}

		// Token: 0x06011C40 RID: 72768 RVA: 0x006DFD0C File Offset: 0x006DDF0C
		private static bool LookupSite(Guid siteId, out SPSite site, out string redirectUrl)
		{
			site = new SPSite(siteId);
			redirectUrl = null;
			return true;
		}

		// Token: 0x06011C41 RID: 72769 RVA: 0x006DFD1C File Offset: 0x006DDF1C
		internal static List<IRReference> CreateUpdatesForInaccessibleItems(IEnumerable<IRReference> references, DateTime syncDateTime)
		{
			List<IRReference> list = new List<IRReference>();
			foreach (IRReference irreference in references)
			{
				IRReference irreference2 = SPSiteTrackedItemUpdateHelper.CreateUpdateForInaccessibleItem(irreference, syncDateTime);
				if (!irreference.Inaccessible || SPSiteTrackedItemUpdateHelper.ShouldDeleteReference(irreference2, syncDateTime))
				{
					list.Add(irreference2);
				}
			}
			return list;
		}

		// Token: 0x06011C42 RID: 72770 RVA: 0x006DFD84 File Offset: 0x006DDF84
		internal List<IRReference> GetUpdates(IList<IRReference> references, DateTime syncDateTime)
		{
			ULS.SendTraceTag(34627846U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Reading metadata from {0} tracked items.", new object[] { references.Count });
			List<IRReference> list2;
			using (new SPMonitoredScope("SPSiteTrackedItemUpdateHelper.GetUpdates"))
			{
				Dictionary<Guid, IRReference> dictionary = new Dictionary<Guid, IRReference>();
				Dictionary<Guid, Dictionary<Guid, List<int>>> webItemDictionary = this.GetWebItemDictionary(references, dictionary);
				List<IRReference> references2 = this.GetReferences(webItemDictionary, syncDateTime);
				List<IRReference> list = new List<IRReference>();
				foreach (IRReference irreference in references2)
				{
					IRReference irreference2 = dictionary[irreference.RemoteItemItemUniqueId];
					IRReference update = this.GetUpdate(irreference2, irreference);
					if (update != null)
					{
						list.Add(update);
					}
					dictionary.Remove(irreference.RemoteItemItemUniqueId);
				}
				if (dictionary.Count > 0)
				{
					list.AddRange(SPSiteTrackedItemUpdateHelper.CreateUpdatesForInaccessibleItems(dictionary.Values, syncDateTime));
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06011C43 RID: 72771 RVA: 0x006DFE98 File Offset: 0x006DE098
		internal List<IRReference> GetReferences(Dictionary<Guid, Dictionary<Guid, List<int>>> webListDict, DateTime syncDateTime)
		{
			List<IRReference> list4;
			using (new SPMonitoredScope("SPSiteTrackedItemUpdateHelper.GetReferences"))
			{
				List<IRReference> list = new List<IRReference>();
				foreach (Guid guid in webListDict.Keys)
				{
					using (SPWeb spweb = this.OpenWeb(guid))
					{
						if (spweb != null)
						{
							Dictionary<Guid, List<int>> dictionary = webListDict[guid];
							using (Dictionary<Guid, List<int>>.KeyCollection.Enumerator enumerator2 = dictionary.Keys.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									Guid guid2 = enumerator2.Current;
									SPList list2 = this.GetList(spweb, guid2);
									if (list2 != null)
									{
										List<int> list3 = dictionary[guid2];
										list.AddRange(this.GetReferences(list2, list3, syncDateTime));
									}
									else
									{
										ULS.SendTraceTag(25473683U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The user does not have access to the list '{0}'.", new object[] { guid2 });
									}
								}
								continue;
							}
						}
						ULS.SendTraceTag(25473684U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The user does not have access to web '{0}'.", new object[] { guid });
					}
				}
				list4 = list;
			}
			return list4;
		}

		// Token: 0x06011C44 RID: 72772 RVA: 0x006E0038 File Offset: 0x006DE238
		protected SPWeb OpenWeb(Guid webId)
		{
			try
			{
				return this.parentSite.OpenWeb(webId);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(25473685U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot open web '{0}'. Error: {1}", new object[] { webId, ex });
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(25473686U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot access web '{0}'. Error: {1}", new object[] { webId, ex2 });
			}
			return null;
		}

		// Token: 0x06011C45 RID: 72773 RVA: 0x006E00D4 File Offset: 0x006DE2D4
		protected SPList GetList(SPWeb web, Guid listId)
		{
			SPList splist;
			try
			{
				splist = web.Lists.GetListById(listId, false);
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(25473687U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot access list '{0}'. Error: {1}", new object[] { listId, ex });
				splist = null;
			}
			return splist;
		}

		// Token: 0x06011C46 RID: 72774 RVA: 0x006E0134 File Offset: 0x006DE334
		protected virtual void PopulateReferenceList(SPList list, List<int> ids, List<IRReference> references, DateTime syncDateTime)
		{
			IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(SPOperationId.Sharing_SharedWithMe_GetReferenceUpdatesInList, SPScenarioId.SharePoint, SPComponentId.Sharing, SPFeatureId.Sharing_SharedWithMe, SPPropertyId.SharePoint, null, true, null, default(Guid), default(Guid));
			try
			{
				SPQuery spquery = this.BuildQuery(ids);
				SPListItemCollection items = list.GetItems(spquery);
				foreach (object obj in items)
				{
					SPListItem splistItem = (SPListItem)obj;
					SharedWithContext sharedWithContext = new SharedWithContext
					{
						SourceItem = splistItem
					};
					IRReference irreferenceForCheckingUpdate = IRReferenceProvider.GetIRReferenceForCheckingUpdate(sharedWithContext, syncDateTime);
					references.Add(irreferenceForCheckingUpdate);
				}
				incomingRequestQosEvent.SetResult(QosErrorType.Success, "Successfully read reference updates in a list.", 0, null);
			}
			catch (Exception)
			{
				incomingRequestQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Failed to read reference update in a list.", 0, null);
			}
			finally
			{
				SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "PopulateReferenceList", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPSiteTrackedItemUpdateHelper.cs", 521);
			}
		}

		// Token: 0x06011C47 RID: 72775 RVA: 0x006E0270 File Offset: 0x006DE470
		private Dictionary<Guid, Dictionary<Guid, List<int>>> GetWebItemDictionary(IEnumerable<IRReference> references, Dictionary<Guid, IRReference> existingReferenceDictionary)
		{
			Dictionary<Guid, Dictionary<Guid, List<int>>> dictionary = new Dictionary<Guid, Dictionary<Guid, List<int>>>();
			foreach (IRReference irreference in references)
			{
				if (this.parentSite.ID != irreference.RemoteItemSiteId)
				{
					throw new ArgumentException("The remote site of a reference does not match the parent site.", "references");
				}
				existingReferenceDictionary.Add(irreference.RemoteItemItemUniqueId, irreference);
				Dictionary<Guid, List<int>> dictionary2;
				if (!dictionary.TryGetValue(irreference.RemoteItemWebId, out dictionary2))
				{
					dictionary2 = new Dictionary<Guid, List<int>>();
					dictionary.Add(irreference.RemoteItemWebId, dictionary2);
				}
				List<int> list;
				if (!dictionary2.TryGetValue(irreference.RemoteItemListId, out list))
				{
					list = new List<int>();
					dictionary2.Add(irreference.RemoteItemListId, list);
				}
				list.Add(irreference.RemoteItemItemId);
			}
			return dictionary;
		}

		// Token: 0x06011C48 RID: 72776 RVA: 0x006E034C File Offset: 0x006DE54C
		private List<IRReference> GetReferences(SPList list, ICollection<int> ids, DateTime syncDateTime)
		{
			List<IRReference> list2 = new List<IRReference>();
			List<int> list3 = new List<int>();
			foreach (int num in ids)
			{
				list3.Add(num);
				if ((long)list3.Count > (long)((ulong)this.batchSize))
				{
					this.PopulateReferenceList(list, list3, list2, syncDateTime);
					list3 = new List<int>();
				}
			}
			if (list3.Count > 0)
			{
				this.PopulateReferenceList(list, list3, list2, syncDateTime);
			}
			return list2;
		}

		// Token: 0x06011C49 RID: 72777 RVA: 0x006E03D4 File Offset: 0x006DE5D4
		private SPQuery BuildQuery(ICollection<int> ids)
		{
			SPQuery spquery = new SPQuery();
			StringBuilder stringBuilder = new StringBuilder("<Where><In><FieldRef Name=\"ID\" /><Values>");
			foreach (int num in ids)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Value Type=\"Number\">{0}</Value>", new object[] { num });
			}
			stringBuilder.Append("</Values></In></Where>");
			spquery.Query = stringBuilder.ToString();
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			spquery.RowLimit = this.batchSize;
			spquery.DatesInUtc = true;
			spquery.Joins = "\r\n<Join Type=\"LEFT\" ListAlias=\"User Information List\">\r\n    <Eq>\r\n        <FieldRef Name=\"Editor\" RefType=\"Id\"/>\r\n        <FieldRef List=\"User Information List\" Name=\"ID\"/>\r\n    </Eq>\r\n</Join>\r\n";
			spquery.ProjectedFields = SPSiteTrackedItemUpdateHelper.GetProjectedFieldDefinition("EditorLoginName", "Name") + SPSiteTrackedItemUpdateHelper.GetProjectedFieldDefinition("EditorTitle", "Title") + SPSiteTrackedItemUpdateHelper.GetProjectedFieldDefinition("EditorSipAddress", "SipAddress");
			spquery.ViewFields = this.ViewFieldsXml;
			return spquery;
		}

		// Token: 0x06011C4A RID: 72778 RVA: 0x006E04D4 File Offset: 0x006DE6D4
		private static string GetProjectedFieldDefinition(string projectedFieldName, string sourceFieldName)
		{
			return string.Format(CultureInfo.InvariantCulture, "<Field Name='{0}' Type='Lookup' List='User Information List' ShowField='{1}'/>", new object[] { projectedFieldName, sourceFieldName });
		}

		// Token: 0x06011C4B RID: 72779 RVA: 0x006E0500 File Offset: 0x006DE700
		private static IRReference CreateUpdateForInaccessibleItem(IRReference existingReference, DateTime syncDateTime)
		{
			return IRReferenceProvider.GetIRReferenceForInaccessibleItem(existingReference.ReferenceId, existingReference.OwnerTenantId, existingReference.RemoteItemSiteId, existingReference.RemoteItemWebId, existingReference.RemoteItemListId, existingReference.RemoteItemItemId, existingReference.Inaccessible ? existingReference.InaccessibleDateTime : syncDateTime, syncDateTime);
		}

		// Token: 0x06011C4C RID: 72780 RVA: 0x006E0540 File Offset: 0x006DE740
		private IRReference GetUpdate(IRReference existingReference, IRReference newReference)
		{
			IRReference irreference = new IRReference
			{
				ReferenceId = existingReference.ReferenceId
			};
			Dictionary<string, object> asDictionary = newReference.GetAsDictionary(true);
			Dictionary<string, object> asDictionary2 = existingReference.GetAsDictionary(false);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			bool flag = false;
			foreach (string text in asDictionary.Keys)
			{
				object obj = asDictionary[text];
				object obj2;
				asDictionary2.TryGetValue(text, out obj2);
				if (!this.ReferenceCompositeKeyFieldSet.Contains(text) && text != ItemReferenceUtil.GetMemberName<DateTime>(() => new IRReference().LastSyncDateTime))
				{
					if ((obj == null && obj2 == null) || (obj != null && ((obj is string && string.IsNullOrEmpty(obj as string) && obj2 == null) || obj.Equals(obj2))))
					{
						continue;
					}
					flag = true;
				}
				dictionary.Add(text, obj);
			}
			if (flag)
			{
				irreference.InitFromDictionary(dictionary);
				return irreference;
			}
			return null;
		}

		// Token: 0x0400BA28 RID: 47656
		private const uint MaxBatchSize = 60U;

		// Token: 0x0400BA29 RID: 47657
		private readonly SPSite parentSite;

		// Token: 0x0400BA2A RID: 47658
		private readonly uint batchSize;

		// Token: 0x0400BA2B RID: 47659
		private HashSet<string> referenceCompositeKeyFieldSet;

		// Token: 0x0400BA2C RID: 47660
		private string viewFieldsXml;

		// Token: 0x0400BA2D RID: 47661
		internal static readonly TimeSpan InaccessibleReferenceTTL = TimeSpan.FromDays(90.0);

		// Token: 0x0400BA2E RID: 47662
		private static readonly string[] ViewFieldNamesOld = new string[] { "UniqueId", "EncodedAbsUrl", "Editor", "EditorLoginName", "EditorTitle", "EditorSipAddress" };

		// Token: 0x0400BA2F RID: 47663
		private static readonly string[] ViewFieldNames = new string[] { "UniqueId", "EncodedAbsUrl", "Editor", "EditorLoginName", "EditorTitle", "EditorSipAddress", "ParentUniqueId" };

		// Token: 0x0400BA30 RID: 47664
		internal static readonly string[] FieldsToCheckUpdate = SPSiteTrackedItemUpdateHelper.GetFieldsToCheckUpdate();

		// Token: 0x0400BA31 RID: 47665
		private static Guid RetrieveParentUniqueIdKillswitch = new Guid("{99493CEC-4C9D-45C2-B192-6A69F00CF3BB}");

		// Token: 0x02001BEF RID: 7151
		internal static class ProjectedFieldNames
		{
			// Token: 0x0400BA32 RID: 47666
			internal const string EditorLoginName = "EditorLoginName";

			// Token: 0x0400BA33 RID: 47667
			internal const string EditorTitle = "EditorTitle";

			// Token: 0x0400BA34 RID: 47668
			internal const string EditorSipAddress = "EditorSipAddress";
		}
	}
}
