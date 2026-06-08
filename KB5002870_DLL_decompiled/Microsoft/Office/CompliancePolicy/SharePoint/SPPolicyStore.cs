using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.Server;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyStore : PolicyConfigProvider
{
	private SPSite policyStoreSite;

	private SPWeb policyStoreWeb;

	private bool shouldDisposeSite;

	private PolicyStoreContext policyStoreContext;

	private SPList policyDefinitionsList;

	private SPList policyBindingsList;

	private SPList policyAssociationsList;

	private SPList policyRulesList;

	private SPList policyEventList;

	private bool useCache;

	internal SPWeb PolicyStoreWeb => policyStoreWeb;

	internal SPList PolicyDefinitionsList
	{
		get
		{
			if (policyDefinitionsList == null || !UseCache)
			{
				policyDefinitionsList = EcmCommonUrls.GetList(policyStoreWeb, EcmCommonUrls.Id.PolicyDefinitionList);
			}
			return policyDefinitionsList;
		}
	}

	internal SPList PolicyBindingsList
	{
		get
		{
			if (policyBindingsList == null || !UseCache)
			{
				policyBindingsList = EcmCommonUrls.GetList(policyStoreWeb, EcmCommonUrls.Id.PolicyBindingList);
			}
			return policyBindingsList;
		}
	}

	internal SPList PolicyAssociationsList
	{
		get
		{
			if (policyAssociationsList == null || !UseCache)
			{
				policyAssociationsList = EcmCommonUrls.GetList(policyStoreWeb, EcmCommonUrls.Id.PolicyAssociationList);
			}
			return policyAssociationsList;
		}
	}

	internal SPList PolicyRulesList
	{
		get
		{
			if (policyRulesList == null || !UseCache)
			{
				policyRulesList = EcmCommonUrls.GetList(policyStoreWeb, EcmCommonUrls.Id.PolicyRuleList);
			}
			return policyRulesList;
		}
	}

	internal bool UseCache
	{
		get
		{
			return useCache;
		}
		set
		{
			useCache = value;
		}
	}

	internal SPList PolicyEventList
	{
		get
		{
			if (policyEventList == null || !UseCache)
			{
				policyEventList = EcmCommonUrls.GetList(policyStoreWeb, EcmCommonUrls.Id.PolicyEventList);
			}
			return policyEventList;
		}
	}

	public Uri ComplianceUrl
	{
		get
		{
			string text = policyStoreWeb.AllProperties[SPComplianceConstants.TenantPolicyConfigProperty] as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			TenantPolicyConfig tenantPolicyConfig = new TenantPolicyConfig(text);
			if (!string.IsNullOrWhiteSpace(tenantPolicyConfig.ComplianceUrl))
			{
				return new Uri(tenantPolicyConfig.ComplianceUrl, UriKind.Absolute);
			}
			return null;
		}
	}

	internal bool ShouldSaveClassificationContext
	{
		get
		{
			IEnumerable<SPPolicyDefinition> enumerable = GetPolicyDefinitions(PolicyScenario.Dlp) ?? Enumerable.Empty<SPPolicyDefinition>();
			foreach (SPPolicyDefinition item in enumerable)
			{
				if (IsPolicySharePointRelated(item))
				{
					Guid result = Guid.Empty;
					if (item.Mode != Mode.PendingDeletion && (!SPGlobal.IsSPO || Guid.TryParse(item.CreatedBy, out result)))
					{
						ULS.SendTraceTag(19718726u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ShouldSaveClassificationContext: [TRUE] Policy {0} in mode {1} was created by {2}. Should save classification context for this tenant.", item.Identity, item.Mode, result);
						return true;
					}
				}
			}
			ULS.SendTraceTag(19718727u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ShouldSaveClassificationContext: [FALSE] No eligible DLP policy found. Should NOT save classification context for this tenant.");
			return false;
		}
	}

	public SPPolicyStore(SPWeb web)
		: this(web, new SPExecutionLog())
	{
	}

	internal SPPolicyStore(string policyStoreUrl)
		: this(policyStoreUrl, new SPExecutionLog(), PolicyStoreContext.None)
	{
	}

	internal SPPolicyStore(SPWeb web, ExecutionLog logProvider)
		: base(logProvider)
	{
		if (web == null)
		{
			throw new SPPermanentPolicyException("web cannot be null");
		}
		CheckSiteLevelPolicyFeatureEnabled(web.Site);
		policyStoreWeb = web;
		policyStoreSite = web.Site;
	}

	internal SPPolicyStore(string policyStoreUrl, ExecutionLog logProvider, PolicyStoreContext policyStoreContext)
		: base(logProvider)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (string.IsNullOrEmpty(policyStoreUrl))
		{
			throw new SPPermanentPolicyException("policyStoreUrl cannot be null");
		}
		policyStoreSite = new SPSite(policyStoreUrl);
		shouldDisposeSite = true;
		CheckSiteLevelPolicyFeatureEnabled(policyStoreSite);
		policyStoreWeb = policyStoreSite.RootWeb;
		this.policyStoreContext = policyStoreContext;
	}

	protected override void Dispose(bool disposing)
	{
		if (shouldDisposeSite)
		{
			policyStoreSite.Dispose();
		}
		base.Dispose(disposing);
	}

	private static void CheckSiteLevelPolicyFeatureEnabled(SPSite site)
	{
		if (!SPComplianceUtility.IsSiteLevelPolicyFeatureEnabled(site))
		{
			throw new SPPermanentPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_FeatureNotActivated));
		}
	}

	private static Guid? GetNullableGuidByLookupId(SPListItem currentItem, Guid newlookupfieldGuid, Guid LegacyLookupfieldGuid, SPList list, string fieldName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		string text = null;
		object obj = currentItem[LegacyLookupfieldGuid];
		if (!(obj is string text2))
		{
			return null;
		}
		SPFieldLookupValue val = new SPFieldLookupValue(text2);
		if (string.IsNullOrEmpty(val.LookupValue))
		{
			return null;
		}
		int lookupId = val.LookupId;
		if (newlookupfieldGuid != Guid.Empty)
		{
			try
			{
				object obj2 = currentItem[newlookupfieldGuid];
				string text3 = obj2 as string;
				if (!string.IsNullOrEmpty(text3))
				{
					val = new SPFieldLookupValue(text3);
					text = val.LookupValue;
					if (!string.IsNullOrEmpty(text))
					{
						return Guid.Parse(text);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18958114u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SiteLevelPolicy: Fail to get the Lookup value for  {0}: {1}", newlookupfieldGuid.ToString(), ex.ToString());
			}
		}
		SPListItem itemByIdSelectedFields = list.GetItemByIdSelectedFields(lookupId, new string[1] { fieldName });
		if (!(((SPItem)itemByIdSelectedFields)[fieldName] is string input))
		{
			return null;
		}
		return Guid.Parse(input);
	}

	private static Guid GetGuidByLookupId(SPListItem currentItem, Guid newlookupfieldGuid, Guid LegacyLookupfieldGuid, SPList list, string fieldName)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		string text = null;
		object obj = currentItem[LegacyLookupfieldGuid];
		if (!(obj is string text2))
		{
			throw new SPPerObjectPolicyException("lookupIdObject is not a lookup string");
		}
		if (newlookupfieldGuid != Guid.Empty)
		{
			try
			{
				object obj2 = currentItem[newlookupfieldGuid];
				if (obj2 is string text3)
				{
					SPFieldLookupValue val = new SPFieldLookupValue(text3);
					text = val.LookupValue;
					if (!string.IsNullOrEmpty(text))
					{
						return Guid.Parse(text);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18958115u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SiteLevelPolicy: Fail to get the Lookup value for  {0}: {1}", newlookupfieldGuid.ToString(), ex.ToString());
			}
		}
		return GetGuidByLookupId(new SPFieldLookupValue(text2), list, fieldName);
	}

	private static Guid GetGuidByLookupId(SPFieldLookupValue lookupValue, SPList list, string fieldName)
	{
		if (lookupValue == null)
		{
			throw new SPPerObjectPolicyException("lookupValue");
		}
		if (string.IsNullOrEmpty(lookupValue.LookupValue))
		{
			throw new SPPerObjectPolicyException("lookup object does not exists");
		}
		SPListItem itemByIdSelectedFields = list.GetItemByIdSelectedFields(lookupValue.LookupId, new string[1] { fieldName });
		string input = ((SPItem)itemByIdSelectedFields)[fieldName] as string;
		return Guid.Parse(input);
	}

	private static SPFieldLookupValue GetLookupIdByGuid(Guid? nullable, SPList list, Guid guidFieldId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		if (nullable.GetValueOrDefault() == Guid.Empty)
		{
			return null;
		}
		SPListItem listItem = GetListItem(list, guidFieldId, nullable.Value.ToString());
		if (listItem != null)
		{
			return new SPFieldLookupValue(((SPItem)listItem).ID, "");
		}
		return null;
	}

	private static SPListItem GetListItem(SPList list, Guid fieldId, string value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <Eq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value Type='Text'>{1}</Value>\r\n </Eq>\r\n</Where>", new object[2]
		{
			fieldId.ToString(),
			value
		});
		val.RowLimit = 1u;
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count == 1)
		{
			return items[0];
		}
		return null;
	}

	private static SPListItemCollection GetListItems(SPList list, Guid fieldId, string value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <Eq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value Type='Text'>{1}</Value>\r\n </Eq>\r\n</Where>", new object[2]
		{
			fieldId.ToString(),
			value
		});
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			return items;
		}
		return null;
	}

	private static SPListItemCollection GetListItems(SPList list, Guid fieldId, string value1, string value2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <Or>\r\n <Eq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value Type='Text'>{1}</Value>\r\n </Eq>\r\n <Eq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value Type='Text'>{2}</Value>\r\n </Eq>\r\n </Or>\r\n</Where>", new object[3]
		{
			fieldId.ToString(),
			value1,
			value2
		});
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			return items;
		}
		return null;
	}

	private static SPListItemCollection GetListItems(SPList list, Guid fieldId1, string value1, Guid fieldId2, string value2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <And>\r\n   <Eq>\r\n     <FieldRef ID='{0}'/>\r\n     <Value Type='Text'>{1}</Value>\r\n   </Eq>\r\n   <Eq>\r\n     <FieldRef ID='{2}'/>\r\n     <Value Type='Text'>{3}</Value>\r\n   </Eq>\r\n </And>\r\n</Where>", fieldId1.ToString(), value1, fieldId2.ToString(), value2);
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			return items;
		}
		return null;
	}

	private static SPListItemCollection GetListItems(SPList list, Guid fieldId1, string value1, Guid fieldId2, string value2, Guid fieldId3, string value3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <And>\r\n   <Eq>\r\n     <FieldRef ID='{0}'/>\r\n     <Value Type='Text'>{1}</Value>\r\n   </Eq>\r\n   <Eq>\r\n     <FieldRef ID='{2}'/>\r\n     <Value Type='Text'>{3}</Value>\r\n   </Eq>\r\n   <Eq>\r\n     <FieldRef ID='{4}'/>\r\n     <Value Type='Text'>{5}</Value>\r\n   </Eq>\r\n </And>\r\n</Where>", fieldId1.ToString(), value1, fieldId2.ToString(), value2, fieldId3.ToString(), value3);
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			return items;
		}
		return null;
	}

	private static SPListItemCollection GetLookupListItems(SPList list, Guid lookupFieldId, int idValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <Eq>\r\n  <FieldRef ID='{0}' LookupId='TRUE' />\r\n  <Value Type='Lookup'>{1}</Value>\r\n </Eq>\r\n</Where>", new object[2]
		{
			lookupFieldId.ToString(),
			idValue
		});
		SPListItemCollection items = list.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			return items;
		}
		return null;
	}

	private static void DoBulkOperation(SPList list, string queryString, string additionViewFields, Func<BatchXmlWriter, SPListItem, bool> xmlWriterHanlder)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = queryString;
		val.ViewFields = ContentIterator.ItemCoreViewFields + additionViewFields;
		val.ViewFieldsOnly = true;
		val.RowLimit = 200u;
		ContentIterator ci = new ContentIterator();
		BatchXmlWriter batchWriter = null;
		try
		{
			int itemCount = 0;
			ci.ProcessListItems(list, val, delegate(SPListItemCollection items)
			{
				ci.ProcessItems(items, delegate(SPListItem item)
				{
					if (batchWriter == null)
					{
						batchWriter = new BatchXmlWriter();
						batchWriter.StartBatch();
					}
					if (xmlWriterHanlder(batchWriter, item))
					{
						itemCount++;
					}
					if (itemCount == 100)
					{
						batchWriter.EndBatch();
						list.ParentWeb.ProcessBatchData(batchWriter.ToString());
						batchWriter.Dispose();
						batchWriter = null;
						itemCount = 0;
					}
				}, delegate(SPListItem item, Exception e)
				{
					ULS.SendTraceTag(4297104u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SiteLevelPolicy: Bulk operation failed with Exception {0}: {1}", e.Message, e.StackTrace);
					return false;
				});
			}, delegate(SPListItemCollection items, Exception e)
			{
				ULS.SendTraceTag(4297105u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SiteLevelPolicy: Bulk operation failed with Exception {0}: {1}", e.Message, e.StackTrace);
				return false;
			});
			if (batchWriter != null)
			{
				batchWriter.EndBatch();
				list.ParentWeb.ProcessBatchData(batchWriter.ToString());
				batchWriter.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4297106u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SiteLevelPolicy: Bulk operation failed with Exception {0}: {1}", ex.Message, ex.StackTrace);
		}
	}

	private static Dictionary<string, int> GetParentContainerIds(ComplianceItemContainer container)
	{
		List<ComplianceItemContainer> ancestors = container.Ancestors;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add(container.Id, 0);
		int num = 1;
		if (ancestors != null)
		{
			foreach (ComplianceItemContainer item in ancestors)
			{
				dictionary.Add(item.Id, num++);
			}
		}
		return dictionary;
	}

	private static void DoAudit(SPListItem item, string objType, string operation, Guid objId, string scope)
	{
		string format = "<Root>\r\n                <ObjectType>{0}</ObjectType>\r\n                <Operation>{1}</Operation>\r\n                <Id>{2}</Id>\r\n                <Scope>{3}</Scope>\r\n                </Root>";
		string text = string.Format(CultureInfo.InvariantCulture, format, SPComplianceUtility.XmlEncode(objType), SPComplianceUtility.XmlEncode(operation), objId.ToString(), SPComplianceUtility.XmlEncode(scope));
		item.Audit.WriteAuditEvent(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditEventPolicyObjectOperation), objType, text);
	}

	private static void ValidateCallerAndThrow()
	{
		string text = ValidateCaller();
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(5890145u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			throw new UnauthorizedAccessException(text);
		}
	}

	private static string ValidateCaller()
	{
		if (SPFarm.LocalOrThrow.CurrentUserIsAdministrator())
		{
			return string.Empty;
		}
		if (SPAppRequestContext.Current == null)
		{
			return "The app context is null. This API can only be called from apps.";
		}
		if (!IsAppWithFullControl())
		{
			return "This API can only be called from apps having full control permission.";
		}
		SPAppPrincipal appPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
		if (appPrincipal == null)
		{
			return "Null principal in app context.";
		}
		string appPrincipalFromAppId = GetAppPrincipalFromAppId(appPrincipal.NameIdentifier);
		if (string.IsNullOrEmpty(appPrincipalFromAppId) || string.Compare(appPrincipalFromAppId, "00000007-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return "The app does not have permissions to call this API.";
		}
		return string.Empty;
	}

	internal static string GetAppPrincipalFromAppId(string appIdentifier)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			return string.Empty;
		}
		string[] array = appIdentifier.Split(new char[1] { '@' }, StringSplitOptions.None);
		if (array.Length > 0)
		{
			return array[0].Trim();
		}
		return string.Empty;
	}

	private static bool IsAppWithFullControl()
	{
		SPAppRequestContext current = SPAppRequestContext.Current;
		SPAppPrincipalTenantPermissionInfo tenantPermissionInfo = current.GetTenantPermissionInfo(SPServiceContext.Current, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
		if (tenantPermissionInfo != null)
		{
			byte[] permBinary = tenantPermissionInfo.GetPermBinary();
			if (permBinary != null)
			{
				int num = BitConverter.ToInt32(permBinary, 0);
				return num == 5;
			}
		}
		return false;
	}

	public static SPPolicyDefinition CreatePolicyDefinition()
	{
		return new SPPolicyDefinition();
	}

	public void UpdatePolicyDefinition(SPPolicyDefinition policyDefinition)
	{
		if (policyDefinition == null)
		{
			throw new SPPerObjectPolicyException("policyDefinition cannot be null");
		}
		try
		{
			Validate(policyDefinition);
			SPListItem val = null;
			val = GetPolicyDefinitionListItem(policyDefinition.Identity);
			if (val == null)
			{
				val = PolicyDefinitionsList.Items.Add();
			}
			if (policyDefinition.ObjectState == ChangeType.Add && policyDefinition.Scenario == PolicyScenario.ComplianceTag && PolicyStoreWeb.Site.SiteSubscription != null)
			{
				SPComplianceUtility.EnsureTenantTagBasedPolicy(PolicyStoreWeb.Site.SiteSubscription);
			}
			policyDefinition.WhenChangedUTC = DateTime.UtcNow;
			FillListItem(val, policyDefinition);
			DoAudit(val, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyDefinition), (policyDefinition.ObjectState == ChangeType.Add) ? Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Create) : Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Update), policyDefinition.Identity, string.Empty);
			((SPItem)val).Update();
			ULS.SendTraceTag(5284502u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Updated Policy Definition with Id: {0}", policyDefinition.Identity);
		}
		catch (Exception ex)
		{
			if (ex is SPPerObjectPolicyException)
			{
				throw;
			}
			ULS.SendTraceTag(4334033u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error updating policy definition: {0}", ex.ToString());
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorUpdatePolicyDefinition, policyDefinition.Identity), ex);
		}
	}

	public PolicyDefinitionConfig GetPolicyDefinition(Guid policyDefinitionId, bool throwIfNull = true)
	{
		SPListItem policyDefinitionListItem = GetPolicyDefinitionListItem(policyDefinitionId, throwIfNull);
		if (policyDefinitionListItem == null)
		{
			return null;
		}
		return GetPolicyDefinition(policyDefinitionListItem);
	}

	public SPPolicyDefinition GetSPPolicyDefinition(Guid policyDefinitionId)
	{
		if (policyDefinitionId == Guid.Empty)
		{
			return null;
		}
		return GetPolicyDefinition(policyDefinitionId, throwIfNull: false) as SPPolicyDefinition;
	}

	public PolicyDefinitionConfig GetPolicyDefinition(int listItemId)
	{
		return GetPolicyDefinition(GetPolicyDefinitionListItem(listItemId));
	}

	public void DeletePolicyDefinition(Guid policyDefinitionId)
	{
		SPListItem policyDefinitionListItem = GetPolicyDefinitionListItem(policyDefinitionId, ThrowIfNull: true);
		DoAudit(policyDefinitionListItem, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyDefinition), Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Delete), policyDefinitionId, string.Empty);
		try
		{
			((SPItem)policyDefinitionListItem).Delete();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorDeletePolicyDefinition), innerException);
		}
	}

	public List<SPPolicyDefinition> GetPolicyDefinitions(PolicyScenario scenario, PolicySource source)
	{
		SPListItemCollection listItems = GetListItems(PolicyDefinitionsList, IPFieldIds.Scenario, scenario.ToString(), IPFieldIds.Source, source.ToString());
		return GetPolicyDefinitions(listItems);
	}

	public List<SPPolicyDefinition> GetPolicyDefinitions(PolicyScenario scenario, PolicySource source, string name)
	{
		SPListItemCollection listItems = GetListItems(PolicyDefinitionsList, IPFieldIds.Scenario, scenario.ToString(), IPFieldIds.Source, source.ToString(), IPFieldIds.PolicyDefinitionName, name);
		return GetPolicyDefinitions(listItems);
	}

	public List<SPPolicyDefinition> GetPolicyDefinitions(PolicyScenario scenario1, PolicyScenario scenario2)
	{
		SPListItemCollection listItems = GetListItems(PolicyDefinitionsList, IPFieldIds.Scenario, scenario1.ToString(), scenario2.ToString());
		return GetPolicyDefinitions(listItems);
	}

	public List<SPPolicyDefinition> GetPolicyDefinitions(PolicySource source, string name)
	{
		SPListItemCollection listItems = GetListItems(PolicyDefinitionsList, IPFieldIds.Source, source.ToString(), IPFieldIds.PolicyDefinitionName, name);
		return GetPolicyDefinitions(listItems);
	}

	public List<SPPolicyDefinition> GetPolicyDefinitions(PolicyScenario scenario)
	{
		SPListItemCollection listItems = GetListItems(PolicyDefinitionsList, IPFieldIds.Scenario, scenario.ToString());
		return GetPolicyDefinitions(listItems);
	}

	public List<SPPolicyBinding> GetPolicyBindings(Workload workload)
	{
		SPListItemCollection listItems = GetListItems(PolicyBindingsList, IPFieldIds.WorkLoad, workload.ToString());
		return GetPolicyBindings(listItems);
	}

	public List<SPPolicyBinding> GetPolicyBindings_Client(int workload)
	{
		return GetPolicyBindings((Workload)workload);
	}

	private List<SPPolicyDefinition> GetPolicyDefinitions(PolicySource source)
	{
		SPListItemCollection listItems = GetListItems(PolicyDefinitionsList, IPFieldIds.Source, source.ToString());
		return GetPolicyDefinitions(listItems);
	}

	protected override bool IsPermanentException(Exception exception)
	{
		if (exception is SPPermanentPolicyException || exception is SPPerObjectPolicyException)
		{
			return true;
		}
		return false;
	}

	protected override bool IsTransientException(Exception exception)
	{
		if (exception is FileNotFoundException || exception is SPTransientPolicyException || (exception is Win32Exception && exception.HResult == -2147467259))
		{
			return true;
		}
		return false;
	}

	internal Dictionary<Guid, SPComplianceTag> GetComplianceTagsForRetention(out Guid PolicyId, out string PolicyName)
	{
		Dictionary<Guid, SPComplianceTag> dictionary = new Dictionary<Guid, SPComplianceTag>();
		List<SPPolicyDefinition> policyDefinitions = GetPolicyDefinitions(PolicyScenario.ComplianceTag);
		PolicyId = Guid.Empty;
		PolicyName = string.Empty;
		if (policyDefinitions != null && policyDefinitions.Count > 0)
		{
			if (policyDefinitions.Count > 1)
			{
				ULS.SendTraceTag(19146968u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "PolicyStore has more than 1 ComplianceTag Policies");
			}
			foreach (SPPolicyDefinition item in policyDefinitions)
			{
				PolicyId = item.Identity;
				PolicyName = item.Name;
				List<SPPolicyRule> policyRules = GetPolicyRules(item.Identity);
				if (policyRules == null)
				{
					continue;
				}
				foreach (SPPolicyRule item2 in policyRules)
				{
					if (!item2.Enabled || item2.Mode == Mode.PendingDeletion || item2.Mode == Mode.Deleted)
					{
						continue;
					}
					SPComplianceTag sPComplianceTag = null;
					try
					{
						sPComplianceTag = SPComplianceUtility.ConvertComplianceTagRuleToSPTag(item2);
					}
					catch (Exception ex)
					{
						sPComplianceTag = null;
						ULS.SendTraceTag(24437254u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to convert  Policy Rule with Id: {0} to Tag, exception {1}.", item2.Identity, ex.ToString());
					}
					if (sPComplianceTag != null)
					{
						if (!dictionary.ContainsKey(sPComplianceTag.TagId))
						{
							dictionary.Add(sPComplianceTag.TagId, sPComplianceTag);
						}
					}
					else
					{
						ULS.SendTraceTag(19146969u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to convert  Policy Rule with Id: {0} to Tag", item2.Identity);
					}
				}
			}
		}
		return dictionary;
	}

	public IEnumerable<SPComplianceTag> GetComplianceTags()
	{
		List<SPComplianceTag> list = new List<SPComplianceTag>();
		Dictionary<Guid, SPComplianceTag> complianceTagsForRetention = GetComplianceTagsForRetention();
		foreach (SPComplianceTag value in complianceTagsForRetention.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public Dictionary<Guid, SPComplianceTag> GetComplianceTagsForRetention()
	{
		Guid PolicyId = Guid.Empty;
		string PolicyName = string.Empty;
		return GetComplianceTagsForRetention(out PolicyId, out PolicyName);
	}

	public List<SPComplianceTag> GetComplianceTagsForSiteLabel()
	{
		Dictionary<Guid, SPComplianceTag> complianceTagsForRetention = GetComplianceTagsForRetention();
		return (from value in complianceTagsForRetention.Values.ToList()
			where value.ContainsSiteLabel
			select value).ToList();
	}

	public List<SPPolicyDefinition> GetPolicyDefinitions_Client(int scenario)
	{
		return GetPolicyDefinitions((PolicyScenario)scenario);
	}

	private void FillListItem(SPListItem listItem, SPPolicyDefinition policyDefinition)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem");
		}
		if (policyDefinition == null)
		{
			throw new SPPerObjectPolicyException("policyDefinition");
		}
		if (policyDefinition.ObjectState == ChangeType.Add)
		{
			if (policyDefinition.Identity == Guid.Empty)
			{
				policyDefinition.Identity = Guid.NewGuid();
			}
			if (!policyDefinition.WhenCreatedUTC.HasValue)
			{
				policyDefinition.WhenCreatedUTC = DateTime.UtcNow;
			}
		}
		if (!policyDefinition.WhenChangedUTC.HasValue)
		{
			policyDefinition.WhenChangedUTC = DateTime.UtcNow;
		}
		listItem[IPFieldIds.PolicyDefinitionId] = policyDefinition.Identity.ToString();
		listItem[IPFieldIds.PolicyDefinitionName] = policyDefinition.Name;
		listItem[IPFieldIds.PolicyDefinitionDescription] = policyDefinition.Description;
		listItem[IPFieldIds.PolicyDefinition_DefaultRuleId] = GetLookupIdByGuid(policyDefinition.DefaultPolicyRuleConfigId, PolicyRulesList, IPFieldIds.RuleId);
		listItem[IPFieldIds.Scenario] = policyDefinition.Scenario;
		listItem[IPFieldIds.Mode] = policyDefinition.Mode;
		listItem[IPFieldIds.Source] = policyDefinition.Source;
		listItem[IPFieldIds.WorkLoad] = policyDefinition.Workload;
		listItem[IPFieldIds.Comment] = policyDefinition.Comment;
		listItem[IPFieldIds.Version] = ((Guid)policyDefinition.Version/*cast due to .constrained prefix*/).ToString();
		listItem[IPFieldIds.Enabled] = policyDefinition.Enabled;
		listItem[IPFieldIds.CreatedBy] = policyDefinition.CreatedBy;
		listItem[IPFieldIds.LastModifiedBy] = policyDefinition.LastModifiedBy;
		((SPItem)listItem)["Created"] = policyDefinition.WhenCreatedUTC;
		((SPItem)listItem)["Modified"] = policyDefinition.WhenChangedUTC;
		listItem[IPFieldIds.PolicyPriority] = policyDefinition.Priority;
	}

	private void FillFromListItem(SPListItem listItem, SPPolicyDefinition policyDefinition)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem");
		}
		if (policyDefinition == null)
		{
			throw new SPPerObjectPolicyException("policyDefinition");
		}
		try
		{
			policyDefinition.Identity = SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyDefinitionId]);
			policyDefinition.Name = listItem[IPFieldIds.PolicyDefinitionName] as string;
			policyDefinition.Description = listItem[IPFieldIds.PolicyDefinitionDescription] as string;
			policyDefinition.DefaultPolicyRuleConfigId = GetNullableGuidByLookupId(listItem, IPFieldIds.PolicyDefinition_RuleId, IPFieldIds.PolicyDefinition_DefaultRuleId, PolicyRulesList, IPFieldInternalNames.PolicyRuleId);
			policyDefinition.Scenario = SPComplianceUtility.GetEnumValueFromListItem<PolicyScenario>(listItem[IPFieldIds.Scenario] as string);
			policyDefinition.Mode = SPComplianceUtility.GetEnumValueFromListItem<Mode>(listItem[IPFieldIds.Mode] as string);
			policyDefinition.Source = SPComplianceUtility.GetEnumValueFromListItem<PolicySource>(listItem[IPFieldIds.Source] as string);
			policyDefinition.Workload = SPComplianceUtility.GetEnumValueFromListItem<Workload>(listItem[IPFieldIds.WorkLoad] as string);
			policyDefinition.Comment = listItem[IPFieldIds.Comment] as string;
			Guid? nullableGuidFromListItem = SPComplianceUtility.GetNullableGuidFromListItem(listItem[IPFieldIds.Version]);
			policyDefinition.Version = (nullableGuidFromListItem.HasValue ? ((PolicyVersion)nullableGuidFromListItem.GetValueOrDefault()) : null);
			policyDefinition.Enabled = SPComplianceUtility.GetValueFromListItem<bool>(listItem[IPFieldIds.Enabled]);
			policyDefinition.CreatedBy = listItem[IPFieldIds.CreatedBy] as string;
			policyDefinition.LastModifiedBy = listItem[IPFieldIds.LastModifiedBy] as string;
			policyDefinition.WhenCreatedUTC = (DateTime?)((SPItem)listItem)["Created"];
			policyDefinition.WhenChangedUTC = (DateTime?)((SPItem)listItem)["Modified"];
			policyDefinition.Priority = SPComplianceUtility.GetValueFromListItem<int>(listItem[IPFieldIds.PolicyPriority]);
			policyDefinition.ResetChangeTracking();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorRetrievePolicyDefinition, policyDefinition.Identity), innerException);
		}
	}

	private void Validate(SPPolicyDefinition policyDefinition)
	{
		if (policyDefinition.DefaultPolicyRuleConfigId.HasValue && GetLookupIdByGuid(policyDefinition.DefaultPolicyRuleConfigId.Value, PolicyRulesList, IPFieldIds.RuleId) == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyRuleNotFound, policyDefinition.DefaultPolicyRuleConfigId));
		}
	}

	private List<SPPolicyDefinition> GetPolicyDefinitions(SPListItemCollection items)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			List<SPPolicyDefinition> list = new List<SPPolicyDefinition>();
			bool flag = false;
			{
				foreach (SPListItem item in (SPBaseCollection)items)
				{
					SPListItem val = item;
					flag = false;
					Guid guid = Guid.Empty;
					SPPolicyDefinition sPPolicyDefinition = new SPPolicyDefinition();
					try
					{
						guid = SPComplianceUtility.GetGuidFromListItem(val[IPFieldIds.PolicyDefinitionId]);
						FillFromListItem(val, sPPolicyDefinition);
						flag = true;
					}
					catch (Exception ex)
					{
						flag = false;
						ULS.SendTraceTag(23700826u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get Policy Definition with Id: {0} , exception {1}.", guid, ex.ToString());
					}
					if (flag)
					{
						list.Add(sPPolicyDefinition);
					}
				}
				return list;
			}
		}
		return null;
	}

	private List<SPPolicyBinding> GetPolicyBindings(SPListItemCollection items)
	{
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			List<SPPolicyBinding> list = new List<SPPolicyBinding>();
			for (int i = 0; i < ((SPBaseCollection)items).Count; i++)
			{
				SPPolicyBinding sPPolicyBinding = new SPPolicyBinding();
				FillFromListItem(items[i], sPPolicyBinding);
				list.Add(sPPolicyBinding);
			}
			return list;
		}
		return null;
	}

	private SPListItem GetPolicyDefinitionListItem(Guid id, bool ThrowIfNull = false)
	{
		SPListItem listItem = GetListItem(PolicyDefinitionsList, IPFieldIds.PolicyDefinitionId, id.ToString());
		if (ThrowIfNull && listItem == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyDefinitionNotFound, id));
		}
		return listItem;
	}

	private SPListItem GetPolicyDefinitionListItem(int id, bool ThrowIfNull = false)
	{
		SPListItem itemById = PolicyDefinitionsList.GetItemById(id);
		if (ThrowIfNull && itemById == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyDefinitionNotFound, id));
		}
		return itemById;
	}

	private SPPolicyDefinition GetPolicyDefinition(SPListItem listItem)
	{
		SPPolicyDefinition sPPolicyDefinition = new SPPolicyDefinition();
		FillFromListItem(listItem, sPPolicyDefinition);
		return sPPolicyDefinition;
	}

	public static SPPolicyBinding CreatePolicyBinding()
	{
		return new SPPolicyBinding();
	}

	public void UpdatePolicyBinding(SPPolicyBinding policyBinding)
	{
		if (policyBinding == null)
		{
			throw new SPPerObjectPolicyException("policyBinding");
		}
		try
		{
			Validate(policyBinding);
			SPListItem val = GetPolicyBindingListItem(policyBinding.Identity);
			if (val == null)
			{
				val = PolicyBindingsList.Items.Add();
			}
			FillListItem(val, policyBinding);
			DoAudit(val, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyBinding), (policyBinding.ObjectState == ChangeType.Add) ? Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Create) : Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Update), policyBinding.Identity, policyBinding.Scope);
			((SPItem)val).Update();
			PolicyDefinitionConfig policyDefinition = GetPolicyDefinition(policyBinding.PolicyDefinitionConfigId, throwIfNull: false);
			if (policyDefinition != null && policyDefinition.Scenario == PolicyScenario.Dlp && !IsSPOOrHybrid())
			{
				EnableTaskRecurrence(PolicyScenario.Dlp);
			}
			ULS.SendTraceTag(5284503u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Updated Policy Binding with Id: {0}", policyBinding.Identity);
		}
		catch (Exception ex)
		{
			if (ex is SPPerObjectPolicyException)
			{
				throw;
			}
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorUpdatePolicyBinding, policyBinding.Identity), ex);
		}
	}

	public PolicyBindingConfig GetPolicyBinding(Guid policyBindingId, bool throwIfNull = true)
	{
		SPListItem policyBindingListItem = GetPolicyBindingListItem(policyBindingId, throwIfNull);
		if (policyBindingListItem == null)
		{
			return null;
		}
		return GetPolicyBinding(policyBindingListItem);
	}

	public SPPolicyBinding GetSPPolicyBinding(Guid policyBindingId)
	{
		return GetPolicyBinding(policyBindingId, throwIfNull: false) as SPPolicyBinding;
	}

	public PolicyBindingConfig GetPolicyBinding(int listItemId)
	{
		return GetPolicyBinding(GetPolicyBindingListItem(listItemId));
	}

	public void DeletePolicyBinding(Guid policyBindingId)
	{
		SPListItem policyBindingListItem = GetPolicyBindingListItem(policyBindingId, ThrowIfNull: true);
		DoAudit(policyBindingListItem, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyBinding), Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Delete), policyBindingId, string.Empty);
		try
		{
			((SPItem)policyBindingListItem).Delete();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorDeletePolicyBinding), innerException);
		}
	}

	internal static bool ShouldQueryPolicyBindingUsingScopeName(SPWeb spWeb)
	{
		if (((StringDictionary)(object)spWeb.Properties).ContainsKey(SPComplianceConstants.TenantPolicyBindingScopeNameFixed))
		{
			return true;
		}
		return false;
	}

	public IEnumerable<Guid> FindPolicyIdsForSite(SPSite site)
	{
		List<Guid> list = new List<Guid>();
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		if (site == null)
		{
			return list;
		}
		try
		{
			if (!ShouldQueryPolicyBindingUsingScopeName(policyStoreSite.RootWeb))
			{
				string url = site.Url;
				ULS.SendTraceTag(21845151u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Still using the old way to get the PolicyBindiong by scope for Site " + url);
				string template = SPComplianceUtility.GetTemplate(site);
				List<PolicyBindingConfig> list2 = null;
				List<PolicyBindingConfig> list3 = null;
				string partitialScopeFromSPSite = SPComplianceUtility.GetPartitialScopeFromSPSite(site);
				string scope = site.ID.ToString();
				bool flag = SPComplianceUtility.GetTemplatePrefix(template) == SPComplianceConstants.GroupSiteTemplate;
				list2 = GetBindingsForScopeBeginWith(partitialScopeFromSPSite, bModernGroup: false).ToList();
				if (list2 != null)
				{
					foreach (PolicyBindingConfig item in list2)
					{
						if (!dictionary.ContainsKey(item.PolicyDefinitionConfigId))
						{
							dictionary.Add(item.PolicyDefinitionConfigId, item.IsExempt);
							if (!item.IsExempt)
							{
								list.Add(item.PolicyDefinitionConfigId);
							}
						}
					}
				}
				if (flag)
				{
					list3 = GetBindingsForScopeBeginWith(url, bModernGroup: true).ToList();
					if (list3 != null && list3.Any())
					{
						foreach (PolicyBindingConfig item2 in list3)
						{
							if (!dictionary.ContainsKey(item2.PolicyDefinitionConfigId))
							{
								dictionary.Add(item2.PolicyDefinitionConfigId, item2.IsExempt);
								if (!item2.IsExempt)
								{
									list.Add(item2.PolicyDefinitionConfigId);
								}
							}
						}
					}
					list3 = null;
					list3 = GetBindingsForScopeBeginWith(scope, bModernGroup: true).ToList();
					if (list3 != null && list3.Any())
					{
						foreach (PolicyBindingConfig item3 in list3)
						{
							if (!dictionary.ContainsKey(item3.PolicyDefinitionConfigId))
							{
								dictionary.Add(item3.PolicyDefinitionConfigId, item3.IsExempt);
								if (!item3.IsExempt)
								{
									list.Add(item3.PolicyDefinitionConfigId);
								}
							}
						}
					}
				}
				IEnumerable<PolicyBindingConfig> enumerable = FindPolicyBindingConfigsByScopes(new List<string> { "All" });
				if (enumerable != null)
				{
					foreach (PolicyBindingConfig item4 in enumerable)
					{
						if (SPComplianceUtility.SiteTemplateSupportsWorkload(template, item4.Workload) && !dictionary.ContainsKey(item4.PolicyDefinitionConfigId))
						{
							dictionary.Add(item4.PolicyDefinitionConfigId, item4.IsExempt);
							if (!item4.IsExempt)
							{
								list.Add(item4.PolicyDefinitionConfigId);
							}
						}
					}
				}
			}
			else
			{
				Uri uri = new Uri(site.Url);
				string scopeName = uri.ToString();
				string scopeName2 = site.ID.ToString();
				string template2 = SPComplianceUtility.GetTemplate(site);
				List<PolicyBindingConfig> list4 = GetBindingsForScopeName(scopeName).ToList();
				if (list4 != null)
				{
					foreach (PolicyBindingConfig item5 in list4)
					{
						if (!dictionary.ContainsKey(item5.PolicyDefinitionConfigId))
						{
							dictionary.Add(item5.PolicyDefinitionConfigId, item5.IsExempt);
							if (!item5.IsExempt)
							{
								list.Add(item5.PolicyDefinitionConfigId);
							}
						}
					}
				}
				list4 = GetBindingsForScopeName(scopeName2).ToList();
				if (list4 != null)
				{
					foreach (PolicyBindingConfig item6 in list4)
					{
						if (!dictionary.ContainsKey(item6.PolicyDefinitionConfigId))
						{
							dictionary.Add(item6.PolicyDefinitionConfigId, item6.IsExempt);
							if (!item6.IsExempt)
							{
								list.Add(item6.PolicyDefinitionConfigId);
							}
						}
					}
				}
				IEnumerable<PolicyBindingConfig> bindingsForScopeName = GetBindingsForScopeName("All");
				if (bindingsForScopeName != null)
				{
					foreach (PolicyBindingConfig item7 in bindingsForScopeName)
					{
						if (SPComplianceUtility.SiteTemplateSupportsWorkload(template2, item7.Workload) && !dictionary.ContainsKey(item7.PolicyDefinitionConfigId))
						{
							dictionary.Add(item7.PolicyDefinitionConfigId, item7.IsExempt);
							if (!item7.IsExempt)
							{
								list.Add(item7.PolicyDefinitionConfigId);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19968136u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error getting policy bindings: {0}", ex.ToString());
			throw ex;
		}
		return list;
	}

	public PolicyBindingConfig GetEffectiveRetentionBinding(ComplianceItemContainer container)
	{
		Dictionary<string, int> parentContainerIds = GetParentContainerIds(container);
		SPListItemCollection policyBindingListItems = GetPolicyBindingListItems(parentContainerIds.Keys);
		PolicyBindingConfig result = null;
		int num = int.MaxValue;
		for (int i = 0; i < ((SPBaseCollection)policyBindingListItems).Count; i++)
		{
			SPPolicyBinding sPPolicyBinding = new SPPolicyBinding();
			FillFromListItem(policyBindingListItems[i], sPPolicyBinding);
			int num2 = parentContainerIds[sPPolicyBinding.Scope];
			if (num < num2)
			{
				continue;
			}
			if (!sPPolicyBinding.IsExempt)
			{
				SPPolicyDefinition sPPolicyDefinition = GetSPPolicyDefinition(sPPolicyBinding.PolicyDefinitionConfigId);
				if (sPPolicyDefinition == null || sPPolicyDefinition.Scenario != PolicyScenario.Retention)
				{
					continue;
				}
			}
			if (num == num2)
			{
				throw new SPPerObjectPolicyException("Multiple Retention bindings for the same scope is not allowed");
			}
			num = num2;
			result = sPPolicyBinding;
		}
		return result;
	}

	public void UpdateStatus(PolicyBindingConfig binding)
	{
		if (binding == null)
		{
			throw new SPPerObjectPolicyException("binding cannot be null");
		}
		if (!(binding is SPPolicyBinding policyBinding))
		{
			ULS.SendTraceTag(4297107u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SiteLevelPolicy: Update Status failed as SPPolicyBinding is null");
		}
		else
		{
			UpdatePolicyBinding(policyBinding);
		}
	}

	public void CleanUp()
	{
		if (ShouldCleanup())
		{
			CleanUpBindings();
			CleanUpAssociations();
			UpdateLastCleanUpTime();
		}
	}

	private bool ShouldCleanup()
	{
		DateTime dateTime = DateTime.MinValue;
		object obj = policyStoreWeb.AllProperties.ContainsKey("ip_LastScopeScleanUp");
		if (obj is DateTime)
		{
			dateTime = (DateTime)obj;
		}
		if (DateTime.UtcNow - dateTime > TimeSpan.FromDays(30.0))
		{
			return true;
		}
		return false;
	}

	private void UpdateLastCleanUpTime()
	{
		policyStoreWeb.AllProperties["ip_LastScopeScleanUp"] = DateTime.UtcNow;
		policyStoreWeb.Update();
	}

	private void CleanUpBindings()
	{
		CleanUpScopes(PolicyBindingsList, IPFieldIds.PolicyBinding_Scope, IPFieldInternalNames.PolicyScope, "");
	}

	private void CleanUpAssociations()
	{
		string query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name='{0}' /> <Value Type='Text'>{1}</Value></Eq></Where>", new object[2]
		{
			IPFieldIds.PolicyAssociation_AssociationType,
			AssociationType.SPSiteCollection
		});
		CleanUpScopes(PolicyAssociationsList, IPFieldIds.PolicyBinding_Scope, IPFieldInternalNames.PolicyScope, query);
	}

	private static void CleanUpScopes(SPList list, Guid scopeField, string scopeFieldInternalName, string query)
	{
		DoBulkOperation(list, query, string.Format(CultureInfo.InvariantCulture, "<FieldRef ID='{0}' />", new object[1] { scopeField }), delegate(BatchXmlWriter batchWriter, SPListItem item)
		{
			SPContainerId sPContainerId = null;
			SPContainerId newContainerId = null;
			bool flag = false;
			bool flag2 = false;
			string text = null;
			string text2 = null;
			try
			{
				text = item[scopeField] as string;
				sPContainerId = SPContainerId.Create(text);
				flag = ValidateAndGetNewContainerId(sPContainerId, out newContainerId);
				if (flag)
				{
					text2 = newContainerId.ToString();
					flag2 = string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) == 0;
				}
			}
			catch (Exception)
			{
			}
			if (!flag)
			{
				ULS.SendTraceTag(4297108u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SiteLevelPolicy: Deleteting object since scope is invalid. Scope: {0}", text);
				batchWriter.StartMethod("Delete");
				batchWriter.SetList(list.ID);
				batchWriter.SetVar("Cmd", "Delete");
				batchWriter.SetVar("ID", ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
				batchWriter.EndMethod();
				return true;
			}
			if (!flag2)
			{
				batchWriter.StartMethod("Update");
				batchWriter.SetList(list.ID);
				batchWriter.SetVar("Cmd", "Save");
				batchWriter.SetVar("ID", ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
				batchWriter.SetVar(scopeFieldInternalName, text2);
				batchWriter.EndMethod();
				return true;
			}
			return false;
		});
	}

	private static bool ValidateAndGetNewContainerId(SPContainerId containerId, out SPContainerId newContainerId)
	{
		SPComplianceItemContainer itemContainer;
		return SPComplianceUtility.ResolveContainerId(containerId, throwOnError: false, validateOnly: true, out newContainerId, out itemContainer);
	}

	private void FillListItem(SPListItem listItem, SPPolicyBinding policyBinding)
	{
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected O, but got Unknown
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyBinding == null)
		{
			throw new SPPerObjectPolicyException("policyBinding cannot be null");
		}
		if (policyBinding.ObjectState == ChangeType.Add)
		{
			if (policyBinding.Identity == Guid.Empty)
			{
				policyBinding.Identity = Guid.NewGuid();
			}
			if (policyBinding.WhenCreatedUTC == DateTime.MinValue)
			{
				policyBinding.WhenCreatedUTC = DateTime.UtcNow;
			}
			if (policyBinding.WhenChangedUTC == DateTime.MinValue)
			{
				policyBinding.WhenChangedUTC = DateTime.UtcNow;
			}
		}
		if (policyBinding.WhenChangedUTC == DateTime.MinValue)
		{
			policyBinding.WhenChangedUTC = DateTime.UtcNow;
		}
		listItem[IPFieldIds.PolicyBindingId] = policyBinding.Identity.ToString();
		listItem[IPFieldIds.PolicyBindingName] = policyBinding.Name;
		listItem[IPFieldIds.PolicyBinding_PolicyDefinitionId] = GetLookupIdByGuid(policyBinding.PolicyDefinitionConfigId, PolicyDefinitionsList, IPFieldIds.PolicyDefinitionId);
		listItem[IPFieldIds.PolicyBinding_Scope] = policyBinding.Scope;
		string scope = policyBinding.Scope;
		if (policyBinding.Workload == Workload.ModernGroup)
		{
			Guid? tenantId = SPComplianceUtility.GetTenantId(policyStoreWeb.Site);
			if (tenantId.HasValue)
			{
				Guid value = tenantId.Value;
				if (!string.IsNullOrEmpty(scope) && scope.StartsWith("[SharePoint]", StringComparison.OrdinalIgnoreCase))
				{
					scope = scope.Remove(0, "[SharePoint]".Length);
					if (!string.IsNullOrEmpty(scope) && scope != "All")
					{
						string modernGroupSiteUrl = SPComplianceUtility.GetModernGroupSiteUrl(scope, value);
						if (!string.IsNullOrEmpty(modernGroupSiteUrl))
						{
							ULS.SendTraceTag(20015168u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteUrl for modern group {0} is {1} in tenant {2}.", scope, modernGroupSiteUrl, value);
							string text = null;
							try
							{
								SPSite val = new SPSite(modernGroupSiteUrl);
								try
								{
									text = val.ID.ToString();
								}
								finally
								{
									((IDisposable)val)?.Dispose();
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(36234304u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed Get the group site from Url  " + modernGroupSiteUrl + " Error " + ex.ToString());
							}
							if (!string.IsNullOrEmpty(text))
							{
								listItem[IPFieldIds.PolicyBinding_ScopeName] = text;
							}
							else
							{
								listItem[IPFieldIds.PolicyBinding_ScopeName] = modernGroupSiteUrl;
							}
						}
						else
						{
							ULS.SendTraceTag(20015169u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Group site url of scope {0} in tenant {1} is null/empty.", scope, value);
						}
					}
					else if (scope == "All")
					{
						listItem[IPFieldIds.PolicyBinding_ScopeName] = "All";
					}
				}
			}
		}
		else if (!string.IsNullOrEmpty(scope))
		{
			if (scope == "All")
			{
				listItem[IPFieldIds.PolicyBinding_ScopeName] = "All";
			}
			else
			{
				SPContainerId sPContainerId = SPContainerId.Create(scope);
				listItem[IPFieldIds.PolicyBinding_ScopeName] = sPContainerId.SiteId.ToString();
			}
		}
		listItem[IPFieldIds.PolicyBinding_BindingType] = policyBinding.BindingType;
		listItem[IPFieldIds.PolicyBinding_PolicyAssociationId] = GetLookupIdByGuid(policyBinding.PolicyAssociationConfigId, PolicyAssociationsList, IPFieldIds.PolicyAssociationId);
		listItem[IPFieldIds.PolicyBinding_PolicyRuleId] = GetLookupIdByGuid(policyBinding.PolicyRuleConfigId, PolicyRulesList, IPFieldIds.RuleId);
		listItem[IPFieldIds.PolicyExempt] = policyBinding.IsExempt;
		listItem[IPFieldIds.Source] = policyBinding.Source;
		listItem[IPFieldIds.WorkLoad] = policyBinding.Workload;
		listItem[IPFieldIds.Version] = ((Guid)policyBinding.Version/*cast due to .constrained prefix*/).ToString();
		if (policyBinding.WhenAppliedUTC != DateTime.MinValue)
		{
			listItem[IPFieldIds.LastApplied] = policyBinding.WhenAppliedUTC;
		}
		listItem[IPFieldIds.Status] = policyBinding.PolicyApplyStatus;
		((SPItem)listItem)["Created"] = policyBinding.WhenCreatedUTC;
		((SPItem)listItem)["Modified"] = policyBinding.WhenChangedUTC;
		listItem[IPFieldIds.Mode] = policyBinding.Mode;
	}

	private void FillFromListItem(SPListItem listItem, SPPolicyBinding policyBinding)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyBinding == null)
		{
			throw new SPPerObjectPolicyException("policyBinding cannot be null");
		}
		try
		{
			policyBinding.Identity = SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyBindingId]);
			policyBinding.Name = listItem[IPFieldIds.PolicyBindingName] as string;
			policyBinding.PolicyDefinitionConfigId = GetNullableGuidByLookupId(listItem, IPFieldIds.PolicyBinding_PolicyId, IPFieldIds.PolicyBinding_PolicyDefinitionId, PolicyDefinitionsList, IPFieldInternalNames.PolicyDefinitionId).GetValueOrDefault();
			policyBinding.PolicyAssociationConfigId = GetNullableGuidByLookupId(listItem, IPFieldIds.PolicyBinding_AssociationId, IPFieldIds.PolicyBinding_PolicyAssociationId, PolicyAssociationsList, IPFieldInternalNames.PolicyAssociationId);
			policyBinding.PolicyRuleConfigId = GetNullableGuidByLookupId(listItem, IPFieldIds.PolicyBinding_RuleId, IPFieldIds.PolicyBinding_PolicyRuleId, PolicyRulesList, IPFieldInternalNames.PolicyRuleId);
			policyBinding.Scope = listItem[IPFieldIds.PolicyBinding_Scope] as string;
			policyBinding.BindingType = SPComplianceUtility.GetEnumValueFromListItem<PolicyBindingTypes>(listItem[IPFieldIds.PolicyBinding_BindingType] as string);
			policyBinding.IsExempt = SPComplianceUtility.GetValueFromListItem<bool>(listItem[IPFieldIds.PolicyExempt]);
			policyBinding.Source = SPComplianceUtility.GetEnumValueFromListItem<PolicySource>(listItem[IPFieldIds.Source] as string);
			policyBinding.Workload = SPComplianceUtility.GetEnumValueFromListItem<Workload>(listItem[IPFieldIds.WorkLoad] as string);
			((PolicyBindingConfig)policyBinding).Scope.Workload = policyBinding.Workload;
			policyBinding.AlternativeScope = ((policyBinding.Workload == Workload.ModernGroup) ? (listItem[IPFieldIds.PolicyBinding_ScopeName] as string) : string.Empty);
			Guid? nullableGuidFromListItem = SPComplianceUtility.GetNullableGuidFromListItem(listItem[IPFieldIds.Version]);
			policyBinding.Version = (nullableGuidFromListItem.HasValue ? ((PolicyVersion)nullableGuidFromListItem.GetValueOrDefault()) : null);
			policyBinding.WhenAppliedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.LastApplied]);
			policyBinding.PolicyApplyStatus = SPComplianceUtility.GetEnumValueFromListItem<PolicyApplyStatus>(listItem[IPFieldIds.Status] as string);
			policyBinding.WhenCreatedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Created"]);
			policyBinding.WhenChangedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Modified"]);
			policyBinding.Mode = SPComplianceUtility.GetEnumValueFromListItem<Mode>(listItem[IPFieldIds.Mode] as string);
			policyBinding.ResetChangeTracking();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorRetrievePolicyBinding, policyBinding.Identity), innerException);
		}
	}

	private void Validate(SPPolicyBinding policyBinding)
	{
		if (policyStoreContext == PolicyStoreContext.SyncEngine)
		{
			return;
		}
		if (!SPComplianceUtility.IsSPContainerId(policyBinding.Scope))
		{
			if (!string.IsNullOrWhiteSpace(policyBinding.Scope))
			{
				return;
			}
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_BindingInvalidScope));
		}
		SPContainerId sPContainerId = SPContainerId.Create(policyBinding.Scope);
		Validate(sPContainerId);
		PolicyDefinitionConfig sPPolicyDefinition = GetSPPolicyDefinition(policyBinding.PolicyDefinitionConfigId);
		if (sPPolicyDefinition != null)
		{
			if (sPPolicyDefinition.Scenario != PolicyScenario.Retention)
			{
				return;
			}
			if (!policyBinding.PolicyAssociationConfigId.HasValue)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorNullPolicyAssociationInBinding));
			}
			Guid value = policyBinding.PolicyAssociationConfigId.Value;
			if (!(GetPolicyAssociation(value, throwIfNull: false) is SPPolicyAssociation sPPolicyAssociation))
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorRetrievePolicyAssociation, policyBinding.PolicyAssociationConfigId));
			}
			if (sPPolicyAssociation.AssociationType == AssociationType.SPSiteCollection)
			{
				SPContainerId sPContainerId2 = SPContainerId.Create(sPPolicyAssociation.Scope);
				if (sPContainerId2.SiteUrl != sPContainerId.SiteUrl)
				{
					throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_BindingAssociationScopeMismatch));
				}
			}
			if (!sPPolicyAssociation.AllowOverride)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_BindingAssociationDoesNotAllowOverride));
			}
			SPListItem retentionPolicyBindingListItemForScope = GetRetentionPolicyBindingListItemForScope(policyBinding.Scope);
			if (retentionPolicyBindingListItemForScope != null && SPComplianceUtility.GetGuidFromListItem(retentionPolicyBindingListItemForScope[IPFieldIds.PolicyBindingId]) != policyBinding.Identity && SPComplianceUtility.GetEnumValueFromListItem<Workload>(retentionPolicyBindingListItemForScope[IPFieldIds.WorkLoad]) == policyBinding.Workload)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_BindingDuplicateScope));
			}
			if (!policyBinding.IsExempt && policyBinding.PolicyRuleConfigId.HasValue && GetLookupIdByGuid(policyBinding.PolicyRuleConfigId, PolicyRulesList, IPFieldIds.RuleId) == null)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_BindingErrorRetrievingRule));
			}
		}
		else if (!policyBinding.IsExempt)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorRetrievePolicyDefinition, policyBinding.PolicyDefinitionConfigId));
		}
	}

	private static bool Validate(SPContainerId containerId)
	{
		SPContainerId newContainerId;
		SPComplianceItemContainer itemContainer;
		return SPComplianceUtility.ResolveContainerId(containerId, throwOnError: true, validateOnly: true, out newContainerId, out itemContainer);
	}

	private SPListItem GetPolicyBindingListItem(Guid id, bool ThrowIfNull = false)
	{
		SPListItem listItem = GetListItem(PolicyBindingsList, IPFieldIds.PolicyBindingId, id.ToString());
		if (ThrowIfNull && listItem == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyBindingNotFound, id));
		}
		return listItem;
	}

	private SPListItem GetPolicyBindingListItem(int id, bool ThrowIfNull = false)
	{
		SPListItem itemById = PolicyBindingsList.GetItemById(id);
		if (ThrowIfNull && itemById == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyBindingNotFound, id));
		}
		return itemById;
	}

	private SPPolicyBinding GetPolicyBinding(SPListItem listItem)
	{
		SPPolicyBinding sPPolicyBinding = new SPPolicyBinding();
		FillFromListItem(listItem, sPPolicyBinding);
		return sPPolicyBinding;
	}

	private SPListItem GetRetentionPolicyBindingListItemForScope(string containerId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		SPListItemCollection listItems = GetListItems(PolicyBindingsList, IPFieldIds.PolicyBinding_Scope, containerId);
		if (listItems == null)
		{
			return null;
		}
		foreach (SPListItem item in (SPBaseCollection)listItems)
		{
			SPListItem val = item;
			Guid valueOrDefault = GetNullableGuidByLookupId(val, IPFieldIds.PolicyBinding_PolicyId, IPFieldIds.PolicyBinding_PolicyDefinitionId, PolicyDefinitionsList, IPFieldInternalNames.PolicyDefinitionId).GetValueOrDefault();
			SPPolicyDefinition sPPolicyDefinition = GetSPPolicyDefinition(valueOrDefault);
			if (sPPolicyDefinition != null && sPPolicyDefinition.Scenario == PolicyScenario.Retention)
			{
				return val;
			}
		}
		return null;
	}

	private SPListItemCollection GetPolicyBindingListItemsBeginsWithScope(string scope, bool bModernGroup)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder();
		if (bModernGroup)
		{
			string format = "<Eq> <FieldRef ID='{0}' /> <Value Type='Text'>{1}</Value> </Eq>";
			stringBuilder.AppendFormat(format, IPFieldIds.PolicyBinding_ScopeName, scope);
		}
		else
		{
			string format2 = " <BeginsWith> <FieldRef ID='{0}' /> <Value Type='Text'>{1}</Value> </BeginsWith>";
			stringBuilder.AppendFormat(format2, IPFieldIds.PolicyBinding_Scope, scope);
		}
		stringBuilder.Insert(0, "<Where> ");
		stringBuilder.Append(" </Where>");
		val.Query = stringBuilder.ToString();
		val.QueryThrottleMode = (SPQueryThrottleOption)1;
		return PolicyBindingsList.GetItems(val);
	}

	private SPListItemCollection GetPolicyBindingListItemsWithScopeName(string scopeName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder();
		string format = "<Eq> <FieldRef ID='{0}' /> <Value Type='Text'>{1}</Value> </Eq>";
		stringBuilder.AppendFormat(format, IPFieldIds.PolicyBinding_ScopeName, scopeName);
		stringBuilder.Insert(0, "<Where> ");
		stringBuilder.Append(" </Where>");
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(22062080u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Get Policy binding with query : {0}", text);
		val.Query = text;
		val.QueryThrottleMode = (SPQueryThrottleOption)1;
		return PolicyBindingsList.GetItems(val);
	}

	private SPListItemCollection GetPolicyBindingListItems(IEnumerable<string> scopes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		string format = " <Eq> <FieldRef ID='{0}' /> <Value Type='Text'>{1}</Value> </Eq>";
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (string scope in scopes)
		{
			if (flag)
			{
				stringBuilder.Insert(0, " <Or> ");
			}
			stringBuilder.AppendFormat(format, IPFieldIds.PolicyBinding_Scope, scope);
			if (flag)
			{
				stringBuilder.Append(" </Or> ");
			}
			flag = true;
		}
		stringBuilder.Insert(0, "<Where> ");
		stringBuilder.Append(" </Where>");
		val.Query = stringBuilder.ToString();
		val.QueryThrottleMode = (SPQueryThrottleOption)1;
		return PolicyBindingsList.GetItems(val);
	}

	internal IEnumerable<PolicyBindingConfig> GetBindingsForPolicyDefinition(Guid policyDefinitionId)
	{
		SPListItem li = GetPolicyDefinitionListItem(policyDefinitionId);
		if (li == null)
		{
			yield break;
		}
		SPListItemCollection listItems = GetLookupListItems(PolicyBindingsList, IPFieldIds.PolicyBinding_PolicyDefinitionId, ((SPItem)li).ID);
		if (listItems == null || ((SPBaseCollection)listItems).Count <= 0)
		{
			yield break;
		}
		foreach (SPListItem item2 in (SPBaseCollection)listItems)
		{
			SPListItem item = item2;
			SPPolicyBinding binding = GetPolicyBinding(item);
			if (binding != null)
			{
				yield return binding;
			}
		}
	}

	private IEnumerable<PolicyBindingConfig> GetBindingsForScopes(IEnumerable<string> scopes)
	{
		List<PolicyBindingConfig> list = new List<PolicyBindingConfig>();
		if (scopes == null || scopes.Count() == 0)
		{
			return list;
		}
		SPListItemCollection policyBindingListItems = GetPolicyBindingListItems(scopes);
		for (int i = 0; i < ((SPBaseCollection)policyBindingListItems).Count; i++)
		{
			SPPolicyBinding sPPolicyBinding = new SPPolicyBinding();
			FillFromListItem(policyBindingListItems[i], sPPolicyBinding);
			list.Add(sPPolicyBinding);
		}
		return list;
	}

	private IEnumerable<PolicyBindingConfig> GetBindingsForScopeBeginWith(string scope, bool bModernGroup)
	{
		List<PolicyBindingConfig> list = new List<PolicyBindingConfig>();
		if (string.IsNullOrEmpty(scope))
		{
			return list;
		}
		SPListItemCollection policyBindingListItemsBeginsWithScope = GetPolicyBindingListItemsBeginsWithScope(scope, bModernGroup);
		for (int i = 0; i < ((SPBaseCollection)policyBindingListItemsBeginsWithScope).Count; i++)
		{
			SPPolicyBinding sPPolicyBinding = new SPPolicyBinding();
			FillFromListItem(policyBindingListItemsBeginsWithScope[i], sPPolicyBinding);
			list.Add(sPPolicyBinding);
		}
		return list;
	}

	private IEnumerable<PolicyBindingConfig> GetBindingsForScopeName(string scopeName)
	{
		List<PolicyBindingConfig> list = new List<PolicyBindingConfig>();
		if (string.IsNullOrEmpty(scopeName))
		{
			return list;
		}
		SPListItemCollection policyBindingListItemsWithScopeName = GetPolicyBindingListItemsWithScopeName(scopeName);
		for (int i = 0; i < ((SPBaseCollection)policyBindingListItemsWithScopeName).Count; i++)
		{
			SPPolicyBinding sPPolicyBinding = new SPPolicyBinding();
			FillFromListItem(policyBindingListItemsWithScopeName[i], sPPolicyBinding);
			list.Add(sPPolicyBinding);
		}
		return list;
	}

	private Dictionary<int, IEnumerable<PolicyBindingConfig>> GetBindingsForContainer(ComplianceItemContainer itemContainer)
	{
		Dictionary<int, IEnumerable<PolicyBindingConfig>> dictionary = new Dictionary<int, IEnumerable<PolicyBindingConfig>>();
		if (itemContainer == null)
		{
			throw new ArgumentNullException("itemContainer is null.");
		}
		if (itemContainer is SPSiteComplianceItemContainer sPSiteComplianceItemContainer)
		{
			IEnumerable<PolicyBindingConfig> enumerable = FindPolicyBindingConfigsByScopes(new List<string> { itemContainer.Id });
			if (enumerable != null && enumerable.Any())
			{
				dictionary.Add(2147483644, enumerable);
			}
			IEnumerable<PolicyBindingConfig> enumerable2 = FindPolicyBindingConfigsByScopes(new List<string> { itemContainer.Template });
			if (enumerable != null && enumerable2.Any())
			{
				dictionary.Add(2147483645, enumerable2);
			}
			IEnumerable<PolicyBindingConfig> enumerable3 = FindPolicyBindingConfigsByScopes(new List<string> { "All" });
			foreach (PolicyBindingConfig item in enumerable3)
			{
				if (item.Workload == Workload.OneDriveForBusiness)
				{
					if (sPSiteComplianceItemContainer.Template == "MYSITE")
					{
						dictionary.Add(2147483646, new List<PolicyBindingConfig> { item });
						break;
					}
				}
				else if (!SPComplianceConstants.ExcludedSiteTemplates.Exists((string template) => string.Compare(template, SPComplianceUtility.GetTemplatePrefix(itemContainer.Template), StringComparison.CurrentCultureIgnoreCase) == 0))
				{
					dictionary.Add(2147483646, new List<PolicyBindingConfig> { item });
					break;
				}
			}
		}
		else if (itemContainer is SPWebComplianceItemContainer)
		{
			IEnumerable<PolicyBindingConfig> enumerable4 = FindPolicyBindingConfigsByScopes(new List<string> { itemContainer.Id });
			if (enumerable4 != null && enumerable4.Any())
			{
				dictionary.Add(0, enumerable4);
			}
		}
		return dictionary;
	}

	private PolicyAssociationConfig GetAssociationForContainer(ComplianceItemContainer itemContainer)
	{
		if (itemContainer == null)
		{
			throw new ArgumentNullException("itemContainer is null.");
		}
		PolicyAssociationConfig policyAssociationConfig = FindPolicyAssociationConfigByScope(itemContainer.Id);
		if (policyAssociationConfig != null)
		{
			return policyAssociationConfig;
		}
		policyAssociationConfig = FindPolicyAssociationConfigByScope(itemContainer.Template);
		if (policyAssociationConfig != null)
		{
			return policyAssociationConfig;
		}
		List<PolicyAssociationConfig> associationsForScope = GetAssociationsForScope("All");
		foreach (PolicyAssociationConfig item in associationsForScope)
		{
			if (item.Workload == Workload.OneDriveForBusiness)
			{
				if (itemContainer.Template == "MYSITE")
				{
					return item;
				}
			}
			else if (!SPComplianceConstants.ExcludedSiteTemplates.Exists((string template) => string.Compare(template, SPComplianceUtility.GetTemplatePrefix(itemContainer.Template), StringComparison.CurrentCultureIgnoreCase) == 0))
			{
				return item;
			}
		}
		return null;
	}

	public static SPPolicyAssociation CreatePolicyAssociation()
	{
		return new SPPolicyAssociation();
	}

	public void UpdatePolicyAssociation(SPPolicyAssociation policyAssociation)
	{
		if (policyAssociation == null)
		{
			throw new SPPerObjectPolicyException("policyAssociation cannot be null");
		}
		try
		{
			Validate(policyAssociation);
			SPListItem val = null;
			val = ((policyAssociation.ObjectState != ChangeType.Add) ? GetPolicyAssociationListItem(policyAssociation.Identity, ThrowIfNull: true) : PolicyAssociationsList.Items.Add());
			FillListItem(val, policyAssociation);
			DoAudit(val, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyAssociation), (policyAssociation.ObjectState == ChangeType.Add) ? Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Create) : Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Update), policyAssociation.Identity, policyAssociation.Scope);
			((SPItem)val).Update();
			EnableTaskRecurrence();
			ULS.SendTraceTag(5284504u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Updated Policy Association with Id: {0}", policyAssociation.Identity);
		}
		catch (Exception ex)
		{
			if (ex is SPPerObjectPolicyException)
			{
				throw;
			}
			ULS.SendTraceTag(4334034u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error updating policy association: {0}", ex.ToString());
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorUpdatePolicyAssociation, policyAssociation.Identity), ex);
		}
	}

	public PolicyAssociationConfig GetPolicyAssociation(Guid policyAssociationId, bool throwIfNull = true)
	{
		SPListItem policyAssociationListItem = GetPolicyAssociationListItem(policyAssociationId, throwIfNull);
		if (policyAssociationListItem == null)
		{
			return null;
		}
		return GetPolicyAssociation(policyAssociationListItem);
	}

	public List<SPPolicyAssociation> GetPolicyAssociations(PolicyScenario scenario, Workload workload)
	{
		SPListItemCollection listItems = GetListItems(PolicyAssociationsList, IPFieldIds.Scenario, scenario.ToString(), IPFieldIds.WorkLoad, workload.ToString());
		return GetPolicyAssociations(listItems);
	}

	public List<SPPolicyAssociation> GetPolicyAssociations_Client(int scenario, int workload)
	{
		return GetPolicyAssociations((PolicyScenario)scenario, (Workload)workload);
	}

	public List<SPPolicyAssociation> GetPolicyAssociations_Client(int workload)
	{
		return GetPolicyAssociations((Workload)workload);
	}

	public List<SPPolicyAssociation> GetPolicyAssociations(Workload workload)
	{
		SPListItemCollection listItems = GetListItems(PolicyAssociationsList, IPFieldIds.WorkLoad, workload.ToString());
		return GetPolicyAssociations(listItems);
	}

	public SPPolicyAssociation GetSPPolicyAssociation(Guid policyAssociationId)
	{
		return GetPolicyAssociation(policyAssociationId, throwIfNull: false) as SPPolicyAssociation;
	}

	public bool HasPolicyAssociations(int policyListItemId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		string query = string.Format(CultureInfo.InvariantCulture, "<Where><Contains><FieldRef ID='{0}' LookupId=\"TRUE\" /><Value Type='LookupMulti'>{1}</Value></Contains></Where>", new object[2]
		{
			IPFieldIds.PolicyDefinitionIds,
			policyListItemId
		});
		SPList obj = PolicyAssociationsList;
		SPQuery val = new SPQuery();
		val.Query = query;
		val.RowLimit = 1u;
		SPListItemCollection items = obj.GetItems(val);
		if (items != null)
		{
			return ((SPBaseCollection)items).Count > 0;
		}
		return false;
	}

	public PolicyAssociationConfig GetAssociationForContainer(string containerId)
	{
		SPListItem policyAssociationListItemForScope = GetPolicyAssociationListItemForScope(containerId);
		if (policyAssociationListItemForScope == null)
		{
			return null;
		}
		SPPolicyAssociation sPPolicyAssociation = new SPPolicyAssociation();
		FillFromListItem(policyAssociationListItemForScope, sPPolicyAssociation);
		return sPPolicyAssociation;
	}

	public List<PolicyAssociationConfig> GetAssociationsForScope(string scope)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		List<PolicyAssociationConfig> list = new List<PolicyAssociationConfig>();
		SPListItemCollection policyAssociationListItemsForScope = GetPolicyAssociationListItemsForScope(scope);
		if (policyAssociationListItemsForScope == null)
		{
			return list;
		}
		foreach (SPListItem item in (SPBaseCollection)policyAssociationListItemsForScope)
		{
			SPListItem listItem = item;
			SPPolicyAssociation sPPolicyAssociation = new SPPolicyAssociation();
			FillFromListItem(listItem, sPPolicyAssociation);
			list.Add(sPPolicyAssociation);
		}
		return list;
	}

	public SPPolicyAssociation GetSPPolicyAssociationForContainer(string containerId)
	{
		return GetAssociationForContainer(containerId) as SPPolicyAssociation;
	}

	public PolicyAssociationConfig GetAssociationForContainerOrTemplate(ComplianceItemContainer container)
	{
		return GetAssociationForContainer(container);
	}

	public SPPolicyAssociation GetPolicyAssociation(int listItemId)
	{
		return GetPolicyAssociation(GetPolicyAssociationListItem(listItemId, ThrowIfNull: true));
	}

	public void DeletePolicyAssociation(Guid policyAssociationId)
	{
		SPListItem policyAssociationListItem = GetPolicyAssociationListItem(policyAssociationId, ThrowIfNull: true);
		DoAudit(policyAssociationListItem, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyAssociation), Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Delete), policyAssociationId, string.Empty);
		try
		{
			((SPItem)policyAssociationListItem).Delete();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorDeletePolicyAssociation), innerException);
		}
	}

	private void FillListItem(SPListItem listItem, SPPolicyAssociation policyAssociation)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyAssociation == null)
		{
			throw new SPPerObjectPolicyException("policyAssociation cannot be null");
		}
		if (policyAssociation.ObjectState == ChangeType.Add && policyAssociation.Identity == Guid.Empty)
		{
			policyAssociation.Identity = Guid.NewGuid();
		}
		if (policyAssociation.WhenChangedUTC == DateTime.MinValue)
		{
			policyAssociation.WhenChangedUTC = DateTime.UtcNow;
		}
		listItem[IPFieldIds.PolicyAssociationId] = policyAssociation.Identity.ToString();
		listItem[IPFieldIds.PolicyAssociationName] = policyAssociation.Name;
		listItem[IPFieldIds.PolicyAssociationDescription] = policyAssociation.Description;
		listItem[IPFieldIds.PolicyAssociation_Scope] = policyAssociation.Scope;
		listItem[IPFieldIds.PolicyAssociation_DefaultPolicyDefinitionId] = GetLookupIdByGuid(policyAssociation.DefaultPolicyDefinitionConfigId, PolicyDefinitionsList, IPFieldIds.PolicyDefinitionId);
		listItem[IPFieldIds.PolicyAssociation_AllowOverride] = policyAssociation.AllowOverride;
		listItem[IPFieldIds.PolicyAssociation_AssociationType] = policyAssociation.AssociationType;
		listItem[IPFieldIds.PolicyDefinitionIds] = GetMultiLookupFromPolicyIds(policyAssociation.PolicyDefinitionConfigIds);
		listItem[IPFieldIds.PolicyAssociation_AssociationType] = policyAssociation.AssociationType;
		listItem[IPFieldIds.Source] = policyAssociation.Source;
		listItem[IPFieldIds.WorkLoad] = policyAssociation.Workload;
		listItem[IPFieldIds.Comment] = policyAssociation.Comment;
		listItem[IPFieldIds.Version] = ((Guid)policyAssociation.Version/*cast due to .constrained prefix*/).ToString();
		if (policyAssociation.WhenAppliedUTC != DateTime.MinValue)
		{
			listItem[IPFieldIds.LastApplied] = policyAssociation.WhenAppliedUTC;
		}
		listItem[IPFieldIds.Status] = policyAssociation.PolicyApplyStatus;
		((SPItem)listItem)["Created"] = policyAssociation.WhenCreatedUTC;
		((SPItem)listItem)["Modified"] = policyAssociation.WhenChangedUTC;
	}

	private void FillFromListItem(SPListItem listItem, SPPolicyAssociation policyAssociation)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyAssociation == null)
		{
			throw new SPPerObjectPolicyException("policyAssociation cannot be null");
		}
		try
		{
			policyAssociation.Identity = SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyAssociationId]);
			policyAssociation.Name = listItem[IPFieldIds.PolicyAssociationName] as string;
			policyAssociation.Description = listItem[IPFieldIds.PolicyAssociationDescription] as string;
			policyAssociation.Scope = listItem[IPFieldIds.PolicyAssociation_Scope] as string;
			policyAssociation.DefaultPolicyDefinitionConfigId = GetNullableGuidByLookupId(listItem, Guid.Empty, IPFieldIds.PolicyAssociation_DefaultPolicyDefinitionId, PolicyDefinitionsList, IPFieldInternalNames.PolicyDefinitionId);
			policyAssociation.AllowOverride = SPComplianceUtility.GetValueFromListItem<bool>(listItem[IPFieldIds.PolicyAssociation_AllowOverride]);
			object obj = listItem[IPFieldIds.PolicyDefinitionIds];
			policyAssociation.PolicyDefinitionConfigIds = GetPolicyDefinitionIdsFromMultiLookup((SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null));
			policyAssociation.AssociationType = SPComplianceUtility.GetEnumValueFromListItem<AssociationType>(listItem[IPFieldIds.PolicyAssociation_AssociationType] as string);
			policyAssociation.Source = SPComplianceUtility.GetEnumValueFromListItem<PolicySource>(listItem[IPFieldIds.Source] as string);
			policyAssociation.Workload = SPComplianceUtility.GetEnumValueFromListItem<Workload>(listItem[IPFieldIds.WorkLoad] as string);
			policyAssociation.Comment = listItem[IPFieldIds.Comment] as string;
			Guid? nullableGuidFromListItem = SPComplianceUtility.GetNullableGuidFromListItem(listItem[IPFieldIds.Version]);
			policyAssociation.Version = (nullableGuidFromListItem.HasValue ? ((PolicyVersion)nullableGuidFromListItem.GetValueOrDefault()) : null);
			policyAssociation.WhenAppliedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.LastApplied]);
			policyAssociation.PolicyApplyStatus = SPComplianceUtility.GetEnumValueFromListItem<PolicyApplyStatus>(listItem[IPFieldIds.Status] as string);
			policyAssociation.WhenCreatedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Created"]);
			policyAssociation.WhenChangedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Modified"]);
			policyAssociation.ResetChangeTracking();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorRetrievePolicyAssociation, policyAssociation.Identity), innerException);
		}
	}

	private void EnableTaskRecurrence(PolicyScenario? scenario = null)
	{
		using SPDarTaskStore taskStore = new SPDarTaskStore(PolicyStoreWeb);
		if (EnableTaskRecurrence(taskStore, "Common.TaskGenerator"))
		{
			EnqueueTaskGeneratorTask();
		}
		string taskType = ((!scenario.HasValue || scenario.Value != PolicyScenario.Dlp) ? "Common.Retention" : "Common.DLPApplication");
		EnableTaskRecurrence(taskStore, taskType);
	}

	private bool EnableTaskRecurrence(SPDarTaskStore taskStore, string taskType)
	{
		DarTaskAggregate darTaskAggregate = taskStore.FindDarTaskAggregate(taskType);
		if (darTaskAggregate == null)
		{
			ULS.SendTraceTag(6345737u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error when enabling TaskRecurrence: Unable to find Task Aggregate for TaskType: {0}", taskType);
			return false;
		}
		if ("Common.DLPApplication" == taskType && SPComplianceUtility.IsIPDlpOnSubstrateFlightEnabled(policyStoreWeb.Site))
		{
			SPSiteSubscription siteSubscription = PolicyStoreWeb.Site.SiteSubscription;
			SPSiteSubscriptionIdentifier val = null;
			if (siteSubscription != null)
			{
				val = siteSubscription.Id;
			}
			ULS.SendTraceTag(36726343u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping DLP task generation for tenant {0} migrated to Substrate", val);
			return false;
		}
		if (darTaskAggregate.RecurrenceType == RecurrenceType.None)
		{
			if (!SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(policyStoreWeb.Site) || darTaskAggregate.TaskType != "Common.Retention")
			{
				ULS.SendTraceTag(6345738u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Enabling Recurrence for TaskType : {0}", taskType);
				darTaskAggregate.RecurrenceType = RecurrenceType.Recurrent;
				taskStore.SaveDarTaskAggregate(darTaskAggregate);
				return true;
			}
			return false;
		}
		ULS.SendTraceTag(6345739u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Recurrence for TaskType : {0} is already enabled", taskType);
		return false;
	}

	private void EnqueueTaskGeneratorTask()
	{
		SPDarTaskFactory sPDarTaskFactory = new SPDarTaskFactory(PolicyStoreWeb.Site.ContentDatabase);
		DarTask darTask = sPDarTaskFactory.CreateTask("Common.TaskGenerator");
		if (darTask != null)
		{
			SPDarTaskQueue sPDarTaskQueue = new SPDarTaskQueue(PolicyStoreWeb.Site.ContentDatabase);
			darTask.MinTaskScheduleTime = DateTime.UtcNow;
			darTask.TenantId = InternalGetLocalOrganizationId();
			darTask.TaskSynchronizationOption = TaskSynchronizationOption.Serialize;
			darTask.TaskSynchronizationKey = "Common.TaskGenerator";
			sPDarTaskQueue.Enqueue(darTask);
			ULS.SendTraceTag(6345740u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Enqueued a Task Generator Task");
		}
		else
		{
			ULS.SendTraceTag(6345741u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error when Enqueueing a Task Generator Task: Task is null");
		}
	}

	private Guid[] GetPolicyDefinitionIdsFromMultiLookup(SPFieldLookupValueCollection value)
	{
		if (value == null)
		{
			return new Guid[0];
		}
		return ((IEnumerable<SPFieldLookupValue>)value).Select((SPFieldLookupValue lookupValue) => GetGuidByLookupId(lookupValue, PolicyDefinitionsList, IPFieldInternalNames.PolicyDefinitionId)).ToArray();
	}

	private SPFieldLookupValueCollection GetMultiLookupFromPolicyIds(IEnumerable<Guid> guids)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPFieldLookupValueCollection val = new SPFieldLookupValueCollection();
		if (guids != null)
		{
			((List<SPFieldLookupValue>)(object)val).AddRange(guids.Select((Func<Guid, SPFieldLookupValue>)((Guid guid) => new SPFieldLookupValue(((SPItem)GetPolicyDefinitionListItem(guid, ThrowIfNull: true)).ID, string.Empty))));
		}
		return val;
	}

	private void Validate(SPPolicyAssociation policyAssociation)
	{
		if (policyAssociation.DefaultPolicyDefinitionConfigId.HasValue && !policyAssociation.PolicyDefinitionConfigIds.Contains(policyAssociation.DefaultPolicyDefinitionConfigId.Value))
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_AssociationDefaultPolicyNotPresent));
		}
		if (!policyAssociation.AllowOverride)
		{
			if (!policyAssociation.DefaultPolicyDefinitionConfigId.HasValue)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_AssociationHasNoDefaultPolicy));
			}
			if (policyAssociation.PolicyDefinitionConfigIds.Count() != 1)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_AssociationWithNoOverrideHasMultiplePolicies));
			}
		}
		if (SPComplianceUtility.IsSPContainerId(policyAssociation.Scope))
		{
			policyAssociation.AssociationType = AssociationType.SPSiteCollection;
			SPContainerId sPContainerId = SPContainerId.Create(policyAssociation.Scope);
			if (sPContainerId.ContainerType != SPContainerType.Site)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_AssociationInvalidScope));
			}
			Validate(sPContainerId);
		}
		else
		{
			if (string.IsNullOrWhiteSpace(policyAssociation.Scope))
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_AssociationInvalidTemplate));
			}
			if (string.Compare(policyAssociation.Scope, "All", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				if (policyAssociation.Workload == Workload.SharePoint)
				{
					policyAssociation.AssociationType = AssociationType.SPSiteCollection;
				}
				else if (policyAssociation.Workload == Workload.OneDriveForBusiness)
				{
					policyAssociation.AssociationType = AssociationType.SPTemplate;
				}
			}
			else
			{
				policyAssociation.AssociationType = AssociationType.SPTemplate;
			}
		}
		foreach (Guid policyDefinitionConfigId in policyAssociation.PolicyDefinitionConfigIds)
		{
			SPPolicyDefinition sPPolicyDefinition = GetPolicyDefinition(policyDefinitionConfigId, throwIfNull: false) as SPPolicyDefinition;
			if (sPPolicyDefinition == null)
			{
				throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorRetrievePolicyDefinition, policyDefinitionConfigId));
			}
		}
		SPListItem policyAssociationListItemForScope = GetPolicyAssociationListItemForScope(policyAssociation.Scope);
		if (policyAssociationListItemForScope != null && SPComplianceUtility.GetGuidFromListItem(policyAssociationListItemForScope[IPFieldIds.PolicyAssociationId]) != policyAssociation.Identity && SPComplianceUtility.GetEnumValueFromListItem<Workload>(policyAssociationListItemForScope[IPFieldIds.WorkLoad]) == policyAssociation.Workload)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_AssociationDuplicateScope));
		}
	}

	private SPListItem GetPolicyAssociationListItem(Guid id, bool ThrowIfNull = false)
	{
		SPListItem listItem = GetListItem(PolicyAssociationsList, IPFieldIds.PolicyAssociationId, id.ToString());
		if (ThrowIfNull && listItem == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyAssociationNotFound, id));
		}
		return listItem;
	}

	private SPListItem GetPolicyAssociationListItem(int id, bool ThrowIfNull = false)
	{
		SPListItem itemById = PolicyAssociationsList.GetItemById(id);
		if (ThrowIfNull && itemById == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyAssociationNotFound, id));
		}
		return itemById;
	}

	private SPListItem GetPolicyAssociationListItemForScope(string containerId)
	{
		return GetListItem(PolicyAssociationsList, IPFieldIds.PolicyAssociation_Scope, containerId);
	}

	private SPListItemCollection GetPolicyAssociationListItemsForScope(string scope)
	{
		return GetListItems(PolicyAssociationsList, IPFieldIds.PolicyAssociation_Scope, scope);
	}

	private SPPolicyAssociation GetPolicyAssociation(SPListItem listItem)
	{
		SPPolicyAssociation sPPolicyAssociation = new SPPolicyAssociation();
		FillFromListItem(listItem, sPPolicyAssociation);
		return sPPolicyAssociation;
	}

	private List<SPPolicyAssociation> GetPolicyAssociations(SPListItemCollection items)
	{
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			List<SPPolicyAssociation> list = new List<SPPolicyAssociation>();
			for (int i = 0; i < ((SPBaseCollection)items).Count; i++)
			{
				SPPolicyAssociation sPPolicyAssociation = new SPPolicyAssociation();
				FillFromListItem(items[i], sPPolicyAssociation);
				list.Add(sPPolicyAssociation);
			}
			return list;
		}
		return null;
	}

	public SPList GetPolicyEventList()
	{
		return PolicyEventList;
	}

	public void UpdatePolicyEvent(SPPolicyEvent policyEvent)
	{
		if (policyEvent == null)
		{
			throw new ArgumentNullException("policyEvent");
		}
		SPListItem val = GetPolicyEventListItem(policyEvent.Id, ThrowIfNull: false);
		if (val == null)
		{
			val = PolicyEventList.AddItem();
		}
		FillListItem(val, policyEvent);
		((SPItem)val).Update();
	}

	public SPPolicyEvent GetPolicyEvent(Guid id, bool throwIfNull = true)
	{
		SPListItem val = null;
		val = GetPolicyEventListItem(id, throwIfNull);
		if (val == null)
		{
			return null;
		}
		SPPolicyEvent sPPolicyEvent = new SPPolicyEvent();
		FillFromListItem(val, sPPolicyEvent);
		return sPPolicyEvent;
	}

	public SPPolicyEvent GetPolicyEvent(Guid id)
	{
		if (id == Guid.Empty)
		{
			return null;
		}
		return GetPolicyEvent(id, throwIfNull: false);
	}

	public void DeletePolicyEvent(Guid eventId)
	{
		SPListItem policyEventListItem = GetPolicyEventListItem(eventId);
		try
		{
			((SPItem)policyEventListItem).Delete();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorDeletePolicyEvent), innerException);
		}
	}

	public List<SPPolicyEvent> GetPolicyEvents(DateTime startDate, DateTime endDate)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		List<SPPolicyEvent> list = new List<SPPolicyEvent>();
		if (startDate > endDate)
		{
			throw new InvalidOperationException("startDate should be less than or equal to endDate");
		}
		SPListItemCollection policyEventListItems = GetPolicyEventListItems(startDate, endDate);
		if (policyEventListItems != null && ((SPBaseCollection)policyEventListItems).Count > 0)
		{
			foreach (SPListItem item in (SPBaseCollection)policyEventListItems)
			{
				SPListItem listItem = item;
				SPPolicyEvent sPPolicyEvent = CreatePolicyEvent();
				FillFromListItem(listItem, sPPolicyEvent);
				list.Add(sPPolicyEvent);
			}
		}
		return list;
	}

	public List<SPPolicyEvent> GetPolicyEvents(Workload workLoad, EventStatus eventStatus)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		List<SPPolicyEvent> list = new List<SPPolicyEvent>();
		SPListItemCollection policyEventListItems = GetPolicyEventListItems(workLoad, eventStatus);
		if (policyEventListItems != null && ((SPBaseCollection)policyEventListItems).Count > 0)
		{
			foreach (SPListItem item in (SPBaseCollection)policyEventListItems)
			{
				SPListItem listItem = item;
				SPPolicyEvent sPPolicyEvent = CreatePolicyEvent();
				FillFromListItem(listItem, sPPolicyEvent);
				list.Add(sPPolicyEvent);
			}
		}
		return list;
	}

	public static SPPolicyEvent CreatePolicyEvent()
	{
		return new SPPolicyEvent();
	}

	private void FillListItem(SPListItem listItem, SPPolicyEvent policyEvent)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyEvent == null)
		{
			throw new SPPerObjectPolicyException("policyEvent cannot be null");
		}
		if (policyEvent.Id == Guid.Empty)
		{
			policyEvent.Id = Guid.NewGuid();
		}
		if (policyEvent.WhenCreatedUTC == DateTime.MinValue)
		{
			policyEvent.WhenCreatedUTC = DateTime.UtcNow;
		}
		if (policyEvent.WhenChangedUTC == DateTime.MinValue)
		{
			policyEvent.WhenChangedUTC = DateTime.UtcNow;
		}
		((SPItem)listItem)["Created"] = policyEvent.WhenCreatedUTC;
		((SPItem)listItem)["Modified"] = policyEvent.WhenChangedUTC;
		listItem[IPFieldIds.PolicyEvent_EventId] = policyEvent.Id.ToString();
		listItem[IPFieldIds.PolicyEvent_PolicyVersion] = policyEvent.PolicyVersion.ToString();
		listItem[IPFieldIds.PolicyEvent_EventName] = policyEvent.Name;
		if (policyEvent.AssetIdContentQuery != null && policyEvent.AssetIdContentQuery.Keys.Count > 0)
		{
			listItem[IPFieldIds.PolicyEvent_EventAssetIdQuery] = JsonUtils.Serialize(policyEvent.AssetIdContentQuery);
		}
		if (policyEvent.EventTags != null)
		{
			listItem[IPFieldIds.PolicyEvent_EventTag] = string.Join(";", policyEvent.EventTags);
		}
		_ = policyEvent.EventTypeId;
		if (policyEvent.EventTypeId != Guid.Empty)
		{
			listItem[IPFieldIds.PolicyEvent_EventTypeId] = policyEvent.EventTypeId.ToString();
		}
		listItem[IPFieldIds.PolicyEvent_EventTime] = policyEvent.EventDateTime;
		listItem[IPFieldIds.WorkLoad] = policyEvent.Workload;
		string value = Convert.ToString(listItem[IPFieldIds.PolicyEvent_EventStatusData]);
		if (string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(policyEvent.StatusData))
		{
			listItem[IPFieldIds.PolicyEvent_EventStatusData] = policyEvent.StatusData;
		}
		if (listItem[IPFieldIds.PolicyEvent_EventStatusType] == null || policyEvent.EventStatus != EventStatus.Pending)
		{
			listItem[IPFieldIds.PolicyEvent_EventStatusType] = policyEvent.EventStatus.ToString();
		}
	}

	private void FillFromListItem(SPListItem listItem, SPPolicyEvent policyEvent)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyEvent == null)
		{
			throw new SPPerObjectPolicyException("policyEvent cannot be null");
		}
		try
		{
			policyEvent.WhenCreatedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Created"]);
			policyEvent.WhenChangedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Modified"]);
			policyEvent.Id = SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyEvent_EventId]);
			policyEvent.Name = listItem[IPFieldIds.PolicyEvent_EventName] as string;
			if (listItem[IPFieldIds.PolicyEvent_EventAssetIdQuery] != null)
			{
				policyEvent.AssetIdContentQuery = JsonUtils.Deserialize<Dictionary<Workload, string>>(listItem[IPFieldIds.PolicyEvent_EventAssetIdQuery].ToString());
			}
			if (listItem[IPFieldIds.PolicyEvent_EventTag] != null)
			{
				policyEvent.EventTags = Convert.ToString(listItem[IPFieldIds.PolicyEvent_EventTag]).Split(';');
			}
			if (listItem[IPFieldIds.PolicyEvent_EventTypeId] != null)
			{
				policyEvent.EventTypeId = SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyEvent_EventId]);
			}
			policyEvent.PolicyVersion = SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyEvent_PolicyVersion]);
			policyEvent.EventDateTime = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.PolicyEvent_EventTime]);
			policyEvent.Workload = SPComplianceUtility.GetEnumValueFromListItem<Workload>(listItem[IPFieldIds.WorkLoad] as string);
			policyEvent.StatusData = listItem[IPFieldIds.PolicyEvent_EventStatusData] as string;
			policyEvent.EventStatus = SPComplianceUtility.GetEnumValueFromListItem<EventStatus>(listItem[IPFieldIds.PolicyEvent_EventStatusType] as string);
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorRetrievePolicyEvent, policyEvent.Id), innerException);
		}
	}

	private SPListItem GetPolicyEventListItem(Guid id, bool ThrowIfNull = true)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SPListItem listItem = SPComplianceUtility.GetListItem(PolicyEventList, IPFieldIds.PolicyEvent_EventId, id.ToString());
		if (ThrowIfNull && listItem == null)
		{
			throw new SPException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyEventNotFound, id));
		}
		return listItem;
	}

	private SPListItemCollection GetPolicyEventListItems(DateTime startDate, DateTime endDate)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n <And>\r\n <Geq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value IncludeTimeValue='TRUE' Type='DateTime'>{1}</Value>\r\n </Geq>\r\n <Leq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value IncludeTimeValue ='TRUE' Type ='DateTime'>{2}</Value>\r\n </Leq>\r\n </And>\r\n</Where>", new object[3]
		{
			"Created".ToString(),
			SPUtility.CreateISO8601DateTimeFromSystemDateTime(startDate),
			SPUtility.CreateISO8601DateTimeFromSystemDateTime(endDate)
		});
		SPListItemCollection items = PolicyEventList.GetItems(val);
		if (items != null && ((SPBaseCollection)items).Count > 0)
		{
			return items;
		}
		return null;
	}

	private SPListItemCollection GetPolicyEventListItems(Workload workLoad, EventStatus eventStatus)
	{
		return GetListItems(PolicyEventList, IPFieldIds.WorkLoad, workLoad.ToString(), IPFieldIds.PolicyEvent_EventStatusType, eventStatus.ToString());
	}

	public static SPPolicyRule CreatePolicyRule()
	{
		return new SPPolicyRule();
	}

	public void UpdatePolicyRule(SPPolicyRule policyRule)
	{
		if (policyRule == null)
		{
			throw new SPPerObjectPolicyException("policyRule is null");
		}
		try
		{
			bool flag = true;
			Validate(policyRule);
			SPListItem val = null;
			val = GetPolicyRuleListItem(policyRule.Identity);
			if (val == null)
			{
				val = PolicyRulesList.Items.Add();
				flag = false;
			}
			if (policyRule.Scenario == PolicyScenario.ComplianceTag && PolicyStoreWeb.Site.SiteSubscription != null && SPComplianceUtility.IsTagBasedReviewRule(policyRule, out var tagName, out var tagReviewerEmail))
			{
				SPComplianceUtility.EnsureTenantReviewBasedTagBasedPolicy(PolicyStoreWeb.Site);
				SPComplianceUtility.EnsureReviewCenter(PolicyStoreWeb.Site, tagName, tagReviewerEmail);
			}
			if (flag && policyRule.Scenario == PolicyScenario.ComplianceTag)
			{
				if (policyRule.Mode == Mode.PendingDeletion)
				{
					RemoveComplianceTag(policyRule);
				}
				else
				{
					SPPolicyRule policyRule2 = GetPolicyRule(val);
					UpdateComplianceTag(policyRule2, policyRule);
				}
			}
			FillListItem(val, policyRule);
			DoAudit(val, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyRule), (policyRule.ObjectState == ChangeType.Add) ? Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Create) : Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Update), policyRule.Identity, string.Empty);
			((SPItem)val).Update();
			ULS.SendTraceTag(5284505u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Updated Policy Rule with Id: {0}", policyRule.Identity);
		}
		catch (Exception ex)
		{
			if (ex is SPPerObjectPolicyException)
			{
				throw;
			}
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorUpdatePolicyRule, policyRule.Identity), ex);
		}
	}

	public SPPolicyRule GetPolicyRule(Guid policyRuleId, bool throwIfNull = true)
	{
		SPListItem policyRuleListItem = GetPolicyRuleListItem(policyRuleId, throwIfNull);
		if (policyRuleListItem == null)
		{
			return null;
		}
		return GetPolicyRule(policyRuleListItem);
	}

	public List<SPPolicyRule> GetPolicyRules(Guid policyDefinitionId)
	{
		return GetRulesForPolicyDefinition(policyDefinitionId);
	}

	private List<SPPolicyRule> GetRulesForPolicyDefinition(Guid policyDefinitionId, string name = null)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		SPListItem policyDefinitionListItem = GetPolicyDefinitionListItem(policyDefinitionId);
		if (policyDefinitionListItem == null)
		{
			return null;
		}
		SPListItemCollection lookupListItems = GetLookupListItems(PolicyRulesList, IPFieldIds.RulePolicyDefinition, ((SPItem)policyDefinitionListItem).ID);
		if (lookupListItems != null && ((SPBaseCollection)lookupListItems).Count > 0)
		{
			List<SPPolicyRule> list = new List<SPPolicyRule>();
			{
				foreach (SPListItem item in (SPBaseCollection)lookupListItems)
				{
					SPListItem listItem = item;
					SPPolicyRule policyRule = GetPolicyRule(listItem, policyDefinitionId);
					if (policyRule != null && (name == null || (name != null && name.Equals(policyRule.Name, StringComparison.OrdinalIgnoreCase))))
					{
						list.Add(policyRule);
					}
				}
				return list;
			}
		}
		return null;
	}

	public SPPolicyRule GetPolicyRule(int listItemId)
	{
		return GetPolicyRule(listItemId, null);
	}

	public SPPolicyRule GetPolicyRule(int listItemId, SPPolicyDefinition parent)
	{
		return GetPolicyRule(GetPolicyRuleListItem(listItemId, ThrowIfNull: true), parent);
	}

	public void DeletePolicyRule(Guid policyRuleId)
	{
		SPListItem policyRuleListItem = GetPolicyRuleListItem(policyRuleId, ThrowIfNull: true);
		DoAudit(policyRuleListItem, Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditObject_PolicyRule), Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.IP_AuditOperation_Delete), policyRuleId, string.Empty);
		try
		{
			if (SPComplianceUtility.GetEnumValueFromListItem<PolicyScenario>(policyRuleListItem[IPFieldIds.Scenario] as string) == PolicyScenario.ComplianceTag)
			{
				RemoveComplianceTag(policyRuleListItem);
			}
			((SPItem)policyRuleListItem).Delete();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorDeletePolicyRule), innerException);
		}
	}

	private void RemoveComplianceTag(SPListItem listItem)
	{
		SPPolicyRule policyRule = GetPolicyRule(listItem);
		RemoveComplianceTag(policyRule);
	}

	private void RemoveComplianceTag(SPPolicyRule TagRule)
	{
		//IL_00e5: Expected O, but got Unknown
		SPComplianceTag sPComplianceTag = SPComplianceUtility.ConvertComplianceTagRuleToSPTag(TagRule);
		SPSiteSubscription siteSubscription = PolicyStoreWeb.Site.SiteSubscription;
		if (sPComplianceTag == null || siteSubscription == null)
		{
			return;
		}
		string tagName = sPComplianceTag.TagName;
		Dictionary<SPContentDatabase, string> dictionary = new Dictionary<SPContentDatabase, string>();
		ULS.SendTraceTag(19198307u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start   remove  tag {0} From Tenant {1} ", tagName, siteSubscription.Id);
		siteSubscription.MarkComplianceTagForRemove(tagName, ref dictionary);
		if (dictionary.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		foreach (SPContentDatabase key in dictionary.Keys)
		{
			ULS.SendTraceTag(19198336u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Retry  remove  tag {0} Tenant {1} on DB {2} ", tagName, siteSubscription.Id, ((SPPersistedObject)key).Name);
			try
			{
				siteSubscription.MarkComplianceTagForRemoveOnDB(key, tagName);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				text = ((Exception)(object)ex2).Message;
				stringBuilder.Append(((SPPersistedObject)key).Name + ':' + text + ';');
			}
		}
		if (stringBuilder.Length > 0)
		{
			ULS.SendTraceTag(19198337u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "failed   remove  tag {0} Tenant {1} with error {2} ", tagName, siteSubscription.Id, stringBuilder.ToString());
		}
	}

	private void UpdateComplianceTag(SPPolicyRule oldTagRule, SPPolicyRule newTagRule)
	{
		//IL_0134: Expected O, but got Unknown
		SPComplianceTag sPComplianceTag = SPComplianceUtility.ConvertComplianceTagRuleToSPTag(oldTagRule);
		SPComplianceTag sPComplianceTag2 = SPComplianceUtility.ConvertComplianceTagRuleToSPTag(newTagRule);
		if (sPComplianceTag == null || sPComplianceTag2 == null || (sPComplianceTag.BlockDelete == sPComplianceTag2.BlockDelete && sPComplianceTag.BlockEdit == sPComplianceTag2.BlockEdit))
		{
			return;
		}
		int num = 0;
		if (sPComplianceTag2.BlockDelete)
		{
			num = (int)((long)num | 1L);
		}
		if (sPComplianceTag2.BlockEdit)
		{
			num = (int)((long)num | 4L);
		}
		SPSiteSubscription siteSubscription = PolicyStoreWeb.Site.SiteSubscription;
		if (siteSubscription == null)
		{
			return;
		}
		string tagName = sPComplianceTag2.TagName;
		Dictionary<SPContentDatabase, string> dictionary = new Dictionary<SPContentDatabase, string>();
		ULS.SendTraceTag(25298210u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start update tag {0} from tenant {1} ", tagName, siteSubscription.Id);
		siteSubscription.MarkComplianceTagForUpdate(tagName, num, ref dictionary);
		if (dictionary.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		foreach (SPContentDatabase key in dictionary.Keys)
		{
			ULS.SendTraceTag(25298211u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Retry update tag {0} on tenant {1} on DB {2} ", tagName, siteSubscription.Id, ((SPPersistedObject)key).Name);
			try
			{
				siteSubscription.MarkComplianceTagForUpdateOnDB(key, tagName, num);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				text = ((Exception)(object)ex2).Message;
				stringBuilder.Append(((SPPersistedObject)key).Name + ':' + text + ';');
			}
		}
		if (stringBuilder.Length <= 0)
		{
			return;
		}
		ULS.SendTraceTag(25298240u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to update  tag {0} on tenant {1} with error {2} ", tagName, siteSubscription.Id, stringBuilder.ToString());
		throw new SPPerObjectPolicyException(stringBuilder.ToString());
	}

	private void FillListItem(SPListItem listItem, SPPolicyRule policyRule)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyRule == null)
		{
			throw new SPPerObjectPolicyException("policyRule cannot be null");
		}
		if (policyRule.Identity == Guid.Empty)
		{
			policyRule.Identity = Guid.NewGuid();
		}
		if (!policyRule.Rule.WhenChangedUtc.HasValue)
		{
			policyRule.Rule.WhenChangedUtc = DateTime.UtcNow;
		}
		listItem[IPFieldIds.RuleId] = policyRule.Identity.ToString();
		listItem[IPFieldIds.RuleName] = policyRule.Name;
		listItem[IPFieldIds.RuleDescription] = policyRule.Description;
		listItem[IPFieldIds.RuleContent] = policyRule.RuleBlob;
		listItem[IPFieldIds.RulePolicyDefinition] = GetLookupIdByGuid(policyRule.PolicyDefinitionConfigId, PolicyDefinitionsList, IPFieldIds.PolicyDefinitionId);
		listItem[IPFieldIds.RulePriority] = policyRule.Priority;
		listItem[IPFieldIds.Scenario] = policyRule.Scenario;
		listItem[IPFieldIds.Mode] = policyRule.Mode;
		listItem[IPFieldIds.Source] = policyRule.Source;
		listItem[IPFieldIds.WorkLoad] = policyRule.Workload;
		listItem[IPFieldIds.Comment] = policyRule.Comment;
		listItem[IPFieldIds.Version] = ((Guid)policyRule.Version/*cast due to .constrained prefix*/).ToString();
		listItem[IPFieldIds.Enabled] = policyRule.Enabled;
		listItem[IPFieldIds.CreatedBy] = policyRule.CreatedBy;
		listItem[IPFieldIds.LastModifiedBy] = policyRule.LastModifiedBy;
		((SPItem)listItem)["Created"] = policyRule.WhenCreatedUTC;
		((SPItem)listItem)["Modified"] = policyRule.WhenChangedUTC;
	}

	private void FillFromListItem(SPListItem listItem, SPPolicyRule policyRule, Guid parentpolicyId)
	{
		if (listItem == null)
		{
			throw new SPPerObjectPolicyException("listItem cannot be null");
		}
		if (policyRule == null)
		{
			throw new SPPerObjectPolicyException("policyRule cannot be null");
		}
		try
		{
			policyRule.Identity = SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.RuleId]);
			policyRule.Name = listItem[IPFieldIds.RuleName] as string;
			policyRule.Description = listItem[IPFieldIds.RuleDescription] as string;
			policyRule.RuleBlob = listItem[IPFieldIds.RuleContent] as string;
			policyRule.PolicyDefinitionConfigId = ((parentpolicyId != Guid.Empty) ? parentpolicyId : GetGuidByLookupId(listItem, IPFieldIds.RulePolicyId, IPFieldIds.RulePolicyDefinition, PolicyDefinitionsList, IPFieldInternalNames.PolicyDefinitionId));
			policyRule.Priority = SPComplianceUtility.GetValueFromListItem<int>(listItem[IPFieldIds.RulePriority]);
			policyRule.Scenario = SPComplianceUtility.GetEnumValueFromListItem<PolicyScenario>(listItem[IPFieldIds.Scenario] as string);
			policyRule.Mode = SPComplianceUtility.GetEnumValueFromListItem<Mode>(listItem[IPFieldIds.Mode] as string);
			policyRule.Source = SPComplianceUtility.GetEnumValueFromListItem<PolicySource>(listItem[IPFieldIds.Source] as string);
			policyRule.Workload = SPComplianceUtility.GetEnumValueFromListItem<Workload>(listItem[IPFieldIds.WorkLoad] as string);
			policyRule.Comment = listItem[IPFieldIds.Comment] as string;
			Guid? nullableGuidFromListItem = SPComplianceUtility.GetNullableGuidFromListItem(listItem[IPFieldIds.Version]);
			policyRule.Version = (nullableGuidFromListItem.HasValue ? ((PolicyVersion)nullableGuidFromListItem.GetValueOrDefault()) : null);
			policyRule.Enabled = SPComplianceUtility.GetValueFromListItem<bool>(listItem[IPFieldIds.Enabled]);
			policyRule.CreatedBy = listItem[IPFieldIds.CreatedBy] as string;
			policyRule.LastModifiedBy = listItem[IPFieldIds.LastModifiedBy] as string;
			policyRule.WhenCreatedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Created"]);
			policyRule.WhenChangedUTC = SPComplianceUtility.GetValueFromListItem<DateTime>(((SPItem)listItem)["Modified"]);
			policyRule.ResetChangeTracking();
		}
		catch (Exception innerException)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyRuleNotFound, policyRule.Identity), innerException);
		}
	}

	private static void Validate(SPPolicyRule policyRule)
	{
		if (policyRule.Rule == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_RuleEmpty));
		}
		if (policyRule.PolicyDefinitionConfigId == Guid.Empty)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_RulePolicyDefinitionIdEmpty));
		}
	}

	private SPListItem GetPolicyRuleListItem(Guid id, bool ThrowIfNull = false)
	{
		SPListItem listItem = GetListItem(PolicyRulesList, IPFieldIds.RuleId, id.ToString());
		if (ThrowIfNull && listItem == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyRuleNotFound, id));
		}
		return listItem;
	}

	private SPListItem GetPolicyRuleListItem(int id, bool ThrowIfNull = false)
	{
		SPListItem itemById = PolicyRulesList.GetItemById(id);
		if (ThrowIfNull && itemById == null)
		{
			throw new SPPerObjectPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyRuleNotFound, id));
		}
		return itemById;
	}

	private SPPolicyRule GetPolicyRule(SPListItem listItem, SPPolicyDefinition parent = null)
	{
		Guid parentPolicyId = Guid.Empty;
		if (parent != null)
		{
			parentPolicyId = parent.Identity;
		}
		return GetPolicyRule(listItem, parentPolicyId);
	}

	private SPPolicyRule GetPolicyRule(SPListItem listItem, Guid parentPolicyId)
	{
		SPPolicyRule sPPolicyRule = new SPPolicyRule();
		FillFromListItem(listItem, sPPolicyRule, parentPolicyId);
		return sPPolicyRule;
	}

	public void UpdateTenantPolicyConfig(TenantPolicyConfig tenantPolicyConfig)
	{
		if (tenantPolicyConfig == null)
		{
			throw new SPPolicyException("tenantPolicyConfig: null value");
		}
		string text = tenantPolicyConfig.ObjectToString();
		try
		{
			string text2 = policyStoreWeb.AllProperties[SPComplianceConstants.TenantPolicyConfigProperty] as string;
			policyStoreWeb.SetProperty((object)SPComplianceConstants.TenantPolicyConfigProperty, (object)text);
			policyStoreWeb.Update();
			ULS.SendTraceTag(8737540u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Set Policy Config from {0} to {1} for policy store {2}", text2 ?? "(Empty)", text, policyStoreWeb.Url);
		}
		catch (Exception innerException)
		{
			throw new SPPolicyException(Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_ErrorUpdatePolicyConfig, text), innerException);
		}
	}

	internal bool HasCascadeSPPolicyChange(PolicyScenario scenario, int timeWindowInSeconds)
	{
		if (timeWindowInSeconds <= 0)
		{
			throw new ArgumentException("timeWindowInSeconds");
		}
		DateTime dateTime = DateTime.UtcNow.AddSeconds(-timeWindowInSeconds);
		IEnumerable<SPPolicyDefinition> enumerable = GetPolicyDefinitions(scenario) ?? Enumerable.Empty<SPPolicyDefinition>();
		foreach (SPPolicyDefinition item in enumerable)
		{
			if (!IsPolicySharePointRelated(item))
			{
				continue;
			}
			if (item.WhenChangedUTC.HasValue && item.WhenChangedUTC.Value >= dateTime)
			{
				ULS.SendTraceTag(18474895u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy {0} of scenario {1} was changed on {2}.", item.Identity, scenario, item.WhenChangedUTC.Value.ToString("o", CultureInfo.InvariantCulture));
				return true;
			}
			IEnumerable<SPPolicyRule> enumerable2 = GetPolicyRules(item.Identity) ?? Enumerable.Empty<SPPolicyRule>();
			foreach (SPPolicyRule item2 in enumerable2)
			{
				if (item2.WhenChangedUTC.HasValue && item2.WhenChangedUTC.Value >= dateTime)
				{
					ULS.SendTraceTag(18474896u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy rule {0} of scenario {1} was changed on {2}.", item2.Identity, scenario, item2.WhenChangedUTC.Value.ToString("o", CultureInfo.InvariantCulture));
					return true;
				}
			}
			foreach (PolicyBindingConfig item3 in GetBindingsForPolicyDefinition(item.Identity))
			{
				if (item3.WhenChangedUTC.HasValue && item3.WhenChangedUTC.Value >= dateTime)
				{
					ULS.SendTraceTag(18474897u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy binding {0} of scenario {1} was changed on {2}.", item3.Identity, scenario, item3.WhenChangedUTC.Value.ToString("o", CultureInfo.InvariantCulture));
					return true;
				}
			}
		}
		return false;
	}

	private bool IsPolicySharePointRelated(SPPolicyDefinition policyDefinition)
	{
		Workload workload = Workload.SharePoint | Workload.OneDriveForBusiness | Workload.SharePointOnPremises | Workload.ModernGroup;
		if ((policyDefinition.Workload & workload) != Workload.None)
		{
			return true;
		}
		IEnumerable<SPPolicyRule> enumerable = GetPolicyRules(policyDefinition.Identity) ?? Enumerable.Empty<SPPolicyRule>();
		foreach (SPPolicyRule item in enumerable)
		{
			if ((item.Workload & workload) != Workload.None)
			{
				return true;
			}
		}
		return false;
	}

	protected override string InternalGetLocalOrganizationId()
	{
		return SPComplianceUtility.GetTenantIdAsString(policyStoreWeb.Site);
	}

	protected override T InternalNewBlankConfigInstance<T>()
	{
		if (typeof(T) == typeof(PolicyDefinitionConfig))
		{
			SPPolicyDefinition sPPolicyDefinition = CreatePolicyDefinition();
			sPPolicyDefinition.Source = ((!IsSPOOrHybrid()) ? PolicySource.Local : PolicySource.Central);
			return sPPolicyDefinition as T;
		}
		if (typeof(T) == typeof(PolicyBindingConfig))
		{
			SPPolicyBinding sPPolicyBinding = CreatePolicyBinding();
			sPPolicyBinding.Source = ((!IsSPOOrHybrid()) ? PolicySource.Local : PolicySource.Central);
			return sPPolicyBinding as T;
		}
		if (typeof(T) == typeof(PolicyAssociationConfig))
		{
			SPPolicyAssociation sPPolicyAssociation = CreatePolicyAssociation();
			sPPolicyAssociation.Source = ((!IsSPOOrHybrid()) ? PolicySource.Local : PolicySource.Central);
			return sPPolicyAssociation as T;
		}
		if (typeof(T) == typeof(PolicyRuleConfig))
		{
			SPPolicyRule sPPolicyRule = CreatePolicyRule();
			sPPolicyRule.Source = ((!IsSPOOrHybrid()) ? PolicySource.Local : PolicySource.Central);
			sPPolicyRule.RuleBlob = "<rule name=\"\" id=\"41759FF1-4991-41DD-9598-4F1ADCF485F1\"><version requiredMinVersion=\"1.0.0.0\"><condition><textQueryMatch property=\"QueryProperty\" type=\"System.String\"><value>blank</value></textQueryMatch></condition></version></rule>";
			return sPPolicyRule as T;
		}
		if (typeof(T) == typeof(PolicyBindingSetConfig))
		{
			return base.InternalNewBlankConfigInstance<T>();
		}
		throw new SPPermanentPolicyException("Invalid Type for this method");
	}

	protected override T InternalFindByIdentity<T>(Guid identity, PolicyScenario? scenario)
	{
		if (scenario.HasValue && scenario.Value == PolicyScenario.Event)
		{
			SPPolicyEvent policyEvent = GetPolicyEvent(identity);
			if (policyEvent == null)
			{
				ULS.SendTraceTag(22930259u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[InternalFindByIdentity]: There is no event with Id: {0}.", identity.ToString());
				return null;
			}
			return policyEvent.ToPolicyConfig() as T;
		}
		return InternalFindByIdentity<T>(identity);
	}

	protected override T InternalFindByIdentity<T>(Guid identity)
	{
		if (typeof(T) == typeof(PolicyDefinitionConfig))
		{
			return GetPolicyDefinition(identity, throwIfNull: false) as T;
		}
		if (typeof(T) == typeof(PolicyBindingConfig))
		{
			return GetPolicyBinding(identity, throwIfNull: false) as T;
		}
		if (typeof(T) == typeof(PolicyAssociationConfig))
		{
			return GetPolicyAssociation(identity, throwIfNull: false) as T;
		}
		if (typeof(T) == typeof(PolicyRuleConfig))
		{
			return GetPolicyRule(identity, throwIfNull: false) as T;
		}
		throw new SPPermanentPolicyException("Invalid Type for this method");
	}

	protected override IEnumerable<T> InternalFindByName<T>(string name, PolicyScenario? policyScenario = null)
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(PolicyDefinitionConfig))
		{
			PolicySource source = ((!IsSPOOrHybrid()) ? PolicySource.Local : PolicySource.Central);
			if (name == "*")
			{
				if (!policyScenario.HasValue)
				{
					return GetPolicyDefinitions(source) as IEnumerable<T>;
				}
				return GetPolicyDefinitions(policyScenario.Value, source) as IEnumerable<T>;
			}
			if (!policyScenario.HasValue)
			{
				return GetPolicyDefinitions(source, name) as IEnumerable<T>;
			}
			return GetPolicyDefinitions(policyScenario.Value, source, name) as IEnumerable<T>;
		}
		if (typeFromHandle == typeof(PolicyAssociationConfig))
		{
			if (name != "*")
			{
				throw new SPPermanentPolicyException("Wild card search other than * is not supported for Association");
			}
			return null;
		}
		throw new SPPermanentPolicyException("Invalid Type for this method");
	}

	protected override IEnumerable<T> InternalFindByPolicyDefinitionConfigId<T>(Guid policyDefinitionConfigId)
	{
		if (typeof(T) == typeof(PolicyBindingConfig))
		{
			return GetBindingsForPolicyDefinition(policyDefinitionConfigId) as IEnumerable<T>;
		}
		if (typeof(T) == typeof(PolicyRuleConfig))
		{
			return GetRulesForPolicyDefinition(policyDefinitionConfigId) as IEnumerable<T>;
		}
		if (typeof(T) == typeof(PolicyDefinitionConfig))
		{
			List<T> list = new List<T>();
			list.Add(GetPolicyDefinition(policyDefinitionConfigId) as T);
			return list;
		}
		if (typeof(T) == typeof(PolicyBindingSetConfig))
		{
			return base.InternalFindByPolicyDefinitionConfigId<T>(policyDefinitionConfigId);
		}
		throw new SPPermanentPolicyException("Invalid Type for this method");
	}

	protected override IEnumerable<T> InternalFindByNameAndPolicyDefinitionConfigId<T>(string name, Guid policyDefinitionConfigId)
	{
		if (typeof(T) != typeof(PolicyRuleConfig))
		{
			throw new SPPermanentPolicyException("Invalid Type for this method");
		}
		return GetRulesForPolicyDefinition(policyDefinitionConfigId, name) as IEnumerable<T>;
	}

	protected override IEnumerable<PolicyBindingConfig> InternalFindPolicyBindingConfigsByScopes(IEnumerable<string> scopes)
	{
		return GetBindingsForScopes(scopes);
	}

	protected override Dictionary<int, IEnumerable<PolicyBindingConfig>> InternalFindPolicyBindingConfigsByContainer(ComplianceItemContainer itemContainer)
	{
		return GetBindingsForContainer(itemContainer);
	}

	protected override PolicyAssociationConfig InternalFindPolicyAssociationConfigByContainer(ComplianceItemContainer itemContainer)
	{
		return GetAssociationForContainer(itemContainer);
	}

	protected override PolicyAssociationConfig InternalFindPolicyAssociationConfigByScope(string scope)
	{
		return GetAssociationForContainer(scope);
	}

	protected override void InternalSave(PolicyConfigBase instance)
	{
		//IL_0331: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "SPPolicyStore InternalSave[PolicyStore:{0},PolicyConfigInstance:{1},Type:{2}]", new object[3]
		{
			policyStoreWeb.Url,
			instance.Identity,
			instance.GetType().Name
		}), TaggingUtilities.ReserveTag(9241600u), TaggingUtilities.ReserveTag(9241601u), TaggingUtilities.ReserveTag(9241602u), (SPLogType)1);
		try
		{
			Guid? tenantId = SPComplianceUtility.GetTenantId(policyStoreWeb.Site);
			if (tenantId.HasValue)
			{
				sPReliabilityMonitor.SiteSubscriptionId = tenantId.Value;
			}
			if (instance == null)
			{
				throw new SPPerObjectPolicyException("instance cannot be null");
			}
			if (instance.GetType() == typeof(SPPolicyDefinition))
			{
				SPPolicyDefinition sPPolicyDefinition = instance as SPPolicyDefinition;
				if (sPPolicyDefinition.Scenario == PolicyScenario.Event)
				{
					SPPolicyEvent policyEvent = SPPolicyEvent.FromPolicyConfig(sPPolicyDefinition);
					UpdatePolicyEvent(policyEvent);
				}
				else
				{
					UpdatePolicyDefinition(instance as SPPolicyDefinition);
				}
			}
			else if (instance.GetType() == typeof(SPPolicyBinding))
			{
				UpdatePolicyBinding(instance as SPPolicyBinding);
			}
			else if (instance.GetType() == typeof(SPPolicyAssociation))
			{
				UpdatePolicyAssociation(instance as SPPolicyAssociation);
			}
			else if (instance.GetType() == typeof(SPPolicyRule))
			{
				UpdatePolicyRule(instance as SPPolicyRule);
			}
			else if (instance.GetType() == typeof(PolicyBindingSetConfig))
			{
				base.InternalSave(instance);
			}
			string output = string.Format(CultureInfo.InvariantCulture, "SPPolicyStore PolicyObject InternalSave Optics [MsoTenantId:{0}, ObjectId:{1}, Type:{2}, Version:{3}, Workload:{4}, State:{5}, WhenCreatedUTC:{6}, WhenChangedUTC:{7}, WhenLocalSavedUTC:{8}]", tenantId.HasValue ? tenantId.Value : Guid.Empty, instance.Identity, instance.GetType().Name, (instance.Version == null) ? string.Empty : instance.Version.ToString(), instance.Workload.ToString(), instance.ObjectState.ToString(), instance.WhenCreatedUTC.HasValue ? instance.WhenCreatedUTC.Value : DateTime.MinValue, instance.WhenChangedUTC.HasValue ? instance.WhenChangedUTC.Value : DateTime.MinValue, DateTime.UtcNow.ToString("o"));
			ULS.SendTraceTag(17356288u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, output);
			sPReliabilityMonitor.Success();
		}
		catch (SPPerObjectPolicyException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SPPolicyStore InternalSave Error: policy store: {0} saves policy config instance: {1} but fails with Exception {2}: {3}", policyStoreWeb.Url, instance.Identity, ((Exception)(object)ex).Message, ((Exception)(object)ex).StackTrace);
			ULS.SendTraceTag(9241603u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241604u), text);
			throw;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241605u), (Exception)(object)ex3);
			throw;
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241606u), ex4);
			throw;
		}
	}

	protected override void InternalDelete(PolicyConfigBase instance)
	{
		//IL_02ce: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "SPPolicyStore InternalDelete[PolicyStore:{0},PolicyConfigInstance:{1},Type:{2}]", new object[3]
		{
			policyStoreWeb.Url,
			instance.Identity,
			instance.GetType().Name
		}), TaggingUtilities.ReserveTag(9241607u), TaggingUtilities.ReserveTag(9241608u), TaggingUtilities.ReserveTag(9241609u), (SPLogType)1);
		try
		{
			Guid? tenantId = SPComplianceUtility.GetTenantId(policyStoreWeb.Site);
			if (tenantId.HasValue)
			{
				sPReliabilityMonitor.SiteSubscriptionId = tenantId.Value;
			}
			if (instance is SPPolicyDefinition)
			{
				SPPolicyDefinition sPPolicyDefinition = instance as SPPolicyDefinition;
				if (sPPolicyDefinition.Scenario == PolicyScenario.Event)
				{
					DeletePolicyEvent(sPPolicyDefinition.Identity);
				}
				else
				{
					DeletePolicyDefinition(instance.Identity);
				}
			}
			else if (instance is SPPolicyBinding)
			{
				DeletePolicyBinding(instance.Identity);
			}
			else if (instance is SPPolicyAssociation)
			{
				DeletePolicyAssociation(instance.Identity);
			}
			else if (instance is SPPolicyRule)
			{
				DeletePolicyRule(instance.Identity);
			}
			else if (instance is PolicyBindingSetConfig)
			{
				base.InternalDelete(instance);
			}
			string output = string.Format(CultureInfo.InvariantCulture, "SPPolicyStore PolicyObject InternalDelete Optics [MsoTenantId:{0}, ObjectId:{1}, Type:{2}, Version:{3}, Workload:{4}, State:{5}, WhenCreatedUTC:{6}, WhenChangedUTC:{7}, WhenLocalDeletedUTC:{8}]", tenantId.HasValue ? tenantId.Value : Guid.Empty, instance.Identity, instance.GetType().Name, (instance.Version == null) ? string.Empty : instance.Version.ToString(), instance.Workload.ToString(), instance.ObjectState.ToString(), instance.WhenCreatedUTC.HasValue ? instance.WhenCreatedUTC.Value : DateTime.MinValue, instance.WhenChangedUTC.HasValue ? instance.WhenChangedUTC.Value : DateTime.MinValue, DateTime.UtcNow.ToString("o"));
			ULS.SendTraceTag(17356289u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, output);
			sPReliabilityMonitor.Success();
		}
		catch (SPPerObjectPolicyException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SPPolicyStore InternalDelete Error: policy store: {0} deletes policy config instance: {1} but fails with Exception {2}: {3}", policyStoreWeb.Url, instance.Identity, ((Exception)(object)ex).Message, ((Exception)(object)ex).StackTrace);
			ULS.SendTraceTag(9241610u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241611u), text);
			throw;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241612u), (Exception)(object)ex3);
			throw;
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241613u), ex4);
			throw;
		}
	}

	protected override void InternalPublishStatus(IEnumerable<UnifiedPolicyStatus> statusUpdateNotifications)
	{
		//IL_0292: Expected O, but got Unknown
		if (!IsSPOOrHybrid())
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "SPPolicyStore InternalPublishStatus[PolicyStore:{0}]", new object[1] { policyStoreWeb.Url }), TaggingUtilities.ReserveTag(9241614u), TaggingUtilities.ReserveTag(9241615u), TaggingUtilities.ReserveTag(9241616u), (SPLogType)1);
		try
		{
			if (!SPComplianceUtility.IsUnifiedPolicySyncFlightEnabled())
			{
				ULS.SendTraceTag(4842205u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "UnifiedPolicySyncInfo: IPUnifiedPolicySync flight is not enabled");
				return;
			}
			if (statusUpdateNotifications == null || !statusUpdateNotifications.Any())
			{
				throw new ArgumentNullException("statusUpdateNotifications", "statusUpdateNotifications mustn't be empty");
			}
			Guid? tenantId = SPComplianceUtility.GetTenantId(policyStoreWeb.Site);
			if (tenantId.HasValue)
			{
				sPReliabilityMonitor.SiteSubscriptionId = tenantId.Value;
			}
			Guid? guid = SPComplianceUtility.GetMsoTenantId(policyStoreWeb.Site);
			if (!guid.HasValue)
			{
				ULS.SendTraceTag(4842206u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: Mso tenant Id is not found for site {0}", policyStoreWeb.Site.Url);
				guid = Guid.Empty;
			}
			foreach (UnifiedPolicyStatus statusUpdateNotification in statusUpdateNotifications)
			{
				statusUpdateNotification.TenantId = guid.Value;
			}
			TenantContext tenantContext = new TenantContext(guid.Value, policyStoreWeb.Site.Url);
			using (ITenantInfoProvider tenantInfoProvider = new TenantInfoProviderFactory().CreateTenantInfoProvider(tenantContext, SPGlobal.IsSPO ? Workload.SharePoint : Workload.SharePointOnPremises))
			{
				TenantInfo tenantInfo = tenantInfoProvider.Load();
				string syncSvcUrl = tenantInfo.SyncSvcUrl;
				string text = Guid.NewGuid().ToString();
				SPSyncAgentConfiguration policySyncConfiguration = SPComplianceUtility.GetPolicySyncConfiguration(policyStoreWeb.Site, "UnifiedPolicySyncStatusUpdateJob");
				IWorkItemQueueProvider workItemQueueProvider = PersistentWorkItemQueueProvider.CreateForNotificationEndpoint(policyStoreWeb.Site, policySyncConfiguration.MaxQueueLength, policySyncConfiguration.WorkItemExecuteDelayTime);
				SyncStatusUpdateWorkitem syncStatusUpdateWorkitem = new SyncStatusUpdateWorkitem(text, processNow: false, tenantContext, statusUpdateNotifications.ToList(), syncSvcUrl);
				workItemQueueProvider.Enqueue(syncStatusUpdateWorkitem);
				string output = string.Format(CultureInfo.InvariantCulture, "UnifiedPolicySync PublishStatus Optics [MsoTenantId:{0}, NotificationId:{1}, WorkItemId:{2}, WhenPublishStatusWorkItemEnqueuedUTC:{3}]", tenantId.HasValue ? tenantId.Value : Guid.Empty, text, syncStatusUpdateWorkitem.WorkItemId, DateTime.UtcNow.ToString("o"));
				ULS.SendTraceTag(4842207u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, output);
			}
			sPReliabilityMonitor.Success();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			string text2 = string.Format(CultureInfo.InvariantCulture, "SPPolicyStore InternalPublishStatus Error: policy store: {0} publish status but fails with Exception {1}: {2}", new object[3]
			{
				policyStoreWeb.Url,
				((Exception)(object)ex2).Message,
				((Exception)(object)ex2).StackTrace
			});
			ULS.SendTraceTag(9241617u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241618u), text2);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241619u), ex3);
			throw;
		}
	}

	protected override void InternalPublishMonitoringStatus(IEnumerable<PublishMonitoringStatus> monitoringStatuses, IPolicySyncWebserviceClient syncSvcClient, string partnerName)
	{
		syncSvcClient.PublishMonitoringStatus(new PublishMonitoringStatusRequest
		{
			CallerContext = SyncCallerContext.Create(partnerName),
			MonitoringStatuses = monitoringStatuses
		});
	}

	protected override bool IsPerObjectException(Exception exception)
	{
		if (exception is SPPerObjectPolicyException)
		{
			return true;
		}
		return false;
	}

	public SPSyncNotificationEndpointInfo NotifyUnifiedPolicySyncForLogicalWorkload(string notificationId, string syncSvcUrl, string[] changeInfos, bool syncNow, bool fullSyncForTenant, int workload)
	{
		//IL_0193: Expected O, but got Unknown
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "PolicySyncNotification[NotificationId:{0},SyncSvcUrl:{1},SyncNow:{2},FullSync:{3},WorkLoad(2:SPO/8:ODB):{4}]", notificationId, syncNow, syncNow, fullSyncForTenant, workload), TaggingUtilities.ReserveTag(9193687u), TaggingUtilities.ReserveTag(9193688u), TaggingUtilities.ReserveTag(9193689u), (SPLogType)1);
		try
		{
			string output = string.Format("UnifiedPolicySyncInfo: policy sync notification is received. notificationId:{0}; changeInfos:{1};syncNow:{2};fullSync:{3};workload:{4};syncSvcUrl:{5}", notificationId, string.Join(",", changeInfos), syncNow, fullSyncForTenant, workload, syncSvcUrl);
			ULS.SendTraceTag(17581528u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, output);
			ValidateCallerAndThrow();
			if (!SPComplianceUtility.IsUnifiedPolicySyncFlightEnabled())
			{
				string text = "IPUnifiedPolicySync flight is not enabled";
				ULS.SendTraceTag(4798274u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: " + text);
				throw new SPException(text);
			}
			if (string.IsNullOrEmpty(notificationId))
			{
				ULS.SendTraceTag(4822539u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: notification id is not specified by the notification client");
				throw new ArgumentNullException("notificationId");
			}
			if (string.IsNullOrEmpty(syncSvcUrl))
			{
				throw new ArgumentNullException("syncSvcUrl");
			}
			if (!fullSyncForTenant && (changeInfos == null || !changeInfos.Any()))
			{
				throw new ArgumentException("changeInfos can not be null for delta sync or object sync");
			}
			if (!Enum.IsDefined(typeof(Workload), workload))
			{
				throw new ArgumentException("Workload " + workload + " is not supported!");
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9193690u), string.Format(CultureInfo.InvariantCulture, "PolicySyncNotification hits validation SPException. SPException:{0}", new object[1] { ex2 }));
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9193691u), string.Format(CultureInfo.InvariantCulture, "PolicySyncNotification hits validation exception.", new object[1] { ex3 }));
			throw;
		}
		try
		{
			Guid? tenantId = SPComplianceUtility.GetTenantId(policyStoreWeb.Site);
			if (tenantId.HasValue)
			{
				sPReliabilityMonitor.SiteSubscriptionId = tenantId.Value;
			}
			Workload workload2 = (Workload)workload;
			if (workload2 != Workload.SharePoint && workload2 != Workload.OneDriveForBusiness && workload2 != Workload.ModernGroup)
			{
				throw new ArgumentException("Workload " + workload + " is not supported!");
			}
			SyncWorkItem syncWorkItem = ConvertNotificationToSyncWorkItem(notificationId, syncSvcUrl, changeInfos, syncNow, fullSyncForTenant, workload2);
			using (ITenantInfoProvider tenantInfoProvider = new TenantInfoProviderFactory().CreateTenantInfoProvider(syncWorkItem.TenantContext, syncWorkItem.Workload))
			{
				TenantInfo tenantInfo = tenantInfoProvider.Load();
				if (tenantInfo == null)
				{
					tenantInfo = new TenantInfo(syncWorkItem.TenantContext.TenantId, syncWorkItem.SyncSvcUrl, null);
				}
				SyncNotificationInfo notificationInfo = new SyncNotificationInfo(syncWorkItem.ExternalIdentity, syncWorkItem.SyncSvcUrl, syncWorkItem.Workload, (from p in syncWorkItem.WorkItemInfo.Values.SelectMany((List<SyncChangeInfo> v) => v)
					select p.ToString()).ToArray(), syncWorkItem.ProcessNow, syncWorkItem.FullSyncForTenant, ULS.CorrelationGetVisibleID().ToString());
				tenantInfo.RecordSyncNotification(notificationInfo);
				tenantInfoProvider.Save(tenantInfo);
			}
			if (syncWorkItem.Workload == Workload.OneDriveForBusiness || syncWorkItem.Workload == Workload.ModernGroup)
			{
				List<ConfigurationObjectType> list = new List<ConfigurationObjectType>();
				foreach (ConfigurationObjectType key in syncWorkItem.WorkItemInfo.Keys)
				{
					if (key != ConfigurationObjectType.Binding && key != ConfigurationObjectType.Association)
					{
						list.Add(key);
					}
				}
				foreach (ConfigurationObjectType item in list)
				{
					syncWorkItem.WorkItemInfo.Remove(item);
				}
				if (!syncWorkItem.WorkItemInfo.Any())
				{
					ULS.SendTraceTag(6641289u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicySyncInfo: policy sync notification has been skipped for OD4B notification " + notificationId + " because there's a dupe SharePoint notification");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9193692u), "No Policy change for OD4B to consume. This is expected if the policy change only contains OD4B policy or rule changes.");
					return new SPSyncNotificationEndpointInfo(notificationId, ULS.CorrelationGetVisibleID().ToString(), isNotifySuccess: true);
				}
			}
			SPSyncAgentConfiguration policySyncConfiguration = SPComplianceUtility.GetPolicySyncConfiguration(policyStoreWeb.Site, "UnifiedPolicySyncJob", calledByCsom: true);
			PersistentWorkItemQueueProvider persistentWorkItemQueueProvider = PersistentWorkItemQueueProvider.CreateForNotificationEndpoint(policyStoreWeb.Site, policySyncConfiguration.MaxQueueLength, policySyncConfiguration.WorkItemExecuteDelayTime);
			persistentWorkItemQueueProvider.Enqueue(syncWorkItem);
			string output2 = string.Format(CultureInfo.InvariantCulture, "UnifiedPolicySync Notification Optics [MsoTenantId:{0}, NotificationId:{1}, Workload:{2}, WorkItemId:{3}, WorkItemInfoCount:{4}, ProcessedNow:{5}, FullSyncForTenant:{6}, WhenSyncWorkItemEnqueuedUTC:{7}]", tenantId.HasValue ? tenantId.Value : Guid.Empty, notificationId, syncWorkItem.Workload.ToString(), syncWorkItem.WorkItemId, (syncWorkItem.WorkItemInfo != null) ? syncWorkItem.WorkItemInfo.Count : 0, syncWorkItem.ProcessNow, syncWorkItem.FullSyncForTenant, DateTime.UtcNow.ToString("o"));
			ULS.SendTraceTag(4842208u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, output2);
			sPReliabilityMonitor.Success();
			return new SPSyncNotificationEndpointInfo(notificationId, ULS.CorrelationGetVisibleID().ToString(), isNotifySuccess: true);
		}
		catch (SyncAgentExceptionBase syncAgentExceptionBase)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "UnifiedPolicySyncError: Notification {0} fails with Exception {1}: {2}", new object[3] { notificationId, syncAgentExceptionBase.Message, syncAgentExceptionBase.StackTrace });
			ULS.SendTraceTag(4798275u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text2);
			ULSEvent.eventDlcUnifiedPolicySyncNotificationEnqueueError_s.Send(text2);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9193693u), text2);
			throw new SPException(syncAgentExceptionBase.Message, (Exception)syncAgentExceptionBase);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9193694u), (Exception)(object)ex5);
			throw;
		}
		catch (Exception ex6)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9193695u), ex6);
			throw;
		}
	}

	public SPScsTenantEndPointInfo GetSPScsTenantEndPointInfo(string eopCorrelationId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "GetSPScsTenantEndPointInfo[CorrelationId:{0}]", new object[1] { eopCorrelationId }), TaggingUtilities.ReserveTag(19722242u), TaggingUtilities.ReserveTag(19722243u), TaggingUtilities.ReserveTag(19722244u), (SPLogType)1);
		try
		{
			ValidateCallerAndThrow();
			SPFarm local = SPFarm.Local;
			string value = local.InitializationSettings.GetValue<string>("GridFarmLabel");
			if (string.IsNullOrEmpty(value))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19722245u), "FarmLabel null/empty - correlationID: " + eopCorrelationId);
				ULS.SendTraceTag(19722246u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "FarmLabel null/empty - correlationID: {0}", eopCorrelationId);
				throw new SPPermanentPolicyException("FarmLabel null/empty - correlationID: " + eopCorrelationId);
			}
			SPSite site = policyStoreWeb.Site;
			ULS.SendTraceTag(19722247u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "GetSPScsTenantEndPointInfo: calling CPC site: " + ((object)site).ToString());
			SearchServiceApplicationProxy searchApplicationProxy = Microsoft.Office.DocumentManagement.CommonUtility.GetSearchApplicationProxy(site);
			if ((SPPersistedObject)(object)searchApplicationProxy == (SPPersistedObject)null)
			{
				sPReliabilityMonitor.UnexpectedFailure("SearchServiceApplication proxy returned null - correlationID: " + eopCorrelationId);
				throw new SPTransientPolicyException("SearchServiceApplication proxy returned null.");
			}
			ArrayList scsEndPointInfo = searchApplicationProxy.GetScsEndPointInfo();
			if (string.IsNullOrEmpty((string)scsEndPointInfo[0]) || string.IsNullOrEmpty((string)scsEndPointInfo[1]))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19722248u), "ScsEndPointInfo null/empty - correlationID: " + eopCorrelationId);
				ULS.SendTraceTag(19722249u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ScsEndPointInfo null/empty - correlationID: {0}", eopCorrelationId);
				throw new SPPermanentPolicyException("ScsEndPointInfo null/empty - correlationID: " + eopCorrelationId);
			}
			SPScsTenantEndPointInfo sPScsTenantEndPointInfo = new SPScsTenantEndPointInfo();
			sPScsTenantEndPointInfo.FarmLabel = value;
			sPScsTenantEndPointInfo.SearchFarmId = (string)scsEndPointInfo[0];
			sPScsTenantEndPointInfo.ScsEndPointUrl = (string)scsEndPointInfo[1];
			SPScsTenantEndPointInfo sPScsTenantEndPointInfo2 = sPScsTenantEndPointInfo;
			ULS.SendTraceTag(19722250u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetSPScsTenantEndPointInfo: Found SPScsTenantEndPointInfo. FarmLabel:" + sPScsTenantEndPointInfo2.FarmLabel + " Url:" + sPScsTenantEndPointInfo2.ScsEndPointUrl);
			sPReliabilityMonitor.Success();
			return sPScsTenantEndPointInfo2;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private SyncWorkItem ConvertNotificationToSyncWorkItem(string notificationId, string syncSvcUrl, string[] changeInfos, bool syncNow, bool fullSyncForTenant, Workload workload)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(policyStoreWeb.Site);
		if (!msoTenantId.HasValue)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Unified Policy Sync: Mso tenant Id is not found for site {0}", new object[1] { policyStoreWeb.Site.Url });
			ULS.SendTraceTag(4798276u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0}", text);
			throw new SPException(text);
		}
		TenantContext tenantContext = new TenantContext(msoTenantId.Value, policyStoreWeb.Site.Url);
		List<SyncChangeInfo> list = new List<SyncChangeInfo>();
		if (changeInfos != null)
		{
			foreach (string input in changeInfos)
			{
				list.Add(new SyncChangeInfo(input));
			}
		}
		return new SyncWorkItem(notificationId, syncNow, tenantContext, list.ToArray(), syncSvcUrl, fullSyncForTenant, workload, hasPersistentBackup: false);
	}

	private bool IsSPOOrHybrid()
	{
		return Microsoft.Office.RecordsManagement.Internal.Utility.IsSPOOrDlpEnableHybrid();
	}

	public bool NotifyUnifiedFileSyncForSPTenant(int syncFileType, Guid notificationId)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "NotifyUnifiedFileSyncForSPTenant[SyncFileType:{0}, NotificationId:{1}]", new object[2]
		{
			syncFileType.ToString(),
			notificationId
		}), TaggingUtilities.ReserveTag(19998536u), TaggingUtilities.ReserveTag(19998537u), TaggingUtilities.ReserveTag(19998538u), (SPLogType)1))
		{
			if (syncFileType != 3)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "NotifyUnifiedFileSyncForSPTenant does not support syncFileType : {0}", new object[1] { syncFileType });
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19998539u), message);
				throw new NotSupportedException(message);
			}
			SPSite site = policyStoreWeb.Site;
			Guid valueOrDefault = SPComplianceUtility.GetMsoTenantId(site).GetValueOrDefault();
			FileSyncWorkItem fileSyncWorkItem = SPFileSyncUtility.CreateFileSyncWorkItem(valueOrDefault, site.Url, SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncUrgentWorkItemType);
			ULS.SendTraceTag(19998540u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "NotifyUnifiedFileSyncForSPTenant: Created workitem [TenantId:{0}, CPC site:{1}, WorkItem:{2}]", new object[3] { valueOrDefault, site.Url, fileSyncWorkItem }));
			try
			{
				ValidateCallerAndThrow();
				TenantContext tenantContext = SPFileSyncUtility.GetTenantContext(valueOrDefault, policyStoreWeb);
				SPNonTimerJobHostStateProvider hostStateProvider = new SPNonTimerJobHostStateProvider();
				FileSyncAgentContext fileSyncAgentContext = SPFileSyncUtility.GetFileSyncAgentContext(site.WebApplication, hostStateProvider, tenantContext);
				SPFileSyncUtility.ExecuteWorkItem(fileSyncWorkItem, fileSyncAgentContext);
				ULS.SendTraceTag(19998541u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "NotifyUnifiedFileSyncForSPTenant: Created and executed a workitem for file sync [WorkItem:{0}].", new object[1] { fileSyncWorkItem }));
				sPReliabilityMonitor.Success();
				return true;
			}
			catch (SyncAgentTransientException ex)
			{
				ULS.SendTraceTag(19998542u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "NotifyUnifiedFileSyncForSPTenant encounters SyncAgentTransientException :{0}.", new object[1] { ex }));
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19998543u), ex);
			}
			catch (SyncAgentPermanentException ex2)
			{
				ULS.SendTraceTag(19998544u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "NotifyUnifiedFileSyncForSPTenant encounters SyncAgentPermanentException :{0}.", new object[1] { ex2 }));
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19998545u), ex2);
				throw;
			}
		}
		return false;
	}
}
