using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200182D RID: 6189
	internal static class SqlDefinition
	{
		// Token: 0x04009DA6 RID: 40358
		public const string g_ExportObjects = "#ExportObjects";

		// Token: 0x04009DA7 RID: 40359
		public const string g_SecurityObjects = "#SecurityObjects";

		// Token: 0x04009DA8 RID: 40360
		public const string g_LookupItems = "#LookupItems";

		// Token: 0x04009DA9 RID: 40361
		public const string g_IncrementalSearchScope = "#IncrementalSearchScope";

		// Token: 0x04009DAA RID: 40362
		public const string g_Separator = ", ";

		// Token: 0x04009DAB RID: 40363
		public const string g_Output = " OUTPUT ";

		// Token: 0x04009DAC RID: 40364
		public const string DeleteExportObjectsTable = "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[#ExportObjects]') AND type in (N'U')) DROP TABLE [dbo].[#ExportObjects]";

		// Token: 0x04009DAD RID: 40365
		public const string DeleteIncrementalSearchTable = "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[#IncrementalSearchScope]') AND type in (N'U')) DROP TABLE [dbo].[#IncrementalSearchScope]";

		// Token: 0x04009DAE RID: 40366
		public const string DeleteSecurityObjectsTable = "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[#SecurityObjects]') AND type in (N'U')) DROP TABLE [dbo].[#SecurityObjects]";

		// Token: 0x04009DAF RID: 40367
		public const string SelectExportObjectsTable = "SELECT * FROM #ExportObjects";

		// Token: 0x04009DB0 RID: 40368
		public const int ExportObjectBatchSize = 100;

		// Token: 0x04009DB1 RID: 40369
		public static readonly string CreateExportObjectsTable = string.Concat(new object[]
		{
			"CREATE TABLE #ExportObjects( Id uniqueidentifier not null primary key nonclustered,Type tinyint not null ,Level int not null ,ParentId uniqueidentifier null ,ParentWebId uniqueidentifier null ,ParentWebUrl nvarchar(", 256, ") COLLATE Latin1_General_CI_AS_KS_WS null ,IncludeDescendants tinyint not null default 0 ,DirName nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,LeafName nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,FullUrl nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,IsDependency tinyint not null default 0 ,IsDeleted tinyint not null default 0 ,IsSiteRename tinyint not null default 0 ,IsProvisioned tinyint not null default 1 ,ContentTypeId varbinary(", 512,
			") null ,ContentTypeListId uniqueidentifier null ,ParseContentType tinyint not null default 0,IsLink tinyint not null default 0,EventTime datetime null,ChangeLogId bigint null,Ordinal int null ,IsSelected tinyint not null default 0 ,IsIncremental tinyint not null default 0 ) CREATE NONCLUSTERED INDEX exportobjects_url ON #ExportObjects(FullUrl, Type) CREATE NONCLUSTERED INDEX exportobjects_IdIsDeleted ON #ExportObjects(Id, IsDeleted) CREATE NONCLUSTERED INDEX exportobjects_TypeIsDeleted ON #ExportObjects(Type, IsDeleted) INCLUDE (Id, DirName, LeafName) CREATE NONCLUSTERED INDEX exportobjects_TypeParentWeb ON #ExportObjects(Type, ParentWebId) INCLUDE (Id, ParentId, DirName, LeafName, FullUrl, IsDeleted, EventTime)CREATE NONCLUSTERED INDEX exportobjects_DirNameLeafName ON #ExportObjects(DirName, LeafName)"
		});

		// Token: 0x04009DB2 RID: 40370
		public static readonly string CreateIncrementalSearchTable = string.Concat(new object[] { "CREATE TABLE #IncrementalSearchScope( Id uniqueidentifier not null primary key nonclustered,Type tinyint not null ,Level int not null ,IncludeDescendants tinyint not null default 0 ,ParentId uniqueidentifier null ,ParentWebId uniqueidentifier null ,DirName nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,LeafName nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,FullUrl nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,ChangeTime datetime not null ,ChangeNumber int not null ,IsSelected tinyint not null default 0 ) " });

		// Token: 0x04009DB3 RID: 40371
		public static readonly string CreateSecurityObjectsTable = string.Concat(new object[] { "CREATE TABLE #SecurityObjects( Id uniqueidentifier not null primary key nonclustered,Type tinyint not null ,ParentWebId uniqueidentifier null ,DirName nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,LeafName nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ,FullUrl nvarchar(", 400, ") COLLATE Latin1_General_CI_AS_KS_WS null ) " });

		// Token: 0x0200182E RID: 6190
		public enum ErrorCodes
		{
			// Token: 0x04009DB5 RID: 40373
			V_DEPL_ERROR_INVALID_CHANGE_TOKEN = 30000,
			// Token: 0x04009DB6 RID: 40374
			V_DEPL_ERROR_FILE_EXISTS_IN_RECYCLE_BIN
		}

		// Token: 0x0200182F RID: 6191
		public static class AddExportObject
		{
			// Token: 0x04009DB7 RID: 40375
			public const string Command = "proc_DeplAddExportObject";

			// Token: 0x02001830 RID: 6192
			public static class Params
			{
				// Token: 0x04009DB8 RID: 40376
				public const string SiteId = "@SiteId";

				// Token: 0x04009DB9 RID: 40377
				public const string Id = "@Id";

				// Token: 0x04009DBA RID: 40378
				public const string Url = "@Url";

				// Token: 0x04009DBB RID: 40379
				public const string Type = "@Type";

				// Token: 0x04009DBC RID: 40380
				public const string IncludeDescendants = "@IncludeDescendants";

				// Token: 0x04009DBD RID: 40381
				public const string IsMajorFileOnly = "@IsMajorFileOnly";

				// Token: 0x04009DBE RID: 40382
				public const string IsLink = "@IsLink";

				// Token: 0x04009DBF RID: 40383
				public const string IsSelected = "@IsSelected";

				// Token: 0x04009DC0 RID: 40384
				public const string ReturnValue = "@ReturnValue";
			}
		}

		// Token: 0x02001831 RID: 6193
		public static class AddIncrementalSearchScope
		{
			// Token: 0x04009DC1 RID: 40385
			public const string Command = "proc_DeplAddIncrementalSearchScope";

			// Token: 0x02001832 RID: 6194
			public static class Params
			{
				// Token: 0x04009DC2 RID: 40386
				public const string SiteId = "@SiteId";

				// Token: 0x04009DC3 RID: 40387
				public const string Id = "@Id";

				// Token: 0x04009DC4 RID: 40388
				public const string Url = "@Url";

				// Token: 0x04009DC5 RID: 40389
				public const string Type = "@Type";

				// Token: 0x04009DC6 RID: 40390
				public const string IncludeDescendants = "@IncludeDescendants";

				// Token: 0x04009DC7 RID: 40391
				public const string IsMajorFileOnly = "@IsMajorFileOnly";

				// Token: 0x04009DC8 RID: 40392
				public const string ChangeTimeStart = "@ChangeTimeStart";

				// Token: 0x04009DC9 RID: 40393
				public const string ChangeNumberStart = "@ChangeNumberStart";

				// Token: 0x04009DCA RID: 40394
				public const string ReturnValue = "@ReturnValue";
			}
		}

		// Token: 0x02001833 RID: 6195
		public static class AddSiteToExport
		{
			// Token: 0x04009DCB RID: 40395
			public const string Command = "exec proc_DeplAddSite @SiteId";

			// Token: 0x02001834 RID: 6196
			public static class Params
			{
				// Token: 0x04009DCC RID: 40396
				public const string SiteId = "@SiteId";
			}
		}

		// Token: 0x02001835 RID: 6197
		public static class AddExportObjectDependencies
		{
			// Token: 0x04009DCD RID: 40397
			public const string Command = "exec proc_DeplAddExportObjectDependencies @SiteId, @IsMajorFileOnly, @LinksOnly";

			// Token: 0x02001836 RID: 6198
			public static class Params
			{
				// Token: 0x04009DCE RID: 40398
				public const string SiteId = "@SiteId";

				// Token: 0x04009DCF RID: 40399
				public const string IsMajorFileOnly = "@IsMajorFileOnly";

				// Token: 0x04009DD0 RID: 40400
				public const string LinksOnly = "@LinksOnly";
			}
		}

		// Token: 0x02001837 RID: 6199
		public static class AddExportObjectDependenciesForCopyJob
		{
			// Token: 0x04009DD1 RID: 40401
			public const string Command = "exec proc_DeplAddExportObjectDependenciesForCopyJob @SiteId, @IsMajorFileOnly, @LinksOnly, @GetContentTypes";

			// Token: 0x02001838 RID: 6200
			public static class Params
			{
				// Token: 0x04009DD2 RID: 40402
				public const string SiteId = "@SiteId";

				// Token: 0x04009DD3 RID: 40403
				public const string IsMajorFileOnly = "@IsMajorFileOnly";

				// Token: 0x04009DD4 RID: 40404
				public const string LinksOnly = "@LinksOnly";

				// Token: 0x04009DD5 RID: 40405
				public const string GetContentTypes = "@GetContentTypes";
			}
		}

		// Token: 0x02001839 RID: 6201
		public static class AddExportObjectLinks
		{
			// Token: 0x04009DD6 RID: 40406
			public const string Command = "exec proc_DeplAddExportObjectLinks @SiteId, @IsMajorFileOnly";

			// Token: 0x0200183A RID: 6202
			public static class Params
			{
				// Token: 0x04009DD7 RID: 40407
				public const string SiteId = "@SiteId";

				// Token: 0x04009DD8 RID: 40408
				public const string IsMajorFileOnly = "@IsMajorFileOnly";
			}

			// Token: 0x0200183B RID: 6203
			public static class Columns
			{
				// Token: 0x04009DD9 RID: 40409
				public const int RecordCount = 0;
			}
		}

		// Token: 0x0200183C RID: 6204
		public static class GetContentTypesToParse
		{
			// Token: 0x04009DDA RID: 40410
			public const string Command = "exec proc_DeplGetContentTypesToParse @SiteId, @LinksOnly";

			// Token: 0x0200183D RID: 6205
			public static class Params
			{
				// Token: 0x04009DDB RID: 40411
				public const string SiteId = "@SiteId";

				// Token: 0x04009DDC RID: 40412
				public const string LinksOnly = "@LinksOnly";
			}

			// Token: 0x0200183E RID: 6206
			public static class Columns
			{
				// Token: 0x04009DDD RID: 40413
				public const int ContentTypeId = 0;

				// Token: 0x04009DDE RID: 40414
				public const int ContentTypeListId = 1;

				// Token: 0x04009DDF RID: 40415
				public const int ParentWebId = 2;
			}
		}

		// Token: 0x0200183F RID: 6207
		public static class CalculateIncrementalSearchScope
		{
			// Token: 0x04009DE0 RID: 40416
			public const string Command = "proc_DeplCalculateIncrementalSearchScope";

			// Token: 0x02001840 RID: 6208
			public static class Params
			{
				// Token: 0x04009DE1 RID: 40417
				public const string SiteId = "@SiteId";
			}
		}

		// Token: 0x02001841 RID: 6209
		public static class GetIncrementalChanges
		{
			// Token: 0x04009DE2 RID: 40418
			public const string Command = "proc_DeplGetIncrementalChanges";

			// Token: 0x02001842 RID: 6210
			public static class Params
			{
				// Token: 0x04009DE3 RID: 40419
				public const string SiteId = "@SiteId";

				// Token: 0x04009DE4 RID: 40420
				public const string SearchEntireSite = "@SearchEntireSite";

				// Token: 0x04009DE5 RID: 40421
				public const string ChangeTimeStart = "@ChangeTimeStart";

				// Token: 0x04009DE6 RID: 40422
				public const string ChangeNumberStart = "@ChangeNumberStart";

				// Token: 0x04009DE7 RID: 40423
				public const string ChangeTimeEnd = "@ChangeTimeEnd";

				// Token: 0x04009DE8 RID: 40424
				public const string ChangeNumberEnd = "@ChangeNumberEnd";

				// Token: 0x04009DE9 RID: 40425
				public const string IncludeUsers = "@IncludeUsers";

				// Token: 0x04009DEA RID: 40426
				public const string IncludeGroups = "@IncludeGroups";

				// Token: 0x04009DEB RID: 40427
				public const string IsMajorFileOnly = "@IsMajorFileOnly";

				// Token: 0x04009DEC RID: 40428
				public const string ReturnValue = "@ReturnValue";

				// Token: 0x04009DED RID: 40429
				public const string MinChangeTime = "@MinChangeTime";

				// Token: 0x04009DEE RID: 40430
				public const string MinChangeNumber = "@MinChangeNumber";

				// Token: 0x04009DEF RID: 40431
				public const string IncludeAlerts = "@IncludeAlerts";
			}
		}

		// Token: 0x02001843 RID: 6211
		public static class OrderExportObjects
		{
			// Token: 0x04009DF0 RID: 40432
			public const string Command = "proc_DeplOrderExportObjects";

			// Token: 0x02001844 RID: 6212
			public static class Params
			{
				// Token: 0x04009DF1 RID: 40433
				public const string TestRun = "@TestRun";

				// Token: 0x04009DF2 RID: 40434
				public const string ObjectCount = "@ObjectCount";
			}
		}

		// Token: 0x02001845 RID: 6213
		public static class OrderExportObjectsForCopyJob
		{
			// Token: 0x04009DF3 RID: 40435
			public const string Command = "proc_DeplOrderExportObjectsForCopyJob";

			// Token: 0x02001846 RID: 6214
			public static class Params
			{
				// Token: 0x04009DF4 RID: 40436
				public const string TestRun = "@TestRun";

				// Token: 0x04009DF5 RID: 40437
				public const string ObjectCount = "@ObjectCount";

				// Token: 0x04009DF6 RID: 40438
				public const string SiteId = "@SiteId";
			}
		}

		// Token: 0x02001847 RID: 6215
		public static class GetRootObjects
		{
			// Token: 0x04009DF7 RID: 40439
			public const string Command = "proc_DeplGetRootObjects";

			// Token: 0x02001848 RID: 6216
			public static class Params
			{
				// Token: 0x04009DF8 RID: 40440
				public const string SiteId = "@SiteId";
			}

			// Token: 0x02001849 RID: 6217
			public static class Columns
			{
				// Token: 0x04009DF9 RID: 40441
				public const int Id = 0;

				// Token: 0x04009DFA RID: 40442
				public const int Type = 1;

				// Token: 0x04009DFB RID: 40443
				public const int ParentId = 2;

				// Token: 0x04009DFC RID: 40444
				public const int WebUrl = 3;

				// Token: 0x04009DFD RID: 40445
				public const int Url = 4;

				// Token: 0x04009DFE RID: 40446
				public const int IsDependency = 5;

				// Token: 0x04009DFF RID: 40447
				public const int IsSelected = 6;
			}
		}

		// Token: 0x0200184A RID: 6218
		public static class GetSystemObjects
		{
			// Token: 0x04009E00 RID: 40448
			public const string Command = "proc_DeplGetSystemObjects";

			// Token: 0x0200184B RID: 6219
			public static class Params
			{
				// Token: 0x04009E01 RID: 40449
				public const string SiteId = "@SiteId";
			}

			// Token: 0x0200184C RID: 6220
			public static class Columns
			{
				// Token: 0x04009E02 RID: 40450
				public const int Id = 0;

				// Token: 0x04009E03 RID: 40451
				public const int Type = 1;

				// Token: 0x04009E04 RID: 40452
				public const int Url = 2;
			}
		}

		// Token: 0x0200184D RID: 6221
		public static class GetLookupListUrl
		{
			// Token: 0x04009E05 RID: 40453
			public const string Command = "proc_DeplGetLookupListUrl";

			// Token: 0x0200184E RID: 6222
			public static class Params
			{
				// Token: 0x04009E06 RID: 40454
				public const string SiteId = "@SiteId";

				// Token: 0x04009E07 RID: 40455
				public const string ListId = "@ListId";

				// Token: 0x04009E08 RID: 40456
				public const string Url = "@Url";
			}
		}

		// Token: 0x0200184F RID: 6223
		public static class GetNextExportObjectBatch
		{
			// Token: 0x04009E09 RID: 40457
			public const string Command = "exec proc_DeplGetNextObjectBatch @LastOrdinal ";

			// Token: 0x02001850 RID: 6224
			public static class Params
			{
				// Token: 0x04009E0A RID: 40458
				public const string LastOrdinal = "@LastOrdinal";
			}

			// Token: 0x02001851 RID: 6225
			public static class Columns
			{
				// Token: 0x04009E0B RID: 40459
				public const int Id = 0;

				// Token: 0x04009E0C RID: 40460
				public const int Type = 1;

				// Token: 0x04009E0D RID: 40461
				public const int ParentId = 2;

				// Token: 0x04009E0E RID: 40462
				public const int ParentWebId = 3;

				// Token: 0x04009E0F RID: 40463
				public const int Url = 4;

				// Token: 0x04009E10 RID: 40464
				public const int Ordinal = 5;

				// Token: 0x04009E11 RID: 40465
				public const int IsDeleted = 6;

				// Token: 0x04009E12 RID: 40466
				public const int ContentTypeId = 7;

				// Token: 0x04009E13 RID: 40467
				public const int ParentWebUrl = 8;

				// Token: 0x04009E14 RID: 40468
				public const int EventTime = 9;

				// Token: 0x04009E15 RID: 40469
				public const int ChangeLogId = 10;

				// Token: 0x04009E16 RID: 40470
				public const int IsSiteRename = 11;

				// Token: 0x04009E17 RID: 40471
				public const int IsProvisioned = 12;
			}
		}

		// Token: 0x02001852 RID: 6226
		public static class GetFolderDataForExport
		{
			// Token: 0x04009E18 RID: 40472
			public const string Command = "exec proc_DeplGetFolderData @SiteId, @LastOrdinal, @VersionSetting";

			// Token: 0x02001853 RID: 6227
			public static class Params
			{
				// Token: 0x04009E19 RID: 40473
				public const string SiteId = "@SiteId";

				// Token: 0x04009E1A RID: 40474
				public const string LastOrdinal = "@LastOrdinal";

				// Token: 0x04009E1B RID: 40475
				public const string VersionSetting = "@VersionSetting";
			}
		}

		// Token: 0x02001854 RID: 6228
		public static class GetAlertDataForExport
		{
			// Token: 0x02001855 RID: 6229
			public static class Columns
			{
				// Token: 0x04009E1C RID: 40476
				public const int Id = 0;

				// Token: 0x04009E1D RID: 40477
				public const int ExportObjectUrl = 1;

				// Token: 0x04009E1E RID: 40478
				public const int ExportObjectOrdinal = 2;

				// Token: 0x04009E1F RID: 40479
				public const int ParentId = 3;

				// Token: 0x04009E20 RID: 40480
				public const int WebId = 4;

				// Token: 0x04009E21 RID: 40481
				public const int ListId = 5;

				// Token: 0x04009E22 RID: 40482
				public const int ItemDocId = 6;

				// Token: 0x04009E23 RID: 40483
				public const int ListItemIntId = 7;

				// Token: 0x04009E24 RID: 40484
				public const int UserId = 8;

				// Token: 0x04009E25 RID: 40485
				public const int UserEmail = 9;

				// Token: 0x04009E26 RID: 40486
				public const int SiteUrl = 10;

				// Token: 0x04009E27 RID: 40487
				public const int WebUrl = 11;

				// Token: 0x04009E28 RID: 40488
				public const int ListUrl = 12;

				// Token: 0x04009E29 RID: 40489
				public const int AlertTitle = 13;

				// Token: 0x04009E2A RID: 40490
				public const int AlertType = 14;

				// Token: 0x04009E2B RID: 40491
				public const int EventType = 15;

				// Token: 0x04009E2C RID: 40492
				public const int AlertTemplateName = 16;

				// Token: 0x04009E2D RID: 40493
				public const int NotifyFreq = 17;

				// Token: 0x04009E2E RID: 40494
				public const int NotifyTime = 18;

				// Token: 0x04009E2F RID: 40495
				public const int NotifyTimeUTC = 19;

				// Token: 0x04009E30 RID: 40496
				public const int AlwaysNotifyBit = 20;

				// Token: 0x04009E31 RID: 40497
				public const int SystemBit = 21;

				// Token: 0x04009E32 RID: 40498
				public const int Filter = 22;

				// Token: 0x04009E33 RID: 40499
				public const int BinaryFilter = 23;

				// Token: 0x04009E34 RID: 40500
				public const int Properties = 24;

				// Token: 0x04009E35 RID: 40501
				public const int DeliveryChannel = 25;

				// Token: 0x04009E36 RID: 40502
				public const int Status = 26;

				// Token: 0x04009E37 RID: 40503
				public const int Deleted = 27;
			}
		}

		// Token: 0x02001856 RID: 6230
		public static class CreateNonListViewFormWebPart
		{
			// Token: 0x04009E38 RID: 40504
			public const string Command = "proc_AddNonListViewFormWebPartForUrl ";

			// Token: 0x02001857 RID: 6231
			public static class Params
			{
				// Token: 0x04009E39 RID: 40505
				public const string SiteId = "@SiteId";

				// Token: 0x04009E3A RID: 40506
				public const string DirName = "@DocDirName";

				// Token: 0x04009E3B RID: 40507
				public const string Name = "@DocLeafName";

				// Token: 0x04009E3C RID: 40508
				public const string WebPartId = "@WebPartId";

				// Token: 0x04009E3D RID: 40509
				public const string NeedUpdateQuota = "@UpdateQuota";

				// Token: 0x04009E3E RID: 40510
				public const string ListId = "@ListId";

				// Token: 0x04009E3F RID: 40511
				public const string Type = "@Type";

				// Token: 0x04009E40 RID: 40512
				public const string Flags = "@Flags";

				// Token: 0x04009E41 RID: 40513
				public const string BaseViewId = "@BaseViewId";

				// Token: 0x04009E42 RID: 40514
				public const string DisplayName = "@DisplayName";

				// Token: 0x04009E43 RID: 40515
				public const string ContentTypeId = "@ContentTypeId";

				// Token: 0x04009E44 RID: 40516
				public const string Version = "@Version";

				// Token: 0x04009E45 RID: 40517
				public const string PartOrder = "@PartOrder";

				// Token: 0x04009E46 RID: 40518
				public const string ZoneId = "@ZoneId";

				// Token: 0x04009E47 RID: 40519
				public const string Level = "@Level";

				// Token: 0x04009E48 RID: 40520
				public const string IsIncluded = "@IsIncluded";

				// Token: 0x04009E49 RID: 40521
				public const string FrameState = "@FrameState";

				// Token: 0x04009E4A RID: 40522
				public const string WebPartTypeId = "@WebPartTypeId";

				// Token: 0x04009E4B RID: 40523
				public const string Assembly = "@Assembly";

				// Token: 0x04009E4C RID: 40524
				public const string Class = "@Class";

				// Token: 0x04009E4D RID: 40525
				public const string SolutionId = "@SolutionId";

				// Token: 0x04009E4E RID: 40526
				public const string SolutionWebId = "@SolutionWebId";

				// Token: 0x04009E4F RID: 40527
				public const string AllUsersProperties = "@AllUsersProperties";

				// Token: 0x04009E50 RID: 40528
				public const string PerUserProperties = "@PerUserProperties";

				// Token: 0x04009E51 RID: 40529
				public const string WebPartIdProperty = "@WebPartIdProperty";

				// Token: 0x04009E52 RID: 40530
				public const string Cache = "@Cache";

				// Token: 0x04009E53 RID: 40531
				public const string Source = "@Source";

				// Token: 0x04009E54 RID: 40532
				public const string UserId = "@UserId";

				// Token: 0x04009E55 RID: 40533
				public const string DeleteUsersOtherWebParts = "@bDeleteUsersOtherWebParts";

				// Token: 0x04009E56 RID: 40534
				public const string RetainObjectIdentity = "@bRetainObjectIdentity";

				// Token: 0x04009E57 RID: 40535
				public const string ViewFields = "@View";

				// Token: 0x04009E58 RID: 40536
				public const string DocId = "@DocId";
			}
		}

		// Token: 0x02001858 RID: 6232
		public static class AddLink
		{
			// Token: 0x04009E59 RID: 40537
			public const string Command = "proc_AL";

			// Token: 0x02001859 RID: 6233
			public static class Params
			{
				// Token: 0x04009E5A RID: 40538
				public const string SiteId = "@SiteId";

				// Token: 0x04009E5B RID: 40539
				public const string DirName = "@DirName";

				// Token: 0x04009E5C RID: 40540
				public const string LeafName = "@LeafName";

				// Token: 0x04009E5D RID: 40541
				public const string Level = "@Level";

				// Token: 0x04009E5E RID: 40542
				public const string LinkNumber = "@LinkNumber";

				// Token: 0x04009E5F RID: 40543
				public const string TargetDirName = "@TargetDirName";

				// Token: 0x04009E60 RID: 40544
				public const string TargetLeafName = "@TargetLeafName";

				// Token: 0x04009E61 RID: 40545
				public const string Type = "@Type";

				// Token: 0x04009E62 RID: 40546
				public const string Security = "@Security";

				// Token: 0x04009E63 RID: 40547
				public const string Dynamic = "@Dynamic";

				// Token: 0x04009E64 RID: 40548
				public const string ServerRel = "@ServerRel";

				// Token: 0x04009E65 RID: 40549
				public const string Search = "@Search";

				// Token: 0x04009E66 RID: 40550
				public const string WebPartId = "@WP";
			}
		}

		// Token: 0x0200185A RID: 6234
		public static class CreateNonListViewFormPersonalization
		{
			// Token: 0x04009E67 RID: 40551
			public const string Command = "proc_AddNonListViewFormPersonalization ";

			// Token: 0x0200185B RID: 6235
			public static class Params
			{
				// Token: 0x04009E68 RID: 40552
				public const string SiteId = "@SiteId";

				// Token: 0x04009E69 RID: 40553
				public const string DocId = "@DocId";

				// Token: 0x04009E6A RID: 40554
				public const string WebPartId = "@WebPartId";

				// Token: 0x04009E6B RID: 40555
				public const string UserId = "@UserId";

				// Token: 0x04009E6C RID: 40556
				public const string PartOrder = "@PartOrder";

				// Token: 0x04009E6D RID: 40557
				public const string ZoneId = "@ZoneId";

				// Token: 0x04009E6E RID: 40558
				public const string IsIncluded = "@IsIncluded";

				// Token: 0x04009E6F RID: 40559
				public const string FrameState = "@FrameState";

				// Token: 0x04009E70 RID: 40560
				public const string UserProperties = "@UserProperties";
			}
		}

		// Token: 0x0200185C RID: 6236
		public static class FileExistsInDatabase
		{
			// Token: 0x04009E71 RID: 40561
			public const string FileExistsCommand = "proc_FileExists ";

			// Token: 0x0200185D RID: 6237
			public static class Params
			{
				// Token: 0x04009E72 RID: 40562
				public const string SiteId = "@SiteId";

				// Token: 0x04009E73 RID: 40563
				public const string WebId = "@WebId";

				// Token: 0x04009E74 RID: 40564
				public const string DocId = "@DocId";

				// Token: 0x04009E75 RID: 40565
				public const string Url = "@Url";

				// Token: 0x04009E76 RID: 40566
				public const string DeleteRecycleBinItems = "@DeleteRecycleBinItems";

				// Token: 0x04009E77 RID: 40567
				public const string IsDeleted = "@IsDeleted";

				// Token: 0x04009E78 RID: 40568
				public const string DocExists = "@DocExists";

				// Token: 0x04009E79 RID: 40569
				public const string DestFileId = "@DestDocId";

				// Token: 0x04009E7A RID: 40570
				public const string ReturnValue = "@ReturnValue";
			}
		}

		// Token: 0x0200185E RID: 6238
		public static class ListItemDataForExport
		{
			// Token: 0x04009E7B RID: 40571
			public const string Command = "exec proc_DeplGetListItemData @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery";

			// Token: 0x0200185F RID: 6239
			public static class Params
			{
				// Token: 0x04009E7C RID: 40572
				public const string SiteId = "@SiteId";

				// Token: 0x04009E7D RID: 40573
				public const string LastOrdinal = "@LastOrdinal";

				// Token: 0x04009E7E RID: 40574
				public const string VersionSetting = "@VersionSetting";

				// Token: 0x04009E7F RID: 40575
				public const string ListId = "@ListId";

				// Token: 0x04009E80 RID: 40576
				public const string MoreColumns = "@Columns";

				// Token: 0x04009E81 RID: 40577
				public const string IsSolutionGallery = "@IsSolutionGallery";
			}
		}

		// Token: 0x02001860 RID: 6240
		public static class ListItemDataForExportForCopyJob
		{
			// Token: 0x04009E82 RID: 40578
			public const string Command = "exec proc_DeplGetListItemDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery, @GetAttachments, @GetLinks, @GetEventReceivers ";

			// Token: 0x02001861 RID: 6241
			public static class Params
			{
				// Token: 0x04009E83 RID: 40579
				public const string SiteId = "@SiteId";

				// Token: 0x04009E84 RID: 40580
				public const string LastOrdinal = "@LastOrdinal";

				// Token: 0x04009E85 RID: 40581
				public const string VersionSetting = "@VersionSetting";

				// Token: 0x04009E86 RID: 40582
				public const string ListId = "@ListId";

				// Token: 0x04009E87 RID: 40583
				public const string MoreColumns = "@Columns";

				// Token: 0x04009E88 RID: 40584
				public const string IsSolutionGallery = "@IsSolutionGallery";

				// Token: 0x04009E89 RID: 40585
				public const string GetAttachments = "@GetAttachments";

				// Token: 0x04009E8A RID: 40586
				public const string GetLinks = "@GetLinks";

				// Token: 0x04009E8B RID: 40587
				public const string GetEventReceivers = "@GetEventReceivers";
			}
		}

		// Token: 0x02001862 RID: 6242
		public static class GetFileDataForExport
		{
			// Token: 0x04009E8C RID: 40588
			public const string Command = "exec proc_DeplGetFileData @SiteId, @LastOrdinal, @VersionSetting";

			// Token: 0x02001863 RID: 6243
			public static class Params
			{
				// Token: 0x04009E8D RID: 40589
				public const string SiteId = "@SiteId";

				// Token: 0x04009E8E RID: 40590
				public const string LastOrdinal = "@LastOrdinal";

				// Token: 0x04009E8F RID: 40591
				public const string VersionSetting = "@VersionSetting";
			}
		}

		// Token: 0x02001864 RID: 6244
		public static class GetFileDataForExportForCopyJob
		{
			// Token: 0x04009E90 RID: 40592
			public const string Command = "exec proc_DeplGetFileDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @GetWebParts, @GetLinks, @GetVersionEvents";

			// Token: 0x02001865 RID: 6245
			public static class Params
			{
				// Token: 0x04009E91 RID: 40593
				public const string SiteId = "@SiteId";

				// Token: 0x04009E92 RID: 40594
				public const string LastOrdinal = "@LastOrdinal";

				// Token: 0x04009E93 RID: 40595
				public const string VersionSetting = "@VersionSetting";

				// Token: 0x04009E94 RID: 40596
				public const string GetWebParts = "@GetWebParts";

				// Token: 0x04009E95 RID: 40597
				public const string GetLinks = "@GetLinks";

				// Token: 0x04009E96 RID: 40598
				public const string GetVersionEvents = "GetVersionEvents";
			}
		}

		// Token: 0x02001866 RID: 6246
		public static class GetListDataForExport
		{
			// Token: 0x04009E97 RID: 40599
			public const string Command = "proc_DeplGetListData";

			// Token: 0x02001867 RID: 6247
			public static class Params
			{
				// Token: 0x04009E98 RID: 40600
				public const string LastOrdinal = "@LastOrdinal";

				// Token: 0x04009E99 RID: 40601
				public const string SiteId = "@SiteId";

				// Token: 0x04009E9A RID: 40602
				public const string IsIncremental = "@IsIncremental";

				// Token: 0x04009E9B RID: 40603
				public const string ChangeTimeStart = "@ChangeTimeStart";

				// Token: 0x04009E9C RID: 40604
				public const string ChangeNumberStart = "@ChangeNumberStart";

				// Token: 0x04009E9D RID: 40605
				public const string ChangeTimeEnd = "@ChangeTimeEnd";

				// Token: 0x04009E9E RID: 40606
				public const string ChangeNumberEnd = "@ChangeNumberEnd";
			}
		}

		// Token: 0x02001868 RID: 6248
		public static class GetContentTypeDataForExport
		{
			// Token: 0x04009E9F RID: 40607
			public const string Command = "exec proc_DeplGetContentTypeData @LastOrdinal ";

			// Token: 0x02001869 RID: 6249
			public static class Params
			{
				// Token: 0x04009EA0 RID: 40608
				public const string LastOrdinal = "@LastOrdinal";
			}
		}

		// Token: 0x0200186A RID: 6250
		public static class ExportObjectData
		{
			// Token: 0x04009EA1 RID: 40609
			public const int TableIndex = 0;

			// Token: 0x04009EA2 RID: 40610
			public const string TableName = "ObjectMetaData";

			// Token: 0x04009EA3 RID: 40611
			public const int Id = 0;

			// Token: 0x04009EA4 RID: 40612
			public const int ExportObjectUrl = 1;

			// Token: 0x04009EA5 RID: 40613
			public const int ExportObjectOrdinal = 2;
		}

		// Token: 0x0200186B RID: 6251
		public static class WebData
		{
			// Token: 0x04009EA6 RID: 40614
			public const int ParentUrl = 3;

			// Token: 0x04009EA7 RID: 40615
			public const int Url = 4;

			// Token: 0x04009EA8 RID: 40616
			public const int AlternateHeader = 5;

			// Token: 0x04009EA9 RID: 40617
			public const int Configuration = 6;

			// Token: 0x04009EAA RID: 40618
			public const int Locale = 7;

			// Token: 0x04009EAB RID: 40619
			public const int Description = 8;

			// Token: 0x04009EAC RID: 40620
			public const int Flags = 9;

			// Token: 0x04009EAD RID: 40621
			public const int ParentWebId = 10;

			// Token: 0x04009EAE RID: 40622
			public const int Language = 11;

			// Token: 0x04009EAF RID: 40623
			public const int Title = 12;

			// Token: 0x04009EB0 RID: 40624
			public const int Theme = 13;

			// Token: 0x04009EB1 RID: 40625
			public const int TimeCreated = 14;

			// Token: 0x04009EB2 RID: 40626
			public const int TimeLastModified = 15;

			// Token: 0x04009EB3 RID: 40627
			public const int Author = 16;

			// Token: 0x04009EB4 RID: 40628
			public const int WebTemplate = 17;

			// Token: 0x04009EB5 RID: 40629
			public const int Acl = 18;
		}

		// Token: 0x0200186C RID: 6252
		public static class FolderData
		{
			// Token: 0x04009EB6 RID: 40630
			public const int ParentWebId = 3;

			// Token: 0x04009EB7 RID: 40631
			public const int LeafName = 4;

			// Token: 0x04009EB8 RID: 40632
			public const int ListId = 5;

			// Token: 0x04009EB9 RID: 40633
			public const int DocLibRowId = 6;

			// Token: 0x04009EBA RID: 40634
			public const int WelcomePageUrl = 7;

			// Token: 0x04009EBB RID: 40635
			public const int WelcomePageParameters = 8;

			// Token: 0x04009EBC RID: 40636
			public const int IsWebRootFolder = 9;

			// Token: 0x04009EBD RID: 40637
			public const int Acl = 10;

			// Token: 0x04009EBE RID: 40638
			public const int MetaInfo = 11;

			// Token: 0x04009EBF RID: 40639
			public const int TimeCreated = 12;

			// Token: 0x04009EC0 RID: 40640
			public const int TimeLastModified = 13;

			// Token: 0x04009EC1 RID: 40641
			public const int ProgId = 14;

			// Token: 0x04009EC2 RID: 40642
			public const int SortBehavior = 15;
		}

		// Token: 0x0200186D RID: 6253
		public static class WebPart
		{
			// Token: 0x04009EC3 RID: 40643
			public const string TableName = "WebPart";

			// Token: 0x04009EC4 RID: 40644
			public const int Id = 0;

			// Token: 0x04009EC5 RID: 40645
			public const int ListId = 1;

			// Token: 0x04009EC6 RID: 40646
			public const int Type = 2;

			// Token: 0x04009EC7 RID: 40647
			public const int Flags = 3;

			// Token: 0x04009EC8 RID: 40648
			public const int Hidden = 4;

			// Token: 0x04009EC9 RID: 40649
			public const int Threaded = 5;

			// Token: 0x04009ECA RID: 40650
			public const int EditorModified = 6;

			// Token: 0x04009ECB RID: 40651
			public const int ReadOnly = 7;

			// Token: 0x04009ECC RID: 40652
			public const int Scope = 8;

			// Token: 0x04009ECD RID: 40653
			public const int RecurrenceRowset = 9;

			// Token: 0x04009ECE RID: 40654
			public const int ModerationType = 10;

			// Token: 0x04009ECF RID: 40655
			public const int Personal = 11;

			// Token: 0x04009ED0 RID: 40656
			public const int Ordered = 12;

			// Token: 0x04009ED1 RID: 40657
			public const int DisplayName = 13;

			// Token: 0x04009ED2 RID: 40658
			public const int ContentTypeId = 14;

			// Token: 0x04009ED3 RID: 40659
			public const int Url = 15;

			// Token: 0x04009ED4 RID: 40660
			public const int BaseViewId = 16;

			// Token: 0x04009ED5 RID: 40661
			public const int ViewXml = 17;

			// Token: 0x04009ED6 RID: 40662
			public const int Level = 18;

			// Token: 0x04009ED7 RID: 40663
			public const int IsDefault = 19;

			// Token: 0x04009ED8 RID: 40664
			public const int ZoneId = 20;

			// Token: 0x04009ED9 RID: 40665
			public const int IsIncluded = 21;

			// Token: 0x04009EDA RID: 40666
			public const int PartOrder = 22;

			// Token: 0x04009EDB RID: 40667
			public const int FrameState = 23;

			// Token: 0x04009EDC RID: 40668
			public const int Version = 24;

			// Token: 0x04009EDD RID: 40669
			public const int WebPartTypeId = 25;

			// Token: 0x04009EDE RID: 40670
			public const int Assembly = 26;

			// Token: 0x04009EDF RID: 40671
			public const int Class = 27;

			// Token: 0x04009EE0 RID: 40672
			public const int SolutionId = 28;

			// Token: 0x04009EE1 RID: 40673
			public const int AllUsersProperties = 29;

			// Token: 0x04009EE2 RID: 40674
			public const int PerUserProperties = 30;

			// Token: 0x04009EE3 RID: 40675
			public const int WebPartIdProperty = 31;

			// Token: 0x04009EE4 RID: 40676
			public const int UserId = 32;

			// Token: 0x04009EE5 RID: 40677
			public const int Source = 33;

			// Token: 0x04009EE6 RID: 40678
			public const int CreationTime = 34;

			// Token: 0x04009EE7 RID: 40679
			public const int DocId = 35;

			// Token: 0x04009EE8 RID: 40680
			public const int ListRootFolderUrl = 36;
		}

		// Token: 0x0200186E RID: 6254
		public static class WebPartVersion
		{
			// Token: 0x04009EE9 RID: 40681
			public const string TableName = "WebPartVersion";

			// Token: 0x04009EEA RID: 40682
			public const int Id = 0;

			// Token: 0x04009EEB RID: 40683
			public const int ListId = 1;

			// Token: 0x04009EEC RID: 40684
			public const int Type = 2;

			// Token: 0x04009EED RID: 40685
			public const int Flags = 3;

			// Token: 0x04009EEE RID: 40686
			public const int Hidden = 4;

			// Token: 0x04009EEF RID: 40687
			public const int Threaded = 5;

			// Token: 0x04009EF0 RID: 40688
			public const int EditorModified = 6;

			// Token: 0x04009EF1 RID: 40689
			public const int ReadOnly = 7;

			// Token: 0x04009EF2 RID: 40690
			public const int Scope = 8;

			// Token: 0x04009EF3 RID: 40691
			public const int RecurrenceRowset = 9;

			// Token: 0x04009EF4 RID: 40692
			public const int ModerationType = 10;

			// Token: 0x04009EF5 RID: 40693
			public const int Personal = 11;

			// Token: 0x04009EF6 RID: 40694
			public const int Ordered = 12;

			// Token: 0x04009EF7 RID: 40695
			public const int DisplayName = 13;

			// Token: 0x04009EF8 RID: 40696
			public const int ContentTypeId = 14;

			// Token: 0x04009EF9 RID: 40697
			public const int Url = 15;

			// Token: 0x04009EFA RID: 40698
			public const int BaseViewId = 16;

			// Token: 0x04009EFB RID: 40699
			public const int ViewXml = 17;

			// Token: 0x04009EFC RID: 40700
			public const int Level = 18;

			// Token: 0x04009EFD RID: 40701
			public const int IsDefault = 19;

			// Token: 0x04009EFE RID: 40702
			public const int ZoneId = 20;

			// Token: 0x04009EFF RID: 40703
			public const int IsIncluded = 21;

			// Token: 0x04009F00 RID: 40704
			public const int PartOrder = 22;

			// Token: 0x04009F01 RID: 40705
			public const int FrameState = 23;

			// Token: 0x04009F02 RID: 40706
			public const int Version = 24;

			// Token: 0x04009F03 RID: 40707
			public const int WebPartTypeId = 25;

			// Token: 0x04009F04 RID: 40708
			public const int AssemblyId = 26;

			// Token: 0x04009F05 RID: 40709
			public const int ClassId = 27;

			// Token: 0x04009F06 RID: 40710
			public const int SolutionId = 28;

			// Token: 0x04009F07 RID: 40711
			public const int AllUsersProperties = 29;

			// Token: 0x04009F08 RID: 40712
			public const int PerUserProperties = 30;

			// Token: 0x04009F09 RID: 40713
			public const int WebPartIdProperty = 31;

			// Token: 0x04009F0A RID: 40714
			public const int UserId = 32;

			// Token: 0x04009F0B RID: 40715
			public const int Source = 33;

			// Token: 0x04009F0C RID: 40716
			public const int CreationTime = 34;

			// Token: 0x04009F0D RID: 40717
			public const int DocId = 35;

			// Token: 0x04009F0E RID: 40718
			public const int ListRootFolderUrl = 36;

			// Token: 0x04009F0F RID: 40719
			public const int PageVersion = 37;
		}

		// Token: 0x0200186F RID: 6255
		public static class ListData
		{
			// Token: 0x04009F10 RID: 40720
			public const string WebPartsRelation = "WebPartsRelation";

			// Token: 0x04009F11 RID: 40721
			public const string EventReceiversRelation = "EventReceiversRelation";

			// Token: 0x04009F12 RID: 40722
			public const string DeletedFieldsRelation = "DeletedFieldsRelation";

			// Token: 0x04009F13 RID: 40723
			public const string DeletedViewsRelation = "DeletedViewsRelation";

			// Token: 0x04009F14 RID: 40724
			public const string DeletedContentTypesRelation = "DeletedContentTypesRelation";

			// Token: 0x04009F15 RID: 40725
			public const string ResourcesRelation = "ResourcesRelation";

			// Token: 0x04009F16 RID: 40726
			public const string UserCustomActionRelation = "UserCustomActionRelation";

			// Token: 0x04009F17 RID: 40727
			public const int Title = 3;

			// Token: 0x04009F18 RID: 40728
			public const int Description = 4;

			// Token: 0x04009F19 RID: 40729
			public const int Modified = 5;

			// Token: 0x04009F1A RID: 40730
			public const int Created = 6;

			// Token: 0x04009F1B RID: 40731
			public const int Version = 7;

			// Token: 0x04009F1C RID: 40732
			public const int BaseType = 8;

			// Token: 0x04009F1D RID: 40733
			public const int FeatureId = 9;

			// Token: 0x04009F1E RID: 40734
			public const int ServerTemplate = 10;

			// Token: 0x04009F1F RID: 40735
			public const int RootFolder = 11;

			// Token: 0x04009F20 RID: 40736
			public const int Template = 12;

			// Token: 0x04009F21 RID: 40737
			public const int ReadSecurity = 13;

			// Token: 0x04009F22 RID: 40738
			public const int WriteSecurity = 14;

			// Token: 0x04009F23 RID: 40739
			public const int Fields = 15;

			// Token: 0x04009F24 RID: 40740
			public const int Direction = 16;

			// Token: 0x04009F25 RID: 40741
			public const int Flags = 17;

			// Token: 0x04009F26 RID: 40742
			public const int ThumbnailSize = 18;

			// Token: 0x04009F27 RID: 40743
			public const int WebImageWidth = 19;

			// Token: 0x04009F28 RID: 40744
			public const int WebImageHeight = 20;

			// Token: 0x04009F29 RID: 40745
			public const int ImageUrl = 21;

			// Token: 0x04009F2A RID: 40746
			public const int Author = 22;

			// Token: 0x04009F2B RID: 40747
			public const int EventSinkAssembly = 23;

			// Token: 0x04009F2C RID: 40748
			public const int EventSinkClass = 24;

			// Token: 0x04009F2D RID: 40749
			public const int EventSinkData = 25;

			// Token: 0x04009F2E RID: 40750
			public const int EmailAlias = 26;

			// Token: 0x04009F2F RID: 40751
			public const int DocumentTemplateUrl = 27;

			// Token: 0x04009F30 RID: 40752
			public const int ContentTypes = 28;

			// Token: 0x04009F31 RID: 40753
			public const int Acl = 29;

			// Token: 0x04009F32 RID: 40754
			public const int MajorVersionLimit = 30;

			// Token: 0x04009F33 RID: 40755
			public const int MajorWithMinorVersionsLimit = 31;

			// Token: 0x04009F34 RID: 40756
			public const int SendToLocation = 32;

			// Token: 0x04009F35 RID: 40757
			public const int NoThrottleListOperations = 33;

			// Token: 0x04009F36 RID: 40758
			public const int TitleResource = 34;

			// Token: 0x04009F37 RID: 40759
			public const int DescriptionResource = 35;

			// Token: 0x04009F38 RID: 40760
			public const int DataSource = 36;

			// Token: 0x04009F39 RID: 40761
			public const int ValidationFormula = 37;

			// Token: 0x04009F3A RID: 40762
			public const int ValidationMessage = 38;

			// Token: 0x04009F3B RID: 40763
			public const int ScopeId = 39;

			// Token: 0x04009F3C RID: 40764
			public const int Followable = 40;

			// Token: 0x04009F3D RID: 40765
			public const int Flags2 = 41;

			// Token: 0x04009F3E RID: 40766
			public const int ListDefaultComplianceTag = 42;

			// Token: 0x04009F3F RID: 40767
			public const int ListDefaultComplianceFlags = 43;

			// Token: 0x04009F40 RID: 40768
			public const int ListDefaultComplianceTagUserId = 44;

			// Token: 0x04009F41 RID: 40769
			public const int ListDefaultComplianceTagWrittenTime = 45;

			// Token: 0x04009F42 RID: 40770
			public const int UserModified = 46;

			// Token: 0x02001870 RID: 6256
			public static class WebParts
			{
				// Token: 0x04009F43 RID: 40771
				public const int TableIndex = 1;

				// Token: 0x04009F44 RID: 40772
				public const string TableName = "WebParts";

				// Token: 0x04009F45 RID: 40773
				public const int Id = 0;

				// Token: 0x04009F46 RID: 40774
				public const int ListId = 1;

				// Token: 0x04009F47 RID: 40775
				public const int Type = 2;

				// Token: 0x04009F48 RID: 40776
				public const int Flags = 3;

				// Token: 0x04009F49 RID: 40777
				public const int Hidden = 4;

				// Token: 0x04009F4A RID: 40778
				public const int Threaded = 5;

				// Token: 0x04009F4B RID: 40779
				public const int EditorModified = 6;

				// Token: 0x04009F4C RID: 40780
				public const int ReadOnly = 7;

				// Token: 0x04009F4D RID: 40781
				public const int Scope = 8;

				// Token: 0x04009F4E RID: 40782
				public const int RecurrenceRowset = 9;

				// Token: 0x04009F4F RID: 40783
				public const int ModerationType = 10;

				// Token: 0x04009F50 RID: 40784
				public const int Personal = 11;

				// Token: 0x04009F51 RID: 40785
				public const int Ordered = 12;

				// Token: 0x04009F52 RID: 40786
				public const int DisplayName = 13;

				// Token: 0x04009F53 RID: 40787
				public const int ContentTypeId = 14;

				// Token: 0x04009F54 RID: 40788
				public const int Url = 15;

				// Token: 0x04009F55 RID: 40789
				public const int BaseViewId = 16;

				// Token: 0x04009F56 RID: 40790
				public const int ViewXml = 17;

				// Token: 0x04009F57 RID: 40791
				public const int Level = 18;

				// Token: 0x04009F58 RID: 40792
				public const int IsDefault = 19;

				// Token: 0x04009F59 RID: 40793
				public const int WebPartIdProperty = 20;

				// Token: 0x04009F5A RID: 40794
				public const int ZoneId = 21;

				// Token: 0x04009F5B RID: 40795
				public const int IsIncluded = 22;

				// Token: 0x04009F5C RID: 40796
				public const int PartOrder = 23;

				// Token: 0x04009F5D RID: 40797
				public const int FrameState = 24;

				// Token: 0x04009F5E RID: 40798
				public const int WebPartTypeId = 25;

				// Token: 0x04009F5F RID: 40799
				public const int DocId = 26;

				// Token: 0x04009F60 RID: 40800
				public const int OnQuickLaunch = 27;

				// Token: 0x04009F61 RID: 40801
				public const int MobileView = 28;

				// Token: 0x04009F62 RID: 40802
				public const int MobileDefaultView = 29;

				// Token: 0x04009F63 RID: 40803
				public const int DefaultViewForContentType = 30;

				// Token: 0x04009F64 RID: 40804
				public const int LockWeb = 31;

				// Token: 0x04009F65 RID: 40805
				public const int FailIfEmpty = 32;

				// Token: 0x04009F66 RID: 40806
				public const int FreeForm = 33;

				// Token: 0x04009F67 RID: 40807
				public const int FileDialog = 34;

				// Token: 0x04009F68 RID: 40808
				public const int AggregationView = 35;

				// Token: 0x04009F69 RID: 40809
				public const int IncludeRootFolder = 36;

				// Token: 0x04009F6A RID: 40810
				public const int IncludeVersions = 37;

				// Token: 0x04009F6B RID: 40811
				public const int AllUsersProperties = 38;

				// Token: 0x04009F6C RID: 40812
				public const int PerUserProperties = 39;
			}

			// Token: 0x02001871 RID: 6257
			public static class EventReceivers
			{
				// Token: 0x04009F6D RID: 40813
				public const int TableIndex = 2;

				// Token: 0x04009F6E RID: 40814
				public const string TableName = "EventReceivers";

				// Token: 0x04009F6F RID: 40815
				public const int Id = 0;

				// Token: 0x04009F70 RID: 40816
				public const int HostId = 1;

				// Token: 0x04009F71 RID: 40817
				public const int WebId = 2;

				// Token: 0x04009F72 RID: 40818
				public const int Name = 3;

				// Token: 0x04009F73 RID: 40819
				public const int HostType = 4;

				// Token: 0x04009F74 RID: 40820
				public const int ItemId = 5;

				// Token: 0x04009F75 RID: 40821
				public const int Synchronization = 6;

				// Token: 0x04009F76 RID: 40822
				public const int Type = 7;

				// Token: 0x04009F77 RID: 40823
				public const int SequenceNumber = 8;

				// Token: 0x04009F78 RID: 40824
				public const int Url = 9;

				// Token: 0x04009F79 RID: 40825
				public const int Assembly = 10;

				// Token: 0x04009F7A RID: 40826
				public const int Class = 11;

				// Token: 0x04009F7B RID: 40827
				public const int SourceId = 12;

				// Token: 0x04009F7C RID: 40828
				public const int SourceType = 13;

				// Token: 0x04009F7D RID: 40829
				public const int SolutionId = 14;

				// Token: 0x04009F7E RID: 40830
				public const int Data = 15;

				// Token: 0x04009F7F RID: 40831
				public const int Filter = 16;

				// Token: 0x04009F80 RID: 40832
				public const int Credential = 17;
			}

			// Token: 0x02001872 RID: 6258
			public static class DeletedFields
			{
				// Token: 0x04009F81 RID: 40833
				public const int TableIndex = 3;

				// Token: 0x04009F82 RID: 40834
				public const string TableName = "DeletedFields";

				// Token: 0x04009F83 RID: 40835
				public const int ListId = 0;

				// Token: 0x04009F84 RID: 40836
				public const int FieldId = 1;
			}

			// Token: 0x02001873 RID: 6259
			public static class DeletedViews
			{
				// Token: 0x04009F85 RID: 40837
				public const int TableIndex = 4;

				// Token: 0x04009F86 RID: 40838
				public const string TableName = "DeletedViews";

				// Token: 0x04009F87 RID: 40839
				public const int ListId = 0;

				// Token: 0x04009F88 RID: 40840
				public const int ViewId = 1;
			}

			// Token: 0x02001874 RID: 6260
			public static class DeletedContentTypes
			{
				// Token: 0x04009F89 RID: 40841
				public const int TableIndex = 5;

				// Token: 0x04009F8A RID: 40842
				public const string TableName = "DeletedContentTypes";

				// Token: 0x04009F8B RID: 40843
				public const int ListId = 0;

				// Token: 0x04009F8C RID: 40844
				public const int ContentTypeId = 1;
			}

			// Token: 0x02001875 RID: 6261
			public static class UserCustomActions
			{
				// Token: 0x04009F8D RID: 40845
				public const int TableIndex = 6;

				// Token: 0x04009F8E RID: 40846
				public const string TableName = "UserCustomActions";

				// Token: 0x04009F8F RID: 40847
				public const int Id = 0;

				// Token: 0x04009F90 RID: 40848
				public const int ListId = 1;

				// Token: 0x04009F91 RID: 40849
				public const int CustomAction = 2;

				// Token: 0x04009F92 RID: 40850
				public const int Version = 3;
			}

			// Token: 0x02001876 RID: 6262
			public static class UniqueResources
			{
				// Token: 0x04009F93 RID: 40851
				public const int TableIndex = 7;

				// Token: 0x04009F94 RID: 40852
				public const string TableName = "UniqueResources";

				// Token: 0x04009F95 RID: 40853
				public const string AllResourcesRelation = "AllResourcesRelation";

				// Token: 0x04009F96 RID: 40854
				public const int ListId = 0;

				// Token: 0x04009F97 RID: 40855
				public const int Name = 1;

				// Token: 0x04009F98 RID: 40856
				public const int Type = 2;

				// Token: 0x04009F99 RID: 40857
				public const int Category = 3;
			}

			// Token: 0x02001877 RID: 6263
			public static class AllResources
			{
				// Token: 0x04009F9A RID: 40858
				public const int TableIndex = 8;

				// Token: 0x04009F9B RID: 40859
				public const string TableName = "AllResources";

				// Token: 0x04009F9C RID: 40860
				public const int ListId = 0;

				// Token: 0x04009F9D RID: 40861
				public const int Name = 1;

				// Token: 0x04009F9E RID: 40862
				public const int Dirty = 2;

				// Token: 0x04009F9F RID: 40863
				public const int Language = 3;

				// Token: 0x04009FA0 RID: 40864
				public const int NvarcharVal = 4;

				// Token: 0x04009FA1 RID: 40865
				public const int NtextVal = 5;
			}
		}

		// Token: 0x02001878 RID: 6264
		public static class ListItemData
		{
			// Token: 0x04009FA2 RID: 40866
			public const int ParentListId = 3;

			// Token: 0x04009FA3 RID: 40867
			public const int DirName = 4;

			// Token: 0x04009FA4 RID: 40868
			public const int LeafName = 5;

			// Token: 0x04009FA5 RID: 40869
			public const int IntId = 6;

			// Token: 0x04009FA6 RID: 40870
			public const int RowOrdinal = 7;

			// Token: 0x04009FA7 RID: 40871
			public const int Version = 8;

			// Token: 0x04009FA8 RID: 40872
			public const int AuthorId = 9;

			// Token: 0x04009FA9 RID: 40873
			public const int EditorId = 10;

			// Token: 0x04009FAA RID: 40874
			public const int TimeLastModified = 11;

			// Token: 0x04009FAB RID: 40875
			public const int TimeCreated = 12;

			// Token: 0x04009FAC RID: 40876
			public const int Ordering = 13;

			// Token: 0x04009FAD RID: 40877
			public const int HasAttachments = 14;

			// Token: 0x04009FAE RID: 40878
			public const int ModerationStatus = 15;

			// Token: 0x04009FAF RID: 40879
			public const int IsCurrent = 16;

			// Token: 0x04009FB0 RID: 40880
			public const int ItemOrder = 17;

			// Token: 0x04009FB1 RID: 40881
			public const int InstanceId = 18;

			// Token: 0x04009FB2 RID: 40882
			public const int CopySource = 19;

			// Token: 0x04009FB3 RID: 40883
			public const int HasCopyDestinations = 20;

			// Token: 0x04009FB4 RID: 40884
			public const int AuditFlags = 21;

			// Token: 0x04009FB5 RID: 40885
			public const int InheritAuditFlags = 22;

			// Token: 0x04009FB6 RID: 40886
			public const int ContentTypeId = 23;

			// Token: 0x04009FB7 RID: 40887
			public const int ThreadIndex = 24;

			// Token: 0x04009FB8 RID: 40888
			public const int UIVersion = 25;

			// Token: 0x04009FB9 RID: 40889
			public const int DocId = 26;

			// Token: 0x04009FBA RID: 40890
			public const int DocType = 27;

			// Token: 0x04009FBB RID: 40891
			public const int FolderId = 28;

			// Token: 0x04009FBC RID: 40892
			public const int ProgId = 29;

			// Token: 0x04009FBD RID: 40893
			public const int SortBehavior = 30;

			// Token: 0x04009FBE RID: 40894
			public const int Acl = 31;

			// Token: 0x04009FBF RID: 40895
			public const int UserLoginName = 32;

			// Token: 0x04009FC0 RID: 40896
			public const int GroupName = 33;

			// Token: 0x04009FC1 RID: 40897
			public const int ComplianceTag = 34;

			// Token: 0x04009FC2 RID: 40898
			public const int ComplianceFlags = 35;

			// Token: 0x04009FC3 RID: 40899
			public const int ComplianceTagUserId = 36;

			// Token: 0x04009FC4 RID: 40900
			public const int ComplianceTagWrittenTime = 37;

			// Token: 0x04009FC5 RID: 40901
			public const int ETagVersion = 38;

			// Token: 0x04009FC6 RID: 40902
			public const int CommentFlags = 39;

			// Token: 0x04009FC7 RID: 40903
			public const int CommentCount = 40;

			// Token: 0x04009FC8 RID: 40904
			public const int Level = -1;

			// Token: 0x04009FC9 RID: 40905
			public const string ListItemRelation = "ListItemRelation";

			// Token: 0x04009FCA RID: 40906
			public const string ListItemMvlRelation = "ListItemMvlRelation";

			// Token: 0x04009FCB RID: 40907
			public const string ListItemVersionRelation = "ListItemVersionRelation";

			// Token: 0x04009FCC RID: 40908
			public const string ListItemVersionFieldVersionRelation = "ListItemVersionFieldVersionRelation";

			// Token: 0x04009FCD RID: 40909
			public const string ListItemVersionMvlFieldVersionRelation = "ListItemMvlVersionFieldVersionRelation";

			// Token: 0x04009FCE RID: 40910
			public const string LinksRelation = "LinksRelation";

			// Token: 0x04009FCF RID: 40911
			public const string AttachmentsRelation = "AttachmentsRelation";

			// Token: 0x04009FD0 RID: 40912
			public const string EventReceiversRelation = "EventReceiversRelation";

			// Token: 0x04009FD1 RID: 40913
			public const string UserSolutionsRelation = "UserSolutionRelation";

			// Token: 0x02001879 RID: 6265
			public static class FieldsTable
			{
				// Token: 0x04009FD2 RID: 40914
				public const int TableIndex = 1;

				// Token: 0x04009FD3 RID: 40915
				public const string TableName = "FieldsTable";

				// Token: 0x04009FD4 RID: 40916
				public const int Id = 0;

				// Token: 0x04009FD5 RID: 40917
				public const int IntId = 1;

				// Token: 0x04009FD6 RID: 40918
				public const int DocId = 2;

				// Token: 0x04009FD7 RID: 40919
				public const int Version = 3;

				// Token: 0x04009FD8 RID: 40920
				public const int UIVersion = 4;

				// Token: 0x04009FD9 RID: 40921
				public const int RowOrdinal = 5;

				// Token: 0x04009FDA RID: 40922
				public const int Level = -1;
			}

			// Token: 0x0200187A RID: 6266
			public static class MvlFieldsTable
			{
				// Token: 0x04009FDB RID: 40923
				public const int TableIndex = 2;

				// Token: 0x04009FDC RID: 40924
				public const string TableName = "MVLFields";

				// Token: 0x04009FDD RID: 40925
				public const int Id = 0;

				// Token: 0x04009FDE RID: 40926
				public const int DocId = 1;

				// Token: 0x04009FDF RID: 40927
				public const int FieldId = 2;

				// Token: 0x04009FE0 RID: 40928
				public const int IntId = 3;

				// Token: 0x04009FE1 RID: 40929
				public const int Version = 4;

				// Token: 0x04009FE2 RID: 40930
				public const int Ordinal = 26;
			}

			// Token: 0x0200187B RID: 6267
			public static class ListItemVersionTable
			{
				// Token: 0x04009FE3 RID: 40931
				public const int TableIndex = 3;

				// Token: 0x04009FE4 RID: 40932
				public const string TableName = "VersionTable";
			}

			// Token: 0x0200187C RID: 6268
			public static class FieldsVersionTable
			{
				// Token: 0x04009FE5 RID: 40933
				public const int TableIndex = 4;

				// Token: 0x04009FE6 RID: 40934
				public const string TableName = "FieldVersionTable";
			}

			// Token: 0x0200187D RID: 6269
			public static class MvlFieldsVersionTable
			{
				// Token: 0x04009FE7 RID: 40935
				public const int TableIndex = 5;

				// Token: 0x04009FE8 RID: 40936
				public const string TableName = "MVLFieldVersion";
			}

			// Token: 0x0200187E RID: 6270
			public static class LinksTable
			{
				// Token: 0x04009FE9 RID: 40937
				public const int TableIndex = 6;

				// Token: 0x04009FEA RID: 40938
				public const string TableName = "LinksTable";

				// Token: 0x04009FEB RID: 40939
				public const int Id = 0;

				// Token: 0x04009FEC RID: 40940
				public const int TargetId = 1;

				// Token: 0x04009FED RID: 40941
				public const int TargetUrl = 2;

				// Token: 0x04009FEE RID: 40942
				public const int ColumnCount = 3;
			}

			// Token: 0x0200187F RID: 6271
			public static class AttachmentsTable
			{
				// Token: 0x04009FEF RID: 40943
				public const int TableIndex = 7;

				// Token: 0x04009FF0 RID: 40944
				public const string TableName = "Attachments";

				// Token: 0x04009FF1 RID: 40945
				public const int ListItemId = 0;

				// Token: 0x04009FF2 RID: 40946
				public const int DocId = 1;

				// Token: 0x04009FF3 RID: 40947
				public const int WebId = 2;

				// Token: 0x04009FF4 RID: 40948
				public const int ListId = 3;

				// Token: 0x04009FF5 RID: 40949
				public const int ScopeId = 4;

				// Token: 0x04009FF6 RID: 40950
				public const int MetaInfo = 5;

				// Token: 0x04009FF7 RID: 40951
				public const int TimeCreated = 6;

				// Token: 0x04009FF8 RID: 40952
				public const int TimeLastModified = 7;

				// Token: 0x04009FF9 RID: 40953
				public const int Size = 8;

				// Token: 0x04009FFA RID: 40954
				public const int DirName = 9;

				// Token: 0x04009FFB RID: 40955
				public const int LeafName = 10;

				// Token: 0x04009FFC RID: 40956
				public const int Url = 11;
			}

			// Token: 0x02001880 RID: 6272
			public static class EventReceivers
			{
				// Token: 0x04009FFD RID: 40957
				public const int TableIndex = 8;

				// Token: 0x04009FFE RID: 40958
				public const string TableName = "EventReceivers";

				// Token: 0x04009FFF RID: 40959
				public const int Id = 0;

				// Token: 0x0400A000 RID: 40960
				public const int HostId = 1;

				// Token: 0x0400A001 RID: 40961
				public const int WebId = 2;

				// Token: 0x0400A002 RID: 40962
				public const int Name = 3;

				// Token: 0x0400A003 RID: 40963
				public const int HostType = 4;

				// Token: 0x0400A004 RID: 40964
				public const int ItemId = 5;

				// Token: 0x0400A005 RID: 40965
				public const int Synchronization = 6;

				// Token: 0x0400A006 RID: 40966
				public const int Type = 7;

				// Token: 0x0400A007 RID: 40967
				public const int SequenceNumber = 8;

				// Token: 0x0400A008 RID: 40968
				public const int Url = 9;

				// Token: 0x0400A009 RID: 40969
				public const int Assembly = 10;

				// Token: 0x0400A00A RID: 40970
				public const int Class = 11;

				// Token: 0x0400A00B RID: 40971
				public const int SourceId = 12;

				// Token: 0x0400A00C RID: 40972
				public const int SourceType = 13;

				// Token: 0x0400A00D RID: 40973
				public const int SolutionId = 14;

				// Token: 0x0400A00E RID: 40974
				public const int Data = 15;

				// Token: 0x0400A00F RID: 40975
				public const int Filter = 16;

				// Token: 0x0400A010 RID: 40976
				public const int Credential = 17;

				// Token: 0x0400A011 RID: 40977
				public const int ListItemId = 18;
			}

			// Token: 0x02001881 RID: 6273
			public static class UserSolutions
			{
				// Token: 0x0400A012 RID: 40978
				public const int TableIndex = 9;

				// Token: 0x0400A013 RID: 40979
				public const string TableName = "UserSolutions";

				// Token: 0x0400A014 RID: 40980
				public const int ExportObjectId = 0;

				// Token: 0x0400A015 RID: 40981
				public const int Status = 1;
			}
		}

		// Token: 0x02001882 RID: 6274
		public static class ContentTypeData
		{
			// Token: 0x0400A016 RID: 40982
			public const int ContentTypeId = 3;

			// Token: 0x0400A017 RID: 40983
			public const int ParentWebId = 4;

			// Token: 0x0400A018 RID: 40984
			public const int ContentTypeListId = 5;
		}

		// Token: 0x02001883 RID: 6275
		public static class UpdateWebPropertiesOnImport
		{
			// Token: 0x0400A019 RID: 40985
			public const string Command = "exec proc_DeplUpdateWebProperties @SiteId, @WebId, @AlternateCssUrl, @CustomizedCssFiles, @CustomCJUrl, @SecurityProviderId, @ThemeComposite, @TimeCreated, @WebTemplateId, @ProvisionConfig ";

			// Token: 0x02001884 RID: 6276
			public static class Params
			{
				// Token: 0x0400A01A RID: 40986
				public const string SiteId = "@SiteId";

				// Token: 0x0400A01B RID: 40987
				public const string WebId = "@WebId";

				// Token: 0x0400A01C RID: 40988
				public const string AlternateCssUrl = "@AlternateCssUrl";

				// Token: 0x0400A01D RID: 40989
				public const string CustomizedCss = "@CustomizedCssFiles";

				// Token: 0x0400A01E RID: 40990
				public const string CustomCJUrl = "@CustomCJUrl";

				// Token: 0x0400A01F RID: 40991
				public const string SecurityProviderId = "@SecurityProviderId";

				// Token: 0x0400A020 RID: 40992
				public const string ThemeComposite = "@ThemeComposite";

				// Token: 0x0400A021 RID: 40993
				public const string TimeCreated = "@TimeCreated";

				// Token: 0x0400A022 RID: 40994
				public const string WebTemplateId = "@WebTemplateId";

				// Token: 0x0400A023 RID: 40995
				public const string ProvisionConfig = "@ProvisionConfig";
			}
		}

		// Token: 0x02001885 RID: 6277
		public static class GetFolderById
		{
			// Token: 0x0400A024 RID: 40996
			public const string Command = "proc_DeplGetFolderById ";

			// Token: 0x02001886 RID: 6278
			public static class Params
			{
				// Token: 0x0400A025 RID: 40997
				public const string SiteId = "@SiteId";

				// Token: 0x0400A026 RID: 40998
				public const string FolderId = "@FolderId";

				// Token: 0x0400A027 RID: 40999
				public const string ReturnValue = "@ReturnValue";

				// Token: 0x0400A028 RID: 41000
				public const string RestoreRecycleBinItems = "@RestoreRecycleBinItems";
			}

			// Token: 0x02001887 RID: 6279
			public static class Columns
			{
				// Token: 0x0400A029 RID: 41001
				public const int ParentWebId = 0;

				// Token: 0x0400A02A RID: 41002
				public const int Url = 1;
			}
		}

		// Token: 0x02001888 RID: 6280
		public static class ReserveNextAvailableId
		{
			// Token: 0x0400A02B RID: 41003
			public const string Command = "proc_DeplReserveNextAvailableId ";

			// Token: 0x02001889 RID: 6281
			public static class Params
			{
				// Token: 0x0400A02C RID: 41004
				public const string SiteId = "@SiteId";

				// Token: 0x0400A02D RID: 41005
				public const string WebId = "@WebId";

				// Token: 0x0400A02E RID: 41006
				public const string ListId = "@ListId";

				// Token: 0x0400A02F RID: 41007
				public const string ListItemId = "@ListItemId";
			}
		}

		// Token: 0x0200188A RID: 6282
		public static class GetParentWebIdForList
		{
			// Token: 0x0400A030 RID: 41008
			public const string Command = "proc_DeplGetParentWebIdForList ";

			// Token: 0x0200188B RID: 6283
			public static class Params
			{
				// Token: 0x0400A031 RID: 41009
				public const string SiteId = "@SiteId";

				// Token: 0x0400A032 RID: 41010
				public const string ListId = "@ListId";
			}

			// Token: 0x0200188C RID: 6284
			public static class Columns
			{
				// Token: 0x0400A033 RID: 41011
				public const int ParentWebId = 0;
			}
		}

		// Token: 0x0200188D RID: 6285
		public static class GetListItemByDocId
		{
			// Token: 0x0400A034 RID: 41012
			public const string Command = "proc_DeplGetListItemByDocId ";

			// Token: 0x0200188E RID: 6286
			public static class Params
			{
				// Token: 0x0400A035 RID: 41013
				public const string SiteId = "@SiteId";

				// Token: 0x0400A036 RID: 41014
				public const string ListId = "@ListId";

				// Token: 0x0400A037 RID: 41015
				public const string DocId = "@DocId";

				// Token: 0x0400A038 RID: 41016
				public const string ListItemId = "@ListItemId";

				// Token: 0x0400A039 RID: 41017
				public const string IsDeleted = "@IsDeleted";
			}

			// Token: 0x0200188F RID: 6287
			public static class Columns
			{
				// Token: 0x0400A03A RID: 41018
				public const int Id = 0;
			}
		}

		// Token: 0x02001890 RID: 6288
		public static class GetListItemByUrl
		{
			// Token: 0x0400A03B RID: 41019
			public const string Command = "proc_DeplGetListItemByUrl ";

			// Token: 0x02001891 RID: 6289
			public static class Params
			{
				// Token: 0x0400A03C RID: 41020
				public const string SiteId = "@SiteId";

				// Token: 0x0400A03D RID: 41021
				public const string ListId = "@ListId";

				// Token: 0x0400A03E RID: 41022
				public const string DirName = "@DirName";

				// Token: 0x0400A03F RID: 41023
				public const string LeafName = "@LeafName";

				// Token: 0x0400A040 RID: 41024
				public const string ListItemId = "@ListItemId";

				// Token: 0x0400A041 RID: 41025
				public const string IsDeleted = "@IsDeleted";
			}

			// Token: 0x02001892 RID: 6290
			public static class Columns
			{
				// Token: 0x0400A042 RID: 41026
				public const int Id = 0;
			}
		}

		// Token: 0x02001893 RID: 6291
		public static class GetListItemAndReserveId
		{
			// Token: 0x0400A043 RID: 41027
			public const string Command = "proc_DeplGetListItemAndReserveId ";

			// Token: 0x02001894 RID: 6292
			public static class Params
			{
				// Token: 0x0400A044 RID: 41028
				public const string SiteId = "@SiteId";

				// Token: 0x0400A045 RID: 41029
				public const string ListId = "@ListId";

				// Token: 0x0400A046 RID: 41030
				public const string DocId = "@DocId";

				// Token: 0x0400A047 RID: 41031
				public const string ListItemId = "@ListItemId";

				// Token: 0x0400A048 RID: 41032
				public const string DeleteRecycleBinItems = "@DeleteRecycleBinItems";

				// Token: 0x0400A049 RID: 41033
				public const string WantFlags = "@WantFlags";

				// Token: 0x0400A04A RID: 41034
				public const string RequestGuid = "@RequestGuid";

				// Token: 0x0400A04B RID: 41035
				public const string IsListItem = "@IsListItem";

				// Token: 0x0400A04C RID: 41036
				public const string IsDeleted = "@IsDeleted";

				// Token: 0x0400A04D RID: 41037
				public const string WebId = "@WebId";

				// Token: 0x0400A04E RID: 41038
				public const string OriginalListItemId = "@OriginalListItemId";

				// Token: 0x0400A04F RID: 41039
				public const string IsIdTaken = "@IsIdTaken";

				// Token: 0x0400A050 RID: 41040
				public const string ListItemUrl = "@ListItemUrl";

				// Token: 0x0400A051 RID: 41041
				public const string ReturnValue = "@ReturnValue";
			}

			// Token: 0x02001895 RID: 6293
			public static class Columns
			{
				// Token: 0x0400A052 RID: 41042
				public const int Id = 0;
			}
		}

		// Token: 0x02001896 RID: 6294
		public static class GetParentWebIdFromDocUrl
		{
			// Token: 0x0400A053 RID: 41043
			public const string Command = "exec proc_DeplGetParentWebIdFromDocUrl @SiteId, @DocUrl ";

			// Token: 0x02001897 RID: 6295
			public static class Params
			{
				// Token: 0x0400A054 RID: 41044
				public const string SiteId = "@SiteId";

				// Token: 0x0400A055 RID: 41045
				public const string DocUrl = "@DocUrl";
			}

			// Token: 0x02001898 RID: 6296
			public static class Columns
			{
				// Token: 0x0400A056 RID: 41046
				public const int ParentWebId = 0;

				// Token: 0x0400A057 RID: 41047
				public const int ParentListId = 1;
			}
		}

		// Token: 0x02001899 RID: 6297
		public static class GetParentWebIdFromDocId
		{
			// Token: 0x0400A058 RID: 41048
			public const string Command = "proc_DeplGetParentWebIdFromDocId ";

			// Token: 0x0200189A RID: 6298
			public static class Params
			{
				// Token: 0x0400A059 RID: 41049
				public const string SiteId = "@SiteId";

				// Token: 0x0400A05A RID: 41050
				public const string DocId = "@DocId";
			}

			// Token: 0x0200189B RID: 6299
			public static class Columns
			{
				// Token: 0x0400A05B RID: 41051
				public const int ParentWebId = 0;

				// Token: 0x0400A05C RID: 41052
				public const int ParentListId = 1;
			}
		}

		// Token: 0x0200189C RID: 6300
		public static class FileData
		{
			// Token: 0x0400A05D RID: 41053
			public const int WebId = 3;

			// Token: 0x0400A05E RID: 41054
			public const int ListId = 4;

			// Token: 0x0400A05F RID: 41055
			public const int ParentId = 5;

			// Token: 0x0400A060 RID: 41056
			public const int ScopeId = 6;

			// Token: 0x0400A061 RID: 41057
			public const int DocLibRowId = 7;

			// Token: 0x0400A062 RID: 41058
			public const int MetaInfo = 8;

			// Token: 0x0400A063 RID: 41059
			public const int Version = 9;

			// Token: 0x0400A064 RID: 41060
			public const int UIVersion = 10;

			// Token: 0x0400A065 RID: 41061
			public const int IsGhosted = 11;

			// Token: 0x0400A066 RID: 41062
			public const int TimeCreated = 12;

			// Token: 0x0400A067 RID: 41063
			public const int TimeLastModified = 13;

			// Token: 0x0400A068 RID: 41064
			public const int DirName = 14;

			// Token: 0x0400A069 RID: 41065
			public const int LeafName = 15;

			// Token: 0x0400A06A RID: 41066
			public const int SetupPath = 16;

			// Token: 0x0400A06B RID: 41067
			public const int SetupPathUser = 17;

			// Token: 0x0400A06C RID: 41068
			public const int SetupPathVersion = 18;

			// Token: 0x0400A06D RID: 41069
			public const int CheckinComment = 19;

			// Token: 0x0400A06E RID: 41070
			public const int AuditFlags = 20;

			// Token: 0x0400A06F RID: 41071
			public const int InheritAuditFlags = 21;

			// Token: 0x0400A070 RID: 41072
			public const int Level = 22;

			// Token: 0x0400A071 RID: 41073
			public const int HasStream = 23;

			// Token: 0x0400A072 RID: 41074
			public const int Size = 24;

			// Token: 0x0400A073 RID: 41075
			public const int Acl = 25;

			// Token: 0x0400A074 RID: 41076
			public const int IsSubImage = 26;

			// Token: 0x0400A075 RID: 41077
			public const int DocFlags = 27;

			// Token: 0x0400A076 RID: 41078
			public const int ComplianceTag = 28;

			// Token: 0x0400A077 RID: 41079
			public const int ComplianceFlags = 29;

			// Token: 0x0400A078 RID: 41080
			public const int ComplianceTagUserId = 30;

			// Token: 0x0400A079 RID: 41081
			public const int ComplianceTagWrittenTime = 31;

			// Token: 0x0400A07A RID: 41082
			public const string FileDocsRelation = "FileDocsRelation";

			// Token: 0x0400A07B RID: 41083
			public const string FileVersionRelation = "FileVersionRelation";

			// Token: 0x0400A07C RID: 41084
			public const string WebPartRelation = "WebPartRelation";

			// Token: 0x0400A07D RID: 41085
			public const string PersonalizationsRelation = "PersonalizationsRelation";

			// Token: 0x0400A07E RID: 41086
			public const string FileLinksRelation = "FileLinksRelation";

			// Token: 0x0400A07F RID: 41087
			public const string WebPartVersionRelation = "WebPartVersionRelation";

			// Token: 0x0400A080 RID: 41088
			public const string FileVersionEventsRelation = "FileVersionEventsRelation";

			// Token: 0x0200189D RID: 6301
			public static class DocsTable
			{
				// Token: 0x0400A081 RID: 41089
				public const int TableIndex = 1;

				// Token: 0x0400A082 RID: 41090
				public const string TableName = "DocsTable";

				// Token: 0x0400A083 RID: 41091
				public const int Id = 0;

				// Token: 0x0400A084 RID: 41092
				public const int Version = 1;

				// Token: 0x0400A085 RID: 41093
				public const int TimeCreated = 2;

				// Token: 0x0400A086 RID: 41094
				public const int TimeLastModified = 3;

				// Token: 0x0400A087 RID: 41095
				public const int DocFlags = 4;

				// Token: 0x0400A088 RID: 41096
				public const int MetaInfo = 5;

				// Token: 0x0400A089 RID: 41097
				public const int CheckinComment = 6;

				// Token: 0x0400A08A RID: 41098
				public const int Level = 7;

				// Token: 0x0400A08B RID: 41099
				public const int SetupPath = 8;

				// Token: 0x0400A08C RID: 41100
				public const int SetupPathUser = 9;

				// Token: 0x0400A08D RID: 41101
				public const int SetupPathVersion = 10;

				// Token: 0x0400A08E RID: 41102
				public const int HasStream = 11;

				// Token: 0x0400A08F RID: 41103
				public const int ListId = 12;

				// Token: 0x0400A090 RID: 41104
				public const int Size = 13;

				// Token: 0x0400A091 RID: 41105
				public const int ColumnCount = 14;
			}

			// Token: 0x0200189E RID: 6302
			public static class WebPart
			{
				// Token: 0x0400A092 RID: 41106
				public const int TableIndex = 3;
			}

			// Token: 0x0200189F RID: 6303
			public static class Personalizations
			{
				// Token: 0x0400A093 RID: 41107
				public const int TableIndex = 4;

				// Token: 0x0400A094 RID: 41108
				public const string TableName = "Personalizations";

				// Token: 0x0400A095 RID: 41109
				public const int WebPartId = 0;

				// Token: 0x0400A096 RID: 41110
				public const int DocId = 1;

				// Token: 0x0400A097 RID: 41111
				public const int UserId = 2;

				// Token: 0x0400A098 RID: 41112
				public const int PartOrder = 3;

				// Token: 0x0400A099 RID: 41113
				public const int ZoneId = 4;

				// Token: 0x0400A09A RID: 41114
				public const int IsIncluded = 5;

				// Token: 0x0400A09B RID: 41115
				public const int FrameState = 6;

				// Token: 0x0400A09C RID: 41116
				public const int UserProperties = 7;
			}

			// Token: 0x020018A0 RID: 6304
			public static class FileVersions
			{
				// Token: 0x0400A09D RID: 41117
				public const int TableIndex = 2;

				// Token: 0x0400A09E RID: 41118
				public const string TableName = "FileVersions";

				// Token: 0x0400A09F RID: 41119
				public const int Id = 0;

				// Token: 0x0400A0A0 RID: 41120
				public const int Version = 1;

				// Token: 0x0400A0A1 RID: 41121
				public const int TimeCreated = 2;

				// Token: 0x0400A0A2 RID: 41122
				public const int DocFlags = 3;

				// Token: 0x0400A0A3 RID: 41123
				public const int MetaInfo = 4;

				// Token: 0x0400A0A4 RID: 41124
				public const int CheckinComment = 5;

				// Token: 0x0400A0A5 RID: 41125
				public const int HasStream = 6;

				// Token: 0x0400A0A6 RID: 41126
				public const int Size = 7;

				// Token: 0x0400A0A7 RID: 41127
				public const int ColumnCount = 8;
			}

			// Token: 0x020018A1 RID: 6305
			public static class LinksTable
			{
				// Token: 0x0400A0A8 RID: 41128
				public const int TableIndex = 5;

				// Token: 0x0400A0A9 RID: 41129
				public const string TableName = "LinksTable";

				// Token: 0x0400A0AA RID: 41130
				public const int Id = 0;

				// Token: 0x0400A0AB RID: 41131
				public const int TargetId = 1;

				// Token: 0x0400A0AC RID: 41132
				public const int TargetUrl = 2;

				// Token: 0x0400A0AD RID: 41133
				public const int WebPartId = 3;

				// Token: 0x0400A0AE RID: 41134
				public const int LinkNumber = 4;

				// Token: 0x0400A0AF RID: 41135
				public const int Type = 5;

				// Token: 0x0400A0B0 RID: 41136
				public const int Security = 6;

				// Token: 0x0400A0B1 RID: 41137
				public const int Dynamic = 7;

				// Token: 0x0400A0B2 RID: 41138
				public const int ServerRel = 8;

				// Token: 0x0400A0B3 RID: 41139
				public const int Level = 9;

				// Token: 0x0400A0B4 RID: 41140
				public const int Search = 10;

				// Token: 0x0400A0B5 RID: 41141
				public const int ColumnCount = 11;
			}

			// Token: 0x020018A2 RID: 6306
			public static class WebPartVersion
			{
				// Token: 0x0400A0B6 RID: 41142
				public const int TableIndex = 6;
			}

			// Token: 0x020018A3 RID: 6307
			public static class FileVersionEvents
			{
				// Token: 0x0400A0B7 RID: 41143
				public const int TableIndex = 7;

				// Token: 0x0400A0B8 RID: 41144
				public const string TableName = "DocVersionEvents";

				// Token: 0x0400A0B9 RID: 41145
				public const int DocId = 0;

				// Token: 0x0400A0BA RID: 41146
				public const int UIVersion = 1;

				// Token: 0x0400A0BB RID: 41147
				public const int Id = 2;

				// Token: 0x0400A0BC RID: 41148
				public const int Type = 3;

				// Token: 0x0400A0BD RID: 41149
				public const int Time = 4;

				// Token: 0x0400A0BE RID: 41150
				public const int UserId = 5;

				// Token: 0x0400A0BF RID: 41151
				public const int Level = 6;
			}
		}

		// Token: 0x020018A4 RID: 6308
		public static class GetLookupItemData
		{
			// Token: 0x0400A0C0 RID: 41152
			public const string CreateLookupItemsTable = "create table #LookupItems( Id int not null,ListId uniqueidentifier ,constraint LookupItems_{0}_ID_PK primary key (Id, ListId) ) ";

			// Token: 0x0400A0C1 RID: 41153
			public const string InsertCommand = "INSERT INTO #LookupItems VALUES ({0}, '{1}'); ";

			// Token: 0x0400A0C2 RID: 41154
			public const string SelectCommand = "proc_DeplGetLookupItemData ";

			// Token: 0x0400A0C3 RID: 41155
			public const string DeleteCommand = "DROP TABLE #LookupItems";

			// Token: 0x020018A5 RID: 6309
			public static class Params
			{
				// Token: 0x0400A0C4 RID: 41156
				public const string SiteId = "@SiteId";

				// Token: 0x0400A0C5 RID: 41157
				public const string ListId = "@ListId";
			}

			// Token: 0x020018A6 RID: 6310
			public static class Columns
			{
				// Token: 0x0400A0C6 RID: 41158
				public const int Id = 0;

				// Token: 0x0400A0C7 RID: 41159
				public const int DocId = 1;

				// Token: 0x0400A0C8 RID: 41160
				public const int Url = 2;

				// Token: 0x0400A0C9 RID: 41161
				public const int Included = 3;
			}
		}
	}
}
