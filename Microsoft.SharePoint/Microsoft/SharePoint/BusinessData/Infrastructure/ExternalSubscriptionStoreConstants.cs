using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020037FE RID: 14334
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class ExternalSubscriptionStoreConstants
	{
		// Token: 0x0401AE0D RID: 110093
		internal static Guid FeatureId = new Guid("5B10D113-2D0D-43BD-A2FD-F8BC879F5ABD");

		// Token: 0x0401AE0E RID: 110094
		internal static string FolderUrl = "_private/extsubs";

		// Token: 0x0401AE0F RID: 110095
		internal static Guid SubscriptionFldId = SPBuiltInFieldId.Title;

		// Token: 0x0401AE10 RID: 110096
		internal static Guid LobSubscriptionFldId = new Guid("{DC68A14F-1F78-4742-93A3-E4C7B27CFEAB}");

		// Token: 0x0401AE11 RID: 110097
		internal static Guid EntityNameFldId = new Guid("{7AD324C7-322B-47F6-BE0B-BB9687937505}");

		// Token: 0x0401AE12 RID: 110098
		internal static Guid EntityNamespaceFldId = new Guid("{F6B370E4-EAD4-4D1C-B3E9-ABE63C5F414C}");

		// Token: 0x0401AE13 RID: 110099
		internal static Guid LsiNameFldId = new Guid("{C32E4F71-C333-429D-84BF-581464ADE99C}");

		// Token: 0x0401AE14 RID: 110100
		internal static Guid ForwarderTypeFldId = new Guid("{452C4164-9630-473F-AE86-8E767EA717C5}");

		// Token: 0x0401AE15 RID: 110101
		internal static Guid CallbackUrlFldId = new Guid("{0FC9F8A2-AD02-40A1-A916-80FDC83D26AB}");

		// Token: 0x0401AE16 RID: 110102
		internal static Guid NotificationContextFldId = new Guid("{F2125F34-633B-4050-AE04-2506E0D6716B}");

		// Token: 0x0401AE17 RID: 110103
		internal static Guid EntityEventTypeFldId = new Guid("{70133BDE-5671-47C0-853D-C1630DCC6E47}");

		// Token: 0x0401AE18 RID: 110104
		internal static string SubscriptionIdQuery = "<Where><Eq><FieldRef Name=\"Title\" /><Value Type=\"Text\">{0}</Value></Eq></Where>";

		// Token: 0x0401AE19 RID: 110105
		internal static string CallbackQuery = "<Where><And><Eq><FieldRef Name=\"ForwarderType\" /><Value Type=\"Text\">{0}</Value></Eq><Eq><FieldRef Name=\"NotificationContext\" /><Value Type=\"Text\">{1}</Value></Eq></And></Where>";
	}
}
