using System;
using System.Collections.Generic;
using System.IO.Packaging;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DA9 RID: 7593
	internal class SPSearchConfigAppPart : SPAppPart
	{
		// Token: 0x06012C42 RID: 76866 RVA: 0x00730633 File Offset: 0x0072E833
		public SPSearchConfigAppPart(PackagePart searchPackagePart)
			: base(searchPackagePart)
		{
		}

		// Token: 0x17005AD0 RID: 23248
		// (get) Token: 0x06012C43 RID: 76867 RVA: 0x0073063C File Offset: 0x0072E83C
		public PackagePart SearchConfigPackagePart
		{
			get
			{
				return this.basePart;
			}
		}

		// Token: 0x17005AD1 RID: 23249
		// (get) Token: 0x06012C44 RID: 76868 RVA: 0x00730644 File Offset: 0x0072E844
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig";
			}
		}

		// Token: 0x17005AD2 RID: 23250
		// (get) Token: 0x06012C45 RID: 76869 RVA: 0x0073064B File Offset: 0x0072E84B
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPSearchConfigAppPart.validators;
			}
		}

		// Token: 0x0400C56C RID: 50540
		private static IAppPartValidator[] validators = new IAppPartValidator[0];
	}
}
