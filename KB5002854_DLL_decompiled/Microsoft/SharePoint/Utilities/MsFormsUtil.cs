using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class MsFormsUtil
{
	private const string FormServicePlan = "OfficeForms";

	internal static bool IsLicensedForMicrosoftForms(this SPUser spUser)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (spUser == null)
		{
			throw new ArgumentException(null, "spUser");
		}
		bool result = false;
		try
		{
			DirectorySession val = new DirectorySession();
			string text = spUser.LoginName;
			IEnumerable<User> enumerable = null;
			UserRequestSchema val2 = new UserRequestSchema();
			((RequestSchema)val2).Properties.Add(User.BuiltInSchema.Properties.AssignedPlans);
			if (SPClaimEncodingManager.IsEncodedClaim(spUser.LoginName))
			{
				text = SPClaimEncodingManager.DecodeClaim(text).Value;
			}
			using (new SPMonitoredScope("SPUser.IsLicensedForMicrosoftForms: Getting user", TraceSeverity.Medium))
			{
				List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
				list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, text));
				List<KeyValuePair<string, object>> list2 = list;
				enumerable = val.GetUsers((IEnumerable<KeyValuePair<string, object>>)list2, (MatchOption)0, val2);
			}
			if (enumerable == null || !enumerable.Any())
			{
				ULS.SendTraceTag(20813520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForMicrosoftForms: Unable to get user from directory. AccountName: [{0}].", text);
			}
			else if (enumerable.Count() != 1)
			{
				ULS.SendTraceTag(20813521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForMicrosoftForms: Number of users returned [{0}]. AccountName: [{1}].", enumerable.Count(), text);
			}
			else
			{
				User val3 = enumerable.FirstOrDefault();
				if (val3 != null && val3.AssignedPlans != null)
				{
					result = val3.AssignedPlans.Where((AssignedPlan plan) => plan.IsEnabled).Any((AssignedPlan plan) => plan.Service.Equals("OfficeForms", StringComparison.OrdinalIgnoreCase));
				}
				else
				{
					ULS.SendTraceTag(20813522u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForMicrosoftForms: User or AssignedPlans property is null. Federated User Id: [{0}]. AccountName: [{1}].", (val3 != null) ? ((DirectoryObject)val3).Id : Guid.Empty, text);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20813523u, ULSCat.msoulscat_WSS_General, ex, "SPUser.IsLicensedForMicrosoftForms: Exception while checking for license. AccountName: [{0}]", spUser.LoginName);
		}
		return result;
	}
}
