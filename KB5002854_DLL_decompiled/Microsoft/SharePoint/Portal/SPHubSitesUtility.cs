using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "CEF2007C-C2EB-461E-9FFC-3F90AD6B05F0", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPHubSitesUtility
{
	[ClientCallableMethod(RequiredRight = ResourceRight.None, IsBeta = true)]
	public SPHubSitesUtility()
	{
	}

	[ClientCallableMethod(Name = "GetHubSites", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal List<SPHubSite> GetHubSites()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		if (SPContext.Current == null)
		{
			throw new NotSupportedException();
		}
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DepartmentNav))
		{
			throw new SPExperimentalFeatureException();
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetHubSites", TaggingUtilities.ReserveTag(24404998u), TaggingUtilities.ReserveTag(24404999u), TaggingUtilities.ReserveTag(24405000u), (SPLogType)0);
		List<SPHubSite> list = new List<SPHubSite>();
		SPHubSiteCollection val = SPHubSiteCollection.Load();
		if (val != null && ((SPBaseCollection)val).Count > 0)
		{
			AudienceLoader audienceLoader = AudienceLoader.GetAudienceLoader();
			foreach (SPHubSite item in (SPBaseCollection)val)
			{
				SPHubSite val2 = item;
				if (string.IsNullOrEmpty(val2.Targets) || AudienceManager.IsCurrentUserInAudienceOf(audienceLoader, val2.Targets, showUntargetedAudience: true))
				{
					list.Add(val2);
				}
			}
		}
		sPReliabilityMonitor.Success();
		return list;
	}
}
