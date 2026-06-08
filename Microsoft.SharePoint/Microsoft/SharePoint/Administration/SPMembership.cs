using System;
using System.Globalization;
using System.Text;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DE3 RID: 7651
	internal static class SPMembership
	{
		// Token: 0x06012E59 RID: 77401 RVA: 0x007451E8 File Offset: 0x007433E8
		public static MembershipProvider GetMembershipProvider(string membershipProviderName)
		{
			MembershipProvider membershipProvider = null;
			if (membershipProviderName == null)
			{
				ULS.SendTraceTag(6296225U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The membershipProviderName is null. Stack: '{0}'.", new object[] { SPMembership.GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected) });
			}
			else if (string.IsNullOrEmpty(membershipProviderName))
			{
				ULS.SendTraceTag(6296226U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The membershipProviderName is empty. Stack: '{0}'.", new object[] { SPMembership.GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected) });
			}
			else if (Membership.Providers == null)
			{
				ULS.SendTraceTag(6296227U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The System.Web.Security.Membership.Providers is null. MembershipProviderName: '{0}', Stack: '{1}'.", new object[]
				{
					membershipProviderName,
					SPMembership.GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected)
				});
			}
			else if (Membership.Providers.Count == 0)
			{
				ULS.SendTraceTag(6296256U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The System.Web.Security.Membership.Providers is empty. MembershipProviderName: '{0}', Stack: '{1}'.", new object[]
				{
					membershipProviderName,
					SPMembership.GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected)
				});
			}
			else if ((membershipProvider = Membership.Providers[membershipProviderName]) == null)
			{
				ULS.SendTraceTag(6296257U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The System.Web.Security.Membership.Providers does not have a provider matching name. MembershipProviderName: '{0}', ConfiguredProviders: '{1}', Stack: '{2}'.", new object[]
				{
					membershipProviderName,
					SPMembership.GetConfiguredProviderNamesForLoggin(),
					SPMembership.GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected)
				});
			}
			else
			{
				ULS.SendTraceTag(6296258U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Found membership provider with name. Name: '{0}'.", new object[] { membershipProviderName });
			}
			return membershipProvider;
		}

		// Token: 0x06012E5A RID: 77402 RVA: 0x00745360 File Offset: 0x00743560
		private static string GetErrorStack(ULSCat category, ULSTraceLevel level)
		{
			string text = null;
			try
			{
				text = SPUtility.StackTraceString(category, level);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6296259U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception trying to load the stack trace. Exception: '{0}'.", new object[] { ex });
				text = "Error getting stack.";
			}
			return text;
		}

		// Token: 0x06012E5B RID: 77403 RVA: 0x007453B8 File Offset: 0x007435B8
		private static string GetConfiguredProviderNamesForLoggin()
		{
			string text = null;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (Membership.Providers == null)
				{
					stringBuilder.Append("System.Web.Security.Membership.Providers is null.");
					text = stringBuilder.ToString();
				}
				else if (Membership.Providers.Count == 0)
				{
					stringBuilder.Append("System.Web.Security.Membership.Providers is empty.");
					text = stringBuilder.ToString();
				}
				else
				{
					bool flag = true;
					foreach (object obj in Membership.Providers)
					{
						MembershipProvider membershipProvider = (MembershipProvider)obj;
						if (!flag)
						{
							stringBuilder.Append(", ");
						}
						if (membershipProvider == null)
						{
							stringBuilder.Append("Null membership provider configured");
						}
						else if (membershipProvider.Name == null)
						{
							stringBuilder.Append("Membership provider with null name configured");
						}
						else if (string.IsNullOrEmpty(membershipProvider.Name))
						{
							stringBuilder.Append("Membership provider with empty name configured");
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Membership provider '{0}' of type '{1}' configured", new object[]
							{
								membershipProvider.Name,
								membershipProvider.GetType().FullName
							});
						}
						flag = false;
					}
					stringBuilder.Append(".");
					text = stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6296260U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception trying to load the list of configured providers. Exception: '{0}'.", new object[] { ex });
				text = "Error building membership provider log string.";
			}
			return text;
		}
	}
}
