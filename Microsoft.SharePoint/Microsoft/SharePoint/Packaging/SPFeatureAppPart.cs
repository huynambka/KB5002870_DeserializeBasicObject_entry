using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging.Validators;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D98 RID: 7576
	internal class SPFeatureAppPart : SPAppPart
	{
		// Token: 0x06012B7A RID: 76666 RVA: 0x0072AF10 File Offset: 0x00729110
		internal SPFeatureAppPart(PackagePart part)
			: base(part)
		{
			IList<PackagePart> multipleTargetPartsOfRelationship = SPPackageUtility.GetMultipleTargetPartsOfRelationship(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-elementmanifest");
			if (multipleTargetPartsOfRelationship == null)
			{
				this.m_elementManifestParts = new List<PackagePart>();
			}
			else
			{
				this.m_elementManifestParts = new List<PackagePart>(multipleTargetPartsOfRelationship);
			}
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				IList<PackagePart> multipleTargetPartsOfRelationship2 = SPPackageUtility.GetMultipleTargetPartsOfRelationship(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-elementfile");
				if (multipleTargetPartsOfRelationship2 == null)
				{
					this.m_elementFileParts = new List<PackagePart>();
				}
				else
				{
					this.m_elementFileParts = new List<PackagePart>(multipleTargetPartsOfRelationship2);
				}
				IList<PackagePart> multipleTargetPartsOfRelationship3 = SPPackageUtility.GetMultipleTargetPartsOfRelationship(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-upgradeactions");
				if (multipleTargetPartsOfRelationship3 == null)
				{
					this.m_elementUpgradeActions = new List<PackagePart>();
				}
				else
				{
					this.m_elementUpgradeActions = new List<PackagePart>(multipleTargetPartsOfRelationship3);
				}
			}
			using (new SPMonitoredScope("Parsing the Feature resources"))
			{
				this.m_featureResources = new SPAppResources(part);
				this.m_featureResources.Initialize();
			}
		}

		// Token: 0x06012B7B RID: 76667 RVA: 0x0072AFE4 File Offset: 0x007291E4
		internal override void Extract(string baseExtractDir)
		{
			base.Extract(baseExtractDir);
			if (this.HasElementManifests())
			{
				foreach (PackagePart packagePart in this.m_elementManifestParts)
				{
					SPPackageUtility.ExtractPart(packagePart, baseExtractDir);
				}
			}
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				if (this.HasElementFiles())
				{
					foreach (PackagePart packagePart2 in this.m_elementFileParts)
					{
						SPPackageUtility.ExtractPart(packagePart2, baseExtractDir);
					}
				}
				if (this.HasElementUpgradeActions())
				{
					foreach (PackagePart packagePart3 in this.m_elementUpgradeActions)
					{
						SPPackageUtility.ExtractPart(packagePart3, baseExtractDir);
					}
				}
			}
			if (this.m_featureResources.DefaultResourcesExists)
			{
				SPPackageUtility.ExtractPart(this.m_featureResources.DefaultResources, baseExtractDir);
			}
			if (this.m_featureResources.ResourcesFilesExist)
			{
				foreach (KeyValuePair<int, PackagePart> keyValuePair in this.m_featureResources.ResourcesFiles)
				{
					SPPackageUtility.ExtractPart(keyValuePair.Value, baseExtractDir);
				}
			}
		}

		// Token: 0x06012B7C RID: 76668 RVA: 0x0072B168 File Offset: 0x00729368
		private static int ComparePackagePartsByUri(PackagePart p1, PackagePart p2)
		{
			return string.CompareOrdinal(p1.Uri.ToString(), p2.Uri.ToString());
		}

		// Token: 0x06012B7D RID: 76669 RVA: 0x0072B188 File Offset: 0x00729388
		protected override byte[] CalculatePartFingerprint()
		{
			byte[] array;
			using (new SPMonitoredScope("SPFeatureAppPart: CalculateFingerprint"))
			{
				ULS.SendTraceTag(2426453U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: Calculating fingerprint for SPFeatureAppPart.");
				using (HashAlgorithm hashAlgorithm = new SHA512Managed())
				{
					ULS.SendTraceTag(2426455U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: Hashing the basePart.");
					SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, this.basePart.GetStream());
					this.m_elementManifestParts.Sort(new Comparison<PackagePart>(SPFeatureAppPart.ComparePackagePartsByUri));
					foreach (PackagePart packagePart in this.m_elementManifestParts)
					{
						ULS.SendTraceTag(2426457U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: hashing elements part '{0}'.", new object[] { packagePart.Uri.ToString() });
						SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, packagePart.GetStream());
					}
					if (this.m_featureResources.ResourcesFilesExist)
					{
						List<PackagePart> list = this.m_featureResources.ResourcesFiles.Values.ToList<PackagePart>();
						list.Sort(new Comparison<PackagePart>(SPFeatureAppPart.ComparePackagePartsByUri));
						using (List<PackagePart>.Enumerator enumerator2 = list.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								PackagePart packagePart2 = enumerator2.Current;
								ULS.SendTraceTag(2426459U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: hashing resource part '{0}'.", new object[] { packagePart2.Uri.ToString() });
								SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, packagePart2.GetStream());
							}
							goto IL_0185;
						}
					}
					ULS.SendTraceTag(2426460U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: No resource files exist.");
					IL_0185:
					hashAlgorithm.TransformFinalBlock(new byte[0], 0, 0);
					byte[] hash = hashAlgorithm.Hash;
					ULS.SendTraceTag(2426461U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: returning hash of length='{0}' value='{1}'.", new object[]
					{
						hash.Length,
						Convert.ToBase64String(hash)
					});
					array = hash;
				}
			}
			return array;
		}

		// Token: 0x06012B7E RID: 76670 RVA: 0x0072B3EC File Offset: 0x007295EC
		internal Dictionary<string, PackagePart> GetElementManifests()
		{
			Dictionary<string, PackagePart> dictionary = new Dictionary<string, PackagePart>(this.m_elementManifestParts.Count);
			ULS.SendTraceTag(1714012U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: GetElementManifests: Creating a dictionary of elements files with length '{0}'.", new object[] { this.m_elementManifestParts.Count });
			foreach (PackagePart packagePart in this.m_elementManifestParts)
			{
				ULS.SendTraceTag(1714013U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: GetElementManifests: Adding '{0}' to the dictionary.", new object[] { packagePart.Uri.OriginalString });
				dictionary.Add(packagePart.Uri.OriginalString, packagePart);
			}
			return dictionary;
		}

		// Token: 0x06012B7F RID: 76671 RVA: 0x0072B4BC File Offset: 0x007296BC
		internal bool HasElementManifests()
		{
			return this.m_elementManifestParts != null && this.m_elementManifestParts.Count > 0;
		}

		// Token: 0x06012B80 RID: 76672 RVA: 0x0072B4D8 File Offset: 0x007296D8
		internal Dictionary<string, PackagePart> GetPackageParts(IList<PackagePart> parts, string partsName, string methodName)
		{
			Dictionary<string, PackagePart> dictionary = new Dictionary<string, PackagePart>(parts.Count);
			ULS.SendTraceTag(17925596U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: {1}: Creating a dictionary with length '{0}'.", new object[] { parts.Count, methodName });
			foreach (PackagePart packagePart in parts)
			{
				ULS.SendTraceTag(17925597U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: {1}: Adding '{0}' to the dictionary.", new object[]
				{
					packagePart.Uri.OriginalString,
					methodName
				});
				dictionary.Add(packagePart.Uri.OriginalString, packagePart);
			}
			return dictionary;
		}

		// Token: 0x06012B81 RID: 76673 RVA: 0x0072B59C File Offset: 0x0072979C
		internal Dictionary<string, PackagePart> GetFileManifests()
		{
			return this.GetPackageParts(this.m_elementFileParts, "m_elementFileParts", "GetFileManifests");
		}

		// Token: 0x06012B82 RID: 76674 RVA: 0x0072B5B4 File Offset: 0x007297B4
		internal bool HasElementFiles()
		{
			return this.m_elementFileParts != null && this.m_elementFileParts.Count > 0;
		}

		// Token: 0x06012B83 RID: 76675 RVA: 0x0072B5CE File Offset: 0x007297CE
		internal Dictionary<string, PackagePart> GetUpgradeActionManifests()
		{
			return this.GetPackageParts(this.m_elementUpgradeActions, "m_elementUpgradeActions", "GetUpgradeActionManifests");
		}

		// Token: 0x06012B84 RID: 76676 RVA: 0x0072B5E6 File Offset: 0x007297E6
		internal bool HasElementUpgradeActions()
		{
			return this.m_elementUpgradeActions != null && this.m_elementUpgradeActions.Count > 0;
		}

		// Token: 0x17005AB5 RID: 23221
		// (get) Token: 0x06012B85 RID: 76677 RVA: 0x0072B600 File Offset: 0x00729800
		internal IList<PackagePart> ElementManifests
		{
			get
			{
				return this.m_elementManifestParts.AsReadOnly();
			}
		}

		// Token: 0x17005AB6 RID: 23222
		// (get) Token: 0x06012B86 RID: 76678 RVA: 0x0072B60D File Offset: 0x0072980D
		internal PackagePart FeatureFile
		{
			get
			{
				return this.basePart;
			}
		}

		// Token: 0x17005AB7 RID: 23223
		// (get) Token: 0x06012B87 RID: 76679 RVA: 0x0072B615 File Offset: 0x00729815
		internal virtual PackagePart DefaultResources
		{
			get
			{
				return this.m_featureResources.DefaultResources;
			}
		}

		// Token: 0x17005AB8 RID: 23224
		// (get) Token: 0x06012B88 RID: 76680 RVA: 0x0072B622 File Offset: 0x00729822
		internal virtual Dictionary<int, PackagePart> ResourcesFiles
		{
			get
			{
				return this.m_featureResources.ResourcesFiles;
			}
		}

		// Token: 0x17005AB9 RID: 23225
		// (get) Token: 0x06012B89 RID: 76681 RVA: 0x0072B62F File Offset: 0x0072982F
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature";
			}
		}

		// Token: 0x17005ABA RID: 23226
		// (get) Token: 0x06012B8A RID: 76682 RVA: 0x0072B636 File Offset: 0x00729836
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPFeatureAppPart.s_validators;
			}
		}

		// Token: 0x0400C54C RID: 50508
		private static IAppPartValidator[] s_validators = new IAppPartValidator[]
		{
			new SPFeatureAppPartValidator()
		};

		// Token: 0x0400C54D RID: 50509
		private List<PackagePart> m_elementManifestParts;

		// Token: 0x0400C54E RID: 50510
		private List<PackagePart> m_elementFileParts;

		// Token: 0x0400C54F RID: 50511
		private List<PackagePart> m_elementUpgradeActions;

		// Token: 0x0400C550 RID: 50512
		private SPAppResources m_featureResources;
	}
}
