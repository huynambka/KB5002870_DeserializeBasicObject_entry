using System;
using System.Globalization;
using System.Text;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPMembership
{
	public static MembershipProvider GetMembershipProvider(string membershipProviderName)
	{
		MembershipProvider result = null;
		if (membershipProviderName == null)
		{
			ULS.SendTraceTag(6296225u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The membershipProviderName is null. Stack: '{0}'.", GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected));
		}
		else if (string.IsNullOrEmpty(membershipProviderName))
		{
			ULS.SendTraceTag(6296226u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The membershipProviderName is empty. Stack: '{0}'.", GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected));
		}
		else if (Membership.Providers == null)
		{
			ULS.SendTraceTag(6296227u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The System.Web.Security.Membership.Providers is null. MembershipProviderName: '{0}', Stack: '{1}'.", membershipProviderName, GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected));
		}
		else if (Membership.Providers.Count == 0)
		{
			ULS.SendTraceTag(6296256u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The System.Web.Security.Membership.Providers is empty. MembershipProviderName: '{0}', Stack: '{1}'.", membershipProviderName, GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected));
		}
		else if ((result = Membership.Providers[membershipProviderName]) == null)
		{
			ULS.SendTraceTag(6296257u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The System.Web.Security.Membership.Providers does not have a provider matching name. MembershipProviderName: '{0}', ConfiguredProviders: '{1}', Stack: '{2}'.", membershipProviderName, GetConfiguredProviderNamesForLoggin(), GetErrorStack(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected));
		}
		else
		{
			ULS.SendTraceTag(6296258u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Found membership provider with name. Name: '{0}'.", membershipProviderName);
		}
		return result;
	}

	private static string GetErrorStack(ULSCat category, ULSTraceLevel level)
	{
		string text = null;
		try
		{
			return SPUtility.StackTraceString(category, level);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6296259u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception trying to load the stack trace. Exception: '{0}'.", ex);
			return "Error getting stack.";
		}
	}

	private static string GetConfiguredProviderNamesForLoggin()
	{
		string text = null;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Membership.Providers == null)
			{
				stringBuilder.Append("System.Web.Security.Membership.Providers is null.");
				return stringBuilder.ToString();
			}
			if (Membership.Providers.Count == 0)
			{
				stringBuilder.Append("System.Web.Security.Membership.Providers is empty.");
				return stringBuilder.ToString();
			}
			bool flag = true;
			foreach (MembershipProvider provider in Membership.Providers)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				if (provider == null)
				{
					stringBuilder.Append("Null membership provider configured");
				}
				else if (provider.Name == null)
				{
					stringBuilder.Append("Membership provider with null name configured");
				}
				else if (string.IsNullOrEmpty(provider.Name))
				{
					stringBuilder.Append("Membership provider with empty name configured");
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Membership provider '{0}' of type '{1}' configured", new object[2]
					{
						provider.Name,
						provider.GetType().FullName
					});
				}
				flag = false;
			}
			stringBuilder.Append(".");
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6296260u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception trying to load the list of configured providers. Exception: '{0}'.", ex);
			return "Error building membership provider log string.";
		}
	}
}
