using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018BD RID: 6333
	internal class XmlSchemaDefinition
	{
		// Token: 0x0400A0F2 RID: 41202
		public const string SPViewStyle = "ViewStyle";

		// Token: 0x0400A0F3 RID: 41203
		public const string Field = "Field";

		// Token: 0x0400A0F4 RID: 41204
		public const string Namespace = "urn:deployment-manifest-schema";

		// Token: 0x0400A0F5 RID: 41205
		public const string ExportSettingsNamespace = "urn:deployment-exportsettings-schema";

		// Token: 0x0400A0F6 RID: 41206
		public const string LookupListNamespace = "urn:deployment-lookuplistmap-schema";

		// Token: 0x0400A0F7 RID: 41207
		public const string RequirementsNamespace = "urn:deployment-requirements-schema";

		// Token: 0x0400A0F8 RID: 41208
		public const string RootObjectNamespace = "urn:deployment-rootobjectmap-schema";

		// Token: 0x0400A0F9 RID: 41209
		public const string SystemDataNamespace = "urn:deployment-systemdata-schema";

		// Token: 0x0400A0FA RID: 41210
		public const string UserGroupNamespace = "urn:deployment-usergroupmap-schema";

		// Token: 0x0400A0FB RID: 41211
		public const string ViewFormsNamespace = "urn:deployment-viewformlist-schema";

		// Token: 0x0400A0FC RID: 41212
		public const string Version = "15.0.0.0";

		// Token: 0x020018BE RID: 6334
		public class SPObjectCollectionType
		{
			// Token: 0x0400A0FD RID: 41213
			public const string ListItemFieldCollection = "ListItemFieldCollection";

			// Token: 0x0400A0FE RID: 41214
			public const string SPViewCollection = "SPViewCollection";

			// Token: 0x0400A0FF RID: 41215
			public const string SPFieldCollection = "SPFieldCollection";

			// Token: 0x0400A100 RID: 41216
			public const string SPFileVersionCollection = "SPFileVersionCollection";

			// Token: 0x0400A101 RID: 41217
			public const string SPListItemVersionCollection = "SPListItemVersionCollection";

			// Token: 0x0400A102 RID: 41218
			public const string SPFormCollection = "SPFormCollection";

			// Token: 0x0400A103 RID: 41219
			public const string SPAttachmentCollection = "SPAttachmentCollection";

			// Token: 0x0400A104 RID: 41220
			public const string DeploymentWebPartCollection = "SPWebPartCollection";

			// Token: 0x0400A105 RID: 41221
			public const string SPPersonalizationCollection = "SPPersonalizationCollection";

			// Token: 0x0400A106 RID: 41222
			public const string SPFieldLinkCollection = "SPFieldLinkCollection";

			// Token: 0x0400A107 RID: 41223
			public const string SPAlertCollection = "SPAlertCollection";

			// Token: 0x0400A108 RID: 41224
			public const string SPContentTypeCollection = "SPContentTypeCollection";

			// Token: 0x0400A109 RID: 41225
			public const string SPEventReceiverDefinitionCollection = "SPEventReceiverDefinitionCollection";

			// Token: 0x0400A10A RID: 41226
			public const string ListDeletedFields = "ListDeletedFields";

			// Token: 0x0400A10B RID: 41227
			public const string ListDeletedViews = "ListDeletedViews";

			// Token: 0x0400A10C RID: 41228
			public const string ListDeletedContentTypes = "ListDeletedContentTypes";

			// Token: 0x0400A10D RID: 41229
			public const string SPUserResourceCollection = "SPUserResourceCollection";

			// Token: 0x0400A10E RID: 41230
			public const string SPUserCustomActionCollection = "SPUserCustomActionCollection";

			// Token: 0x0400A10F RID: 41231
			public const string SPUserSolutionCollection = "SPUserSolutionCollection";

			// Token: 0x0400A110 RID: 41232
			public const string SPFieldIndexCollection = "SPFieldIndexCollection";

			// Token: 0x0400A111 RID: 41233
			public const string DeploymentUsers = "DeploymentUsers";

			// Token: 0x0400A112 RID: 41234
			public const string DeploymentUserX = "DeploymentUserX";

			// Token: 0x0400A113 RID: 41235
			public const string DeploymentGroups = "DeploymentGroups";

			// Token: 0x0400A114 RID: 41236
			public const string DeploymentGroupX = "DeploymentGroupX";

			// Token: 0x0400A115 RID: 41237
			public const string SPLinkCollection = "SPLinkCollection";

			// Token: 0x0400A116 RID: 41238
			public const string DeploymentScopes = "DeploymentScopes";

			// Token: 0x0400A117 RID: 41239
			public const string DeploymentRoles = "DeploymentRoles";

			// Token: 0x0400A118 RID: 41240
			public const string DeploymentRoleX = "DeploymentRoleX";

			// Token: 0x0400A119 RID: 41241
			public const string DeploymentRoleAssignments = "DeploymentRoleAssignments";

			// Token: 0x0400A11A RID: 41242
			public const string DeploymentRoleAssignmentX = "DeploymentRoleAssignmentX";

			// Token: 0x0400A11B RID: 41243
			public const string DeploymentWebMembers = "DeploymentWebMembers";

			// Token: 0x0400A11C RID: 41244
			public const string SPXmlDocumentCollection = "SPXmlDocumentCollection";

			// Token: 0x0400A11D RID: 41245
			public const string SPFileVersionEventCollection = "SPFileVersionEventCollection";

			// Token: 0x0400A11E RID: 41246
			public const string DeploymentSharedWithEvents = "DeploymentSharedWithEvents";

			// Token: 0x0400A11F RID: 41247
			public const string DeploymentSharedWithMembers = "DeploymentSharedWithMembers";

			// Token: 0x0400A120 RID: 41248
			public const string SPCommentCollection = "SPCommentCollection";

			// Token: 0x0400A121 RID: 41249
			public const string SPActivityCollection = "SPActivityCollection";
		}

		// Token: 0x020018BF RID: 6335
		public class SecurityModificationType
		{
			// Token: 0x0400A122 RID: 41250
			public const string Operation = "Operation";

			// Token: 0x0400A123 RID: 41251
			public const string OperationCode = "OperationCode";

			// Token: 0x0400A124 RID: 41252
			public const string Add = "Add";

			// Token: 0x0400A125 RID: 41253
			public const string Delete = "Delete";

			// Token: 0x0400A126 RID: 41254
			public const string Update = "Update";

			// Token: 0x0400A127 RID: 41255
			public const string RoleAdd = "RoleAdd";

			// Token: 0x0400A128 RID: 41256
			public const string RoleDelete = "RoleDelete";

			// Token: 0x0400A129 RID: 41257
			public const string RoleUpdate = "RoleUpdate";

			// Token: 0x0400A12A RID: 41258
			public const string RoleAssignmentAdd = "RoleAssignmentAdd";

			// Token: 0x0400A12B RID: 41259
			public const string RoleAssignmentDelete = "RoleAssignmentDelete";

			// Token: 0x0400A12C RID: 41260
			public const string MemberAdd = "MemberAdd";

			// Token: 0x0400A12D RID: 41261
			public const string MemberDelete = "MemberDelete";

			// Token: 0x0400A12E RID: 41262
			public const string ScopeAdd = "ScopeAdd";

			// Token: 0x0400A12F RID: 41263
			public const string ScopeDelete = "ScopeDelete";
		}

		// Token: 0x020018C0 RID: 6336
		public class DeploymentRoles
		{
			// Token: 0x0400A130 RID: 41264
			public const string ElementName = "Roles";

			// Token: 0x0400A131 RID: 41265
			public const string WebId = "WebId";

			// Token: 0x0400A132 RID: 41266
			public const string WebUrl = "WebUrl";
		}

		// Token: 0x020018C1 RID: 6337
		public class DeploymentRole
		{
			// Token: 0x0400A133 RID: 41267
			public const string ElementName = "Role";

			// Token: 0x0400A134 RID: 41268
			public const string XName = "RoleX";

			// Token: 0x0400A135 RID: 41269
			public const string RoleId = "RoleId";

			// Token: 0x0400A136 RID: 41270
			public const string Title = "Title";

			// Token: 0x0400A137 RID: 41271
			public const string Description = "Description";

			// Token: 0x0400A138 RID: 41272
			public const string PermMask = "PermMask";

			// Token: 0x0400A139 RID: 41273
			public const string Hidden = "Hidden";

			// Token: 0x0400A13A RID: 41274
			public const string RoleOrder = "RoleOrder";

			// Token: 0x0400A13B RID: 41275
			public const string Type = "Type";

			// Token: 0x0400A13C RID: 41276
			public const string WebId = "WebId";

			// Token: 0x0400A13D RID: 41277
			public const string WebUrl = "WebUrl";

			// Token: 0x0400A13E RID: 41278
			public const string UserId = "UserId";

			// Token: 0x0400A13F RID: 41279
			public const string UserLogin = "UserLogin";
		}

		// Token: 0x020018C2 RID: 6338
		public class DeploymentRoleAssignments
		{
			// Token: 0x0400A140 RID: 41280
			public const string ElementName = "RoleAssignments";

			// Token: 0x0400A141 RID: 41281
			public const string WebId = "WebId";

			// Token: 0x0400A142 RID: 41282
			public const string WebUrl = "WebUrl";
		}

		// Token: 0x020018C3 RID: 6339
		public class DeploymentRoleAssignment
		{
			// Token: 0x0400A143 RID: 41283
			public const string ElementName = "RoleAssignment";

			// Token: 0x0400A144 RID: 41284
			public const string XName = "RoleAssignmentX";

			// Token: 0x0400A145 RID: 41285
			public const string ScopeId = "ScopeId";

			// Token: 0x0400A146 RID: 41286
			public const string RoleDefWebId = "RoleDefWebId";

			// Token: 0x0400A147 RID: 41287
			public const string RoleDefWebUrl = "RoleDefWebUrl";

			// Token: 0x0400A148 RID: 41288
			public const string ObjectId = "ObjectId";

			// Token: 0x0400A149 RID: 41289
			public const string ObjectUrl = "ObjectUrl";

			// Token: 0x0400A14A RID: 41290
			public const string ObjectType = "ObjectType";

			// Token: 0x0400A14B RID: 41291
			public const string AnonymousPermMask = "AnonymousPermMask";

			// Token: 0x0400A14C RID: 41292
			public const string Assignment = "Assignment";

			// Token: 0x0400A14D RID: 41293
			public const string RoleId = "RoleId";

			// Token: 0x0400A14E RID: 41294
			public const string RoleName = "RoleName";

			// Token: 0x0400A14F RID: 41295
			public const string PrincipalId = "PrincipalId";

			// Token: 0x0400A150 RID: 41296
			public const string UserLogin = "UserLogin";

			// Token: 0x0400A151 RID: 41297
			public const string GroupTitle = "GroupTitle";
		}

		// Token: 0x020018C4 RID: 6340
		public class DeploymentWebMembers
		{
			// Token: 0x0400A152 RID: 41298
			public const string ElementName = "WebMembers";
		}

		// Token: 0x020018C5 RID: 6341
		public class DeploymentWebMember
		{
			// Token: 0x0400A153 RID: 41299
			public const string ElementName = "WebMember";

			// Token: 0x0400A154 RID: 41300
			public const string UserId = "UserId";
		}

		// Token: 0x020018C6 RID: 6342
		public class SPObject
		{
			// Token: 0x0400A155 RID: 41301
			public const string Id = "Id";
		}

		// Token: 0x020018C7 RID: 6343
		public class SPSite : XmlSchemaDefinition.SPObject
		{
			// Token: 0x0400A156 RID: 41302
			public const string ElementName = "Site";

			// Token: 0x0400A157 RID: 41303
			public const string UserCustomActions = "UserCustomActions";
		}

		// Token: 0x020018C8 RID: 6344
		public class SPWeb : XmlSchemaDefinition.SPObject
		{
			// Token: 0x0400A158 RID: 41304
			public const string ElementName = "Web";

			// Token: 0x0400A159 RID: 41305
			public const string Name = "Name";

			// Token: 0x0400A15A RID: 41306
			public const string AdjustHijriDays = "AdjustHijriDays";

			// Token: 0x0400A15B RID: 41307
			public const string Alerts = "Alerts";

			// Token: 0x0400A15C RID: 41308
			public const string AlternateCalendarType = "AlternateCalendarType";

			// Token: 0x0400A15D RID: 41309
			public const string AlternateCssUrl = "AlternateCssUrl";

			// Token: 0x0400A15E RID: 41310
			public const string AlternateHeader = "AlternateHeader";

			// Token: 0x0400A15F RID: 41311
			public const string AnonymousState = "AnonymousState";

			// Token: 0x0400A160 RID: 41312
			public const string Author = "Author";

			// Token: 0x0400A161 RID: 41313
			public const string CalendarType = "CalendarType";

			// Token: 0x0400A162 RID: 41314
			public const string Collation = "Collation";

			// Token: 0x0400A163 RID: 41315
			public const string Configuration = "Configuration";

			// Token: 0x0400A164 RID: 41316
			public const string Created = "Created";

			// Token: 0x0400A165 RID: 41317
			public const string SystemCatalogsIncluded = "SystemCatalogsIncluded";

			// Token: 0x0400A166 RID: 41318
			public const string CustomJSUrl = "CustomJSUrl";

			// Token: 0x0400A167 RID: 41319
			public const string CurrencyLocaleID = "CurrencyLocaleId";

			// Token: 0x0400A168 RID: 41320
			public const string CustomizedCssFiles = "CustomizedCssFiles";

			// Token: 0x0400A169 RID: 41321
			public const string Description = "Description";

			// Token: 0x0400A16A RID: 41322
			public const string EventReceivers = "EventReceivers";

			// Token: 0x0400A16B RID: 41323
			public const string FirstWeekOfYear = "FirstWeekOfYear";

			// Token: 0x0400A16C RID: 41324
			public const string FirstDayOfWeek = "FirstDayOfWeek";

			// Token: 0x0400A16D RID: 41325
			public const string HasUniqueRoleAssignments = "HasUniqueRoleAssignments";

			// Token: 0x0400A16E RID: 41326
			public const string HasUniqueRoleDefinitions = "HasUniqueRoleDefinitions";

			// Token: 0x0400A16F RID: 41327
			public const string IncludeSupportingFolders = "IncludeSupportingFolders";

			// Token: 0x0400A170 RID: 41328
			public const string IsRootWeb = "IsRootWeb";

			// Token: 0x0400A171 RID: 41329
			public const string Locale = "Locale";

			// Token: 0x0400A172 RID: 41330
			public const string Language = "Language";

			// Token: 0x0400A173 RID: 41331
			public const string MasterUrl = "MasterUrl";

			// Token: 0x0400A174 RID: 41332
			public const string CustomMasterUrl = "CustomMasterUrl";

			// Token: 0x0400A175 RID: 41333
			public const string ParentID = "ParentId";

			// Token: 0x0400A176 RID: 41334
			public const string Properties = "Properties";

			// Token: 0x0400A177 RID: 41335
			public const string RegionalSettingsLocaleId = "RegionalSettingsLocaleId";

			// Token: 0x0400A178 RID: 41336
			public const string RequestAccessEmail = "RequestAccessEmail";

			// Token: 0x0400A179 RID: 41337
			public const string Resources = "Resources";

			// Token: 0x0400A17A RID: 41338
			public const string RootFolderId = "RootFolderId";

			// Token: 0x0400A17B RID: 41339
			public const string UserSolutions = "UserSolutions";

			// Token: 0x0400A17C RID: 41340
			public const string UserCustomActions = "UserCustomActions";

			// Token: 0x0400A17D RID: 41341
			public const string TimeZoneID = "TimeZoneId";

			// Token: 0x0400A17E RID: 41342
			public const string Time24 = "Time24";

			// Token: 0x0400A17F RID: 41343
			public const string Title = "Title";

			// Token: 0x0400A180 RID: 41344
			public const string ThemedCssFolderUrl = "ThemedCssFolderUrl";

			// Token: 0x0400A181 RID: 41345
			public const string SecurityProvider = "SecurityProvider";

			// Token: 0x0400A182 RID: 41346
			public const string ServerRelativeUrl = "ServerRelativeUrl";

			// Token: 0x0400A183 RID: 41347
			public const string SiteEventReceivers = "SiteEventReceivers";

			// Token: 0x0400A184 RID: 41348
			public const string SiteLogoUrl = "SiteLogoUrl";

			// Token: 0x0400A185 RID: 41349
			public const string SiteLogoDescription = "SiteLogoDescription";

			// Token: 0x0400A186 RID: 41350
			public const string ShowWeeks = "ShowWeeks";

			// Token: 0x0400A187 RID: 41351
			public const string WebTemplate = "WebTemplate";

			// Token: 0x0400A188 RID: 41352
			public const string WelcomePageUrl = "WelcomePageUrl";

			// Token: 0x0400A189 RID: 41353
			public const string WorkDays = "WorkDays";

			// Token: 0x0400A18A RID: 41354
			public const string WorkDayStartHour = "WorkDayStartHour";

			// Token: 0x0400A18B RID: 41355
			public const string WorkDayEndHour = "WorkDayEndHour";

			// Token: 0x0400A18C RID: 41356
			public const string WebMembers = "WebMembers";

			// Token: 0x0400A18D RID: 41357
			public const string Roles = "Roles";

			// Token: 0x0400A18E RID: 41358
			public const string RoleAssignments = "RoleAssignments";

			// Token: 0x0400A18F RID: 41359
			public const string Scopes = "Scopes";

			// Token: 0x0400A190 RID: 41360
			public const string AppInstanceId = "AppInstanceId";

			// Token: 0x0400A191 RID: 41361
			public const string AppWebDomainId = "AppWebDomainId";

			// Token: 0x0400A192 RID: 41362
			public const string AllowAutomaticASPXPageIndexing = "AllowAutomaticASPXPageIndexing";

			// Token: 0x0400A193 RID: 41363
			public const string NoCrawl = "NoCrawl";

			// Token: 0x0400A194 RID: 41364
			public const string PresenceEnabled = "PresenceEnabled";

			// Token: 0x0400A195 RID: 41365
			public const string SyndicationEnabled = "SyndicationEnabled";

			// Token: 0x0400A196 RID: 41366
			public const string QuickLaunchEnabled = "QuickLaunchEnabled";

			// Token: 0x0400A197 RID: 41367
			public const string HorizontalQuickLaunch = "HorizontalQuickLaunch";

			// Token: 0x0400A198 RID: 41368
			public const string HasPendingWebTemplateExtension = "HasPendingWebTemplateExtension";

			// Token: 0x0400A199 RID: 41369
			public const string TreeViewEnabled = "TreeViewEnabled";

			// Token: 0x0400A19A RID: 41370
			public const string HideSiteContentsLink = "HideSiteContentsLink";

			// Token: 0x0400A19B RID: 41371
			public const string ParserEnabled = "ParserEnabled";

			// Token: 0x0400A19C RID: 41372
			public const string Provisioned = "Provisioned";

			// Token: 0x0400A19D RID: 41373
			public const string CacheAllSchema = "CacheAllSchema";

			// Token: 0x0400A19E RID: 41374
			public const string ASPXPageIndexMode = "ASPXPageIndexMode";

			// Token: 0x0400A19F RID: 41375
			public const string UIVersionConfigurationEnabled = "UIVersionConfigurationEnabled";

			// Token: 0x0400A1A0 RID: 41376
			public const string ExcludeFromOfflineClient = "ExcludeFromOfflineClient";

			// Token: 0x0400A1A1 RID: 41377
			public const string EnableMinimalDownload = "EnableMinimalDownload";

			// Token: 0x0400A1A2 RID: 41378
			public const string DisableAppViews = "DisableAppViews";

			// Token: 0x0400A1A3 RID: 41379
			public const string DisableFlows = "DisableFlows";

			// Token: 0x0400A1A4 RID: 41380
			public const string CommentsOnSitePagesDisabled = "CommentsOnSitePagesDisabled";

			// Token: 0x0400A1A5 RID: 41381
			public const string Features = "Features";

			// Token: 0x0400A1A6 RID: 41382
			public const string UseSharedNavigation = "UseSharedNavigation";

			// Token: 0x0400A1A7 RID: 41383
			public const string UIVersion = "UIVersion";

			// Token: 0x0400A1A8 RID: 41384
			public const string ClientTag = "ClientTag";

			// Token: 0x0400A1A9 RID: 41385
			public const string OverwriteTranslationsOnChange = "OverwriteTranslationsOnChange";

			// Token: 0x0400A1AA RID: 41386
			public const string IsMultilingual = "IsMultilingual";

			// Token: 0x0400A1AB RID: 41387
			public const string AlternateUICultures = "AlternateUICultures";

			// Token: 0x0400A1AC RID: 41388
			public const string DesignPackageId = "DesignPackageId";
		}

		// Token: 0x020018C9 RID: 6345
		public class SPPictureLibrary
		{
			// Token: 0x0400A1AD RID: 41389
			public const string ElementName = "PictureLibrary";

			// Token: 0x0400A1AE RID: 41390
			public const string ThumbnailSize = "ThumbnailSize";

			// Token: 0x0400A1AF RID: 41391
			public const string WebImageWidth = "WebImageWidth";

			// Token: 0x0400A1B0 RID: 41392
			public const string WebImageHeight = "WebImageHeight";
		}

		// Token: 0x020018CA RID: 6346
		public class SPListItem : XmlSchemaDefinition.SPObject
		{
			// Token: 0x0400A1B1 RID: 41393
			public const string ElementName = "ListItem";

			// Token: 0x0400A1B2 RID: 41394
			public const string LinksElementName = "Links";

			// Token: 0x0400A1B3 RID: 41395
			public const string EventReceiversElementName = "EventReceivers";

			// Token: 0x0400A1B4 RID: 41396
			public const string Alerts = "Alerts";

			// Token: 0x0400A1B5 RID: 41397
			public const string Attachments = "Attachments";

			// Token: 0x0400A1B6 RID: 41398
			public const string Fields = "Fields";

			// Token: 0x0400A1B7 RID: 41399
			public const string SharedWithEvents = "SharedWithEvents";

			// Token: 0x0400A1B8 RID: 41400
			public const string DocId = "DocId";

			// Token: 0x0400A1B9 RID: 41401
			public const string Name = "Name";

			// Token: 0x0400A1BA RID: 41402
			public const string DirName = "DirName";

			// Token: 0x0400A1BB RID: 41403
			public const string ParentListId = "ParentListId";

			// Token: 0x0400A1BC RID: 41404
			public const string ParentFolderId = "ParentFolderId";

			// Token: 0x0400A1BD RID: 41405
			public const string ParentWebId = "ParentWebId";

			// Token: 0x0400A1BE RID: 41406
			public const string ProgId = "ProgId";

			// Token: 0x0400A1BF RID: 41407
			public const string SortBehavior = "SortBehavior";

			// Token: 0x0400A1C0 RID: 41408
			public const string FileUrl = "FileUrl";

			// Token: 0x0400A1C1 RID: 41409
			public const string ModerationStatus = "ModerationStatus";

			// Token: 0x0400A1C2 RID: 41410
			public const string ModerationComment = "ModerationComment";

			// Token: 0x0400A1C3 RID: 41411
			public const string DocType = "DocType";

			// Token: 0x0400A1C4 RID: 41412
			public const string IntId = "IntId";

			// Token: 0x0400A1C5 RID: 41413
			public const string ContentTypeId = "ContentTypeId";

			// Token: 0x0400A1C6 RID: 41414
			public const string ThreadIndex = "ThreadIndex";

			// Token: 0x0400A1C7 RID: 41415
			public const string ItemOrder = "Order";

			// Token: 0x0400A1C8 RID: 41416
			public const string UserSolutionActivated = "UserSolutionActivated";

			// Token: 0x0400A1C9 RID: 41417
			public const string UserLoginNanme = "UserLoginName";

			// Token: 0x0400A1CA RID: 41418
			public const string GroupName = "GroupName";

			// Token: 0x0400A1CB RID: 41419
			public const string ComplianceTag = "ComplianceTag";

			// Token: 0x0400A1CC RID: 41420
			public const string ComplianceFlags = "ComplianceFlags";

			// Token: 0x0400A1CD RID: 41421
			public const string ComplianceTagUserId = "ComplianceTagUserId";

			// Token: 0x0400A1CE RID: 41422
			public const string ComplianceTagWrittenTime = "ComplianceTagWrittenTime";

			// Token: 0x0400A1CF RID: 41423
			public const string ETag = "ETag";

			// Token: 0x0400A1D0 RID: 41424
			public const string Activities = "Activities";

			// Token: 0x0400A1D1 RID: 41425
			public const string Comments = "Comments";

			// Token: 0x0400A1D2 RID: 41426
			public const string CommentFlags = "CommentFlags";

			// Token: 0x020018CB RID: 6347
			public class SPFieldElement
			{
				// Token: 0x0400A1D3 RID: 41427
				public const string ElementName = "Field";

				// Token: 0x0400A1D4 RID: 41428
				public const string Name = "Name";

				// Token: 0x0400A1D5 RID: 41429
				public const string Value = "Value";

				// Token: 0x0400A1D6 RID: 41430
				public const string Value2 = "Value2";

				// Token: 0x0400A1D7 RID: 41431
				public const string FieldId = "FieldId";

				// Token: 0x0400A1D8 RID: 41432
				public const string TextField = "TextField";
			}
		}

		// Token: 0x020018CC RID: 6348
		public static class SPComment
		{
			// Token: 0x0400A1D9 RID: 41433
			public const string ElementName = "Comment";

			// Token: 0x0400A1DA RID: 41434
			public const string Id = "Id";

			// Token: 0x0400A1DB RID: 41435
			public const string Text = "Text";

			// Token: 0x0400A1DC RID: 41436
			public const string ParentId = "ParentId";

			// Token: 0x0400A1DD RID: 41437
			public const string UserId = "UserId";

			// Token: 0x0400A1DE RID: 41438
			public const string Created = "Created";

			// Token: 0x0400A1DF RID: 41439
			public const string UIVersion = "UIVersion";

			// Token: 0x0400A1E0 RID: 41440
			public const string ModifiedBy = "ModifiedBy";

			// Token: 0x0400A1E1 RID: 41441
			public const string ModifiedDate = "ModifiedDate";

			// Token: 0x0400A1E2 RID: 41442
			public const string Location = "Location";
		}

		// Token: 0x020018CD RID: 6349
		public static class SPActivity
		{
			// Token: 0x0400A1E3 RID: 41443
			public const string ElementName = "Activity";

			// Token: 0x0400A1E4 RID: 41444
			public const string Value = "Value";
		}

		// Token: 0x020018CE RID: 6350
		public class SPAlert
		{
			// Token: 0x0400A1E5 RID: 41445
			public const string ElementName = "Alert";

			// Token: 0x0400A1E6 RID: 41446
			public const string Id = "Id";

			// Token: 0x0400A1E7 RID: 41447
			public const string WebId = "WebId";

			// Token: 0x0400A1E8 RID: 41448
			public const string ListId = "ListId";

			// Token: 0x0400A1E9 RID: 41449
			public const string DocId = "DocId";

			// Token: 0x0400A1EA RID: 41450
			public const string ParentId = "ParentId";

			// Token: 0x0400A1EB RID: 41451
			public const string ListItemIntId = "ListItemIntId";

			// Token: 0x0400A1EC RID: 41452
			public const string UserId = "UserId";

			// Token: 0x0400A1ED RID: 41453
			public const string ListUrl = "ListUrl";

			// Token: 0x0400A1EE RID: 41454
			public const string ObjectUrl = "ObjectUrl";

			// Token: 0x0400A1EF RID: 41455
			public const string Title = "Title";

			// Token: 0x0400A1F0 RID: 41456
			public const string AlertType = "AlertType";

			// Token: 0x0400A1F1 RID: 41457
			public const string EventType = "EventType";

			// Token: 0x0400A1F2 RID: 41458
			public const string AlertTemplateName = "AlertTemplateName";

			// Token: 0x0400A1F3 RID: 41459
			public const string NotifyFrequency = "NotifyFrequency";

			// Token: 0x0400A1F4 RID: 41460
			public const string NotifyTime = "NotifyTime";

			// Token: 0x0400A1F5 RID: 41461
			public const string AlwaysNotify = "AlwaysNotify";

			// Token: 0x0400A1F6 RID: 41462
			public const string Filter = "Filter";

			// Token: 0x0400A1F7 RID: 41463
			public const string Properties = "Properties";

			// Token: 0x0400A1F8 RID: 41464
			public const string DeliveryChannel = "DeliveryChannel";

			// Token: 0x0400A1F9 RID: 41465
			public const string Status = "Status";
		}

		// Token: 0x020018CF RID: 6351
		public class DeploymentSharedWithMember
		{
			// Token: 0x0400A1FA RID: 41466
			public const string ElementName = "SharedWithMember";

			// Token: 0x0400A1FB RID: 41467
			public const string Type = "DeploymentSharedWithMember";

			// Token: 0x0400A1FC RID: 41468
			public const string SharedWithId = "SharedWithId";
		}

		// Token: 0x020018D0 RID: 6352
		public class DeploymentSharedWithMembers
		{
			// Token: 0x0400A1FD RID: 41469
			public const string ElementName = "SharedWithMembers";

			// Token: 0x0400A1FE RID: 41470
			public const string Type = "DeploymentSharedWithMembers";
		}

		// Token: 0x020018D1 RID: 6353
		public class DeploymentSharedWithEvent
		{
			// Token: 0x0400A1FF RID: 41471
			public const string ElementName = "SharedWithEvent";

			// Token: 0x0400A200 RID: 41472
			public const string Type = "DeploymentSharedWithEvent";

			// Token: 0x0400A201 RID: 41473
			public const string SharedById = "SharedById";

			// Token: 0x0400A202 RID: 41474
			public const string SharingInitiatorId = "SharingInitiatorId";

			// Token: 0x0400A203 RID: 41475
			public const string SharedTime = "SharedTime";

			// Token: 0x0400A204 RID: 41476
			public const string SharedWithMembers = "SharedWithMembers";
		}

		// Token: 0x020018D2 RID: 6354
		public class DeploymentSharedWithEvents
		{
			// Token: 0x0400A205 RID: 41477
			public const string ElementName = "SharedWithEvents";

			// Token: 0x0400A206 RID: 41478
			public const string Type = "DeploymentSharedWithEvents";
		}

		// Token: 0x020018D3 RID: 6355
		public class DeploymentSharedWithObject
		{
			// Token: 0x0400A207 RID: 41479
			public const string ElementName = "SharedWithObject";

			// Token: 0x0400A208 RID: 41480
			public const string Type = "DeploymentSharedWithObject";

			// Token: 0x0400A209 RID: 41481
			public const string Id = "Id";

			// Token: 0x0400A20A RID: 41482
			public const string WebId = "WebId";

			// Token: 0x0400A20B RID: 41483
			public const string ListId = "ListId";

			// Token: 0x0400A20C RID: 41484
			public const string ParentId = "ParentId";

			// Token: 0x0400A20D RID: 41485
			public const string ListItemIntId = "ListItemIntId";

			// Token: 0x0400A20E RID: 41486
			public const string DocId = "DocId";

			// Token: 0x0400A20F RID: 41487
			public const string ListUrl = "ListUrl";

			// Token: 0x0400A210 RID: 41488
			public const string ObjectUrl = "ObjectUrl";

			// Token: 0x0400A211 RID: 41489
			public const string SharedWithEvents = "SharedWithEvents";
		}

		// Token: 0x020018D4 RID: 6356
		public class SPView
		{
			// Token: 0x0400A212 RID: 41490
			public const string ElementName = "View";

			// Token: 0x0400A213 RID: 41491
			public const string ID = "Name";

			// Token: 0x0400A214 RID: 41492
			public const string DefaultView = "DefaultView";

			// Token: 0x0400A215 RID: 41493
			public const string Flags = "Flags";

			// Token: 0x0400A216 RID: 41494
			public const string Type = "Type";

			// Token: 0x0400A217 RID: 41495
			public const string Hidden = "Hidden";

			// Token: 0x0400A218 RID: 41496
			public const string Threaded = "Threaded";

			// Token: 0x0400A219 RID: 41497
			public const string EditorModified = "FPModified";

			// Token: 0x0400A21A RID: 41498
			public const string ReadOnly = "ReadOnly";

			// Token: 0x0400A21B RID: 41499
			public const string Scope = "Scope";

			// Token: 0x0400A21C RID: 41500
			public const string RecurrenceRowset = "RecurrenceRowset";

			// Token: 0x0400A21D RID: 41501
			public const string ModerationType = "ModerationType";

			// Token: 0x0400A21E RID: 41502
			public const string Personal = "Personal";

			// Token: 0x0400A21F RID: 41503
			public const string Ordered = "OrderedView";

			// Token: 0x0400A220 RID: 41504
			public const string Title = "DisplayName";

			// Token: 0x0400A221 RID: 41505
			public const string ContentTypeId = "ContentTypeID";

			// Token: 0x0400A222 RID: 41506
			public const string Url = "Url";

			// Token: 0x0400A223 RID: 41507
			public const string BaseViewId = "BaseViewID";

			// Token: 0x0400A224 RID: 41508
			public const string ZoneId = "WebPartZoneID";

			// Token: 0x0400A225 RID: 41509
			public const string PartOrder = "WebPartOrder";

			// Token: 0x0400A226 RID: 41510
			public const string WebPartIdProperty = "WebPartIdProperty";

			// Token: 0x0400A227 RID: 41511
			public const string IsIncluded = "IsIncluded";

			// Token: 0x0400A228 RID: 41512
			public const string FrameState = "FrameState";

			// Token: 0x0400A229 RID: 41513
			public const string ViewFileId = "FileId";

			// Token: 0x0400A22A RID: 41514
			public const string MobileView = "MobileView";

			// Token: 0x0400A22B RID: 41515
			public const string MobileDefaultView = "MobileDefaultView";

			// Token: 0x0400A22C RID: 41516
			public const string DefaultViewForContentType = "DefaultViewForContentType";

			// Token: 0x0400A22D RID: 41517
			public const string LockWeb = "HackLockWeb";

			// Token: 0x0400A22E RID: 41518
			public const string FailIfEmpty = "FailIfEmpty";

			// Token: 0x0400A22F RID: 41519
			public const string FreeForm = "FreeForm";

			// Token: 0x0400A230 RID: 41520
			public const string FileDialog = "FileDialog";

			// Token: 0x0400A231 RID: 41521
			public const string TabularView = "TabularView";

			// Token: 0x0400A232 RID: 41522
			public const string AggregationView = "AggregateView";

			// Token: 0x0400A233 RID: 41523
			public const string IncludeRootFolder = "IncludeRootFolder";

			// Token: 0x0400A234 RID: 41524
			public const string IncludeVersions = "IncludeVersions";

			// Token: 0x0400A235 RID: 41525
			public const string SchemaXml = "SchemaXml";
		}

		// Token: 0x020018D5 RID: 6357
		public class SPPersonalization
		{
			// Token: 0x0400A236 RID: 41526
			public const string ElementName = "Personalization";

			// Token: 0x0400A237 RID: 41527
			public const string WebPartId = "WebPartId";

			// Token: 0x0400A238 RID: 41528
			public const string UserId = "UserId";

			// Token: 0x0400A239 RID: 41529
			public const string PartOrder = "WebPartOrder";

			// Token: 0x0400A23A RID: 41530
			public const string ZoneId = "WebPartZoneId";

			// Token: 0x0400A23B RID: 41531
			public const string IsIncluded = "IsIncluded";

			// Token: 0x0400A23C RID: 41532
			public const string FrameState = "FrameState";

			// Token: 0x0400A23D RID: 41533
			public const string UserProperties = "UserProperties";
		}

		// Token: 0x020018D6 RID: 6358
		public class SPWebPart
		{
			// Token: 0x0400A23E RID: 41534
			public const string ElementName = "WebPart";

			// Token: 0x0400A23F RID: 41535
			public const string Id = "Name";

			// Token: 0x0400A240 RID: 41536
			public const string UserId = "UserId";

			// Token: 0x0400A241 RID: 41537
			public const string Flags = "Flags";

			// Token: 0x0400A242 RID: 41538
			public const string Type = "Type";

			// Token: 0x0400A243 RID: 41539
			public const string Hidden = "Hidden";

			// Token: 0x0400A244 RID: 41540
			public const string Threaded = "Threaded";

			// Token: 0x0400A245 RID: 41541
			public const string EditorModified = "FPModified";

			// Token: 0x0400A246 RID: 41542
			public const string ReadOnly = "ReadOnly";

			// Token: 0x0400A247 RID: 41543
			public const string Scope = "Scope";

			// Token: 0x0400A248 RID: 41544
			public const string RecurrenceRowset = "RecurrenceRowset";

			// Token: 0x0400A249 RID: 41545
			public const string ModerationType = "ModerationType";

			// Token: 0x0400A24A RID: 41546
			public const string Personal = "Personal";

			// Token: 0x0400A24B RID: 41547
			public const string Ordered = "OrderedView";

			// Token: 0x0400A24C RID: 41548
			public const string Title = "DisplayName";

			// Token: 0x0400A24D RID: 41549
			public const string BaseViewId = "BaseViewID";

			// Token: 0x0400A24E RID: 41550
			public const string ZoneId = "WebPartZoneID";

			// Token: 0x0400A24F RID: 41551
			public const string PartOrder = "WebPartOrder";

			// Token: 0x0400A250 RID: 41552
			public const string IsIncluded = "IsIncluded";

			// Token: 0x0400A251 RID: 41553
			public const string FrameState = "FrameState";

			// Token: 0x0400A252 RID: 41554
			public const string SchemaXml = "SchemaXml";

			// Token: 0x0400A253 RID: 41555
			public const string ListId = "ListId";

			// Token: 0x0400A254 RID: 41556
			public const string ListRootFolderUrl = "ListRootFolderUrl";

			// Token: 0x0400A255 RID: 41557
			public const string Version = "Version";

			// Token: 0x0400A256 RID: 41558
			public const string Source = "Source";

			// Token: 0x0400A257 RID: 41559
			public const string AllUsersProperties = "AllUsersProperties";

			// Token: 0x0400A258 RID: 41560
			public const string PerUserProperties = "PerUserProperties";

			// Token: 0x0400A259 RID: 41561
			public const string WebPartIdProperty = "WebPartIdProperty";

			// Token: 0x0400A25A RID: 41562
			public const string WebPartTypeId = "WebPartTypeId";

			// Token: 0x0400A25B RID: 41563
			public const string Assembly = "Assembly";

			// Token: 0x0400A25C RID: 41564
			public const string Class = "Class";

			// Token: 0x0400A25D RID: 41565
			public const string SolutionId = "SolutionId";

			// Token: 0x0400A25E RID: 41566
			public const string ContentTypeId = "ContentTypeId";

			// Token: 0x0400A25F RID: 41567
			public const string Level = "Level";
		}

		// Token: 0x020018D7 RID: 6359
		public class SPForm
		{
			// Token: 0x0400A260 RID: 41568
			public const string ElementName = "Form";

			// Token: 0x0400A261 RID: 41569
			public const string ID = "Name";

			// Token: 0x0400A262 RID: 41570
			public const string Type = "Type";

			// Token: 0x0400A263 RID: 41571
			public const string Url = "Url";

			// Token: 0x0400A264 RID: 41572
			public const string JSLink = "JSLink";

			// Token: 0x0400A265 RID: 41573
			public const string WebPartIdProperty = "WebPartIdProperty";

			// Token: 0x0400A266 RID: 41574
			public const string Flags = "Flags";

			// Token: 0x0400A267 RID: 41575
			public const string FormFileId = "FileId";
		}

		// Token: 0x020018D8 RID: 6360
		public sealed class SPEventReceiverDefinition
		{
			// Token: 0x0400A268 RID: 41576
			public const string ElementName = "EventReceiver";

			// Token: 0x0400A269 RID: 41577
			public const string ID = "Id";

			// Token: 0x0400A26A RID: 41578
			public const string Name = "Name";

			// Token: 0x0400A26B RID: 41579
			public const string WebId = "WebId";

			// Token: 0x0400A26C RID: 41580
			public const string HostId = "HostId";

			// Token: 0x0400A26D RID: 41581
			public const string HostType = "HostType";

			// Token: 0x0400A26E RID: 41582
			public const string ItemId = "ItemId";

			// Token: 0x0400A26F RID: 41583
			public const string Synchronization = "Synchronization";

			// Token: 0x0400A270 RID: 41584
			public const string Type = "Type";

			// Token: 0x0400A271 RID: 41585
			public const string SequenceNumber = "SequenceNumber";

			// Token: 0x0400A272 RID: 41586
			public const string Url = "Url";

			// Token: 0x0400A273 RID: 41587
			public const string Assembly = "Assembly";

			// Token: 0x0400A274 RID: 41588
			public const string Class = "Class";

			// Token: 0x0400A275 RID: 41589
			public const string SolutionId = "SolutionId";

			// Token: 0x0400A276 RID: 41590
			public const string Data = "Data";

			// Token: 0x0400A277 RID: 41591
			public const string Filter = "Filter";

			// Token: 0x0400A278 RID: 41592
			public const string Credential = "Credential";
		}

		// Token: 0x020018D9 RID: 6361
		public sealed class SPUserResourceDefinition
		{
			// Token: 0x0400A279 RID: 41593
			public const string ElementName = "Resource";

			// Token: 0x0400A27A RID: 41594
			public const string Name = "Name";

			// Token: 0x0400A27B RID: 41595
			public const string Type = "Type";

			// Token: 0x0400A27C RID: 41596
			public const string Category = "Category";

			// Token: 0x0400A27D RID: 41597
			public const string Dirty = "Dirty";

			// Token: 0x0400A27E RID: 41598
			public const string Language = "Language";

			// Token: 0x0400A27F RID: 41599
			public const string Value = "Value";
		}

		// Token: 0x020018DA RID: 6362
		public sealed class SPUserCustomActionDefinition
		{
			// Token: 0x0400A280 RID: 41600
			public const string ElementName = "UserCustomAction";

			// Token: 0x0400A281 RID: 41601
			public const string Id = "Id";

			// Token: 0x0400A282 RID: 41602
			public const string Version = "Version";

			// Token: 0x0400A283 RID: 41603
			public const string CustomAction = "CustomAction";
		}

		// Token: 0x020018DB RID: 6363
		public sealed class SPUserSolutionDefinition
		{
			// Token: 0x0400A284 RID: 41604
			public const string ElementName = "UserSolution";

			// Token: 0x0400A285 RID: 41605
			public const string SolutionName = "SolutionName";

			// Token: 0x0400A286 RID: 41606
			public const string ValueForFile = "WSPFile";

			// Token: 0x0400A287 RID: 41607
			public const string SolutionId = "SolutionId";

			// Token: 0x0400A288 RID: 41608
			public const string SolutionHash = "SolutionHash";

			// Token: 0x0400A289 RID: 41609
			public const string ValueForWebPartData = "WebPartDataFile";

			// Token: 0x0400A28A RID: 41610
			public const string HasAssemblies = "HasAssemblies";

			// Token: 0x0400A28B RID: 41611
			public const string SolutionLevel = "SolutionLevel";

			// Token: 0x0400A28C RID: 41612
			public const string FeatureDefinitionScope = "FeatureDefinitionScope";

			// Token: 0x0400A28D RID: 41613
			public const string Flags = "Flags";

			// Token: 0x0400A28E RID: 41614
			public const string SolutionFilesChildElementName = "SolutionFiles";
		}

		// Token: 0x020018DC RID: 6364
		public sealed class SPUserSolutionFileDefinition
		{
			// Token: 0x0400A28F RID: 41615
			public const string ElementName = "SolutionFile";

			// Token: 0x0400A290 RID: 41616
			public const string ContentDataMappingName = "ContentDataMappingName";

			// Token: 0x0400A291 RID: 41617
			public const string SolutionFilePath = "SolutionFilePath";

			// Token: 0x0400A292 RID: 41618
			public const string Flags = "Flags";

			// Token: 0x0400A293 RID: 41619
			public const string LastModifiedTime = "LastModifiedTime";

			// Token: 0x0400A294 RID: 41620
			public const string FeatureId = "FeatureId";
		}

		// Token: 0x020018DD RID: 6365
		public class SPFolder
		{
			// Token: 0x0400A295 RID: 41621
			public const string ElementName = "Folder";

			// Token: 0x0400A296 RID: 41622
			public const string Id = "Id";

			// Token: 0x0400A297 RID: 41623
			public const string Name = "Name";

			// Token: 0x0400A298 RID: 41624
			public const string Url = "Url";

			// Token: 0x0400A299 RID: 41625
			public const string ParentFolderId = "ParentFolderId";

			// Token: 0x0400A29A RID: 41626
			public const string ParentWebId = "ParentWebId";

			// Token: 0x0400A29B RID: 41627
			public const string ParentWebUrl = "ParentWebUrl";

			// Token: 0x0400A29C RID: 41628
			public const string ContainingDocumentLibrary = "ContainingDocumentLibrary";

			// Token: 0x0400A29D RID: 41629
			public const string SortBehavior = "SortBehavior";

			// Token: 0x0400A29E RID: 41630
			public const string WelcomePageUrl = "WelcomePageUrl";

			// Token: 0x0400A29F RID: 41631
			public const string WelcomePageParameters = "WelcomePageParameters";

			// Token: 0x0400A2A0 RID: 41632
			public const string Properties = "Properties";

			// Token: 0x0400A2A1 RID: 41633
			public const string DocLibRowId = "ListItemIntId";

			// Token: 0x0400A2A2 RID: 41634
			public const string Author = "Author";

			// Token: 0x0400A2A3 RID: 41635
			public const string ModifiedBy = "ModifiedBy";

			// Token: 0x0400A2A4 RID: 41636
			public const string TimeCreated = "TimeCreated";

			// Token: 0x0400A2A5 RID: 41637
			public const string TimeLastModified = "TimeLastModified";

			// Token: 0x0400A2A6 RID: 41638
			public const string Activities = "Activities";
		}

		// Token: 0x020018DE RID: 6366
		public sealed class SPFeature : XmlSchemaDefinition.SPObject
		{
			// Token: 0x0400A2A7 RID: 41639
			public const string ElementName = "Feature";

			// Token: 0x0400A2A8 RID: 41640
			public const string DefinitionId = "DefinitionId";

			// Token: 0x0400A2A9 RID: 41641
			public const string WebId = "WebId";

			// Token: 0x0400A2AA RID: 41642
			public const string Properties = "Properties";

			// Token: 0x0400A2AB RID: 41643
			public const string FeatureDefName = "FeatureDefinitionName";

			// Token: 0x0400A2AC RID: 41644
			public const string Version = "Version";

			// Token: 0x0400A2AD RID: 41645
			public const string IsUserSolutionFeature = "IsUserSolutionFeature";

			// Token: 0x0400A2AE RID: 41646
			public const string FeatureDefinitionScope = "FeatureDefinitionScope";
		}

		// Token: 0x020018DF RID: 6367
		public class SPFile : XmlSchemaDefinition.SPObject
		{
			// Token: 0x0400A2AF RID: 41647
			public const string ElementName = "File";

			// Token: 0x0400A2B0 RID: 41648
			public const string VersionsElementName = "Versions";

			// Token: 0x0400A2B1 RID: 41649
			public const string WebPartsName = "WebParts";

			// Token: 0x0400A2B2 RID: 41650
			public const string PersonalizationsName = "Personalizations";

			// Token: 0x0400A2B3 RID: 41651
			public const string LinksElementName = "Links";

			// Token: 0x0400A2B4 RID: 41652
			public const string EventReceivers = "EventReceivers";

			// Token: 0x0400A2B5 RID: 41653
			public const string Properties = "Properties";

			// Token: 0x0400A2B6 RID: 41654
			public const string Name = "Name";

			// Token: 0x0400A2B7 RID: 41655
			public const string Url = "Url";

			// Token: 0x0400A2B8 RID: 41656
			public const string ParentWebId = "ParentWebId";

			// Token: 0x0400A2B9 RID: 41657
			public const string ParentWebUrl = "ParentWebUrl";

			// Token: 0x0400A2BA RID: 41658
			public const string FailureMessage = "FailureMessage";

			// Token: 0x0400A2BB RID: 41659
			public const string InDocumentLibrary = "InDocumentLibrary";

			// Token: 0x0400A2BC RID: 41660
			public const string Author = "Author";

			// Token: 0x0400A2BD RID: 41661
			public const string ModifiedBy = "ModifiedBy";

			// Token: 0x0400A2BE RID: 41662
			public const string WebId = "WebId";

			// Token: 0x0400A2BF RID: 41663
			public const string ListId = "ListId";

			// Token: 0x0400A2C0 RID: 41664
			public const string ParentId = "ParentId";

			// Token: 0x0400A2C1 RID: 41665
			public const string Version = "Version";

			// Token: 0x0400A2C2 RID: 41666
			public const string IsGhosted = "IsGhosted";

			// Token: 0x0400A2C3 RID: 41667
			public const string TimeCreated = "TimeCreated";

			// Token: 0x0400A2C4 RID: 41668
			public const string TimeLastModified = "TimeLastModified";

			// Token: 0x0400A2C5 RID: 41669
			public const string SetupPath = "SetupPath";

			// Token: 0x0400A2C6 RID: 41670
			public const string SetupPathUser = "SetupPathUser";

			// Token: 0x0400A2C7 RID: 41671
			public const string SetupPathVersion = "SetupPathVersion";

			// Token: 0x0400A2C8 RID: 41672
			public const string CheckinComment = "CheckinComment";

			// Token: 0x0400A2C9 RID: 41673
			public const string ValueForFile = "FileValue";

			// Token: 0x0400A2CA RID: 41674
			public const string DocLibRowId = "ListItemIntId";

			// Token: 0x0400A2CB RID: 41675
			public const string WebRelativeFileUrl = "WebRelativeFileUrl";

			// Token: 0x0400A2CC RID: 41676
			public const string VersionEvents = "VersionEvents";

			// Token: 0x0400A2CD RID: 41677
			public const string MD5Hash = "MD5Hash";

			// Token: 0x0400A2CE RID: 41678
			public const string InitializationVector = "InitializationVector";

			// Token: 0x0400A2CF RID: 41679
			public const string NoExecute = "NoExecute";

			// Token: 0x0400A2D0 RID: 41680
			public const string ComplianceTag = "ComplianceTag";

			// Token: 0x0400A2D1 RID: 41681
			public const string ComplianceFlags = "ComplianceFlags";

			// Token: 0x0400A2D2 RID: 41682
			public const string ComplianceTagUserId = "ComplianceTagUserId";

			// Token: 0x0400A2D3 RID: 41683
			public const string ComplianceTagWrittenTime = "ComplianceTagWrittenTime";
		}

		// Token: 0x020018E0 RID: 6368
		public static class SPFileVersionEvent
		{
			// Token: 0x0400A2D4 RID: 41684
			public const string ElementName = "VersionEvent";

			// Token: 0x0400A2D5 RID: 41685
			public const string Id = "Id";

			// Token: 0x0400A2D6 RID: 41686
			public const string UIVersion = "UIVersion";

			// Token: 0x0400A2D7 RID: 41687
			public const string Type = "Type";

			// Token: 0x0400A2D8 RID: 41688
			public const string Time = "Time";

			// Token: 0x0400A2D9 RID: 41689
			public const string UserId = "UserId";
		}

		// Token: 0x020018E1 RID: 6369
		public sealed class SPContentType
		{
			// Token: 0x0400A2DA RID: 41690
			public const string ElementName = "ContentType";

			// Token: 0x0400A2DB RID: 41691
			public const string Id = "ID";

			// Token: 0x0400A2DC RID: 41692
			public const string Scope = "Scope";

			// Token: 0x0400A2DD RID: 41693
			public const string ParentWebId = "ParentWebId";

			// Token: 0x0400A2DE RID: 41694
			public const string ListId = "ListId";

			// Token: 0x0400A2DF RID: 41695
			public const string Name = "Name";

			// Token: 0x0400A2E0 RID: 41696
			public const string Group = "Group";

			// Token: 0x0400A2E1 RID: 41697
			public const string Description = "Description";

			// Token: 0x0400A2E2 RID: 41698
			public const string Hidden = "Hidden";

			// Token: 0x0400A2E3 RID: 41699
			public const string NewDocumentControl = "NewDocumentControl";

			// Token: 0x0400A2E4 RID: 41700
			public const string RequireClientRenderingOnNew = "RequireClientRenderingOnNew";

			// Token: 0x0400A2E5 RID: 41701
			public const string Sealed = "Sealed";

			// Token: 0x0400A2E6 RID: 41702
			public const string ReadOnly = "ReadOnly";

			// Token: 0x0400A2E7 RID: 41703
			public const string PushDownChanges = "PushDownChanges";

			// Token: 0x0400A2E8 RID: 41704
			public const string Version = "Version";

			// Token: 0x0400A2E9 RID: 41705
			public const string NextChildByte = "NextChildByte";

			// Token: 0x0400A2EA RID: 41706
			public const string DocumentTemplate = "DocumentTemplate";

			// Token: 0x0400A2EB RID: 41707
			public const string Fields = "Fields";

			// Token: 0x0400A2EC RID: 41708
			public const string FieldRefs = "FieldRefs";

			// Token: 0x0400A2ED RID: 41709
			public const string Folder = "Folder";

			// Token: 0x0400A2EE RID: 41710
			public const string Locs = "Locs";

			// Token: 0x0400A2EF RID: 41711
			public const string JSLink = "JSLink";

			// Token: 0x0400A2F0 RID: 41712
			public const string XmlDocuments = "XmlDocuments";

			// Token: 0x0400A2F1 RID: 41713
			public const string ResourceFolderId = "ResourceFolderId";

			// Token: 0x0400A2F2 RID: 41714
			public const string EventReceivers = "EventReceivers";

			// Token: 0x0400A2F3 RID: 41715
			public const string FeatureId = "FeatureId";
		}

		// Token: 0x020018E2 RID: 6370
		public class DeploymentFieldTemplate
		{
			// Token: 0x0400A2F4 RID: 41716
			public const string ElementName = "FieldTemplate";

			// Token: 0x0400A2F5 RID: 41717
			public const string Id = "Id";

			// Token: 0x0400A2F6 RID: 41718
			public const string ParentWebId = "ParentWebId";

			// Token: 0x0400A2F7 RID: 41719
			public const string Scope = "Scope";

			// Token: 0x0400A2F8 RID: 41720
			public const string Name = "Name";

			// Token: 0x0400A2F9 RID: 41721
			public const string Group = "Group";

			// Token: 0x0400A2FA RID: 41722
			public const string Description = "Description";

			// Token: 0x0400A2FB RID: 41723
			public const string Field = "Field";

			// Token: 0x0400A2FC RID: 41724
			public const string PushChangesToList = "PushChangesToList";
		}

		// Token: 0x020018E3 RID: 6371
		public class SPFieldLinkElement
		{
			// Token: 0x0400A2FD RID: 41725
			public const string ElementName = "FieldLink";

			// Token: 0x0400A2FE RID: 41726
			public const string Required = "Required";

			// Token: 0x0400A2FF RID: 41727
			public const string Hidden = "Hidden";

			// Token: 0x0400A300 RID: 41728
			public const string Default = "Default";

			// Token: 0x0400A301 RID: 41729
			public const string Name = "Name";

			// Token: 0x0400A302 RID: 41730
			public const string Customization = "Customization";
		}

		// Token: 0x020018E4 RID: 6372
		public class SPAttachmentElement
		{
			// Token: 0x0400A303 RID: 41731
			public const string ElementName = "Attachment";

			// Token: 0x0400A304 RID: 41732
			public const string FileUrl = "FileUrl";
		}

		// Token: 0x020018E5 RID: 6373
		public class Dictionary
		{
			// Token: 0x0400A305 RID: 41733
			public const string ElementName = "Properties";

			// Token: 0x0400A306 RID: 41734
			public const string Type = "Dictionary";
		}

		// Token: 0x020018E6 RID: 6374
		public class DictionaryEntry
		{
			// Token: 0x0400A307 RID: 41735
			public const string ElementName = "Property";

			// Token: 0x0400A308 RID: 41736
			public const string Type = "DictionaryEntry";

			// Token: 0x0400A309 RID: 41737
			public const string Name = "Name";

			// Token: 0x0400A30A RID: 41738
			public const string Value = "Value";

			// Token: 0x0400A30B RID: 41739
			public const string ValueType = "Type";

			// Token: 0x0400A30C RID: 41740
			public const string Access = "Access";
		}

		// Token: 0x020018E7 RID: 6375
		public sealed class SPLink
		{
			// Token: 0x0400A30D RID: 41741
			public const string ElementName = "Link";

			// Token: 0x0400A30E RID: 41742
			public const string TargetId = "TargetId";

			// Token: 0x0400A30F RID: 41743
			public const string TargetUrl = "TargetUrl";

			// Token: 0x0400A310 RID: 41744
			public const string WebPartId = "WebPartId";

			// Token: 0x0400A311 RID: 41745
			public const string LinkNumber = "LinkNumber";

			// Token: 0x0400A312 RID: 41746
			public const string Type = "Type";

			// Token: 0x0400A313 RID: 41747
			public const string Security = "Security";

			// Token: 0x0400A314 RID: 41748
			public const string Dynamic = "Dynamic";

			// Token: 0x0400A315 RID: 41749
			public const string ServerRel = "ServerRel";

			// Token: 0x0400A316 RID: 41750
			public const string Level = "Level";

			// Token: 0x0400A317 RID: 41751
			public const string Search = "Search";

			// Token: 0x0400A318 RID: 41752
			public const string IsDirty = "IsDirty";
		}

		// Token: 0x020018E8 RID: 6376
		public class DeletedField
		{
			// Token: 0x0400A319 RID: 41753
			public const string ElementName = "DeletedField";

			// Token: 0x0400A31A RID: 41754
			public const string FieldId = "FieldId";
		}

		// Token: 0x020018E9 RID: 6377
		public class DeletedView
		{
			// Token: 0x0400A31B RID: 41755
			public const string ElementName = "DeletedView";

			// Token: 0x0400A31C RID: 41756
			public const string ViewId = "Id";
		}

		// Token: 0x020018EA RID: 6378
		public class DeletedContentType
		{
			// Token: 0x0400A31D RID: 41757
			public const string ElementName = "DeletedContentType";

			// Token: 0x0400A31E RID: 41758
			public const string ContentTypeId = "ContentTypeId";
		}

		// Token: 0x020018EB RID: 6379
		public class DeploymentWebStructure
		{
			// Token: 0x0400A31F RID: 41759
			public const string ElementName = "WebStructure";

			// Token: 0x0400A320 RID: 41760
			public const string WebId = "WebId";

			// Token: 0x0400A321 RID: 41761
			public const string WebUrl = "WebUrl";

			// Token: 0x0400A322 RID: 41762
			public const string Data = "Data";
		}

		// Token: 0x020018EC RID: 6380
		public class RootObjectMap
		{
			// Token: 0x0400A323 RID: 41763
			public const string ElementName = "RootObjects";

			// Token: 0x020018ED RID: 6381
			public class RootObjectMapEntry
			{
				// Token: 0x0400A324 RID: 41764
				public const string ElementName = "RootObject";

				// Token: 0x0400A325 RID: 41765
				public const string Id = "Id";

				// Token: 0x0400A326 RID: 41766
				public const string Type = "Type";

				// Token: 0x0400A327 RID: 41767
				public const string ParentId = "ParentId";

				// Token: 0x0400A328 RID: 41768
				public const string Url = "Url";

				// Token: 0x0400A329 RID: 41769
				public const string WebUrl = "WebUrl";

				// Token: 0x0400A32A RID: 41770
				public const string IsDependency = "IsDependency";
			}
		}

		// Token: 0x020018EE RID: 6382
		public class UserGroupMap
		{
			// Token: 0x0400A32B RID: 41771
			public const string ElementName = "UserGroupMap";
		}

		// Token: 0x020018EF RID: 6383
		public class LookupListMap
		{
			// Token: 0x0400A32C RID: 41772
			public const string ElementName = "LookupLists";

			// Token: 0x020018F0 RID: 6384
			public class LookupList
			{
				// Token: 0x0400A32D RID: 41773
				public const string ElementName = "LookupList";

				// Token: 0x0400A32E RID: 41774
				public const string Id = "Id";

				// Token: 0x0400A32F RID: 41775
				public const string Url = "Url";

				// Token: 0x0400A330 RID: 41776
				public const string Included = "Included";

				// Token: 0x020018F1 RID: 6385
				public class LookupItems
				{
					// Token: 0x0400A331 RID: 41777
					public const string ElementName = "LookupItems";

					// Token: 0x020018F2 RID: 6386
					public class LookupItem
					{
						// Token: 0x0400A332 RID: 41778
						public const string ElementName = "LookupItem";

						// Token: 0x0400A333 RID: 41779
						public const string Id = "Id";

						// Token: 0x0400A334 RID: 41780
						public const string DocId = "DocId";

						// Token: 0x0400A335 RID: 41781
						public const string Url = "Url";

						// Token: 0x0400A336 RID: 41782
						public const string Included = "Included";
					}
				}
			}
		}

		// Token: 0x020018F3 RID: 6387
		public class SPGenericObjectCollection
		{
			// Token: 0x0400A337 RID: 41783
			public const string ElementName = "SPObjects";
		}

		// Token: 0x020018F4 RID: 6388
		public class SPObjectType
		{
			// Token: 0x0400A338 RID: 41784
			public const string SPSite = "SPSite";

			// Token: 0x0400A339 RID: 41785
			public const string SPWeb = "SPWeb";

			// Token: 0x0400A33A RID: 41786
			public const string SPList = "SPList";

			// Token: 0x0400A33B RID: 41787
			public const string SPDocumentLibrary = "SPDocumentLibrary";

			// Token: 0x0400A33C RID: 41788
			public const string SPPictureLibrary = "SPPictureLibrary";

			// Token: 0x0400A33D RID: 41789
			public const string SPListItem = "SPListItem";

			// Token: 0x0400A33E RID: 41790
			public const string SPFolder = "SPFolder";

			// Token: 0x0400A33F RID: 41791
			public const string SPFile = "SPFile";

			// Token: 0x0400A340 RID: 41792
			public const string SPContentType = "SPContentType";

			// Token: 0x0400A341 RID: 41793
			public const string DeploymentFieldTemplate = "DeploymentFieldTemplate";

			// Token: 0x0400A342 RID: 41794
			public const string SPModule = "SPModule";

			// Token: 0x0400A343 RID: 41795
			public const string SPWebTemplate = "SPWebTemplate";

			// Token: 0x0400A344 RID: 41796
			public const string SPDocumentTemplate = "SPDocumentTemplate";

			// Token: 0x0400A345 RID: 41797
			public const string SPListTemplate = "SPListTemplate";

			// Token: 0x0400A346 RID: 41798
			public const string DeploymentWebStructure = "DeploymentWebStructure";

			// Token: 0x0400A347 RID: 41799
			public const string SPFeature = "SPFeature";

			// Token: 0x0400A348 RID: 41800
			public const string SPAlert = "SPAlert";

			// Token: 0x0400A349 RID: 41801
			public const string DeploymentSharedWithObject = "DeploymentSharedWithObject";

			// Token: 0x0400A34A RID: 41802
			public const string DeploymentSharedWithEvent = "DeploymentSharedWithEvent";

			// Token: 0x0400A34B RID: 41803
			public const string DeploymentSharedWithMember = "DeploymentSharedWithMember";

			// Token: 0x0400A34C RID: 41804
			public const string SPComment = "SPComment";

			// Token: 0x0400A34D RID: 41805
			public const string SPActivity = "SPActivity";
		}

		// Token: 0x020018F5 RID: 6389
		public class SystemData
		{
			// Token: 0x0400A34E RID: 41806
			public const string ElementName = "SystemData";

			// Token: 0x020018F6 RID: 6390
			public class SystemObjectMap
			{
				// Token: 0x0400A34F RID: 41807
				public const string ElementName = "SystemObjects";

				// Token: 0x020018F7 RID: 6391
				public class SystemObject
				{
					// Token: 0x0400A350 RID: 41808
					public const string ElementName = "SystemObject";

					// Token: 0x0400A351 RID: 41809
					public const string Id = "Id";

					// Token: 0x0400A352 RID: 41810
					public const string Type = "Type";

					// Token: 0x0400A353 RID: 41811
					public const string Url = "Url";
				}
			}

			// Token: 0x020018F8 RID: 6392
			public class RootWebOnlyLists
			{
				// Token: 0x0400A354 RID: 41812
				public const string ElementName = "RootWebOnlyLists";

				// Token: 0x020018F9 RID: 6393
				public class List
				{
					// Token: 0x0400A355 RID: 41813
					public const string ElementName = "List";

					// Token: 0x0400A356 RID: 41814
					public const string Id = "Id";
				}
			}

			// Token: 0x020018FA RID: 6394
			public class SchemaVersion
			{
				// Token: 0x0400A357 RID: 41815
				public const string ElementName = "SchemaVersion";

				// Token: 0x0400A358 RID: 41816
				public const string Version = "Version";

				// Token: 0x0400A359 RID: 41817
				public const string Build = "Build";

				// Token: 0x0400A35A RID: 41818
				public const string DatabaseVersion = "DatabaseVersion";

				// Token: 0x0400A35B RID: 41819
				public const string SiteVersion = "SiteVersion";

				// Token: 0x0400A35C RID: 41820
				public const string ObjectsProcessed = "ObjectsProcessed";
			}

			// Token: 0x020018FB RID: 6395
			public class ManifestFiles
			{
				// Token: 0x0400A35D RID: 41821
				public const string ElementName = "ManifestFiles";

				// Token: 0x020018FC RID: 6396
				public class ManifestFile
				{
					// Token: 0x0400A35E RID: 41822
					public const string ElementName = "ManifestFile";

					// Token: 0x0400A35F RID: 41823
					public const string Name = "Name";
				}
			}
		}

		// Token: 0x020018FD RID: 6397
		public class ImportRequirementsMap
		{
			// Token: 0x0400A360 RID: 41824
			public const string ElementName = "Requirements";

			// Token: 0x020018FE RID: 6398
			public class RequirementMapEntry
			{
				// Token: 0x0400A361 RID: 41825
				public const string ElementName = "Requirement";

				// Token: 0x0400A362 RID: 41826
				public const string Type = "Type";

				// Token: 0x0400A363 RID: 41827
				public const string Id = "Id";

				// Token: 0x0400A364 RID: 41828
				public const string Name = "Name";

				// Token: 0x0400A365 RID: 41829
				public const string Data = "Data";
			}
		}

		// Token: 0x020018FF RID: 6399
		public class ViewFormsList
		{
			// Token: 0x0400A366 RID: 41830
			public const string ElementName = "ViewFormsList";

			// Token: 0x02001900 RID: 6400
			public class ViewFormsEntry
			{
				// Token: 0x0400A367 RID: 41831
				public const string ElementName = "ViewForm";

				// Token: 0x0400A368 RID: 41832
				public const string Id = "Id";

				// Token: 0x0400A369 RID: 41833
				public const string Type = "Type";
			}
		}

		// Token: 0x02001901 RID: 6401
		public class SPGenericObject
		{
			// Token: 0x0400A36A RID: 41834
			public const string Type = "SPGenericObject";

			// Token: 0x0400A36B RID: 41835
			public const string ElementName = "SPObject";

			// Token: 0x0400A36C RID: 41836
			public const string ID = "Id";

			// Token: 0x0400A36D RID: 41837
			public const string ObjectType = "ObjectType";

			// Token: 0x0400A36E RID: 41838
			public const string ParentID = "ParentId";

			// Token: 0x0400A36F RID: 41839
			public const string Name = "Name";

			// Token: 0x0400A370 RID: 41840
			public const string IsDeleted = "IsDeleted";

			// Token: 0x0400A371 RID: 41841
			public const string IsSiteRename = "IsSiteRename";

			// Token: 0x0400A372 RID: 41842
			public const string ParentWebId = "ParentWebId";

			// Token: 0x0400A373 RID: 41843
			public const string Url = "Url";

			// Token: 0x0400A374 RID: 41844
			public const string ContentTypeId = "ContentTypeId";

			// Token: 0x0400A375 RID: 41845
			public const string ParentWebUrl = "ParentWebUrl";
		}

		// Token: 0x02001902 RID: 6402
		public class DeploymentUsers
		{
			// Token: 0x0400A376 RID: 41846
			public const string ElementName = "Users";
		}

		// Token: 0x02001903 RID: 6403
		public class DeploymentUser
		{
			// Token: 0x0400A377 RID: 41847
			public const string ElementName = "User";

			// Token: 0x0400A378 RID: 41848
			public const string XName = "UserX";

			// Token: 0x0400A379 RID: 41849
			public const string ID = "Id";

			// Token: 0x0400A37A RID: 41850
			public const string Name = "Name";

			// Token: 0x0400A37B RID: 41851
			public const string Login = "Login";

			// Token: 0x0400A37C RID: 41852
			public const string Email = "Email";

			// Token: 0x0400A37D RID: 41853
			public const string IsSiteAdmin = "IsSiteAdmin";

			// Token: 0x0400A37E RID: 41854
			public const string IsDomainGroup = "IsDomainGroup";

			// Token: 0x0400A37F RID: 41855
			public const string IsDeleted = "IsDeleted";

			// Token: 0x0400A380 RID: 41856
			public const string SystemId = "SystemId";

			// Token: 0x0400A381 RID: 41857
			public const string MobilePhone = "MobilePhone";

			// Token: 0x0400A382 RID: 41858
			public const string Flags = "Flags";
		}

		// Token: 0x02001904 RID: 6404
		public class DeploymentGroups
		{
			// Token: 0x0400A383 RID: 41859
			public const string ElementName = "Groups";
		}

		// Token: 0x02001905 RID: 6405
		public class DeploymentGroup
		{
			// Token: 0x0400A384 RID: 41860
			public const string ElementName = "Group";

			// Token: 0x0400A385 RID: 41861
			public const string XName = "GroupX";

			// Token: 0x0400A386 RID: 41862
			public const string ID = "Id";

			// Token: 0x0400A387 RID: 41863
			public const string Name = "Name";

			// Token: 0x0400A388 RID: 41864
			public const string Description = "Description";

			// Token: 0x0400A389 RID: 41865
			public const string Owner = "Owner";

			// Token: 0x0400A38A RID: 41866
			public const string OwnerLogin = "OwnerLogin";

			// Token: 0x0400A38B RID: 41867
			public const string OwnerIsUser = "OwnerIsUser";

			// Token: 0x0400A38C RID: 41868
			public const string Member = "Member";

			// Token: 0x0400A38D RID: 41869
			public const string UserId = "UserId";

			// Token: 0x0400A38E RID: 41870
			public const string UserLogin = "UserLogin";

			// Token: 0x0400A38F RID: 41871
			public const string OnlyAllowMembersViewMembership = "OnlyAllowMembersViewMembership";

			// Token: 0x0400A390 RID: 41872
			public const string AllowMembersEditMembership = "AllowMembersEditMembership";

			// Token: 0x0400A391 RID: 41873
			public const string AllowRequestToJoinLeave = "AllowRequestToJoinLeave";

			// Token: 0x0400A392 RID: 41874
			public const string AutoAcceptRequestToJoinLeave = "AutoAcceptRequestToJoinLeave";

			// Token: 0x0400A393 RID: 41875
			public const string RequestToJoinLeaveEmailSetting = "RequestToJoinLeaveEmailSetting";
		}

		// Token: 0x02001906 RID: 6406
		public class SPList : XmlSchemaDefinition.SPObject
		{
			// Token: 0x0400A394 RID: 41876
			public const string ElementName = "List";

			// Token: 0x0400A395 RID: 41877
			public const string RootFolderUrl = "RootFolderUrl";

			// Token: 0x0400A396 RID: 41878
			public const string ParentWebID = "ParentWebId";

			// Token: 0x0400A397 RID: 41879
			public const string ParentWebUrl = "ParentWebUrl";

			// Token: 0x0400A398 RID: 41880
			public const string AllowDeletion = "AllowDeletion";

			// Token: 0x0400A399 RID: 41881
			public const string AllowMultiResponses = "AllowMultiResponses";

			// Token: 0x0400A39A RID: 41882
			public const string Author = "Author";

			// Token: 0x0400A39B RID: 41883
			public const string BaseTemplate = "BaseTemplate";

			// Token: 0x0400A39C RID: 41884
			public const string BaseType = "BaseType";

			// Token: 0x0400A39D RID: 41885
			public const string CalculatedFieldBehavior = "CalculatedFieldBehavior";

			// Token: 0x0400A39E RID: 41886
			public const string ContentTypesEnabled = "ContentTypesEnabled";

			// Token: 0x0400A39F RID: 41887
			public const string Created = "Created";

			// Token: 0x0400A3A0 RID: 41888
			public const string Modified = "Modified";

			// Token: 0x0400A3A1 RID: 41889
			public const string UserModified = "UserModified";

			// Token: 0x0400A3A2 RID: 41890
			public const string Description = "Description";

			// Token: 0x0400A3A3 RID: 41891
			public const string DescriptionResource = "DescriptionResource";

			// Token: 0x0400A3A4 RID: 41892
			public const string Direction = "Direction";

			// Token: 0x0400A3A5 RID: 41893
			public const string DocumentTemplateId = "DocumentTemplateId";

			// Token: 0x0400A3A6 RID: 41894
			public const string DraftVersionVisibility = "DraftVersionVisibility";

			// Token: 0x0400A3A7 RID: 41895
			public const string DefaultItemOpen = "DefaultItemOpen";

			// Token: 0x0400A3A8 RID: 41896
			public const string DefaultItemOpenUseListSetting = "DefaultItemOpenUseListSetting";

			// Token: 0x0400A3A9 RID: 41897
			public const string EmailAlias = "EmailAlias";

			// Token: 0x0400A3AA RID: 41898
			public const string EnableAssignToEmail = "EnableAssignToEmail";

			// Token: 0x0400A3AB RID: 41899
			public const string EnableAttachments = "EnableAttachments";

			// Token: 0x0400A3AC RID: 41900
			public const string EnableContentTypes = "EnableContentTypes";

			// Token: 0x0400A3AD RID: 41901
			public const string EnableMinorVersions = "EnableMinorVersions";

			// Token: 0x0400A3AE RID: 41902
			public const string EnableModeration = "EnableModeration";

			// Token: 0x0400A3AF RID: 41903
			public const string EnableVersioning = "EnableVersioning";

			// Token: 0x0400A3B0 RID: 41904
			public const string EnableDeployWithDependentList = "EnableDeployWithDependentList";

			// Token: 0x0400A3B1 RID: 41905
			public const string EnableFolderCreation = "EnableFolderCreation";

			// Token: 0x0400A3B2 RID: 41906
			public const string EnableSyndication = "EnableSyndication";

			// Token: 0x0400A3B3 RID: 41907
			public const string EnforceDataValidation = "EnforceDataValidation";

			// Token: 0x0400A3B4 RID: 41908
			public const string EventSinkAssembly = "EventSinkAssembly";

			// Token: 0x0400A3B5 RID: 41909
			public const string EventSinkClass = "EventSinkClass";

			// Token: 0x0400A3B6 RID: 41910
			public const string EventSinkData = "EventSinkData";

			// Token: 0x0400A3B7 RID: 41911
			public const string ExcludeFromTemplate = "ExcludeFromTemplate";

			// Token: 0x0400A3B8 RID: 41912
			public const string ExcludeFromOfflineClient = "ExcludeFromOfflineClient";

			// Token: 0x0400A3B9 RID: 41913
			public const string Flags = "Flags";

			// Token: 0x0400A3BA RID: 41914
			public const string Flags2 = "Flags2";

			// Token: 0x0400A3BB RID: 41915
			public const string Followable = "Followable";

			// Token: 0x0400A3BC RID: 41916
			public const string ForceCheckout = "ForceCheckout";

			// Token: 0x0400A3BD RID: 41917
			public const string ForceDefaultContentType = "ForceDefaultContentType";

			// Token: 0x0400A3BE RID: 41918
			public const string FetchPropertyBagForListView = "FetchPropertyBagForListView";

			// Token: 0x0400A3BF RID: 41919
			public const string HasUniqueRoleAssignments = "HasUniqueRoleAssignments";

			// Token: 0x0400A3C0 RID: 41920
			public const string Hidden = "Hidden";

			// Token: 0x0400A3C1 RID: 41921
			public const string ImageUrl = "ImageUrl";

			// Token: 0x0400A3C2 RID: 41922
			public const string IrmEnabled = "IrmEnabled";

			// Token: 0x0400A3C3 RID: 41923
			public const string IrmExpire = "IrmExpire";

			// Token: 0x0400A3C4 RID: 41924
			public const string IrmReject = "IrmReject";

			// Token: 0x0400A3C5 RID: 41925
			public const string MultipleDataList = "MultipleDataList";

			// Token: 0x0400A3C6 RID: 41926
			public const string MajorVersionLimit = "MajorVersionLimit";

			// Token: 0x0400A3C7 RID: 41927
			public const string MajorWithMinorVersionsLimit = "MajorWithMinorVersionsLimit";

			// Token: 0x0400A3C8 RID: 41928
			public const string NavigateForFormsPages = "NavigateForFormsPages";

			// Token: 0x0400A3C9 RID: 41929
			public const string NeedUpdateSiteClientTag = "NeedUpdateSiteClientTag";

			// Token: 0x0400A3CA RID: 41930
			public const string NoCrawl = "NoCrawl";

			// Token: 0x0400A3CB RID: 41931
			public const string OnQuickLaunch = "OnQuickLaunch";

			// Token: 0x0400A3CC RID: 41932
			public const string QuickLaunchHeading = "QuickLaunchHeading";

			// Token: 0x0400A3CD RID: 41933
			public const string Ordered = "Ordered";

			// Token: 0x0400A3CE RID: 41934
			public const string ParserDisabled = "ParserDisabled";

			// Token: 0x0400A3CF RID: 41935
			public const string CrawlNonDefaultViews = "CrawlNonDefaultViews";

			// Token: 0x0400A3D0 RID: 41936
			public const string ReadSecurity = "ReadSecurity";

			// Token: 0x0400A3D1 RID: 41937
			public const string RequestAccessEnabled = "RequestAccessEnabled";

			// Token: 0x0400A3D2 RID: 41938
			public const string RootFolderID = "RootFolderId";

			// Token: 0x0400A3D3 RID: 41939
			public const string FileSavePostProcessingEnabled = "FileSavePostProcessingEnabled";

			// Token: 0x0400A3D4 RID: 41940
			public const string Experience = "Experience";

			// Token: 0x0400A3D5 RID: 41941
			public const string SendToLocationName = "SendToLocationName";

			// Token: 0x0400A3D6 RID: 41942
			public const string SendToLocationUrl = "SendToLocationUrl";

			// Token: 0x0400A3D7 RID: 41943
			public const string ShowUser = "ShowUser";

			// Token: 0x0400A3D8 RID: 41944
			public const string Title = "Title";

			// Token: 0x0400A3D9 RID: 41945
			public const string TitleResource = "TitleResource";

			// Token: 0x0400A3DA RID: 41946
			public const string TemplateFeatureId = "TemplateFeatureId";

			// Token: 0x0400A3DB RID: 41947
			public const string DataSource = "DataSource";

			// Token: 0x0400A3DC RID: 41948
			public const string ValidationFormula = "ValidationFormula";

			// Token: 0x0400A3DD RID: 41949
			public const string ValidationMessage = "ValidationMessage";

			// Token: 0x0400A3DE RID: 41950
			public const string Version = "Version";

			// Token: 0x0400A3DF RID: 41951
			public const string WriteSecurity = "WriteSecurity";

			// Token: 0x0400A3E0 RID: 41952
			public const string Alerts = "Alerts";

			// Token: 0x0400A3E1 RID: 41953
			public const string ContentTypes = "ContentTypes";

			// Token: 0x0400A3E2 RID: 41954
			public const string Views = "Views";

			// Token: 0x0400A3E3 RID: 41955
			public const string Fields = "Fields";

			// Token: 0x0400A3E4 RID: 41956
			public const string Forms = "Forms";

			// Token: 0x0400A3E5 RID: 41957
			public const string EventReceivers = "EventReceivers";

			// Token: 0x0400A3E6 RID: 41958
			public const string DeletedFields = "DeletedFields";

			// Token: 0x0400A3E7 RID: 41959
			public const string DeletedViews = "DeletedViews";

			// Token: 0x0400A3E8 RID: 41960
			public const string DeletedContentTypes = "DeletedContentTypes";

			// Token: 0x0400A3E9 RID: 41961
			public const string Resources = "Resources";

			// Token: 0x0400A3EA RID: 41962
			public const string UserCustomActions = "UserCustomActions";

			// Token: 0x0400A3EB RID: 41963
			public const string FieldIndexes = "FieldIndexes";

			// Token: 0x0400A3EC RID: 41964
			public const string EnablePeopleSelector = "EnablePeopleSelector";

			// Token: 0x0400A3ED RID: 41965
			public const string EnableResourceSelector = "EnableResourceSelector";

			// Token: 0x0400A3EE RID: 41966
			public const string NoThrottleListOperations = "NoThrottleListOperations";

			// Token: 0x0400A3EF RID: 41967
			public const string PreserveEmptyValues = "PreserveEmptyValues";

			// Token: 0x0400A3F0 RID: 41968
			public const string StrictTypeCoercion = "StrictTypeCoercion";

			// Token: 0x0400A3F1 RID: 41969
			public const string DisableGridEditing = "DisableGridEditing";

			// Token: 0x0400A3F2 RID: 41970
			public const string BrowserFileHandling = "BrowserFileHandling";

			// Token: 0x0400A3F3 RID: 41971
			public const string ReadOnlyUI = "ReadOnlyUI";

			// Token: 0x0400A3F4 RID: 41972
			public const string RestrictUserUpdates = "RestrictUserUpdates";

			// Token: 0x0400A3F5 RID: 41973
			public const string IncludedInMyFilesScope = "IncludedInMyFilesScope";

			// Token: 0x0400A3F6 RID: 41974
			public const string EnableManagedIndexes = "EnableManagedIndexes";

			// Token: 0x0400A3F7 RID: 41975
			public const string ListDefaultComplianceTag = "ListDefaultComplianceTag";

			// Token: 0x0400A3F8 RID: 41976
			public const string ListDefaultComplianceFlags = "ListDefaultComplianceFlags";

			// Token: 0x0400A3F9 RID: 41977
			public const string ListDefaultComplianceTagUserId = "ListDefaultComplianceTagUserId";

			// Token: 0x0400A3FA RID: 41978
			public const string ListDefaultComplianceTagWrittenTime = "ListDefaultComplianceTagWrittenTime";

			// Token: 0x0400A3FB RID: 41979
			public const string ExemptFromBlockDownloadOfNonViewableFiles = "ExemptFromBlockDownloadOfNonViewableFiles";
		}

		// Token: 0x02001907 RID: 6407
		public class SPDocumentLibrary
		{
			// Token: 0x0400A3FC RID: 41980
			public const string ElementName = "DocumentLibrary";

			// Token: 0x0400A3FD RID: 41981
			public const string DocumentTemplateUrl = "DocumentTemplateUrl";

			// Token: 0x0400A3FE RID: 41982
			public const string IsCatalog = "IsCatalog";

			// Token: 0x0400A3FF RID: 41983
			public const string EmailInsertsFolder = "EmailInsertsFolder";
		}
	}
}
