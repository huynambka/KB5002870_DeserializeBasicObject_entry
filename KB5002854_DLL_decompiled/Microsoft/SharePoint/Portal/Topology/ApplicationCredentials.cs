using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ApplicationCredentials : CredentialsBase
{
	internal override string UserName
	{
		get
		{
			string result = null;
			ApplicationPool applicationPool = TopologyManager.DefaultApplicationPool;
			try
			{
				if (applicationPool != null)
				{
					if (applicationPool.Exists)
					{
						result = applicationPool.UserName;
					}
				}
				else
				{
					applicationPool = new ApplicationPool("MSSharePointPortalAppPool");
					if (applicationPool.Exists)
					{
						result = applicationPool.UserName;
					}
				}
			}
			finally
			{
				if (applicationPool != null)
				{
					applicationPool.Dispose();
					applicationPool = null;
				}
			}
			return result;
		}
	}

	internal override void Validate(string username, string password)
	{
		CredentialsBase.Validate(username, password, requirePowerUserOrAdministrator: false);
	}

	internal override void Update(string username, string password)
	{
		if (username == null)
		{
			throw new ArgumentNullException("username");
		}
		if (password == null)
		{
			throw new ArgumentNullException("password");
		}
		try
		{
			PortalLog.LogStringTag(929593139u, ULSCat.msoulscat_SPS_AdministrationV2, "Updating application credentials for '{0}'.", username);
			Validate(username, password);
			PortalLog.LogStringTag(929593140u, ULSCat.msoulscat_SPS_AdministrationV2, "Determining application pool credentials type.");
			ApplicationPoolIdentityType applicationPoolIdentityType = ApplicationPoolIdentityType.Configurable;
			byte[] pSid = AdvApi.LookupAccountName(username);
			if (AdvApi.IsWellKnownSid(pSid, AdvApi.WELL_KNOWN_SID_TYPE.WinLocalSystemSid))
			{
				applicationPoolIdentityType = ApplicationPoolIdentityType.LocalSystem;
				password = string.Empty;
			}
			else if (AdvApi.IsWellKnownSid(pSid, AdvApi.WELL_KNOWN_SID_TYPE.WinLocalServiceSid))
			{
				applicationPoolIdentityType = ApplicationPoolIdentityType.LocalService;
				password = string.Empty;
			}
			else if (AdvApi.IsWellKnownSid(pSid, AdvApi.WELL_KNOWN_SID_TYPE.WinNetworkServiceSid))
			{
				applicationPoolIdentityType = ApplicationPoolIdentityType.NetworkService;
				password = string.Empty;
			}
			PortalLog.LogStringTag(929593141u, ULSCat.msoulscat_SPS_AdministrationV2, "Credentials type is {0}.", applicationPoolIdentityType);
			PortalLog.LogStringTag(929593142u, ULSCat.msoulscat_SPS_AdministrationV2, "Ensuring membership in IIS_WPG for user '{0}'.", username);
			NetApi.NetLocalGroupAddMember("IIS_WPG", username);
			PortalLog.LogStringTag(929593143u, ULSCat.msoulscat_SPS_AdministrationV2, "Ensuring membership in WSS_WPG for user '{0}'.", username);
			NetApi.NetLocalGroupAddMember("WSS_WPG", username);
			PortalLog.LogStringTag(929593144u, ULSCat.msoulscat_SPS_AdministrationV2, "Opening portal application pool");
			ApplicationPool applicationPool = TopologyManager.DefaultApplicationPool;
			try
			{
				if (applicationPool == null)
				{
					PortalLog.LogStringTag(929593145u, ULSCat.msoulscat_SPS_AdministrationV2, "Using default portal application pool");
					applicationPool = new ApplicationPool("MSSharePointPortalAppPool");
				}
				if (!applicationPool.Exists)
				{
					PortalLog.LogStringTag(929593185u, ULSCat.msoulscat_SPS_AdministrationV2, "Creating portal application pool");
					applicationPool.Create(applicationPoolIdentityType, username, password);
				}
				else if (ApplicationPoolIdentityType.Configurable == applicationPoolIdentityType)
				{
					PortalLog.LogStringTag(929593186u, ULSCat.msoulscat_SPS_AdministrationV2, "Updating portal application pool identity to '{0}'.", username);
					applicationPool.UserName = username;
					applicationPool.Password = password;
				}
				else
				{
					PortalLog.LogStringTag(929593187u, ULSCat.msoulscat_SPS_AdministrationV2, "Updating portal application pool identity to '{0}'.", applicationPoolIdentityType);
					applicationPool.IdentityType = applicationPoolIdentityType;
				}
				PortalLog.LogStringTag(929593188u, ULSCat.msoulscat_SPS_AdministrationV2, "Setting default application pool");
				TopologyManager.DefaultApplicationPool = applicationPool;
				PortalLog.LogStringTag(929593189u, ULSCat.msoulscat_SPS_AdministrationV2, "Committing changes to portal application pool");
				applicationPool.CommitChanges();
			}
			finally
			{
				if (applicationPool != null)
				{
					PortalLog.LogStringTag(929593190u, ULSCat.msoulscat_SPS_AdministrationV2, "Disposing portal application pool");
					applicationPool.Dispose();
					applicationPool = null;
				}
			}
		}
		catch (Exception ex)
		{
			PortalLog.LogStringTag(929593191u, ULSCat.msoulscat_SPS_AdministrationV2, "An exception occurred while setting the application pool credentials.\r\n{0}", ex);
			throw;
		}
	}
}
