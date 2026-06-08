using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.UserLicensing
{
	// Token: 0x02000927 RID: 2343
	[Guid("37B7E2FC-6E25-498e-94CF-E62B04CB1942")]
	internal sealed class SPLicenseClaimsManager : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x17001B74 RID: 7028
		// (get) Token: 0x06006163 RID: 24931 RVA: 0x002DF81A File Offset: 0x002DDA1A
		internal Dictionary<string, List<SPLicenseClaimInfo>> ClaimLicenseMappings
		{
			get
			{
				return this.m_licenseToClaimMappings;
			}
		}

		// Token: 0x17001B75 RID: 7029
		// (get) Token: 0x06006164 RID: 24932 RVA: 0x002DF822 File Offset: 0x002DDA22
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPLicenseClaimsManagerName", new object[0]);
			}
		}

		// Token: 0x06006165 RID: 24933 RVA: 0x002DF834 File Offset: 0x002DDA34
		public SPLicenseClaimsManager()
		{
		}

		// Token: 0x06006166 RID: 24934 RVA: 0x002DF83C File Offset: 0x002DDA3C
		internal SPLicenseClaimsManager(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
		}

		// Token: 0x06006167 RID: 24935 RVA: 0x002DF84A File Offset: 0x002DDA4A
		internal SPLicenseClaimsManager(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x06006168 RID: 24936 RVA: 0x002DF854 File Offset: 0x002DDA54
		internal static SPLicenseClaimsManager EnsureDefaultSettings(SPPersistedObject parent)
		{
			return new SPLicenseClaimsManager(parent)
			{
				m_licenseToClaimMappings = new Dictionary<string, List<SPLicenseClaimInfo>>()
			};
		}

		// Token: 0x06006169 RID: 24937 RVA: 0x002DF874 File Offset: 0x002DDA74
		internal bool IsEmpty()
		{
			foreach (KeyValuePair<string, List<SPLicenseClaimInfo>> keyValuePair in this.m_licenseToClaimMappings)
			{
				if (keyValuePair.Value.Count > 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600616A RID: 24938 RVA: 0x002DF8D8 File Offset: 0x002DDAD8
		internal void AddMapping(SPLicenseClaimInfo newMapping, string license)
		{
			if (!base.Farm.UserLicensableEntityMappingManager.Licenses.Contains(license))
			{
				ULS.SendTraceTag(1353862U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "License \"{0}\" not found when setting up new claim mapping.", new object[] { string.IsNullOrEmpty(license) ? string.Empty : license });
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("InvalidArgumentText", new object[0]), new object[] { "license" }));
			}
			if (!this.m_licenseToClaimMappings.ContainsKey(license))
			{
				this.m_licenseToClaimMappings.Add(license, new List<SPLicenseClaimInfo>());
			}
			if (!this.m_licenseToClaimMappings[license].Contains(newMapping))
			{
				this.m_licenseToClaimMappings[license].Add(newMapping);
				return;
			}
			ULS.SendTraceTag(1353863U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Claim \"{0}\" already mapped for license {1}  (\"{2}\", \"{3}\", \"{4}\", \"{5}\").", new object[]
			{
				string.IsNullOrEmpty(newMapping.FriendlyName) ? string.Empty : newMapping.FriendlyName,
				license,
				newMapping.ClaimType,
				newMapping.Value,
				newMapping.ValueType,
				newMapping.OriginalIssuer
			});
		}

		// Token: 0x0600616B RID: 24939 RVA: 0x002DFA08 File Offset: 0x002DDC08
		internal bool RemoveMapping(Guid id)
		{
			foreach (KeyValuePair<string, List<SPLicenseClaimInfo>> keyValuePair in this.m_licenseToClaimMappings)
			{
				for (int i = 0; i < keyValuePair.Value.Count; i++)
				{
					if (keyValuePair.Value[i].ID.CompareTo(id) == 0)
					{
						ULS.SendTraceTag(1353864U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing claim mapping with ID \"{0}\" for license \"{1}\".", new object[]
						{
							id.ToString(),
							keyValuePair.Key
						});
						keyValuePair.Value.RemoveAt(i);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600616C RID: 24940 RVA: 0x002DFAE0 File Offset: 0x002DDCE0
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
				IClaimsPrincipal claimsPrincipal = Thread.CurrentPrincipal as IClaimsPrincipal;
				if (claimsPrincipal != null)
				{
					IClaimsIdentity claimsIdentity = claimsPrincipal.Identity as IClaimsIdentity;
					if (claimsIdentity != null && claimsIdentity.Claims != null)
					{
						using (Dictionary<string, List<SPLicenseClaimInfo>>.Enumerator enumerator = this.m_licenseToClaimMappings.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<string, List<SPLicenseClaimInfo>> keyValuePair = enumerator.Current;
								bool flag2 = false;
								foreach (SPLicenseClaimInfo splicenseClaimInfo in keyValuePair.Value)
								{
									foreach (Claim claim in claimsIdentity.Claims)
									{
										if (claim != null && SPClaimTypes.Equals(claim.ClaimType, splicenseClaimInfo.ClaimType) && SPClaimValueTypes.Equals(claim.ValueType, splicenseClaimInfo.ValueType) && string.Equals(claim.Value, splicenseClaimInfo.Value, StringComparison.Ordinal) && SPOriginalIssuers.Equals(claim.OriginalIssuer, splicenseClaimInfo.OriginalIssuer))
										{
											userLicenses.Add(keyValuePair.Key);
											ULS.SendTraceTag(1353865U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "License \"{0}\" available for current user.", new object[] { keyValuePair.Key });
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
							goto IL_0202;
						}
						goto IL_01D2;
						IL_0202:
						if (flag)
						{
							HttpContext.Current.Items["0C81E1B5-C99B-4b49-A9BA-65F7B98ED89B"] = userLicenses;
							return true;
						}
						ULS.SendTraceTag(1635780U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No HttpContext exists.  Unable to cache per-user licenses.");
						return true;
					}
					IL_01D2:
					ULS.SendTraceTag(1353866U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Claims not enabled on the web application even though licensing is turned on.");
					return false;
				}
				ULS.SendTraceTag(1353867U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Claims not enabled on the web application even though licensing is turned on.");
				return false;
			}
			return true;
		}

		// Token: 0x17001B76 RID: 7030
		// (get) Token: 0x0600616D RID: 24941 RVA: 0x002DFD70 File Offset: 0x002DDF70
		public bool CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001B77 RID: 7031
		// (get) Token: 0x0600616E RID: 24942 RVA: 0x002DFD73 File Offset: 0x002DDF73
		// (set) Token: 0x0600616F RID: 24943 RVA: 0x002DFD76 File Offset: 0x002DDF76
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

		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x06006170 RID: 24944 RVA: 0x002DFD78 File Offset: 0x002DDF78
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x06006171 RID: 24945 RVA: 0x002DFD7C File Offset: 0x002DDF7C
		// (set) Token: 0x06006172 RID: 24946 RVA: 0x002DFD7F File Offset: 0x002DDF7F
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

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x06006173 RID: 24947 RVA: 0x002DFD81 File Offset: 0x002DDF81
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06006174 RID: 24948 RVA: 0x002DFD84 File Offset: 0x002DDF84
		public bool OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06006175 RID: 24949 RVA: 0x002DFD87 File Offset: 0x002DDF87
		public bool OnPrepareBackup(object sender, SPBackupInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.SetParameter("SPName", this.Name);
			return true;
		}

		// Token: 0x06006176 RID: 24950 RVA: 0x002DFDA9 File Offset: 0x002DDFA9
		public bool OnBackup(object sender, SPBackupInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.CurrentProgress = 50;
			return true;
		}

		// Token: 0x06006177 RID: 24951 RVA: 0x002DFDC2 File Offset: 0x002DDFC2
		public bool OnBackupComplete(object sender, SPBackupInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006178 RID: 24952 RVA: 0x002DFDDC File Offset: 0x002DDFDC
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SPLicenseClaimsManagerType", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SPLicenseClaimsManagerDescription", new object[0]));
		}

		// Token: 0x06006179 RID: 24953 RVA: 0x002DFE3F File Offset: 0x002DE03F
		public bool OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x0600617A RID: 24954 RVA: 0x002DFE42 File Offset: 0x002DE042
		public bool OnRestore(object sender, SPRestoreInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.CurrentProgress = 50;
			return true;
		}

		// Token: 0x0600617B RID: 24955 RVA: 0x002DFE5C File Offset: 0x002DE05C
		public bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			SPLicenseClaimsManager splicenseClaimsManager = null;
			if (args.Parent != null)
			{
				SPWebApplication spwebApplication = args.Parent.IBackupRestore as SPWebApplication;
				SPFarm spfarm = args.Parent.IBackupRestore as SPFarm;
				if (spwebApplication != null)
				{
					splicenseClaimsManager = spwebApplication.UserLicenseClaimsManager;
				}
				else if (spfarm != null)
				{
					splicenseClaimsManager = spfarm.UserLicenseClaimsManager;
				}
			}
			if (splicenseClaimsManager != null)
			{
				splicenseClaimsManager.m_licenseToClaimMappings = this.m_licenseToClaimMappings;
				splicenseClaimsManager.Update();
			}
			else
			{
				this.Update();
			}
			args.CurrentProgress = 100;
			return true;
		}

		// Token: 0x04003A37 RID: 14903
		private const string UserLicenseCacheKey = "0C81E1B5-C99B-4b49-A9BA-65F7B98ED89B";

		// Token: 0x04003A38 RID: 14904
		[Persisted]
		private Dictionary<string, List<SPLicenseClaimInfo>> m_licenseToClaimMappings;
	}
}
