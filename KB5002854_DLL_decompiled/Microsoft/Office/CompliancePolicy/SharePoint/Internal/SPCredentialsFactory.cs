using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCredentialsFactory : ICredentialsFactory
{
	public ICredentials GetCredential(TenantContext tenantContext)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ICredentials result = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			string tenantContextInfo = tenantContext.TenantContextInfo;
			SPSite val = new SPSite(tenantContextInfo, SPUserToken.SystemAccount);
			try
			{
				Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(val);
				if (msoTenantId.HasValue)
				{
					SPServiceContext context = SPServiceContext.GetContext(val);
					SPServiceContextScope val2 = new SPServiceContextScope(context);
					try
					{
						result = (ICredentials)SPOAuth2BearerCredentials.Create((string)null, msoTenantId.Value.ToString());
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				string text = string.Format(CultureInfo.InvariantCulture, "Unified Policy Sync: Mso tenant Id is not found for site {0}", new object[1] { val.Url });
				ULS.SendTraceTag(5830495u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0}", text);
				throw new SyncAgentPermanentException(text);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return result;
	}

	public ICredentials GetCredential(Guid tenantId)
	{
		throw new NotImplementedException();
	}

	public X509Certificate2 GetCredential(string certificateSubject)
	{
		if (string.IsNullOrEmpty(certificateSubject))
		{
			throw new ArgumentException("certificateSubject");
		}
		X509Certificate2Collection x509Certificate2Collection = null;
		X509Store x509Store = null;
		X509Certificate2 x509Certificate = null;
		try
		{
			x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
			x509Store.Open(OpenFlags.OpenExistingOnly);
			x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindBySubjectDistinguishedName, certificateSubject, validOnly: false);
			if (x509Certificate2Collection == null || x509Certificate2Collection.Count == 0)
			{
				throw new ArgumentException("The cert " + certificateSubject + " is not found", "certificateSubject");
			}
			return x509Certificate2Collection[0];
		}
		catch (CryptographicException ex)
		{
			throw new SyncAgentTransientException(ex.Message, ex);
		}
		finally
		{
			x509Store?.Close();
		}
	}
}
