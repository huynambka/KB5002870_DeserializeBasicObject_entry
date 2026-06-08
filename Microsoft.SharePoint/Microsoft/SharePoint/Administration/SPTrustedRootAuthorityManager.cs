using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A3C RID: 2620
	[Guid("12E29855-1B99-49DB-868A-F303213E5D2D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPTrustedRootAuthorityManager : SPPersistedObject
	{
		// Token: 0x06006D3F RID: 27967 RVA: 0x00333E91 File Offset: 0x00332091
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedRootAuthorityManager()
		{
		}

		// Token: 0x06006D40 RID: 27968 RVA: 0x00333E99 File Offset: 0x00332099
		private SPTrustedRootAuthorityManager(string name, SPFarm parent)
			: base(name, parent)
		{
			this.Status = SPObjectStatus.Disabled;
		}

		// Token: 0x17001EEF RID: 7919
		// (get) Token: 0x06006D41 RID: 27969 RVA: 0x00333EAA File Offset: 0x003320AA
		public static SPTrustedRootAuthorityManager Local
		{
			get
			{
				return SPTrustedRootAuthorityManager.GetLocal(SPFarm.Local);
			}
		}

		// Token: 0x17001EF0 RID: 7920
		// (get) Token: 0x06006D42 RID: 27970 RVA: 0x00333EB8 File Offset: 0x003320B8
		internal static SPTrustedRootAuthorityManager LocalOrThrow
		{
			get
			{
				SPTrustedRootAuthorityManager local = SPTrustedRootAuthorityManager.Local;
				if (null == local)
				{
					throw new SPException("Local SharePoint trusted root authority manager not found.");
				}
				return local;
			}
		}

		// Token: 0x06006D43 RID: 27971 RVA: 0x00333EE0 File Offset: 0x003320E0
		internal static SPTrustedRootAuthorityManager EnsureLocal(SPFarm farm)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			SPTrustedRootAuthorityManager sptrustedRootAuthorityManager = SPTrustedRootAuthorityManager.GetLocal(farm);
			if (null == sptrustedRootAuthorityManager)
			{
				sptrustedRootAuthorityManager = new SPTrustedRootAuthorityManager(SPConstants.DefaultLocalObjectName, farm);
				sptrustedRootAuthorityManager.Update(true);
			}
			return sptrustedRootAuthorityManager;
		}

		// Token: 0x06006D44 RID: 27972 RVA: 0x00333F25 File Offset: 0x00332125
		private static SPTrustedRootAuthorityManager GetLocal(SPFarm farm)
		{
			if (null == farm)
			{
				return null;
			}
			return (SPTrustedRootAuthorityManager)farm.GetObject(SPConstants.DefaultLocalObjectName, farm.Id, typeof(SPTrustedRootAuthorityManager));
		}

		// Token: 0x17001EF1 RID: 7921
		// (get) Token: 0x06006D45 RID: 27973 RVA: 0x00333F52 File Offset: 0x00332152
		public SPTrustedRootAuthorityCollection RootAuthorities
		{
			get
			{
				return new SPTrustedRootAuthorityCollection(this);
			}
		}

		// Token: 0x17001EF2 RID: 7922
		// (get) Token: 0x06006D46 RID: 27974 RVA: 0x00334110 File Offset: 0x00332310
		internal IEnumerable<X509Certificate2> RootCertificates
		{
			get
			{
				foreach (SPTrustedRootAuthority authority in this.RootAuthorities)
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
				yield break;
			}
		}

		// Token: 0x06006D47 RID: 27975 RVA: 0x00334130 File Offset: 0x00332330
		public override void Provision()
		{
			base.Provision();
			SPTrustedRootAuthority sptrustedRootAuthority = this.RootAuthorities["local"];
			if (null == sptrustedRootAuthority)
			{
				X509Certificate2 rootCertificate = SPCertificateAuthority.LocalOrThrow.RootCertificate;
				sptrustedRootAuthority = new SPTrustedRootAuthority("local", this, rootCertificate);
				sptrustedRootAuthority.Update();
			}
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x04004020 RID: 16416
		private const string LocalRootAuthorityName = "local";
	}
}
