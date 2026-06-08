using System;
using System.Collections.Generic;
using System.IO.Packaging;
using Microsoft.SharePoint.Packaging.Validators;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DB5 RID: 7605
	internal class SPClientSideAssetAppPart : SPAppPart
	{
		// Token: 0x06012CE5 RID: 77029 RVA: 0x00736F4C File Offset: 0x0073514C
		public SPClientSideAssetAppPart(PackagePart clientSideAssetAppPart)
			: base(clientSideAssetAppPart)
		{
			IList<PackagePart> multipleTargetPartsOfRelationship = SPPackageUtility.GetMultipleTargetPartsOfRelationship(clientSideAssetAppPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/clientsideasset");
			if (multipleTargetPartsOfRelationship == null)
			{
				this.m_clientSideAssetParts = new List<PackagePart>();
				return;
			}
			this.m_clientSideAssetParts = multipleTargetPartsOfRelationship;
		}

		// Token: 0x17005AE2 RID: 23266
		// (get) Token: 0x06012CE6 RID: 77030 RVA: 0x00736F82 File Offset: 0x00735182
		public PackagePart ClientSideAssetAppPart
		{
			get
			{
				return this.basePart;
			}
		}

		// Token: 0x17005AE3 RID: 23267
		// (get) Token: 0x06012CE7 RID: 77031 RVA: 0x00736F8A File Offset: 0x0073518A
		internal override string ManifestRelationshipType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset";
			}
		}

		// Token: 0x17005AE4 RID: 23268
		// (get) Token: 0x06012CE8 RID: 77032 RVA: 0x00736F91 File Offset: 0x00735191
		public IList<PackagePart> ClientSideAssetParts
		{
			get
			{
				return this.m_clientSideAssetParts;
			}
		}

		// Token: 0x17005AE5 RID: 23269
		// (get) Token: 0x06012CE9 RID: 77033 RVA: 0x00736F99 File Offset: 0x00735199
		protected override IEnumerable<IAppPartValidator> Validators
		{
			get
			{
				return SPClientSideAssetAppPart.validators;
			}
		}

		// Token: 0x0400C58F RID: 50575
		private static IAppPartValidator[] validators = new IAppPartValidator[]
		{
			new SPClientSideAssetAppPartValidator()
		};

		// Token: 0x0400C590 RID: 50576
		private IList<PackagePart> m_clientSideAssetParts;
	}
}
