using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class VirtualServerMaskPage : DialogAdminPageBase
{
	protected CPerms m_cp = new CPerms();

	protected InputFormSection ifsRights;

	protected WebApplicationSelector Selector;

	protected ButtonSection btnsSaveCancel;

	protected Button btnSave;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		ulong num = SPUtility.ConvertInt32PairToULong(SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "rightsmaskH32", (SPRequestParameterSource)1), SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "rightsmask", (SPRequestParameterSource)1));
		SPBasePermissions rightsMask = (SPBasePermissions)num;
		currentItem.RightsMask = rightsMask;
		((SPPersistedObject)currentItem).Update();
		EndOperation(0);
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I8, but got Unknown
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)currentItem)
		{
			m_cp.PermsMask64 = (ulong)(long)currentItem.RightsMask;
			m_cp.ShowSscRight = true;
			((Control)(object)ifsRights).Visible = true;
			((Control)(object)btnsSaveCancel).Visible = true;
			btnSave.Attributes.Add("onclick", "ComputeMask()");
		}
	}

	protected void RightsDependencyScript()
	{
		if (((Control)(object)ifsRights).Visible)
		{
			m_cp.RightsDependencyScript(Page);
		}
	}
}
