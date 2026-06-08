using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPListItemComplianceItem : ComplianceItem
{
	private SPListItem spListItem;

	private SPListComplianceItemContainer parentListContainer;

	private bool isDirty;

	private ComplianceItemProperties itemProperties;

	private ComplianceItemProperties initialItemProperties;

	private string workload;

	private IEnumerable<ClientClassificationContext> classificationContexts;

	private SPFieldUserValue authorFieldValue;

	private SPFieldUserValue editorFieldValue;

	public override string Id
	{
		get
		{
			if (InitializationFail)
			{
				return UniqueId;
			}
			SPList parentList = ListItem.ParentList;
			SPWeb parentWeb = parentList.ParentWeb;
			SPSite site = parentWeb.Site;
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}:{4}", site.ID, parentWeb.ID, parentList.ID, ((SPItem)ListItem).ID, ListItem.UniqueId);
		}
	}

	public SPListItem ListItem
	{
		get
		{
			return spListItem;
		}
		internal set
		{
			if (value == null)
			{
				throw new ArgumentNullException("ListItem");
			}
			spListItem = value;
		}
	}

	public SPListComplianceItemContainer Parent => parentListContainer;

	public override string Extension => Path.GetExtension(ListItem.Name);

	public override string DisplayName => ListItem.Title;

	public override string WorkloadIdentifier => workload;

	public override DateTime WhenCreatedUtc => GetCreatedDate(ListItem);

	public override DateTime WhenLastModifiedUtc => GetModifiedDate(ListItem);

	public override string Creator => GetUserName(Author_SPFieldUserValue);

	public override string LastModifier => GetUserName(Editor_SPFieldUserValue);

	public override IEnumerable<string> SharedBy
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ListItem.LastSharedByUser))
			{
				List<string> list = new List<string>();
				list.Add(ListItem.LastSharedByUser);
				return list;
			}
			return null;
		}
	}

	public override DateTime SharedTimeUtc => ListItem.LastSharedByTime;

	public override bool IsDirty
	{
		get
		{
			if (!isDirty)
			{
				if (itemProperties != null)
				{
					return itemProperties.IsDirty;
				}
				return false;
			}
			return true;
		}
	}

	public override DateTime ExpiryTime
	{
		get
		{
			throw new NotImplementedException();
		}
		protected set
		{
			throw new NotImplementedException();
		}
	}

	public override IList<Guid> ClassificationScanned
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override IDictionary<Guid, ClassificationResult> ClassificationDiscovered { get; set; }

	public override IDictionary<string, List<string>> Metadata { get; set; }

	public override AccessScope AccessScope { get; set; }

	public override ComplianceItemStatusFlag Status
	{
		get
		{
			throw new NotImplementedException();
		}
		protected set
		{
			throw new NotImplementedException();
		}
	}

	public override AuditState AuditState
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override ComplianceItemProperties ComplianceItemProperties
	{
		get
		{
			return itemProperties;
		}
		set
		{
			isDirty = true;
			itemProperties = value;
		}
	}

	public IEnumerable<ClientClassificationContext> ClassificationContexts
	{
		get
		{
			return classificationContexts ?? Enumerable.Empty<ClientClassificationContext>();
		}
		private set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			classificationContexts = value;
		}
	}

	internal SPUser Author
	{
		get
		{
			SPFieldUserValue author_SPFieldUserValue = Author_SPFieldUserValue;
			if (author_SPFieldUserValue != null && author_SPFieldUserValue.User != null)
			{
				return author_SPFieldUserValue.User;
			}
			return null;
		}
	}

	private SPFieldUserValue Author_SPFieldUserValue
	{
		get
		{
			if (authorFieldValue == null)
			{
				authorFieldValue = GetSPFieldUserValue(SPBuiltInFieldId.Author, ListItem);
			}
			return authorFieldValue;
		}
	}

	internal SPUser Editor
	{
		get
		{
			SPFieldUserValue editor_SPFieldUserValue = Editor_SPFieldUserValue;
			if (editor_SPFieldUserValue != null && editor_SPFieldUserValue.User != null)
			{
				return editor_SPFieldUserValue.User;
			}
			return null;
		}
	}

	private SPFieldUserValue Editor_SPFieldUserValue
	{
		get
		{
			if (editorFieldValue == null)
			{
				editorFieldValue = GetSPFieldUserValue(SPBuiltInFieldId.Editor, ListItem);
			}
			return editorFieldValue;
		}
	}

	internal string ContentClass { get; set; }

	internal string UniqueId { get; set; }

	internal bool InitializationFail { get; set; }

	public SPListItemComplianceItem(SPListItem spListItem, IDictionary<string, object> searchResult, ISet<string> metadataNames)
		: this(spListItem)
	{
		PopulateCompliancePropertiesBySearch(searchResult, metadataNames);
	}

	internal SPListItemComplianceItem(SPComplianceSearchResultItem searchResult, ISet<string> metadataNames)
	{
		if (searchResult == null)
		{
			throw new ArgumentNullException("searchResult");
		}
		if (!searchResult.IsSPListItem)
		{
			throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.SPListItemComplianceItem_Error_SearchResultInvalidListItem));
		}
		SPList listById = searchResult.Web.Lists.GetListById(searchResult.ListId.Value, false);
		if (listById != null)
		{
			ListItem = listById.GetItemByUniqueId(searchResult.ListItemUniqueId.Value);
			ClassificationContexts = searchResult.ClassificationContexts;
			PopulateCompliancePropertiesBySearch(searchResult.Properties, metadataNames);
			Initialize(new SPListComplianceItemContainer(listById), ListItem, workload);
			return;
		}
		throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.SPListItemComplianceItem_Error_SearchResultInvalidListItem, searchResult.ListId, searchResult.WebId, searchResult.SiteId));
	}

	public SPListItemComplianceItem(SPListComplianceItemContainer parentListContainer, SPListItem spListItem, string workload = "SharePoint")
	{
		Initialize(parentListContainer, spListItem, workload);
	}

	public SPListItemComplianceItem(SPListItem spListItem, string workload = "SharePoint")
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		Initialize(new SPListComplianceItemContainer(spListItem.ParentList), spListItem, workload);
	}

	internal static IDictionary<string, List<string>> GetMetadataFromSearchResult(IDictionary<string, object> searchResult, ISet<string> metadataNames)
	{
		IDictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		if (metadataNames == null || !metadataNames.Any())
		{
			return dictionary;
		}
		foreach (string propertyName in searchResult.Keys)
		{
			Func<string, bool> predicate = (string p) => p.Equals(propertyName, StringComparison.InvariantCultureIgnoreCase);
			if (!metadataNames.Any(predicate))
			{
				continue;
			}
			if (!string.Equals(propertyName, "ClassificationContext", StringComparison.OrdinalIgnoreCase) && searchResult[propertyName] != null)
			{
				string text = searchResult[propertyName].ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					string[] collection = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					dictionary.Add(propertyName, new List<string>(collection));
					continue;
				}
			}
			dictionary.Add(propertyName, new List<string> { string.Empty });
		}
		return dictionary;
	}

	internal static string GetWorkloadFromSearchResult(string searchResult)
	{
		if (!string.IsNullOrWhiteSpace(searchResult))
		{
			string[] array = searchResult.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string workload in array2)
			{
				ICollection<string> values = SPComplianceUtility.LogicalWorkloadSearchValueMapping.Values;
				Func<string, bool> predicate = (string p) => string.Equals(p, workload, StringComparison.InvariantCultureIgnoreCase);
				if (values.Any(predicate))
				{
					return workload;
				}
			}
		}
		return "SharePoint";
	}

	internal static AccessScope ConvertAccessScopeFromSearchResult(bool searchResult)
	{
		if (!searchResult)
		{
			return AccessScope.InternalUsersOnly;
		}
		return AccessScope.IncludeExternalUsers;
	}

	internal static IDictionary<Guid, ClassificationResult> ConvertClassificationResultFromSearchResult(string types, string counts, string confidences)
	{
		IDictionary<Guid, ClassificationResult> dictionary = new Dictionary<Guid, ClassificationResult>();
		if (!string.IsNullOrWhiteSpace(types))
		{
			Guid[] array = (from type in types.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select Guid.Parse(type)).ToArray();
			int[] array2 = (from count in counts.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select int.Parse(count)).ToArray();
			int[] array3 = (from confidence in confidences.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select int.Parse(confidence)).ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				dictionary.Add(array[num], new ClassificationResult(array[num], array2[num], array3[num]));
			}
		}
		return dictionary;
	}

	private void Initialize(SPListComplianceItemContainer parentListContainer, SPListItem spListItem, string workload)
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		if (parentListContainer == null)
		{
			throw new ArgumentNullException("parentListContainer");
		}
		if (string.IsNullOrWhiteSpace(workload))
		{
			throw new ArgumentNullException("workload");
		}
		ListItem = spListItem;
		this.parentListContainer = parentListContainer;
		this.workload = workload;
		if (!ListItem.ParentList.Fields.Contains(IPFieldIds.UnifiedCompliancePolicyProperties))
		{
			return;
		}
		string text = ListItem[IPFieldIds.UnifiedCompliancePolicyProperties] as string;
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				itemProperties = ComplianceItemProperties.Deserialize(text);
				initialItemProperties = ComplianceItemProperties.Deserialize(text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8257669u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedCompliancePolicyProperties is corrupt. Reset as null.", ex);
			}
			if (itemProperties != null && !ListItem.UniqueId.ToString().Equals(itemProperties.UniqueId, StringComparison.InvariantCultureIgnoreCase))
			{
				itemProperties = null;
				initialItemProperties = null;
			}
		}
	}

	public override string ToString()
	{
		return ListItem.Url;
	}

	public override void InternalSave()
	{
		try
		{
			if (ComplianceItemPropertiesComparer.Equals(itemProperties, initialItemProperties) && initialItemProperties != null && (DateTime.UtcNow - initialItemProperties.LastPolicyEvaluatedTimeUtc).TotalDays < 1.0)
			{
				ULS.SendTraceTag(19239245u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Compliance properties save operation is skipped due to no rule/action change. Initial policy evaluation time: [{0}], latest policy evaluation time: [{1}], Item ID: [{2}].", (initialItemProperties == null) ? "N/A" : initialItemProperties.LastPolicyEvaluatedTimeUtc.ToString("o", CultureInfo.InvariantCulture), (itemProperties == null) ? "N/A" : itemProperties.LastPolicyEvaluatedTimeUtc.ToString("o", CultureInfo.InvariantCulture), Id);
				return;
			}
			EnsurePrereqs();
			if (itemProperties != null)
			{
				ULS.SendTraceTag(6636993u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Updating UnifiedCompliancePolicyProperties");
				if (string.IsNullOrWhiteSpace(itemProperties.UniqueId))
				{
					itemProperties.UniqueId = ListItem.UniqueId.ToString();
				}
				ListItem[IPFieldIds.UnifiedCompliancePolicyProperties] = itemProperties.ToString();
				ListItem[IPFieldIds.UnifiedCompliancePolicyUIAction] = ((int)itemProperties.UserNotificationOption).ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				ListItem[IPFieldIds.UnifiedCompliancePolicyProperties] = string.Empty;
				ListItem[IPFieldIds.UnifiedCompliancePolicyUIAction] = 0.ToString(CultureInfo.InvariantCulture);
			}
			SaveListItem(retryOnConflict: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6636994u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Exception when updating UnifiedCompliancePolicyProperties for {0} Item {1}: {2}", ContentClass, Id, ex);
			throw new PolicyEvaluationPermanentException(ex.Message, ex, isPerObjectException: true);
		}
	}

	public override bool ShouldSkipPolicyEvaluation(PolicyScenario scenario)
	{
		if (scenario == PolicyScenario.Dlp)
		{
			if (Records.IsRecord(ListItem) || Hold.IsItemOnHold(ListItem))
			{
				ULS.SendTraceTag(18211291u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Item [{0}] should skip DLP policy evaluation as it is put on hold in legacy mode.", Id);
				return true;
			}
			if (PreservationUtility.IsPreservationList(ListItem.ParentList))
			{
				ULS.SendTraceTag(18425032u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Item [{0}] should skip DLP policy evaluation as it is in a preservation list.", Id);
				return true;
			}
		}
		return base.ShouldSkipPolicyEvaluation(scenario);
	}

	private static DateTime GetDateField(SPListItem item, string fieldInternalName)
	{
		DateTime result = DateTime.MaxValue;
		if (item != null && !DateTime.TryParse((string)((SPItem)item)[fieldInternalName], out result))
		{
			result = DateTime.MaxValue;
		}
		return result.ToUniversalTime();
	}

	internal static DateTime GetCreatedDate(SPListItem item)
	{
		return GetDateField(item, "Created_x0020_Date");
	}

	internal static DateTime GetModifiedDate(SPListItem item)
	{
		return GetDateField(item, "Last_x0020_Modified");
	}

	internal static SPFieldUserValue GetSPFieldUserValue(Guid fieldId, SPListItem item)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		string text = item[fieldId] as string;
		if (!string.IsNullOrWhiteSpace(text))
		{
			return new SPFieldUserValue(item.Web, text);
		}
		return null;
	}

	private static string GetUserName(SPFieldUserValue userFieldValue)
	{
		if (userFieldValue != null)
		{
			if (userFieldValue.User != null)
			{
				if (!string.IsNullOrWhiteSpace(userFieldValue.User.Email))
				{
					return userFieldValue.User.Email;
				}
				return ((SPPrincipal)userFieldValue.User).Name;
			}
			if (!string.IsNullOrWhiteSpace(((SPFieldLookupValue)userFieldValue).LookupValue))
			{
				return ((SPFieldLookupValue)userFieldValue).LookupValue;
			}
		}
		return "Unknown";
	}

	private void EnsurePrereqs()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
		try
		{
			bool flag = SPComplianceUtility.EnsureComplianceFields(ListItem.ParentList);
			if (flag)
			{
				ListItem = CommonUtilities.GetListItemFromWeb(ListItem.Web, ListItem.Url);
				parentListContainer = new SPListComplianceItemContainer(ListItem.ParentList);
			}
			bool flag2 = SPComplianceUtility.EnsureComplianceEventReceivers(ListItem.ParentList);
			if (flag || !flag2)
			{
				return;
			}
			SPField obj = ListItem.ParentList.Fields[IPFieldIds.UnifiedCompliancePolicyProperties];
			SPFieldMultiLineText val2 = (SPFieldMultiLineText)(object)((obj is SPFieldMultiLineText) ? obj : null);
			if (val2 != null && !val2.UnlimitedLengthInDocumentLibrary)
			{
				bool allowUnsafeUpdates = ListItem.Web.AllowUnsafeUpdates;
				try
				{
					val2.UnlimitedLengthInDocumentLibrary = true;
					((SPField)val2).Sealed = false;
					ListItem.Web.AllowUnsafeUpdates = true;
					((SPField)val2).Update();
					ULS.SendTraceTag(7619858u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "EnsureComplianceFields: Upgrading field [{0}] on list [{1}]", ((SPField)val2).Id, ListItem.ParentList.Title);
					return;
				}
				finally
				{
					ListItem.Web.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void PopulateCompliancePropertiesBySearch(IDictionary<string, object> searchResult, ISet<string> metadataNames)
	{
		if (!searchResult.TryGetValue("SiteGroup", out var value))
		{
			workload = "SharePoint";
		}
		else
		{
			workload = GetWorkloadFromSearchResult((string)value);
		}
		if (searchResult.TryGetValue("ViewableByExternalUsers", out var value2))
		{
			AccessScope = ConvertAccessScopeFromSearchResult((bool)value2);
		}
		if (searchResult.TryGetValue("ClassificationType", out var value3) && searchResult.TryGetValue("SensitiveMatchCount", out var value4) && searchResult.TryGetValue("SensitiveMatchConfidence", out var value5))
		{
			ClassificationDiscovered = ConvertClassificationResultFromSearchResult((string)value3, (string)value4, (string)value5);
		}
		else
		{
			ClassificationDiscovered = new Dictionary<Guid, ClassificationResult>();
		}
		Labels = new HashSet<string>();
		if (ListItem.ComplianceInfo != null && !string.IsNullOrWhiteSpace(ListItem.ComplianceInfo.ComplianceTag))
		{
			Labels.Add(ListItem.ComplianceInfo.ComplianceTag);
		}
		DateTime? dateTime = null;
		if (searchResult.TryGetValue("ClassificationLastScan", out var value6))
		{
			dateTime = value6 as DateTime?;
		}
		ClassificationLastScannedUtc = (dateTime.HasValue ? dateTime.Value : DateTime.MinValue);
		DateTime? dateTime2 = null;
		if (searchResult.TryGetValue("LastModifiedTime", out var value7))
		{
			dateTime2 = value7 as DateTime?;
		}
		LastModifiedUtcWhenClassificationLastScanned = (dateTime2.HasValue ? dateTime2.Value : DateTime.MinValue);
		Metadata = GetMetadataFromSearchResult(searchResult, metadataNames);
		if (searchResult.TryGetValue("ContentClass", out var value8))
		{
			ContentClass = value8 as string;
		}
		if (searchResult.TryGetValue("UniqueId", out var value9))
		{
			UniqueId = value9 as string;
		}
	}

	private void SaveListItem(bool retryOnConflict)
	{
		//IL_0024: Expected O, but got Unknown
		try
		{
			using (SPCompliancePropertiesUpdateSuppressionReceiver.GetDisabledCompliancePropertiesSuppressionScope())
			{
				ListItem.SystemUpdate(false);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			switch (ex2.ErrorCode)
			{
			case -2130575339:
			case -2130575305:
			case -2130246326:
				if (retryOnConflict)
				{
					ULS.SendTraceTag(18650121u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Update conflict occurred to item {0}. Refresh and retry.", Id);
					spListItem = spListItem.ParentList.GetItemByUniqueId(spListItem.UniqueId);
					SaveListItem(retryOnConflict: false);
					break;
				}
				throw new PolicyEvaluationPermanentException(((Exception)(object)ex2).Message, (Exception)(object)ex2, isPerObjectException: true);
			case -2130575338:
				ULS.SendTraceTag(18650122u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Item {0} has been deleted. No need to save.", Id);
				break;
			default:
				throw new PolicyEvaluationPermanentException(((Exception)(object)ex2).Message, (Exception)(object)ex2, isPerObjectException: true);
			}
		}
	}
}
