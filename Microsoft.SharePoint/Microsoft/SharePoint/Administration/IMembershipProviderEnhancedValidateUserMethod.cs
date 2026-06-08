using System;
using System.Collections;
using System.Web.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DE2 RID: 7650
	public interface IMembershipProviderEnhancedValidateUserMethod
	{
		// Token: 0x06012E58 RID: 77400
		bool ValidateUser(string username, string password, out MembershipUser user, Hashtable properties);
	}
}
