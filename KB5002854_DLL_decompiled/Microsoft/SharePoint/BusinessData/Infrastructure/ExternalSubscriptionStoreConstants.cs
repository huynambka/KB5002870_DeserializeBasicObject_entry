using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class ExternalSubscriptionStoreConstants
{
	internal static Guid FeatureId = new Guid("5B10D113-2D0D-43BD-A2FD-F8BC879F5ABD");

	internal static string FolderUrl = "_private/extsubs";

	internal static Guid SubscriptionFldId = SPBuiltInFieldId.Title;

	internal static Guid LobSubscriptionFldId = new Guid("{DC68A14F-1F78-4742-93A3-E4C7B27CFEAB}");

	internal static Guid EntityNameFldId = new Guid("{7AD324C7-322B-47F6-BE0B-BB9687937505}");

	internal static Guid EntityNamespaceFldId = new Guid("{F6B370E4-EAD4-4D1C-B3E9-ABE63C5F414C}");

	internal static Guid LsiNameFldId = new Guid("{C32E4F71-C333-429D-84BF-581464ADE99C}");

	internal static Guid ForwarderTypeFldId = new Guid("{452C4164-9630-473F-AE86-8E767EA717C5}");

	internal static Guid CallbackUrlFldId = new Guid("{0FC9F8A2-AD02-40A1-A916-80FDC83D26AB}");

	internal static Guid NotificationContextFldId = new Guid("{F2125F34-633B-4050-AE04-2506E0D6716B}");

	internal static Guid EntityEventTypeFldId = new Guid("{70133BDE-5671-47C0-853D-C1630DCC6E47}");

	internal static string SubscriptionIdQuery = "<Where><Eq><FieldRef Name=\"Title\" /><Value Type=\"Text\">{0}</Value></Eq></Where>";

	internal static string CallbackQuery = "<Where><And><Eq><FieldRef Name=\"ForwarderType\" /><Value Type=\"Text\">{0}</Value></Eq><Eq><FieldRef Name=\"NotificationContext\" /><Value Type=\"Text\">{1}</Value></Eq></And></Where>";
}
