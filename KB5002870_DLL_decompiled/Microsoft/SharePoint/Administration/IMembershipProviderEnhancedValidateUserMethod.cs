using System.Collections;
using System.Web.Security;

namespace Microsoft.SharePoint.Administration;

public interface IMembershipProviderEnhancedValidateUserMethod
{
	bool ValidateUser(string username, string password, out MembershipUser user, Hashtable properties);
}
