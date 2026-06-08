using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class SPSiteTrackedItemUpdateHelper
{
	internal static class ProjectedFieldNames
	{
		internal const string EditorLoginName = "EditorLoginName";

		internal const string EditorTitle = "EditorTitle";

		internal const string EditorSipAddress = "EditorSipAddress";
	}

	private const uint MaxBatchSize = 60u;

	private readonly SPSite parentSite;

	private readonly uint batchSize;

	private HashSet<string> referenceCompositeKeyFieldSet;

	private string viewFieldsXml;

	internal static readonly TimeSpan InaccessibleReferenceTTL = TimeSpan.FromDays(90.0);

	private static readonly string[] ViewFieldNamesOld = new string[6] { "UniqueId", "EncodedAbsUrl", "Editor", "EditorLoginName", "EditorTitle", "EditorSipAddress" };

	private static readonly string[] ViewFieldNames = new string[7] { "UniqueId", "EncodedAbsUrl", "Editor", "EditorLoginName", "EditorTitle", "EditorSipAddress", "ParentUniqueId" };

	internal static readonly string[] FieldsToCheckUpdate = GetFieldsToCheckUpdate();

	private static Guid RetrieveParentUniqueIdKillswitch = new Guid("{99493CEC-4C9D-45C2-B192-6A69F00CF3BB}");

	private HashSet<string> ReferenceCompositeKeyFieldSet
	{
		get
		{
			if (referenceCompositeKeyFieldSet == null)
			{
				referenceCompositeKeyFieldSet = new HashSet<string>();
				string[] compositeKeyFields = SPIRReference.CompositeKeyFields;
				foreach (string item in compositeKeyFields)
				{
					referenceCompositeKeyFieldSet.Add(item);
				}
			}
			return referenceCompositeKeyFieldSet;
		}
	}

	private string ViewFieldsXml
	{
		get
		{
			if (viewFieldsXml == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (!SPKillSwitch.IsActivated(RetrieveParentUniqueIdKillswitch, "3/28/2018", "Explicitly retrieve field ParentUniqueId"))
				{
					string[] viewFieldNames = ViewFieldNames;
					foreach (string arg in viewFieldNames)
					{
						stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", arg);
					}
				}
				else
				{
					string[] viewFieldNamesOld = ViewFieldNamesOld;
					foreach (string arg2 in viewFieldNamesOld)
					{
						stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", arg2);
					}
				}
				viewFieldsXml = stringBuilder.ToString();
			}
			return viewFieldsXml;
		}
	}

	internal SPSiteTrackedItemUpdateHelper(SPSite parentSite)
		: this(parentSite, 60u)
	{
	}

	internal SPSiteTrackedItemUpdateHelper(SPSite parentSite, uint batchSize)
	{
		if (parentSite == null)
		{
			throw new ArgumentNullException("parentSite");
		}
		if (batchSize > 60 || batchSize == 0)
		{
			throw new ArgumentOutOfRangeException("batchSize", string.Format(CultureInfo.InvariantCulture, "BatchSize must be between 1 and {0}", new object[1] { 60u }));
		}
		this.parentSite = parentSite;
		this.batchSize = batchSize;
	}

	internal static bool ShouldDeleteReference(IRReference reference, DateTime syncDateTime)
	{
		if (reference.Inaccessible)
		{
			return reference.InaccessibleDateTime < syncDateTime - InaccessibleReferenceTTL;
		}
		return false;
	}

	private static string[] GetFieldsToCheckUpdate()
	{
		IRReference reference = new IRReference();
		return new string[25]
		{
			ItemReferenceUtil.GetMemberName(() => reference.InaccessibleDateTime),
			ItemReferenceUtil.GetMemberName(() => reference.Inaccessible),
			ItemReferenceUtil.GetMemberName(() => reference.Title),
			ItemReferenceUtil.GetMemberName(() => reference.ChildCount),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemFileSystemObjectType),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemFileType),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemPath),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemProgId),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemSize),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemParentUniqueId),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemWebTemplate),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemWebTemplateId),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifiedDateTime),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierDisplayName),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierID),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierSipAddress),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemLinkingUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemListUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemParentListViewUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRedirectedEmbedUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRedirectedPreviewUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRedirectedUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRelativeUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemSiteUrl),
			ItemReferenceUtil.GetMemberName(() => reference.RemoteItemWebUrl)
		};
	}

	internal static List<IRReference> GetUpdatesForUserByLogin(SPSite contextSite, string userLogin, IList<IRReference> references, DateTime syncDateTime, out string siteRedirectUrl)
	{
		return GetUpdatesForUser(contextSite, references, syncDateTime, out siteRedirectUrl, delegate(SPSite site)
		{
			SPUser byLoginNoThrow = contextSite.RootWeb.AllUsers.GetByLoginNoThrow(userLogin);
			if (byLoginNoThrow == null)
			{
				ULS.SendTraceTag(36545884u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user with login '{0}' on site '{1}'.", userLogin, site.Url);
			}
			return byLoginNoThrow;
		});
	}

	internal static List<IRReference> GetUpdatesForUserByEmail(SPSite contextSite, string email, IList<IRReference> references, DateTime syncDateTime, out string siteRedirectUrl)
	{
		return GetUpdatesForUser(contextSite, references, syncDateTime, out siteRedirectUrl, delegate(SPSite site)
		{
			SPUser byEmailCore = site.RootWeb.AllUsers.GetByEmailCore(email, bNoThrow: true);
			if (byEmailCore == null)
			{
				ULS.SendTraceTag(36545885u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find user with email '{0}' on site '{1}'.", email, site.Url);
			}
			return byEmailCore;
		});
	}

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
		foreach (IRReference reference in references)
		{
			if (remoteItemSiteId != reference.RemoteItemSiteId)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Not all tracked items are in the same site: {0}, {1}", new object[2] { remoteItemSiteId, reference.RemoteItemSiteId }));
			}
			if (reference.OwnerTenantId != contextSite.SafeSubScriptionId)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Tracked item is not in curent tenant. Tracked Item tenant Id: {0}, Current Tenant Id: {1} ", new object[2] { reference.OwnerTenantId, contextSite.SafeSubScriptionId }));
			}
		}
		SPSite site = null;
		try
		{
			if (LookupSite(remoteItemSiteId, out site, out siteRedirectUrl))
			{
				SPUser sPUser = getUserFunc(site);
				if (sPUser == null)
				{
					ULS.SendTraceTag(36545886u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot found user on target site '{0}'. Mark all items inaccessible.", site.Url);
					return CreateUpdatesForInaccessibleItems(references, syncDateTime);
				}
				using SPSite sPSite = new SPSite(remoteItemSiteId, sPUser.UserToken);
				SPSiteTrackedItemUpdateHelper sPSiteTrackedItemUpdateHelper = new SPSiteTrackedItemUpdateHelper(sPSite);
				return sPSiteTrackedItemUpdateHelper.GetUpdates(references, syncDateTime);
			}
			ULS.SendTraceTag(36545887u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The site has been moved to new location '{0}'", siteRedirectUrl);
			return new List<IRReference>();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36545888u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed to check tracked item updates on site '{0}'. Error: {1}", remoteItemSiteId, ex);
			throw;
		}
		finally
		{
			site?.Dispose();
		}
	}

	private static bool LookupSite(Guid siteId, out SPSite site, out string redirectUrl)
	{
		site = new SPSite(siteId);
		redirectUrl = null;
		return true;
	}

	internal static List<IRReference> CreateUpdatesForInaccessibleItems(IEnumerable<IRReference> references, DateTime syncDateTime)
	{
		List<IRReference> list = new List<IRReference>();
		foreach (IRReference reference in references)
		{
			IRReference iRReference = CreateUpdateForInaccessibleItem(reference, syncDateTime);
			if (!reference.Inaccessible || ShouldDeleteReference(iRReference, syncDateTime))
			{
				list.Add(iRReference);
			}
		}
		return list;
	}

	internal List<IRReference> GetUpdates(IList<IRReference> references, DateTime syncDateTime)
	{
		ULS.SendTraceTag(34627846u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Reading metadata from {0} tracked items.", references.Count);
		using (new SPMonitoredScope("SPSiteTrackedItemUpdateHelper.GetUpdates"))
		{
			Dictionary<Guid, IRReference> dictionary = new Dictionary<Guid, IRReference>();
			Dictionary<Guid, Dictionary<Guid, List<int>>> webItemDictionary = GetWebItemDictionary(references, dictionary);
			List<IRReference> references2 = GetReferences(webItemDictionary, syncDateTime);
			List<IRReference> list = new List<IRReference>();
			foreach (IRReference item in references2)
			{
				IRReference existingReference = dictionary[item.RemoteItemItemUniqueId];
				IRReference update = GetUpdate(existingReference, item);
				if (update != null)
				{
					list.Add(update);
				}
				dictionary.Remove(item.RemoteItemItemUniqueId);
			}
			if (dictionary.Count > 0)
			{
				list.AddRange(CreateUpdatesForInaccessibleItems(dictionary.Values, syncDateTime));
			}
			return list;
		}
	}

	internal List<IRReference> GetReferences(Dictionary<Guid, Dictionary<Guid, List<int>>> webListDict, DateTime syncDateTime)
	{
		using (new SPMonitoredScope("SPSiteTrackedItemUpdateHelper.GetReferences"))
		{
			List<IRReference> list = new List<IRReference>();
			foreach (Guid key in webListDict.Keys)
			{
				using SPWeb sPWeb = OpenWeb(key);
				if (sPWeb != null)
				{
					Dictionary<Guid, List<int>> dictionary = webListDict[key];
					foreach (Guid key2 in dictionary.Keys)
					{
						SPList list2 = GetList(sPWeb, key2);
						if (list2 != null)
						{
							List<int> ids = dictionary[key2];
							list.AddRange(GetReferences(list2, ids, syncDateTime));
						}
						else
						{
							ULS.SendTraceTag(25473683u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The user does not have access to the list '{0}'.", key2);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(25473684u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The user does not have access to web '{0}'.", key);
				}
			}
			return list;
		}
	}

	protected SPWeb OpenWeb(Guid webId)
	{
		try
		{
			return parentSite.OpenWeb(webId);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(25473685u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot open web '{0}'. Error: {1}", webId, ex);
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(25473686u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot access web '{0}'. Error: {1}", webId, ex2);
		}
		return null;
	}

	protected SPList GetList(SPWeb web, Guid listId)
	{
		try
		{
			return web.Lists.GetListById(listId, bThrowException: false);
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(25473687u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot access list '{0}'. Error: {1}", listId, ex);
			return null;
		}
	}

	protected virtual void PopulateReferenceList(SPList list, List<int> ids, List<IRReference> references, DateTime syncDateTime)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.Sharing_SharedWithMe_GetReferenceUpdatesInList), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.Sharing), NullableEnum.op_Implicit((Enum)SPFeatureId.Sharing_SharedWithMe), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), true, (string)null, default(Guid), default(Guid));
		try
		{
			SPQuery query = BuildQuery(ids);
			SPListItemCollection items = list.GetItems(query);
			foreach (SPListItem item in items)
			{
				SharedWithContext sharedWithContext = new SharedWithContext();
				sharedWithContext.SourceItem = item;
				SharedWithContext context = sharedWithContext;
				IRReference iRReferenceForCheckingUpdate = IRReferenceProvider.GetIRReferenceForCheckingUpdate(context, syncDateTime);
				references.Add(iRReferenceForCheckingUpdate);
			}
			((QosEventBase)val).SetResult((QosErrorType)0, "Successfully read reference updates in a list.", 0, (string)null);
		}
		catch (Exception)
		{
			((QosEventBase)val).SetResult((QosErrorType)2, "Failed to read reference update in a list.", 0, (string)null);
		}
		finally
		{
			SPLogger.LogEvent(val, SPLogLevel.Information, "PopulateReferenceList", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPSiteTrackedItemUpdateHelper.cs", 521);
		}
	}

	private Dictionary<Guid, Dictionary<Guid, List<int>>> GetWebItemDictionary(IEnumerable<IRReference> references, Dictionary<Guid, IRReference> existingReferenceDictionary)
	{
		Dictionary<Guid, Dictionary<Guid, List<int>>> dictionary = new Dictionary<Guid, Dictionary<Guid, List<int>>>();
		foreach (IRReference reference in references)
		{
			if (parentSite.ID != reference.RemoteItemSiteId)
			{
				throw new ArgumentException("The remote site of a reference does not match the parent site.", "references");
			}
			existingReferenceDictionary.Add(reference.RemoteItemItemUniqueId, reference);
			if (!dictionary.TryGetValue(reference.RemoteItemWebId, out var value))
			{
				value = new Dictionary<Guid, List<int>>();
				dictionary.Add(reference.RemoteItemWebId, value);
			}
			if (!value.TryGetValue(reference.RemoteItemListId, out var value2))
			{
				value2 = new List<int>();
				value.Add(reference.RemoteItemListId, value2);
			}
			value2.Add(reference.RemoteItemItemId);
		}
		return dictionary;
	}

	private List<IRReference> GetReferences(SPList list, ICollection<int> ids, DateTime syncDateTime)
	{
		List<IRReference> list2 = new List<IRReference>();
		List<int> list3 = new List<int>();
		foreach (int id in ids)
		{
			list3.Add(id);
			if (list3.Count > batchSize)
			{
				PopulateReferenceList(list, list3, list2, syncDateTime);
				list3 = new List<int>();
			}
		}
		if (list3.Count > 0)
		{
			PopulateReferenceList(list, list3, list2, syncDateTime);
		}
		return list2;
	}

	private SPQuery BuildQuery(ICollection<int> ids)
	{
		SPQuery sPQuery = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder("<Where><In><FieldRef Name=\"ID\" /><Values>");
		foreach (int id in ids)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Value Type=\"Number\">{0}</Value>", new object[1] { id });
		}
		stringBuilder.Append("</Values></In></Where>");
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		sPQuery.RowLimit = batchSize;
		sPQuery.DatesInUtc = true;
		sPQuery.Joins = "\r\n<Join Type=\"LEFT\" ListAlias=\"User Information List\">\r\n    <Eq>\r\n        <FieldRef Name=\"Editor\" RefType=\"Id\"/>\r\n        <FieldRef List=\"User Information List\" Name=\"ID\"/>\r\n    </Eq>\r\n</Join>\r\n";
		sPQuery.ProjectedFields = GetProjectedFieldDefinition("EditorLoginName", "Name") + GetProjectedFieldDefinition("EditorTitle", "Title") + GetProjectedFieldDefinition("EditorSipAddress", "SipAddress");
		sPQuery.ViewFields = ViewFieldsXml;
		return sPQuery;
	}

	private static string GetProjectedFieldDefinition(string projectedFieldName, string sourceFieldName)
	{
		return string.Format(CultureInfo.InvariantCulture, "<Field Name='{0}' Type='Lookup' List='User Information List' ShowField='{1}'/>", new object[2] { projectedFieldName, sourceFieldName });
	}

	private static IRReference CreateUpdateForInaccessibleItem(IRReference existingReference, DateTime syncDateTime)
	{
		return IRReferenceProvider.GetIRReferenceForInaccessibleItem(existingReference.ReferenceId, existingReference.OwnerTenantId, existingReference.RemoteItemSiteId, existingReference.RemoteItemWebId, existingReference.RemoteItemListId, existingReference.RemoteItemItemId, existingReference.Inaccessible ? existingReference.InaccessibleDateTime : syncDateTime, syncDateTime);
	}

	private IRReference GetUpdate(IRReference existingReference, IRReference newReference)
	{
		IRReference iRReference = new IRReference();
		iRReference.ReferenceId = existingReference.ReferenceId;
		IRReference iRReference2 = iRReference;
		Dictionary<string, object> asDictionary = newReference.GetAsDictionary(onlyChangedFields: true);
		Dictionary<string, object> asDictionary2 = existingReference.GetAsDictionary(onlyChangedFields: false);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		bool flag = false;
		foreach (string key in asDictionary.Keys)
		{
			object obj = asDictionary[key];
			asDictionary2.TryGetValue(key, out var value);
			if (!ReferenceCompositeKeyFieldSet.Contains(key) && key != ItemReferenceUtil.GetMemberName(() => new IRReference().LastSyncDateTime))
			{
				if ((obj == null && value == null) || (obj != null && ((obj is string && string.IsNullOrEmpty(obj as string) && value == null) || obj.Equals(value))))
				{
					continue;
				}
				flag = true;
			}
			dictionary.Add(key, obj);
		}
		if (flag)
		{
			iRReference2.InitFromDictionary(dictionary);
			return iRReference2;
		}
		return null;
	}
}
