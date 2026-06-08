using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005AE RID: 1454
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "MsolTask", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum MsolTask
	{
		// Token: 0x0400240B RID: 9227
		[EnumMember]
		ListUsers,
		// Token: 0x0400240C RID: 9228
		[EnumMember]
		GetUser,
		// Token: 0x0400240D RID: 9229
		[EnumMember]
		GetUserProperties,
		// Token: 0x0400240E RID: 9230
		[EnumMember]
		AddUser,
		// Token: 0x0400240F RID: 9231
		[EnumMember]
		RemoveUser,
		// Token: 0x04002410 RID: 9232
		[EnumMember]
		SetUser,
		// Token: 0x04002411 RID: 9233
		[EnumMember]
		ChangeUserPrincipalName,
		// Token: 0x04002412 RID: 9234
		[EnumMember]
		ResetUserPassword,
		// Token: 0x04002413 RID: 9235
		[EnumMember]
		ListUserLicenses,
		// Token: 0x04002414 RID: 9236
		[EnumMember]
		SetUserLicense,
		// Token: 0x04002415 RID: 9237
		[EnumMember]
		ListContacts,
		// Token: 0x04002416 RID: 9238
		[EnumMember]
		GetContact,
		// Token: 0x04002417 RID: 9239
		[EnumMember]
		GetContactProperties,
		// Token: 0x04002418 RID: 9240
		[EnumMember]
		AddContact,
		// Token: 0x04002419 RID: 9241
		[EnumMember]
		RemoveContact,
		// Token: 0x0400241A RID: 9242
		[EnumMember]
		SetContact,
		// Token: 0x0400241B RID: 9243
		[EnumMember]
		ListGroups,
		// Token: 0x0400241C RID: 9244
		[EnumMember]
		GetGroup,
		// Token: 0x0400241D RID: 9245
		[EnumMember]
		AddGroup,
		// Token: 0x0400241E RID: 9246
		[EnumMember]
		RemoveGroup,
		// Token: 0x0400241F RID: 9247
		[EnumMember]
		SetGroup,
		// Token: 0x04002420 RID: 9248
		[EnumMember]
		ListGroupMembers,
		// Token: 0x04002421 RID: 9249
		[EnumMember]
		AddGroupMembers,
		// Token: 0x04002422 RID: 9250
		[EnumMember]
		RemoveGroupMembers,
		// Token: 0x04002423 RID: 9251
		[EnumMember]
		GetCompanyInfo,
		// Token: 0x04002424 RID: 9252
		[EnumMember]
		SetCompanyInfo,
		// Token: 0x04002425 RID: 9253
		[EnumMember]
		ListSubscriptions,
		// Token: 0x04002426 RID: 9254
		[EnumMember]
		GetSubscription,
		// Token: 0x04002427 RID: 9255
		[EnumMember]
		ListDomains,
		// Token: 0x04002428 RID: 9256
		[EnumMember]
		GetDomain,
		// Token: 0x04002429 RID: 9257
		[EnumMember]
		AddDomain,
		// Token: 0x0400242A RID: 9258
		[EnumMember]
		RemoveDomain,
		// Token: 0x0400242B RID: 9259
		[EnumMember]
		SetDomain,
		// Token: 0x0400242C RID: 9260
		[EnumMember]
		VerifyDomain,
		// Token: 0x0400242D RID: 9261
		[EnumMember]
		ListUserViews,
		// Token: 0x0400242E RID: 9262
		[EnumMember]
		GetUserView,
		// Token: 0x0400242F RID: 9263
		[EnumMember]
		AddUserView,
		// Token: 0x04002430 RID: 9264
		[EnumMember]
		RemoveUserView,
		// Token: 0x04002431 RID: 9265
		[EnumMember]
		SetUserView,
		// Token: 0x04002432 RID: 9266
		[EnumMember]
		ListRoles,
		// Token: 0x04002433 RID: 9267
		[EnumMember]
		GetRole,
		// Token: 0x04002434 RID: 9268
		[EnumMember]
		ListRoleMembers,
		// Token: 0x04002435 RID: 9269
		[EnumMember]
		AddRoleMembers,
		// Token: 0x04002436 RID: 9270
		[EnumMember]
		RemoveRoleMembers,
		// Token: 0x04002437 RID: 9271
		[EnumMember]
		ListUserRoles,
		// Token: 0x04002438 RID: 9272
		[EnumMember]
		ManageSupportTickets,
		// Token: 0x04002439 RID: 9273
		[EnumMember]
		MonitorServiceHealth,
		// Token: 0x0400243A RID: 9274
		[EnumMember]
		UseDirectorySync,
		// Token: 0x0400243B RID: 9275
		[EnumMember]
		AccessServiceSettings,
		// Token: 0x0400243C RID: 9276
		[EnumMember]
		ListPartnerContracts,
		// Token: 0x0400243D RID: 9277
		[EnumMember]
		GetDomainCapabilityDns,
		// Token: 0x0400243E RID: 9278
		[EnumMember]
		GetDomainVerificationDns,
		// Token: 0x0400243F RID: 9279
		[EnumMember]
		SetDomainAuthentication,
		// Token: 0x04002440 RID: 9280
		[EnumMember]
		VerifyDomainCapability,
		// Token: 0x04002441 RID: 9281
		[EnumMember]
		BillingAdministration,
		// Token: 0x04002442 RID: 9282
		[EnumMember]
		GetDomainFederationSettings,
		// Token: 0x04002443 RID: 9283
		[EnumMember]
		SetDomainFederationSettings,
		// Token: 0x04002444 RID: 9284
		[EnumMember]
		PromoteTenant,
		// Token: 0x04002445 RID: 9285
		[EnumMember]
		DemoteTenant,
		// Token: 0x04002446 RID: 9286
		[EnumMember]
		SetCompanyContactInformation,
		// Token: 0x04002447 RID: 9287
		[EnumMember]
		SetCompanyDirSyncEnabled,
		// Token: 0x04002448 RID: 9288
		[EnumMember]
		SetPartnerInformation,
		// Token: 0x04002449 RID: 9289
		[EnumMember]
		SetDapEnabled,
		// Token: 0x0400244A RID: 9290
		[EnumMember]
		AddPartner,
		// Token: 0x0400244B RID: 9291
		[EnumMember]
		RemovePartner,
		// Token: 0x0400244C RID: 9292
		[EnumMember]
		ListPartners,
		// Token: 0x0400244D RID: 9293
		[EnumMember]
		SetUserPhoto,
		// Token: 0x0400244E RID: 9294
		[EnumMember]
		GetUserPhoto,
		// Token: 0x0400244F RID: 9295
		[EnumMember]
		CheckLicense,
		// Token: 0x04002450 RID: 9296
		[EnumMember]
		SetUserLicenseProperties,
		// Token: 0x04002451 RID: 9297
		[EnumMember]
		SetAccountEnabledAttribute,
		// Token: 0x04002452 RID: 9298
		[EnumMember]
		GetUsageLocations,
		// Token: 0x04002453 RID: 9299
		[EnumMember]
		AddServicePrincipal,
		// Token: 0x04002454 RID: 9300
		[EnumMember]
		SetServicePrincipal,
		// Token: 0x04002455 RID: 9301
		[EnumMember]
		GetServicePrincipal,
		// Token: 0x04002456 RID: 9302
		[EnumMember]
		ListServicePrincipals,
		// Token: 0x04002457 RID: 9303
		[EnumMember]
		RemoveServicePrincipal,
		// Token: 0x04002458 RID: 9304
		[EnumMember]
		AddServicePrincipalCredentials,
		// Token: 0x04002459 RID: 9305
		[EnumMember]
		RemoveServicePrincipalCredentials,
		// Token: 0x0400245A RID: 9306
		[EnumMember]
		ListServicePrincipalCredentials,
		// Token: 0x0400245B RID: 9307
		[EnumMember]
		GetPasswordPolicy,
		// Token: 0x0400245C RID: 9308
		[EnumMember]
		SetPasswordPolicy,
		// Token: 0x0400245D RID: 9309
		[EnumMember]
		CreateDelegationEntry,
		// Token: 0x0400245E RID: 9310
		[EnumMember]
		DeleteDelegationEntry,
		// Token: 0x0400245F RID: 9311
		[EnumMember]
		UpdateDelegationEntry,
		// Token: 0x04002460 RID: 9312
		[EnumMember]
		AddOrUpdateSharedKey,
		// Token: 0x04002461 RID: 9313
		[EnumMember]
		RemoveKeyGroup,
		// Token: 0x04002462 RID: 9314
		[EnumMember]
		GetKeyGroup,
		// Token: 0x04002463 RID: 9315
		[EnumMember]
		RemoveKeys,
		// Token: 0x04002464 RID: 9316
		[EnumMember]
		SetUserStrongAuthenticationRequirements,
		// Token: 0x04002465 RID: 9317
		[EnumMember]
		ListDelegationEntries,
		// Token: 0x04002466 RID: 9318
		[EnumMember]
		AddDelegationEntry,
		// Token: 0x04002467 RID: 9319
		[EnumMember]
		SetDelegationEntry,
		// Token: 0x04002468 RID: 9320
		[EnumMember]
		RemoveDelegationEntry,
		// Token: 0x04002469 RID: 9321
		[EnumMember]
		SetCompanyStrongAuthenticationDetails,
		// Token: 0x0400246A RID: 9322
		[EnumMember]
		ReadApplication,
		// Token: 0x0400246B RID: 9323
		[EnumMember]
		SetUserAlternativeSecurityId,
		// Token: 0x0400246C RID: 9324
		[EnumMember]
		ChangeUserPassword,
		// Token: 0x0400246D RID: 9325
		[EnumMember]
		UpdateUserCredentials,
		// Token: 0x0400246E RID: 9326
		[EnumMember]
		GetEmailVerifiedDomainVerificationDns,
		// Token: 0x0400246F RID: 9327
		[EnumMember]
		VerifyEmailVerifiedDomain,
		// Token: 0x04002470 RID: 9328
		[EnumMember]
		UpdateDomainProperties,
		// Token: 0x04002471 RID: 9329
		[EnumMember]
		ListAdministrativeUnits,
		// Token: 0x04002472 RID: 9330
		[EnumMember]
		AddAdministrativeUnit,
		// Token: 0x04002473 RID: 9331
		[EnumMember]
		GetAdministrativeUnit,
		// Token: 0x04002474 RID: 9332
		[EnumMember]
		SetAdministrativeUnit,
		// Token: 0x04002475 RID: 9333
		[EnumMember]
		RemoveAdministrativeUnit,
		// Token: 0x04002476 RID: 9334
		[EnumMember]
		ListAdministrativeUnitMembers,
		// Token: 0x04002477 RID: 9335
		[EnumMember]
		AddAdministrativeUnitMembers,
		// Token: 0x04002478 RID: 9336
		[EnumMember]
		RemoveAdministrativeUnitMembers,
		// Token: 0x04002479 RID: 9337
		[EnumMember]
		AddRoleScopedMembers,
		// Token: 0x0400247A RID: 9338
		[EnumMember]
		RemoveRoleScopedMembers,
		// Token: 0x0400247B RID: 9339
		[EnumMember]
		ListRoleScopedMembers,
		// Token: 0x0400247C RID: 9340
		[EnumMember]
		SetPartnerContract,
		// Token: 0x0400247D RID: 9341
		[EnumMember]
		SetCompanySecurityComplianceContactInformation,
		// Token: 0x0400247E RID: 9342
		[EnumMember]
		SetAccidentalDeletionThreshold,
		// Token: 0x0400247F RID: 9343
		[EnumMember]
		GetAccidentalDeletionInformation,
		// Token: 0x04002480 RID: 9344
		[EnumMember]
		ManageExchange,
		// Token: 0x04002481 RID: 9345
		[EnumMember]
		ManageSharePoint,
		// Token: 0x04002482 RID: 9346
		[EnumMember]
		ManageLync,
		// Token: 0x04002483 RID: 9347
		[EnumMember]
		ComplianceAdministration
	}
}
