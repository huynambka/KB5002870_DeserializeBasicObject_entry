using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SetAnon : CBaseAclPage
{
	protected InputFormSection ClientServicePermSection;

	protected CheckBox ChkClientServicePermRequired;

	protected Literal LiteralPageDescription;

	protected PlaceHolder PanelWebAnonAcc;

	protected PlaceHolder PanelListAnonAcc;

	protected PlaceHolder PanelListAnonAccScript;

	protected HtmlInputRadioButton onetidAnonOn;

	protected HtmlInputRadioButton onetidAnonEnabled;

	protected HtmlInputRadioButton onetidAnonOff;

	protected Button BtnSubmit;

	protected CheckBox AddItems;

	protected CheckBox EditItems;

	protected CheckBox DeleteItems;

	protected CheckBox ViewItems;

	protected Button BtnSubmit1;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected override void InitPage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((int)m_auim != 0 && (int)m_auim != 1 && (int)m_auim != 3)
		{
			throw new ArgumentException();
		}
		if (!((Page)(object)this).IsPostBack)
		{
			AclUIMode auim = m_auim;
			switch ((int)auim)
			{
			case 1:
			case 3:
				InitList();
				break;
			case 0:
				InitWeb();
				break;
			case 2:
				break;
			}
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		string text;
		if ((int)m_auim == 3 || (int)m_auim == 1)
		{
			OnSubmit_List();
			text = "user.aspx?obj=" + StrAclObj();
		}
		else
		{
			OnSubmit_Web();
			text = "user.aspx";
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string empty = string.Empty;
			SPUtility.DetermineRedirectUrl(text, (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null, ref empty);
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup('" + empty + "');</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(text, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private void InitList()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I8
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Invalid comparison between Unknown and I8
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Invalid comparison between Unknown and I8
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Invalid comparison between Unknown and I8
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I8
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Invalid comparison between Unknown and I8
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Invalid comparison between Unknown and I8
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Invalid comparison between Unknown and I8
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Invalid comparison between Unknown and I8
		PanelWebAnonAcc.Visible = false;
		PanelListAnonAcc.Visible = true;
		PanelListAnonAccScript.Visible = true;
		SPBasePermissions val = (SPBasePermissions)(-134217729 & ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions.GetByType((SPRoleType)1).BasePermissions);
		if ((int)m_auim == 3)
		{
			LiteralPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_doclibpage_description", new object[0]));
			val = (SPBasePermissions)(val | 1);
		}
		else
		{
			LiteralPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_listpage_description", new object[0]));
			val = (SPBasePermissions)(val | 0xF);
		}
		SPBasePermissions val2 = m_list.AnonymousPermMask64;
		if ((long)(val2 & 6) != 0)
		{
			val2 = (SPBasePermissions)(val2 | 1);
		}
		val2 &= val;
		AddItems.Visible = true;
		EditItems.Visible = true;
		DeleteItems.Visible = true;
		ViewItems.Visible = true;
		AddItems.Enabled = false;
		EditItems.Enabled = false;
		DeleteItems.Enabled = false;
		ViewItems.Enabled = false;
		AddItems.Checked = false;
		EditItems.Checked = false;
		DeleteItems.Checked = false;
		ViewItems.Checked = false;
		if (ShouldShortCircuitAnonListSettings(val, val2))
		{
			if ((long)(val & 2) != 0)
			{
				AddItems.Enabled = true;
				AddItems.Checked = (long)(val2 & 2) != 0;
			}
			if ((long)(val & 4) != 0)
			{
				EditItems.Enabled = true;
				EditItems.Checked = (long)(val2 & 4) != 0;
			}
			if ((long)(val & 8) != 0)
			{
				DeleteItems.Enabled = true;
				DeleteItems.Checked = (long)(val2 & 8) != 0;
			}
			if ((long)(val & 1) != 0)
			{
				ViewItems.Enabled = true;
				ViewItems.Checked = (long)(val2 & 1) != 0;
			}
			BtnSubmit1.Enabled = true;
		}
		else
		{
			BtnSubmit1.Enabled = false;
		}
	}

	protected void InitWeb()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected I4, but got Unknown
		LiteralPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_pagedescription", new object[0]));
		PanelWebAnonAcc.Visible = true;
		PanelListAnonAcc.Visible = false;
		PanelListAnonAccScript.Visible = false;
		if (((UnsecuredLayoutsPageBase)this).Web == null)
		{
			throw new Exception();
		}
		onetidAnonOn.Checked = false;
		onetidAnonEnabled.Checked = false;
		onetidAnonOff.Checked = false;
		WebAnonymousState anonymousState = ((UnsecuredLayoutsPageBase)this).Web.AnonymousState;
		switch ((int)anonymousState)
		{
		case 2:
			onetidAnonOn.Checked = true;
			break;
		case 1:
			onetidAnonEnabled.Checked = true;
			break;
		case 0:
			onetidAnonOff.Checked = true;
			break;
		}
		try
		{
			if (!((UnsecuredLayoutsPageBase)this).Site.IISAllowsAnonymous || !SPSecurity.WebConfigAllowsAnonymous)
			{
				onetidAnonOn.Disabled = true;
				onetidAnonEnabled.Disabled = true;
			}
		}
		catch
		{
			onetidAnonOn.Disabled = true;
			onetidAnonEnabled.Disabled = true;
			onetidAnonOff.Disabled = true;
		}
		if (ClientServicePermSection != null)
		{
			((Control)(object)ClientServicePermSection).Visible = ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb;
			if (((UnsecuredLayoutsPageBase)this).Site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission)
			{
				ChkClientServicePermRequired.Checked = ((UnsecuredLayoutsPageBase)this).Site.ClientObjectModelRequiresUseRemoteAPIsPermission;
				ChkClientServicePermRequired.Enabled = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin && !SPGlobal.IsSPO;
			}
			else
			{
				ChkClientServicePermRequired.Checked = false;
				ChkClientServicePermRequired.Enabled = false;
			}
		}
	}

	private void OnSubmit_Web()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		WebAnonymousState anonymousState = (WebAnonymousState)0;
		if (onetidAnonOn.Checked)
		{
			anonymousState = (WebAnonymousState)2;
		}
		else if (onetidAnonEnabled.Checked)
		{
			anonymousState = (WebAnonymousState)1;
		}
		if (onetidAnonOff.Checked)
		{
			anonymousState = (WebAnonymousState)0;
		}
		((UnsecuredLayoutsPageBase)this).Web.AnonymousState = anonymousState;
		if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin && ChkClientServicePermRequired != null && ChkClientServicePermRequired.Enabled)
		{
			((UnsecuredLayoutsPageBase)this).Site.UpdateClientObjectModelUseRemoteAPIsPermissionSetting(ChkClientServicePermRequired.Checked);
		}
	}

	private void OnSubmit_List()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (((UnsecuredLayoutsPageBase)this).Web == null || Securable == null)
		{
			throw new Exception();
		}
		SPBasePermissions val = (SPBasePermissions)0;
		SPBasePermissions basePermissions = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions.GetByType((SPRoleType)1).BasePermissions;
		if (ViewItems.Visible && ViewItems.Checked)
		{
			val = (SPBasePermissions)(basePermissions & -137573171201L);
			val = (SPBasePermissions)(val | 0x10061);
		}
		if (AddItems.Visible && AddItems.Checked)
		{
			val = (SPBasePermissions)(val | 2);
			val = (SPBasePermissions)(val | (basePermissions & 0x2000000000L));
		}
		if (EditItems.Visible && EditItems.Checked)
		{
			val = (SPBasePermissions)(val | 4);
			val = (SPBasePermissions)(val | (basePermissions & 0x2000000000L));
		}
		if (DeleteItems.Visible && DeleteItems.Checked)
		{
			val = (SPBasePermissions)(val | 8);
			val = (SPBasePermissions)(val | (basePermissions & 0x2000000000L));
		}
		m_list.AnonymousPermMask64 = val;
	}
}
