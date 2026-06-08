using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class WrkMngPage : WebAdminPageBase
{
	private ArrayList m_alwt;

	protected override bool RequireSiteAdministrator => true;

	protected SPWorkflowTemplateCollection WorkflowTemplatesActive => ((UnsecuredLayoutsPageBase)this).Site.RootWeb.WorkflowTemplates;

	protected ArrayList WorkflowTemplatesInactive
	{
		get
		{
			if (m_alwt == null)
			{
				List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
				foreach (SPFeatureDefinition item in (SPPersistedObjectCollection<SPFeatureDefinition>)(object)SPFarm.Local.FeatureDefinitions)
				{
					if (item.HasElementType(typeof(SPWorkflowElement)) && ((UnsecuredLayoutsPageBase)this).Site.Features[item.Id] == null)
					{
						list.Add(item);
					}
				}
				SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
				List<SPWorkflowElement> list2 = availableProvider.QueryForSortedElements<SPWorkflowElement>((Dictionary<string, string>)null, list, (List<SPWorkflowElement>)null, ((UnsecuredLayoutsPageBase)this).Web.LanguageCulture, ((UnsecuredLayoutsPageBase)this).Web.UIVersion);
				m_alwt = new ArrayList(list2.Count);
				foreach (SPWorkflowElement item2 in list2)
				{
					m_alwt.Add(SPWorkflowManager.WorkflowTemplateFromElement(item2));
				}
			}
			return m_alwt;
		}
	}

	protected int CountWorkflowAssociations(SPWorkflowTemplate wt)
	{
		return ((UnsecuredLayoutsPageBase)this).Site.WorkflowManager.CountWorkflowAssociations(wt, ((UnsecuredLayoutsPageBase)this).Site);
	}

	protected int CountWorkflowInstances(SPWorkflowTemplate wt)
	{
		return ((UnsecuredLayoutsPageBase)this).Site.WorkflowManager.CountWorkflows(wt, ((UnsecuredLayoutsPageBase)this).Site);
	}
}
