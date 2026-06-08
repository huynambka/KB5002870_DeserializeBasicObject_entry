using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D95 RID: 7573
	internal class SPDatabaseAppPart : SPAppPart
	{
		// Token: 0x06012B23 RID: 76579 RVA: 0x00727D80 File Offset: 0x00725F80
		internal SPDatabaseAppPart(PackagePart dacPart)
			: base(dacPart)
		{
			bool flag = this.GetOneSubPart(dacPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/dacpac-postprovisioningscript", out this.dataPopulationScriptPart);
			flag = this.GetOneSubPart(dacPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/appproperties", out this.appPropertiesPart);
			if (base.ConfigSettings == null)
			{
				ULS.SendTraceTag(2156636U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: Constructor: ConfigSettings is null.");
				return;
			}
			this.coallationSetting = SPDatabaseAppPart.ParseCollationSetting(base.ConfigSettings);
		}

		// Token: 0x17005AA1 RID: 23201
		// (get) Token: 0x06012B24 RID: 76580 RVA: 0x00727DEE File Offset: 0x00725FEE
		internal string CollationSetting
		{
			get
			{
				if (string.IsNullOrEmpty(this.coallationSetting))
				{
					return "SQL_Latin1_General_CP1_CI_AS";
				}
				return this.coallationSetting;
			}
		}

		// Token: 0x17005AA2 RID: 23202
		// (get) Token: 0x06012B25 RID: 76581 RVA: 0x00727E09 File Offset: 0x00726009
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac";
			}
		}

		// Token: 0x17005AA3 RID: 23203
		// (get) Token: 0x06012B26 RID: 76582 RVA: 0x00727E10 File Offset: 0x00726010
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPDatabaseAppPart.validators;
			}
		}

		// Token: 0x17005AA4 RID: 23204
		// (get) Token: 0x06012B27 RID: 76583 RVA: 0x00727E17 File Offset: 0x00726017
		internal string DacFilePath
		{
			get
			{
				if (!this.isExtracted)
				{
					throw new InvalidOperationException();
				}
				return this.extractedBasePartFilePath;
			}
		}

		// Token: 0x17005AA5 RID: 23205
		// (get) Token: 0x06012B28 RID: 76584 RVA: 0x00727E2D File Offset: 0x0072602D
		internal string DataPopulationScriptPath
		{
			get
			{
				if (!this.isExtracted)
				{
					throw new InvalidOperationException();
				}
				return this.dataScriptExtractedPath;
			}
		}

		// Token: 0x17005AA6 RID: 23206
		// (get) Token: 0x06012B29 RID: 76585 RVA: 0x00727E43 File Offset: 0x00726043
		internal string AppPropertiesExtractedPath
		{
			get
			{
				if (!this.isExtracted)
				{
					throw new InvalidOperationException();
				}
				return this.appPropertiesExtractedPath;
			}
		}

		// Token: 0x17005AA7 RID: 23207
		// (get) Token: 0x06012B2A RID: 76586 RVA: 0x00727E59 File Offset: 0x00726059
		internal Stream DacFileStream
		{
			get
			{
				return this.basePart.GetStream();
			}
		}

		// Token: 0x17005AA8 RID: 23208
		// (get) Token: 0x06012B2B RID: 76587 RVA: 0x00727E66 File Offset: 0x00726066
		internal Stream DataPopulationScriptStream
		{
			get
			{
				if (this.dataPopulationScriptPart != null)
				{
					return this.dataPopulationScriptPart.GetStream();
				}
				return null;
			}
		}

		// Token: 0x17005AA9 RID: 23209
		// (get) Token: 0x06012B2C RID: 76588 RVA: 0x00727E7D File Offset: 0x0072607D
		internal bool HasDataPopulationScript
		{
			get
			{
				return this.dataPopulationScriptPart != null;
			}
		}

		// Token: 0x17005AAA RID: 23210
		// (get) Token: 0x06012B2D RID: 76589 RVA: 0x00727E8C File Offset: 0x0072608C
		internal Dictionary<string, string> AppProperties
		{
			get
			{
				if (this.appPropertiesPart != null)
				{
					DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(Dictionary<string, string>));
					return (Dictionary<string, string>)dataContractJsonSerializer.ReadObject(this.appPropertiesPart.GetStream());
				}
				return null;
			}
		}

		// Token: 0x06012B2E RID: 76590 RVA: 0x00727ECB File Offset: 0x007260CB
		internal override void Extract(string baseExtractDir)
		{
			base.Extract(baseExtractDir);
			this.ExtractOneSubPart(this.basePart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/dacpac-postprovisioningscript", baseExtractDir, out this.dataScriptExtractedPath);
			this.ExtractOneSubPart(this.basePart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/appproperties", baseExtractDir, out this.appPropertiesExtractedPath);
		}

		// Token: 0x06012B2F RID: 76591 RVA: 0x00727F08 File Offset: 0x00726108
		private bool ExtractOneSubPart(PackagePart part, string relationshipType, string extractDir, out string extractedFilePath)
		{
			PackagePart packagePart;
			bool oneSubPart = this.GetOneSubPart(part, relationshipType, out packagePart);
			if (oneSubPart)
			{
				extractedFilePath = SPPackageUtility.ExtractPart(packagePart, extractDir);
				return true;
			}
			extractedFilePath = null;
			return false;
		}

		// Token: 0x06012B30 RID: 76592 RVA: 0x00727F34 File Offset: 0x00726134
		private bool GetOneSubPart(PackagePart part, string relationshipType, out PackagePart subPart)
		{
			PackageRelationshipCollection relationshipsByType = part.GetRelationshipsByType(relationshipType);
			int num = relationshipsByType.Count<PackageRelationship>();
			if (num == 0)
			{
				subPart = null;
				return false;
			}
			if (num > 1)
			{
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipType", new object[] { relationshipType, 1, num }));
			}
			PackageRelationship packageRelationship = relationshipsByType.First<PackageRelationship>();
			if (packageRelationship.TargetMode != TargetMode.Internal)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", new object[]
				{
					TargetMode.External.ToString(),
					packageRelationship.RelationshipType
				});
				throw new AppPackageValidationException(@string);
			}
			subPart = part.Package.GetPart(packageRelationship.TargetUri);
			return true;
		}

		// Token: 0x06012B31 RID: 76593 RVA: 0x0072802C File Offset: 0x0072622C
		internal static string ParseCollationSetting(XElement settingsElement)
		{
			if (settingsElement == null)
			{
				ULS.SendTraceTag(2156637U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: ParseCollationSetting: settingsElement is null, returning null.");
				return null;
			}
			IEnumerable<string> enumerable = from e in settingsElement.Elements()
				where string.Equals(e.Attribute("Name").Value, "Collation", StringComparison.OrdinalIgnoreCase)
				select e.Attribute("Value").Value;
			if (enumerable.Count<string>() == 0)
			{
				ULS.SendTraceTag(2156639U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: ParseCollationSetting: No settings with Name '{0}'. Returning null.", new object[] { "Value" });
				return null;
			}
			return enumerable.First<string>();
		}

		// Token: 0x06012B32 RID: 76594 RVA: 0x007280D8 File Offset: 0x007262D8
		protected override byte[] CalculatePartFingerprint()
		{
			byte[] array;
			using (new SPMonitoredScope("SPDatabaseAppPart: CalculateFingerprint"))
			{
				ULS.SendTraceTag(2372059U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: CalculatePartFingerprint: Calculating fingerprint for SPDatabaseAppPart. HasDataPopulationScript='{0}'", new object[] { this.HasDataPopulationScript });
				using (HashAlgorithm hashAlgorithm = new SHA512Managed())
				{
					SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, this.basePart.GetStream());
					if (this.HasDataPopulationScript)
					{
						ULS.SendTraceTag(2372061U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: CalculateFingerprint: including data population script in fingerprint calculation.");
						SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, this.dataPopulationScriptPart.GetStream());
					}
					hashAlgorithm.TransformFinalBlock(new byte[0], 0, 0);
					byte[] hash = hashAlgorithm.Hash;
					ULS.SendTraceTag(2372062U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: CalculatePartFingerprint: returning hash of length='{0}' hash='{1}'.", new object[]
					{
						hash.Length,
						Convert.ToBase64String(hash)
					});
					array = hash;
				}
			}
			return array;
		}

		// Token: 0x0400C53D RID: 50493
		private const string collationSettingName = "Collation";

		// Token: 0x0400C53E RID: 50494
		private static IAppPartValidator[] validators = new IAppPartValidator[0];

		// Token: 0x0400C53F RID: 50495
		private string dataScriptExtractedPath;

		// Token: 0x0400C540 RID: 50496
		private string appPropertiesExtractedPath;

		// Token: 0x0400C541 RID: 50497
		private PackagePart dataPopulationScriptPart;

		// Token: 0x0400C542 RID: 50498
		private PackagePart appPropertiesPart;

		// Token: 0x0400C543 RID: 50499
		private string coallationSetting;
	}
}
