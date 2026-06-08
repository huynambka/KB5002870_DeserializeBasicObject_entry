using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D32 RID: 7474
	[ClientCallableType(Name = "NavigationNodeEntityData", ServerTypeId = "{bbadad58-037c-4d0d-8f81-e6090cae80df}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal class SPNavigationNodeEntityData
	{
		// Token: 0x170059CA RID: 22986
		// (get) Token: 0x060127DB RID: 75739 RVA: 0x00718700 File Offset: 0x00716900
		// (set) Token: 0x060127DC RID: 75740 RVA: 0x00718708 File Offset: 0x00716908
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x170059CB RID: 22987
		// (get) Token: 0x060127DD RID: 75741 RVA: 0x00718711 File Offset: 0x00716911
		// (set) Token: 0x060127DE RID: 75742 RVA: 0x00718719 File Offset: 0x00716919
		[ClientCallable]
		public string Url { get; set; }

		// Token: 0x170059CC RID: 22988
		// (get) Token: 0x060127DF RID: 75743 RVA: 0x00718722 File Offset: 0x00716922
		// (set) Token: 0x060127E0 RID: 75744 RVA: 0x0071872A File Offset: 0x0071692A
		[ClientCallable]
		public bool IsVisible { get; set; }
	}
}
