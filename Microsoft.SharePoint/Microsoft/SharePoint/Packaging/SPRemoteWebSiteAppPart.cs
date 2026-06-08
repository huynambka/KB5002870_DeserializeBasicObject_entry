using System;
using System.Collections.Generic;
using System.IO.Packaging;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DA3 RID: 7587
	internal class SPRemoteWebSiteAppPart : SPAppPart
	{
		// Token: 0x06012BDF RID: 76767 RVA: 0x0072CD7B File Offset: 0x0072AF7B
		public SPRemoteWebSiteAppPart(PackagePart part)
			: base(part)
		{
		}

		// Token: 0x17005AC6 RID: 23238
		// (get) Token: 0x06012BE0 RID: 76768 RVA: 0x0072CD84 File Offset: 0x0072AF84
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy";
			}
		}

		// Token: 0x17005AC7 RID: 23239
		// (get) Token: 0x06012BE1 RID: 76769 RVA: 0x0072CD8B File Offset: 0x0072AF8B
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPRemoteWebSiteAppPart.validators;
			}
		}

		// Token: 0x17005AC8 RID: 23240
		// (get) Token: 0x06012BE2 RID: 76770 RVA: 0x0072CD92 File Offset: 0x0072AF92
		internal string ExtractedWebDeployFilePath
		{
			get
			{
				if (!base.IsExtracted)
				{
					throw new InvalidOperationException();
				}
				return this.extractedBasePartFilePath;
			}
		}

		// Token: 0x0400C561 RID: 50529
		private static IAppPartValidator[] validators = new IAppPartValidator[0];
	}
}
