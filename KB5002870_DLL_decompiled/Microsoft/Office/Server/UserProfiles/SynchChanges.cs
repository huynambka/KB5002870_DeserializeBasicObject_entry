using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class SynchChanges
{
	internal bool ChangesValid
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPChangeToken LastChangeToken
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Dictionary<Guid, List<SPChange>>.KeyCollection UserSynchSites
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SynchChanges(Microsoft.Office.Server.UserProfiles.LogObj logObj, SPContentDatabase cdb, SPChangeToken lastChangeToken)
	{
	}

	internal static IEnumerable<SPChange> AllCDBChangesFromQuery(Microsoft.Office.Server.UserProfiles.LogObj logObj, SPContentDatabase cdb, SPChangeQuery query)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void EnsureChanges(string strFirstChangeToken, bool bSweepSynch, bool ignoreIsActive)
	{
	}

	internal void ChangesForSite(Guid siteID, out List<SPChange> changesUser, out List<SPChange> changesMembership)
	{
	}

	internal bool SiteWasRestored(Guid siteID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool SiteWasRestored(SPSite site, SPChangeToken changeFirst)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ChangesForSite(SPSite site, SPChangeToken changeFirst, out List<SPChange> changesUser, out List<SPChange> changesMembership)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
