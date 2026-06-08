using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ApplicationAssociationsPage : GlobalAdminPageBase
{
	protected Menu MenuViewSelector;

	private ApplicationAssociationViewType? m_currentView = null;

	protected ApplicationAssociationViewType CurrentView
	{
		get
		{
			if (!m_currentView.HasValue)
			{
				string valueCheckType = SPRequestParameterUtility.GetValueCheckType<ApplicationAssociationViewType>(base.Request, "View");
				if (!string.IsNullOrEmpty(valueCheckType))
				{
					m_currentView = SPRequestParameterUtility.GetValue<ApplicationAssociationViewType?>(base.Request, "View");
				}
				else
				{
					m_currentView = ApplicationAssociationViewType.WebApplications;
				}
			}
			return m_currentView.Value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		switch (CurrentView)
		{
		case ApplicationAssociationViewType.WebApplications:
			MenuViewSelector.Text = AdminUtil.GetResource("application_associations_webapplications");
			break;
		case ApplicationAssociationViewType.ServiceApplications:
			MenuViewSelector.Text = AdminUtil.GetResource("application_associations_serviceapplications");
			break;
		case ApplicationAssociationViewType.All:
			MenuViewSelector.Text = AdminUtil.GetResource("application_associations_all");
			break;
		}
	}
}
