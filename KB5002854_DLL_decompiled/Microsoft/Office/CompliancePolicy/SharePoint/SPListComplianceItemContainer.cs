using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPListComplianceItemContainer : SPComplianceItemContainer
{
	private SPList spList;

	private SPContainerId containerId;

	private SPWebComplianceItemContainer parentWebContainer;

	private List<ComplianceItemContainer> parents;

	public SPWebComplianceItemContainer Parent => parentWebContainer;

	public override bool HasItems => true;

	public override bool SupportsTemplateBinding => false;

	public SPList List => spList;

	public override string Id => containerId.ToString();

	public override List<ComplianceItemContainer> Ancestors
	{
		get
		{
			if (parents == null)
			{
				parents = new List<ComplianceItemContainer>();
				parents.Add(parentWebContainer);
				parents.AddRange(parentWebContainer.Ancestors);
			}
			return parents;
		}
	}

	public override string Template => null;

	public override bool SupportsAssociation => false;

	public override int Level => 0;

	public override SPWeb SearchContextWeb => spList.ParentWeb;

	public override string SearchScopePath => SPUrlUtility.CombineUrl(spList.ParentWeb.Path.DecodedUrl, spList.RootFolder.Path.DecodedUrl);

	public override Guid WebApplicationId => ((SPPersistedObject)spList.ParentWeb.Site.WebApplication).Id;

	public SPListComplianceItemContainer(SPWebComplianceItemContainer parent, SPList spList)
	{
		Initialize(parent, spList, null);
	}

	public SPListComplianceItemContainer(SPWebComplianceItemContainer parent, SPList spList, ContentIterator contentIterator)
	{
		Initialize(parent, spList, contentIterator);
	}

	public SPListComplianceItemContainer(SPList spList)
	{
		if (spList == null)
		{
			throw new ArgumentNullException("spList");
		}
		Initialize(new SPWebComplianceItemContainer(spList.ParentWeb), spList, null);
	}

	public override bool SupportsPolicy(PolicyScenario scenario)
	{
		if (scenario == PolicyScenario.Retention)
		{
			return IsListEligibleForSiteLevelPolicy(spList);
		}
		return false;
	}

	public static bool IsListEligibleForSiteLevelPolicy(SPList list)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.Hidden || list.IsSiteAssetsLibrary || list.IsApplicationList || PreservationUtility.IsPreservationList(list) || !list.IsContentTypeAllowed(SPBuiltInContentTypeId.Document))
		{
			return false;
		}
		SPDocumentLibrary val = (SPDocumentLibrary)(object)((list is SPDocumentLibrary) ? list : null);
		if (val == null || val.IsCatalog)
		{
			return false;
		}
		return true;
	}

	public override bool ForEachChildContainer(Func<ComplianceItemContainer, bool> containerHandler, Func<ComplianceItemContainer, Exception, bool> exHandler)
	{
		return false;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SPList: {0}", new object[1] { spList.DefaultDisplayFormUrl });
	}

	public override bool SupportsBinding(Workload workLoad, string scope)
	{
		return false;
	}

	private void Initialize(SPWebComplianceItemContainer parent, SPList spList, ContentIterator contentIterator)
	{
		if (spList == null)
		{
			throw new ArgumentNullException("spList");
		}
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		parentWebContainer = parent;
		this.spList = spList;
		containerId = SPContainerId.CreateFromList(spList);
		base.ContentIterator = contentIterator;
	}

	protected override void Dispose(bool disposing)
	{
	}

	internal static bool HasMarkedPolicy(SPList list)
	{
		if (GetStampedProperty(list, "ip_listPolicyDefinitionId") != null)
		{
			return GetStampedProperty(list, "ip_listRetentionRuleId") != null;
		}
		return false;
	}

	internal static string GetStampedProperty(SPList list, string propertyName)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		object obj = list.RootFolder.Properties[propertyName];
		return obj as string;
	}

	internal static void SetStampedProperty(SPList list, string propertyName, string propertyValue)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		string stampedProperty = GetStampedProperty(list, propertyName);
		if (stampedProperty != propertyValue)
		{
			if (string.IsNullOrEmpty(propertyValue))
			{
				list.RootFolder.Properties.Remove(propertyName);
			}
			else
			{
				list.RootFolder.Properties[propertyName] = propertyValue;
			}
			list.RootFolder.Update();
		}
	}

	public override void UpdatePolicy(Dictionary<PolicyScenario, List<PolicyRuleConfig>> rules)
	{
		if (!SupportsPolicy(PolicyScenario.Retention))
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		if (rules != null && rules.TryGetValue(PolicyScenario.Retention, out var value))
		{
			foreach (PolicyRuleConfig item in value)
			{
				list.Add(item.PolicyDefinitionConfigId);
				list2.Add(item.Identity);
			}
		}
		string text = string.Join(';'.ToString(), list);
		if (list.Count > 0)
		{
			ULS.SendTraceTag(4289494u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPListComplianceItemContainer:Set Policy for {0}. Definition Ids: {1}", containerId, text);
		}
		else
		{
			ULS.SendTraceTag(6345736u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPListComplianceItemContainer:Clear Policy for {0}", containerId);
		}
		SetStampedProperty(spList, "ip_listPolicyDefinitionId", text);
		SetStampedProperty(spList, "ip_listRetentionRuleId", string.Join(';'.ToString(), list2));
	}

	public override bool AddPolicy(PolicyDefinitionConfig definition, PolicyRule rule)
	{
		throw new NotImplementedException();
	}

	public override bool HasPolicy(Guid policyId, PolicyScenario scenario)
	{
		throw new NotImplementedException();
	}

	public override bool RemovePolicy(Guid id, PolicyScenario scenario, PolicyRule originalRule = null)
	{
		throw new NotImplementedException();
	}
}
