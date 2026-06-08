using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E51 RID: 7761
	internal interface IAcl
	{
		// Token: 0x17005CAC RID: 23724
		// (get) Token: 0x060132C0 RID: 78528
		string StrWebUrl { get; }

		// Token: 0x17005CAD RID: 23725
		// (get) Token: 0x060132C1 RID: 78529
		string StrMailUrl { get; }

		// Token: 0x17005CAE RID: 23726
		// (get) Token: 0x060132C2 RID: 78530
		string StrUrl { get; }

		// Token: 0x17005CAF RID: 23727
		// (get) Token: 0x060132C3 RID: 78531
		string StrName { get; }

		// Token: 0x17005CB0 RID: 23728
		// (get) Token: 0x060132C4 RID: 78532
		string StrMailSubject { get; }

		// Token: 0x17005CB1 RID: 23729
		// (get) Token: 0x060132C5 RID: 78533
		string StrMailBody { get; }

		// Token: 0x17005CB2 RID: 23730
		// (get) Token: 0x060132C6 RID: 78534
		string StrWarningToUnique { get; }

		// Token: 0x17005CB3 RID: 23731
		// (get) Token: 0x060132C7 RID: 78535
		string StrWarningToUniqueHasUniqueColumns { get; }

		// Token: 0x17005CB4 RID: 23732
		// (get) Token: 0x060132C8 RID: 78536
		string StrWarningToInherit { get; }

		// Token: 0x17005CB5 RID: 23733
		// (get) Token: 0x060132C9 RID: 78537
		string StrUniquePermPageDescription { get; }

		// Token: 0x17005CB6 RID: 23734
		// (get) Token: 0x060132CA RID: 78538
		string StrInheritedPermPageDescription { get; }

		// Token: 0x17005CB7 RID: 23735
		// (get) Token: 0x060132CB RID: 78539
		string StrUniquePermPageStatus { get; }

		// Token: 0x17005CB8 RID: 23736
		// (get) Token: 0x060132CC RID: 78540
		string StrInheritedPermPageStatus { get; }

		// Token: 0x17005CB9 RID: 23737
		// (get) Token: 0x060132CD RID: 78541
		string StrObjectType { get; }

		// Token: 0x17005CBA RID: 23738
		// (get) Token: 0x060132CE RID: 78542
		bool IrmEnabled { get; }

		// Token: 0x17005CBB RID: 23739
		// (get) Token: 0x060132CF RID: 78543
		bool CanManageSharingLink { get; }
	}
}
