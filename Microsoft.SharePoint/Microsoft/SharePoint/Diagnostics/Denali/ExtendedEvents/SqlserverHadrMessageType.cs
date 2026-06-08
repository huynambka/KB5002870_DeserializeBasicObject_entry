using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027A8 RID: 10152
	internal enum SqlserverHadrMessageType
	{
		// Token: 0x0400FA36 RID: 64054
		HadrMsgTypeBackupInfoMsg = 25,
		// Token: 0x0400FA37 RID: 64055
		HadrMsgTypeBackupSyncMsg = 24,
		// Token: 0x0400FA38 RID: 64056
		HadrMsgTypeConfigAck = 3,
		// Token: 0x0400FA39 RID: 64057
		HadrMsgTypeConfigFail,
		// Token: 0x0400FA3A RID: 64058
		HadrMsgTypeConfigSyn = 1,
		// Token: 0x0400FA3B RID: 64059
		HadrMsgTypeConfigSynAck,
		// Token: 0x0400FA3C RID: 64060
		HadrMsgTypeCount = 30,
		// Token: 0x0400FA3D RID: 64061
		HadrMsgTypeDBReplicaStatusChange = 19,
		// Token: 0x0400FA3E RID: 64062
		HadrMsgTypeEstablishDB = 8,
		// Token: 0x0400FA3F RID: 64063
		HadrMsgTypeExtendedRecoveryForksMsg = 28,
		// Token: 0x0400FA40 RID: 64064
		HadrMsgTypeExtendedRecoveryForksRequestMsg = 27,
		// Token: 0x0400FA41 RID: 64065
		HadrMsgTypeFileMetadataMsg = 16,
		// Token: 0x0400FA42 RID: 64066
		HadrMsgTypeFileMetadataRequestMsg = 15,
		// Token: 0x0400FA43 RID: 64067
		HadrMsgTypeFsBlockEndMsg = 20,
		// Token: 0x0400FA44 RID: 64068
		HadrMsgTypeFsDirCreateMsg,
		// Token: 0x0400FA45 RID: 64069
		HadrMsgTypeFsFileDataMsg = 23,
		// Token: 0x0400FA46 RID: 64070
		HadrMsgTypeFsFileRequestMsg = 22,
		// Token: 0x0400FA47 RID: 64071
		HadrMsgTypeInvalid = 0,
		// Token: 0x0400FA48 RID: 64072
		HadrMsgTypeLogBlockMsg = 9,
		// Token: 0x0400FA49 RID: 64073
		HadrMsgTypeLogFileMetadataMsg = 18,
		// Token: 0x0400FA4A RID: 64074
		HadrMsgTypeLogFileMetadataRequestMsg = 17,
		// Token: 0x0400FA4B RID: 64075
		HadrMsgTypeLogProgressMsg = 11,
		// Token: 0x0400FA4C RID: 64076
		HadrMsgTypePageCopyMsg = 14,
		// Token: 0x0400FA4D RID: 64077
		HadrMsgTypePageRequestMsg = 13,
		// Token: 0x0400FA4E RID: 64078
		HadrMsgTypePing = 6,
		// Token: 0x0400FA4F RID: 64079
		HadrMsgTypePrimaryProgressMsg = 12,
		// Token: 0x0400FA50 RID: 64080
		HadrMsgTypePrimarySync = 7,
		// Token: 0x0400FA51 RID: 64081
		HadrMsgTypeReset = 5,
		// Token: 0x0400FA52 RID: 64082
		HadrMsgTypeSyncLogProgressMsg = 26,
		// Token: 0x0400FA53 RID: 64083
		HadrMsgTypeTestConfigMsg = 29,
		// Token: 0x0400FA54 RID: 64084
		HadrMsgTypeVLFHeaderMsg = 10
	}
}
