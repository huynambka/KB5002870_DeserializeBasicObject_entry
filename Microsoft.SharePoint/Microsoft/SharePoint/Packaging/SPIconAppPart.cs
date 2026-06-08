using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Packaging;
using Microsoft.SharePoint.Packaging.Validators;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D9A RID: 7578
	internal class SPIconAppPart : SPAppPart
	{
		// Token: 0x06012B8C RID: 76684 RVA: 0x0072B662 File Offset: 0x00729862
		public SPIconAppPart(PackagePart iconPackagePart)
			: base(iconPackagePart)
		{
		}

		// Token: 0x17005ABB RID: 23227
		// (get) Token: 0x06012B8D RID: 76685 RVA: 0x0072B66B File Offset: 0x0072986B
		public PackagePart IconPackagePart
		{
			get
			{
				return this.basePart;
			}
		}

		// Token: 0x06012B8E RID: 76686 RVA: 0x0072B674 File Offset: 0x00729874
		public IconFormat GetImageFormat()
		{
			IconFormat iconFormat2;
			using (Bitmap bitmap = new Bitmap(this.basePart.GetStream()))
			{
				IconFormat iconFormat;
				string text;
				SPIconAppPartValidator.IsSupportedFormat(bitmap, out iconFormat, out text);
				iconFormat2 = iconFormat;
			}
			return iconFormat2;
		}

		// Token: 0x17005ABC RID: 23228
		// (get) Token: 0x06012B8F RID: 76687 RVA: 0x0072B6BC File Offset: 0x007298BC
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon";
			}
		}

		// Token: 0x17005ABD RID: 23229
		// (get) Token: 0x06012B90 RID: 76688 RVA: 0x0072B6C3 File Offset: 0x007298C3
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPIconAppPart.validators;
			}
		}

		// Token: 0x0400C557 RID: 50519
		private static IAppPartValidator[] validators = new IAppPartValidator[]
		{
			new SPIconAppPartValidator()
		};
	}
}
