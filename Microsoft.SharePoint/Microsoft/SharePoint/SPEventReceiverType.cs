using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001364 RID: 4964
	[SubsetCallableType]
	[ClientCallableType(Name = "EventReceiverType")]
	public enum SPEventReceiverType
	{
		// Token: 0x04007FF7 RID: 32759
		InvalidReceiver = -1,
		// Token: 0x04007FF8 RID: 32760
		ItemAdding = 1,
		// Token: 0x04007FF9 RID: 32761
		ItemUpdating,
		// Token: 0x04007FFA RID: 32762
		ItemDeleting,
		// Token: 0x04007FFB RID: 32763
		ItemCheckingIn,
		// Token: 0x04007FFC RID: 32764
		ItemCheckingOut,
		// Token: 0x04007FFD RID: 32765
		ItemUncheckingOut,
		// Token: 0x04007FFE RID: 32766
		ItemAttachmentAdding,
		// Token: 0x04007FFF RID: 32767
		ItemAttachmentDeleting,
		// Token: 0x04008000 RID: 32768
		ItemFileMoving,
		// Token: 0x04008001 RID: 32769
		ItemVersionDeleting = 11,
		// Token: 0x04008002 RID: 32770
		FieldAdding = 101,
		// Token: 0x04008003 RID: 32771
		FieldUpdating,
		// Token: 0x04008004 RID: 32772
		FieldDeleting,
		// Token: 0x04008005 RID: 32773
		ListAdding,
		// Token: 0x04008006 RID: 32774
		ListDeleting,
		// Token: 0x04008007 RID: 32775
		SiteDeleting = 201,
		// Token: 0x04008008 RID: 32776
		WebDeleting,
		// Token: 0x04008009 RID: 32777
		WebMoving,
		// Token: 0x0400800A RID: 32778
		WebAdding,
		// Token: 0x0400800B RID: 32779
		SiteMovingFromGeoLocation = 206,
		// Token: 0x0400800C RID: 32780
		GroupAdding = 301,
		// Token: 0x0400800D RID: 32781
		GroupUpdating,
		// Token: 0x0400800E RID: 32782
		GroupDeleting,
		// Token: 0x0400800F RID: 32783
		GroupUserAdding,
		// Token: 0x04008010 RID: 32784
		GroupUserDeleting,
		// Token: 0x04008011 RID: 32785
		RoleDefinitionAdding,
		// Token: 0x04008012 RID: 32786
		RoleDefinitionUpdating,
		// Token: 0x04008013 RID: 32787
		RoleDefinitionDeleting,
		// Token: 0x04008014 RID: 32788
		RoleAssignmentAdding,
		// Token: 0x04008015 RID: 32789
		RoleAssignmentDeleting,
		// Token: 0x04008016 RID: 32790
		InheritanceBreaking,
		// Token: 0x04008017 RID: 32791
		InheritanceResetting,
		// Token: 0x04008018 RID: 32792
		WorkflowStarting = 501,
		// Token: 0x04008019 RID: 32793
		ItemAdded = 10001,
		// Token: 0x0400801A RID: 32794
		ItemUpdated,
		// Token: 0x0400801B RID: 32795
		ItemDeleted,
		// Token: 0x0400801C RID: 32796
		ItemCheckedIn,
		// Token: 0x0400801D RID: 32797
		ItemCheckedOut,
		// Token: 0x0400801E RID: 32798
		ItemUncheckedOut,
		// Token: 0x0400801F RID: 32799
		ItemAttachmentAdded,
		// Token: 0x04008020 RID: 32800
		ItemAttachmentDeleted,
		// Token: 0x04008021 RID: 32801
		ItemFileMoved,
		// Token: 0x04008022 RID: 32802
		ItemFileConverted,
		// Token: 0x04008023 RID: 32803
		ItemVersionDeleted,
		// Token: 0x04008024 RID: 32804
		FieldAdded = 10101,
		// Token: 0x04008025 RID: 32805
		FieldUpdated,
		// Token: 0x04008026 RID: 32806
		FieldDeleted,
		// Token: 0x04008027 RID: 32807
		ListAdded,
		// Token: 0x04008028 RID: 32808
		ListDeleted,
		// Token: 0x04008029 RID: 32809
		SiteDeleted = 10201,
		// Token: 0x0400802A RID: 32810
		WebDeleted,
		// Token: 0x0400802B RID: 32811
		WebRestored = 10205,
		// Token: 0x0400802C RID: 32812
		WebMoved = 10203,
		// Token: 0x0400802D RID: 32813
		WebProvisioned,
		// Token: 0x0400802E RID: 32814
		GroupAdded = 10301,
		// Token: 0x0400802F RID: 32815
		GroupUpdated,
		// Token: 0x04008030 RID: 32816
		GroupDeleted,
		// Token: 0x04008031 RID: 32817
		GroupUserAdded,
		// Token: 0x04008032 RID: 32818
		GroupUserDeleted,
		// Token: 0x04008033 RID: 32819
		RoleDefinitionAdded,
		// Token: 0x04008034 RID: 32820
		RoleDefinitionUpdated,
		// Token: 0x04008035 RID: 32821
		RoleDefinitionDeleted,
		// Token: 0x04008036 RID: 32822
		RoleAssignmentAdded,
		// Token: 0x04008037 RID: 32823
		RoleAssignmentDeleted,
		// Token: 0x04008038 RID: 32824
		InheritanceBroken,
		// Token: 0x04008039 RID: 32825
		InheritanceReset,
		// Token: 0x0400803A RID: 32826
		WorkflowStarted = 10501,
		// Token: 0x0400803B RID: 32827
		WorkflowPostponed,
		// Token: 0x0400803C RID: 32828
		WorkflowCompleted,
		// Token: 0x0400803D RID: 32829
		EntityInstanceAdded = 10601,
		// Token: 0x0400803E RID: 32830
		EntityInstanceUpdated,
		// Token: 0x0400803F RID: 32831
		EntityInstanceDeleted,
		// Token: 0x04008040 RID: 32832
		AppInstalled = 10701,
		// Token: 0x04008041 RID: 32833
		AppUpgraded,
		// Token: 0x04008042 RID: 32834
		AppUninstalling,
		// Token: 0x04008043 RID: 32835
		EmailReceived = 20000,
		// Token: 0x04008044 RID: 32836
		ContextEvent = 32766
	}
}
