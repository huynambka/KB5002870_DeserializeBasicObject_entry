using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.SharePoint.WebControls;

internal sealed class SPAdministrationPermissionsValidator
{
	private const string Office365configuration = "/office365configuration.aspx";

	private const string Cloudconfiguration = "/_admin/cloudconfiguration.aspx";

	private bool m_FarmAdmin;

	private bool m_DelegatedAdmin;

	private bool m_MachineAdmin;

	internal SPAdministrationPermissionsValidator()
	{
		m_FarmAdmin = CurrentUserIsAdministrator((AdminType)0);
		m_DelegatedAdmin = CurrentUserIsAdministrator((AdminType)1);
		m_MachineAdmin = CurrentUserIsAdministrator((AdminType)2);
	}

	internal bool ValidateCustomActionGroup(SPCustomActionGroupElement customActionGroup)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (customActionGroup == null)
		{
			throw new ArgumentNullException("customActionGroup");
		}
		if (SPGlobal.IsSPO && customActionGroup.UrlAction != null && customActionGroup.UrlAction.Equals("/office365configuration.aspx", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return CheckPermissionForCurrentUser(customActionGroup.RequiredAdmin);
	}

	internal bool ValidateCustomAction(SPCustomActionElement customAction)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (customAction == null)
		{
			throw new ArgumentNullException("customAction");
		}
		if (SPGlobal.IsSPO && customAction.ServerRelativeUrlAction != null && customAction.ServerRelativeUrlAction.Equals("/_admin/cloudconfiguration.aspx", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return CheckPermissionForCurrentUser(customAction.RequiredAdmin);
	}

	private bool CheckPermissionForCurrentUser(AdminType adminType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between I4 and Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between I4 and Unknown
		bool result = false;
		if ((int)adminType == 0 && m_FarmAdmin)
		{
			result = true;
		}
		else if (2 == (int)adminType && m_MachineAdmin)
		{
			result = true;
		}
		else if (1 == (int)adminType && (m_DelegatedAdmin || m_FarmAdmin))
		{
			result = true;
		}
		return result;
	}

	private static bool CurrentUserIsAdministrator(AdminType adminType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between I4 and Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between I4 and Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		bool result = false;
		if ((int)adminType == 0)
		{
			SPFarm local = SPFarm.Local;
			SPRequestAny requestAny = SPFarm.RequestAny;
			try
			{
				if ((SPPersistedObject)null == (SPPersistedObject)(object)local || requestAny == null)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				result = local.CurrentUserIsAdministrator() || requestAny.Request.IsCurrentUserMachineAdmin();
			}
			finally
			{
				((IDisposable)requestAny)?.Dispose();
			}
		}
		else if (1 == (int)adminType)
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				SPGroup delegatedAdmins = SPCentralAdministrationAcl.DelegatedAdmins;
				if (delegatedAdmins != null && delegatedAdmins.ContainsCurrentUser)
				{
					result = true;
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else if (2 == (int)adminType)
		{
			SPRequestAny requestAny2 = SPFarm.RequestAny;
			try
			{
				if (requestAny2 == null)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				result = requestAny2.Request.IsCurrentUserMachineAdmin();
			}
			finally
			{
				((IDisposable)requestAny2)?.Dispose();
			}
		}
		return result;
	}
}
