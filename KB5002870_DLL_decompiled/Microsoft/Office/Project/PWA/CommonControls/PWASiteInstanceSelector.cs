using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class PWASiteInstanceSelector : ContextSelector<object>
{
	protected override string NavigateUrl => "/_admin/PWA/SelectPWAInstance.aspx";

	protected override string TypeName => PJUtility.GetLocalizedString("WEBCONTROLS_PWA_SELECTOR_TYPE_NAME");

	protected override string Key => "siteId";

	public override string CurrentName
	{
		get
		{
			if (base.CurrentItem != null)
			{
				return ((ProjectInstance)base.CurrentItem).Url;
			}
			return string.Empty;
		}
	}

	protected override void OnContextChange(EventArgs e)
	{
		if (SPContext.GetContext(((Control)(object)this).Context).Site.WebApplication.IsAdministrationWebApplication)
		{
			base.OnContextChange(e);
		}
	}

	protected override object GetItem()
	{
		try
		{
			if (!((Control)(object)this).Visible)
			{
				ULS.SendTraceTag(7144711u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Control is not visible, returning null");
				return null;
			}
			if (string.IsNullOrEmpty(base.CurrentId))
			{
				string currentId = HttpContext.Current.Request.QueryString["siteId"];
				base.CurrentId = currentId;
			}
			return GetProjectWebInstanceForSiteId(base.CurrentId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(70978u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Exception while selecting object. It is possible that the object no longer exists. Error {0}", ex);
			return null;
		}
	}

	protected override string DefaultSelectionId()
	{
		if (!((Control)(object)this).Visible)
		{
			return null;
		}
		Guid siteIdForCurrentRequest = GetSiteIdForCurrentRequest();
		if (siteIdForCurrentRequest == Guid.Empty)
		{
			return null;
		}
		return siteIdForCurrentRequest.ToString(null, CultureInfo.InvariantCulture);
	}

	internal static Guid GetSiteIdForCurrentRequest()
	{
		if (HttpContext.Current == null)
		{
			return Guid.Empty;
		}
		if (!SPContext.GetContext(HttpContext.Current).Site.WebApplication.IsAdministrationWebApplication)
		{
			return Guid.Empty;
		}
		return GetProjectWebInstanceForSiteId(HttpContext.Current.Request.QueryString["siteId"])?.SiteId ?? Guid.Empty;
	}

	private static ProjectInstance GetProjectWebInstanceForSiteId(string siteId)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Guid guid = Guid.Empty;
		if (!string.IsNullOrEmpty(siteId))
		{
			guid = new Guid(siteId);
		}
		if (guid != Guid.Empty)
		{
			try
			{
				SPSite val = new SPSite(guid, (SPUrlZone)0, SPUserToken.SystemAccount);
				try
				{
					ProjectInstance projectWebInstance = new ProjectInstance(val);
					return GetValidProjectWebInstanceForSiteId(projectWebInstance);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException)
			{
				throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PWA_INSTANCE_MISSING_SITE"));
			}
			catch (ProjectInstanceNotFoundException)
			{
				return null;
			}
		}
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)PsiService.Local).Applications)
		{
			PsiServiceApplication psiServiceApplication = item as PsiServiceApplication;
			if ((SPPersistedObject)(object)psiServiceApplication != (SPPersistedObject)null)
			{
				ProjectInstance firstValidInstance = ProjectInstanceManager.GetFirstValidInstance(psiServiceApplication);
				if (firstValidInstance != null)
				{
					return GetValidProjectWebInstanceForSiteId(firstValidInstance);
				}
			}
		}
		return null;
	}

	private static ProjectInstance GetValidProjectWebInstanceForSiteId(ProjectInstance projectWebInstance)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!projectWebInstance.IsOnline)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PWA_INSTANCE_OFFLINE"));
		}
		return projectWebInstance;
	}
}
