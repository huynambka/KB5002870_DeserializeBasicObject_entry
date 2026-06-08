using System;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Administration;

namespace Microsoft.SharePoint.Portal.SiteDirectory;

[Obfuscation(Exclude = true, ApplyToMembers = false)]
internal sealed class SiteDirectorySQMUtility
{
	[Obfuscation(Exclude = true)]
	internal static void RegisterDataPoints()
	{
		RegisterNumberOfCategoriesInMasterSiteDirectory();
	}

	internal static void RegisterNumberOfCategoriesInMasterSiteDirectory()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		uint num = 0u;
		PortalService portalService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PortalService>(string.Empty);
		if ((SPPersistedObject)(object)portalService == (SPPersistedObject)null)
		{
			portalService = new PortalService(string.Empty, SPFarm.Local);
		}
		string masterSiteDirectoryLocation = SiteDirectoryUtil.GetMasterSiteDirectoryLocation(portalService);
		Guid SiteId = Guid.Empty;
		Guid WebId = Guid.Empty;
		SiteDirectoryUtil.GetSiteDirectoryIds(masterSiteDirectoryLocation, out SiteId, out WebId);
		if (SiteId == Guid.Empty || WebId == Guid.Empty)
		{
			SQM.AddTo1WideStream(SQMDP.DATAID_SITEDIRECTORYNUMCATS, num);
			return;
		}
		SPSite val = new SPSite(SiteId);
		try
		{
			SPWeb val2 = val.OpenWeb(WebId);
			try
			{
				SPList siteDirectoryList = SiteDirectoryUtil.GetSiteDirectoryList(val2);
				if (siteDirectoryList == null)
				{
					SQM.AddTo1WideStream(SQMDP.DATAID_SITEDIRECTORYNUMCATS, num);
					return;
				}
				foreach (SPField item in (SPBaseCollection)siteDirectoryList.Fields)
				{
					SPField val3 = item;
					if ((int)val3.Type == 6 || (int)val3.Type == 15)
					{
						num = checked(num + 1);
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SQM.AddTo1WideStream(SQMDP.DATAID_SITEDIRECTORYNUMCATS, num);
	}
}
