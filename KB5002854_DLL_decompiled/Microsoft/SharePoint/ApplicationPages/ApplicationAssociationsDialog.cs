using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ApplicationAssociationsDialog : DialogAdminPageBase
{
	protected ProxySelectionSection proxySelect;

	protected Button BtnSubmit;

	private Guid m_ApplicationId;

	private SPServiceApplicationProxyGroupAssociationElement m_AssociationElement;

	protected override void OnPreLoad(EventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		base.OnPreLoad(e);
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		try
		{
			m_ApplicationId = SPRequestParameterUtility.GetValue<Guid>(base.Request, "ApplicationId");
		}
		catch (FormatException)
		{
		}
		if (Guid.Empty == m_ApplicationId)
		{
			throw new InvalidOperationException(AdminUtil.GetResource("UnableToFindRequestedApplication"));
		}
		m_AssociationElement = new SPServiceApplicationProxyGroupAssociationElement(m_ApplicationId);
		proxySelect.SelectApplication(m_AssociationElement);
		if (!base.IsPostBack)
		{
			proxySelect.Editable = SPRequestParameterUtility.QueryStringEquals(base.Request, "Editable", "true", StringComparison.OrdinalIgnoreCase);
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		proxySelect.SelectApplication(m_AssociationElement);
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (base.IsValid)
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
			{
				throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			if (m_AssociationElement == null)
			{
				throw new SPException(AdminUtil.GetResource("UnableToFindRequestedApplication"));
			}
			proxySelect.Editable = SPRequestParameterUtility.QueryStringEquals(base.Request, "Editable", "true", StringComparison.OrdinalIgnoreCase);
			proxySelect.ApplySelection(m_AssociationElement);
			m_AssociationElement.Update();
			EndOperation();
		}
	}
}
