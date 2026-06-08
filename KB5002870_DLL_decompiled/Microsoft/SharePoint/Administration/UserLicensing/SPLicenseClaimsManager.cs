using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.UserLicensing;

[Guid("37B7E2FC-6E25-498e-94CF-E62B04CB1942")]
internal sealed class SPLicenseClaimsManager : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	private const string UserLicenseCacheKey = "0C81E1B5-C99B-4b49-A9BA-65F7B98ED89B";

	[Persisted]
	private Dictionary<string, List<SPLicenseClaimInfo>> m_licenseToClaimMappings;

	internal Dictionary<string, List<SPLicenseClaimInfo>> ClaimLicenseMappings => m_licenseToClaimMappings;

	public override string TypeName => SPResource.GetString("SPLicenseClaimsManagerName");

	public bool CanBackupRestoreAsConfiguration => true;

	public bool CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	public SPLicenseClaimsManager()
	{
	}

	internal SPLicenseClaimsManager(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
	}

	internal SPLicenseClaimsManager(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	internal static SPLicenseClaimsManager EnsureDefaultSettings(SPPersistedObject parent)
	{
		SPLicenseClaimsManager sPLicenseClaimsManager = new SPLicenseClaimsManager(parent);
		sPLicenseClaimsManager.m_licenseToClaimMappings = new Dictionary<string, List<SPLicenseClaimInfo>>();
		return sPLicenseClaimsManager;
	}

	internal bool IsEmpty()
	{
		foreach (KeyValuePair<string, List<SPLicenseClaimInfo>> licenseToClaimMapping in m_licenseToClaimMappings)
		{
			if (licenseToClaimMapping.Value.Count > 0)
			{
				return false;
			}
		}
		return true;
	}

	internal void AddMapping(SPLicenseClaimInfo newMapping, string license)
	{
		if (!base.Farm.UserLicensableEntityMappingManager.Licenses.Contains(license))
		{
			ULS.SendTraceTag(1353862u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "License \"{0}\" not found when setting up new claim mapping.", string.IsNullOrEmpty(license) ? string.Empty : license);
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("InvalidArgumentText"), new object[1] { "license" }));
		}
		if (!m_licenseToClaimMappings.ContainsKey(license))
		{
			m_licenseToClaimMappings.Add(license, new List<SPLicenseClaimInfo>());
		}
		if (!m_licenseToClaimMappings[license].Contains(newMapping))
		{
			m_licenseToClaimMappings[license].Add(newMapping);
			return;
		}
		ULS.SendTraceTag(1353863u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Claim \"{0}\" already mapped for license {1}  (\"{2}\", \"{3}\", \"{4}\", \"{5}\").", string.IsNullOrEmpty(newMapping.FriendlyName) ? string.Empty : newMapping.FriendlyName, license, newMapping.ClaimType, newMapping.Value, newMapping.ValueType, newMapping.OriginalIssuer);
	}

	internal bool RemoveMapping(Guid id)
	{
		foreach (KeyValuePair<string, List<SPLicenseClaimInfo>> licenseToClaimMapping in m_licenseToClaimMappings)
		{
			for (int i = 0; i < licenseToClaimMapping.Value.Count; i++)
			{
				if (licenseToClaimMapping.Value[i].ID.CompareTo(id) == 0)
				{
					ULS.SendTraceTag(1353864u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing claim mapping with ID \"{0}\" for license \"{1}\".", id.ToString(), licenseToClaimMapping.Key);
					licenseToClaimMapping.Value.RemoveAt(i);
					return true;
				}
			}
		}
		return false;
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal bool GetUserLicenses(out List<string> userLicenses)
	{
		userLicenses = null;
		bool flag = HttpContext.Current != null && HttpContext.Current.Items != null;
		if (flag && HttpContext.Current.Items["0C81E1B5-C99B-4b49-A9BA-65F7B98ED89B"] != null)
		{
			userLicenses = HttpContext.Current.Items["0C81E1B5-C99B-4b49-A9BA-65F7B98ED89B"] as List<string>;
		}
		if (userLicenses == null)
		{
			userLicenses = new List<string>();
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
			if (val == null)
			{
				ULS.SendTraceTag(1353867u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Claims not enabled on the web application even though licensing is turned on.");
				return false;
			}
			IIdentity identity = ((IPrincipal)val).Identity;
			IClaimsIdentity val2 = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val2 == null || val2.Claims == null)
			{
				ULS.SendTraceTag(1353866u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Claims not enabled on the web application even though licensing is turned on.");
				return false;
			}
			foreach (KeyValuePair<string, List<SPLicenseClaimInfo>> licenseToClaimMapping in m_licenseToClaimMappings)
			{
				bool flag2 = false;
				foreach (SPLicenseClaimInfo item in licenseToClaimMapping.Value)
				{
					foreach (Claim claim in val2.Claims)
					{
						if (claim != null && SPClaimTypes.Equals(claim.ClaimType, item.ClaimType) && SPClaimValueTypes.Equals(claim.ValueType, item.ValueType) && string.Equals(claim.Value, item.Value, StringComparison.Ordinal) && SPOriginalIssuers.Equals(claim.OriginalIssuer, item.OriginalIssuer))
						{
							userLicenses.Add(licenseToClaimMapping.Key);
							ULS.SendTraceTag(1353865u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "License \"{0}\" available for current user.", licenseToClaimMapping.Key);
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						break;
					}
				}
			}
			if (flag)
			{
				HttpContext.Current.Items["0C81E1B5-C99B-4b49-A9BA-65F7B98ED89B"] = userLicenses;
			}
			else
			{
				ULS.SendTraceTag(1635780u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No HttpContext exists.  Unable to cache per-user licenses.");
			}
		}
		return true;
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.SetParameter("SPName", Name);
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.CurrentProgress = 50;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.CurrentProgress = 100;
		return true;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SPLicenseClaimsManagerType"));
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SPLicenseClaimsManagerDescription"));
	}

	public bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.CurrentProgress = 50;
		return true;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SPLicenseClaimsManager sPLicenseClaimsManager = null;
		if (args.Parent != null)
		{
			SPWebApplication sPWebApplication = args.Parent.IBackupRestore as SPWebApplication;
			SPFarm sPFarm = args.Parent.IBackupRestore as SPFarm;
			if (sPWebApplication != null)
			{
				sPLicenseClaimsManager = sPWebApplication.UserLicenseClaimsManager;
			}
			else if (sPFarm != null)
			{
				sPLicenseClaimsManager = sPFarm.UserLicenseClaimsManager;
			}
		}
		if (sPLicenseClaimsManager != null)
		{
			sPLicenseClaimsManager.m_licenseToClaimMappings = m_licenseToClaimMappings;
			sPLicenseClaimsManager.Update();
		}
		else
		{
			Update();
		}
		args.CurrentProgress = 100;
		return true;
	}
}
