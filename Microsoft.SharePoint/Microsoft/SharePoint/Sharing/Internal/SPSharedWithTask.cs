using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.Internal
{
	// Token: 0x02001EB6 RID: 7862
	internal class SPSharedWithTask : ISharingAsyncTask
	{
		// Token: 0x0601374E RID: 79694 RVA: 0x0077E76C File Offset: 0x0077C96C
		internal SPSharedWithTask(IEnumerable<SPUser> sharedWithPrincipals)
		{
			if (sharedWithPrincipals != null)
			{
				this._sharedWithPrincipalIds.AddRange(sharedWithPrincipals.Select<SPUser, int>((SPUser user) => user.ID));
				return;
			}
			ULS.SendTraceTag(25515015U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharedWithPrincipals is null.");
		}

		// Token: 0x17005E72 RID: 24178
		// (get) Token: 0x0601374F RID: 79695 RVA: 0x0077E7D2 File Offset: 0x0077C9D2
		public bool HasWorkToDo
		{
			get
			{
				if (this._sharedWithPrincipalIds.Count == 0)
				{
					ULS.SendTraceTag(25515016U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SharedWithPrincipalIds is empty. No work to do.");
					return false;
				}
				return true;
			}
		}

		// Token: 0x06013750 RID: 79696 RVA: 0x0077E7FC File Offset: 0x0077C9FC
		public bool Run(SPWeb web, SPListItem listItem)
		{
			bool flag = true;
			SPUser[] array = new SPUser[this._sharedWithPrincipalIds.Count];
			int num = 0;
			foreach (int num2 in this._sharedWithPrincipalIds)
			{
				array[num] = web.SiteUsers.GetByID(num2);
				num++;
			}
			List<string> list = null;
			SPFieldUserValueCollection spfieldUserValueCollection = SPSharedWithHelper.AddPrincipalsToSharedWithField(web, listItem, array, true, out list);
			if (list != null && list.Count > 0)
			{
				flag = SPSharedWithUserCacheHelper.AddToSharedWithUserCache(web, listItem, spfieldUserValueCollection, list);
				ULS.SendTraceTag(25515017U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AddToSharedWithUserCache returned [{0}].", new object[] { flag });
			}
			return flag;
		}

		// Token: 0x0400CAF8 RID: 51960
		private List<int> _sharedWithPrincipalIds = new List<int>();
	}
}
