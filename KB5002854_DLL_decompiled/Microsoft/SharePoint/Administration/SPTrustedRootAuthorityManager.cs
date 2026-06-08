using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("12E29855-1B99-49DB-868A-F303213E5D2D")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTrustedRootAuthorityManager : SPPersistedObject
{
	private const string LocalRootAuthorityName = "local";

	public static SPTrustedRootAuthorityManager Local => GetLocal(SPFarm.Local);

	internal static SPTrustedRootAuthorityManager LocalOrThrow
	{
		get
		{
			SPTrustedRootAuthorityManager local = Local;
			if (null == local)
			{
				throw new SPException("Local SharePoint trusted root authority manager not found.");
			}
			return local;
		}
	}

	public SPTrustedRootAuthorityCollection RootAuthorities => new SPTrustedRootAuthorityCollection(this);

	internal IEnumerable<X509Certificate2> RootCertificates
	{
		get
		{
			foreach (SPTrustedRootAuthority authority in RootAuthorities)
			{
				if (null != authority)
				{
					X509Certificate2 rootCertificate = authority.Certificate;
					if (rootCertificate != null)
					{
						yield return rootCertificate;
					}
				}
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedRootAuthorityManager()
	{
	}

	private SPTrustedRootAuthorityManager(string name, SPFarm parent)
		: base(name, parent)
	{
		Status = SPObjectStatus.Disabled;
	}

	internal static SPTrustedRootAuthorityManager EnsureLocal(SPFarm farm)
	{
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		SPTrustedRootAuthorityManager sPTrustedRootAuthorityManager = GetLocal(farm);
		if (null == sPTrustedRootAuthorityManager)
		{
			sPTrustedRootAuthorityManager = new SPTrustedRootAuthorityManager(SPConstants.DefaultLocalObjectName, farm);
			sPTrustedRootAuthorityManager.Update(ensure: true);
		}
		return sPTrustedRootAuthorityManager;
	}

	private static SPTrustedRootAuthorityManager GetLocal(SPFarm farm)
	{
		if (null == farm)
		{
			return null;
		}
		return (SPTrustedRootAuthorityManager)farm.GetObject(SPConstants.DefaultLocalObjectName, farm.Id, typeof(SPTrustedRootAuthorityManager));
	}

	public override void Provision()
	{
		base.Provision();
		SPTrustedRootAuthority sPTrustedRootAuthority = RootAuthorities["local"];
		if (null == sPTrustedRootAuthority)
		{
			X509Certificate2 rootCertificate = SPCertificateAuthority.LocalOrThrow.RootCertificate;
			sPTrustedRootAuthority = new SPTrustedRootAuthority("local", this, rootCertificate);
			sPTrustedRootAuthority.Update();
		}
		Status = SPObjectStatus.Online;
		Update();
	}
}
