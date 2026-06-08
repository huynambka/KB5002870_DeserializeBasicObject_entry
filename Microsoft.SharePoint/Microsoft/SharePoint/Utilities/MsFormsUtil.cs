using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002192 RID: 8594
	internal static class MsFormsUtil
	{
		// Token: 0x060151F7 RID: 86519 RVA: 0x00823070 File Offset: 0x00821270
		internal static bool IsLicensedForMicrosoftForms(this SPUser spUser)
		{
			if (spUser == null)
			{
				throw new ArgumentException(null, "spUser");
			}
			bool flag = false;
			try
			{
				DirectorySession directorySession = new DirectorySession();
				string text = spUser.LoginName;
				IEnumerable<User> enumerable = null;
				UserRequestSchema userRequestSchema = new UserRequestSchema();
				userRequestSchema.Properties.Add(User.BuiltInSchema.Properties.AssignedPlans);
				if (SPClaimEncodingManager.IsEncodedClaim(spUser.LoginName))
				{
					text = SPClaimEncodingManager.DecodeClaim(text).Value;
				}
				using (new SPMonitoredScope("SPUser.IsLicensedForMicrosoftForms: Getting user", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>
					{
						new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, text)
					};
					enumerable = directorySession.GetUsers(list, MatchOption.Exact, userRequestSchema);
				}
				if (enumerable == null || !enumerable.Any<User>())
				{
					ULS.SendTraceTag(20813520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForMicrosoftForms: Unable to get user from directory. AccountName: [{0}].", new object[] { text });
				}
				else if (enumerable.Count<User>() != 1)
				{
					ULS.SendTraceTag(20813521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForMicrosoftForms: Number of users returned [{0}]. AccountName: [{1}].", new object[]
					{
						enumerable.Count<User>(),
						text
					});
				}
				else
				{
					User user = enumerable.FirstOrDefault<User>();
					if (user != null && user.AssignedPlans != null)
					{
						flag = user.AssignedPlans.Where<AssignedPlan>((AssignedPlan plan) => plan.IsEnabled).Any<AssignedPlan>((AssignedPlan plan) => plan.Service.Equals("OfficeForms", StringComparison.OrdinalIgnoreCase));
					}
					else
					{
						ULS.SendTraceTag(20813522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForMicrosoftForms: User or AssignedPlans property is null. Federated User Id: [{0}]. AccountName: [{1}].", new object[]
						{
							(user != null) ? user.Id : Guid.Empty,
							text
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20813523U, ULSCat.msoulscat_WSS_General, ex, "SPUser.IsLicensedForMicrosoftForms: Exception while checking for license. AccountName: [{0}]", new object[] { spUser.LoginName });
			}
			return flag;
		}

		// Token: 0x0400DBE8 RID: 56296
		private const string FormServicePlan = "OfficeForms";
	}
}
