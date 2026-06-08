using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001936 RID: 6454
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public enum SPEventReceiverType
	{
		// Token: 0x0400A5AF RID: 42415
		ItemAdding,
		// Token: 0x0400A5B0 RID: 42416
		ItemUpdating,
		// Token: 0x0400A5B1 RID: 42417
		ItemDeleting,
		// Token: 0x0400A5B2 RID: 42418
		ItemCheckingIn,
		// Token: 0x0400A5B3 RID: 42419
		ItemCheckingOut,
		// Token: 0x0400A5B4 RID: 42420
		ItemUncheckingOut,
		// Token: 0x0400A5B5 RID: 42421
		ItemAttachmentAdding,
		// Token: 0x0400A5B6 RID: 42422
		ItemAttachmentDeleting,
		// Token: 0x0400A5B7 RID: 42423
		ItemFileMoving,
		// Token: 0x0400A5B8 RID: 42424
		ItemVersionDeleting,
		// Token: 0x0400A5B9 RID: 42425
		FieldAdding,
		// Token: 0x0400A5BA RID: 42426
		FieldUpdating,
		// Token: 0x0400A5BB RID: 42427
		FieldDeleting,
		// Token: 0x0400A5BC RID: 42428
		ListAdding,
		// Token: 0x0400A5BD RID: 42429
		ListDeleting,
		// Token: 0x0400A5BE RID: 42430
		SiteDeleting,
		// Token: 0x0400A5BF RID: 42431
		WebDeleting,
		// Token: 0x0400A5C0 RID: 42432
		WebMoving,
		// Token: 0x0400A5C1 RID: 42433
		WebAdding,
		// Token: 0x0400A5C2 RID: 42434
		GroupAdding,
		// Token: 0x0400A5C3 RID: 42435
		GroupUpdating,
		// Token: 0x0400A5C4 RID: 42436
		GroupDeleting,
		// Token: 0x0400A5C5 RID: 42437
		GroupUserAdding,
		// Token: 0x0400A5C6 RID: 42438
		GroupUserDeleting,
		// Token: 0x0400A5C7 RID: 42439
		RoleDefinitionAdding,
		// Token: 0x0400A5C8 RID: 42440
		RoleDefinitionUpdating,
		// Token: 0x0400A5C9 RID: 42441
		RoleDefinitionDeleting,
		// Token: 0x0400A5CA RID: 42442
		RoleAssignmentAdding,
		// Token: 0x0400A5CB RID: 42443
		RoleAssignmentDeleting,
		// Token: 0x0400A5CC RID: 42444
		InheritanceBreaking,
		// Token: 0x0400A5CD RID: 42445
		InheritanceResetting,
		// Token: 0x0400A5CE RID: 42446
		ItemAdded,
		// Token: 0x0400A5CF RID: 42447
		ItemUpdated,
		// Token: 0x0400A5D0 RID: 42448
		ItemDeleted,
		// Token: 0x0400A5D1 RID: 42449
		ItemCheckedIn,
		// Token: 0x0400A5D2 RID: 42450
		ItemCheckedOut,
		// Token: 0x0400A5D3 RID: 42451
		ItemUncheckedOut,
		// Token: 0x0400A5D4 RID: 42452
		ItemAttachmentAdded,
		// Token: 0x0400A5D5 RID: 42453
		ItemAttachmentDeleted,
		// Token: 0x0400A5D6 RID: 42454
		ItemFileMoved,
		// Token: 0x0400A5D7 RID: 42455
		ItemFileConverted,
		// Token: 0x0400A5D8 RID: 42456
		ItemFileTransformed,
		// Token: 0x0400A5D9 RID: 42457
		ItemVersionDeleted,
		// Token: 0x0400A5DA RID: 42458
		FieldAdded,
		// Token: 0x0400A5DB RID: 42459
		FieldUpdated,
		// Token: 0x0400A5DC RID: 42460
		FieldDeleted,
		// Token: 0x0400A5DD RID: 42461
		ListAdded,
		// Token: 0x0400A5DE RID: 42462
		ListDeleted,
		// Token: 0x0400A5DF RID: 42463
		SiteDeleted,
		// Token: 0x0400A5E0 RID: 42464
		WebDeleted,
		// Token: 0x0400A5E1 RID: 42465
		WebMoved,
		// Token: 0x0400A5E2 RID: 42466
		WebProvisioned,
		// Token: 0x0400A5E3 RID: 42467
		WebRestored,
		// Token: 0x0400A5E4 RID: 42468
		GroupAdded,
		// Token: 0x0400A5E5 RID: 42469
		GroupUpdated,
		// Token: 0x0400A5E6 RID: 42470
		GroupDeleted,
		// Token: 0x0400A5E7 RID: 42471
		GroupUserAdded,
		// Token: 0x0400A5E8 RID: 42472
		GroupUserDeleted,
		// Token: 0x0400A5E9 RID: 42473
		RoleDefinitionAdded,
		// Token: 0x0400A5EA RID: 42474
		RoleDefinitionUpdated,
		// Token: 0x0400A5EB RID: 42475
		RoleDefinitionDeleted,
		// Token: 0x0400A5EC RID: 42476
		RoleAssignmentAdded,
		// Token: 0x0400A5ED RID: 42477
		RoleAssignmentDeleted,
		// Token: 0x0400A5EE RID: 42478
		InheritanceBroken,
		// Token: 0x0400A5EF RID: 42479
		InheritanceReset,
		// Token: 0x0400A5F0 RID: 42480
		EmailReceived,
		// Token: 0x0400A5F1 RID: 42481
		ContextEvent,
		// Token: 0x0400A5F2 RID: 42482
		InvalidReceiver,
		// Token: 0x0400A5F3 RID: 42483
		WorkflowCompleted,
		// Token: 0x0400A5F4 RID: 42484
		SiteMovingFromGeoLocation
	}
}
