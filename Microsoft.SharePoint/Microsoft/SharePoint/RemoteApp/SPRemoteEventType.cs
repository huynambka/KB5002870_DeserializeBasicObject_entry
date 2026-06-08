using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x0200138D RID: 5005
	[DataContract(Name = "RemoteEventType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.SharePoint.Test")]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	public enum SPRemoteEventType
	{
		// Token: 0x04008186 RID: 33158
		[EnumMember]
		AppInstalled = 10701,
		// Token: 0x04008187 RID: 33159
		[EnumMember]
		AppUpgraded,
		// Token: 0x04008188 RID: 33160
		[EnumMember]
		AppUninstalling,
		// Token: 0x04008189 RID: 33161
		[EnumMember]
		ItemAdding = 1,
		// Token: 0x0400818A RID: 33162
		[EnumMember]
		ItemUpdating,
		// Token: 0x0400818B RID: 33163
		[EnumMember]
		ItemDeleting,
		// Token: 0x0400818C RID: 33164
		[EnumMember]
		ItemCheckingIn,
		// Token: 0x0400818D RID: 33165
		[EnumMember]
		ItemCheckingOut,
		// Token: 0x0400818E RID: 33166
		[EnumMember]
		ItemUncheckingOut,
		// Token: 0x0400818F RID: 33167
		[EnumMember]
		ItemAttachmentAdding,
		// Token: 0x04008190 RID: 33168
		[EnumMember]
		ItemAttachmentDeleting,
		// Token: 0x04008191 RID: 33169
		[EnumMember]
		ItemFileMoving,
		// Token: 0x04008192 RID: 33170
		[EnumMember]
		ItemVersionDeleting = 11,
		// Token: 0x04008193 RID: 33171
		[EnumMember]
		FieldAdding = 101,
		// Token: 0x04008194 RID: 33172
		[EnumMember]
		FieldUpdating,
		// Token: 0x04008195 RID: 33173
		[EnumMember]
		FieldDeleting,
		// Token: 0x04008196 RID: 33174
		[EnumMember]
		ListAdding,
		// Token: 0x04008197 RID: 33175
		[EnumMember]
		ListDeleting,
		// Token: 0x04008198 RID: 33176
		[EnumMember]
		SiteDeleting = 201,
		// Token: 0x04008199 RID: 33177
		[EnumMember]
		WebDeleting,
		// Token: 0x0400819A RID: 33178
		[EnumMember]
		WebMoving,
		// Token: 0x0400819B RID: 33179
		[EnumMember]
		WebAdding,
		// Token: 0x0400819C RID: 33180
		[EnumMember]
		GroupAdding = 301,
		// Token: 0x0400819D RID: 33181
		[EnumMember]
		GroupUpdating,
		// Token: 0x0400819E RID: 33182
		[EnumMember]
		GroupDeleting,
		// Token: 0x0400819F RID: 33183
		[EnumMember]
		GroupUserAdding,
		// Token: 0x040081A0 RID: 33184
		[EnumMember]
		GroupUserDeleting,
		// Token: 0x040081A1 RID: 33185
		[EnumMember]
		RoleDefinitionAdding,
		// Token: 0x040081A2 RID: 33186
		[EnumMember]
		RoleDefinitionUpdating,
		// Token: 0x040081A3 RID: 33187
		[EnumMember]
		RoleDefinitionDeleting,
		// Token: 0x040081A4 RID: 33188
		[EnumMember]
		RoleAssignmentAdding,
		// Token: 0x040081A5 RID: 33189
		[EnumMember]
		RoleAssignmentDeleting,
		// Token: 0x040081A6 RID: 33190
		[EnumMember]
		InheritanceBreaking,
		// Token: 0x040081A7 RID: 33191
		[EnumMember]
		InheritanceResetting,
		// Token: 0x040081A8 RID: 33192
		[EnumMember]
		ItemAdded = 10001,
		// Token: 0x040081A9 RID: 33193
		[EnumMember]
		ItemUpdated,
		// Token: 0x040081AA RID: 33194
		[EnumMember]
		ItemDeleted,
		// Token: 0x040081AB RID: 33195
		[EnumMember]
		ItemCheckedIn,
		// Token: 0x040081AC RID: 33196
		[EnumMember]
		ItemCheckedOut,
		// Token: 0x040081AD RID: 33197
		[EnumMember]
		ItemUncheckedOut,
		// Token: 0x040081AE RID: 33198
		[EnumMember]
		ItemAttachmentAdded,
		// Token: 0x040081AF RID: 33199
		[EnumMember]
		ItemAttachmentDeleted,
		// Token: 0x040081B0 RID: 33200
		[EnumMember]
		ItemFileMoved,
		// Token: 0x040081B1 RID: 33201
		[EnumMember]
		ItemFileConverted,
		// Token: 0x040081B2 RID: 33202
		[EnumMember]
		ItemVersionDeleted,
		// Token: 0x040081B3 RID: 33203
		[EnumMember]
		FieldAdded = 10101,
		// Token: 0x040081B4 RID: 33204
		[EnumMember]
		FieldUpdated,
		// Token: 0x040081B5 RID: 33205
		[EnumMember]
		FieldDeleted,
		// Token: 0x040081B6 RID: 33206
		[EnumMember]
		ListAdded,
		// Token: 0x040081B7 RID: 33207
		[EnumMember]
		ListDeleted,
		// Token: 0x040081B8 RID: 33208
		[EnumMember]
		SiteDeleted = 10201,
		// Token: 0x040081B9 RID: 33209
		[EnumMember]
		WebDeleted,
		// Token: 0x040081BA RID: 33210
		[EnumMember]
		WebMoved,
		// Token: 0x040081BB RID: 33211
		[EnumMember]
		WebProvisioned,
		// Token: 0x040081BC RID: 33212
		[EnumMember]
		WebRestored,
		// Token: 0x040081BD RID: 33213
		[EnumMember]
		EntityInstanceAdded = 10601,
		// Token: 0x040081BE RID: 33214
		[EnumMember]
		EntityInstanceUpdated,
		// Token: 0x040081BF RID: 33215
		[EnumMember]
		EntityInstanceDeleted,
		// Token: 0x040081C0 RID: 33216
		[EnumMember]
		GroupAdded = 10301,
		// Token: 0x040081C1 RID: 33217
		[EnumMember]
		GroupUpdated,
		// Token: 0x040081C2 RID: 33218
		[EnumMember]
		GroupDeleted,
		// Token: 0x040081C3 RID: 33219
		[EnumMember]
		GroupUserAdded,
		// Token: 0x040081C4 RID: 33220
		[EnumMember]
		GroupUserDeleted,
		// Token: 0x040081C5 RID: 33221
		[EnumMember]
		RoleDefinitionAdded,
		// Token: 0x040081C6 RID: 33222
		[EnumMember]
		RoleDefinitionUpdated,
		// Token: 0x040081C7 RID: 33223
		[EnumMember]
		RoleDefinitionDeleted,
		// Token: 0x040081C8 RID: 33224
		[EnumMember]
		RoleAssignmentAdded,
		// Token: 0x040081C9 RID: 33225
		[EnumMember]
		RoleAssignmentDeleted,
		// Token: 0x040081CA RID: 33226
		[EnumMember]
		InheritanceBroken,
		// Token: 0x040081CB RID: 33227
		[EnumMember]
		InheritanceReset
	}
}
