using System;
using System.Data;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public class ProjectSiteCollectionDefaultSettings
{
	private DataRow settings;

	private Guid eptUid;

	private Guid PWASiteId;

	private Guid PWAWebId;

	private string PWARelativeUrl;

	internal ProjectSiteCollectionDefaultSettings()
	{
	}

	internal ProjectSiteCollectionDefaultSettings(DAL dal, Guid eptUid)
	{
		if (dal == null)
		{
			throw new ArgumentNullException("DAL");
		}
		if (Guid.Empty.Equals(eptUid))
		{
			throw new ArgumentNullException("eptUid");
		}
		DataSet projectSiteSettings = dal.Operational.Workflow.GetProjectSiteSettings(eptUid);
		if (projectSiteSettings.Tables[0].Rows.Count > 0)
		{
			settings = projectSiteSettings.Tables[0].Rows[0];
		}
		this.eptUid = eptUid;
		PWASiteId = dal.Context.SiteId;
		PWAWebId = dal.Context.PWAWebId;
	}

	internal Guid GetSiteCollectionGuid()
	{
		if (settings == null)
		{
			return Guid.Empty;
		}
		if (string.IsNullOrEmpty(settings["WSTS_SERVER_UID"].ToString()))
		{
			ULS.SendTraceTag(22896980u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "EPT [{0}] does not have WSTS_SERVER_UID", eptUid);
			return PWASiteId;
		}
		Guid.TryParse(settings["WSTS_SERVER_UID"].ToString(), out var result);
		return result;
	}

	internal string GetSiteCollectionUrl()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (settings == null)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(settings["WSTS_SERVER_UID"].ToString()))
		{
			if (PWARelativeUrl == null)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Expected O, but got Unknown
						SPSite val2 = new SPSite(PWASiteId);
						try
						{
							string serverRelativeUrl = val2.OpenWeb(PWAWebId).ServerRelativeUrl;
							PWARelativeUrl = serverRelativeUrl.TrimStart('/');
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			return PWARelativeUrl;
		}
		return settings["WSS_SERVER_URL"].ToString();
	}

	internal int GetDefaultLanguage()
	{
		if (settings == null)
		{
			return 0;
		}
		int result = 0;
		int.TryParse(settings["WSS_DEFAULT_LANGUAGE"].ToString(), out result);
		return result;
	}

	internal string GetTemplateName()
	{
		if (settings == null)
		{
			return string.Empty;
		}
		return settings["ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME"].ToString();
	}
}
