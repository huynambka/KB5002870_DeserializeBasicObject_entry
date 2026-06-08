using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public abstract class RetentionPolicyAdminSettingsBase : LayoutsPageBase
{
	protected SPPolicyStoreProxy policyStoreProxy;

	protected PolicyAssociationConfig policyAssociation;

	protected List<PolicyDefinitionConfig> policyDefinitions;

	protected abstract Control Container { get; }

	protected override void OnLoad(EventArgs e)
	{
		if (Container == null)
		{
			throw new InvalidOperationException("Container expected from GetContainer");
		}
		policyStoreProxy = SPComplianceUtility.GetContextPolicyProxy();
		if (policyStoreProxy == null)
		{
			DisplayMessageInContainer(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsNoUrl;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			return;
		}
		using (SPSiteComplianceItemContainer container = new SPSiteComplianceItemContainer(SPContext.Current.Site))
		{
			policyAssociation = policyStoreProxy.GetAssociationForContainerOrTemplate(container);
		}
		policyDefinitions = GetPolicyDefinitions(policyAssociation).ToList();
		if (policyDefinitions.Count < 1)
		{
			DisplayMessageInContainer(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsNoAssociationFound;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		}
		else
		{
			OnPolicyStoreProxyLoaded();
		}
	}

	private IEnumerable<PolicyDefinitionConfig> GetPolicyDefinitions(PolicyAssociationConfig assoc)
	{
		if (assoc == null || assoc.PolicyDefinitionConfigIds == null)
		{
			yield break;
		}
		foreach (Guid policyId in assoc.PolicyDefinitionConfigIds)
		{
			PolicyDefinitionConfig policyDefinition = policyStoreProxy.GetPolicyDefinition(policyId, throwIfNull: false);
			if (policyDefinition != null)
			{
				yield return policyDefinition;
			}
		}
	}

	private void DisplayMessageInContainer(string message)
	{
		Container.Controls.Clear();
		Container.Controls.Add(new Literal
		{
			Text = SPHttpUtility.HtmlEncode(message)
		});
	}

	protected abstract void OnPolicyStoreProxyLoaded();
}
