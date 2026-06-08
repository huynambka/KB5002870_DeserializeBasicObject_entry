using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DB0 RID: 7600
	internal class SPUserCodeSolutionAppPart : SPAppPart
	{
		// Token: 0x06012C9D RID: 76957 RVA: 0x00733499 File Offset: 0x00731699
		internal SPUserCodeSolutionAppPart(PackagePart part)
			: base(part)
		{
		}

		// Token: 0x17005ADD RID: 23261
		// (get) Token: 0x06012C9E RID: 76958 RVA: 0x007334A2 File Offset: 0x007316A2
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp";
			}
		}

		// Token: 0x17005ADE RID: 23262
		// (get) Token: 0x06012C9F RID: 76959 RVA: 0x007334A9 File Offset: 0x007316A9
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPUserCodeSolutionAppPart.validators;
			}
		}

		// Token: 0x06012CA0 RID: 76960 RVA: 0x007334B0 File Offset: 0x007316B0
		internal override void Extract(string extractDir)
		{
			if (!base.IsExtracted)
			{
				using (HashAlgorithm hashAlgorithm = new SHA256Managed())
				{
					using (CryptoStream cryptoStream = new LengthReportingReadOnlyCryptoStream(base.GetStream(), hashAlgorithm, CryptoStreamMode.Read))
					{
						this.extractedBasePartFilePath = SPPackageUtility.ExtractPart(cryptoStream, base.PathUri, extractDir);
					}
					this.solutionHash = Convert.ToBase64String(hashAlgorithm.Hash);
				}
				this.solutionName = Path.GetFileName(this.extractedBasePartFilePath);
				this.baseExtractDir = extractDir;
				this.isExtracted = true;
			}
		}

		// Token: 0x06012CA1 RID: 76961 RVA: 0x00733550 File Offset: 0x00731750
		internal void Load(string extractDir)
		{
			this.Extract(extractDir);
			this.Load();
		}

		// Token: 0x06012CA2 RID: 76962 RVA: 0x007335A4 File Offset: 0x007317A4
		internal void Load()
		{
			if (!base.IsExtracted)
			{
				throw new InvalidOperationException("Not Extracted");
			}
			using (new SPMonitoredScope("Creating User Code App Solution Package"))
			{
				string tempWspExtractionPath = Path.Combine(this.baseExtractDir, "wspextract");
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					this.userCodeSolutionPackage = SPUserCodeAppSolutionPackage.Create(null, this.solutionName, this.solutionHash, this.extractedBasePartFilePath, tempWspExtractionPath);
				});
				this.isLoaded = true;
			}
		}

		// Token: 0x17005ADF RID: 23263
		// (get) Token: 0x06012CA3 RID: 76963 RVA: 0x00733628 File Offset: 0x00731828
		internal SPUserCodeSolutionPackage UserCodeSolutionPackage
		{
			get
			{
				if (!this.isLoaded)
				{
					throw new InvalidOperationException("Not Loaded");
				}
				return this.userCodeSolutionPackage;
			}
		}

		// Token: 0x0400C57C RID: 50556
		private static IAppPartValidator[] validators = new IAppPartValidator[0];

		// Token: 0x0400C57D RID: 50557
		private string solutionName;

		// Token: 0x0400C57E RID: 50558
		private string solutionHash;

		// Token: 0x0400C57F RID: 50559
		private SPUserCodeSolutionPackage userCodeSolutionPackage;

		// Token: 0x0400C580 RID: 50560
		private bool isLoaded;

		// Token: 0x0400C581 RID: 50561
		private string baseExtractDir;
	}
}
