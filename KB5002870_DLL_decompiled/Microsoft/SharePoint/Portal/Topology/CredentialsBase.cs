using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class CredentialsBase
{
	protected const string IISWorkerProcessGroupName = "IIS_WPG";

	protected const string SPSWorkerProcessGroupName = "WSS_WPG";

	internal abstract string UserName { get; }

	internal void Update(ServiceCredential credential)
	{
		switch (credential)
		{
		case ServiceCredential.LocalSystem:
			Update(AdvApi.LookupAccountByWellKnownSidType(AdvApi.WELL_KNOWN_SID_TYPE.WinLocalSystemSid), string.Empty);
			break;
		case ServiceCredential.LocalService:
			Update(AdvApi.LookupAccountByWellKnownSidType(AdvApi.WELL_KNOWN_SID_TYPE.WinLocalServiceSid), string.Empty);
			break;
		case ServiceCredential.NetworkService:
			Update(AdvApi.LookupAccountByWellKnownSidType(AdvApi.WELL_KNOWN_SID_TYPE.WinNetworkServiceSid), string.Empty);
			break;
		default:
			throw new InvalidEnumArgumentException("credential", (int)credential, typeof(ServiceCredential));
		}
	}

	internal abstract void Update(string username, string password);

	public bool IsValid(string username, string password)
	{
		bool result = false;
		try
		{
			Validate(username, password);
			result = true;
		}
		catch (Exception ex)
		{
			PortalLog.LogStringTag(929593138u, ULSCat.msoulscat_SPS_AdministrationV2, "The specified credentials for '{0}' are invalid.\r\n{1}", username, ex);
		}
		return result;
	}

	internal abstract void Validate(string username, string password);

	internal static void Validate(string username, string password, bool requirePowerUserOrAdministrator)
	{
		if (username == null)
		{
			throw new ArgumentNullException("username");
		}
		if (password == null)
		{
			throw new ArgumentNullException("password");
		}
		byte[] pSid = AdvApi.LookupAccountName(username);
		if (AdvApi.IsWellKnownSid(pSid, AdvApi.WELL_KNOWN_SID_TYPE.WinLocalSystemSid) || AdvApi.IsWellKnownSid(pSid, AdvApi.WELL_KNOWN_SID_TYPE.WinLocalServiceSid) || AdvApi.IsWellKnownSid(pSid, AdvApi.WELL_KNOWN_SID_TYPE.WinNetworkServiceSid))
		{
			return;
		}
		string domain = null;
		string[] array = username.Split(new char[1] { '\\' }, 2);
		if (1 < array.Length)
		{
			domain = array[0];
			username = array[1];
		}
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				if (AdvApi.LogonUser(username, domain, password, AdvApi.LogonType.Network, AdvApi.LogonProvider.Default, out var phToken))
				{
					try
					{
						if (requirePowerUserOrAdministrator)
						{
							WindowsIdentity ntIdentity = new WindowsIdentity(phToken);
							WindowsPrincipal windowsPrincipal = new WindowsPrincipal(ntIdentity);
							if (!windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator) && !windowsPrincipal.IsInRole(WindowsBuiltInRole.PowerUser))
							{
								throw new ArgumentException("The specified user is not a member of the 'Power Users' or 'Administrators' groups.", "username");
							}
						}
						return;
					}
					finally
					{
						Kernel.CloseHandle(phToken);
					}
				}
				throw new Win32Exception();
			}
		}
		catch
		{
			throw;
		}
	}
}
