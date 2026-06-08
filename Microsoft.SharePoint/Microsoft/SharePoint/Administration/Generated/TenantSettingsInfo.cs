using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000100 RID: 256
	internal class TenantSettingsInfo : BaseSlapiEvent
	{
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0008B654 File Offset: 0x00089854
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x0008B65C File Offset: 0x0008985C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0008B665 File Offset: 0x00089865
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x0008B66D File Offset: 0x0008986D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SharingCapability { get; private set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0008B676 File Offset: 0x00089876
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x0008B67E File Offset: 0x0008987E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int AnonymousLinkExpiration { get; private set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x0008B687 File Offset: 0x00089887
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x0008B68F File Offset: 0x0008988F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool AutoDisablePreviewFeatures { get; private set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x0008B698 File Offset: 0x00089898
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x0008B6A0 File Offset: 0x000898A0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BCCExternalSharingInvitations { get; private set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0008B6A9 File Offset: 0x000898A9
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x0008B6B1 File Offset: 0x000898B1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BlockMsoFbaAndIdcrlChallenges { get; private set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0008B6BA File Offset: 0x000898BA
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x0008B6C2 File Offset: 0x000898C2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool CanControlSiteCreationMode { get; private set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0008B6CB File Offset: 0x000898CB
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0008B6D3 File Offset: 0x000898D3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool DutyOfCarePeoplePicker { get; private set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0008B6DC File Offset: 0x000898DC
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x0008B6E4 File Offset: 0x000898E4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ExternalSharingHelpLinkPresent { get; private set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0008B6ED File Offset: 0x000898ED
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x0008B6F5 File Offset: 0x000898F5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool InfoPath_AllowUserFormBrowser_Enabling { get; private set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x0008B6FE File Offset: 0x000898FE
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x0008B706 File Offset: 0x00089906
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool InfoPath_AllowUserFormBrowser_Rendering { get; private set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x0008B70F File Offset: 0x0008990F
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0008B717 File Offset: 0x00089917
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool InfoPath_ExemptUserAgents_Customize { get; private set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x0008B720 File Offset: 0x00089920
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x0008B728 File Offset: 0x00089928
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IPFSFormsTenantAdminEnabled { get; private set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x0008B731 File Offset: 0x00089931
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x0008B739 File Offset: 0x00089939
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool OfficeClientADALDisabled { get; private set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0008B742 File Offset: 0x00089942
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x0008B74A File Offset: 0x0008994A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ProvisionSharedWithEveryoneFolder { get; private set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x0008B753 File Offset: 0x00089953
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x0008B75B File Offset: 0x0008995B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool RequireAcceptingAccountMatchInvitedAccount { get; private set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x0008B764 File Offset: 0x00089964
		// (set) Token: 0x060009E8 RID: 2536 RVA: 0x0008B76C File Offset: 0x0008996C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool RestrictUnmanagedSyncClientForTenant { get; private set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0008B775 File Offset: 0x00089975
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x0008B77D File Offset: 0x0008997D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ShowEveryoneClaim { get; private set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x0008B786 File Offset: 0x00089986
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x0008B78E File Offset: 0x0008998E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ShowAllUsersClaim { get; private set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x0008B797 File Offset: 0x00089997
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x0008B79F File Offset: 0x0008999F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ShowEveryoneExceptUsersClaim { get; private set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0008B7A8 File Offset: 0x000899A8
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x0008B7B0 File Offset: 0x000899B0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SignInAccelerationDomainPresent { get; private set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0008B7B9 File Offset: 0x000899B9
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x0008B7C1 File Offset: 0x000899C1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SiteCreationMode { get; private set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0008B7CA File Offset: 0x000899CA
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x0008B7D2 File Offset: 0x000899D2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SPSocialEnabled { get; private set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0008B7DB File Offset: 0x000899DB
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0008B7E3 File Offset: 0x000899E3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SSC2ndAdmin { get; private set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x0008B7EC File Offset: 0x000899EC
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x0008B7F4 File Offset: 0x000899F4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SSCFormUrlPresent { get; private set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x0008B7FD File Offset: 0x000899FD
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x0008B805 File Offset: 0x00089A05
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SSCParentUrlPresent { get; private set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0008B80E File Offset: 0x00089A0E
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x0008B816 File Offset: 0x00089A16
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SSCShow { get; private set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0008B81F File Offset: 0x00089A1F
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x0008B827 File Offset: 0x00089A27
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SSCShowNewGroup { get; private set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x0008B830 File Offset: 0x00089A30
		// (set) Token: 0x06000A00 RID: 2560 RVA: 0x0008B838 File Offset: 0x00089A38
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SSCShowNewGroupManagedPathPresent { get; private set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x0008B841 File Offset: 0x00089A41
		// (set) Token: 0x06000A02 RID: 2562 RVA: 0x0008B849 File Offset: 0x00089A49
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TenantCanControlSiteCreationMode { get; private set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x0008B852 File Offset: 0x00089A52
		// (set) Token: 0x06000A04 RID: 2564 RVA: 0x0008B85A File Offset: 0x00089A5A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TenantEnableWebDavCookieIssuance { get; private set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x0008B863 File Offset: 0x00089A63
		// (set) Token: 0x06000A06 RID: 2566 RVA: 0x0008B86B File Offset: 0x00089A6B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TenantWhrValuePresent { get; private set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0008B874 File Offset: 0x00089A74
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x0008B87C File Offset: 0x00089A7C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool UsePersistentCookiesForExplorerView { get; private set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0008B885 File Offset: 0x00089A85
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x0008B88D File Offset: 0x00089A8D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int WorkflowConnectedState { get; private set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x0008B896 File Offset: 0x00089A96
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x0008B89E File Offset: 0x00089A9E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool YammerEnabled { get; private set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0008B8A7 File Offset: 0x00089AA7
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x0008B8AF File Offset: 0x00089AAF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ODBNewUXOff { get; private set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0008B8B8 File Offset: 0x00089AB8
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0008B8C0 File Offset: 0x00089AC0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SPListNewUXOff { get; private set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0008B8C9 File Offset: 0x00089AC9
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0008B8D1 File Offset: 0x00089AD1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SitePrefixNoACPMap { get; private set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0008B8DA File Offset: 0x00089ADA
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0008B8E2 File Offset: 0x00089AE2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string GroupCreationNewUX { get; private set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0008B8EB File Offset: 0x00089AEB
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0008B8F3 File Offset: 0x00089AF3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SSCShowNewGroupManagedPathIsDefault { get; private set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0008B8FC File Offset: 0x00089AFC
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x0008B904 File Offset: 0x00089B04
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PolicyOption { get; private set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x0008B90D File Offset: 0x00089B0D
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x0008B915 File Offset: 0x00089B15
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool AllowSiteConfidentiality { get; private set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0008B91E File Offset: 0x00089B1E
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0008B926 File Offset: 0x00089B26
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PoundPercent { get; private set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0008B92F File Offset: 0x00089B2F
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0008B937 File Offset: 0x00089B37
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IPAddressEnforcement { get; private set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0008B940 File Offset: 0x00089B40
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x0008B948 File Offset: 0x00089B48
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IdleSessionSignOutForUnmanagedDevices { get; private set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0008B951 File Offset: 0x00089B51
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x0008B959 File Offset: 0x00089B59
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy { get; private set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0008B962 File Offset: 0x00089B62
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x0008B96A File Offset: 0x00089B6A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy { get; private set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0008B973 File Offset: 0x00089B73
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x0008B97B File Offset: 0x00089B7B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool OptOutOfGrooveBlock { get; private set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0008B984 File Offset: 0x00089B84
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x0008B98C File Offset: 0x00089B8C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool OptedOutViaAdminPowershell { get; private set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x0008B995 File Offset: 0x00089B95
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x0008B99D File Offset: 0x00089B9D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool PermissiveBrowserFileHandlingOverride { get; private set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0008B9A6 File Offset: 0x00089BA6
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x0008B9AE File Offset: 0x00089BAE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TenantIsAccessOn { get; private set; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0008B9B7 File Offset: 0x00089BB7
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x0008B9BF File Offset: 0x00089BBF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TenantAccessAllowNewApp { get; private set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0008B9C8 File Offset: 0x00089BC8
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x0008B9D0 File Offset: 0x00089BD0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DefaultSharingLinkType { get; private set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0008B9D9 File Offset: 0x00089BD9
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x0008B9E1 File Offset: 0x00089BE1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool GuestSharingGroupAllowListSettingPopulated { get; private set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0008B9EA File Offset: 0x00089BEA
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0008B9F2 File Offset: 0x00089BF2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool WhoCanShareAllowListSettingPopulated { get; private set; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0008B9FB File Offset: 0x00089BFB
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x0008BA03 File Offset: 0x00089C03
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DomainRestrictionModeProp { get; private set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0008BA0C File Offset: 0x00089C0C
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0008BA14 File Offset: 0x00089C14
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ODBMembersCanShare { get; private set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0008BA1D File Offset: 0x00089C1D
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x0008BA25 File Offset: 0x00089C25
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ODBAccessRequests { get; private set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0008BA2E File Offset: 0x00089C2E
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0008BA36 File Offset: 0x00089C36
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BlockAccessOnUnmanagedDevices { get; private set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0008BA3F File Offset: 0x00089C3F
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x0008BA47 File Offset: 0x00089C47
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool LimitedAccessOnUnmanagedDevices { get; private set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0008BA50 File Offset: 0x00089C50
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x0008BA58 File Offset: 0x00089C58
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool ViewOnlyForBlockDownloadPolicy { get; private set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0008BA61 File Offset: 0x00089C61
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x0008BA69 File Offset: 0x00089C69
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FolderAnonymousLinkPermission { get; private set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x0008BA72 File Offset: 0x00089C72
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x0008BA7A File Offset: 0x00089C7A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FileAnonymousLinkPermission { get; private set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0008BA83 File Offset: 0x00089C83
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x0008BA8B File Offset: 0x00089C8B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TenantIsAccessExtended { get; private set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x0008BA94 File Offset: 0x00089C94
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x0008BA9C File Offset: 0x00089C9C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool TenantIsAccessEngaged { get; private set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0008BAA5 File Offset: 0x00089CA5
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x0008BAAD File Offset: 0x00089CAD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool DisplayNamesOfFileViewers { get; private set; }

		// Token: 0x06000A4B RID: 2635 RVA: 0x0008BAB8 File Offset: 0x00089CB8
		public TenantSettingsInfo(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharingCapability", out obj))
			{
				this.SharingCapability = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AnonymousLinkExpiration", out obj) && obj is int)
			{
				this.AnonymousLinkExpiration = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("AutoDisablePreviewFeatures", out obj) && obj is bool)
			{
				this.AutoDisablePreviewFeatures = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("BCCExternalSharingInvitations", out obj) && obj is bool)
			{
				this.BCCExternalSharingInvitations = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("BlockMsoFbaAndIdcrlChallenges", out obj) && obj is bool)
			{
				this.BlockMsoFbaAndIdcrlChallenges = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("CanControlSiteCreationMode", out obj) && obj is bool)
			{
				this.CanControlSiteCreationMode = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("DutyOfCarePeoplePicker", out obj) && obj is bool)
			{
				this.DutyOfCarePeoplePicker = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ExternalSharingHelpLinkPresent", out obj) && obj is bool)
			{
				this.ExternalSharingHelpLinkPresent = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("InfoPath_AllowUserFormBrowser_Enabling", out obj) && obj is bool)
			{
				this.InfoPath_AllowUserFormBrowser_Enabling = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("InfoPath_AllowUserFormBrowser_Rendering", out obj) && obj is bool)
			{
				this.InfoPath_AllowUserFormBrowser_Rendering = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("InfoPath_ExemptUserAgents_Customize", out obj) && obj is bool)
			{
				this.InfoPath_ExemptUserAgents_Customize = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("IPFSFormsTenantAdminEnabled", out obj) && obj is bool)
			{
				this.IPFSFormsTenantAdminEnabled = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("OfficeClientADALDisabled", out obj) && obj is bool)
			{
				this.OfficeClientADALDisabled = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProvisionSharedWithEveryoneFolder", out obj) && obj is bool)
			{
				this.ProvisionSharedWithEveryoneFolder = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("RequireAcceptingAccountMatchInvitedAccount", out obj) && obj is bool)
			{
				this.RequireAcceptingAccountMatchInvitedAccount = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("RestrictUnmanagedSyncClientForTenant", out obj) && obj is bool)
			{
				this.RestrictUnmanagedSyncClientForTenant = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ShowEveryoneClaim", out obj) && obj is bool)
			{
				this.ShowEveryoneClaim = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ShowAllUsersClaim", out obj) && obj is bool)
			{
				this.ShowAllUsersClaim = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ShowEveryoneExceptUsersClaim", out obj) && obj is bool)
			{
				this.ShowEveryoneExceptUsersClaim = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SignInAccelerationDomainPresent", out obj) && obj is bool)
			{
				this.SignInAccelerationDomainPresent = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteCreationMode", out obj) && obj is int)
			{
				this.SiteCreationMode = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SPSocialEnabled", out obj) && obj is bool)
			{
				this.SPSocialEnabled = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SSC2ndAdmin", out obj) && obj is bool)
			{
				this.SSC2ndAdmin = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SSCFormUrlPresent", out obj) && obj is bool)
			{
				this.SSCFormUrlPresent = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SSCParentUrlPresent", out obj) && obj is bool)
			{
				this.SSCParentUrlPresent = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SSCShow", out obj) && obj is bool)
			{
				this.SSCShow = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SSCShowNewGroup", out obj) && obj is bool)
			{
				this.SSCShowNewGroup = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SSCShowNewGroupManagedPathPresent", out obj) && obj is bool)
			{
				this.SSCShowNewGroupManagedPathPresent = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantCanControlSiteCreationMode", out obj) && obj is bool)
			{
				this.TenantCanControlSiteCreationMode = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantEnableWebDavCookieIssuance", out obj) && obj is bool)
			{
				this.TenantEnableWebDavCookieIssuance = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantWhrValuePresent", out obj) && obj is bool)
			{
				this.TenantWhrValuePresent = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("UsePersistentCookiesForExplorerView", out obj) && obj is bool)
			{
				this.UsePersistentCookiesForExplorerView = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("WorkflowConnectedState", out obj) && obj is int)
			{
				this.WorkflowConnectedState = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("YammerEnabled", out obj) && obj is bool)
			{
				this.YammerEnabled = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ODBNewUXOff", out obj) && obj is bool)
			{
				this.ODBNewUXOff = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SPListNewUXOff", out obj) && obj is bool)
			{
				this.SPListNewUXOff = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SitePrefixNoACPMap", out obj))
			{
				this.SitePrefixNoACPMap = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("GroupCreationNewUX", out obj))
			{
				this.GroupCreationNewUX = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SSCShowNewGroupManagedPathIsDefault", out obj) && obj is bool)
			{
				this.SSCShowNewGroupManagedPathIsDefault = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("PolicyOption", out obj))
			{
				this.PolicyOption = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AllowSiteConfidentiality", out obj) && obj is bool)
			{
				this.AllowSiteConfidentiality = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("PoundPercent", out obj))
			{
				this.PoundPercent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IPAddressEnforcement", out obj) && obj is bool)
			{
				this.IPAddressEnforcement = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("IdleSessionSignOutForUnmanagedDevices", out obj))
			{
				this.IdleSessionSignOutForUnmanagedDevices = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", out obj) && obj is bool)
			{
				this.BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", out obj) && obj is bool)
			{
				this.BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("OptOutOfGrooveBlock", out obj) && obj is bool)
			{
				this.OptOutOfGrooveBlock = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("OptedOutViaAdminPowershell", out obj) && obj is bool)
			{
				this.OptedOutViaAdminPowershell = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("PermissiveBrowserFileHandlingOverride", out obj) && obj is bool)
			{
				this.PermissiveBrowserFileHandlingOverride = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantIsAccessOn", out obj) && obj is bool)
			{
				this.TenantIsAccessOn = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantAccessAllowNewApp", out obj) && obj is bool)
			{
				this.TenantAccessAllowNewApp = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("DefaultSharingLinkType", out obj))
			{
				this.DefaultSharingLinkType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("GuestSharingGroupAllowListSettingPopulated", out obj) && obj is bool)
			{
				this.GuestSharingGroupAllowListSettingPopulated = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("WhoCanShareAllowListSettingPopulated", out obj) && obj is bool)
			{
				this.WhoCanShareAllowListSettingPopulated = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomainRestrictionModeProp", out obj))
			{
				this.DomainRestrictionModeProp = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ODBMembersCanShare", out obj))
			{
				this.ODBMembersCanShare = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ODBAccessRequests", out obj))
			{
				this.ODBAccessRequests = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BlockAccessOnUnmanagedDevices", out obj) && obj is bool)
			{
				this.BlockAccessOnUnmanagedDevices = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("LimitedAccessOnUnmanagedDevices", out obj) && obj is bool)
			{
				this.LimitedAccessOnUnmanagedDevices = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("ViewOnlyForBlockDownloadPolicy", out obj) && obj is bool)
			{
				this.ViewOnlyForBlockDownloadPolicy = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("FolderAnonymousLinkPermission", out obj))
			{
				this.FolderAnonymousLinkPermission = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FileAnonymousLinkPermission", out obj))
			{
				this.FileAnonymousLinkPermission = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TenantIsAccessExtended", out obj) && obj is bool)
			{
				this.TenantIsAccessExtended = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantIsAccessEngaged", out obj) && obj is bool)
			{
				this.TenantIsAccessEngaged = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("DisplayNamesOfFileViewers", out obj) && obj is bool)
			{
				this.DisplayNamesOfFileViewers = (bool)obj;
			}
		}
	}
}
