using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class AdministratorSettingsSection : UserControl
{
	protected PeopleEditor administratorPicker;

	protected PeopleEditor groupPicker;

	protected PeopleEditor ticketRedeemerPicker;

	protected InputFormSection idGroupMembers;

	protected InputFormSection idTicketRedeemers;

	protected EncodedLiteral TargetAppAdminDescription;

	private IList<SecureStoreServiceClaim> adminClaims;

	private TargetApplicationClaims applicationClaims;

	public bool IsPartitioned
	{
		get
		{
			if (ViewState["IsPartitioned"] == null)
			{
				return false;
			}
			return (bool)ViewState["IsPartitioned"];
		}
		set
		{
			ViewState["IsPartitioned"] = value;
		}
	}

	private bool HasSystemClaim
	{
		get
		{
			if (ViewState["HasSystemClaim"] == null)
			{
				return false;
			}
			return (bool)ViewState["HasSystemClaim"];
		}
		set
		{
			ViewState["HasSystemClaim"] = value;
		}
	}

	public AdminMode ControlMode
	{
		get
		{
			if (ViewState["ControlMode"] == null)
			{
				return AdminMode.Create;
			}
			return (AdminMode)ViewState["ControlMode"];
		}
		set
		{
			ViewState["ControlMode"] = value;
		}
	}

	public string ServiceAppId => Page.Request["AppId"];

	public bool IsSettingPermission
	{
		get
		{
			if (ViewState["IsSettingPermission"] == null)
			{
				return false;
			}
			return (bool)ViewState["IsSettingPermission"];
		}
		set
		{
			ViewState["IsSettingPermission"] = value;
		}
	}

	public IList<SecureStoreServiceClaim> AdminClaims
	{
		get
		{
			return adminClaims;
		}
		set
		{
			adminClaims = value;
		}
	}

	public TargetApplicationClaims CurrentApplicationClaims
	{
		get
		{
			return applicationClaims;
		}
		set
		{
			applicationClaims = value;
		}
	}

	public TargetApplicationType CurrentApplicationType
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (TargetApplicationType)ViewState["ApplicationType"];
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			ViewState["ApplicationType"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		bool flag = false;
		bool flag2 = true;
		if (IsPartitioned)
		{
			administratorPicker.ForceClaims = false;
			groupPicker.ForceClaims = false;
			ticketRedeemerPicker.ForceClaims = false;
		}
		if (IsSettingPermission)
		{
			((Control)(object)idTicketRedeemers).Visible = false;
			((Control)(object)idGroupMembers).Visible = false;
		}
		else
		{
			flag = SSSAdminHelper.IsIndividualType(CurrentApplicationType);
			((Control)(object)groupPicker).Visible = !flag;
			((Control)(object)idGroupMembers).Visible = !flag;
			flag2 = SSSAdminHelper.IsTicketingType(CurrentApplicationType);
			((Control)(object)ticketRedeemerPicker).Visible = flag2;
			((Control)(object)idTicketRedeemers).Visible = flag2;
		}
		if (Page.IsPostBack)
		{
			return;
		}
		if (IsSettingPermission)
		{
			((EntityEditor)administratorPicker).UpdateEntities(SSSAdminHelper.ConstructPickerEntityList(adminClaims));
		}
		else if (ControlMode == AdminMode.Edit)
		{
			((EntityEditor)administratorPicker).UpdateEntities(SSSAdminHelper.ConstructPickerEntityList(applicationClaims.AdministratorClaims));
			if (!flag)
			{
				((EntityEditor)groupPicker).UpdateEntities(SSSAdminHelper.ConstructPickerEntityList(applicationClaims.GroupClaims, out var hasSystemClaim));
				if (hasSystemClaim)
				{
					HasSystemClaim = true;
				}
			}
			if (flag2)
			{
				((EntityEditor)ticketRedeemerPicker).UpdateEntities(SSSAdminHelper.ConstructPickerEntityList(applicationClaims.TicketRedeemerClaims));
			}
		}
		if (IsPartitioned)
		{
			((Literal)(object)TargetAppAdminDescription).Text = Resources.ResourceManager.GetString("SSSAdmin_TargetAppAdminsDescription", CultureInfo.CurrentUICulture);
		}
	}

	public TargetApplicationClaims GetApplicationClaims()
	{
		//IL_0036: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		((EntityEditor)administratorPicker).Validate();
		if (IsSettingPermission)
		{
			try
			{
				List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>();
				ConstructClaimsBasedOnPickerEntities(list, ((EntityEditor)administratorPicker).ResolvedEntities);
				return new TargetApplicationClaims((IList<SecureStoreServiceClaim>)list, (IList<SecureStoreServiceClaim>)null, (IList<SecureStoreServiceClaim>)null);
			}
			catch (SecureStoreException ex)
			{
				SecureStoreException ex2 = ex;
				SPUtility.TransferToErrorPage(((Exception)(object)ex2).Message);
			}
			return null;
		}
		return ConstructClaims(CurrentApplicationType);
	}

	private TargetApplicationClaims ConstructClaims(TargetApplicationType appType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>();
		ConstructClaimsBasedOnPickerEntities(list, ((EntityEditor)administratorPicker).ResolvedEntities);
		List<SecureStoreServiceClaim> list2 = null;
		if (!SSSAdminHelper.IsIndividualType(appType))
		{
			((EntityEditor)groupPicker).Validate();
			list2 = new List<SecureStoreServiceClaim>();
			ConstructClaimsBasedOnPickerEntities(list2, ((EntityEditor)groupPicker).ResolvedEntities);
			if (HasSystemClaim)
			{
				list2.Add(SecureStoreServiceClaim.SystemClaim);
			}
		}
		List<SecureStoreServiceClaim> list3 = null;
		if (SSSAdminHelper.IsTicketingType(appType))
		{
			((EntityEditor)ticketRedeemerPicker).Validate();
			list3 = new List<SecureStoreServiceClaim>();
			ConstructClaimsBasedOnPickerEntities(list3, ((EntityEditor)ticketRedeemerPicker).ResolvedEntities);
		}
		return new TargetApplicationClaims((IList<SecureStoreServiceClaim>)list, (IList<SecureStoreServiceClaim>)list2, (IList<SecureStoreServiceClaim>)list3);
	}

	private static void ConstructClaimsBasedOnPickerEntities(List<SecureStoreServiceClaim> claimList, ArrayList entityList)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		if (claimList == null)
		{
			throw new ArgumentNullException("claimList");
		}
		if (entityList == null)
		{
			throw new ArgumentNullException("entityList");
		}
		foreach (PickerEntity entity in entityList)
		{
			PickerEntity val = entity;
			if (val.Claim == null)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Claim is null on the resolved pickerentity.");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("SSSAdmin_CannotFinishOperation", CultureInfo.CurrentUICulture));
			}
			SecureStoreServiceClaim item = new SecureStoreServiceClaim(val.Claim);
			claimList.Add(item);
		}
	}
}
