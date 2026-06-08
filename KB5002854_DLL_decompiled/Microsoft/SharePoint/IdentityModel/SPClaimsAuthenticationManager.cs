using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.IdentityModel;

public class SPClaimsAuthenticationManager : ClaimsAuthenticationManager
{
	public override IClaimsPrincipal Authenticate(string resourceName, IClaimsPrincipal incomingPrincipal)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (incomingPrincipal == null)
		{
			throw new ArgumentNullException("incomingPrincipal");
		}
		IClaimsPrincipal result = null;
		SPMonitoredScope val = new SPMonitoredScope("SPClaimsAuthenticationManager.Authenticate");
		try
		{
			bool flag = true;
			IIdentity identity = ((IPrincipal)incomingPrincipal).Identity;
			IClaimsIdentity val2 = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val2 != null)
			{
				SPClaim val3 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
				Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, val3.ClaimType);
				flag = singleClaim == null || SPClaim.EqualClaimValues(singleClaim.Value, val3.Value);
				ULS.SendTraceTag(20329734u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)15, "Claim identity state: IsAuthenticatedClaim: '{0}', ClaimCount: '{1}'.", new object[2]
				{
					flag,
					val2.Claims.Count
				});
			}
			else
			{
				ULS.SendTraceTag(20329735u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Not a claims identity.");
			}
			if (!flag)
			{
				ULS.SendTraceTag(1430996u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "User is not authenticated for request so returning anonymous principal.");
				result = (IClaimsPrincipal)(object)GetAnonymousPrincipal(incomingPrincipal);
			}
			else
			{
				result = ((ClaimsAuthenticationManager)this).Authenticate(resourceName, incomingPrincipal);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	private static WindowsClaimsPrincipal GetAnonymousPrincipal(IClaimsPrincipal incomingPrincipal)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		IntPtr zero = IntPtr.Zero;
		try
		{
			if (!UnsafeNativeMethods.OpenThreadToken(SPKernel32.GetCurrentThread(), (TokenAccessRights)4, true, ref zero))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (1008 != lastWin32Error)
				{
					throw new Win32Exception(lastWin32Error);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718367845u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPClaimsAuthenticationManager failed to preserve original thread token: Exception '{0}'.", new object[1] { ex });
			throw;
		}
		WindowsIdentity windowsIdentity = null;
		try
		{
			SPAdvApi32.ImpersonateAnonymousToken();
			windowsIdentity = WindowsIdentity.GetCurrent();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1718367846u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPClaimsAuthenticationManager failed to impersonate anonymous user: Exception '{0}'.", new object[1] { ex2 });
			throw;
		}
		finally
		{
			try
			{
				if (!UnsafeNativeMethods.SetThreadToken(IntPtr.Zero, zero))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1718367847u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPClaimsAuthenticationManager failed to revert to original WindowsIdentity: Exception '{0}'.", new object[1] { ex3 });
				throw;
			}
		}
		WindowsClaimsPrincipal val = new WindowsClaimsPrincipal(windowsIdentity);
		((IClaimsIdentity)((ClaimsPrincipal)(object)val).Identity).Actor = incomingPrincipal.Identities[0].Actor;
		((IClaimsIdentity)((ClaimsPrincipal)(object)val).Identity).BootstrapToken = incomingPrincipal.Identities[0].BootstrapToken;
		_ = ((IClaimsIdentity)((ClaimsPrincipal)(object)val).Identity).Claims;
		return val;
	}
}
