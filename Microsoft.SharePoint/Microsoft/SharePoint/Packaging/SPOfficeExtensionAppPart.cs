using System;
using System.Collections.Generic;
using System.IO.Packaging;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D9D RID: 7581
	internal class SPOfficeExtensionAppPart : SPAppPart
	{
		// Token: 0x06012BAB RID: 76715 RVA: 0x0072BBC0 File Offset: 0x00729DC0
		internal SPOfficeExtensionAppPart(PackagePart part)
			: base(part)
		{
		}

		// Token: 0x17005AC0 RID: 23232
		// (get) Token: 0x06012BAC RID: 76716 RVA: 0x0072BBC9 File Offset: 0x00729DC9
		[PoundPercentUnsafe(Message = "Use ManifestResourcePath", ID = "c18878ed-8f49-47f6-8bd4-2ec037a10e90")]
		internal string ManifestPath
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

		// Token: 0x17005AC1 RID: 23233
		// (get) Token: 0x06012BAD RID: 76717 RVA: 0x0072BBDF File Offset: 0x00729DDF
		internal SPResourcePath ManifestResourcePath
		{
			get
			{
				if (!base.IsExtracted)
				{
					throw new InvalidOperationException();
				}
				return SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(this.extractedBasePartFilePath, false));
			}
		}

		// Token: 0x17005AC2 RID: 23234
		// (get) Token: 0x06012BAE RID: 76718 RVA: 0x0072BC00 File Offset: 0x00729E00
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-oemanifest";
			}
		}

		// Token: 0x17005AC3 RID: 23235
		// (get) Token: 0x06012BAF RID: 76719 RVA: 0x0072BC07 File Offset: 0x00729E07
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPOfficeExtensionAppPart.validators;
			}
		}

		// Token: 0x0400C55A RID: 50522
		private static IAppPartValidator[] validators = new IAppPartValidator[0];
	}
}
