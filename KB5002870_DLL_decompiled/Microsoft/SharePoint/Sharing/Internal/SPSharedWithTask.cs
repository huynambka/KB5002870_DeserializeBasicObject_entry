using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.Internal;

internal class SPSharedWithTask : ISharingAsyncTask
{
	private List<int> _sharedWithPrincipalIds = new List<int>();

	public bool HasWorkToDo
	{
		get
		{
			if (_sharedWithPrincipalIds.Count == 0)
			{
				ULS.SendTraceTag(25515016u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SharedWithPrincipalIds is empty. No work to do.");
				return false;
			}
			return true;
		}
	}

	internal SPSharedWithTask(IEnumerable<SPUser> sharedWithPrincipals)
	{
		if (sharedWithPrincipals != null)
		{
			_sharedWithPrincipalIds.AddRange(sharedWithPrincipals.Select((SPUser user) => user.ID));
		}
		else
		{
			ULS.SendTraceTag(25515015u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharedWithPrincipals is null.");
		}
	}

	public bool Run(SPWeb web, SPListItem listItem)
	{
		bool flag = true;
		SPUser[] array = new SPUser[_sharedWithPrincipalIds.Count];
		int num = 0;
		foreach (int sharedWithPrincipalId in _sharedWithPrincipalIds)
		{
			array[num] = web.SiteUsers.GetByID(sharedWithPrincipalId);
			num++;
		}
		List<string> newlyAddedLoginNames = null;
		SPFieldUserValueCollection sharedWithUsersFieldValue = SPSharedWithHelper.AddPrincipalsToSharedWithField(web, listItem, array, additivePermissions: true, out newlyAddedLoginNames);
		if (newlyAddedLoginNames != null && newlyAddedLoginNames.Count > 0)
		{
			flag = SPSharedWithUserCacheHelper.AddToSharedWithUserCache(web, listItem, sharedWithUsersFieldValue, newlyAddedLoginNames);
			ULS.SendTraceTag(25515017u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AddToSharedWithUserCache returned [{0}].", flag);
		}
		return flag;
	}
}
