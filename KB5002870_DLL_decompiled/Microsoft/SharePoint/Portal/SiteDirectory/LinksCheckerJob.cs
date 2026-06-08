using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteDirectory;

[Guid("BB3F67EA-77DD-4e3f-935B-6E553D5EC5B7")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LinksCheckerJob : SPJobDefinition
{
	public const string JobName = "SPS-SiteDirectoryLinksChecker";

	[Persisted]
	private string _SiteDirectoryConfig;

	[Persisted]
	private bool _IsMetaDataSyncEnabled;

	public override string DisplayName => StringResourceManager.GetString((LocStringId)6590);

	public string SiteDirectoryConfig
	{
		get
		{
			return _SiteDirectoryConfig;
		}
		set
		{
			_SiteDirectoryConfig = value;
		}
	}

	public bool IsMetaDataSyncEnabled
	{
		get
		{
			return _IsMetaDataSyncEnabled;
		}
		set
		{
			_IsMetaDataSyncEnabled = value;
		}
	}

	public LinksCheckerJob()
	{
	}

	internal LinksCheckerJob(SPService service)
		: base("SPS-SiteDirectoryLinksChecker", service, (SPServer)null, (SPJobLockType)2)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(926507629u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "Begin LinksCheckerJob.Execute");
		try
		{
			if (SiteDirectoryConfig == null || string.IsNullOrEmpty(SiteDirectoryConfig.Trim()))
			{
				ULS.SendTraceTag(926507630u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Verbose, "SiteDirectoryConfig was empty or null");
				return;
			}
			string[] viewUrls = GetViewUrls();
			if (viewUrls.Length == 0)
			{
				throw new LinksCheckerException(string.Format(CultureInfo.InvariantCulture, "SiteDirectoryConfig '{0}' has an incorrect format", new object[1] { SiteDirectoryConfig }));
			}
			string[] array = viewUrls;
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text.Trim()))
				{
					ULS.SendTraceTag(926507631u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "Checking broken links for '{0}'", text);
					CheckBrokenLinks(text);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(926507632u, ULSCat.msoulscat_SPS_SiteDirectory, ex, "An exception occurred in LinksCheckerJob.Execute");
			ULSEvent.eventSpsSiteDirectoryScanJob_Failure.Send(ex.ToString());
			throw;
		}
		finally
		{
			ULS.SendTraceTag(926507634u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "End LinksCheckerJob.Execute");
		}
	}

	public string[] GetViewUrls()
	{
		return SiteDirectoryConfig.Split(',');
	}

	public void SetViewUrls(string[] viewUrls)
	{
		string text = string.Empty;
		if (viewUrls != null)
		{
			foreach (string text2 in viewUrls)
			{
				text = ((!string.IsNullOrEmpty(text.Trim())) ? (text + "," + text2) : text2);
			}
		}
		SiteDirectoryConfig = text;
	}

	internal void SetDefaults()
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("daily at 01:00:00");
		SiteDirectoryConfig = null;
		IsMetaDataSyncEnabled = false;
	}

	private void CheckBrokenLinks(string viewUrl)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		SPWeb currentWeb = null;
		SPList list = null;
		SPView viewHierarchy = SiteDirectoryUtil.GetViewHierarchy(viewUrl, out currentWeb, out list);
		try
		{
			int num = 0;
			SPQuery val = new SPQuery(viewHierarchy);
			val.ViewFields = "<FieldRef Name='URL'/><FieldRef Name='URLStatus'/>";
			do
			{
				SPListItemCollection items = list.GetItems(val);
				foreach (SPListItem item in (SPBaseCollection)items)
				{
					SPListItem site = item;
					LinksCheckerProtocol.CheckAndUpdateLinkStatus(site, IsMetaDataSyncEnabled);
					num = checked(num + 1);
				}
				val.ListItemCollectionPosition = items.ListItemCollectionPosition;
			}
			while (val.ListItemCollectionPosition != null);
		}
		finally
		{
			if (currentWeb != null)
			{
				SPSite site2 = currentWeb.Site;
				if (site2 != null)
				{
					site2.Close();
				}
				currentWeb.Close();
			}
		}
	}
}
