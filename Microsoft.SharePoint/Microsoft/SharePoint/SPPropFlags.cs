using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020001AE RID: 430
	internal static class SPPropFlags
	{
		// Token: 0x04000D33 RID: 3379
		public const long V_WEBS_TEMPLATE_NEWWEB = 0L;

		// Token: 0x04000D34 RID: 3380
		public const long V_WEBS_CONFIG_NEWWEB = -1L;

		// Token: 0x04000D35 RID: 3381
		public const long V_WEBS_CONFIG_DEFAULT = 0L;

		// Token: 0x04000D36 RID: 3382
		public const long V_WEBS_CONFIG_BLANK = 1L;

		// Token: 0x04000D37 RID: 3383
		public const long V_WEBS_PENDINGVISUALUPGRADE = 128L;

		// Token: 0x04000D38 RID: 3384
		public const long V_WEBS_TEMPLATEMYSITE = 21L;

		// Token: 0x04000D39 RID: 3385
		public const long V_WEBS_TEMPLATEGROUP = 64L;

		// Token: 0x04000D3A RID: 3386
		public const long V_WEBS_TEMPLATEMYSITE_HOST = 54L;

		// Token: 0x04000D3B RID: 3387
		public const long DF_NONE = 0L;

		// Token: 0x04000D3C RID: 3388
		public const long DF_DYNAMIC = 1L;

		// Token: 0x04000D3D RID: 3389
		public const long DF_SUBIMAGE = 2L;

		// Token: 0x04000D3E RID: 3390
		public const long DF_CANBEPARSED = 4L;

		// Token: 0x04000D3F RID: 3391
		public const long DF_CANHAVELINKS = 8L;

		// Token: 0x04000D40 RID: 3392
		public const long DF_NEEDSPRIVATEFIXUP = 16L;

		// Token: 0x04000D41 RID: 3393
		public const long DF_LTCHECKOUT = 32L;

		// Token: 0x04000D42 RID: 3394
		public const long DF_CONTENTUNGHOSTED = 64L;

		// Token: 0x04000D43 RID: 3395
		public const long DF_DEFAULTTOPERSONAL = 128L;

		// Token: 0x04000D44 RID: 3396
		public const long DF_CANHAVESTREAM = 256L;

		// Token: 0x04000D45 RID: 3397
		public const long DF_LTCHECKOUTTOLOCAL = 512L;

		// Token: 0x04000D46 RID: 3398
		public const long DF_ONCEWASDTPARENT = 1024L;

		// Token: 0x04000D47 RID: 3399
		public const long DF_NAMESPACEFORLISTITEM = 2048L;

		// Token: 0x04000D48 RID: 3400
		public const long DF_HASEXPENSIVEBACKLINKS = 4096L;

		// Token: 0x04000D49 RID: 3401
		public const long DF_HASCONTENTTYPEORDER = 8192L;

		// Token: 0x04000D4A RID: 3402
		public const long DF_CAN_UNGHOST_ON_UNDIRTY = 16384L;

		// Token: 0x04000D4B RID: 3403
		public const long DF_ATTEMPTCHECKINONUPDATE = 32768L;

		// Token: 0x04000D4C RID: 3404
		public const long DF_SHARED_LOCK = 131072L;

		// Token: 0x04000D4D RID: 3405
		public const long DF_ISWEBWELCOMEPAGE = 262144L;

		// Token: 0x04000D4E RID: 3406
		public const long DF_ISPRIVATELISTEXEMPTFILE = 524288L;

		// Token: 0x04000D4F RID: 3407
		public const long DF_BITSSTUBFILE = 1048576L;

		// Token: 0x04000D50 RID: 3408
		public const long DF_PRESERVEASVERSION = 2097152L;

		// Token: 0x04000D51 RID: 3409
		public const long DF_USERIRMENABLEDONFILE = 4194304L;

		// Token: 0x04000D52 RID: 3410
		public const long DF_DLPIRMENABLEDONFILE = 8388608L;

		// Token: 0x04000D53 RID: 3411
		public const long DF_NOEXECUTE = 16777216L;

		// Token: 0x04000D54 RID: 3412
		public const long V_DEL_RECURSING = 1L;

		// Token: 0x04000D55 RID: 3413
		public const long V_DEL_FORCEDELETE = 2L;

		// Token: 0x04000D56 RID: 3414
		public const long V_DEL_DELETESITE = 4L;

		// Token: 0x04000D57 RID: 3415
		public const long V_DEL_ORPHANDELETE = 8L;

		// Token: 0x04000D58 RID: 3416
		public const long V_DEL_CHECKTAGPOLICY = 16L;

		// Token: 0x04000D59 RID: 3417
		public const long VDUPD_PURGE_OLD_DATA = 1L;

		// Token: 0x04000D5A RID: 3418
		public const long VDUPD_ADD_WORKITEM_UPDATEDOCUMENT = 2L;

		// Token: 0x04000D5B RID: 3419
		public const long VFILEPOSTPROCESS_SOURCE_ADDDOCUMENT = 1L;

		// Token: 0x04000D5C RID: 3420
		public const long VFILEPOSTPROCESS_SOURCE_UPDDOCUMENT = 2L;

		// Token: 0x04000D5D RID: 3421
		public const long VFILEPOSTPROCESS_SOURCE_CHECKOUTDOCUMENT = 3L;

		// Token: 0x04000D5E RID: 3422
		public const long VFILEPOSTPROCESS_SOURCE_RESTORE = 4L;

		// Token: 0x04000D5F RID: 3423
		public const long VFILEPOSTPROCESS_SOURCE_RENAME = 5L;

		// Token: 0x04000D60 RID: 3424
		public const long VFILEPOSTPROCESS_SOURCE_COPY = 6L;

		// Token: 0x04000D61 RID: 3425
		public const long VFILEPOSTPROCESS_SOURCE_ONDEMANDFORUNIFIEDAPPS = 7L;

		// Token: 0x04000D62 RID: 3426
		public const long VLVUP_ADD_PERSONAL_LIST_VIEW = 1L;

		// Token: 0x04000D63 RID: 3427
		public const long VLVUP_ADD_PERSONAL_SMARTPAGE_VIEW = 2L;

		// Token: 0x04000D64 RID: 3428
		public const long VLVUP_ADD_SHARED_LIST_VIEW = 4L;

		// Token: 0x04000D65 RID: 3429
		public const long VLVUP_ADD_SHARED_SMARTPAGE_VIEW = 8L;

		// Token: 0x04000D66 RID: 3430
		public const long VLVUP_EDIT_PERSONAL_LIST_VIEW = 16L;

		// Token: 0x04000D67 RID: 3431
		public const long VLVUP_EDIT_PERSONAL_SMARTPAGE_VIEW = 32L;

		// Token: 0x04000D68 RID: 3432
		public const long VLVUP_EDIT_SHARED_LIST_VIEW = 64L;

		// Token: 0x04000D69 RID: 3433
		public const long VLVUP_EDIT_SHARED_SMARTPAGE_VIEW = 128L;

		// Token: 0x04000D6A RID: 3434
		public const long V_DOCSTORE_FILE_TYPE = 0L;

		// Token: 0x04000D6B RID: 3435
		public const long V_DOCSTORE_DIR_TYPE = 1L;

		// Token: 0x04000D6C RID: 3436
		public const long V_DOCSTORE_WEB_TYPE = 2L;

		// Token: 0x04000D6D RID: 3437
		public const long V_DOCSTORE_BACKLINK_TYPE = 128L;

		// Token: 0x04000D6E RID: 3438
		public const long VPUTDOC_NONE = 0L;

		// Token: 0x04000D6F RID: 3439
		public const long VPUTDOC_EDIT = 1L;

		// Token: 0x04000D70 RID: 3440
		public const long VPUTDOC_OVERWRITE = 2L;

		// Token: 0x04000D71 RID: 3441
		public const long VPUTDOC_FAILIFREQUIREDCKOUT = 4L;

		// Token: 0x04000D72 RID: 3442
		public const long VPUTDOC_KEEPCHECKEDOUT = 8L;

		// Token: 0x04000D73 RID: 3443
		public const long VPUTDOC_CREATEDIR = 16L;

		// Token: 0x04000D74 RID: 3444
		public const long VPUTDOC_CHECKIN = 32L;

		// Token: 0x04000D75 RID: 3445
		public const long VPUTDOC_DISCARDSTREAMCHANGES = 64L;

		// Token: 0x04000D76 RID: 3446
		public const long VPUTDOC_THICKET = 128L;

		// Token: 0x04000D77 RID: 3447
		public const long VPUTDOC_LISTTHICKETS = 256L;

		// Token: 0x04000D78 RID: 3448
		public const long VPUTDOC_IGNOREPERM = 512L;

		// Token: 0x04000D79 RID: 3449
		public const long VPUTDOC_DEMOTE = 1024L;

		// Token: 0x04000D7A RID: 3450
		public const long VPUTDOC_ATTACHMENTSOP = 2048L;

		// Token: 0x04000D7B RID: 3451
		public const long VPUTDOC_FORCEVERSIONFORLOCK = 4096L;

		// Token: 0x04000D7C RID: 3452
		public const long VPUTDOC_MIGRATIONSEMANTICS = 8192L;

		// Token: 0x04000D7D RID: 3453
		public const long VPUTDOC_FORCEVERSIONS = 16384L;

		// Token: 0x04000D7E RID: 3454
		public const long VPUTDOC_APPLYTHEMESEMANTICS = 32768L;

		// Token: 0x04000D7F RID: 3455
		public const long VPUTDOC_PUBLISH = 65536L;

		// Token: 0x04000D80 RID: 3456
		public const long VPUTDOC_UPDATENOVERSION = 131072L;

		// Token: 0x04000D81 RID: 3457
		public const long VPUTDOC_UNPUBLISH = 262144L;

		// Token: 0x04000D82 RID: 3458
		public const long VPUTDOC_MANIFESTEMANTICS = 524288L;

		// Token: 0x04000D83 RID: 3459
		public const long VPUTDOC_SYSTEMUPDATE = 1048576L;

		// Token: 0x04000D84 RID: 3460
		public const long VPUTDOC_CHECKREQUIREDFIELDS = 2097152L;

		// Token: 0x04000D85 RID: 3461
		public const long VPUTDOC_ALWAYSRETURNCONTAININGLIST = 4194304L;

		// Token: 0x04000D86 RID: 3462
		public const long VPUTDOC_PRESERVEITEMVERSION = 8388608L;

		// Token: 0x04000D87 RID: 3463
		public const long VPUTDOC_AUTOCHECKIN = 16777216L;

		// Token: 0x04000D88 RID: 3464
		public const long VPUTDOC_KEEPCHECKEDOUTTOLOCAL = 33554432L;

		// Token: 0x04000D89 RID: 3465
		public const long VPUTDOC_DONTNEEDLINKSAFTERSAVE = 67108864L;

		// Token: 0x04000D8A RID: 3466
		public const long VPUTDOC_CHECKETAG = 134217728L;

		// Token: 0x04000D8B RID: 3467
		public const long VPUTDOC_AUTOCHECKOUTONINVALIDDATA = 268435456L;

		// Token: 0x04000D8C RID: 3468
		public const long VPUTDOC_SYNCUPDATE = 536870912L;

		// Token: 0x04000D8D RID: 3469
		public const long VPUTDOC_UPDATETHUMBNAILDEPENDENCY = 1073741824L;

		// Token: 0x04000D8E RID: 3470
		public const long VPUTDOC_SAFEWEBFILEUPDATE = 2147483648L;

		// Token: 0x04000D8F RID: 3471
		public const long VPUTDOC_BACKGROUNDSAVE = 4294967296L;

		// Token: 0x04000D90 RID: 3472
		public const long VPUTDOC_BYPASSMAXFILECHECK = 8589934592L;

		// Token: 0x04000D91 RID: 3473
		public const long VPUTDOC_BYPASSQUOTACHECK = 17179869184L;

		// Token: 0x04000D92 RID: 3474
		public const long VPUTDOC_BYPASSVIRUSSCAN = 34359738368L;

		// Token: 0x04000D93 RID: 3475
		public const long VPUTDOC_RECALCULATEHASH = 68719476736L;

		// Token: 0x04000D94 RID: 3476
		public const long VPUTDOC_PERSISTBITSINFO = 137438953472L;

		// Token: 0x04000D95 RID: 3477
		public const long VPUTDOC_USETIMELASTMODIFIED = 274877906944L;

		// Token: 0x04000D96 RID: 3478
		public const long VPUTDOC_USETIMECREATED = 549755813888L;

		// Token: 0x04000D97 RID: 3479
		public const long VPUTDOC_FORCEREQUIREDCHECKOUT = 1099511627776L;

		// Token: 0x04000D98 RID: 3480
		public const long VPUTDOC_IGNORECOMPLIANCESETTING = 2199023255552L;

		// Token: 0x04000D99 RID: 3481
		public const long VPUTDOC_ALLOWPOUNDPERCENTINPATH = 4398046511104L;

		// Token: 0x04000D9A RID: 3482
		public const long VPUTDOC_FAILIFFILEEXISTS = 70368744177664L;

		// Token: 0x04000D9B RID: 3483
		public const long VPUTWEBPROP_NONE = 0L;

		// Token: 0x04000D9C RID: 3484
		public const long VPUTWEBPROP_BYPASSQUOTACHECK = 1L;

		// Token: 0x04000D9D RID: 3485
		public const long VRENAMEDOC_NONE = 0L;

		// Token: 0x04000D9E RID: 3486
		public const long VRENAMEDOC_NOCHANGEALL = 1L;

		// Token: 0x04000D9F RID: 3487
		public const long VRENAMEDOC_CREATEDIR = 2L;

		// Token: 0x04000DA0 RID: 3488
		public const long VRENAMEDOC_FINDBACKLINKS = 4L;

		// Token: 0x04000DA1 RID: 3489
		public const long VRENAMEDOC_LISTTHICKETS = 8L;

		// Token: 0x04000DA2 RID: 3490
		public const long VRENAMEDOC_PATCHPREFIX = 16L;

		// Token: 0x04000DA3 RID: 3491
		public const long VRENAMEDOC_RENAMEWEB = 32L;

		// Token: 0x04000DA4 RID: 3492
		public const long VRENAMEDOC_CANBEPARSED = 64L;

		// Token: 0x04000DA5 RID: 3493
		public const long VRENAMEDOC_CANHAVELINKS = 128L;

		// Token: 0x04000DA6 RID: 3494
		public const long VRENAMEDOC_RENAMEWEBDIR = 256L;

		// Token: 0x04000DA7 RID: 3495
		public const long VRENAMEDOC_ALLOWFORMSOP = 512L;

		// Token: 0x04000DA8 RID: 3496
		public const long VRENAMEDOC_CANVIEWDRAFT = 1024L;

		// Token: 0x04000DA9 RID: 3497
		public const long VRENAMEDOC_ALLOWBROKENTHICKETS = 2048L;

		// Token: 0x04000DAA RID: 3498
		public const long VRENAMEDOC_REQUIREWEBFILEPERM = 4096L;

		// Token: 0x04000DAB RID: 3499
		public const long VRENAMEDOC_OVERWRITEIFNEWER = 8192L;

		// Token: 0x04000DAC RID: 3500
		public const long VRENAMEDOC_OVERRIDEAPPROVEPERM = 16384L;

		// Token: 0x04000DAD RID: 3501
		public const long VRENAMEDOC_REQUIREXSNFILEPERM = 32768L;

		// Token: 0x04000DAE RID: 3502
		public const long VRENAMEDOC_SENDALERTS = 65536L;

		// Token: 0x04000DAF RID: 3503
		public const long VRENAMEDOC_VALIDATEROWID = 131072L;

		// Token: 0x04000DB0 RID: 3504
		public const long VRENAMEDOC_LONGLEAFNAMES256 = 262144L;

		// Token: 0x04000DB1 RID: 3505
		public const long VRENAMEDOC_RECYCLEONOVERWRITE = 524288L;

		// Token: 0x04000DB2 RID: 3506
		public const long VRENAMEDOC_NOEXECUTEUPDATE = 1048576L;

		// Token: 0x04000DB3 RID: 3507
		public const long VRENAMEDOC_LONGFILENAMES400 = 2097152L;

		// Token: 0x04000DB4 RID: 3508
		public const long VRENAMEDOC_ALLOWWWPTONOEXECUTE = 4194304L;

		// Token: 0x04000DB5 RID: 3509
		public const long VRENAMEDOC_INCLUDEVERSIONS = 8388608L;

		// Token: 0x04000DB6 RID: 3510
		public const long VRENAMEDOC_BYPASSLOCKCHECK = 16777216L;

		// Token: 0x04000DB7 RID: 3511
		public const long VRENAMEDOC_NORECYCLEONOVERWRITE = 33554432L;

		// Token: 0x04000DB8 RID: 3512
		public const long V_SF_WRITELOCK = 1L;

		// Token: 0x04000DB9 RID: 3513
		public const long V_SF_READLOCK = 2L;

		// Token: 0x04000DBA RID: 3514
		public const long V_SF_FOUNDATIONLOCK = 4L;

		// Token: 0x04000DBB RID: 3515
		public const long V_SF_DISKLOCK = 8L;

		// Token: 0x04000DBC RID: 3516
		public const long V_SF_BWLOCK = 16L;

		// Token: 0x04000DBD RID: 3517
		public const long V_SF_NONPAYMENTLOCK = 32L;

		// Token: 0x04000DBE RID: 3518
		public const long V_SF_VIOLATIONLOCK = 64L;

		// Token: 0x04000DBF RID: 3519
		public const long V_SF_DISKLOCKMSGSENT = 128L;

		// Token: 0x04000DC0 RID: 3520
		public const long V_SF_BWLOCKMSGSENT = 256L;

		// Token: 0x04000DC1 RID: 3521
		public const long V_SF_USERLOCKMSGSENT = 512L;

		// Token: 0x04000DC2 RID: 3522
		public const long V_SF_DISKWARNINGSENT = 1024L;

		// Token: 0x04000DC3 RID: 3523
		public const long V_SF_BWWARNINGSENT = 2048L;

		// Token: 0x04000DC4 RID: 3524
		public const long V_SF_LARGESITE = 4096L;

		// Token: 0x04000DC5 RID: 3525
		public const long V_SF_MAYHAVESITEALERTS = 32768L;

		// Token: 0x04000DC6 RID: 3526
		public const long V_SF_TRIMAUDITLOG = 65536L;

		// Token: 0x04000DC7 RID: 3527
		public const long V_SF_READONLYLOCK = 131072L;

		// Token: 0x04000DC8 RID: 3528
		public const long V_SF_PRESCANNED = 262144L;

		// Token: 0x04000DC9 RID: 3529
		public const long V_SF_USERACCOUNTRESTRICTION = 524288L;

		// Token: 0x04000DCA RID: 3530
		public const long V_SF_USERSOLUTIONACTIVATED = 1048576L;

		// Token: 0x04000DCB RID: 3531
		public const long V_SF_RESOURCEWARNSENT = 2097152L;

		// Token: 0x04000DCC RID: 3532
		public const long V_SF_RESOURCEMAXSENT = 4194304L;

		// Token: 0x04000DCD RID: 3533
		public const long V_SF_RESOURCEMAXLOCK = 8388608L;

		// Token: 0x04000DCE RID: 3534
		public const long V_SF_HASSITESCOPEDUSERCUSTOMACTIONS = 16777216L;

		// Token: 0x04000DCF RID: 3535
		public const long V_SF_UIVERSIONCONFIGURATIONENABLED = 33554432L;

		// Token: 0x04000DD0 RID: 3536
		public const long V_SF_SHAREBYLINKENABLED = 67108864L;

		// Token: 0x04000DD1 RID: 3537
		public const long V_SF_USERDEFINEDWORKFLOWSDISABLED = 268435456L;

		// Token: 0x04000DD2 RID: 3538
		public const long V_SF_HTTPSHOSTHEADERSITEURLSCHEME = 536870912L;

		// Token: 0x04000DD3 RID: 3539
		public const long V_SF_UNUSED = 1073741824L;

		// Token: 0x04000DD4 RID: 3540
		public const long V_SF_SHAREBYEMAILENABLED = 2147483648L;

		// Token: 0x04000DD5 RID: 3541
		public const long V_LIFECYCLE_FLAGS_UPGRADING = 4L;

		// Token: 0x04000DD6 RID: 3542
		public const long V_LIFECYCLE_FLAGS_MAINTENANCEMODE = 32L;

		// Token: 0x04000DD7 RID: 3543
		public const long V_LIFECYCLE_FLAGS_ARCHIVED = 64L;

		// Token: 0x04000DD8 RID: 3544
		public const long V_LIFECYCLE_FLAGS_DATABASEREADONLY = 128L;

		// Token: 0x04000DD9 RID: 3545
		public const long V_LIFECYCLE_FLAGS_HIDESTATUSBAR = 256L;

		// Token: 0x04000DDA RID: 3546
		public const long V_LIFECYCLE_FLAGS_SITEREADONLY = 512L;

		// Token: 0x04000DDB RID: 3547
		public const long V_LIFECYCLE_FLAGS_NEEDSB2BUPGRADE = 1024L;

		// Token: 0x04000DDC RID: 3548
		public const long V_LIFECYCLE_FLAGS_QUEUEDFORUPGRADE = 2048L;

		// Token: 0x04000DDD RID: 3549
		public const long V_LIFECYCLE_FLAGS_SCHEDULEDFORUPGRADE = 4096L;

		// Token: 0x04000DDE RID: 3550
		public const long V_SF2_MEMBERSCOPERULEAPPLIED = 1L;

		// Token: 0x04000DDF RID: 3551
		public const long V_SF2_ALLOWGUESTUSERSIGNIN = 2L;

		// Token: 0x04000DE0 RID: 3552
		public const long V_SF2_ASYNCFEATUREACTIVATIONPENDING = 4L;

		// Token: 0x04000DE1 RID: 3553
		public const long V_SF2_THICKETSUPPORTDISABLED = 8L;

		// Token: 0x04000DE2 RID: 3554
		public const long V_SF2_TAGHELPPOLICYENABLED = 16L;

		// Token: 0x04000DE3 RID: 3555
		public const long V_SF2_RESTRICTEDDOMAINENABLED = 32L;

		// Token: 0x04000DE4 RID: 3556
		public const long V_SF2_RESTRICTTOREGIONSET = 64L;

		// Token: 0x04000DE5 RID: 3557
		public const long V_SF2_RESTRICTTOREGION = 128L;

		// Token: 0x04000DE6 RID: 3558
		public const long V_SF2_PRIVATEGROUPSET = 256L;

		// Token: 0x04000DE7 RID: 3559
		public const long V_SF2_PRIVATEGROUP = 512L;

		// Token: 0x04000DE8 RID: 3560
		public const long V_SF2_DISABLEAPPVIEWS = 1024L;

		// Token: 0x04000DE9 RID: 3561
		public const long V_SF2_DISABLEFLOWS = 2048L;

		// Token: 0x04000DEA RID: 3562
		public const long V_SF2_CONTENTTYPESANDFIELDACTIVATIONPENDING = 4096L;

		// Token: 0x04000DEB RID: 3563
		public const long V_SF2_ShowPeoplePickerSuggestionsForGuestUsers = 8192L;

		// Token: 0x04000DEC RID: 3564
		public const long V_SF2_BlockDownloadOfViewableFilesOnUnmanagedDevices = 16384L;

		// Token: 0x04000DED RID: 3565
		public const long V_SF2_BlockDownloadOfAllFilesOnUnmanagedDevices = 32768L;

		// Token: 0x04000DEE RID: 3566
		public const long V_SF2_CommentsOnSitePagesDisabled = 65536L;

		// Token: 0x04000DEF RID: 3567
		public const long V_SF2_HIGHWRITEVOLUME = 131072L;

		// Token: 0x04000DF0 RID: 3568
		public const long V_SF2_RequireMFA = 262144L;

		// Token: 0x04000DF1 RID: 3569
		public const long V_SF2_ViewOnlyForBlockDownloadPolicy = 524288L;

		// Token: 0x04000DF2 RID: 3570
		public const long V_SF2_BlockAccessFromUnmanagedDevices = 1048576L;

		// Token: 0x04000DF3 RID: 3571
		public const long V_SF2_SOCIALBARONSITEPAGESDISABLED = 2097152L;

		// Token: 0x04000DF4 RID: 3572
		public const long V_SF2_BLOCKCLIENTSIDEPREVIEWERSONUNMANAGEDDEVICES = 4194304L;

		// Token: 0x04000DF5 RID: 3573
		public const long V_SUBSETTING_FLAGS_TAGPOLICYENABLED = 32768L;

		// Token: 0x04000DF6 RID: 3574
		public const long V_COMPLIANCE_FLAGS_TAGPOLICYHOLD = 1L;

		// Token: 0x04000DF7 RID: 3575
		public const long V_COMPLIANCE_FLAGS_TAGPOLICYEXPLICIT = 2L;

		// Token: 0x04000DF8 RID: 3576
		public const long V_COMPLIANCE_FLAGS_TAGPOLICYRECORD = 4L;

		// Token: 0x04000DF9 RID: 3577
		public const long V_COMPLIANCE_FLAGS_INHERITFROMFOLDER = 64L;

		// Token: 0x04000DFA RID: 3578
		public const long VIEWFLAG_NONE = 0L;

		// Token: 0x04000DFB RID: 3579
		public const long VIEWFLAG_HTML = 1L;

		// Token: 0x04000DFC RID: 3580
		public const long VIEWFLAG_FPMODIFIED = 2L;

		// Token: 0x04000DFD RID: 3581
		public const long VIEWFLAG_TABULARVIEW = 4L;

		// Token: 0x04000DFE RID: 3582
		public const long VIEWFLAG_HIDDEN = 8L;

		// Token: 0x04000DFF RID: 3583
		public const long VIEWFLAG_LOCKWEB = 16L;

		// Token: 0x04000E00 RID: 3584
		public const long VIEWFLAG_READONLY = 32L;

		// Token: 0x04000E01 RID: 3585
		public const long VIEWFLAG_FAILIFEMPTY = 64L;

		// Token: 0x04000E02 RID: 3586
		public const long VIEWFLAG_FREEFORM = 128L;

		// Token: 0x04000E03 RID: 3587
		public const long VIEWFLAG_FILEDIALOG = 256L;

		// Token: 0x04000E04 RID: 3588
		public const long VIEWFLAG_FILEDIALOGTEMPLATES = 512L;

		// Token: 0x04000E05 RID: 3589
		public const long VIEWFLAG_AGGREGATIONVIEW = 1024L;

		// Token: 0x04000E06 RID: 3590
		public const long VIEWFLAG_GRID = 2048L;

		// Token: 0x04000E07 RID: 3591
		public const long VIEWFLAG_RECURSIVE = 4096L;

		// Token: 0x04000E08 RID: 3592
		public const long VIEWFLAG_RECURRENCE_RS = 8192L;

		// Token: 0x04000E09 RID: 3593
		public const long VIEWFLAG_MODTYPECONTRIBUTOR = 16384L;

		// Token: 0x04000E0A RID: 3594
		public const long VIEWFLAG_MODTYPEMODERATOR = 32768L;

		// Token: 0x04000E0B RID: 3595
		public const long VIEWFLAG_THREADED = 65536L;

		// Token: 0x04000E0C RID: 3596
		public const long VIEWFLAG_CHART = 131072L;

		// Token: 0x04000E0D RID: 3597
		public const long VIEWFLAG_PERSONAL = 262144L;

		// Token: 0x04000E0E RID: 3598
		public const long VIEWFLAG_CALENDAR = 524288L;

		// Token: 0x04000E0F RID: 3599
		public const long VIEWFLAG_DEFAULT = 1048576L;

		// Token: 0x04000E10 RID: 3600
		public const long VIEWFLAG_FILESONLY = 2097152L;

		// Token: 0x04000E11 RID: 3601
		public const long VIEWFLAG_ORDERED = 4194304L;

		// Token: 0x04000E12 RID: 3602
		public const long VIEWFLAG_MOBILE = 8388608L;

		// Token: 0x04000E13 RID: 3603
		public const long VIEWFLAG_MOBILEDEFAULT = 16777216L;

		// Token: 0x04000E14 RID: 3604
		public const long VIEWFLAG_HISTORY = 33554432L;

		// Token: 0x04000E15 RID: 3605
		public const long VIEWFLAG_GANTT = 67108864L;

		// Token: 0x04000E16 RID: 3606
		public const long VIEWFLAG_INCLUDEROOTFOLDER = 134217728L;

		// Token: 0x04000E17 RID: 3607
		public const long VIEWFLAG_CONTENTTYPEDEFAULT = 268435456L;

		// Token: 0x04000E18 RID: 3608
		public const long VIEWFLAG_MODTYPEHIDEUNAPPROVED = 536870912L;

		// Token: 0x04000E19 RID: 3609
		public const long VIEWFLAG_REQUIRESCLIENT = 1073741824L;

		// Token: 0x04000E1A RID: 3610
		public const long VIEWFLAG_UNKNOWN = 2147483648L;

		// Token: 0x04000E1B RID: 3611
		public const long VALIDATION_NONE = 0L;

		// Token: 0x04000E1C RID: 3612
		public const long VALIDATION_ETAG_NOTMATCH = 1L;

		// Token: 0x04000E1D RID: 3613
		public const long VALIDATION_TIME_LAST_MOD = 2L;

		// Token: 0x04000E1E RID: 3614
		public const long VCREATEDIR_FAIL_IF_THERE = 8L;

		// Token: 0x04000E1F RID: 3615
		public const long VCREATEDIR_NO_PROMOTE_TO_DOCLIB = 16L;

		// Token: 0x04000E20 RID: 3616
		public const long VCREATEDIR_THICKET = 32L;

		// Token: 0x04000E21 RID: 3617
		public const long VCREATEDIR_DIRNAME_IS_CANONICAL = 64L;

		// Token: 0x04000E22 RID: 3618
		public const long VCREATEDIR_MODERATION_STATUS_OFFSET = 128L;

		// Token: 0x04000E23 RID: 3619
		public const long VCREATEDIR_MODERATION_STATUS_MASK = 896L;

		// Token: 0x04000E24 RID: 3620
		public const long VPATCHLINKWEB_PATCHPREFIX = 1L;

		// Token: 0x04000E25 RID: 3621
		public const long VPATCHLINKWEB_MIGRATIONSEM = 2L;

		// Token: 0x04000E26 RID: 3622
		public const long VAUDITFLAG_DELETE = 8L;

		// Token: 0x04000E27 RID: 3623
		public const long VAUDITFLAG_CHILDDELETE = 64L;

		// Token: 0x04000E28 RID: 3624
		public const long V_LVWP_GUID = 48841L;

		// Token: 0x04000E29 RID: 3625
		public const long V_LVFP_GUID = 3417184L;

		// Token: 0x04000E2A RID: 3626
		public const long V_ULSF_NONE = 0L;

		// Token: 0x04000E2B RID: 3627
		public const long V_ULSF_SCHEMAMODIFIED = 1L;

		// Token: 0x04000E2C RID: 3628
		public const long V_ULSF_FIELDUPDATEONLYCHANGEDBUILDVERSION = 2L;

		// Token: 0x04000E2D RID: 3629
		public const long V_ULSF_SYSTEMUPDATE = 4L;

		// Token: 0x04000E2E RID: 3630
		public const long V_ULSF_DONOTUPDATELISTSCHEMAVERSION = 8L;

		// Token: 0x04000E2F RID: 3631
		public const long V_ULSF_INDEXUPDATEORNOCHANGE = 16L;

		// Token: 0x04000E30 RID: 3632
		public const long V_SMF_NONE = 0L;

		// Token: 0x04000E31 RID: 3633
		public const long V_SMF_EXCLUDEWNSFROMSUBSCRIBEDCALC = 1L;

		// Token: 0x04000E32 RID: 3634
		public const long V_ACCESS_CONTROL_FLAGS_NONE = 0L;

		// Token: 0x04000E33 RID: 3635
		public const long V_ACCESS_CONTROL_FLAGS_DENY_GUEST = 1L;
	}
}
