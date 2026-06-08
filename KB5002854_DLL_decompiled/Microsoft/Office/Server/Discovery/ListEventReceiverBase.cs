using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

internal abstract class ListEventReceiverBase : SPItemEventReceiver
{
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		CodeToRunElevated val = null;
		string methodName = ((object)this).GetType().Name + ".ItemDeleting";
		ULS.SendTraceTag(17429277u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Entering event handler: " + methodName);
		if (Utility.IsSPOOrDlpEnableHybrid())
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)0;
			ULS.SendTraceTag(17429278u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, methodName + ": in SPO or in Hybrid mode. Do nothing.");
			return;
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SPPolicyConfigProviderManager instance = PolicyConfigProviderManager<SPPolicyConfigProviderManager>.Instance;
					using PolicyConfigProvider policyConfigProvider = instance.CreateForSyncEngine(Guid.Empty, properties.Web.Url, enablePolicyApplication: true, new SPExecutionLog());
					SPListItem listItem = properties.ListItem;
					Guid listId = GetListId((SPPolicyStore)policyConfigProvider);
					Guid guid = ((listItem.ParentList != null) ? listItem.ParentList.ID : Guid.Empty);
					if (listId != guid)
					{
						((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)0;
						ULS.SendTraceTag(17429279u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, string.Concat(methodName, ": This is not a ListItem under the current list. properties.ListID: ", guid, "; current list ID: ", listId));
					}
					else
					{
						PolicyScenario objectScenario = GetObjectScenario((SPPolicyStore)policyConfigProvider, listItem);
						if (objectScenario != PolicyScenario.Dlp)
						{
							((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)0;
							ULS.SendTraceTag(17429280u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, methodName + ": This is not a Dlp object. Do nothing. Scenario: " + objectScenario);
						}
						else
						{
							PolicyConfigBase policyConfigBase = LoadPolicyConfigObject((SPPolicyStore)policyConfigProvider, listItem);
							if (ShouldDoSoftDeletion(policyConfigProvider, policyConfigBase))
							{
								ULS.SendTraceTag(17429281u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, methodName + ": Soft Deletion started. properties.ListItemId: " + properties.ListItemId + " properties.ListItemUniqueId: " + properties.ListItemUniqueId.ToString() + " Mode: " + policyConfigBase.GetMode().ToString() + " Identity: " + policyConfigBase.Identity.ToString());
								DoSoftDeletion(policyConfigProvider, policyConfigBase);
								((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)1;
							}
							else
							{
								ULS.SendTraceTag(17429282u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, methodName + ": Hard Deletion started. properties.ListItemId: " + properties.ListItemId + " properties.ListItemUniqueId: " + properties.ListItemUniqueId.ToString() + " Mode: " + policyConfigBase.GetMode().ToString() + " Identity: " + policyConfigBase.Identity.ToString());
								((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)0;
							}
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = methodName + ": Failed to schedule DAR task to un-apply policies.";
			ULS.SendExceptionTag(17429283u, ULSCat.msoulscat_DLC_Policy, ex, ((SPEventPropertiesBase)properties).ErrorMessage);
		}
	}

	internal static bool ShouldDoSoftDeletion(PolicyConfigProvider dalProvider, PolicyConfigBase objToSoftDelete)
	{
		Mode mode = objToSoftDelete.GetMode();
		if (mode != Mode.Deleted)
		{
			if (!(objToSoftDelete is PolicyDefinitionConfig))
			{
				return true;
			}
			IEnumerable<PolicyBindingSetConfig> enumerable = dalProvider.FindByPolicyDefinitionConfigId<PolicyBindingSetConfig>(objToSoftDelete.Identity);
			if (enumerable != null)
			{
				foreach (PolicyBindingSetConfig item in enumerable)
				{
					if (item.AppliedScopes != null && item.AppliedScopes.Any())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	internal static void DoSoftDeletion(PolicyConfigProvider dalProvider, PolicyConfigBase objToSoftDelete)
	{
		if (objToSoftDelete is PolicyDefinitionConfig)
		{
			IEnumerable<PolicyRuleConfig> enumerable = dalProvider.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(objToSoftDelete.Identity);
			if (enumerable != null)
			{
				foreach (PolicyRuleConfig item in enumerable)
				{
					SoftDeletionHelper.SoftDelete(dalProvider, item);
				}
			}
			IEnumerable<PolicyBindingSetConfig> enumerable2 = dalProvider.FindByPolicyDefinitionConfigId<PolicyBindingSetConfig>(objToSoftDelete.Identity);
			if (enumerable2 != null)
			{
				foreach (PolicyBindingSetConfig item2 in enumerable2)
				{
					if (item2.AppliedScopes == null)
					{
						continue;
					}
					foreach (PolicyBindingConfig appliedScope in item2.AppliedScopes)
					{
						SoftDeletionHelper.SoftDelete(dalProvider, appliedScope);
					}
				}
			}
		}
		SoftDeletionHelper.SoftDelete(dalProvider, objToSoftDelete);
	}

	internal abstract Guid GetListId(SPPolicyStore spPolicyStore);

	internal abstract PolicyScenario GetObjectScenario(SPPolicyStore spPolicyStore, SPListItem listItem);

	internal abstract PolicyConfigBase LoadPolicyConfigObject(SPPolicyStore spPolicyStore, SPListItem listItem);
}
