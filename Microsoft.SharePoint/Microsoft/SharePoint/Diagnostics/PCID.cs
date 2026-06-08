using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C53 RID: 11347
	internal sealed class PCID : PCIDBase
	{
		// Token: 0x0601B50D RID: 111885 RVA: 0x00961FB7 File Offset: 0x009601B7
		private PCID(uint value)
			: base(value)
		{
		}

		// Token: 0x17008A9C RID: 35484
		// (get) Token: 0x0601B50E RID: 111886 RVA: 0x00961FC0 File Offset: 0x009601C0
		public static PCID MssGathererStatusSuccess
		{
			get
			{
				if (PCID._MssGathererStatusSuccess == null)
				{
					PCID._MssGathererStatusSuccess = new PCID(1815902855U);
				}
				return PCID._MssGathererStatusSuccess;
			}
		}

		// Token: 0x17008A9D RID: 35485
		// (get) Token: 0x0601B50F RID: 111887 RVA: 0x00961FDD File Offset: 0x009601DD
		public static PCID MssGathererStatusSuccessPerSec
		{
			get
			{
				if (PCID._MssGathererStatusSuccessPerSec == null)
				{
					PCID._MssGathererStatusSuccessPerSec = new PCID(1942006421U);
				}
				return PCID._MssGathererStatusSuccessPerSec;
			}
		}

		// Token: 0x17008A9E RID: 35486
		// (get) Token: 0x0601B510 RID: 111888 RVA: 0x00961FFA File Offset: 0x009601FA
		public static PCID MssGathererStatusError
		{
			get
			{
				if (PCID._MssGathererStatusError == null)
				{
					PCID._MssGathererStatusError = new PCID(1132329939U);
				}
				return PCID._MssGathererStatusError;
			}
		}

		// Token: 0x17008A9F RID: 35487
		// (get) Token: 0x0601B511 RID: 111889 RVA: 0x00962017 File Offset: 0x00960217
		public static PCID MssGathererStatusErrorPerSec
		{
			get
			{
				if (PCID._MssGathererStatusErrorPerSec == null)
				{
					PCID._MssGathererStatusErrorPerSec = new PCID(1948809981U);
				}
				return PCID._MssGathererStatusErrorPerSec;
			}
		}

		// Token: 0x17008AA0 RID: 35488
		// (get) Token: 0x0601B512 RID: 111890 RVA: 0x00962034 File Offset: 0x00960234
		public static PCID MssGathererTransactionsProcessed
		{
			get
			{
				if (PCID._MssGathererTransactionsProcessed == null)
				{
					PCID._MssGathererTransactionsProcessed = new PCID(550262369U);
				}
				return PCID._MssGathererTransactionsProcessed;
			}
		}

		// Token: 0x17008AA1 RID: 35489
		// (get) Token: 0x0601B513 RID: 111891 RVA: 0x00962051 File Offset: 0x00960251
		public static PCID MssGathererTransactionsProcessedPerSec
		{
			get
			{
				if (PCID._MssGathererTransactionsProcessedPerSec == null)
				{
					PCID._MssGathererTransactionsProcessedPerSec = new PCID(798747915U);
				}
				return PCID._MssGathererTransactionsProcessedPerSec;
			}
		}

		// Token: 0x17008AA2 RID: 35490
		// (get) Token: 0x0601B514 RID: 111892 RVA: 0x0096206E File Offset: 0x0096026E
		public static PCID MssGathererDeletes
		{
			get
			{
				if (PCID._MssGathererDeletes == null)
				{
					PCID._MssGathererDeletes = new PCID(1240864075U);
				}
				return PCID._MssGathererDeletes;
			}
		}

		// Token: 0x17008AA3 RID: 35491
		// (get) Token: 0x0601B515 RID: 111893 RVA: 0x0096208B File Offset: 0x0096028B
		public static PCID MssGathererNotModified
		{
			get
			{
				if (PCID._MssGathererNotModified == null)
				{
					PCID._MssGathererNotModified = new PCID(1753100048U);
				}
				return PCID._MssGathererNotModified;
			}
		}

		// Token: 0x17008AA4 RID: 35492
		// (get) Token: 0x0601B516 RID: 111894 RVA: 0x009620A8 File Offset: 0x009602A8
		public static PCID MssGathererSecurityOnly
		{
			get
			{
				if (PCID._MssGathererSecurityOnly == null)
				{
					PCID._MssGathererSecurityOnly = new PCID(1823117396U);
				}
				return PCID._MssGathererSecurityOnly;
			}
		}

		// Token: 0x17008AA5 RID: 35493
		// (get) Token: 0x0601B517 RID: 111895 RVA: 0x009620C5 File Offset: 0x009602C5
		public static PCID MssGathererSecurityOnlyError
		{
			get
			{
				if (PCID._MssGathererSecurityOnlyError == null)
				{
					PCID._MssGathererSecurityOnlyError = new PCID(1237574385U);
				}
				return PCID._MssGathererSecurityOnlyError;
			}
		}

		// Token: 0x17008AA6 RID: 35494
		// (get) Token: 0x0601B518 RID: 111896 RVA: 0x009620E2 File Offset: 0x009602E2
		public static PCID MssGathererDocumentsNoIndex
		{
			get
			{
				if (PCID._MssGathererDocumentsNoIndex == null)
				{
					PCID._MssGathererDocumentsNoIndex = new PCID(1400886952U);
				}
				return PCID._MssGathererDocumentsNoIndex;
			}
		}

		// Token: 0x17008AA7 RID: 35495
		// (get) Token: 0x0601B519 RID: 111897 RVA: 0x009620FF File Offset: 0x009602FF
		public static PCID MssGathererInProgress
		{
			get
			{
				if (PCID._MssGathererInProgress == null)
				{
					PCID._MssGathererInProgress = new PCID(1240468385U);
				}
				return PCID._MssGathererInProgress;
			}
		}

		// Token: 0x17008AA8 RID: 35496
		// (get) Token: 0x0601B51A RID: 111898 RVA: 0x0096211C File Offset: 0x0096031C
		public static PCID MssGathererDelayed
		{
			get
			{
				if (PCID._MssGathererDelayed == null)
				{
					PCID._MssGathererDelayed = new PCID(1591081460U);
				}
				return PCID._MssGathererDelayed;
			}
		}

		// Token: 0x17008AA9 RID: 35497
		// (get) Token: 0x0601B51B RID: 111899 RVA: 0x00962139 File Offset: 0x00960339
		public static PCID MssGathererQueueLength
		{
			get
			{
				if (PCID._MssGathererQueueLength == null)
				{
					PCID._MssGathererQueueLength = new PCID(1765361601U);
				}
				return PCID._MssGathererQueueLength;
			}
		}

		// Token: 0x17008AAA RID: 35498
		// (get) Token: 0x0601B51C RID: 111900 RVA: 0x00962156 File Offset: 0x00960356
		public static PCID MssGathererCompleteTransactions
		{
			get
			{
				if (PCID._MssGathererCompleteTransactions == null)
				{
					PCID._MssGathererCompleteTransactions = new PCID(546386371U);
				}
				return PCID._MssGathererCompleteTransactions;
			}
		}

		// Token: 0x17008AAB RID: 35499
		// (get) Token: 0x0601B51D RID: 111901 RVA: 0x00962173 File Offset: 0x00960373
		public static PCID MssGathererTransactionsStarted
		{
			get
			{
				if (PCID._MssGathererTransactionsStarted == null)
				{
					PCID._MssGathererTransactionsStarted = new PCID(2010821399U);
				}
				return PCID._MssGathererTransactionsStarted;
			}
		}

		// Token: 0x17008AAC RID: 35500
		// (get) Token: 0x0601B51E RID: 111902 RVA: 0x00962190 File Offset: 0x00960390
		public static PCID MssGathererTransactionsBeingFiltered
		{
			get
			{
				if (PCID._MssGathererTransactionsBeingFiltered == null)
				{
					PCID._MssGathererTransactionsBeingFiltered = new PCID(430431477U);
				}
				return PCID._MssGathererTransactionsBeingFiltered;
			}
		}

		// Token: 0x17008AAD RID: 35501
		// (get) Token: 0x0601B51F RID: 111903 RVA: 0x009621AD File Offset: 0x009603AD
		public static PCID MssGathererInLockedQueue
		{
			get
			{
				if (PCID._MssGathererInLockedQueue == null)
				{
					PCID._MssGathererInLockedQueue = new PCID(1726687809U);
				}
				return PCID._MssGathererInLockedQueue;
			}
		}

		// Token: 0x17008AAE RID: 35502
		// (get) Token: 0x0601B520 RID: 111904 RVA: 0x009621CA File Offset: 0x009603CA
		public static PCID MssGathererChangesAddModify
		{
			get
			{
				if (PCID._MssGathererChangesAddModify == null)
				{
					PCID._MssGathererChangesAddModify = new PCID(707811954U);
				}
				return PCID._MssGathererChangesAddModify;
			}
		}

		// Token: 0x17008AAF RID: 35503
		// (get) Token: 0x0601B521 RID: 111905 RVA: 0x009621E7 File Offset: 0x009603E7
		public static PCID MssGathererChangesDelete
		{
			get
			{
				if (PCID._MssGathererChangesDelete == null)
				{
					PCID._MssGathererChangesDelete = new PCID(527433696U);
				}
				return PCID._MssGathererChangesDelete;
			}
		}

		// Token: 0x17008AB0 RID: 35504
		// (get) Token: 0x0601B522 RID: 111906 RVA: 0x00962204 File Offset: 0x00960404
		public static PCID MssGathererChangesMoveRename
		{
			get
			{
				if (PCID._MssGathererChangesMoveRename == null)
				{
					PCID._MssGathererChangesMoveRename = new PCID(1246143169U);
				}
				return PCID._MssGathererChangesMoveRename;
			}
		}

		// Token: 0x17008AB1 RID: 35505
		// (get) Token: 0x0601B523 RID: 111907 RVA: 0x00962221 File Offset: 0x00960421
		public static PCID MssGathererChangesSecurityOnly
		{
			get
			{
				if (PCID._MssGathererChangesSecurityOnly == null)
				{
					PCID._MssGathererChangesSecurityOnly = new PCID(943762421U);
				}
				return PCID._MssGathererChangesSecurityOnly;
			}
		}

		// Token: 0x17008AB2 RID: 35506
		// (get) Token: 0x0601B524 RID: 111908 RVA: 0x0096223E File Offset: 0x0096043E
		public static PCID MssGathererCrawlsInProgress
		{
			get
			{
				if (PCID._MssGathererCrawlsInProgress == null)
				{
					PCID._MssGathererCrawlsInProgress = new PCID(1556940231U);
				}
				return PCID._MssGathererCrawlsInProgress;
			}
		}

		// Token: 0x17008AB3 RID: 35507
		// (get) Token: 0x0601B525 RID: 111909 RVA: 0x0096225B File Offset: 0x0096045B
		public static PCID MssGathererIncrementalCrawls
		{
			get
			{
				if (PCID._MssGathererIncrementalCrawls == null)
				{
					PCID._MssGathererIncrementalCrawls = new PCID(1070378227U);
				}
				return PCID._MssGathererIncrementalCrawls;
			}
		}

		// Token: 0x17008AB4 RID: 35508
		// (get) Token: 0x0601B526 RID: 111910 RVA: 0x00962278 File Offset: 0x00960478
		public static PCID MssGathererPaused
		{
			get
			{
				if (PCID._MssGathererPaused == null)
				{
					PCID._MssGathererPaused = new PCID(1382908171U);
				}
				return PCID._MssGathererPaused;
			}
		}

		// Token: 0x17008AB5 RID: 35509
		// (get) Token: 0x0601B527 RID: 111911 RVA: 0x00962295 File Offset: 0x00960495
		public static PCID MssGathererRecoveryInProgress
		{
			get
			{
				if (PCID._MssGathererRecoveryInProgress == null)
				{
					PCID._MssGathererRecoveryInProgress = new PCID(873293932U);
				}
				return PCID._MssGathererRecoveryInProgress;
			}
		}

		// Token: 0x17008AB6 RID: 35510
		// (get) Token: 0x0601B528 RID: 111912 RVA: 0x009622B2 File Offset: 0x009604B2
		public static PCID MssGathererLocked
		{
			get
			{
				if (PCID._MssGathererLocked == null)
				{
					PCID._MssGathererLocked = new PCID(723850387U);
				}
				return PCID._MssGathererLocked;
			}
		}

		// Token: 0x17008AB7 RID: 35511
		// (get) Token: 0x0601B529 RID: 111913 RVA: 0x009622CF File Offset: 0x009604CF
		public static PCID MssGathererMasterFlag
		{
			get
			{
				if (PCID._MssGathererMasterFlag == null)
				{
					PCID._MssGathererMasterFlag = new PCID(681720821U);
				}
				return PCID._MssGathererMasterFlag;
			}
		}

		// Token: 0x17008AB8 RID: 35512
		// (get) Token: 0x0601B52A RID: 111914 RVA: 0x009622EC File Offset: 0x009604EC
		public static PCID MssGathererRetries
		{
			get
			{
				if (PCID._MssGathererRetries == null)
				{
					PCID._MssGathererRetries = new PCID(1793242019U);
				}
				return PCID._MssGathererRetries;
			}
		}

		// Token: 0x17008AB9 RID: 35513
		// (get) Token: 0x0601B52B RID: 111915 RVA: 0x00962309 File Offset: 0x00960509
		public static PCID MssGathererRetriesPerSec
		{
			get
			{
				if (PCID._MssGathererRetriesPerSec == null)
				{
					PCID._MssGathererRetriesPerSec = new PCID(825711532U);
				}
				return PCID._MssGathererRetriesPerSec;
			}
		}

		// Token: 0x17008ABA RID: 35514
		// (get) Token: 0x0601B52C RID: 111916 RVA: 0x00962326 File Offset: 0x00960526
		public static PCID MssGathererLinksIncoming
		{
			get
			{
				if (PCID._MssGathererLinksIncoming == null)
				{
					PCID._MssGathererLinksIncoming = new PCID(1080664724U);
				}
				return PCID._MssGathererLinksIncoming;
			}
		}

		// Token: 0x17008ABB RID: 35515
		// (get) Token: 0x0601B52D RID: 111917 RVA: 0x00962343 File Offset: 0x00960543
		public static PCID MssGathererLinksProcessed2
		{
			get
			{
				if (PCID._MssGathererLinksProcessed2 == null)
				{
					PCID._MssGathererLinksProcessed2 = new PCID(487987882U);
				}
				return PCID._MssGathererLinksProcessed2;
			}
		}

		// Token: 0x17008ABC RID: 35516
		// (get) Token: 0x0601B52E RID: 111918 RVA: 0x00962360 File Offset: 0x00960560
		public static PCID MssGathererLinksDiscovered
		{
			get
			{
				if (PCID._MssGathererLinksDiscovered == null)
				{
					PCID._MssGathererLinksDiscovered = new PCID(763280977U);
				}
				return PCID._MssGathererLinksDiscovered;
			}
		}

		// Token: 0x17008ABD RID: 35517
		// (get) Token: 0x0601B52F RID: 111919 RVA: 0x0096237D File Offset: 0x0096057D
		public static PCID MssGathererDocumentsProcessed1
		{
			get
			{
				if (PCID._MssGathererDocumentsProcessed1 == null)
				{
					PCID._MssGathererDocumentsProcessed1 = new PCID(996238227U);
				}
				return PCID._MssGathererDocumentsProcessed1;
			}
		}

		// Token: 0x17008ABE RID: 35518
		// (get) Token: 0x0601B530 RID: 111920 RVA: 0x0096239A File Offset: 0x0096059A
		public static PCID MssGathererDocumentsProcessed2
		{
			get
			{
				if (PCID._MssGathererDocumentsProcessed2 == null)
				{
					PCID._MssGathererDocumentsProcessed2 = new PCID(638025837U);
				}
				return PCID._MssGathererDocumentsProcessed2;
			}
		}

		// Token: 0x17008ABF RID: 35519
		// (get) Token: 0x0601B531 RID: 111921 RVA: 0x009623B7 File Offset: 0x009605B7
		public static PCID AdditionalCounter35
		{
			get
			{
				if (PCID._AdditionalCounter35 == null)
				{
					PCID._AdditionalCounter35 = new PCID(744088679U);
				}
				return PCID._AdditionalCounter35;
			}
		}

		// Token: 0x17008AC0 RID: 35520
		// (get) Token: 0x0601B532 RID: 111922 RVA: 0x009623D4 File Offset: 0x009605D4
		public static PCID AdditionalCounter36
		{
			get
			{
				if (PCID._AdditionalCounter36 == null)
				{
					PCID._AdditionalCounter36 = new PCID(826214297U);
				}
				return PCID._AdditionalCounter36;
			}
		}

		// Token: 0x17008AC1 RID: 35521
		// (get) Token: 0x0601B533 RID: 111923 RVA: 0x009623F1 File Offset: 0x009605F1
		public static PCID AdditionalCounter37
		{
			get
			{
				if (PCID._AdditionalCounter37 == null)
				{
					PCID._AdditionalCounter37 = new PCID(975001907U);
				}
				return PCID._AdditionalCounter37;
			}
		}

		// Token: 0x17008AC2 RID: 35522
		// (get) Token: 0x0601B534 RID: 111924 RVA: 0x0096240E File Offset: 0x0096060E
		public static PCID AdditionalCounter38
		{
			get
			{
				if (PCID._AdditionalCounter38 == null)
				{
					PCID._AdditionalCounter38 = new PCID(1390425397U);
				}
				return PCID._AdditionalCounter38;
			}
		}

		// Token: 0x17008AC3 RID: 35523
		// (get) Token: 0x0601B535 RID: 111925 RVA: 0x0096242B File Offset: 0x0096062B
		public static PCID AdditionalCounter39
		{
			get
			{
				if (PCID._AdditionalCounter39 == null)
				{
					PCID._AdditionalCounter39 = new PCID(1505913759U);
				}
				return PCID._AdditionalCounter39;
			}
		}

		// Token: 0x17008AC4 RID: 35524
		// (get) Token: 0x0601B536 RID: 111926 RVA: 0x00962448 File Offset: 0x00960648
		public static PCID AdditionalCounter40
		{
			get
			{
				if (PCID._AdditionalCounter40 == null)
				{
					PCID._AdditionalCounter40 = new PCID(462714404U);
				}
				return PCID._AdditionalCounter40;
			}
		}

		// Token: 0x17008AC5 RID: 35525
		// (get) Token: 0x0601B537 RID: 111927 RVA: 0x00962465 File Offset: 0x00960665
		public static PCID MssGathererServiceAdminSources
		{
			get
			{
				if (PCID._MssGathererServiceAdminSources == null)
				{
					PCID._MssGathererServiceAdminSources = new PCID(130544434U);
				}
				return PCID._MssGathererServiceAdminSources;
			}
		}

		// Token: 0x17008AC6 RID: 35526
		// (get) Token: 0x0601B538 RID: 111928 RVA: 0x00962482 File Offset: 0x00960682
		public static PCID MssGathererServiceHeartBeats
		{
			get
			{
				if (PCID._MssGathererServiceHeartBeats == null)
				{
					PCID._MssGathererServiceHeartBeats = new PCID(1545455338U);
				}
				return PCID._MssGathererServiceHeartBeats;
			}
		}

		// Token: 0x17008AC7 RID: 35527
		// (get) Token: 0x0601B539 RID: 111929 RVA: 0x0096249F File Offset: 0x0096069F
		public static PCID MssGathererServicePerformanceLevel
		{
			get
			{
				if (PCID._MssGathererServicePerformanceLevel == null)
				{
					PCID._MssGathererServicePerformanceLevel = new PCID(779050731U);
				}
				return PCID._MssGathererServicePerformanceLevel;
			}
		}

		// Token: 0x17008AC8 RID: 35528
		// (get) Token: 0x0601B53A RID: 111930 RVA: 0x009624BC File Offset: 0x009606BC
		public static PCID MssGathererServiceFilterObjects
		{
			get
			{
				if (PCID._MssGathererServiceFilterObjects == null)
				{
					PCID._MssGathererServiceFilterObjects = new PCID(2002255146U);
				}
				return PCID._MssGathererServiceFilterObjects;
			}
		}

		// Token: 0x17008AC9 RID: 35529
		// (get) Token: 0x0601B53B RID: 111931 RVA: 0x009624D9 File Offset: 0x009606D9
		public static PCID MssGathererServiceRobotThreads
		{
			get
			{
				if (PCID._MssGathererServiceRobotThreads == null)
				{
					PCID._MssGathererServiceRobotThreads = new PCID(1753476103U);
				}
				return PCID._MssGathererServiceRobotThreads;
			}
		}

		// Token: 0x17008ACA RID: 35530
		// (get) Token: 0x0601B53C RID: 111932 RVA: 0x009624F6 File Offset: 0x009606F6
		public static PCID MssGathererServiceIdleThreads
		{
			get
			{
				if (PCID._MssGathererServiceIdleThreads == null)
				{
					PCID._MssGathererServiceIdleThreads = new PCID(461050649U);
				}
				return PCID._MssGathererServiceIdleThreads;
			}
		}

		// Token: 0x17008ACB RID: 35531
		// (get) Token: 0x0601B53D RID: 111933 RVA: 0x00962513 File Offset: 0x00960713
		public static PCID MssGathererServiceThreadsAccessingNetwork
		{
			get
			{
				if (PCID._MssGathererServiceThreadsAccessingNetwork == null)
				{
					PCID._MssGathererServiceThreadsAccessingNetwork = new PCID(1902799248U);
				}
				return PCID._MssGathererServiceThreadsAccessingNetwork;
			}
		}

		// Token: 0x17008ACC RID: 35532
		// (get) Token: 0x0601B53E RID: 111934 RVA: 0x00962530 File Offset: 0x00960730
		public static PCID MssGathererServiceThreadsInPluggins
		{
			get
			{
				if (PCID._MssGathererServiceThreadsInPluggins == null)
				{
					PCID._MssGathererServiceThreadsInPluggins = new PCID(935728204U);
				}
				return PCID._MssGathererServiceThreadsInPluggins;
			}
		}

		// Token: 0x17008ACD RID: 35533
		// (get) Token: 0x0601B53F RID: 111935 RVA: 0x0096254D File Offset: 0x0096074D
		public static PCID MssGathererServiceThreadsCommit
		{
			get
			{
				if (PCID._MssGathererServiceThreadsCommit == null)
				{
					PCID._MssGathererServiceThreadsCommit = new PCID(1437198119U);
				}
				return PCID._MssGathererServiceThreadsCommit;
			}
		}

		// Token: 0x17008ACE RID: 35534
		// (get) Token: 0x0601B540 RID: 111936 RVA: 0x0096256A File Offset: 0x0096076A
		public static PCID MssGathererServiceThreadsFlush
		{
			get
			{
				if (PCID._MssGathererServiceThreadsFlush == null)
				{
					PCID._MssGathererServiceThreadsFlush = new PCID(679959485U);
				}
				return PCID._MssGathererServiceThreadsFlush;
			}
		}

		// Token: 0x17008ACF RID: 35535
		// (get) Token: 0x0601B541 RID: 111937 RVA: 0x00962587 File Offset: 0x00960787
		public static PCID MssGathererServiceThreadsLoadTransactions
		{
			get
			{
				if (PCID._MssGathererServiceThreadsLoadTransactions == null)
				{
					PCID._MssGathererServiceThreadsLoadTransactions = new PCID(137882267U);
				}
				return PCID._MssGathererServiceThreadsLoadTransactions;
			}
		}

		// Token: 0x17008AD0 RID: 35536
		// (get) Token: 0x0601B542 RID: 111938 RVA: 0x009625A4 File Offset: 0x009607A4
		public static PCID MssGathererServiceTransactionsCached
		{
			get
			{
				if (PCID._MssGathererServiceTransactionsCached == null)
				{
					PCID._MssGathererServiceTransactionsCached = new PCID(55226058U);
				}
				return PCID._MssGathererServiceTransactionsCached;
			}
		}

		// Token: 0x17008AD1 RID: 35537
		// (get) Token: 0x0601B543 RID: 111939 RVA: 0x009625C1 File Offset: 0x009607C1
		public static PCID MssGathererServiceTransactionsDelayed
		{
			get
			{
				if (PCID._MssGathererServiceTransactionsDelayed == null)
				{
					PCID._MssGathererServiceTransactionsDelayed = new PCID(1514664276U);
				}
				return PCID._MssGathererServiceTransactionsDelayed;
			}
		}

		// Token: 0x17008AD2 RID: 35538
		// (get) Token: 0x0601B544 RID: 111940 RVA: 0x009625DE File Offset: 0x009607DE
		public static PCID MssGathererServiceFilterProcessesCreated
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesCreated == null)
				{
					PCID._MssGathererServiceFilterProcessesCreated = new PCID(1396038083U);
				}
				return PCID._MssGathererServiceFilterProcessesCreated;
			}
		}

		// Token: 0x17008AD3 RID: 35539
		// (get) Token: 0x0601B545 RID: 111941 RVA: 0x009625FB File Offset: 0x009607FB
		public static PCID MssGathererServiceFilterProcessesCreatedPrimary
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesCreatedPrimary == null)
				{
					PCID._MssGathererServiceFilterProcessesCreatedPrimary = new PCID(166497584U);
				}
				return PCID._MssGathererServiceFilterProcessesCreatedPrimary;
			}
		}

		// Token: 0x17008AD4 RID: 35540
		// (get) Token: 0x0601B546 RID: 111942 RVA: 0x00962618 File Offset: 0x00960818
		public static PCID MssGathererServiceFilterProcessesCreatedSecondary
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesCreatedSecondary == null)
				{
					PCID._MssGathererServiceFilterProcessesCreatedSecondary = new PCID(642974834U);
				}
				return PCID._MssGathererServiceFilterProcessesCreatedSecondary;
			}
		}

		// Token: 0x17008AD5 RID: 35541
		// (get) Token: 0x0601B547 RID: 111943 RVA: 0x00962635 File Offset: 0x00960835
		public static PCID MssGathererServiceFilterProcessesCreatedDedicated
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesCreatedDedicated == null)
				{
					PCID._MssGathererServiceFilterProcessesCreatedDedicated = new PCID(681339612U);
				}
				return PCID._MssGathererServiceFilterProcessesCreatedDedicated;
			}
		}

		// Token: 0x17008AD6 RID: 35542
		// (get) Token: 0x0601B548 RID: 111944 RVA: 0x00962652 File Offset: 0x00960852
		public static PCID MssGathererServiceFilterProcessesCreatedDedicatedSecondary
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesCreatedDedicatedSecondary == null)
				{
					PCID._MssGathererServiceFilterProcessesCreatedDedicatedSecondary = new PCID(667444409U);
				}
				return PCID._MssGathererServiceFilterProcessesCreatedDedicatedSecondary;
			}
		}

		// Token: 0x17008AD7 RID: 35543
		// (get) Token: 0x0601B549 RID: 111945 RVA: 0x0096266F File Offset: 0x0096086F
		public static PCID MssGathererServiceFilterProcessesActive
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesActive == null)
				{
					PCID._MssGathererServiceFilterProcessesActive = new PCID(832831711U);
				}
				return PCID._MssGathererServiceFilterProcessesActive;
			}
		}

		// Token: 0x17008AD8 RID: 35544
		// (get) Token: 0x0601B54A RID: 111946 RVA: 0x0096268C File Offset: 0x0096088C
		public static PCID MssGathererServiceFilterProcessesActivePrimary
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesActivePrimary == null)
				{
					PCID._MssGathererServiceFilterProcessesActivePrimary = new PCID(213392399U);
				}
				return PCID._MssGathererServiceFilterProcessesActivePrimary;
			}
		}

		// Token: 0x17008AD9 RID: 35545
		// (get) Token: 0x0601B54B RID: 111947 RVA: 0x009626A9 File Offset: 0x009608A9
		public static PCID MssGathererServiceFilterProcessesActiveSecondary
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesActiveSecondary == null)
				{
					PCID._MssGathererServiceFilterProcessesActiveSecondary = new PCID(1217383170U);
				}
				return PCID._MssGathererServiceFilterProcessesActiveSecondary;
			}
		}

		// Token: 0x17008ADA RID: 35546
		// (get) Token: 0x0601B54C RID: 111948 RVA: 0x009626C6 File Offset: 0x009608C6
		public static PCID MssGathererServiceFilterProcessesActiveDedicated
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesActiveDedicated == null)
				{
					PCID._MssGathererServiceFilterProcessesActiveDedicated = new PCID(1178641832U);
				}
				return PCID._MssGathererServiceFilterProcessesActiveDedicated;
			}
		}

		// Token: 0x17008ADB RID: 35547
		// (get) Token: 0x0601B54D RID: 111949 RVA: 0x009626E3 File Offset: 0x009608E3
		public static PCID MssGathererServiceFilterProcessesActiveDedicatedSecondary
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesActiveDedicatedSecondary == null)
				{
					PCID._MssGathererServiceFilterProcessesActiveDedicatedSecondary = new PCID(2143849522U);
				}
				return PCID._MssGathererServiceFilterProcessesActiveDedicatedSecondary;
			}
		}

		// Token: 0x17008ADC RID: 35548
		// (get) Token: 0x0601B54E RID: 111950 RVA: 0x00962700 File Offset: 0x00960900
		public static PCID MssGathererServiceFilterProcessesTerminated1
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminated1 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminated1 = new PCID(1462524893U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminated1;
			}
		}

		// Token: 0x17008ADD RID: 35549
		// (get) Token: 0x0601B54F RID: 111951 RVA: 0x0096271D File Offset: 0x0096091D
		public static PCID MssGathererServiceFilterProcessesTerminatedPrimary1
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedPrimary1 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedPrimary1 = new PCID(1813911472U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedPrimary1;
			}
		}

		// Token: 0x17008ADE RID: 35550
		// (get) Token: 0x0601B550 RID: 111952 RVA: 0x0096273A File Offset: 0x0096093A
		public static PCID MssGathererServiceFilterProcessesTerminatedSecondary1
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedSecondary1 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedSecondary1 = new PCID(1036371848U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedSecondary1;
			}
		}

		// Token: 0x17008ADF RID: 35551
		// (get) Token: 0x0601B551 RID: 111953 RVA: 0x00962757 File Offset: 0x00960957
		public static PCID MssGathererServiceFilterProcessesTerminatedDedicated1
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedDedicated1 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedDedicated1 = new PCID(223670905U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedDedicated1;
			}
		}

		// Token: 0x17008AE0 RID: 35552
		// (get) Token: 0x0601B552 RID: 111954 RVA: 0x00962774 File Offset: 0x00960974
		public static PCID MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1 = new PCID(640812390U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1;
			}
		}

		// Token: 0x17008AE1 RID: 35553
		// (get) Token: 0x0601B553 RID: 111955 RVA: 0x00962791 File Offset: 0x00960991
		public static PCID MssGathererServiceFilterProcessesTerminated2
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminated2 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminated2 = new PCID(1246410787U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminated2;
			}
		}

		// Token: 0x17008AE2 RID: 35554
		// (get) Token: 0x0601B554 RID: 111956 RVA: 0x009627AE File Offset: 0x009609AE
		public static PCID MssGathererServiceFilterProcessesTerminatedPrimary2
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedPrimary2 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedPrimary2 = new PCID(1903752270U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedPrimary2;
			}
		}

		// Token: 0x17008AE3 RID: 35555
		// (get) Token: 0x0601B555 RID: 111957 RVA: 0x009627CB File Offset: 0x009609CB
		public static PCID MssGathererServiceFilterProcessesTerminatedSecondary2
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedSecondary2 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedSecondary2 = new PCID(547562618U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedSecondary2;
			}
		}

		// Token: 0x17008AE4 RID: 35556
		// (get) Token: 0x0601B556 RID: 111958 RVA: 0x009627E8 File Offset: 0x009609E8
		public static PCID MssGathererServiceFilterProcessesTerminatedDedicated2
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedDedicated2 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedDedicated2 = new PCID(271716743U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedDedicated2;
			}
		}

		// Token: 0x17008AE5 RID: 35557
		// (get) Token: 0x0601B557 RID: 111959 RVA: 0x00962805 File Offset: 0x00960A05
		public static PCID MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2
		{
			get
			{
				if (PCID._MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2 == null)
				{
					PCID._MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2 = new PCID(995419800U);
				}
				return PCID._MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2;
			}
		}

		// Token: 0x17008AE6 RID: 35558
		// (get) Token: 0x0601B558 RID: 111960 RVA: 0x00962822 File Offset: 0x00960A22
		public static PCID MssGathererServiceServerObjects
		{
			get
			{
				if (PCID._MssGathererServiceServerObjects == null)
				{
					PCID._MssGathererServiceServerObjects = new PCID(591107900U);
				}
				return PCID._MssGathererServiceServerObjects;
			}
		}

		// Token: 0x17008AE7 RID: 35559
		// (get) Token: 0x0601B559 RID: 111961 RVA: 0x0096283F File Offset: 0x00960A3F
		public static PCID MssGathererServiceServerObjectsCreated
		{
			get
			{
				if (PCID._MssGathererServiceServerObjectsCreated == null)
				{
					PCID._MssGathererServiceServerObjectsCreated = new PCID(305230651U);
				}
				return PCID._MssGathererServiceServerObjectsCreated;
			}
		}

		// Token: 0x17008AE8 RID: 35560
		// (get) Token: 0x0601B55A RID: 111962 RVA: 0x0096285C File Offset: 0x00960A5C
		public static PCID MssGathererServiceDocumentsFiltered
		{
			get
			{
				if (PCID._MssGathererServiceDocumentsFiltered == null)
				{
					PCID._MssGathererServiceDocumentsFiltered = new PCID(1055384908U);
				}
				return PCID._MssGathererServiceDocumentsFiltered;
			}
		}

		// Token: 0x17008AE9 RID: 35561
		// (get) Token: 0x0601B55B RID: 111963 RVA: 0x00962879 File Offset: 0x00960A79
		public static PCID MssGathererServiceDocumentsFilteredPerSec
		{
			get
			{
				if (PCID._MssGathererServiceDocumentsFilteredPerSec == null)
				{
					PCID._MssGathererServiceDocumentsFilteredPerSec = new PCID(1476829675U);
				}
				return PCID._MssGathererServiceDocumentsFilteredPerSec;
			}
		}

		// Token: 0x17008AEA RID: 35562
		// (get) Token: 0x0601B55C RID: 111964 RVA: 0x00962896 File Offset: 0x00960A96
		public static PCID MssGathererServiceFilteredSuccess
		{
			get
			{
				if (PCID._MssGathererServiceFilteredSuccess == null)
				{
					PCID._MssGathererServiceFilteredSuccess = new PCID(1153230495U);
				}
				return PCID._MssGathererServiceFilteredSuccess;
			}
		}

		// Token: 0x17008AEB RID: 35563
		// (get) Token: 0x0601B55D RID: 111965 RVA: 0x009628B3 File Offset: 0x00960AB3
		public static PCID MssGathererServiceFilteredSuccessPerSec
		{
			get
			{
				if (PCID._MssGathererServiceFilteredSuccessPerSec == null)
				{
					PCID._MssGathererServiceFilteredSuccessPerSec = new PCID(1027429117U);
				}
				return PCID._MssGathererServiceFilteredSuccessPerSec;
			}
		}

		// Token: 0x17008AEC RID: 35564
		// (get) Token: 0x0601B55E RID: 111966 RVA: 0x009628D0 File Offset: 0x00960AD0
		public static PCID MssGathererServiceTotalRobotsRequests
		{
			get
			{
				if (PCID._MssGathererServiceTotalRobotsRequests == null)
				{
					PCID._MssGathererServiceTotalRobotsRequests = new PCID(339455383U);
				}
				return PCID._MssGathererServiceTotalRobotsRequests;
			}
		}

		// Token: 0x17008AED RID: 35565
		// (get) Token: 0x0601B55F RID: 111967 RVA: 0x009628ED File Offset: 0x00960AED
		public static PCID MssGathererServiceTimeouts
		{
			get
			{
				if (PCID._MssGathererServiceTimeouts == null)
				{
					PCID._MssGathererServiceTimeouts = new PCID(1893083002U);
				}
				return PCID._MssGathererServiceTimeouts;
			}
		}

		// Token: 0x17008AEE RID: 35566
		// (get) Token: 0x0601B560 RID: 111968 RVA: 0x0096290A File Offset: 0x00960B0A
		public static PCID MssGathererServiceServersCurrentlyUnavailable
		{
			get
			{
				if (PCID._MssGathererServiceServersCurrentlyUnavailable == null)
				{
					PCID._MssGathererServiceServersCurrentlyUnavailable = new PCID(1712647570U);
				}
				return PCID._MssGathererServiceServersCurrentlyUnavailable;
			}
		}

		// Token: 0x17008AEF RID: 35567
		// (get) Token: 0x0601B561 RID: 111969 RVA: 0x00962927 File Offset: 0x00960B27
		public static PCID MssGathererServiceServersUnavailable
		{
			get
			{
				if (PCID._MssGathererServiceServersUnavailable == null)
				{
					PCID._MssGathererServiceServersUnavailable = new PCID(413113126U);
				}
				return PCID._MssGathererServiceServersUnavailable;
			}
		}

		// Token: 0x17008AF0 RID: 35568
		// (get) Token: 0x0601B562 RID: 111970 RVA: 0x00962944 File Offset: 0x00960B44
		public static PCID MssGathererServiceThreadsExecutingRequests
		{
			get
			{
				if (PCID._MssGathererServiceThreadsExecutingRequests == null)
				{
					PCID._MssGathererServiceThreadsExecutingRequests = new PCID(1488728434U);
				}
				return PCID._MssGathererServiceThreadsExecutingRequests;
			}
		}

		// Token: 0x17008AF1 RID: 35569
		// (get) Token: 0x0601B563 RID: 111971 RVA: 0x00962961 File Offset: 0x00960B61
		public static PCID MssGathererServiceRequestsBytesGET
		{
			get
			{
				if (PCID._MssGathererServiceRequestsBytesGET == null)
				{
					PCID._MssGathererServiceRequestsBytesGET = new PCID(1397042373U);
				}
				return PCID._MssGathererServiceRequestsBytesGET;
			}
		}

		// Token: 0x17008AF2 RID: 35570
		// (get) Token: 0x0601B564 RID: 111972 RVA: 0x0096297E File Offset: 0x00960B7E
		public static PCID MssGathererServiceThreadsWaitingPipe
		{
			get
			{
				if (PCID._MssGathererServiceThreadsWaitingPipe == null)
				{
					PCID._MssGathererServiceThreadsWaitingPipe = new PCID(1922940214U);
				}
				return PCID._MssGathererServiceThreadsWaitingPipe;
			}
		}

		// Token: 0x17008AF3 RID: 35571
		// (get) Token: 0x0601B565 RID: 111973 RVA: 0x0096299B File Offset: 0x00960B9B
		public static PCID MssGathererServiceRequestsBytesPOST
		{
			get
			{
				if (PCID._MssGathererServiceRequestsBytesPOST == null)
				{
					PCID._MssGathererServiceRequestsBytesPOST = new PCID(876394762U);
				}
				return PCID._MssGathererServiceRequestsBytesPOST;
			}
		}

		// Token: 0x17008AF4 RID: 35572
		// (get) Token: 0x0601B566 RID: 111974 RVA: 0x009629B8 File Offset: 0x00960BB8
		public static PCID MssGathererServiceRequestsBytesTotal
		{
			get
			{
				if (PCID._MssGathererServiceRequestsBytesTotal == null)
				{
					PCID._MssGathererServiceRequestsBytesTotal = new PCID(382106110U);
				}
				return PCID._MssGathererServiceRequestsBytesTotal;
			}
		}

		// Token: 0x17008AF5 RID: 35573
		// (get) Token: 0x0601B567 RID: 111975 RVA: 0x009629D5 File Offset: 0x00960BD5
		public static PCID MssGathererServiceRequestsBytesTotalPerSec
		{
			get
			{
				if (PCID._MssGathererServiceRequestsBytesTotalPerSec == null)
				{
					PCID._MssGathererServiceRequestsBytesTotalPerSec = new PCID(1378598392U);
				}
				return PCID._MssGathererServiceRequestsBytesTotalPerSec;
			}
		}

		// Token: 0x17008AF6 RID: 35574
		// (get) Token: 0x0601B568 RID: 111976 RVA: 0x009629F2 File Offset: 0x00960BF2
		public static PCID MssGathererServiceRequestsGET
		{
			get
			{
				if (PCID._MssGathererServiceRequestsGET == null)
				{
					PCID._MssGathererServiceRequestsGET = new PCID(836869032U);
				}
				return PCID._MssGathererServiceRequestsGET;
			}
		}

		// Token: 0x17008AF7 RID: 35575
		// (get) Token: 0x0601B569 RID: 111977 RVA: 0x00962A0F File Offset: 0x00960C0F
		public static PCID MssGathererServiceRequestsPOST
		{
			get
			{
				if (PCID._MssGathererServiceRequestsPOST == null)
				{
					PCID._MssGathererServiceRequestsPOST = new PCID(1869878412U);
				}
				return PCID._MssGathererServiceRequestsPOST;
			}
		}

		// Token: 0x17008AF8 RID: 35576
		// (get) Token: 0x0601B56A RID: 111978 RVA: 0x00962A2C File Offset: 0x00960C2C
		public static PCID MssGathererServiceRequestsTotal
		{
			get
			{
				if (PCID._MssGathererServiceRequestsTotal == null)
				{
					PCID._MssGathererServiceRequestsTotal = new PCID(1584117982U);
				}
				return PCID._MssGathererServiceRequestsTotal;
			}
		}

		// Token: 0x17008AF9 RID: 35577
		// (get) Token: 0x0601B56B RID: 111979 RVA: 0x00962A49 File Offset: 0x00960C49
		public static PCID MssGathererServiceRequestsTotalPerSec
		{
			get
			{
				if (PCID._MssGathererServiceRequestsTotalPerSec == null)
				{
					PCID._MssGathererServiceRequestsTotalPerSec = new PCID(2039303829U);
				}
				return PCID._MssGathererServiceRequestsTotalPerSec;
			}
		}

		// Token: 0x17008AFA RID: 35578
		// (get) Token: 0x0601B56C RID: 111980 RVA: 0x00962A66 File Offset: 0x00960C66
		public static PCID MssGathererServiceRequestsTimeGET
		{
			get
			{
				if (PCID._MssGathererServiceRequestsTimeGET == null)
				{
					PCID._MssGathererServiceRequestsTimeGET = new PCID(436676414U);
				}
				return PCID._MssGathererServiceRequestsTimeGET;
			}
		}

		// Token: 0x17008AFB RID: 35579
		// (get) Token: 0x0601B56D RID: 111981 RVA: 0x00962A83 File Offset: 0x00960C83
		public static PCID MssGathererServiceRequestsTimePOST
		{
			get
			{
				if (PCID._MssGathererServiceRequestsTimePOST == null)
				{
					PCID._MssGathererServiceRequestsTimePOST = new PCID(1983318664U);
				}
				return PCID._MssGathererServiceRequestsTimePOST;
			}
		}

		// Token: 0x17008AFC RID: 35580
		// (get) Token: 0x0601B56E RID: 111982 RVA: 0x00962AA0 File Offset: 0x00960CA0
		public static PCID MssGathererServiceRequestsTimeTotal
		{
			get
			{
				if (PCID._MssGathererServiceRequestsTimeTotal == null)
				{
					PCID._MssGathererServiceRequestsTimeTotal = new PCID(494255097U);
				}
				return PCID._MssGathererServiceRequestsTimeTotal;
			}
		}

		// Token: 0x17008AFD RID: 35581
		// (get) Token: 0x0601B56F RID: 111983 RVA: 0x00962ABD File Offset: 0x00960CBD
		public static PCID MssGathererServiceRequestsTimeTotalAvg
		{
			get
			{
				if (PCID._MssGathererServiceRequestsTimeTotalAvg == null)
				{
					PCID._MssGathererServiceRequestsTimeTotalAvg = new PCID(1330070722U);
				}
				return PCID._MssGathererServiceRequestsTimeTotalAvg;
			}
		}

		// Token: 0x17008AFE RID: 35582
		// (get) Token: 0x0601B570 RID: 111984 RVA: 0x00962ADA File Offset: 0x00960CDA
		public static PCID AdditionalCounter53
		{
			get
			{
				if (PCID._AdditionalCounter53 == null)
				{
					PCID._AdditionalCounter53 = new PCID(615267155U);
				}
				return PCID._AdditionalCounter53;
			}
		}

		// Token: 0x17008AFF RID: 35583
		// (get) Token: 0x0601B571 RID: 111985 RVA: 0x00962AF7 File Offset: 0x00960CF7
		public static PCID AdditionalCounter54
		{
			get
			{
				if (PCID._AdditionalCounter54 == null)
				{
					PCID._AdditionalCounter54 = new PCID(356753925U);
				}
				return PCID._AdditionalCounter54;
			}
		}

		// Token: 0x17008B00 RID: 35584
		// (get) Token: 0x0601B572 RID: 111986 RVA: 0x00962B14 File Offset: 0x00960D14
		public static PCID AdditionalCounter55
		{
			get
			{
				if (PCID._AdditionalCounter55 == null)
				{
					PCID._AdditionalCounter55 = new PCID(509738159U);
				}
				return PCID._AdditionalCounter55;
			}
		}

		// Token: 0x17008B01 RID: 35585
		// (get) Token: 0x0601B573 RID: 111987 RVA: 0x00962B31 File Offset: 0x00960D31
		public static PCID MssGathererServiceGlobalCacheScopes
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheScopes == null)
				{
					PCID._MssGathererServiceGlobalCacheScopes = new PCID(418116303U);
				}
				return PCID._MssGathererServiceGlobalCacheScopes;
			}
		}

		// Token: 0x17008B02 RID: 35586
		// (get) Token: 0x0601B574 RID: 111988 RVA: 0x00962B4E File Offset: 0x00960D4E
		public static PCID MssGathererServiceGlobalCacheSiteCollections
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheSiteCollections == null)
				{
					PCID._MssGathererServiceGlobalCacheSiteCollections = new PCID(1187076143U);
				}
				return PCID._MssGathererServiceGlobalCacheSiteCollections;
			}
		}

		// Token: 0x17008B03 RID: 35587
		// (get) Token: 0x0601B575 RID: 111989 RVA: 0x00962B6B File Offset: 0x00960D6B
		public static PCID MssGathererServiceGlobalCacheSites
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheSites == null)
				{
					PCID._MssGathererServiceGlobalCacheSites = new PCID(794535626U);
				}
				return PCID._MssGathererServiceGlobalCacheSites;
			}
		}

		// Token: 0x17008B04 RID: 35588
		// (get) Token: 0x0601B576 RID: 111990 RVA: 0x00962B88 File Offset: 0x00960D88
		public static PCID MssGathererServiceGlobalCacheLists
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheLists == null)
				{
					PCID._MssGathererServiceGlobalCacheLists = new PCID(1413097240U);
				}
				return PCID._MssGathererServiceGlobalCacheLists;
			}
		}

		// Token: 0x17008B05 RID: 35589
		// (get) Token: 0x0601B577 RID: 111991 RVA: 0x00962BA5 File Offset: 0x00960DA5
		public static PCID MssGathererServiceGlobalCacheObjects
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheObjects == null)
				{
					PCID._MssGathererServiceGlobalCacheObjects = new PCID(1243914333U);
				}
				return PCID._MssGathererServiceGlobalCacheObjects;
			}
		}

		// Token: 0x17008B06 RID: 35590
		// (get) Token: 0x0601B578 RID: 111992 RVA: 0x00962BC2 File Offset: 0x00960DC2
		public static PCID MssGathererServiceGlobalCacheSize
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheSize == null)
				{
					PCID._MssGathererServiceGlobalCacheSize = new PCID(1203845645U);
				}
				return PCID._MssGathererServiceGlobalCacheSize;
			}
		}

		// Token: 0x17008B07 RID: 35591
		// (get) Token: 0x0601B579 RID: 111993 RVA: 0x00962BDF File Offset: 0x00960DDF
		public static PCID MssGathererServiceGlobalCacheHits
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheHits == null)
				{
					PCID._MssGathererServiceGlobalCacheHits = new PCID(2122874644U);
				}
				return PCID._MssGathererServiceGlobalCacheHits;
			}
		}

		// Token: 0x17008B08 RID: 35592
		// (get) Token: 0x0601B57A RID: 111994 RVA: 0x00962BFC File Offset: 0x00960DFC
		public static PCID MssGathererServiceGlobalCacheMisses
		{
			get
			{
				if (PCID._MssGathererServiceGlobalCacheMisses == null)
				{
					PCID._MssGathererServiceGlobalCacheMisses = new PCID(241110433U);
				}
				return PCID._MssGathererServiceGlobalCacheMisses;
			}
		}

		// Token: 0x17008B09 RID: 35593
		// (get) Token: 0x0601B57B RID: 111995 RVA: 0x00962C19 File Offset: 0x00960E19
		public static PCID MssGathererServiceNumObjectCaches
		{
			get
			{
				if (PCID._MssGathererServiceNumObjectCaches == null)
				{
					PCID._MssGathererServiceNumObjectCaches = new PCID(981449945U);
				}
				return PCID._MssGathererServiceNumObjectCaches;
			}
		}

		// Token: 0x17008B0A RID: 35594
		// (get) Token: 0x0601B57C RID: 111996 RVA: 0x00962C36 File Offset: 0x00960E36
		public static PCID MssGathererServiceOneNoteSectionsTotal
		{
			get
			{
				if (PCID._MssGathererServiceOneNoteSectionsTotal == null)
				{
					PCID._MssGathererServiceOneNoteSectionsTotal = new PCID(1486048788U);
				}
				return PCID._MssGathererServiceOneNoteSectionsTotal;
			}
		}

		// Token: 0x17008B0B RID: 35595
		// (get) Token: 0x0601B57D RID: 111997 RVA: 0x00962C53 File Offset: 0x00960E53
		public static PCID MssGathererServiceOneNotePagesTotal
		{
			get
			{
				if (PCID._MssGathererServiceOneNotePagesTotal == null)
				{
					PCID._MssGathererServiceOneNotePagesTotal = new PCID(450781757U);
				}
				return PCID._MssGathererServiceOneNotePagesTotal;
			}
		}

		// Token: 0x17008B0C RID: 35596
		// (get) Token: 0x0601B57E RID: 111998 RVA: 0x00962C70 File Offset: 0x00960E70
		public static PCID MssGathererServiceOneNotePageListItemXMLHits
		{
			get
			{
				if (PCID._MssGathererServiceOneNotePageListItemXMLHits == null)
				{
					PCID._MssGathererServiceOneNotePageListItemXMLHits = new PCID(1720697206U);
				}
				return PCID._MssGathererServiceOneNotePageListItemXMLHits;
			}
		}

		// Token: 0x17008B0D RID: 35597
		// (get) Token: 0x0601B57F RID: 111999 RVA: 0x00962C8D File Offset: 0x00960E8D
		public static PCID MssGathererServiceOneNotePageListItemXMLMisses
		{
			get
			{
				if (PCID._MssGathererServiceOneNotePageListItemXMLMisses == null)
				{
					PCID._MssGathererServiceOneNotePageListItemXMLMisses = new PCID(1338865940U);
				}
				return PCID._MssGathererServiceOneNotePageListItemXMLMisses;
			}
		}

		// Token: 0x17008B0E RID: 35598
		// (get) Token: 0x0601B580 RID: 112000 RVA: 0x00962CAA File Offset: 0x00960EAA
		public static PCID MssGathererServiceOneNotePageDataHits
		{
			get
			{
				if (PCID._MssGathererServiceOneNotePageDataHits == null)
				{
					PCID._MssGathererServiceOneNotePageDataHits = new PCID(1086535717U);
				}
				return PCID._MssGathererServiceOneNotePageDataHits;
			}
		}

		// Token: 0x17008B0F RID: 35599
		// (get) Token: 0x0601B581 RID: 112001 RVA: 0x00962CC7 File Offset: 0x00960EC7
		public static PCID MssGathererServiceOneNotePageDataMisses
		{
			get
			{
				if (PCID._MssGathererServiceOneNotePageDataMisses == null)
				{
					PCID._MssGathererServiceOneNotePageDataMisses = new PCID(1232578792U);
				}
				return PCID._MssGathererServiceOneNotePageDataMisses;
			}
		}

		// Token: 0x17008B10 RID: 35600
		// (get) Token: 0x0601B582 RID: 112002 RVA: 0x00962CE4 File Offset: 0x00960EE4
		public static PCID MssGathererServiceOneNotePageDataMissesDouble
		{
			get
			{
				if (PCID._MssGathererServiceOneNotePageDataMissesDouble == null)
				{
					PCID._MssGathererServiceOneNotePageDataMissesDouble = new PCID(1670460084U);
				}
				return PCID._MssGathererServiceOneNotePageDataMissesDouble;
			}
		}

		// Token: 0x17008B11 RID: 35601
		// (get) Token: 0x0601B583 RID: 112003 RVA: 0x00962D01 File Offset: 0x00960F01
		public static PCID MssGathererLinksProcessed
		{
			get
			{
				if (PCID._MssGathererLinksProcessed == null)
				{
					PCID._MssGathererLinksProcessed = new PCID(469610074U);
				}
				return PCID._MssGathererLinksProcessed;
			}
		}

		// Token: 0x17008B12 RID: 35602
		// (get) Token: 0x0601B584 RID: 112004 RVA: 0x00962D1E File Offset: 0x00960F1E
		public static PCID MssGathererLinksWaiting
		{
			get
			{
				if (PCID._MssGathererLinksWaiting == null)
				{
					PCID._MssGathererLinksWaiting = new PCID(901433013U);
				}
				return PCID._MssGathererLinksWaiting;
			}
		}

		// Token: 0x17008B13 RID: 35603
		// (get) Token: 0x0601B585 RID: 112005 RVA: 0x00962D3B File Offset: 0x00960F3B
		public static PCID MssGathererDocumentsInCrawlQueue
		{
			get
			{
				if (PCID._MssGathererDocumentsInCrawlQueue == null)
				{
					PCID._MssGathererDocumentsInCrawlQueue = new PCID(961975766U);
				}
				return PCID._MssGathererDocumentsInCrawlQueue;
			}
		}

		// Token: 0x17008B14 RID: 35604
		// (get) Token: 0x0601B586 RID: 112006 RVA: 0x00962D58 File Offset: 0x00960F58
		public static PCID MssGathererDocumentsInHistory
		{
			get
			{
				if (PCID._MssGathererDocumentsInHistory == null)
				{
					PCID._MssGathererDocumentsInHistory = new PCID(520876849U);
				}
				return PCID._MssGathererDocumentsInHistory;
			}
		}

		// Token: 0x17008B15 RID: 35605
		// (get) Token: 0x0601B587 RID: 112007 RVA: 0x00962D75 File Offset: 0x00960F75
		public static PCID MssGathererDatabaseSize
		{
			get
			{
				if (PCID._MssGathererDatabaseSize == null)
				{
					PCID._MssGathererDatabaseSize = new PCID(2108191414U);
				}
				return PCID._MssGathererDatabaseSize;
			}
		}

		// Token: 0x17008B16 RID: 35606
		// (get) Token: 0x0601B588 RID: 112008 RVA: 0x00962D92 File Offset: 0x00960F92
		public static PCID MssGathererLinksTasks
		{
			get
			{
				if (PCID._MssGathererLinksTasks == null)
				{
					PCID._MssGathererLinksTasks = new PCID(791129526U);
				}
				return PCID._MssGathererLinksTasks;
			}
		}

		// Token: 0x17008B17 RID: 35607
		// (get) Token: 0x0601B589 RID: 112009 RVA: 0x00962DAF File Offset: 0x00960FAF
		public static PCID AdditionalCounter68
		{
			get
			{
				if (PCID._AdditionalCounter68 == null)
				{
					PCID._AdditionalCounter68 = new PCID(104586854U);
				}
				return PCID._AdditionalCounter68;
			}
		}

		// Token: 0x17008B18 RID: 35608
		// (get) Token: 0x0601B58A RID: 112010 RVA: 0x00962DCC File Offset: 0x00960FCC
		public static PCID AdditionalCounter69
		{
			get
			{
				if (PCID._AdditionalCounter69 == null)
				{
					PCID._AdditionalCounter69 = new PCID(219775180U);
				}
				return PCID._AdditionalCounter69;
			}
		}

		// Token: 0x17008B19 RID: 35609
		// (get) Token: 0x0601B58B RID: 112011 RVA: 0x00962DE9 File Offset: 0x00960FE9
		public static PCID AdditionalCounter70
		{
			get
			{
				if (PCID._AdditionalCounter70 == null)
				{
					PCID._AdditionalCounter70 = new PCID(2104985023U);
				}
				return PCID._AdditionalCounter70;
			}
		}

		// Token: 0x17008B1A RID: 35610
		// (get) Token: 0x0601B58C RID: 112012 RVA: 0x00962E06 File Offset: 0x00961006
		public static PCID AdditionalCounter71
		{
			get
			{
				if (PCID._AdditionalCounter71 == null)
				{
					PCID._AdditionalCounter71 = new PCID(1985338133U);
				}
				return PCID._AdditionalCounter71;
			}
		}

		// Token: 0x17008B1B RID: 35611
		// (get) Token: 0x0601B58D RID: 112013 RVA: 0x00962E23 File Offset: 0x00961023
		public static PCID AdditionalCounter72
		{
			get
			{
				if (PCID._AdditionalCounter72 == null)
				{
					PCID._AdditionalCounter72 = new PCID(1798519019U);
				}
				return PCID._AdditionalCounter72;
			}
		}

		// Token: 0x17008B1C RID: 35612
		// (get) Token: 0x0601B58E RID: 112014 RVA: 0x00962E40 File Offset: 0x00961040
		public static PCID AdditionalCounter73
		{
			get
			{
				if (PCID._AdditionalCounter73 == null)
				{
					PCID._AdditionalCounter73 = new PCID(1611753025U);
				}
				return PCID._AdditionalCounter73;
			}
		}

		// Token: 0x17008B1D RID: 35613
		// (get) Token: 0x0601B58F RID: 112015 RVA: 0x00962E5D File Offset: 0x0096105D
		public static PCID AdditionalCounter74
		{
			get
			{
				if (PCID._AdditionalCounter74 == null)
				{
					PCID._AdditionalCounter74 = new PCID(1375665943U);
				}
				return PCID._AdditionalCounter74;
			}
		}

		// Token: 0x17008B1E RID: 35614
		// (get) Token: 0x0601B590 RID: 112016 RVA: 0x00962E7A File Offset: 0x0096107A
		public static PCID AdditionalCounter75
		{
			get
			{
				if (PCID._AdditionalCounter75 == null)
				{
					PCID._AdditionalCounter75 = new PCID(1524408765U);
				}
				return PCID._AdditionalCounter75;
			}
		}

		// Token: 0x17008B1F RID: 35615
		// (get) Token: 0x0601B591 RID: 112017 RVA: 0x00962E97 File Offset: 0x00961097
		public static PCID MssContentPIAvgBatchDocumentCount
		{
			get
			{
				if (PCID._MssContentPIAvgBatchDocumentCount == null)
				{
					PCID._MssContentPIAvgBatchDocumentCount = new PCID(405310614U);
				}
				return PCID._MssContentPIAvgBatchDocumentCount;
			}
		}

		// Token: 0x17008B20 RID: 35616
		// (get) Token: 0x0601B592 RID: 112018 RVA: 0x00962EB4 File Offset: 0x009610B4
		public static PCID MssContentPIAvgBatchDocumentCount_recent
		{
			get
			{
				if (PCID._MssContentPIAvgBatchDocumentCount_recent == null)
				{
					PCID._MssContentPIAvgBatchDocumentCount_recent = new PCID(942575804U);
				}
				return PCID._MssContentPIAvgBatchDocumentCount_recent;
			}
		}

		// Token: 0x17008B21 RID: 35617
		// (get) Token: 0x0601B593 RID: 112019 RVA: 0x00962ED1 File Offset: 0x009610D1
		public static PCID MssContentPIAvgBatchSize
		{
			get
			{
				if (PCID._MssContentPIAvgBatchSize == null)
				{
					PCID._MssContentPIAvgBatchSize = new PCID(845193482U);
				}
				return PCID._MssContentPIAvgBatchSize;
			}
		}

		// Token: 0x17008B22 RID: 35618
		// (get) Token: 0x0601B594 RID: 112020 RVA: 0x00962EEE File Offset: 0x009610EE
		public static PCID MssContentPIAvgBatchSize_recent
		{
			get
			{
				if (PCID._MssContentPIAvgBatchSize_recent == null)
				{
					PCID._MssContentPIAvgBatchSize_recent = new PCID(1078942587U);
				}
				return PCID._MssContentPIAvgBatchSize_recent;
			}
		}

		// Token: 0x17008B23 RID: 35619
		// (get) Token: 0x0601B595 RID: 112021 RVA: 0x00962F0B File Offset: 0x0096110B
		public static PCID MssContentPIAvgCallbackTime
		{
			get
			{
				if (PCID._MssContentPIAvgCallbackTime == null)
				{
					PCID._MssContentPIAvgCallbackTime = new PCID(2026103772U);
				}
				return PCID._MssContentPIAvgCallbackTime;
			}
		}

		// Token: 0x17008B24 RID: 35620
		// (get) Token: 0x0601B596 RID: 112022 RVA: 0x00962F28 File Offset: 0x00961128
		public static PCID MssContentPIAvgCallbackTime_recent
		{
			get
			{
				if (PCID._MssContentPIAvgCallbackTime_recent == null)
				{
					PCID._MssContentPIAvgCallbackTime_recent = new PCID(544226346U);
				}
				return PCID._MssContentPIAvgCallbackTime_recent;
			}
		}

		// Token: 0x17008B25 RID: 35621
		// (get) Token: 0x0601B597 RID: 112023 RVA: 0x00962F45 File Offset: 0x00961145
		public static PCID MssContentPIAvgSubmitTime
		{
			get
			{
				if (PCID._MssContentPIAvgSubmitTime == null)
				{
					PCID._MssContentPIAvgSubmitTime = new PCID(604648076U);
				}
				return PCID._MssContentPIAvgSubmitTime;
			}
		}

		// Token: 0x17008B26 RID: 35622
		// (get) Token: 0x0601B598 RID: 112024 RVA: 0x00962F62 File Offset: 0x00961162
		public static PCID MssContentPIAvgSubmitTime_recent
		{
			get
			{
				if (PCID._MssContentPIAvgSubmitTime_recent == null)
				{
					PCID._MssContentPIAvgSubmitTime_recent = new PCID(1123165106U);
				}
				return PCID._MssContentPIAvgSubmitTime_recent;
			}
		}

		// Token: 0x17008B27 RID: 35623
		// (get) Token: 0x0601B599 RID: 112025 RVA: 0x00962F7F File Offset: 0x0096117F
		public static PCID MssContentPIBatchesReadyByDocumentCount
		{
			get
			{
				if (PCID._MssContentPIBatchesReadyByDocumentCount == null)
				{
					PCID._MssContentPIBatchesReadyByDocumentCount = new PCID(892444089U);
				}
				return PCID._MssContentPIBatchesReadyByDocumentCount;
			}
		}

		// Token: 0x17008B28 RID: 35624
		// (get) Token: 0x0601B59A RID: 112026 RVA: 0x00962F9C File Offset: 0x0096119C
		public static PCID MssContentPIBatchesReadyBySize
		{
			get
			{
				if (PCID._MssContentPIBatchesReadyBySize == null)
				{
					PCID._MssContentPIBatchesReadyBySize = new PCID(1742552034U);
				}
				return PCID._MssContentPIBatchesReadyBySize;
			}
		}

		// Token: 0x17008B29 RID: 35625
		// (get) Token: 0x0601B59B RID: 112027 RVA: 0x00962FB9 File Offset: 0x009611B9
		public static PCID MssContentPIBatchesReadyByTimeout
		{
			get
			{
				if (PCID._MssContentPIBatchesReadyByTimeout == null)
				{
					PCID._MssContentPIBatchesReadyByTimeout = new PCID(1394887527U);
				}
				return PCID._MssContentPIBatchesReadyByTimeout;
			}
		}

		// Token: 0x17008B2A RID: 35626
		// (get) Token: 0x0601B59C RID: 112028 RVA: 0x00962FD6 File Offset: 0x009611D6
		public static PCID MssContentPIBatchesSingleDocument
		{
			get
			{
				if (PCID._MssContentPIBatchesSingleDocument == null)
				{
					PCID._MssContentPIBatchesSingleDocument = new PCID(956152740U);
				}
				return PCID._MssContentPIBatchesSingleDocument;
			}
		}

		// Token: 0x17008B2B RID: 35627
		// (get) Token: 0x0601B59D RID: 112029 RVA: 0x00962FF3 File Offset: 0x009611F3
		public static PCID MssContentPICSSReconnects
		{
			get
			{
				if (PCID._MssContentPICSSReconnects == null)
				{
					PCID._MssContentPICSSReconnects = new PCID(103492992U);
				}
				return PCID._MssContentPICSSReconnects;
			}
		}

		// Token: 0x17008B2C RID: 35628
		// (get) Token: 0x0601B59E RID: 112030 RVA: 0x00963010 File Offset: 0x00961210
		public static PCID MssContentPICTSSessionRefresh
		{
			get
			{
				if (PCID._MssContentPICTSSessionRefresh == null)
				{
					PCID._MssContentPICTSSessionRefresh = new PCID(319700049U);
				}
				return PCID._MssContentPICTSSessionRefresh;
			}
		}

		// Token: 0x17008B2D RID: 35629
		// (get) Token: 0x0601B59F RID: 112031 RVA: 0x0096302D File Offset: 0x0096122D
		public static PCID MssContentPICTSSessionCreated
		{
			get
			{
				if (PCID._MssContentPICTSSessionCreated == null)
				{
					PCID._MssContentPICTSSessionCreated = new PCID(772938512U);
				}
				return PCID._MssContentPICTSSessionCreated;
			}
		}

		// Token: 0x17008B2E RID: 35630
		// (get) Token: 0x0601B5A0 RID: 112032 RVA: 0x0096304A File Offset: 0x0096124A
		public static PCID MssContentPICTSSessionClosed
		{
			get
			{
				if (PCID._MssContentPICTSSessionClosed == null)
				{
					PCID._MssContentPICTSSessionClosed = new PCID(1031678689U);
				}
				return PCID._MssContentPICTSSessionClosed;
			}
		}

		// Token: 0x17008B2F RID: 35631
		// (get) Token: 0x0601B5A1 RID: 112033 RVA: 0x00963067 File Offset: 0x00961267
		public static PCID MssContentPICTSSessionLost
		{
			get
			{
				if (PCID._MssContentPICTSSessionLost == null)
				{
					PCID._MssContentPICTSSessionLost = new PCID(1243112032U);
				}
				return PCID._MssContentPICTSSessionLost;
			}
		}

		// Token: 0x17008B30 RID: 35632
		// (get) Token: 0x0601B5A2 RID: 112034 RVA: 0x00963084 File Offset: 0x00961284
		public static PCID MssContentPICTSSessionDocumentLost
		{
			get
			{
				if (PCID._MssContentPICTSSessionDocumentLost == null)
				{
					PCID._MssContentPICTSSessionDocumentLost = new PCID(486446905U);
				}
				return PCID._MssContentPICTSSessionDocumentLost;
			}
		}

		// Token: 0x17008B31 RID: 35633
		// (get) Token: 0x0601B5A3 RID: 112035 RVA: 0x009630A1 File Offset: 0x009612A1
		public static PCID MssContentPICTSSessionNoCallbacks
		{
			get
			{
				if (PCID._MssContentPICTSSessionNoCallbacks == null)
				{
					PCID._MssContentPICTSSessionNoCallbacks = new PCID(1027532740U);
				}
				return PCID._MssContentPICTSSessionNoCallbacks;
			}
		}

		// Token: 0x17008B32 RID: 35634
		// (get) Token: 0x0601B5A4 RID: 112036 RVA: 0x009630BE File Offset: 0x009612BE
		public static PCID MssContentPIDocumentsFailedCallback
		{
			get
			{
				if (PCID._MssContentPIDocumentsFailedCallback == null)
				{
					PCID._MssContentPIDocumentsFailedCallback = new PCID(431804015U);
				}
				return PCID._MssContentPIDocumentsFailedCallback;
			}
		}

		// Token: 0x17008B33 RID: 35635
		// (get) Token: 0x0601B5A5 RID: 112037 RVA: 0x009630DB File Offset: 0x009612DB
		public static PCID MssContentPIDocumentsFailedInSubmit
		{
			get
			{
				if (PCID._MssContentPIDocumentsFailedInSubmit == null)
				{
					PCID._MssContentPIDocumentsFailedInSubmit = new PCID(1391270990U);
				}
				return PCID._MssContentPIDocumentsFailedInSubmit;
			}
		}

		// Token: 0x17008B34 RID: 35636
		// (get) Token: 0x0601B5A6 RID: 112038 RVA: 0x009630F8 File Offset: 0x009612F8
		public static PCID MssContentPIDocumentsLost
		{
			get
			{
				if (PCID._MssContentPIDocumentsLost == null)
				{
					PCID._MssContentPIDocumentsLost = new PCID(1183308718U);
				}
				return PCID._MssContentPIDocumentsLost;
			}
		}

		// Token: 0x17008B35 RID: 35637
		// (get) Token: 0x0601B5A7 RID: 112039 RVA: 0x00963115 File Offset: 0x00961315
		public static PCID MssContentPIRetriesLostDocuments
		{
			get
			{
				if (PCID._MssContentPIRetriesLostDocuments == null)
				{
					PCID._MssContentPIRetriesLostDocuments = new PCID(444916431U);
				}
				return PCID._MssContentPIRetriesLostDocuments;
			}
		}

		// Token: 0x17008B36 RID: 35638
		// (get) Token: 0x0601B5A8 RID: 112040 RVA: 0x00963132 File Offset: 0x00961332
		public static PCID MssContentPIDocumentsRetriesAfterFailedSubmit
		{
			get
			{
				if (PCID._MssContentPIDocumentsRetriesAfterFailedSubmit == null)
				{
					PCID._MssContentPIDocumentsRetriesAfterFailedSubmit = new PCID(795018483U);
				}
				return PCID._MssContentPIDocumentsRetriesAfterFailedSubmit;
			}
		}

		// Token: 0x17008B37 RID: 35639
		// (get) Token: 0x0601B5A9 RID: 112041 RVA: 0x0096314F File Offset: 0x0096134F
		public static PCID MssContentPIDocumentsRetriesAfterTransientError
		{
			get
			{
				if (PCID._MssContentPIDocumentsRetriesAfterTransientError == null)
				{
					PCID._MssContentPIDocumentsRetriesAfterTransientError = new PCID(685119753U);
				}
				return PCID._MssContentPIDocumentsRetriesAfterTransientError;
			}
		}

		// Token: 0x17008B38 RID: 35640
		// (get) Token: 0x0601B5AA RID: 112042 RVA: 0x0096316C File Offset: 0x0096136C
		public static PCID MssContentPIItemsReady
		{
			get
			{
				if (PCID._MssContentPIItemsReady == null)
				{
					PCID._MssContentPIItemsReady = new PCID(1920568888U);
				}
				return PCID._MssContentPIItemsReady;
			}
		}

		// Token: 0x17008B39 RID: 35641
		// (get) Token: 0x0601B5AB RID: 112043 RVA: 0x00963189 File Offset: 0x00961389
		public static PCID MssContentPIItemsSubmitted
		{
			get
			{
				if (PCID._MssContentPIItemsSubmitted == null)
				{
					PCID._MssContentPIItemsSubmitted = new PCID(651556192U);
				}
				return PCID._MssContentPIItemsSubmitted;
			}
		}

		// Token: 0x17008B3A RID: 35642
		// (get) Token: 0x0601B5AC RID: 112044 RVA: 0x009631A6 File Offset: 0x009613A6
		public static PCID MssContentPIItemsDone
		{
			get
			{
				if (PCID._MssContentPIItemsDone == null)
				{
					PCID._MssContentPIItemsDone = new PCID(1762829146U);
				}
				return PCID._MssContentPIItemsDone;
			}
		}

		// Token: 0x17008B3B RID: 35643
		// (get) Token: 0x0601B5AD RID: 112045 RVA: 0x009631C3 File Offset: 0x009613C3
		public static PCID MssContentPIItemsInPlugin
		{
			get
			{
				if (PCID._MssContentPIItemsInPlugin == null)
				{
					PCID._MssContentPIItemsInPlugin = new PCID(1772737632U);
				}
				return PCID._MssContentPIItemsInPlugin;
			}
		}

		// Token: 0x17008B3C RID: 35644
		// (get) Token: 0x0601B5AE RID: 112046 RVA: 0x009631E0 File Offset: 0x009613E0
		public static PCID MssContentPITimeoutExceptions
		{
			get
			{
				if (PCID._MssContentPITimeoutExceptions == null)
				{
					PCID._MssContentPITimeoutExceptions = new PCID(985645434U);
				}
				return PCID._MssContentPITimeoutExceptions;
			}
		}

		// Token: 0x17008B3D RID: 35645
		// (get) Token: 0x0601B5AF RID: 112047 RVA: 0x009631FD File Offset: 0x009613FD
		public static PCID MssContentPIMetadataBytes
		{
			get
			{
				if (PCID._MssContentPIMetadataBytes == null)
				{
					PCID._MssContentPIMetadataBytes = new PCID(1051764099U);
				}
				return PCID._MssContentPIMetadataBytes;
			}
		}

		// Token: 0x17008B3E RID: 35646
		// (get) Token: 0x0601B5B0 RID: 112048 RVA: 0x0096321A File Offset: 0x0096141A
		public static PCID MssContentPIDocumentBytes
		{
			get
			{
				if (PCID._MssContentPIDocumentBytes == null)
				{
					PCID._MssContentPIDocumentBytes = new PCID(1164946902U);
				}
				return PCID._MssContentPIDocumentBytes;
			}
		}

		// Token: 0x17008B3F RID: 35647
		// (get) Token: 0x0601B5B1 RID: 112049 RVA: 0x00963237 File Offset: 0x00961437
		public static PCID MssAzurePIItemsReady
		{
			get
			{
				if (PCID._MssAzurePIItemsReady == null)
				{
					PCID._MssAzurePIItemsReady = new PCID(1223878669U);
				}
				return PCID._MssAzurePIItemsReady;
			}
		}

		// Token: 0x17008B40 RID: 35648
		// (get) Token: 0x0601B5B2 RID: 112050 RVA: 0x00963254 File Offset: 0x00961454
		public static PCID MssAzurePIItemsSubmitted
		{
			get
			{
				if (PCID._MssAzurePIItemsSubmitted == null)
				{
					PCID._MssAzurePIItemsSubmitted = new PCID(1138828314U);
				}
				return PCID._MssAzurePIItemsSubmitted;
			}
		}

		// Token: 0x17008B41 RID: 35649
		// (get) Token: 0x0601B5B3 RID: 112051 RVA: 0x00963271 File Offset: 0x00961471
		public static PCID MssAzurePIItemsDone
		{
			get
			{
				if (PCID._MssAzurePIItemsDone == null)
				{
					PCID._MssAzurePIItemsDone = new PCID(1713907770U);
				}
				return PCID._MssAzurePIItemsDone;
			}
		}

		// Token: 0x17008B42 RID: 35650
		// (get) Token: 0x0601B5B4 RID: 112052 RVA: 0x0096328E File Offset: 0x0096148E
		public static PCID MssAzurePIItemsRetried
		{
			get
			{
				if (PCID._MssAzurePIItemsRetried == null)
				{
					PCID._MssAzurePIItemsRetried = new PCID(2064252268U);
				}
				return PCID._MssAzurePIItemsRetried;
			}
		}

		// Token: 0x17008B43 RID: 35651
		// (get) Token: 0x0601B5B5 RID: 112053 RVA: 0x009632AB File Offset: 0x009614AB
		public static PCID MssAzurePIBatchesReadySize
		{
			get
			{
				if (PCID._MssAzurePIBatchesReadySize == null)
				{
					PCID._MssAzurePIBatchesReadySize = new PCID(1992591185U);
				}
				return PCID._MssAzurePIBatchesReadySize;
			}
		}

		// Token: 0x17008B44 RID: 35652
		// (get) Token: 0x0601B5B6 RID: 112054 RVA: 0x009632C8 File Offset: 0x009614C8
		public static PCID MssAzurePIBatchesReadyDocCount
		{
			get
			{
				if (PCID._MssAzurePIBatchesReadyDocCount == null)
				{
					PCID._MssAzurePIBatchesReadyDocCount = new PCID(333824121U);
				}
				return PCID._MssAzurePIBatchesReadyDocCount;
			}
		}

		// Token: 0x17008B45 RID: 35653
		// (get) Token: 0x0601B5B7 RID: 112055 RVA: 0x009632E5 File Offset: 0x009614E5
		public static PCID MssAzurePIBatchesReadyTimeout
		{
			get
			{
				if (PCID._MssAzurePIBatchesReadyTimeout == null)
				{
					PCID._MssAzurePIBatchesReadyTimeout = new PCID(395041997U);
				}
				return PCID._MssAzurePIBatchesReadyTimeout;
			}
		}

		// Token: 0x17008B46 RID: 35654
		// (get) Token: 0x0601B5B8 RID: 112056 RVA: 0x00963302 File Offset: 0x00961502
		public static PCID MssAzurePIBatchesRetried
		{
			get
			{
				if (PCID._MssAzurePIBatchesRetried == null)
				{
					PCID._MssAzurePIBatchesRetried = new PCID(1549091174U);
				}
				return PCID._MssAzurePIBatchesRetried;
			}
		}

		// Token: 0x17008B47 RID: 35655
		// (get) Token: 0x0601B5B9 RID: 112057 RVA: 0x0096331F File Offset: 0x0096151F
		public static PCID MssAzurePIBytesSent
		{
			get
			{
				if (PCID._MssAzurePIBytesSent == null)
				{
					PCID._MssAzurePIBytesSent = new PCID(93816153U);
				}
				return PCID._MssAzurePIBytesSent;
			}
		}

		// Token: 0x17008B48 RID: 35656
		// (get) Token: 0x0601B5BA RID: 112058 RVA: 0x0096333C File Offset: 0x0096153C
		public static PCID MssAzurePIItemsFailed
		{
			get
			{
				if (PCID._MssAzurePIItemsFailed == null)
				{
					PCID._MssAzurePIItemsFailed = new PCID(488262029U);
				}
				return PCID._MssAzurePIItemsFailed;
			}
		}

		// Token: 0x17008B49 RID: 35657
		// (get) Token: 0x0601B5BB RID: 112059 RVA: 0x00963359 File Offset: 0x00961559
		public static PCID MssAzurePIThreadsSubmitInProgress
		{
			get
			{
				if (PCID._MssAzurePIThreadsSubmitInProgress == null)
				{
					PCID._MssAzurePIThreadsSubmitInProgress = new PCID(1029534631U);
				}
				return PCID._MssAzurePIThreadsSubmitInProgress;
			}
		}

		// Token: 0x17008B4A RID: 35658
		// (get) Token: 0x0601B5BC RID: 112060 RVA: 0x00963376 File Offset: 0x00961576
		public static PCID MssAzurePIBatchesDone
		{
			get
			{
				if (PCID._MssAzurePIBatchesDone == null)
				{
					PCID._MssAzurePIBatchesDone = new PCID(1938641642U);
				}
				return PCID._MssAzurePIBatchesDone;
			}
		}

		// Token: 0x17008B4B RID: 35659
		// (get) Token: 0x0601B5BD RID: 112061 RVA: 0x00963393 File Offset: 0x00961593
		public static PCID MssAzurePIAverageBatchSubmitTime
		{
			get
			{
				if (PCID._MssAzurePIAverageBatchSubmitTime == null)
				{
					PCID._MssAzurePIAverageBatchSubmitTime = new PCID(120734074U);
				}
				return PCID._MssAzurePIAverageBatchSubmitTime;
			}
		}

		// Token: 0x17008B4C RID: 35660
		// (get) Token: 0x0601B5BE RID: 112062 RVA: 0x009633B0 File Offset: 0x009615B0
		public static PCID MssAzurePIAverageProcessingTime
		{
			get
			{
				if (PCID._MssAzurePIAverageProcessingTime == null)
				{
					PCID._MssAzurePIAverageProcessingTime = new PCID(632141514U);
				}
				return PCID._MssAzurePIAverageProcessingTime;
			}
		}

		// Token: 0x17008B4D RID: 35661
		// (get) Token: 0x0601B5BF RID: 112063 RVA: 0x009633CD File Offset: 0x009615CD
		public static PCID MssAzurePIAverageCheckStatusTime
		{
			get
			{
				if (PCID._MssAzurePIAverageCheckStatusTime == null)
				{
					PCID._MssAzurePIAverageCheckStatusTime = new PCID(1320280772U);
				}
				return PCID._MssAzurePIAverageCheckStatusTime;
			}
		}

		// Token: 0x17008B4E RID: 35662
		// (get) Token: 0x0601B5C0 RID: 112064 RVA: 0x009633EA File Offset: 0x009615EA
		public static PCID MssAzurePIThreadsStatusInProgress
		{
			get
			{
				if (PCID._MssAzurePIThreadsStatusInProgress == null)
				{
					PCID._MssAzurePIThreadsStatusInProgress = new PCID(1630054200U);
				}
				return PCID._MssAzurePIThreadsStatusInProgress;
			}
		}

		// Token: 0x17008B4F RID: 35663
		// (get) Token: 0x0601B5C1 RID: 112065 RVA: 0x00963407 File Offset: 0x00961607
		public static PCID MssAzurePIItemsRequestStatus
		{
			get
			{
				if (PCID._MssAzurePIItemsRequestStatus == null)
				{
					PCID._MssAzurePIItemsRequestStatus = new PCID(457436748U);
				}
				return PCID._MssAzurePIItemsRequestStatus;
			}
		}

		// Token: 0x17008B50 RID: 35664
		// (get) Token: 0x0601B5C2 RID: 112066 RVA: 0x00963424 File Offset: 0x00961624
		public static PCID MssAzurePIItemsReadyCC1
		{
			get
			{
				if (PCID._MssAzurePIItemsReadyCC1 == null)
				{
					PCID._MssAzurePIItemsReadyCC1 = new PCID(1610008062U);
				}
				return PCID._MssAzurePIItemsReadyCC1;
			}
		}

		// Token: 0x17008B51 RID: 35665
		// (get) Token: 0x0601B5C3 RID: 112067 RVA: 0x00963441 File Offset: 0x00961641
		public static PCID MssAzurePIItemsSubmittedCC1
		{
			get
			{
				if (PCID._MssAzurePIItemsSubmittedCC1 == null)
				{
					PCID._MssAzurePIItemsSubmittedCC1 = new PCID(1282719610U);
				}
				return PCID._MssAzurePIItemsSubmittedCC1;
			}
		}

		// Token: 0x17008B52 RID: 35666
		// (get) Token: 0x0601B5C4 RID: 112068 RVA: 0x0096345E File Offset: 0x0096165E
		public static PCID MssAzurePIItemsDoneCC1
		{
			get
			{
				if (PCID._MssAzurePIItemsDoneCC1 == null)
				{
					PCID._MssAzurePIItemsDoneCC1 = new PCID(486658085U);
				}
				return PCID._MssAzurePIItemsDoneCC1;
			}
		}

		// Token: 0x17008B53 RID: 35667
		// (get) Token: 0x0601B5C5 RID: 112069 RVA: 0x0096347B File Offset: 0x0096167B
		public static PCID MssAzurePIAverageBatchSize
		{
			get
			{
				if (PCID._MssAzurePIAverageBatchSize == null)
				{
					PCID._MssAzurePIAverageBatchSize = new PCID(911069300U);
				}
				return PCID._MssAzurePIAverageBatchSize;
			}
		}

		// Token: 0x17008B54 RID: 35668
		// (get) Token: 0x0601B5C6 RID: 112070 RVA: 0x00963498 File Offset: 0x00961698
		public static PCID MssAzurePIAverageBatchDocCount
		{
			get
			{
				if (PCID._MssAzurePIAverageBatchDocCount == null)
				{
					PCID._MssAzurePIAverageBatchDocCount = new PCID(2121234660U);
				}
				return PCID._MssAzurePIAverageBatchDocCount;
			}
		}

		// Token: 0x17008B55 RID: 35669
		// (get) Token: 0x0601B5C7 RID: 112071 RVA: 0x009634B5 File Offset: 0x009616B5
		public static PCID AdditionalCounter85
		{
			get
			{
				if (PCID._AdditionalCounter85 == null)
				{
					PCID._AdditionalCounter85 = new PCID(1481597723U);
				}
				return PCID._AdditionalCounter85;
			}
		}

		// Token: 0x17008B56 RID: 35670
		// (get) Token: 0x0601B5C8 RID: 112072 RVA: 0x009634D2 File Offset: 0x009616D2
		public static PCID AdditionalCounter86
		{
			get
			{
				if (PCID._AdditionalCounter86 == null)
				{
					PCID._AdditionalCounter86 = new PCID(1160347877U);
				}
				return PCID._AdditionalCounter86;
			}
		}

		// Token: 0x17008B57 RID: 35671
		// (get) Token: 0x0601B5C9 RID: 112073 RVA: 0x009634EF File Offset: 0x009616EF
		public static PCID AdditionalCounter87
		{
			get
			{
				if (PCID._AdditionalCounter87 == null)
				{
					PCID._AdditionalCounter87 = new PCID(1309400655U);
				}
				return PCID._AdditionalCounter87;
			}
		}

		// Token: 0x17008B58 RID: 35672
		// (get) Token: 0x0601B5CA RID: 112074 RVA: 0x0096350C File Offset: 0x0096170C
		public static PCID AdditionalCounter88
		{
			get
			{
				if (PCID._AdditionalCounter88 == null)
				{
					PCID._AdditionalCounter88 = new PCID(653701705U);
				}
				return PCID._AdditionalCounter88;
			}
		}

		// Token: 0x17008B59 RID: 35673
		// (get) Token: 0x0601B5CB RID: 112075 RVA: 0x00963529 File Offset: 0x00961729
		public static PCID AdditionalCounter89
		{
			get
			{
				if (PCID._AdditionalCounter89 == null)
				{
					PCID._AdditionalCounter89 = new PCID(768928995U);
				}
				return PCID._AdditionalCounter89;
			}
		}

		// Token: 0x17008B5A RID: 35674
		// (get) Token: 0x0601B5CC RID: 112076 RVA: 0x00963546 File Offset: 0x00961746
		public static PCID AdditionalCounter90
		{
			get
			{
				if (PCID._AdditionalCounter90 == null)
				{
					PCID._AdditionalCounter90 = new PCID(1572530578U);
				}
				return PCID._AdditionalCounter90;
			}
		}

		// Token: 0x17008B5B RID: 35675
		// (get) Token: 0x0601B5CD RID: 112077 RVA: 0x00963563 File Offset: 0x00961763
		public static PCID AdditionalCounter91
		{
			get
			{
				if (PCID._AdditionalCounter91 == null)
				{
					PCID._AdditionalCounter91 = new PCID(1452848956U);
				}
				return PCID._AdditionalCounter91;
			}
		}

		// Token: 0x17008B5C RID: 35676
		// (get) Token: 0x0601B5CE RID: 112078 RVA: 0x00963580 File Offset: 0x00961780
		public static PCID AdditionalCounter92
		{
			get
			{
				if (PCID._AdditionalCounter92 == null)
				{
					PCID._AdditionalCounter92 = new PCID(1274959046U);
				}
				return PCID._AdditionalCounter92;
			}
		}

		// Token: 0x17008B5D RID: 35677
		// (get) Token: 0x0601B5CF RID: 112079 RVA: 0x0096359D File Offset: 0x0096179D
		public static PCID AdditionalCounter93
		{
			get
			{
				if (PCID._AdditionalCounter93 == null)
				{
					PCID._AdditionalCounter93 = new PCID(1088162416U);
				}
				return PCID._AdditionalCounter93;
			}
		}

		// Token: 0x17008B5E RID: 35678
		// (get) Token: 0x0601B5D0 RID: 112080 RVA: 0x009635BA File Offset: 0x009617BA
		public static PCID AdditionalCounter94
		{
			get
			{
				if (PCID._AdditionalCounter94 == null)
				{
					PCID._AdditionalCounter94 = new PCID(1899205434U);
				}
				return PCID._AdditionalCounter94;
			}
		}

		// Token: 0x17008B5F RID: 35679
		// (get) Token: 0x0601B5D1 RID: 112081 RVA: 0x009635D7 File Offset: 0x009617D7
		public static PCID AdditionalCounter95
		{
			get
			{
				if (PCID._AdditionalCounter95 == null)
				{
					PCID._AdditionalCounter95 = new PCID(2047987092U);
				}
				return PCID._AdditionalCounter95;
			}
		}

		// Token: 0x17008B60 RID: 35680
		// (get) Token: 0x0601B5D2 RID: 112082 RVA: 0x009635F4 File Offset: 0x009617F4
		public static PCID QueryLoadBalancerSuccesses
		{
			get
			{
				if (PCID._QueryLoadBalancerSuccesses == null)
				{
					PCID._QueryLoadBalancerSuccesses = new PCID(397382539U);
				}
				return PCID._QueryLoadBalancerSuccesses;
			}
		}

		// Token: 0x17008B61 RID: 35681
		// (get) Token: 0x0601B5D3 RID: 112083 RVA: 0x00963611 File Offset: 0x00961811
		public static PCID QueryLoadBalancerErrors
		{
			get
			{
				if (PCID._QueryLoadBalancerErrors == null)
				{
					PCID._QueryLoadBalancerErrors = new PCID(1073431809U);
				}
				return PCID._QueryLoadBalancerErrors;
			}
		}

		// Token: 0x17008B62 RID: 35682
		// (get) Token: 0x0601B5D4 RID: 112084 RVA: 0x0096362E File Offset: 0x0096182E
		public static PCID QueryLoadBalancerTimeouts
		{
			get
			{
				if (PCID._QueryLoadBalancerTimeouts == null)
				{
					PCID._QueryLoadBalancerTimeouts = new PCID(1988130943U);
				}
				return PCID._QueryLoadBalancerTimeouts;
			}
		}

		// Token: 0x17008B63 RID: 35683
		// (get) Token: 0x0601B5D5 RID: 112085 RVA: 0x0096364B File Offset: 0x0096184B
		public static PCID QueryLoadBalancerRetries
		{
			get
			{
				if (PCID._QueryLoadBalancerRetries == null)
				{
					PCID._QueryLoadBalancerRetries = new PCID(948397701U);
				}
				return PCID._QueryLoadBalancerRetries;
			}
		}

		// Token: 0x17008B64 RID: 35684
		// (get) Token: 0x0601B5D6 RID: 112086 RVA: 0x00963668 File Offset: 0x00961868
		public static PCID QueryDirectProbeFailures
		{
			get
			{
				if (PCID._QueryDirectProbeFailures == null)
				{
					PCID._QueryDirectProbeFailures = new PCID(244581386U);
				}
				return PCID._QueryDirectProbeFailures;
			}
		}

		// Token: 0x17008B65 RID: 35685
		// (get) Token: 0x0601B5D7 RID: 112087 RVA: 0x00963685 File Offset: 0x00961885
		public static PCID QueryDirectProbeTimeouts
		{
			get
			{
				if (PCID._QueryDirectProbeTimeouts == null)
				{
					PCID._QueryDirectProbeTimeouts = new PCID(1999823466U);
				}
				return PCID._QueryDirectProbeTimeouts;
			}
		}

		// Token: 0x17008B66 RID: 35686
		// (get) Token: 0x0601B5D8 RID: 112088 RVA: 0x009636A2 File Offset: 0x009618A2
		public static PCID QueryDirectProbeLongTimeouts
		{
			get
			{
				if (PCID._QueryDirectProbeLongTimeouts == null)
				{
					PCID._QueryDirectProbeLongTimeouts = new PCID(97389763U);
				}
				return PCID._QueryDirectProbeLongTimeouts;
			}
		}

		// Token: 0x17008B67 RID: 35687
		// (get) Token: 0x0601B5D9 RID: 112089 RVA: 0x009636BF File Offset: 0x009618BF
		public static PCID QueryDirectProbeAndExecuteFailures
		{
			get
			{
				if (PCID._QueryDirectProbeAndExecuteFailures == null)
				{
					PCID._QueryDirectProbeAndExecuteFailures = new PCID(41695496U);
				}
				return PCID._QueryDirectProbeAndExecuteFailures;
			}
		}

		// Token: 0x17008B68 RID: 35688
		// (get) Token: 0x0601B5DA RID: 112090 RVA: 0x009636DC File Offset: 0x009618DC
		public static PCID QueryDirectProbeLongTimeoutAndExecuteFailures
		{
			get
			{
				if (PCID._QueryDirectProbeLongTimeoutAndExecuteFailures == null)
				{
					PCID._QueryDirectProbeLongTimeoutAndExecuteFailures = new PCID(117276509U);
				}
				return PCID._QueryDirectProbeLongTimeoutAndExecuteFailures;
			}
		}

		// Token: 0x17008B69 RID: 35689
		// (get) Token: 0x0601B5DB RID: 112091 RVA: 0x009636F9 File Offset: 0x009618F9
		public static PCID QueryClientFailures
		{
			get
			{
				if (PCID._QueryClientFailures == null)
				{
					PCID._QueryClientFailures = new PCID(2039431434U);
				}
				return PCID._QueryClientFailures;
			}
		}

		// Token: 0x17008B6A RID: 35690
		// (get) Token: 0x0601B5DC RID: 112092 RVA: 0x00963716 File Offset: 0x00961916
		public static PCID QueryNetworkFailures
		{
			get
			{
				if (PCID._QueryNetworkFailures == null)
				{
					PCID._QueryNetworkFailures = new PCID(1388394263U);
				}
				return PCID._QueryNetworkFailures;
			}
		}

		// Token: 0x17008B6B RID: 35691
		// (get) Token: 0x0601B5DD RID: 112093 RVA: 0x00963733 File Offset: 0x00961933
		public static PCID QueryServerFailures
		{
			get
			{
				if (PCID._QueryServerFailures == null)
				{
					PCID._QueryServerFailures = new PCID(1580169252U);
				}
				return PCID._QueryServerFailures;
			}
		}

		// Token: 0x17008B6C RID: 35692
		// (get) Token: 0x0601B5DE RID: 112094 RVA: 0x00963750 File Offset: 0x00961950
		public static PCID QueryConsecutiveFailures
		{
			get
			{
				if (PCID._QueryConsecutiveFailures == null)
				{
					PCID._QueryConsecutiveFailures = new PCID(658072873U);
				}
				return PCID._QueryConsecutiveFailures;
			}
		}

		// Token: 0x17008B6D RID: 35693
		// (get) Token: 0x0601B5DF RID: 112095 RVA: 0x0096376D File Offset: 0x0096196D
		public static PCID QuerySlowChannelCreations
		{
			get
			{
				if (PCID._QuerySlowChannelCreations == null)
				{
					PCID._QuerySlowChannelCreations = new PCID(881824811U);
				}
				return PCID._QuerySlowChannelCreations;
			}
		}

		// Token: 0x17008B6E RID: 35694
		// (get) Token: 0x0601B5E0 RID: 112096 RVA: 0x0096378A File Offset: 0x0096198A
		public static PCID MssGathererDatabaseDocumentsDone
		{
			get
			{
				if (PCID._MssGathererDatabaseDocumentsDone == null)
				{
					PCID._MssGathererDatabaseDocumentsDone = new PCID(571804721U);
				}
				return PCID._MssGathererDatabaseDocumentsDone;
			}
		}

		// Token: 0x17008B6F RID: 35695
		// (get) Token: 0x0601B5E1 RID: 112097 RVA: 0x009637A7 File Offset: 0x009619A7
		public static PCID MssGathererDatabaseTransactionsInProgress
		{
			get
			{
				if (PCID._MssGathererDatabaseTransactionsInProgress == null)
				{
					PCID._MssGathererDatabaseTransactionsInProgress = new PCID(1071890638U);
				}
				return PCID._MssGathererDatabaseTransactionsInProgress;
			}
		}

		// Token: 0x17008B70 RID: 35696
		// (get) Token: 0x0601B5E2 RID: 112098 RVA: 0x009637C4 File Offset: 0x009619C4
		public static PCID MssGathererDatabaseTransactionsCompleted
		{
			get
			{
				if (PCID._MssGathererDatabaseTransactionsCompleted == null)
				{
					PCID._MssGathererDatabaseTransactionsCompleted = new PCID(2117960194U);
				}
				return PCID._MssGathererDatabaseTransactionsCompleted;
			}
		}

		// Token: 0x17008B71 RID: 35697
		// (get) Token: 0x0601B5E3 RID: 112099 RVA: 0x009637E1 File Offset: 0x009619E1
		public static PCID MssGathererDatabaseCountQueryCrawlDone
		{
			get
			{
				if (PCID._MssGathererDatabaseCountQueryCrawlDone == null)
				{
					PCID._MssGathererDatabaseCountQueryCrawlDone = new PCID(72491365U);
				}
				return PCID._MssGathererDatabaseCountQueryCrawlDone;
			}
		}

		// Token: 0x17008B72 RID: 35698
		// (get) Token: 0x0601B5E4 RID: 112100 RVA: 0x009637FE File Offset: 0x009619FE
		public static PCID MssGathererDatabaseCountLoadTransactions
		{
			get
			{
				if (PCID._MssGathererDatabaseCountLoadTransactions == null)
				{
					PCID._MssGathererDatabaseCountLoadTransactions = new PCID(1447997372U);
				}
				return PCID._MssGathererDatabaseCountLoadTransactions;
			}
		}

		// Token: 0x17008B73 RID: 35699
		// (get) Token: 0x0601B5E5 RID: 112101 RVA: 0x0096381B File Offset: 0x00961A1B
		public static PCID MssGathererDatabaseCountCommitTransactions
		{
			get
			{
				if (PCID._MssGathererDatabaseCountCommitTransactions == null)
				{
					PCID._MssGathererDatabaseCountCommitTransactions = new PCID(1033859118U);
				}
				return PCID._MssGathererDatabaseCountCommitTransactions;
			}
		}

		// Token: 0x17008B74 RID: 35700
		// (get) Token: 0x0601B5E6 RID: 112102 RVA: 0x00963838 File Offset: 0x00961A38
		public static PCID GlobalHeapSize_Count
		{
			get
			{
				if (PCID._GlobalHeapSize_Count == null)
				{
					PCID._GlobalHeapSize_Count = new PCID(905667685U);
				}
				return PCID._GlobalHeapSize_Count;
			}
		}

		// Token: 0x17008B75 RID: 35701
		// (get) Token: 0x0601B5E7 RID: 112103 RVA: 0x00963855 File Offset: 0x00961A55
		public static PCID NativeHeap_Count
		{
			get
			{
				if (PCID._NativeHeap_Count == null)
				{
					PCID._NativeHeap_Count = new PCID(1761025647U);
				}
				return PCID._NativeHeap_Count;
			}
		}

		// Token: 0x17008B76 RID: 35702
		// (get) Token: 0x0601B5E8 RID: 112104 RVA: 0x00963872 File Offset: 0x00961A72
		public static PCID ActiveHeap_Count
		{
			get
			{
				if (PCID._ActiveHeap_Count == null)
				{
					PCID._ActiveHeap_Count = new PCID(1505424089U);
				}
				return PCID._ActiveHeap_Count;
			}
		}

		// Token: 0x17008B77 RID: 35703
		// (get) Token: 0x0601B5E9 RID: 112105 RVA: 0x0096388F File Offset: 0x00961A8F
		public static PCID NativeHeapSize_Count
		{
			get
			{
				if (PCID._NativeHeapSize_Count == null)
				{
					PCID._NativeHeapSize_Count = new PCID(118540438U);
				}
				return PCID._NativeHeapSize_Count;
			}
		}

		// Token: 0x17008B78 RID: 35704
		// (get) Token: 0x0601B5EA RID: 112106 RVA: 0x009638AC File Offset: 0x00961AAC
		public static PCID SPThread_Count
		{
			get
			{
				if (PCID._SPThread_Count == null)
				{
					PCID._SPThread_Count = new PCID(891275685U);
				}
				return PCID._SPThread_Count;
			}
		}

		// Token: 0x17008B79 RID: 35705
		// (get) Token: 0x0601B5EB RID: 112107 RVA: 0x009638C9 File Offset: 0x00961AC9
		public static PCID IncomingRate_Count
		{
			get
			{
				if (PCID._IncomingRate_Count == null)
				{
					PCID._IncomingRate_Count = new PCID(666955478U);
				}
				return PCID._IncomingRate_Count;
			}
		}

		// Token: 0x17008B7A RID: 35706
		// (get) Token: 0x0601B5EC RID: 112108 RVA: 0x009638E6 File Offset: 0x00961AE6
		public static PCID RejectRate_Count
		{
			get
			{
				if (PCID._RejectRate_Count == null)
				{
					PCID._RejectRate_Count = new PCID(504660313U);
				}
				return PCID._RejectRate_Count;
			}
		}

		// Token: 0x17008B7B RID: 35707
		// (get) Token: 0x0601B5ED RID: 112109 RVA: 0x00963903 File Offset: 0x00961B03
		public static PCID CurrentRequest_Count
		{
			get
			{
				if (PCID._CurrentRequest_Count == null)
				{
					PCID._CurrentRequest_Count = new PCID(117139445U);
				}
				return PCID._CurrentRequest_Count;
			}
		}

		// Token: 0x17008B7C RID: 35708
		// (get) Token: 0x0601B5EE RID: 112110 RVA: 0x00963920 File Offset: 0x00961B20
		public static PCID Response_Time
		{
			get
			{
				if (PCID._Response_Time == null)
				{
					PCID._Response_Time = new PCID(1027293302U);
				}
				return PCID._Response_Time;
			}
		}

		// Token: 0x17008B7D RID: 35709
		// (get) Token: 0x0601B5EF RID: 112111 RVA: 0x0096393D File Offset: 0x00961B3D
		public static PCID RespondedRate_Count
		{
			get
			{
				if (PCID._RespondedRate_Count == null)
				{
					PCID._RespondedRate_Count = new PCID(346361626U);
				}
				return PCID._RespondedRate_Count;
			}
		}

		// Token: 0x17008B7E RID: 35710
		// (get) Token: 0x0601B5F0 RID: 112112 RVA: 0x0096395A File Offset: 0x00961B5A
		public static PCID Execute_Sql_Count
		{
			get
			{
				if (PCID._Execute_Sql_Count == null)
				{
					PCID._Execute_Sql_Count = new PCID(1313468572U);
				}
				return PCID._Execute_Sql_Count;
			}
		}

		// Token: 0x17008B7F RID: 35711
		// (get) Token: 0x0601B5F1 RID: 112113 RVA: 0x00963977 File Offset: 0x00961B77
		public static PCID Sql_Query_Time
		{
			get
			{
				if (PCID._Sql_Query_Time == null)
				{
					PCID._Sql_Query_Time = new PCID(1834451460U);
				}
				return PCID._Sql_Query_Time;
			}
		}

		// Token: 0x17008B80 RID: 35712
		// (get) Token: 0x0601B5F2 RID: 112114 RVA: 0x00963994 File Offset: 0x00961B94
		public static PCID ObjectCacheLive_Count
		{
			get
			{
				if (PCID._ObjectCacheLive_Count == null)
				{
					PCID._ObjectCacheLive_Count = new PCID(591581806U);
				}
				return PCID._ObjectCacheLive_Count;
			}
		}

		// Token: 0x17008B81 RID: 35713
		// (get) Token: 0x0601B5F3 RID: 112115 RVA: 0x009639B1 File Offset: 0x00961BB1
		public static PCID ObjectCacheLive_Size
		{
			get
			{
				if (PCID._ObjectCacheLive_Size == null)
				{
					PCID._ObjectCacheLive_Size = new PCID(248225799U);
				}
				return PCID._ObjectCacheLive_Size;
			}
		}

		// Token: 0x17008B82 RID: 35714
		// (get) Token: 0x0601B5F4 RID: 112116 RVA: 0x009639CE File Offset: 0x00961BCE
		public static PCID ObjectCacheAlwaysLive_Count
		{
			get
			{
				if (PCID._ObjectCacheAlwaysLive_Count == null)
				{
					PCID._ObjectCacheAlwaysLive_Count = new PCID(1496378964U);
				}
				return PCID._ObjectCacheAlwaysLive_Count;
			}
		}

		// Token: 0x17008B83 RID: 35715
		// (get) Token: 0x0601B5F5 RID: 112117 RVA: 0x009639EB File Offset: 0x00961BEB
		public static PCID ObjectCacheAlwaysLive_Size
		{
			get
			{
				if (PCID._ObjectCacheAlwaysLive_Size == null)
				{
					PCID._ObjectCacheAlwaysLive_Size = new PCID(1749954041U);
				}
				return PCID._ObjectCacheAlwaysLive_Size;
			}
		}

		// Token: 0x17008B84 RID: 35716
		// (get) Token: 0x0601B5F6 RID: 112118 RVA: 0x00963A08 File Offset: 0x00961C08
		public static PCID ObjectCacheExpire_Count
		{
			get
			{
				if (PCID._ObjectCacheExpire_Count == null)
				{
					PCID._ObjectCacheExpire_Count = new PCID(577140735U);
				}
				return PCID._ObjectCacheExpire_Count;
			}
		}

		// Token: 0x17008B85 RID: 35717
		// (get) Token: 0x0601B5F7 RID: 112119 RVA: 0x00963A25 File Offset: 0x00961C25
		public static PCID ObjectCacheExpired_Size
		{
			get
			{
				if (PCID._ObjectCacheExpired_Size == null)
				{
					PCID._ObjectCacheExpired_Size = new PCID(594023370U);
				}
				return PCID._ObjectCacheExpired_Size;
			}
		}

		// Token: 0x17008B86 RID: 35718
		// (get) Token: 0x0601B5F8 RID: 112120 RVA: 0x00963A42 File Offset: 0x00961C42
		public static PCID ObjectCacheResurrected_Count
		{
			get
			{
				if (PCID._ObjectCacheResurrected_Count == null)
				{
					PCID._ObjectCacheResurrected_Count = new PCID(785765285U);
				}
				return PCID._ObjectCacheResurrected_Count;
			}
		}

		// Token: 0x17008B87 RID: 35719
		// (get) Token: 0x0601B5F9 RID: 112121 RVA: 0x00963A5F File Offset: 0x00961C5F
		public static PCID ObjectCacheHit_Count
		{
			get
			{
				if (PCID._ObjectCacheHit_Count == null)
				{
					PCID._ObjectCacheHit_Count = new PCID(1145701093U);
				}
				return PCID._ObjectCacheHit_Count;
			}
		}

		// Token: 0x17008B88 RID: 35720
		// (get) Token: 0x0601B5FA RID: 112122 RVA: 0x00963A7C File Offset: 0x00961C7C
		public static PCID ObjectCacheMiss_Count
		{
			get
			{
				if (PCID._ObjectCacheMiss_Count == null)
				{
					PCID._ObjectCacheMiss_Count = new PCID(1202963893U);
				}
				return PCID._ObjectCacheMiss_Count;
			}
		}

		// Token: 0x17008B89 RID: 35721
		// (get) Token: 0x0601B5FB RID: 112123 RVA: 0x00963A99 File Offset: 0x00961C99
		public static PCID ObjectCacheGC_Count
		{
			get
			{
				if (PCID._ObjectCacheGC_Count == null)
				{
					PCID._ObjectCacheGC_Count = new PCID(1546186002U);
				}
				return PCID._ObjectCacheGC_Count;
			}
		}

		// Token: 0x17008B8A RID: 35722
		// (get) Token: 0x0601B5FC RID: 112124 RVA: 0x00963AB6 File Offset: 0x00961CB6
		public static PCID ObjectCacheGC_Size
		{
			get
			{
				if (PCID._ObjectCacheGC_Size == null)
				{
					PCID._ObjectCacheGC_Size = new PCID(1907673712U);
				}
				return PCID._ObjectCacheGC_Size;
			}
		}

		// Token: 0x17008B8B RID: 35723
		// (get) Token: 0x0601B5FD RID: 112125 RVA: 0x00963AD3 File Offset: 0x00961CD3
		public static PCID ThrottledRequest_Count
		{
			get
			{
				if (PCID._ThrottledRequest_Count == null)
				{
					PCID._ThrottledRequest_Count = new PCID(1322413882U);
				}
				return PCID._ThrottledRequest_Count;
			}
		}

		// Token: 0x17008B8C RID: 35724
		// (get) Token: 0x0601B5FE RID: 112126 RVA: 0x00963AF0 File Offset: 0x00961CF0
		public static PCID Process_ID
		{
			get
			{
				if (PCID._Process_ID == null)
				{
					PCID._Process_ID = new PCID(1301653703U);
				}
				return PCID._Process_ID;
			}
		}

		// Token: 0x17008B8D RID: 35725
		// (get) Token: 0x0601B5FF RID: 112127 RVA: 0x00963B0D File Offset: 0x00961D0D
		public static PCID TemplateCache_Size
		{
			get
			{
				if (PCID._TemplateCache_Size == null)
				{
					PCID._TemplateCache_Size = new PCID(842282794U);
				}
				return PCID._TemplateCache_Size;
			}
		}

		// Token: 0x17008B8E RID: 35726
		// (get) Token: 0x0601B600 RID: 112128 RVA: 0x00963B2A File Offset: 0x00961D2A
		public static PCID TemplateCache_MaxSize
		{
			get
			{
				if (PCID._TemplateCache_MaxSize == null)
				{
					PCID._TemplateCache_MaxSize = new PCID(1170834701U);
				}
				return PCID._TemplateCache_MaxSize;
			}
		}

		// Token: 0x17008B8F RID: 35727
		// (get) Token: 0x0601B601 RID: 112129 RVA: 0x00963B47 File Offset: 0x00961D47
		public static PCID TemplateCacheXMLHit_Count
		{
			get
			{
				if (PCID._TemplateCacheXMLHit_Count == null)
				{
					PCID._TemplateCacheXMLHit_Count = new PCID(137991590U);
				}
				return PCID._TemplateCacheXMLHit_Count;
			}
		}

		// Token: 0x17008B90 RID: 35728
		// (get) Token: 0x0601B602 RID: 112130 RVA: 0x00963B64 File Offset: 0x00961D64
		public static PCID TemplateCacheXMLMiss_Count
		{
			get
			{
				if (PCID._TemplateCacheXMLMiss_Count == null)
				{
					PCID._TemplateCacheXMLMiss_Count = new PCID(874826796U);
				}
				return PCID._TemplateCacheXMLMiss_Count;
			}
		}

		// Token: 0x17008B91 RID: 35729
		// (get) Token: 0x0601B603 RID: 112131 RVA: 0x00963B81 File Offset: 0x00961D81
		public static PCID TemplateCacheTotalHit_Count
		{
			get
			{
				if (PCID._TemplateCacheTotalHit_Count == null)
				{
					PCID._TemplateCacheTotalHit_Count = new PCID(1980788579U);
				}
				return PCID._TemplateCacheTotalHit_Count;
			}
		}

		// Token: 0x17008B92 RID: 35730
		// (get) Token: 0x0601B604 RID: 112132 RVA: 0x00963B9E File Offset: 0x00961D9E
		public static PCID TemplateCacheTotalMiss_Count
		{
			get
			{
				if (PCID._TemplateCacheTotalMiss_Count == null)
				{
					PCID._TemplateCacheTotalMiss_Count = new PCID(501102946U);
				}
				return PCID._TemplateCacheTotalMiss_Count;
			}
		}

		// Token: 0x17008B93 RID: 35731
		// (get) Token: 0x0601B605 RID: 112133 RVA: 0x00963BBB File Offset: 0x00961DBB
		public static PCID TemplateCacheScheduledTrim_Count
		{
			get
			{
				if (PCID._TemplateCacheScheduledTrim_Count == null)
				{
					PCID._TemplateCacheScheduledTrim_Count = new PCID(1650910346U);
				}
				return PCID._TemplateCacheScheduledTrim_Count;
			}
		}

		// Token: 0x17008B94 RID: 35732
		// (get) Token: 0x0601B606 RID: 112134 RVA: 0x00963BD8 File Offset: 0x00961DD8
		public static PCID TemplateCacheLowMemoryTrim_Count
		{
			get
			{
				if (PCID._TemplateCacheLowMemoryTrim_Count == null)
				{
					PCID._TemplateCacheLowMemoryTrim_Count = new PCID(921171061U);
				}
				return PCID._TemplateCacheLowMemoryTrim_Count;
			}
		}

		// Token: 0x17008B95 RID: 35733
		// (get) Token: 0x0601B607 RID: 112135 RVA: 0x00963BF5 File Offset: 0x00961DF5
		public static PCID TemplateCacheRapidGrowthTrim_Count
		{
			get
			{
				if (PCID._TemplateCacheRapidGrowthTrim_Count == null)
				{
					PCID._TemplateCacheRapidGrowthTrim_Count = new PCID(450456269U);
				}
				return PCID._TemplateCacheRapidGrowthTrim_Count;
			}
		}

		// Token: 0x17008B96 RID: 35734
		// (get) Token: 0x0601B608 RID: 112136 RVA: 0x00963C12 File Offset: 0x00961E12
		public static PCID TemplateCacheRecordsAdded_Count
		{
			get
			{
				if (PCID._TemplateCacheRecordsAdded_Count == null)
				{
					PCID._TemplateCacheRecordsAdded_Count = new PCID(1683641982U);
				}
				return PCID._TemplateCacheRecordsAdded_Count;
			}
		}

		// Token: 0x17008B97 RID: 35735
		// (get) Token: 0x0601B609 RID: 112137 RVA: 0x00963C2F File Offset: 0x00961E2F
		public static PCID TemplateCacheRecordsCurrent_Count
		{
			get
			{
				if (PCID._TemplateCacheRecordsCurrent_Count == null)
				{
					PCID._TemplateCacheRecordsCurrent_Count = new PCID(935528015U);
				}
				return PCID._TemplateCacheRecordsCurrent_Count;
			}
		}

		// Token: 0x17008B98 RID: 35736
		// (get) Token: 0x0601B60A RID: 112138 RVA: 0x00963C4C File Offset: 0x00961E4C
		public static PCID TemplateCacheRecordsEvicted_Count
		{
			get
			{
				if (PCID._TemplateCacheRecordsEvicted_Count == null)
				{
					PCID._TemplateCacheRecordsEvicted_Count = new PCID(1351933687U);
				}
				return PCID._TemplateCacheRecordsEvicted_Count;
			}
		}

		// Token: 0x17008B99 RID: 35737
		// (get) Token: 0x0601B60B RID: 112139 RVA: 0x00963C69 File Offset: 0x00961E69
		public static PCID TemplateCacheRecord_Age
		{
			get
			{
				if (PCID._TemplateCacheRecord_Age == null)
				{
					PCID._TemplateCacheRecord_Age = new PCID(1907520343U);
				}
				return PCID._TemplateCacheRecord_Age;
			}
		}

		// Token: 0x17008B9A RID: 35738
		// (get) Token: 0x0601B60C RID: 112140 RVA: 0x00963C86 File Offset: 0x00961E86
		public static PCID HealthScore
		{
			get
			{
				if (PCID._HealthScore == null)
				{
					PCID._HealthScore = new PCID(1501498834U);
				}
				return PCID._HealthScore;
			}
		}

		// Token: 0x17008B9B RID: 35739
		// (get) Token: 0x0601B60D RID: 112141 RVA: 0x00963CA3 File Offset: 0x00961EA3
		public static PCID RunningLocalEventReceivers_Count
		{
			get
			{
				if (PCID._RunningLocalEventReceivers_Count == null)
				{
					PCID._RunningLocalEventReceivers_Count = new PCID(952528900U);
				}
				return PCID._RunningLocalEventReceivers_Count;
			}
		}

		// Token: 0x17008B9C RID: 35740
		// (get) Token: 0x0601B60E RID: 112142 RVA: 0x00963CC0 File Offset: 0x00961EC0
		public static PCID RunningRemoteEventReceivers_Count
		{
			get
			{
				if (PCID._RunningRemoteEventReceivers_Count == null)
				{
					PCID._RunningRemoteEventReceivers_Count = new PCID(1322905578U);
				}
				return PCID._RunningRemoteEventReceivers_Count;
			}
		}

		// Token: 0x17008B9D RID: 35741
		// (get) Token: 0x0601B60F RID: 112143 RVA: 0x00963CDD File Offset: 0x00961EDD
		public static PCID RequestUsage_Count
		{
			get
			{
				if (PCID._RequestUsage_Count == null)
				{
					PCID._RequestUsage_Count = new PCID(658194473U);
				}
				return PCID._RequestUsage_Count;
			}
		}

		// Token: 0x17008B9E RID: 35742
		// (get) Token: 0x0601B610 RID: 112144 RVA: 0x00963CFA File Offset: 0x00961EFA
		public static PCID UserEngagementUsage_Count
		{
			get
			{
				if (PCID._UserEngagementUsage_Count == null)
				{
					PCID._UserEngagementUsage_Count = new PCID(2015711547U);
				}
				return PCID._UserEngagementUsage_Count;
			}
		}

		// Token: 0x17008B9F RID: 35743
		// (get) Token: 0x0601B611 RID: 112145 RVA: 0x00963D17 File Offset: 0x00961F17
		public static PCID AuditingEventRecord_Count
		{
			get
			{
				if (PCID._AuditingEventRecord_Count == null)
				{
					PCID._AuditingEventRecord_Count = new PCID(544919990U);
				}
				return PCID._AuditingEventRecord_Count;
			}
		}

		// Token: 0x17008BA0 RID: 35744
		// (get) Token: 0x0601B612 RID: 112146 RVA: 0x00963D34 File Offset: 0x00961F34
		public static PCID ConfigObjectFileCacheRead_Count
		{
			get
			{
				if (PCID._ConfigObjectFileCacheRead_Count == null)
				{
					PCID._ConfigObjectFileCacheRead_Count = new PCID(43173705U);
				}
				return PCID._ConfigObjectFileCacheRead_Count;
			}
		}

		// Token: 0x17008BA1 RID: 35745
		// (get) Token: 0x0601B613 RID: 112147 RVA: 0x00963D51 File Offset: 0x00961F51
		public static PCID ConfigObjectMemoryCacheRead_Count
		{
			get
			{
				if (PCID._ConfigObjectMemoryCacheRead_Count == null)
				{
					PCID._ConfigObjectMemoryCacheRead_Count = new PCID(2054147553U);
				}
				return PCID._ConfigObjectMemoryCacheRead_Count;
			}
		}

		// Token: 0x17008BA2 RID: 35746
		// (get) Token: 0x0601B614 RID: 112148 RVA: 0x00963D6E File Offset: 0x00961F6E
		public static PCID ConfigObjectDBRead_Count
		{
			get
			{
				if (PCID._ConfigObjectDBRead_Count == null)
				{
					PCID._ConfigObjectDBRead_Count = new PCID(1420547734U);
				}
				return PCID._ConfigObjectDBRead_Count;
			}
		}

		// Token: 0x17008BA3 RID: 35747
		// (get) Token: 0x0601B615 RID: 112149 RVA: 0x00963D8B File Offset: 0x00961F8B
		public static PCID ConfigCollectionFileCacheRead_Count
		{
			get
			{
				if (PCID._ConfigCollectionFileCacheRead_Count == null)
				{
					PCID._ConfigCollectionFileCacheRead_Count = new PCID(1600393905U);
				}
				return PCID._ConfigCollectionFileCacheRead_Count;
			}
		}

		// Token: 0x17008BA4 RID: 35748
		// (get) Token: 0x0601B616 RID: 112150 RVA: 0x00963DA8 File Offset: 0x00961FA8
		public static PCID ConfigCollectionMemoryCacheRead_Count
		{
			get
			{
				if (PCID._ConfigCollectionMemoryCacheRead_Count == null)
				{
					PCID._ConfigCollectionMemoryCacheRead_Count = new PCID(1344992822U);
				}
				return PCID._ConfigCollectionMemoryCacheRead_Count;
			}
		}

		// Token: 0x17008BA5 RID: 35749
		// (get) Token: 0x0601B617 RID: 112151 RVA: 0x00963DC5 File Offset: 0x00961FC5
		public static PCID ConfigCollectionDBRead_Count
		{
			get
			{
				if (PCID._ConfigCollectionDBRead_Count == null)
				{
					PCID._ConfigCollectionDBRead_Count = new PCID(366542301U);
				}
				return PCID._ConfigCollectionDBRead_Count;
			}
		}

		// Token: 0x17008BA6 RID: 35750
		// (get) Token: 0x0601B618 RID: 112152 RVA: 0x00963DE2 File Offset: 0x00961FE2
		public static PCID ConfigNameFileCacheRead_Count
		{
			get
			{
				if (PCID._ConfigNameFileCacheRead_Count == null)
				{
					PCID._ConfigNameFileCacheRead_Count = new PCID(1333200109U);
				}
				return PCID._ConfigNameFileCacheRead_Count;
			}
		}

		// Token: 0x17008BA7 RID: 35751
		// (get) Token: 0x0601B619 RID: 112153 RVA: 0x00963DFF File Offset: 0x00961FFF
		public static PCID ConfigNameMemoryCacheRead_Count
		{
			get
			{
				if (PCID._ConfigNameMemoryCacheRead_Count == null)
				{
					PCID._ConfigNameMemoryCacheRead_Count = new PCID(1176040110U);
				}
				return PCID._ConfigNameMemoryCacheRead_Count;
			}
		}

		// Token: 0x17008BA8 RID: 35752
		// (get) Token: 0x0601B61A RID: 112154 RVA: 0x00963E1C File Offset: 0x0096201C
		public static PCID ConfigNameDBRead_Count
		{
			get
			{
				if (PCID._ConfigNameDBRead_Count == null)
				{
					PCID._ConfigNameDBRead_Count = new PCID(585696222U);
				}
				return PCID._ConfigNameDBRead_Count;
			}
		}

		// Token: 0x17008BA9 RID: 35753
		// (get) Token: 0x0601B61B RID: 112155 RVA: 0x00963E39 File Offset: 0x00962039
		public static PCID ConfigObjectCacheClear_Count
		{
			get
			{
				if (PCID._ConfigObjectCacheClear_Count == null)
				{
					PCID._ConfigObjectCacheClear_Count = new PCID(433801549U);
				}
				return PCID._ConfigObjectCacheClear_Count;
			}
		}

		// Token: 0x17008BAA RID: 35754
		// (get) Token: 0x0601B61C RID: 112156 RVA: 0x00963E56 File Offset: 0x00962056
		public static PCID ConfigCollectionCacheClear_Count
		{
			get
			{
				if (PCID._ConfigCollectionCacheClear_Count == null)
				{
					PCID._ConfigCollectionCacheClear_Count = new PCID(1139483594U);
				}
				return PCID._ConfigCollectionCacheClear_Count;
			}
		}

		// Token: 0x17008BAB RID: 35755
		// (get) Token: 0x0601B61D RID: 112157 RVA: 0x00963E73 File Offset: 0x00962073
		public static PCID ConfigObjectMemoryUpdate_Count
		{
			get
			{
				if (PCID._ConfigObjectMemoryUpdate_Count == null)
				{
					PCID._ConfigObjectMemoryUpdate_Count = new PCID(1285952416U);
				}
				return PCID._ConfigObjectMemoryUpdate_Count;
			}
		}

		// Token: 0x17008BAC RID: 35756
		// (get) Token: 0x0601B61E RID: 112158 RVA: 0x00963E90 File Offset: 0x00962090
		public static PCID ConfigObjectFileUpdate_Count
		{
			get
			{
				if (PCID._ConfigObjectFileUpdate_Count == null)
				{
					PCID._ConfigObjectFileUpdate_Count = new PCID(2002480067U);
				}
				return PCID._ConfigObjectFileUpdate_Count;
			}
		}

		// Token: 0x17008BAD RID: 35757
		// (get) Token: 0x0601B61F RID: 112159 RVA: 0x00963EAD File Offset: 0x009620AD
		public static PCID ConfigObjectDBUpdate_Count
		{
			get
			{
				if (PCID._ConfigObjectDBUpdate_Count == null)
				{
					PCID._ConfigObjectDBUpdate_Count = new PCID(325192270U);
				}
				return PCID._ConfigObjectDBUpdate_Count;
			}
		}

		// Token: 0x17008BAE RID: 35758
		// (get) Token: 0x0601B620 RID: 112160 RVA: 0x00963ECA File Offset: 0x009620CA
		public static PCID ConfigCollectionMemoryUpdate_Count
		{
			get
			{
				if (PCID._ConfigCollectionMemoryUpdate_Count == null)
				{
					PCID._ConfigCollectionMemoryUpdate_Count = new PCID(637803184U);
				}
				return PCID._ConfigCollectionMemoryUpdate_Count;
			}
		}

		// Token: 0x17008BAF RID: 35759
		// (get) Token: 0x0601B621 RID: 112161 RVA: 0x00963EE7 File Offset: 0x009620E7
		public static PCID ConfigCollectionFileUpdate_Count
		{
			get
			{
				if (PCID._ConfigCollectionFileUpdate_Count == null)
				{
					PCID._ConfigCollectionFileUpdate_Count = new PCID(761987396U);
				}
				return PCID._ConfigCollectionFileUpdate_Count;
			}
		}

		// Token: 0x17008BB0 RID: 35760
		// (get) Token: 0x0601B622 RID: 112162 RVA: 0x00963F04 File Offset: 0x00962104
		public static PCID ConfigNameMemoryUpdate_Count
		{
			get
			{
				if (PCID._ConfigNameMemoryUpdate_Count == null)
				{
					PCID._ConfigNameMemoryUpdate_Count = new PCID(521406938U);
				}
				return PCID._ConfigNameMemoryUpdate_Count;
			}
		}

		// Token: 0x17008BB1 RID: 35761
		// (get) Token: 0x0601B623 RID: 112163 RVA: 0x00963F21 File Offset: 0x00962121
		public static PCID ConfigTotalReadOperation_Count
		{
			get
			{
				if (PCID._ConfigTotalReadOperation_Count == null)
				{
					PCID._ConfigTotalReadOperation_Count = new PCID(622323193U);
				}
				return PCID._ConfigTotalReadOperation_Count;
			}
		}

		// Token: 0x17008BB2 RID: 35762
		// (get) Token: 0x0601B624 RID: 112164 RVA: 0x00963F3E File Offset: 0x0096213E
		public static PCID ConfigTotalSLAReadOperation_Count
		{
			get
			{
				if (PCID._ConfigTotalSLAReadOperation_Count == null)
				{
					PCID._ConfigTotalSLAReadOperation_Count = new PCID(1153323238U);
				}
				return PCID._ConfigTotalSLAReadOperation_Count;
			}
		}

		// Token: 0x17008BB3 RID: 35763
		// (get) Token: 0x0601B625 RID: 112165 RVA: 0x00963F5B File Offset: 0x0096215B
		public static PCID ConfigTotalWriteOperation_Count
		{
			get
			{
				if (PCID._ConfigTotalWriteOperation_Count == null)
				{
					PCID._ConfigTotalWriteOperation_Count = new PCID(1038834341U);
				}
				return PCID._ConfigTotalWriteOperation_Count;
			}
		}

		// Token: 0x17008BB4 RID: 35764
		// (get) Token: 0x0601B626 RID: 112166 RVA: 0x00963F78 File Offset: 0x00962178
		public static PCID ConfigTotalSLAWriteOperation_Count
		{
			get
			{
				if (PCID._ConfigTotalSLAWriteOperation_Count == null)
				{
					PCID._ConfigTotalSLAWriteOperation_Count = new PCID(1805771343U);
				}
				return PCID._ConfigTotalSLAWriteOperation_Count;
			}
		}

		// Token: 0x17008BB5 RID: 35765
		// (get) Token: 0x0601B627 RID: 112167 RVA: 0x00963F95 File Offset: 0x00962195
		public static PCID ConfigObjectTotalDBRead_Count
		{
			get
			{
				if (PCID._ConfigObjectTotalDBRead_Count == null)
				{
					PCID._ConfigObjectTotalDBRead_Count = new PCID(1301230108U);
				}
				return PCID._ConfigObjectTotalDBRead_Count;
			}
		}

		// Token: 0x17008BB6 RID: 35766
		// (get) Token: 0x0601B628 RID: 112168 RVA: 0x00963FB2 File Offset: 0x009621B2
		public static PCID ConfigCollectionTotalDBRead_Count
		{
			get
			{
				if (PCID._ConfigCollectionTotalDBRead_Count == null)
				{
					PCID._ConfigCollectionTotalDBRead_Count = new PCID(2112196622U);
				}
				return PCID._ConfigCollectionTotalDBRead_Count;
			}
		}

		// Token: 0x17008BB7 RID: 35767
		// (get) Token: 0x0601B629 RID: 112169 RVA: 0x00963FCF File Offset: 0x009621CF
		public static PCID ConfigNameTotalDBRead_Count
		{
			get
			{
				if (PCID._ConfigNameTotalDBRead_Count == null)
				{
					PCID._ConfigNameTotalDBRead_Count = new PCID(1490845804U);
				}
				return PCID._ConfigNameTotalDBRead_Count;
			}
		}

		// Token: 0x17008BB8 RID: 35768
		// (get) Token: 0x0601B62A RID: 112170 RVA: 0x00963FEC File Offset: 0x009621EC
		public static PCID ConfigObjectTotalDBUpdate_Count
		{
			get
			{
				if (PCID._ConfigObjectTotalDBUpdate_Count == null)
				{
					PCID._ConfigObjectTotalDBUpdate_Count = new PCID(136103406U);
				}
				return PCID._ConfigObjectTotalDBUpdate_Count;
			}
		}

		// Token: 0x17008BB9 RID: 35769
		// (get) Token: 0x0601B62B RID: 112171 RVA: 0x00964009 File Offset: 0x00962209
		public static PCID ConfigDBAccess_Count
		{
			get
			{
				if (PCID._ConfigDBAccess_Count == null)
				{
					PCID._ConfigDBAccess_Count = new PCID(776176096U);
				}
				return PCID._ConfigDBAccess_Count;
			}
		}

		// Token: 0x17008BBA RID: 35770
		// (get) Token: 0x0601B62C RID: 112172 RVA: 0x00964026 File Offset: 0x00962226
		public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupInMemCacheHit_Count == null)
				{
					PCID._SPSiteCacheSiteIdLookupInMemCacheHit_Count = new PCID(1610716325U);
				}
				return PCID._SPSiteCacheSiteIdLookupInMemCacheHit_Count;
			}
		}

		// Token: 0x17008BBB RID: 35771
		// (get) Token: 0x0601B62D RID: 112173 RVA: 0x00964043 File Offset: 0x00962243
		public static PCID SPSiteCacheSiteIdLookupInMemCacheMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupInMemCacheMiss_Count == null)
				{
					PCID._SPSiteCacheSiteIdLookupInMemCacheMiss_Count = new PCID(203814516U);
				}
				return PCID._SPSiteCacheSiteIdLookupInMemCacheMiss_Count;
			}
		}

		// Token: 0x17008BBC RID: 35772
		// (get) Token: 0x0601B62E RID: 112174 RVA: 0x00964060 File Offset: 0x00962260
		public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_Count == null)
				{
					PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_Count = new PCID(482098435U);
				}
				return PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_Count;
			}
		}

		// Token: 0x17008BBD RID: 35773
		// (get) Token: 0x0601B62F RID: 112175 RVA: 0x0096407D File Offset: 0x0096227D
		public static PCID SPSiteCacheSiteIdLookupFileSysCacheMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupFileSysCacheMiss_Count == null)
				{
					PCID._SPSiteCacheSiteIdLookupFileSysCacheMiss_Count = new PCID(1316222979U);
				}
				return PCID._SPSiteCacheSiteIdLookupFileSysCacheMiss_Count;
			}
		}

		// Token: 0x17008BBE RID: 35774
		// (get) Token: 0x0601B630 RID: 112176 RVA: 0x0096409A File Offset: 0x0096229A
		public static PCID SPSiteCacheSiteIdLookupDatabaseHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupDatabaseHit_Count == null)
				{
					PCID._SPSiteCacheSiteIdLookupDatabaseHit_Count = new PCID(62233534U);
				}
				return PCID._SPSiteCacheSiteIdLookupDatabaseHit_Count;
			}
		}

		// Token: 0x17008BBF RID: 35775
		// (get) Token: 0x0601B631 RID: 112177 RVA: 0x009640B7 File Offset: 0x009622B7
		public static PCID SPSiteCacheSiteIdLookupDatabaseMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupDatabaseMiss_Count == null)
				{
					PCID._SPSiteCacheSiteIdLookupDatabaseMiss_Count = new PCID(1205153629U);
				}
				return PCID._SPSiteCacheSiteIdLookupDatabaseMiss_Count;
			}
		}

		// Token: 0x17008BC0 RID: 35776
		// (get) Token: 0x0601B632 RID: 112178 RVA: 0x009640D4 File Offset: 0x009622D4
		public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_Count == null)
				{
					PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_Count = new PCID(231519059U);
				}
				return PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_Count;
			}
		}

		// Token: 0x17008BC1 RID: 35777
		// (get) Token: 0x0601B633 RID: 112179 RVA: 0x009640F1 File Offset: 0x009622F1
		public static PCID SPSiteCacheWebAppIdLookupInMemCacheMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupInMemCacheMiss_Count == null)
				{
					PCID._SPSiteCacheWebAppIdLookupInMemCacheMiss_Count = new PCID(1056809566U);
				}
				return PCID._SPSiteCacheWebAppIdLookupInMemCacheMiss_Count;
			}
		}

		// Token: 0x17008BC2 RID: 35778
		// (get) Token: 0x0601B634 RID: 112180 RVA: 0x0096410E File Offset: 0x0096230E
		public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_Count == null)
				{
					PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_Count = new PCID(991425203U);
				}
				return PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_Count;
			}
		}

		// Token: 0x17008BC3 RID: 35779
		// (get) Token: 0x0601B635 RID: 112181 RVA: 0x0096412B File Offset: 0x0096232B
		public static PCID SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count == null)
				{
					PCID._SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count = new PCID(440649163U);
				}
				return PCID._SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count;
			}
		}

		// Token: 0x17008BC4 RID: 35780
		// (get) Token: 0x0601B636 RID: 112182 RVA: 0x00964148 File Offset: 0x00962348
		public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupDatabaseHit_Count == null)
				{
					PCID._SPSiteCacheWebAppIdLookupDatabaseHit_Count = new PCID(2094200359U);
				}
				return PCID._SPSiteCacheWebAppIdLookupDatabaseHit_Count;
			}
		}

		// Token: 0x17008BC5 RID: 35781
		// (get) Token: 0x0601B637 RID: 112183 RVA: 0x00964165 File Offset: 0x00962365
		public static PCID SPSiteCacheWebAppIdLookupDatabaseMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupDatabaseMiss_Count == null)
				{
					PCID._SPSiteCacheWebAppIdLookupDatabaseMiss_Count = new PCID(548987427U);
				}
				return PCID._SPSiteCacheWebAppIdLookupDatabaseMiss_Count;
			}
		}

		// Token: 0x17008BC6 RID: 35782
		// (get) Token: 0x0601B638 RID: 112184 RVA: 0x00964182 File Offset: 0x00962382
		public static PCID SPSiteCacheHNSCLookupInMemCacheHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupInMemCacheHit_Count == null)
				{
					PCID._SPSiteCacheHNSCLookupInMemCacheHit_Count = new PCID(101707140U);
				}
				return PCID._SPSiteCacheHNSCLookupInMemCacheHit_Count;
			}
		}

		// Token: 0x17008BC7 RID: 35783
		// (get) Token: 0x0601B639 RID: 112185 RVA: 0x0096419F File Offset: 0x0096239F
		public static PCID SPSiteCacheHNSCLookupInMemCacheMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupInMemCacheMiss_Count == null)
				{
					PCID._SPSiteCacheHNSCLookupInMemCacheMiss_Count = new PCID(39620139U);
				}
				return PCID._SPSiteCacheHNSCLookupInMemCacheMiss_Count;
			}
		}

		// Token: 0x17008BC8 RID: 35784
		// (get) Token: 0x0601B63A RID: 112186 RVA: 0x009641BC File Offset: 0x009623BC
		public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupFileSysCacheHit_Count == null)
				{
					PCID._SPSiteCacheHNSCLookupFileSysCacheHit_Count = new PCID(1707345412U);
				}
				return PCID._SPSiteCacheHNSCLookupFileSysCacheHit_Count;
			}
		}

		// Token: 0x17008BC9 RID: 35785
		// (get) Token: 0x0601B63B RID: 112187 RVA: 0x009641D9 File Offset: 0x009623D9
		public static PCID SPSiteCacheHNSCLookupFileSysCacheMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupFileSysCacheMiss_Count == null)
				{
					PCID._SPSiteCacheHNSCLookupFileSysCacheMiss_Count = new PCID(910732447U);
				}
				return PCID._SPSiteCacheHNSCLookupFileSysCacheMiss_Count;
			}
		}

		// Token: 0x17008BCA RID: 35786
		// (get) Token: 0x0601B63C RID: 112188 RVA: 0x009641F6 File Offset: 0x009623F6
		public static PCID SPSiteCacheHNSCLookupDatabaseHit_Count
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupDatabaseHit_Count == null)
				{
					PCID._SPSiteCacheHNSCLookupDatabaseHit_Count = new PCID(568065474U);
				}
				return PCID._SPSiteCacheHNSCLookupDatabaseHit_Count;
			}
		}

		// Token: 0x17008BCB RID: 35787
		// (get) Token: 0x0601B63D RID: 112189 RVA: 0x00964213 File Offset: 0x00962413
		public static PCID SPSiteCacheHNSCLookupDatabaseMiss_Count
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupDatabaseMiss_Count == null)
				{
					PCID._SPSiteCacheHNSCLookupDatabaseMiss_Count = new PCID(699605370U);
				}
				return PCID._SPSiteCacheHNSCLookupDatabaseMiss_Count;
			}
		}

		// Token: 0x17008BCC RID: 35788
		// (get) Token: 0x0601B63E RID: 112190 RVA: 0x00964230 File Offset: 0x00962430
		public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupInMemCacheHit_PerSec == null)
				{
					PCID._SPSiteCacheSiteIdLookupInMemCacheHit_PerSec = new PCID(257945931U);
				}
				return PCID._SPSiteCacheSiteIdLookupInMemCacheHit_PerSec;
			}
		}

		// Token: 0x17008BCD RID: 35789
		// (get) Token: 0x0601B63F RID: 112191 RVA: 0x0096424D File Offset: 0x0096244D
		public static PCID SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec == null)
				{
					PCID._SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec = new PCID(725426095U);
				}
				return PCID._SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec;
			}
		}

		// Token: 0x17008BCE RID: 35790
		// (get) Token: 0x0601B640 RID: 112192 RVA: 0x0096426A File Offset: 0x0096246A
		public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec == null)
				{
					PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec = new PCID(1292500796U);
				}
				return PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec;
			}
		}

		// Token: 0x17008BCF RID: 35791
		// (get) Token: 0x0601B641 RID: 112193 RVA: 0x00964287 File Offset: 0x00962487
		public static PCID SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec == null)
				{
					PCID._SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec = new PCID(2100511793U);
				}
				return PCID._SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec;
			}
		}

		// Token: 0x17008BD0 RID: 35792
		// (get) Token: 0x0601B642 RID: 112194 RVA: 0x009642A4 File Offset: 0x009624A4
		public static PCID SPSiteCacheSiteIdLookupDatabaseHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupDatabaseHit_PerSec == null)
				{
					PCID._SPSiteCacheSiteIdLookupDatabaseHit_PerSec = new PCID(1152329828U);
				}
				return PCID._SPSiteCacheSiteIdLookupDatabaseHit_PerSec;
			}
		}

		// Token: 0x17008BD1 RID: 35793
		// (get) Token: 0x0601B643 RID: 112195 RVA: 0x009642C1 File Offset: 0x009624C1
		public static PCID SPSiteCacheSiteIdLookupDatabaseMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupDatabaseMiss_PerSec == null)
				{
					PCID._SPSiteCacheSiteIdLookupDatabaseMiss_PerSec = new PCID(605783171U);
				}
				return PCID._SPSiteCacheSiteIdLookupDatabaseMiss_PerSec;
			}
		}

		// Token: 0x17008BD2 RID: 35794
		// (get) Token: 0x0601B644 RID: 112196 RVA: 0x009642DE File Offset: 0x009624DE
		public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec == null)
				{
					PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec = new PCID(1032299877U);
				}
				return PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec;
			}
		}

		// Token: 0x17008BD3 RID: 35795
		// (get) Token: 0x0601B645 RID: 112197 RVA: 0x009642FB File Offset: 0x009624FB
		public static PCID SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec == null)
				{
					PCID._SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec = new PCID(211210271U);
				}
				return PCID._SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec;
			}
		}

		// Token: 0x17008BD4 RID: 35796
		// (get) Token: 0x0601B646 RID: 112198 RVA: 0x00964318 File Offset: 0x00962518
		public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec == null)
				{
					PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec = new PCID(423215860U);
				}
				return PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec;
			}
		}

		// Token: 0x17008BD5 RID: 35797
		// (get) Token: 0x0601B647 RID: 112199 RVA: 0x00964335 File Offset: 0x00962535
		public static PCID SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec == null)
				{
					PCID._SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec = new PCID(1292808125U);
				}
				return PCID._SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec;
			}
		}

		// Token: 0x17008BD6 RID: 35798
		// (get) Token: 0x0601B648 RID: 112200 RVA: 0x00964352 File Offset: 0x00962552
		public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupDatabaseHit_PerSec == null)
				{
					PCID._SPSiteCacheWebAppIdLookupDatabaseHit_PerSec = new PCID(599975196U);
				}
				return PCID._SPSiteCacheWebAppIdLookupDatabaseHit_PerSec;
			}
		}

		// Token: 0x17008BD7 RID: 35799
		// (get) Token: 0x0601B649 RID: 112201 RVA: 0x0096436F File Offset: 0x0096256F
		public static PCID SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec == null)
				{
					PCID._SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec = new PCID(1238803317U);
				}
				return PCID._SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec;
			}
		}

		// Token: 0x17008BD8 RID: 35800
		// (get) Token: 0x0601B64A RID: 112202 RVA: 0x0096438C File Offset: 0x0096258C
		public static PCID SPSiteCacheHNSCLookupInMemCacheHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupInMemCacheHit_PerSec == null)
				{
					PCID._SPSiteCacheHNSCLookupInMemCacheHit_PerSec = new PCID(19302674U);
				}
				return PCID._SPSiteCacheHNSCLookupInMemCacheHit_PerSec;
			}
		}

		// Token: 0x17008BD9 RID: 35801
		// (get) Token: 0x0601B64B RID: 112203 RVA: 0x009643A9 File Offset: 0x009625A9
		public static PCID SPSiteCacheHNSCLookupInMemCacheMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupInMemCacheMiss_PerSec == null)
				{
					PCID._SPSiteCacheHNSCLookupInMemCacheMiss_PerSec = new PCID(1380263086U);
				}
				return PCID._SPSiteCacheHNSCLookupInMemCacheMiss_PerSec;
			}
		}

		// Token: 0x17008BDA RID: 35802
		// (get) Token: 0x0601B64C RID: 112204 RVA: 0x009643C6 File Offset: 0x009625C6
		public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupFileSysCacheHit_PerSec == null)
				{
					PCID._SPSiteCacheHNSCLookupFileSysCacheHit_PerSec = new PCID(892513190U);
				}
				return PCID._SPSiteCacheHNSCLookupFileSysCacheHit_PerSec;
			}
		}

		// Token: 0x17008BDB RID: 35803
		// (get) Token: 0x0601B64D RID: 112205 RVA: 0x009643E3 File Offset: 0x009625E3
		public static PCID SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec == null)
				{
					PCID._SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec = new PCID(1181191426U);
				}
				return PCID._SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec;
			}
		}

		// Token: 0x17008BDC RID: 35804
		// (get) Token: 0x0601B64E RID: 112206 RVA: 0x00964400 File Offset: 0x00962600
		public static PCID SPSiteCacheHNSCLookupDatabaseHit_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupDatabaseHit_PerSec == null)
				{
					PCID._SPSiteCacheHNSCLookupDatabaseHit_PerSec = new PCID(717825601U);
				}
				return PCID._SPSiteCacheHNSCLookupDatabaseHit_PerSec;
			}
		}

		// Token: 0x17008BDD RID: 35805
		// (get) Token: 0x0601B64F RID: 112207 RVA: 0x0096441D File Offset: 0x0096261D
		public static PCID SPSiteCacheHNSCLookupDatabaseMiss_PerSec
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupDatabaseMiss_PerSec == null)
				{
					PCID._SPSiteCacheHNSCLookupDatabaseMiss_PerSec = new PCID(1108737442U);
				}
				return PCID._SPSiteCacheHNSCLookupDatabaseMiss_PerSec;
			}
		}

		// Token: 0x17008BDE RID: 35806
		// (get) Token: 0x0601B650 RID: 112208 RVA: 0x0096443A File Offset: 0x0096263A
		public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase == null)
				{
					PCID._SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase = new PCID(1168560190U);
				}
				return PCID._SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase;
			}
		}

		// Token: 0x17008BDF RID: 35807
		// (get) Token: 0x0601B651 RID: 112209 RVA: 0x00964457 File Offset: 0x00962657
		public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase == null)
				{
					PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase = new PCID(2086086827U);
				}
				return PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase;
			}
		}

		// Token: 0x17008BE0 RID: 35808
		// (get) Token: 0x0601B652 RID: 112210 RVA: 0x00964474 File Offset: 0x00962674
		public static PCID SPSiteCacheSiteIdLookupDatabaseHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupDatabaseHit_RatioBase == null)
				{
					PCID._SPSiteCacheSiteIdLookupDatabaseHit_RatioBase = new PCID(1128145101U);
				}
				return PCID._SPSiteCacheSiteIdLookupDatabaseHit_RatioBase;
			}
		}

		// Token: 0x17008BE1 RID: 35809
		// (get) Token: 0x0601B653 RID: 112211 RVA: 0x00964491 File Offset: 0x00962691
		public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase == null)
				{
					PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase = new PCID(399906749U);
				}
				return PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase;
			}
		}

		// Token: 0x17008BE2 RID: 35810
		// (get) Token: 0x0601B654 RID: 112212 RVA: 0x009644AE File Offset: 0x009626AE
		public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase == null)
				{
					PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase = new PCID(1748754222U);
				}
				return PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase;
			}
		}

		// Token: 0x17008BE3 RID: 35811
		// (get) Token: 0x0601B655 RID: 112213 RVA: 0x009644CB File Offset: 0x009626CB
		public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase == null)
				{
					PCID._SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase = new PCID(1687547773U);
				}
				return PCID._SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase;
			}
		}

		// Token: 0x17008BE4 RID: 35812
		// (get) Token: 0x0601B656 RID: 112214 RVA: 0x009644E8 File Offset: 0x009626E8
		public static PCID SPSiteCacheHNSCLookupInMemCacheHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupInMemCacheHit_RatioBase == null)
				{
					PCID._SPSiteCacheHNSCLookupInMemCacheHit_RatioBase = new PCID(482292994U);
				}
				return PCID._SPSiteCacheHNSCLookupInMemCacheHit_RatioBase;
			}
		}

		// Token: 0x17008BE5 RID: 35813
		// (get) Token: 0x0601B657 RID: 112215 RVA: 0x00964505 File Offset: 0x00962705
		public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase == null)
				{
					PCID._SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase = new PCID(1256493636U);
				}
				return PCID._SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase;
			}
		}

		// Token: 0x17008BE6 RID: 35814
		// (get) Token: 0x0601B658 RID: 112216 RVA: 0x00964522 File Offset: 0x00962722
		public static PCID SPSiteCacheHNSCLookupDatabaseHit_RatioBase
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupDatabaseHit_RatioBase == null)
				{
					PCID._SPSiteCacheHNSCLookupDatabaseHit_RatioBase = new PCID(977673166U);
				}
				return PCID._SPSiteCacheHNSCLookupDatabaseHit_RatioBase;
			}
		}

		// Token: 0x17008BE7 RID: 35815
		// (get) Token: 0x0601B659 RID: 112217 RVA: 0x0096453F File Offset: 0x0096273F
		public static PCID SPSiteCacheSiteIdLookupInMemCacheHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupInMemCacheHit_Ratio == null)
				{
					PCID._SPSiteCacheSiteIdLookupInMemCacheHit_Ratio = new PCID(255777943U);
				}
				return PCID._SPSiteCacheSiteIdLookupInMemCacheHit_Ratio;
			}
		}

		// Token: 0x17008BE8 RID: 35816
		// (get) Token: 0x0601B65A RID: 112218 RVA: 0x0096455C File Offset: 0x0096275C
		public static PCID SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio == null)
				{
					PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio = new PCID(1937995057U);
				}
				return PCID._SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio;
			}
		}

		// Token: 0x17008BE9 RID: 35817
		// (get) Token: 0x0601B65B RID: 112219 RVA: 0x00964579 File Offset: 0x00962779
		public static PCID SPSiteCacheSiteIdLookupDatabaseHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheSiteIdLookupDatabaseHit_Ratio == null)
				{
					PCID._SPSiteCacheSiteIdLookupDatabaseHit_Ratio = new PCID(1821037454U);
				}
				return PCID._SPSiteCacheSiteIdLookupDatabaseHit_Ratio;
			}
		}

		// Token: 0x17008BEA RID: 35818
		// (get) Token: 0x0601B65C RID: 112220 RVA: 0x00964596 File Offset: 0x00962796
		public static PCID SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio == null)
				{
					PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio = new PCID(1660156769U);
				}
				return PCID._SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio;
			}
		}

		// Token: 0x17008BEB RID: 35819
		// (get) Token: 0x0601B65D RID: 112221 RVA: 0x009645B3 File Offset: 0x009627B3
		public static PCID SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio == null)
				{
					PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio = new PCID(1411955329U);
				}
				return PCID._SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio;
			}
		}

		// Token: 0x17008BEC RID: 35820
		// (get) Token: 0x0601B65E RID: 112222 RVA: 0x009645D0 File Offset: 0x009627D0
		public static PCID SPSiteCacheWebAppIdLookupDatabaseHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheWebAppIdLookupDatabaseHit_Ratio == null)
				{
					PCID._SPSiteCacheWebAppIdLookupDatabaseHit_Ratio = new PCID(334347797U);
				}
				return PCID._SPSiteCacheWebAppIdLookupDatabaseHit_Ratio;
			}
		}

		// Token: 0x17008BED RID: 35821
		// (get) Token: 0x0601B65F RID: 112223 RVA: 0x009645ED File Offset: 0x009627ED
		public static PCID SPSiteCacheHNSCLookupInMemCacheHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupInMemCacheHit_Ratio == null)
				{
					PCID._SPSiteCacheHNSCLookupInMemCacheHit_Ratio = new PCID(1764795832U);
				}
				return PCID._SPSiteCacheHNSCLookupInMemCacheHit_Ratio;
			}
		}

		// Token: 0x17008BEE RID: 35822
		// (get) Token: 0x0601B660 RID: 112224 RVA: 0x0096460A File Offset: 0x0096280A
		public static PCID SPSiteCacheHNSCLookupFileSysCacheHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupFileSysCacheHit_Ratio == null)
				{
					PCID._SPSiteCacheHNSCLookupFileSysCacheHit_Ratio = new PCID(184241712U);
				}
				return PCID._SPSiteCacheHNSCLookupFileSysCacheHit_Ratio;
			}
		}

		// Token: 0x17008BEF RID: 35823
		// (get) Token: 0x0601B661 RID: 112225 RVA: 0x00964627 File Offset: 0x00962827
		public static PCID SPSiteCacheHNSCLookupDatabaseHit_Ratio
		{
			get
			{
				if (PCID._SPSiteCacheHNSCLookupDatabaseHit_Ratio == null)
				{
					PCID._SPSiteCacheHNSCLookupDatabaseHit_Ratio = new PCID(1323611634U);
				}
				return PCID._SPSiteCacheHNSCLookupDatabaseHit_Ratio;
			}
		}

		// Token: 0x17008BF0 RID: 35824
		// (get) Token: 0x0601B662 RID: 112226 RVA: 0x00964644 File Offset: 0x00962844
		public static PCID PersistedAuditEventCounts
		{
			get
			{
				if (PCID._PersistedAuditEventCounts == null)
				{
					PCID._PersistedAuditEventCounts = new PCID(635546871U);
				}
				return PCID._PersistedAuditEventCounts;
			}
		}

		// Token: 0x17008BF1 RID: 35825
		// (get) Token: 0x0601B663 RID: 112227 RVA: 0x00964661 File Offset: 0x00962861
		public static PCID AuditEventCountsByOperation
		{
			get
			{
				if (PCID._AuditEventCountsByOperation == null)
				{
					PCID._AuditEventCountsByOperation = new PCID(1223188542U);
				}
				return PCID._AuditEventCountsByOperation;
			}
		}

		// Token: 0x17008BF2 RID: 35826
		// (get) Token: 0x0601B664 RID: 112228 RVA: 0x0096467E File Offset: 0x0096287E
		public static PCID ProcessPoolRequestsQueued_Count
		{
			get
			{
				if (PCID._ProcessPoolRequestsQueued_Count == null)
				{
					PCID._ProcessPoolRequestsQueued_Count = new PCID(1184816881U);
				}
				return PCID._ProcessPoolRequestsQueued_Count;
			}
		}

		// Token: 0x17008BF3 RID: 35827
		// (get) Token: 0x0601B665 RID: 112229 RVA: 0x0096469B File Offset: 0x0096289B
		public static PCID ProcessPoolRequestsActive_Count
		{
			get
			{
				if (PCID._ProcessPoolRequestsActive_Count == null)
				{
					PCID._ProcessPoolRequestsActive_Count = new PCID(524723159U);
				}
				return PCID._ProcessPoolRequestsActive_Count;
			}
		}

		// Token: 0x17008BF4 RID: 35828
		// (get) Token: 0x0601B666 RID: 112230 RVA: 0x009646B8 File Offset: 0x009628B8
		public static PCID ProcessPoolRequestsTimedoutTotal_Count
		{
			get
			{
				if (PCID._ProcessPoolRequestsTimedoutTotal_Count == null)
				{
					PCID._ProcessPoolRequestsTimedoutTotal_Count = new PCID(1761657286U);
				}
				return PCID._ProcessPoolRequestsTimedoutTotal_Count;
			}
		}

		// Token: 0x17008BF5 RID: 35829
		// (get) Token: 0x0601B667 RID: 112231 RVA: 0x009646D5 File Offset: 0x009628D5
		public static PCID ProcessPoolRequestsTotal_Count
		{
			get
			{
				if (PCID._ProcessPoolRequestsTotal_Count == null)
				{
					PCID._ProcessPoolRequestsTotal_Count = new PCID(223668953U);
				}
				return PCID._ProcessPoolRequestsTotal_Count;
			}
		}

		// Token: 0x17008BF6 RID: 35830
		// (get) Token: 0x0601B668 RID: 112232 RVA: 0x009646F2 File Offset: 0x009628F2
		public static PCID ProcessPoolRequestsPerSec_Count
		{
			get
			{
				if (PCID._ProcessPoolRequestsPerSec_Count == null)
				{
					PCID._ProcessPoolRequestsPerSec_Count = new PCID(239130421U);
				}
				return PCID._ProcessPoolRequestsPerSec_Count;
			}
		}

		// Token: 0x17008BF7 RID: 35831
		// (get) Token: 0x0601B669 RID: 112233 RVA: 0x0096470F File Offset: 0x0096290F
		public static PCID ProcessPoolProcessesAvailable_Count
		{
			get
			{
				if (PCID._ProcessPoolProcessesAvailable_Count == null)
				{
					PCID._ProcessPoolProcessesAvailable_Count = new PCID(1715270220U);
				}
				return PCID._ProcessPoolProcessesAvailable_Count;
			}
		}

		// Token: 0x17008BF8 RID: 35832
		// (get) Token: 0x0601B66A RID: 112234 RVA: 0x0096472C File Offset: 0x0096292C
		public static PCID ProcessPoolProcessesStarting_Count
		{
			get
			{
				if (PCID._ProcessPoolProcessesStarting_Count == null)
				{
					PCID._ProcessPoolProcessesStarting_Count = new PCID(1842387808U);
				}
				return PCID._ProcessPoolProcessesStarting_Count;
			}
		}

		// Token: 0x17008BF9 RID: 35833
		// (get) Token: 0x0601B66B RID: 112235 RVA: 0x00964749 File Offset: 0x00962949
		public static PCID ProcessPoolProcessesStopping_Count
		{
			get
			{
				if (PCID._ProcessPoolProcessesStopping_Count == null)
				{
					PCID._ProcessPoolProcessesStopping_Count = new PCID(1398102876U);
				}
				return PCID._ProcessPoolProcessesStopping_Count;
			}
		}

		// Token: 0x17008BFA RID: 35834
		// (get) Token: 0x0601B66C RID: 112236 RVA: 0x00964766 File Offset: 0x00962966
		public static PCID ProcessPoolProcessesAbandoned_Count
		{
			get
			{
				if (PCID._ProcessPoolProcessesAbandoned_Count == null)
				{
					PCID._ProcessPoolProcessesAbandoned_Count = new PCID(1119429457U);
				}
				return PCID._ProcessPoolProcessesAbandoned_Count;
			}
		}

		// Token: 0x17008BFB RID: 35835
		// (get) Token: 0x0601B66D RID: 112237 RVA: 0x00964783 File Offset: 0x00962983
		public static PCID ProcessesStartedTotal_Count
		{
			get
			{
				if (PCID._ProcessesStartedTotal_Count == null)
				{
					PCID._ProcessesStartedTotal_Count = new PCID(1924406078U);
				}
				return PCID._ProcessesStartedTotal_Count;
			}
		}

		// Token: 0x17008BFC RID: 35836
		// (get) Token: 0x0601B66E RID: 112238 RVA: 0x009647A0 File Offset: 0x009629A0
		public static PCID DocConvQueue_Count
		{
			get
			{
				if (PCID._DocConvQueue_Count == null)
				{
					PCID._DocConvQueue_Count = new PCID(1974169466U);
				}
				return PCID._DocConvQueue_Count;
			}
		}

		// Token: 0x17008BFD RID: 35837
		// (get) Token: 0x0601B66F RID: 112239 RVA: 0x009647BD File Offset: 0x009629BD
		public static PCID IncomingEmail_Rate
		{
			get
			{
				if (PCID._IncomingEmail_Rate == null)
				{
					PCID._IncomingEmail_Rate = new PCID(1746690350U);
				}
				return PCID._IncomingEmail_Rate;
			}
		}

		// Token: 0x17008BFE RID: 35838
		// (get) Token: 0x0601B670 RID: 112240 RVA: 0x009647DA File Offset: 0x009629DA
		public static PCID BSqmDatafilesReceived
		{
			get
			{
				if (PCID._BSqmDatafilesReceived == null)
				{
					PCID._BSqmDatafilesReceived = new PCID(2048655276U);
				}
				return PCID._BSqmDatafilesReceived;
			}
		}

		// Token: 0x17008BFF RID: 35839
		// (get) Token: 0x0601B671 RID: 112241 RVA: 0x009647F7 File Offset: 0x009629F7
		public static PCID BSqmDatafilesDiscarded
		{
			get
			{
				if (PCID._BSqmDatafilesDiscarded == null)
				{
					PCID._BSqmDatafilesDiscarded = new PCID(993162411U);
				}
				return PCID._BSqmDatafilesDiscarded;
			}
		}

		// Token: 0x17008C00 RID: 35840
		// (get) Token: 0x0601B672 RID: 112242 RVA: 0x00964814 File Offset: 0x00962A14
		public static PCID BSqmDatafilesOverwritten
		{
			get
			{
				if (PCID._BSqmDatafilesOverwritten == null)
				{
					PCID._BSqmDatafilesOverwritten = new PCID(1704136611U);
				}
				return PCID._BSqmDatafilesOverwritten;
			}
		}

		// Token: 0x17008C01 RID: 35841
		// (get) Token: 0x0601B673 RID: 112243 RVA: 0x00964831 File Offset: 0x00962A31
		public static PCID BSqmDatafilesReceivedRate
		{
			get
			{
				if (PCID._BSqmDatafilesReceivedRate == null)
				{
					PCID._BSqmDatafilesReceivedRate = new PCID(179552925U);
				}
				return PCID._BSqmDatafilesReceivedRate;
			}
		}

		// Token: 0x17008C02 RID: 35842
		// (get) Token: 0x0601B674 RID: 112244 RVA: 0x0096484E File Offset: 0x00962A4E
		public static PCID BSqmDatafilesDiscardedRate
		{
			get
			{
				if (PCID._BSqmDatafilesDiscardedRate == null)
				{
					PCID._BSqmDatafilesDiscardedRate = new PCID(1977083200U);
				}
				return PCID._BSqmDatafilesDiscardedRate;
			}
		}

		// Token: 0x17008C03 RID: 35843
		// (get) Token: 0x0601B675 RID: 112245 RVA: 0x0096486B File Offset: 0x00962A6B
		public static PCID BSqmDatafilesOverwrittenRate
		{
			get
			{
				if (PCID._BSqmDatafilesOverwrittenRate == null)
				{
					PCID._BSqmDatafilesOverwrittenRate = new PCID(1658285204U);
				}
				return PCID._BSqmDatafilesOverwrittenRate;
			}
		}

		// Token: 0x17008C04 RID: 35844
		// (get) Token: 0x0601B676 RID: 112246 RVA: 0x00964888 File Offset: 0x00962A88
		public static PCID Cache_Total_Read_Requests
		{
			get
			{
				if (PCID._Cache_Total_Read_Requests == null)
				{
					PCID._Cache_Total_Read_Requests = new PCID(940929059U);
				}
				return PCID._Cache_Total_Read_Requests;
			}
		}

		// Token: 0x17008C05 RID: 35845
		// (get) Token: 0x0601B677 RID: 112247 RVA: 0x009648A5 File Offset: 0x00962AA5
		public static PCID Cache_Read_Requests_Per_Sec
		{
			get
			{
				if (PCID._Cache_Read_Requests_Per_Sec == null)
				{
					PCID._Cache_Read_Requests_Per_Sec = new PCID(59082847U);
				}
				return PCID._Cache_Read_Requests_Per_Sec;
			}
		}

		// Token: 0x17008C06 RID: 35846
		// (get) Token: 0x0601B678 RID: 112248 RVA: 0x009648C2 File Offset: 0x00962AC2
		public static PCID Cache_Hit_Ratio_Raw_Base
		{
			get
			{
				if (PCID._Cache_Hit_Ratio_Raw_Base == null)
				{
					PCID._Cache_Hit_Ratio_Raw_Base = new PCID(743030836U);
				}
				return PCID._Cache_Hit_Ratio_Raw_Base;
			}
		}

		// Token: 0x17008C07 RID: 35847
		// (get) Token: 0x0601B679 RID: 112249 RVA: 0x009648DF File Offset: 0x00962ADF
		public static PCID Cache_Hit_Ratio
		{
			get
			{
				if (PCID._Cache_Hit_Ratio == null)
				{
					PCID._Cache_Hit_Ratio = new PCID(1767086309U);
				}
				return PCID._Cache_Hit_Ratio;
			}
		}

		// Token: 0x17008C08 RID: 35848
		// (get) Token: 0x0601B67A RID: 112250 RVA: 0x009648FC File Offset: 0x00962AFC
		public static PCID Cache_Total_Write_Requests
		{
			get
			{
				if (PCID._Cache_Total_Write_Requests == null)
				{
					PCID._Cache_Total_Write_Requests = new PCID(1725737475U);
				}
				return PCID._Cache_Total_Write_Requests;
			}
		}

		// Token: 0x17008C09 RID: 35849
		// (get) Token: 0x0601B67B RID: 112251 RVA: 0x00964919 File Offset: 0x00962B19
		public static PCID Cache_Write_Requests_Per_Sec
		{
			get
			{
				if (PCID._Cache_Write_Requests_Per_Sec == null)
				{
					PCID._Cache_Write_Requests_Per_Sec = new PCID(752927287U);
				}
				return PCID._Cache_Write_Requests_Per_Sec;
			}
		}

		// Token: 0x17008C0A RID: 35850
		// (get) Token: 0x0601B67C RID: 112252 RVA: 0x00964936 File Offset: 0x00962B36
		public static PCID Cache_Data_Trnsfr_Per_Sec
		{
			get
			{
				if (PCID._Cache_Data_Trnsfr_Per_Sec == null)
				{
					PCID._Cache_Data_Trnsfr_Per_Sec = new PCID(1641417344U);
				}
				return PCID._Cache_Data_Trnsfr_Per_Sec;
			}
		}

		// Token: 0x17008C0B RID: 35851
		// (get) Token: 0x0601B67D RID: 112253 RVA: 0x00964953 File Offset: 0x00962B53
		public static PCID Cache_Miss_Count
		{
			get
			{
				if (PCID._Cache_Miss_Count == null)
				{
					PCID._Cache_Miss_Count = new PCID(1633794482U);
				}
				return PCID._Cache_Miss_Count;
			}
		}

		// Token: 0x17008C0C RID: 35852
		// (get) Token: 0x0601B67E RID: 112254 RVA: 0x00964970 File Offset: 0x00962B70
		public static PCID Cachel_Hit_Count
		{
			get
			{
				if (PCID._Cachel_Hit_Count == null)
				{
					PCID._Cachel_Hit_Count = new PCID(2044379466U);
				}
				return PCID._Cachel_Hit_Count;
			}
		}

		// Token: 0x17008C0D RID: 35853
		// (get) Token: 0x0601B67F RID: 112255 RVA: 0x0096498D File Offset: 0x00962B8D
		public static PCID SiteFeatures
		{
			get
			{
				if (PCID._SiteFeatures == null)
				{
					PCID._SiteFeatures = new PCID(1940755171U);
				}
				return PCID._SiteFeatures;
			}
		}

		// Token: 0x17008C0E RID: 35854
		// (get) Token: 0x0601B680 RID: 112256 RVA: 0x009649AA File Offset: 0x00962BAA
		public static PCID SiteCollectionFeatures
		{
			get
			{
				if (PCID._SiteCollectionFeatures == null)
				{
					PCID._SiteCollectionFeatures = new PCID(1696140529U);
				}
				return PCID._SiteCollectionFeatures;
			}
		}

		// Token: 0x17008C0F RID: 35855
		// (get) Token: 0x0601B681 RID: 112257 RVA: 0x009649C7 File Offset: 0x00962BC7
		public static PCID Lists
		{
			get
			{
				if (PCID._Lists == null)
				{
					PCID._Lists = new PCID(1806247611U);
				}
				return PCID._Lists;
			}
		}

		// Token: 0x17008C10 RID: 35856
		// (get) Token: 0x0601B682 RID: 112258 RVA: 0x009649E4 File Offset: 0x00962BE4
		public static PCID Modules
		{
			get
			{
				if (PCID._Modules == null)
				{
					PCID._Modules = new PCID(1607190715U);
				}
				return PCID._Modules;
			}
		}

		// Token: 0x17008C11 RID: 35857
		// (get) Token: 0x0601B683 RID: 112259 RVA: 0x00964A01 File Offset: 0x00962C01
		public static PCID IssueOAuthS2SApplicationOnlyToken
		{
			get
			{
				if (PCID._IssueOAuthS2SApplicationOnlyToken == null)
				{
					PCID._IssueOAuthS2SApplicationOnlyToken = new PCID(452371763U);
				}
				return PCID._IssueOAuthS2SApplicationOnlyToken;
			}
		}

		// Token: 0x17008C12 RID: 35858
		// (get) Token: 0x0601B684 RID: 112260 RVA: 0x00964A1E File Offset: 0x00962C1E
		public static PCID IssueOAuthS2SApplicationOnlyTokenErrors
		{
			get
			{
				if (PCID._IssueOAuthS2SApplicationOnlyTokenErrors == null)
				{
					PCID._IssueOAuthS2SApplicationOnlyTokenErrors = new PCID(22380278U);
				}
				return PCID._IssueOAuthS2SApplicationOnlyTokenErrors;
			}
		}

		// Token: 0x17008C13 RID: 35859
		// (get) Token: 0x0601B685 RID: 112261 RVA: 0x00964A3B File Offset: 0x00962C3B
		public static PCID IssueOAuthS2SApplicationOnlyTokenLatency
		{
			get
			{
				if (PCID._IssueOAuthS2SApplicationOnlyTokenLatency == null)
				{
					PCID._IssueOAuthS2SApplicationOnlyTokenLatency = new PCID(1860729234U);
				}
				return PCID._IssueOAuthS2SApplicationOnlyTokenLatency;
			}
		}

		// Token: 0x17008C14 RID: 35860
		// (get) Token: 0x0601B686 RID: 112262 RVA: 0x00964A58 File Offset: 0x00962C58
		public static PCID IssueOAuthS2SUserDelegationToken
		{
			get
			{
				if (PCID._IssueOAuthS2SUserDelegationToken == null)
				{
					PCID._IssueOAuthS2SUserDelegationToken = new PCID(929638942U);
				}
				return PCID._IssueOAuthS2SUserDelegationToken;
			}
		}

		// Token: 0x17008C15 RID: 35861
		// (get) Token: 0x0601B687 RID: 112263 RVA: 0x00964A75 File Offset: 0x00962C75
		public static PCID IssueOAuthS2SUserDelegationTokenErrors
		{
			get
			{
				if (PCID._IssueOAuthS2SUserDelegationTokenErrors == null)
				{
					PCID._IssueOAuthS2SUserDelegationTokenErrors = new PCID(1403468102U);
				}
				return PCID._IssueOAuthS2SUserDelegationTokenErrors;
			}
		}

		// Token: 0x17008C16 RID: 35862
		// (get) Token: 0x0601B688 RID: 112264 RVA: 0x00964A92 File Offset: 0x00962C92
		public static PCID IssueOAuthS2SUserDelegationTokenLatency
		{
			get
			{
				if (PCID._IssueOAuthS2SUserDelegationTokenLatency == null)
				{
					PCID._IssueOAuthS2SUserDelegationTokenLatency = new PCID(1666216089U);
				}
				return PCID._IssueOAuthS2SUserDelegationTokenLatency;
			}
		}

		// Token: 0x17008C17 RID: 35863
		// (get) Token: 0x0601B689 RID: 112265 RVA: 0x00964AAF File Offset: 0x00962CAF
		public static PCID IssueLoopbackToken
		{
			get
			{
				if (PCID._IssueLoopbackToken == null)
				{
					PCID._IssueLoopbackToken = new PCID(1240500710U);
				}
				return PCID._IssueLoopbackToken;
			}
		}

		// Token: 0x17008C18 RID: 35864
		// (get) Token: 0x0601B68A RID: 112266 RVA: 0x00964ACC File Offset: 0x00962CCC
		public static PCID IssueLoopbackTokenErrors
		{
			get
			{
				if (PCID._IssueLoopbackTokenErrors == null)
				{
					PCID._IssueLoopbackTokenErrors = new PCID(2022835110U);
				}
				return PCID._IssueLoopbackTokenErrors;
			}
		}

		// Token: 0x17008C19 RID: 35865
		// (get) Token: 0x0601B68B RID: 112267 RVA: 0x00964AE9 File Offset: 0x00962CE9
		public static PCID IssueLoopbackTokenLatency
		{
			get
			{
				if (PCID._IssueLoopbackTokenLatency == null)
				{
					PCID._IssueLoopbackTokenLatency = new PCID(1449846635U);
				}
				return PCID._IssueLoopbackTokenLatency;
			}
		}

		// Token: 0x17008C1A RID: 35866
		// (get) Token: 0x0601B68C RID: 112268 RVA: 0x00964B06 File Offset: 0x00962D06
		public static PCID GetAuthenticatorToken
		{
			get
			{
				if (PCID._GetAuthenticatorToken == null)
				{
					PCID._GetAuthenticatorToken = new PCID(1446220536U);
				}
				return PCID._GetAuthenticatorToken;
			}
		}

		// Token: 0x17008C1B RID: 35867
		// (get) Token: 0x0601B68D RID: 112269 RVA: 0x00964B23 File Offset: 0x00962D23
		public static PCID GetAuthenticatorTokenErrors
		{
			get
			{
				if (PCID._GetAuthenticatorTokenErrors == null)
				{
					PCID._GetAuthenticatorTokenErrors = new PCID(175219971U);
				}
				return PCID._GetAuthenticatorTokenErrors;
			}
		}

		// Token: 0x17008C1C RID: 35868
		// (get) Token: 0x0601B68E RID: 112270 RVA: 0x00964B40 File Offset: 0x00962D40
		public static PCID GetAuthenticatorTokenLatency
		{
			get
			{
				if (PCID._GetAuthenticatorTokenLatency == null)
				{
					PCID._GetAuthenticatorTokenLatency = new PCID(1244891163U);
				}
				return PCID._GetAuthenticatorTokenLatency;
			}
		}

		// Token: 0x17008C1D RID: 35869
		// (get) Token: 0x0601B68F RID: 112271 RVA: 0x00964B5D File Offset: 0x00962D5D
		public static PCID RequestSelfIssuedToken
		{
			get
			{
				if (PCID._RequestSelfIssuedToken == null)
				{
					PCID._RequestSelfIssuedToken = new PCID(734595606U);
				}
				return PCID._RequestSelfIssuedToken;
			}
		}

		// Token: 0x17008C1E RID: 35870
		// (get) Token: 0x0601B690 RID: 112272 RVA: 0x00964B7A File Offset: 0x00962D7A
		public static PCID RequestSelfIssuedTokenErrors
		{
			get
			{
				if (PCID._RequestSelfIssuedTokenErrors == null)
				{
					PCID._RequestSelfIssuedTokenErrors = new PCID(1943782009U);
				}
				return PCID._RequestSelfIssuedTokenErrors;
			}
		}

		// Token: 0x17008C1F RID: 35871
		// (get) Token: 0x0601B691 RID: 112273 RVA: 0x00964B97 File Offset: 0x00962D97
		public static PCID RequestSelfIssuedTokenLatency
		{
			get
			{
				if (PCID._RequestSelfIssuedTokenLatency == null)
				{
					PCID._RequestSelfIssuedTokenLatency = new PCID(531315940U);
				}
				return PCID._RequestSelfIssuedTokenLatency;
			}
		}

		// Token: 0x17008C20 RID: 35872
		// (get) Token: 0x0601B692 RID: 112274 RVA: 0x00964BB4 File Offset: 0x00962DB4
		public static PCID RequestExternalS2SToken
		{
			get
			{
				if (PCID._RequestExternalS2SToken == null)
				{
					PCID._RequestExternalS2SToken = new PCID(622462930U);
				}
				return PCID._RequestExternalS2SToken;
			}
		}

		// Token: 0x17008C21 RID: 35873
		// (get) Token: 0x0601B693 RID: 112275 RVA: 0x00964BD1 File Offset: 0x00962DD1
		public static PCID RequestExternalS2STokenErrors
		{
			get
			{
				if (PCID._RequestExternalS2STokenErrors == null)
				{
					PCID._RequestExternalS2STokenErrors = new PCID(1705714011U);
				}
				return PCID._RequestExternalS2STokenErrors;
			}
		}

		// Token: 0x17008C22 RID: 35874
		// (get) Token: 0x0601B694 RID: 112276 RVA: 0x00964BEE File Offset: 0x00962DEE
		public static PCID RequestExternalS2STokenLatency
		{
			get
			{
				if (PCID._RequestExternalS2STokenLatency == null)
				{
					PCID._RequestExternalS2STokenLatency = new PCID(1866995698U);
				}
				return PCID._RequestExternalS2STokenLatency;
			}
		}

		// Token: 0x17008C23 RID: 35875
		// (get) Token: 0x0601B695 RID: 112277 RVA: 0x00964C0B File Offset: 0x00962E0B
		public static PCID SerializeOAuthS2SCredentials
		{
			get
			{
				if (PCID._SerializeOAuthS2SCredentials == null)
				{
					PCID._SerializeOAuthS2SCredentials = new PCID(1373700326U);
				}
				return PCID._SerializeOAuthS2SCredentials;
			}
		}

		// Token: 0x17008C24 RID: 35876
		// (get) Token: 0x0601B696 RID: 112278 RVA: 0x00964C28 File Offset: 0x00962E28
		public static PCID SerializeOAuthS2SCredentialsErrors
		{
			get
			{
				if (PCID._SerializeOAuthS2SCredentialsErrors == null)
				{
					PCID._SerializeOAuthS2SCredentialsErrors = new PCID(703716045U);
				}
				return PCID._SerializeOAuthS2SCredentialsErrors;
			}
		}

		// Token: 0x17008C25 RID: 35877
		// (get) Token: 0x0601B697 RID: 112279 RVA: 0x00964C45 File Offset: 0x00962E45
		public static PCID SerializeOAuthS2SCredentialsLatency
		{
			get
			{
				if (PCID._SerializeOAuthS2SCredentialsLatency == null)
				{
					PCID._SerializeOAuthS2SCredentialsLatency = new PCID(900967926U);
				}
				return PCID._SerializeOAuthS2SCredentialsLatency;
			}
		}

		// Token: 0x17008C26 RID: 35878
		// (get) Token: 0x0601B698 RID: 112280 RVA: 0x00964C62 File Offset: 0x00962E62
		public static PCID DeserializeOAuthS2SCredentials
		{
			get
			{
				if (PCID._DeserializeOAuthS2SCredentials == null)
				{
					PCID._DeserializeOAuthS2SCredentials = new PCID(398691410U);
				}
				return PCID._DeserializeOAuthS2SCredentials;
			}
		}

		// Token: 0x17008C27 RID: 35879
		// (get) Token: 0x0601B699 RID: 112281 RVA: 0x00964C7F File Offset: 0x00962E7F
		public static PCID DeserializeOAuthS2SCredentialsErrors
		{
			get
			{
				if (PCID._DeserializeOAuthS2SCredentialsErrors == null)
				{
					PCID._DeserializeOAuthS2SCredentialsErrors = new PCID(184436727U);
				}
				return PCID._DeserializeOAuthS2SCredentialsErrors;
			}
		}

		// Token: 0x17008C28 RID: 35880
		// (get) Token: 0x0601B69A RID: 112282 RVA: 0x00964C9C File Offset: 0x00962E9C
		public static PCID DeserializeOAuthS2SCredentialsLatency
		{
			get
			{
				if (PCID._DeserializeOAuthS2SCredentialsLatency == null)
				{
					PCID._DeserializeOAuthS2SCredentialsLatency = new PCID(976126949U);
				}
				return PCID._DeserializeOAuthS2SCredentialsLatency;
			}
		}

		// Token: 0x17008C29 RID: 35881
		// (get) Token: 0x0601B69B RID: 112283 RVA: 0x00964CB9 File Offset: 0x00962EB9
		public static PCID Marketplace_Outgoing_Hit_Count
		{
			get
			{
				if (PCID._Marketplace_Outgoing_Hit_Count == null)
				{
					PCID._Marketplace_Outgoing_Hit_Count = new PCID(401756835U);
				}
				return PCID._Marketplace_Outgoing_Hit_Count;
			}
		}

		// Token: 0x17008C2A RID: 35882
		// (get) Token: 0x0601B69C RID: 112284 RVA: 0x00964CD6 File Offset: 0x00962ED6
		public static PCID S2S_Incoming_Hit_Count
		{
			get
			{
				if (PCID._S2S_Incoming_Hit_Count == null)
				{
					PCID._S2S_Incoming_Hit_Count = new PCID(1662431059U);
				}
				return PCID._S2S_Incoming_Hit_Count;
			}
		}

		// Token: 0x17008C2B RID: 35883
		// (get) Token: 0x0601B69D RID: 112285 RVA: 0x00964CF3 File Offset: 0x00962EF3
		public static PCID Marketplace_Outgoing_Exceeding_Hit_Count
		{
			get
			{
				if (PCID._Marketplace_Outgoing_Exceeding_Hit_Count == null)
				{
					PCID._Marketplace_Outgoing_Exceeding_Hit_Count = new PCID(1696280052U);
				}
				return PCID._Marketplace_Outgoing_Exceeding_Hit_Count;
			}
		}

		// Token: 0x17008C2C RID: 35884
		// (get) Token: 0x0601B69E RID: 112286 RVA: 0x00964D10 File Offset: 0x00962F10
		public static PCID S2S_Incoming_Exceeding_Hit_Count
		{
			get
			{
				if (PCID._S2S_Incoming_Exceeding_Hit_Count == null)
				{
					PCID._S2S_Incoming_Exceeding_Hit_Count = new PCID(1541893851U);
				}
				return PCID._S2S_Incoming_Exceeding_Hit_Count;
			}
		}

		// Token: 0x17008C2D RID: 35885
		// (get) Token: 0x0601B69F RID: 112287 RVA: 0x00964D2D File Offset: 0x00962F2D
		public static PCID Marketplace_Incoming_Hit_Count
		{
			get
			{
				if (PCID._Marketplace_Incoming_Hit_Count == null)
				{
					PCID._Marketplace_Incoming_Hit_Count = new PCID(827037482U);
				}
				return PCID._Marketplace_Incoming_Hit_Count;
			}
		}

		// Token: 0x17008C2E RID: 35886
		// (get) Token: 0x0601B6A0 RID: 112288 RVA: 0x00964D4A File Offset: 0x00962F4A
		public static PCID Marketplace_Incoming_Exceeding_Hit_Count
		{
			get
			{
				if (PCID._Marketplace_Incoming_Exceeding_Hit_Count == null)
				{
					PCID._Marketplace_Incoming_Exceeding_Hit_Count = new PCID(1366899222U);
				}
				return PCID._Marketplace_Incoming_Exceeding_Hit_Count;
			}
		}

		// Token: 0x17008C2F RID: 35887
		// (get) Token: 0x0601B6A1 RID: 112289 RVA: 0x00964D67 File Offset: 0x00962F67
		public static PCID Loopback_Incoming_Hit_Count
		{
			get
			{
				if (PCID._Loopback_Incoming_Hit_Count == null)
				{
					PCID._Loopback_Incoming_Hit_Count = new PCID(1954617178U);
				}
				return PCID._Loopback_Incoming_Hit_Count;
			}
		}

		// Token: 0x17008C30 RID: 35888
		// (get) Token: 0x0601B6A2 RID: 112290 RVA: 0x00964D84 File Offset: 0x00962F84
		public static PCID Loopback_Incoming_Exceeding_Hit_Count
		{
			get
			{
				if (PCID._Loopback_Incoming_Exceeding_Hit_Count == null)
				{
					PCID._Loopback_Incoming_Exceeding_Hit_Count = new PCID(168041735U);
				}
				return PCID._Loopback_Incoming_Exceeding_Hit_Count;
			}
		}

		// Token: 0x17008C31 RID: 35889
		// (get) Token: 0x0601B6A3 RID: 112291 RVA: 0x00964DA1 File Offset: 0x00962FA1
		public static PCID S2S_Incoming_RPS
		{
			get
			{
				if (PCID._S2S_Incoming_RPS == null)
				{
					PCID._S2S_Incoming_RPS = new PCID(1741119759U);
				}
				return PCID._S2S_Incoming_RPS;
			}
		}

		// Token: 0x17008C32 RID: 35890
		// (get) Token: 0x0601B6A4 RID: 112292 RVA: 0x00964DBE File Offset: 0x00962FBE
		public static PCID S2S_Incoming_Avg_Latency
		{
			get
			{
				if (PCID._S2S_Incoming_Avg_Latency == null)
				{
					PCID._S2S_Incoming_Avg_Latency = new PCID(276519549U);
				}
				return PCID._S2S_Incoming_Avg_Latency;
			}
		}

		// Token: 0x17008C33 RID: 35891
		// (get) Token: 0x0601B6A5 RID: 112293 RVA: 0x00964DDB File Offset: 0x00962FDB
		public static PCID Marketplace_Incoming_RPS
		{
			get
			{
				if (PCID._Marketplace_Incoming_RPS == null)
				{
					PCID._Marketplace_Incoming_RPS = new PCID(652106026U);
				}
				return PCID._Marketplace_Incoming_RPS;
			}
		}

		// Token: 0x17008C34 RID: 35892
		// (get) Token: 0x0601B6A6 RID: 112294 RVA: 0x00964DF8 File Offset: 0x00962FF8
		public static PCID Marketplace_Incoming_Avg_Latency
		{
			get
			{
				if (PCID._Marketplace_Incoming_Avg_Latency == null)
				{
					PCID._Marketplace_Incoming_Avg_Latency = new PCID(673190438U);
				}
				return PCID._Marketplace_Incoming_Avg_Latency;
			}
		}

		// Token: 0x17008C35 RID: 35893
		// (get) Token: 0x0601B6A7 RID: 112295 RVA: 0x00964E15 File Offset: 0x00963015
		public static PCID Loopback_Incoming_RPS
		{
			get
			{
				if (PCID._Loopback_Incoming_RPS == null)
				{
					PCID._Loopback_Incoming_RPS = new PCID(945868640U);
				}
				return PCID._Loopback_Incoming_RPS;
			}
		}

		// Token: 0x17008C36 RID: 35894
		// (get) Token: 0x0601B6A8 RID: 112296 RVA: 0x00964E32 File Offset: 0x00963032
		public static PCID Loopback_Incoming_Avg_Latency
		{
			get
			{
				if (PCID._Loopback_Incoming_Avg_Latency == null)
				{
					PCID._Loopback_Incoming_Avg_Latency = new PCID(1474345253U);
				}
				return PCID._Loopback_Incoming_Avg_Latency;
			}
		}

		// Token: 0x17008C37 RID: 35895
		// (get) Token: 0x0601B6A9 RID: 112297 RVA: 0x00964E4F File Offset: 0x0096304F
		public static PCID Marketplace_Outgoing_RPS
		{
			get
			{
				if (PCID._Marketplace_Outgoing_RPS == null)
				{
					PCID._Marketplace_Outgoing_RPS = new PCID(177244839U);
				}
				return PCID._Marketplace_Outgoing_RPS;
			}
		}

		// Token: 0x17008C38 RID: 35896
		// (get) Token: 0x0601B6AA RID: 112298 RVA: 0x00964E6C File Offset: 0x0096306C
		public static PCID Marketplace_Outgoing_Avg_Latency
		{
			get
			{
				if (PCID._Marketplace_Outgoing_Avg_Latency == null)
				{
					PCID._Marketplace_Outgoing_Avg_Latency = new PCID(306356895U);
				}
				return PCID._Marketplace_Outgoing_Avg_Latency;
			}
		}

		// Token: 0x17008C39 RID: 35897
		// (get) Token: 0x0601B6AB RID: 112299 RVA: 0x00964E89 File Offset: 0x00963089
		public static PCID OAuth2TokenIssueCount
		{
			get
			{
				if (PCID._OAuth2TokenIssueCount == null)
				{
					PCID._OAuth2TokenIssueCount = new PCID(667875644U);
				}
				return PCID._OAuth2TokenIssueCount;
			}
		}

		// Token: 0x17008C3A RID: 35898
		// (get) Token: 0x0601B6AC RID: 112300 RVA: 0x00964EA6 File Offset: 0x009630A6
		public static PCID OAuth2TokenIssueErrors
		{
			get
			{
				if (PCID._OAuth2TokenIssueErrors == null)
				{
					PCID._OAuth2TokenIssueErrors = new PCID(1635629692U);
				}
				return PCID._OAuth2TokenIssueErrors;
			}
		}

		// Token: 0x17008C3B RID: 35899
		// (get) Token: 0x0601B6AD RID: 112301 RVA: 0x00964EC3 File Offset: 0x009630C3
		public static PCID OAuth2TokenIssueLatency
		{
			get
			{
				if (PCID._OAuth2TokenIssueLatency == null)
				{
					PCID._OAuth2TokenIssueLatency = new PCID(1177333545U);
				}
				return PCID._OAuth2TokenIssueLatency;
			}
		}

		// Token: 0x17008C3C RID: 35900
		// (get) Token: 0x0601B6AE RID: 112302 RVA: 0x00964EE0 File Offset: 0x009630E0
		public static PCID Bootstrap_Offline_Count
		{
			get
			{
				if (PCID._Bootstrap_Offline_Count == null)
				{
					PCID._Bootstrap_Offline_Count = new PCID(304011489U);
				}
				return PCID._Bootstrap_Offline_Count;
			}
		}

		// Token: 0x17008C3D RID: 35901
		// (get) Token: 0x0601B6AF RID: 112303 RVA: 0x00964EFD File Offset: 0x009630FD
		public static PCID Bootstrap_Offline_Duration
		{
			get
			{
				if (PCID._Bootstrap_Offline_Duration == null)
				{
					PCID._Bootstrap_Offline_Duration = new PCID(920517416U);
				}
				return PCID._Bootstrap_Offline_Duration;
			}
		}

		// Token: 0x17008C3E RID: 35902
		// (get) Token: 0x0601B6B0 RID: 112304 RVA: 0x00964F1A File Offset: 0x0096311A
		public static PCID Bootstrap_Online_Count
		{
			get
			{
				if (PCID._Bootstrap_Online_Count == null)
				{
					PCID._Bootstrap_Online_Count = new PCID(1866824501U);
				}
				return PCID._Bootstrap_Online_Count;
			}
		}

		// Token: 0x17008C3F RID: 35903
		// (get) Token: 0x0601B6B1 RID: 112305 RVA: 0x00964F37 File Offset: 0x00963137
		public static PCID Bootstrap_Online_Duration
		{
			get
			{
				if (PCID._Bootstrap_Online_Duration == null)
				{
					PCID._Bootstrap_Online_Duration = new PCID(1245905372U);
				}
				return PCID._Bootstrap_Online_Duration;
			}
		}

		// Token: 0x17008C40 RID: 35904
		// (get) Token: 0x0601B6B2 RID: 112306 RVA: 0x00964F54 File Offset: 0x00963154
		public static PCID Encryption_Count
		{
			get
			{
				if (PCID._Encryption_Count == null)
				{
					PCID._Encryption_Count = new PCID(421795056U);
				}
				return PCID._Encryption_Count;
			}
		}

		// Token: 0x17008C41 RID: 35905
		// (get) Token: 0x0601B6B3 RID: 112307 RVA: 0x00964F71 File Offset: 0x00963171
		public static PCID Encryption_Duration
		{
			get
			{
				if (PCID._Encryption_Duration == null)
				{
					PCID._Encryption_Duration = new PCID(1028634284U);
				}
				return PCID._Encryption_Duration;
			}
		}

		// Token: 0x17008C42 RID: 35906
		// (get) Token: 0x0601B6B4 RID: 112308 RVA: 0x00964F8E File Offset: 0x0096318E
		public static PCID Decryption_Count
		{
			get
			{
				if (PCID._Decryption_Count == null)
				{
					PCID._Decryption_Count = new PCID(1736818161U);
				}
				return PCID._Decryption_Count;
			}
		}

		// Token: 0x17008C43 RID: 35907
		// (get) Token: 0x0601B6B5 RID: 112309 RVA: 0x00964FAB File Offset: 0x009631AB
		public static PCID Decryption_Duration
		{
			get
			{
				if (PCID._Decryption_Duration == null)
				{
					PCID._Decryption_Duration = new PCID(273104411U);
				}
				return PCID._Decryption_Duration;
			}
		}

		// Token: 0x17008C44 RID: 35908
		// (get) Token: 0x0601B6B6 RID: 112310 RVA: 0x00964FC8 File Offset: 0x009631C8
		public static PCID GetTemplateList_Online_Count
		{
			get
			{
				if (PCID._GetTemplateList_Online_Count == null)
				{
					PCID._GetTemplateList_Online_Count = new PCID(323970008U);
				}
				return PCID._GetTemplateList_Online_Count;
			}
		}

		// Token: 0x17008C45 RID: 35909
		// (get) Token: 0x0601B6B7 RID: 112311 RVA: 0x00964FE5 File Offset: 0x009631E5
		public static PCID GetTemplateList_Online_Duration
		{
			get
			{
				if (PCID._GetTemplateList_Online_Duration == null)
				{
					PCID._GetTemplateList_Online_Duration = new PCID(1806489516U);
				}
				return PCID._GetTemplateList_Online_Duration;
			}
		}

		// Token: 0x17008C46 RID: 35910
		// (get) Token: 0x0601B6B8 RID: 112312 RVA: 0x00965002 File Offset: 0x00963202
		public static PCID ConnectionsCurrent
		{
			get
			{
				if (PCID._ConnectionsCurrent == null)
				{
					PCID._ConnectionsCurrent = new PCID(173640338U);
				}
				return PCID._ConnectionsCurrent;
			}
		}

		// Token: 0x17008C47 RID: 35911
		// (get) Token: 0x0601B6B9 RID: 112313 RVA: 0x0096501F File Offset: 0x0096321F
		public static PCID ConnectionsReusedPerSec
		{
			get
			{
				if (PCID._ConnectionsReusedPerSec == null)
				{
					PCID._ConnectionsReusedPerSec = new PCID(415175538U);
				}
				return PCID._ConnectionsReusedPerSec;
			}
		}

		// Token: 0x17008C48 RID: 35912
		// (get) Token: 0x0601B6BA RID: 112314 RVA: 0x0096503C File Offset: 0x0096323C
		public static PCID RoutedRequestsPerSec
		{
			get
			{
				if (PCID._RoutedRequestsPerSec == null)
				{
					PCID._RoutedRequestsPerSec = new PCID(365774070U);
				}
				return PCID._RoutedRequestsPerSec;
			}
		}

		// Token: 0x17008C49 RID: 35913
		// (get) Token: 0x0601B6BB RID: 112315 RVA: 0x00965059 File Offset: 0x00963259
		public static PCID ThrottledRequestsPerSec
		{
			get
			{
				if (PCID._ThrottledRequestsPerSec == null)
				{
					PCID._ThrottledRequestsPerSec = new PCID(953215148U);
				}
				return PCID._ThrottledRequestsPerSec;
			}
		}

		// Token: 0x17008C4A RID: 35914
		// (get) Token: 0x0601B6BC RID: 112316 RVA: 0x00965076 File Offset: 0x00963276
		public static PCID FailedRequestsPerSec
		{
			get
			{
				if (PCID._FailedRequestsPerSec == null)
				{
					PCID._FailedRequestsPerSec = new PCID(1221237780U);
				}
				return PCID._FailedRequestsPerSec;
			}
		}

		// Token: 0x17008C4B RID: 35915
		// (get) Token: 0x0601B6BD RID: 112317 RVA: 0x00965093 File Offset: 0x00963293
		public static PCID AverageProcessingTime
		{
			get
			{
				if (PCID._AverageProcessingTime == null)
				{
					PCID._AverageProcessingTime = new PCID(402863692U);
				}
				return PCID._AverageProcessingTime;
			}
		}

		// Token: 0x17008C4C RID: 35916
		// (get) Token: 0x0601B6BE RID: 112318 RVA: 0x009650B0 File Offset: 0x009632B0
		public static PCID LastPingLatency
		{
			get
			{
				if (PCID._LastPingLatency == null)
				{
					PCID._LastPingLatency = new PCID(881667162U);
				}
				return PCID._LastPingLatency;
			}
		}

		// Token: 0x17008C4D RID: 35917
		// (get) Token: 0x0601B6BF RID: 112319 RVA: 0x009650CD File Offset: 0x009632CD
		public static PCID ConnectionEndpointsCurrent
		{
			get
			{
				if (PCID._ConnectionEndpointsCurrent == null)
				{
					PCID._ConnectionEndpointsCurrent = new PCID(970054750U);
				}
				return PCID._ConnectionEndpointsCurrent;
			}
		}

		// Token: 0x17008C4E RID: 35918
		// (get) Token: 0x0601B6C0 RID: 112320 RVA: 0x009650EA File Offset: 0x009632EA
		public static PCID RoutedRequestsCurrent
		{
			get
			{
				if (PCID._RoutedRequestsCurrent == null)
				{
					PCID._RoutedRequestsCurrent = new PCID(2136010590U);
				}
				return PCID._RoutedRequestsCurrent;
			}
		}

		// Token: 0x17008C4F RID: 35919
		// (get) Token: 0x0601B6C1 RID: 112321 RVA: 0x00965107 File Offset: 0x00963307
		public static PCID SPListItemUpdateStart
		{
			get
			{
				if (PCID._SPListItemUpdateStart == null)
				{
					PCID._SPListItemUpdateStart = new PCID(1981727861U);
				}
				return PCID._SPListItemUpdateStart;
			}
		}

		// Token: 0x17008C50 RID: 35920
		// (get) Token: 0x0601B6C2 RID: 112322 RVA: 0x00965124 File Offset: 0x00963324
		public static PCID SPListItemUpdateSuccess
		{
			get
			{
				if (PCID._SPListItemUpdateSuccess == null)
				{
					PCID._SPListItemUpdateSuccess = new PCID(1624853071U);
				}
				return PCID._SPListItemUpdateSuccess;
			}
		}

		// Token: 0x17008C51 RID: 35921
		// (get) Token: 0x0601B6C3 RID: 112323 RVA: 0x00965141 File Offset: 0x00963341
		public static PCID SPListUpdateStart
		{
			get
			{
				if (PCID._SPListUpdateStart == null)
				{
					PCID._SPListUpdateStart = new PCID(1919894578U);
				}
				return PCID._SPListUpdateStart;
			}
		}

		// Token: 0x17008C52 RID: 35922
		// (get) Token: 0x0601B6C4 RID: 112324 RVA: 0x0096515E File Offset: 0x0096335E
		public static PCID SPListUpdateSuccess
		{
			get
			{
				if (PCID._SPListUpdateSuccess == null)
				{
					PCID._SPListUpdateSuccess = new PCID(520471125U);
				}
				return PCID._SPListUpdateSuccess;
			}
		}

		// Token: 0x17008C53 RID: 35923
		// (get) Token: 0x0601B6C5 RID: 112325 RVA: 0x0096517B File Offset: 0x0096337B
		public static PCID SingleFileUploadStart
		{
			get
			{
				if (PCID._SingleFileUploadStart == null)
				{
					PCID._SingleFileUploadStart = new PCID(1956132960U);
				}
				return PCID._SingleFileUploadStart;
			}
		}

		// Token: 0x17008C54 RID: 35924
		// (get) Token: 0x0601B6C6 RID: 112326 RVA: 0x00965198 File Offset: 0x00963398
		public static PCID SingleFileUploadSuccess
		{
			get
			{
				if (PCID._SingleFileUploadSuccess == null)
				{
					PCID._SingleFileUploadSuccess = new PCID(1664270291U);
				}
				return PCID._SingleFileUploadSuccess;
			}
		}

		// Token: 0x17008C55 RID: 35925
		// (get) Token: 0x0601B6C7 RID: 112327 RVA: 0x009651B5 File Offset: 0x009633B5
		public static PCID MultipleFileUploadStart
		{
			get
			{
				if (PCID._MultipleFileUploadStart == null)
				{
					PCID._MultipleFileUploadStart = new PCID(1738829531U);
				}
				return PCID._MultipleFileUploadStart;
			}
		}

		// Token: 0x17008C56 RID: 35926
		// (get) Token: 0x0601B6C8 RID: 112328 RVA: 0x009651D2 File Offset: 0x009633D2
		public static PCID MultipleFileUploadSuccess
		{
			get
			{
				if (PCID._MultipleFileUploadSuccess == null)
				{
					PCID._MultipleFileUploadSuccess = new PCID(897754631U);
				}
				return PCID._MultipleFileUploadSuccess;
			}
		}

		// Token: 0x17008C57 RID: 35927
		// (get) Token: 0x0601B6C9 RID: 112329 RVA: 0x009651EF File Offset: 0x009633EF
		public static PCID SPAppsIMFileUploadStart
		{
			get
			{
				if (PCID._SPAppsIMFileUploadStart == null)
				{
					PCID._SPAppsIMFileUploadStart = new PCID(1675032441U);
				}
				return PCID._SPAppsIMFileUploadStart;
			}
		}

		// Token: 0x17008C58 RID: 35928
		// (get) Token: 0x0601B6CA RID: 112330 RVA: 0x0096520C File Offset: 0x0096340C
		public static PCID SPAppsIMFileUploadSuccess
		{
			get
			{
				if (PCID._SPAppsIMFileUploadSuccess == null)
				{
					PCID._SPAppsIMFileUploadSuccess = new PCID(1404645356U);
				}
				return PCID._SPAppsIMFileUploadSuccess;
			}
		}

		// Token: 0x17008C59 RID: 35929
		// (get) Token: 0x0601B6CB RID: 112331 RVA: 0x00965229 File Offset: 0x00963429
		public static PCID PutBlobsFail
		{
			get
			{
				if (PCID._PutBlobsFail == null)
				{
					PCID._PutBlobsFail = new PCID(1593763220U);
				}
				return PCID._PutBlobsFail;
			}
		}

		// Token: 0x17008C5A RID: 35930
		// (get) Token: 0x0601B6CC RID: 112332 RVA: 0x00965246 File Offset: 0x00963446
		public static PCID PutBlobsSuccess
		{
			get
			{
				if (PCID._PutBlobsSuccess == null)
				{
					PCID._PutBlobsSuccess = new PCID(1983175540U);
				}
				return PCID._PutBlobsSuccess;
			}
		}

		// Token: 0x17008C5B RID: 35931
		// (get) Token: 0x0601B6CD RID: 112333 RVA: 0x00965263 File Offset: 0x00963463
		public static PCID SPAppTaskUsercodeSolutionDeploymentSuccesses
		{
			get
			{
				if (PCID._SPAppTaskUsercodeSolutionDeploymentSuccesses == null)
				{
					PCID._SPAppTaskUsercodeSolutionDeploymentSuccesses = new PCID(2145187343U);
				}
				return PCID._SPAppTaskUsercodeSolutionDeploymentSuccesses;
			}
		}

		// Token: 0x17008C5C RID: 35932
		// (get) Token: 0x0601B6CE RID: 112334 RVA: 0x00965280 File Offset: 0x00963480
		public static PCID SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses
		{
			get
			{
				if (PCID._SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses == null)
				{
					PCID._SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses = new PCID(1026244682U);
				}
				return PCID._SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses;
			}
		}

		// Token: 0x17008C5D RID: 35933
		// (get) Token: 0x0601B6CF RID: 112335 RVA: 0x0096529D File Offset: 0x0096349D
		public static PCID SPAppTaskUsercodeSolutionDeploymentFailures
		{
			get
			{
				if (PCID._SPAppTaskUsercodeSolutionDeploymentFailures == null)
				{
					PCID._SPAppTaskUsercodeSolutionDeploymentFailures = new PCID(814880241U);
				}
				return PCID._SPAppTaskUsercodeSolutionDeploymentFailures;
			}
		}

		// Token: 0x17008C5E RID: 35934
		// (get) Token: 0x0601B6D0 RID: 112336 RVA: 0x009652BA File Offset: 0x009634BA
		public static PCID SPAppTaskUsercodeSolutionDeploymentRollbackFailures
		{
			get
			{
				if (PCID._SPAppTaskUsercodeSolutionDeploymentRollbackFailures == null)
				{
					PCID._SPAppTaskUsercodeSolutionDeploymentRollbackFailures = new PCID(1982799350U);
				}
				return PCID._SPAppTaskUsercodeSolutionDeploymentRollbackFailures;
			}
		}

		// Token: 0x17008C5F RID: 35935
		// (get) Token: 0x0601B6D1 RID: 112337 RVA: 0x009652D7 File Offset: 0x009634D7
		public static PCID SPAppTaskRemoteWebSiteDeploymentSuccesses
		{
			get
			{
				if (PCID._SPAppTaskRemoteWebSiteDeploymentSuccesses == null)
				{
					PCID._SPAppTaskRemoteWebSiteDeploymentSuccesses = new PCID(1616216007U);
				}
				return PCID._SPAppTaskRemoteWebSiteDeploymentSuccesses;
			}
		}

		// Token: 0x17008C60 RID: 35936
		// (get) Token: 0x0601B6D2 RID: 112338 RVA: 0x009652F4 File Offset: 0x009634F4
		public static PCID SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses
		{
			get
			{
				if (PCID._SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses == null)
				{
					PCID._SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses = new PCID(36189304U);
				}
				return PCID._SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses;
			}
		}

		// Token: 0x17008C61 RID: 35937
		// (get) Token: 0x0601B6D3 RID: 112339 RVA: 0x00965311 File Offset: 0x00963511
		public static PCID SPAppTaskRemoteWebSiteDeploymentFailures
		{
			get
			{
				if (PCID._SPAppTaskRemoteWebSiteDeploymentFailures == null)
				{
					PCID._SPAppTaskRemoteWebSiteDeploymentFailures = new PCID(393372661U);
				}
				return PCID._SPAppTaskRemoteWebSiteDeploymentFailures;
			}
		}

		// Token: 0x17008C62 RID: 35938
		// (get) Token: 0x0601B6D4 RID: 112340 RVA: 0x0096532E File Offset: 0x0096352E
		public static PCID SPAppTaskRemoteWebSiteDeploymentRollbackFailures
		{
			get
			{
				if (PCID._SPAppTaskRemoteWebSiteDeploymentRollbackFailures == null)
				{
					PCID._SPAppTaskRemoteWebSiteDeploymentRollbackFailures = new PCID(737141053U);
				}
				return PCID._SPAppTaskRemoteWebSiteDeploymentRollbackFailures;
			}
		}

		// Token: 0x17008C63 RID: 35939
		// (get) Token: 0x0601B6D5 RID: 112341 RVA: 0x0096534B File Offset: 0x0096354B
		public static PCID SPAppTaskDatabaseDeploymentSuccesses
		{
			get
			{
				if (PCID._SPAppTaskDatabaseDeploymentSuccesses == null)
				{
					PCID._SPAppTaskDatabaseDeploymentSuccesses = new PCID(1424520496U);
				}
				return PCID._SPAppTaskDatabaseDeploymentSuccesses;
			}
		}

		// Token: 0x17008C64 RID: 35940
		// (get) Token: 0x0601B6D6 RID: 112342 RVA: 0x00965368 File Offset: 0x00963568
		public static PCID SPAppTaskDatabaseDeploymentRollbackSuccesses
		{
			get
			{
				if (PCID._SPAppTaskDatabaseDeploymentRollbackSuccesses == null)
				{
					PCID._SPAppTaskDatabaseDeploymentRollbackSuccesses = new PCID(912649292U);
				}
				return PCID._SPAppTaskDatabaseDeploymentRollbackSuccesses;
			}
		}

		// Token: 0x17008C65 RID: 35941
		// (get) Token: 0x0601B6D7 RID: 112343 RVA: 0x00965385 File Offset: 0x00963585
		public static PCID SPAppTaskDatabaseDeploymentFailures
		{
			get
			{
				if (PCID._SPAppTaskDatabaseDeploymentFailures == null)
				{
					PCID._SPAppTaskDatabaseDeploymentFailures = new PCID(1136206151U);
				}
				return PCID._SPAppTaskDatabaseDeploymentFailures;
			}
		}

		// Token: 0x17008C66 RID: 35942
		// (get) Token: 0x0601B6D8 RID: 112344 RVA: 0x009653A2 File Offset: 0x009635A2
		public static PCID SPAppTaskDatabaseDeploymentRollbackFailures
		{
			get
			{
				if (PCID._SPAppTaskDatabaseDeploymentRollbackFailures == null)
				{
					PCID._SPAppTaskDatabaseDeploymentRollbackFailures = new PCID(1344557904U);
				}
				return PCID._SPAppTaskDatabaseDeploymentRollbackFailures;
			}
		}

		// Token: 0x17008C67 RID: 35943
		// (get) Token: 0x0601B6D9 RID: 112345 RVA: 0x009653BF File Offset: 0x009635BF
		public static PCID WOPIFrameLoadStart
		{
			get
			{
				if (PCID._WOPIFrameLoadStart == null)
				{
					PCID._WOPIFrameLoadStart = new PCID(435690473U);
				}
				return PCID._WOPIFrameLoadStart;
			}
		}

		// Token: 0x17008C68 RID: 35944
		// (get) Token: 0x0601B6DA RID: 112346 RVA: 0x009653DC File Offset: 0x009635DC
		public static PCID WOPIFrameLoadSuccess
		{
			get
			{
				if (PCID._WOPIFrameLoadSuccess == null)
				{
					PCID._WOPIFrameLoadSuccess = new PCID(1088828778U);
				}
				return PCID._WOPIFrameLoadSuccess;
			}
		}

		// Token: 0x17008C69 RID: 35945
		// (get) Token: 0x0601B6DB RID: 112347 RVA: 0x009653F9 File Offset: 0x009635F9
		public static PCID WOPIFrame2LoadStart
		{
			get
			{
				if (PCID._WOPIFrame2LoadStart == null)
				{
					PCID._WOPIFrame2LoadStart = new PCID(1275409339U);
				}
				return PCID._WOPIFrame2LoadStart;
			}
		}

		// Token: 0x17008C6A RID: 35946
		// (get) Token: 0x0601B6DC RID: 112348 RVA: 0x00965416 File Offset: 0x00963616
		public static PCID WOPIFrame2LoadSuccess
		{
			get
			{
				if (PCID._WOPIFrame2LoadSuccess == null)
				{
					PCID._WOPIFrame2LoadSuccess = new PCID(1754755667U);
				}
				return PCID._WOPIFrame2LoadSuccess;
			}
		}

		// Token: 0x17008C6B RID: 35947
		// (get) Token: 0x0601B6DD RID: 112349 RVA: 0x00965433 File Offset: 0x00963633
		public static PCID SendEmailStart
		{
			get
			{
				if (PCID._SendEmailStart == null)
				{
					PCID._SendEmailStart = new PCID(1979663279U);
				}
				return PCID._SendEmailStart;
			}
		}

		// Token: 0x17008C6C RID: 35948
		// (get) Token: 0x0601B6DE RID: 112350 RVA: 0x00965450 File Offset: 0x00963650
		public static PCID SendEmailSuccess
		{
			get
			{
				if (PCID._SendEmailSuccess == null)
				{
					PCID._SendEmailSuccess = new PCID(419245502U);
				}
				return PCID._SendEmailSuccess;
			}
		}

		// Token: 0x17008C6D RID: 35949
		// (get) Token: 0x0601B6DF RID: 112351 RVA: 0x0096546D File Offset: 0x0096366D
		public static PCID CobaltInvalidSerialization
		{
			get
			{
				if (PCID._CobaltInvalidSerialization == null)
				{
					PCID._CobaltInvalidSerialization = new PCID(1677358897U);
				}
				return PCID._CobaltInvalidSerialization;
			}
		}

		// Token: 0x17008C6E RID: 35950
		// (get) Token: 0x0601B6E0 RID: 112352 RVA: 0x0096548A File Offset: 0x0096368A
		public static PCID CobaltStoreCorrupt
		{
			get
			{
				if (PCID._CobaltStoreCorrupt == null)
				{
					PCID._CobaltStoreCorrupt = new PCID(36631375U);
				}
				return PCID._CobaltStoreCorrupt;
			}
		}

		// Token: 0x17008C6F RID: 35951
		// (get) Token: 0x0601B6E1 RID: 112353 RVA: 0x009654A7 File Offset: 0x009636A7
		public static PCID CobaltRequestsFailuresTotal
		{
			get
			{
				if (PCID._CobaltRequestsFailuresTotal == null)
				{
					PCID._CobaltRequestsFailuresTotal = new PCID(1385003814U);
				}
				return PCID._CobaltRequestsFailuresTotal;
			}
		}

		// Token: 0x17008C70 RID: 35952
		// (get) Token: 0x0601B6E2 RID: 112354 RVA: 0x009654C4 File Offset: 0x009636C4
		public static PCID CobaltRequestsSuccessesTotal
		{
			get
			{
				if (PCID._CobaltRequestsSuccessesTotal == null)
				{
					PCID._CobaltRequestsSuccessesTotal = new PCID(1755263797U);
				}
				return PCID._CobaltRequestsSuccessesTotal;
			}
		}

		// Token: 0x17008C71 RID: 35953
		// (get) Token: 0x0601B6E3 RID: 112355 RVA: 0x009654E1 File Offset: 0x009636E1
		public static PCID GetBlobsByIdFail
		{
			get
			{
				if (PCID._GetBlobsByIdFail == null)
				{
					PCID._GetBlobsByIdFail = new PCID(472134845U);
				}
				return PCID._GetBlobsByIdFail;
			}
		}

		// Token: 0x17008C72 RID: 35954
		// (get) Token: 0x0601B6E4 RID: 112356 RVA: 0x009654FE File Offset: 0x009636FE
		public static PCID GetBlobsByIdSuccess
		{
			get
			{
				if (PCID._GetBlobsByIdSuccess == null)
				{
					PCID._GetBlobsByIdSuccess = new PCID(287818994U);
				}
				return PCID._GetBlobsByIdSuccess;
			}
		}

		// Token: 0x17008C73 RID: 35955
		// (get) Token: 0x0601B6E5 RID: 112357 RVA: 0x0096551B File Offset: 0x0096371B
		public static PCID GetBlobsAfterBSNFail
		{
			get
			{
				if (PCID._GetBlobsAfterBSNFail == null)
				{
					PCID._GetBlobsAfterBSNFail = new PCID(1639394160U);
				}
				return PCID._GetBlobsAfterBSNFail;
			}
		}

		// Token: 0x17008C74 RID: 35956
		// (get) Token: 0x0601B6E6 RID: 112358 RVA: 0x00965538 File Offset: 0x00963738
		public static PCID GetBlobsAfterBSNSuccess
		{
			get
			{
				if (PCID._GetBlobsAfterBSNSuccess == null)
				{
					PCID._GetBlobsAfterBSNSuccess = new PCID(1958758738U);
				}
				return PCID._GetBlobsAfterBSNSuccess;
			}
		}

		// Token: 0x17008C75 RID: 35957
		// (get) Token: 0x0601B6E7 RID: 112359 RVA: 0x00965555 File Offset: 0x00963755
		public static PCID ResourceQuotaCheckFailures
		{
			get
			{
				if (PCID._ResourceQuotaCheckFailures == null)
				{
					PCID._ResourceQuotaCheckFailures = new PCID(913569508U);
				}
				return PCID._ResourceQuotaCheckFailures;
			}
		}

		// Token: 0x17008C76 RID: 35958
		// (get) Token: 0x0601B6E8 RID: 112360 RVA: 0x00965572 File Offset: 0x00963772
		public static PCID ResourceQuotaCheckWarnings
		{
			get
			{
				if (PCID._ResourceQuotaCheckWarnings == null)
				{
					PCID._ResourceQuotaCheckWarnings = new PCID(1414179503U);
				}
				return PCID._ResourceQuotaCheckWarnings;
			}
		}

		// Token: 0x17008C77 RID: 35959
		// (get) Token: 0x0601B6E9 RID: 112361 RVA: 0x0096558F File Offset: 0x0096378F
		public static PCID CobaltStorageFailure
		{
			get
			{
				if (PCID._CobaltStorageFailure == null)
				{
					PCID._CobaltStorageFailure = new PCID(862238442U);
				}
				return PCID._CobaltStorageFailure;
			}
		}

		// Token: 0x17008C78 RID: 35960
		// (get) Token: 0x0601B6EA RID: 112362 RVA: 0x009655AC File Offset: 0x009637AC
		public static PCID CobaltInvalidImplementation
		{
			get
			{
				if (PCID._CobaltInvalidImplementation == null)
				{
					PCID._CobaltInvalidImplementation = new PCID(857156681U);
				}
				return PCID._CobaltInvalidImplementation;
			}
		}

		// Token: 0x17008C79 RID: 35961
		// (get) Token: 0x0601B6EB RID: 112363 RVA: 0x009655C9 File Offset: 0x009637C9
		public static PCID CobaltInvalidDataElementTopology
		{
			get
			{
				if (PCID._CobaltInvalidDataElementTopology == null)
				{
					PCID._CobaltInvalidDataElementTopology = new PCID(1261634872U);
				}
				return PCID._CobaltInvalidDataElementTopology;
			}
		}

		// Token: 0x17008C7A RID: 35962
		// (get) Token: 0x0601B6EC RID: 112364 RVA: 0x009655E6 File Offset: 0x009637E6
		public static PCID CobaltDataElementImmutabilityViolation
		{
			get
			{
				if (PCID._CobaltDataElementImmutabilityViolation == null)
				{
					PCID._CobaltDataElementImmutabilityViolation = new PCID(1204999134U);
				}
				return PCID._CobaltDataElementImmutabilityViolation;
			}
		}

		// Token: 0x17008C7B RID: 35963
		// (get) Token: 0x0601B6ED RID: 112365 RVA: 0x00965603 File Offset: 0x00963803
		public static PCID CobaltInternalImplementationFailure
		{
			get
			{
				if (PCID._CobaltInternalImplementationFailure == null)
				{
					PCID._CobaltInternalImplementationFailure = new PCID(1677867137U);
				}
				return PCID._CobaltInternalImplementationFailure;
			}
		}

		// Token: 0x17008C7C RID: 35964
		// (get) Token: 0x0601B6EE RID: 112366 RVA: 0x00965620 File Offset: 0x00963820
		public static PCID CobaltInconsistentDataElementHash
		{
			get
			{
				if (PCID._CobaltInconsistentDataElementHash == null)
				{
					PCID._CobaltInconsistentDataElementHash = new PCID(1793130770U);
				}
				return PCID._CobaltInconsistentDataElementHash;
			}
		}

		// Token: 0x17008C7D RID: 35965
		// (get) Token: 0x0601B6EF RID: 112367 RVA: 0x0096563D File Offset: 0x0096383D
		public static PCID SPFileSync_RootFolder_RootFolderInfo_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_RootFolderInfo_Success == null)
				{
					PCID._SPFileSync_RootFolder_RootFolderInfo_Success = new PCID(1670293979U);
				}
				return PCID._SPFileSync_RootFolder_RootFolderInfo_Success;
			}
		}

		// Token: 0x17008C7E RID: 35966
		// (get) Token: 0x0601B6F0 RID: 112368 RVA: 0x0096565A File Offset: 0x0096385A
		public static PCID SPFileSync_RootFolder_RootFolderInfo_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_RootFolderInfo_Fail == null)
				{
					PCID._SPFileSync_RootFolder_RootFolderInfo_Fail = new PCID(1565058176U);
				}
				return PCID._SPFileSync_RootFolder_RootFolderInfo_Fail;
			}
		}

		// Token: 0x17008C7F RID: 35967
		// (get) Token: 0x0601B6F1 RID: 112369 RVA: 0x00965677 File Offset: 0x00963877
		public static PCID SPFileSync_RootFolder_FullSync_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_FullSync_Success == null)
				{
					PCID._SPFileSync_RootFolder_FullSync_Success = new PCID(1551747436U);
				}
				return PCID._SPFileSync_RootFolder_FullSync_Success;
			}
		}

		// Token: 0x17008C80 RID: 35968
		// (get) Token: 0x0601B6F2 RID: 112370 RVA: 0x00965694 File Offset: 0x00963894
		public static PCID SPFileSync_RootFolder_FullSync_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_FullSync_Fail == null)
				{
					PCID._SPFileSync_RootFolder_FullSync_Fail = new PCID(846644600U);
				}
				return PCID._SPFileSync_RootFolder_FullSync_Fail;
			}
		}

		// Token: 0x17008C81 RID: 35969
		// (get) Token: 0x0601B6F3 RID: 112371 RVA: 0x009656B1 File Offset: 0x009638B1
		public static PCID SPFileSync_RootFolder_IncSync_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_IncSync_Success == null)
				{
					PCID._SPFileSync_RootFolder_IncSync_Success = new PCID(1062037513U);
				}
				return PCID._SPFileSync_RootFolder_IncSync_Success;
			}
		}

		// Token: 0x17008C82 RID: 35970
		// (get) Token: 0x0601B6F4 RID: 112372 RVA: 0x009656CE File Offset: 0x009638CE
		public static PCID SPFileSync_RootFolder_IncSync_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_IncSync_Fail == null)
				{
					PCID._SPFileSync_RootFolder_IncSync_Fail = new PCID(1336036686U);
				}
				return PCID._SPFileSync_RootFolder_IncSync_Fail;
			}
		}

		// Token: 0x17008C83 RID: 35971
		// (get) Token: 0x0601B6F5 RID: 112373 RVA: 0x009656EB File Offset: 0x009638EB
		public static PCID SPFileSync_RootFolder_ChangeBatch_Create_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Create_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Create_Success = new PCID(1495928761U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Create_Success;
			}
		}

		// Token: 0x17008C84 RID: 35972
		// (get) Token: 0x0601B6F6 RID: 112374 RVA: 0x00965708 File Offset: 0x00963908
		public static PCID SPFileSync_RootFolder_ChangeBatch_Create_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Create_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Create_Fail = new PCID(4751354U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Create_Fail;
			}
		}

		// Token: 0x17008C85 RID: 35973
		// (get) Token: 0x0601B6F7 RID: 112375 RVA: 0x00965725 File Offset: 0x00963925
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success = new PCID(1215713194U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success;
			}
		}

		// Token: 0x17008C86 RID: 35974
		// (get) Token: 0x0601B6F8 RID: 112376 RVA: 0x00965742 File Offset: 0x00963942
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail = new PCID(798517150U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail;
			}
		}

		// Token: 0x17008C87 RID: 35975
		// (get) Token: 0x0601B6F9 RID: 112377 RVA: 0x0096575F File Offset: 0x0096395F
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success = new PCID(432574214U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success;
			}
		}

		// Token: 0x17008C88 RID: 35976
		// (get) Token: 0x0601B6FA RID: 112378 RVA: 0x0096577C File Offset: 0x0096397C
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail = new PCID(1613714402U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail;
			}
		}

		// Token: 0x17008C89 RID: 35977
		// (get) Token: 0x0601B6FB RID: 112379 RVA: 0x00965799 File Offset: 0x00963999
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success = new PCID(238017471U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success;
			}
		}

		// Token: 0x17008C8A RID: 35978
		// (get) Token: 0x0601B6FC RID: 112380 RVA: 0x009657B6 File Offset: 0x009639B6
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail = new PCID(1549006712U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail;
			}
		}

		// Token: 0x17008C8B RID: 35979
		// (get) Token: 0x0601B6FD RID: 112381 RVA: 0x009657D3 File Offset: 0x009639D3
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success = new PCID(700648722U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success;
			}
		}

		// Token: 0x17008C8C RID: 35980
		// (get) Token: 0x0601B6FE RID: 112382 RVA: 0x009657F0 File Offset: 0x009639F0
		public static PCID SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail = new PCID(1333783358U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail;
			}
		}

		// Token: 0x17008C8D RID: 35981
		// (get) Token: 0x0601B6FF RID: 112383 RVA: 0x0096580D File Offset: 0x00963A0D
		public static PCID SPFileSync_RootFolder_ChangeBatch_None_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_None_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_None_Success = new PCID(1845369785U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_None_Success;
			}
		}

		// Token: 0x17008C8E RID: 35982
		// (get) Token: 0x0601B700 RID: 112384 RVA: 0x0096582A File Offset: 0x00963A2A
		public static PCID SPFileSync_RootFolder_ChangeBatch_None_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_None_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_None_Fail = new PCID(1496612842U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_None_Fail;
			}
		}

		// Token: 0x17008C8F RID: 35983
		// (get) Token: 0x0601B701 RID: 112385 RVA: 0x00965847 File Offset: 0x00963A47
		public static PCID SPFileSync_RootFolder_ChangeBatch_Delete_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Delete_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Delete_Success = new PCID(466027863U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Delete_Success;
			}
		}

		// Token: 0x17008C90 RID: 35984
		// (get) Token: 0x0601B702 RID: 112386 RVA: 0x00965864 File Offset: 0x00963A64
		public static PCID SPFileSync_RootFolder_ChangeBatch_Delete_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Delete_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Delete_Fail = new PCID(1272336236U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Delete_Fail;
			}
		}

		// Token: 0x17008C91 RID: 35985
		// (get) Token: 0x0601B703 RID: 112387 RVA: 0x00965881 File Offset: 0x00963A81
		public static PCID SPFileSync_RootFolder_UnknownSync_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_UnknownSync_Success == null)
				{
					PCID._SPFileSync_RootFolder_UnknownSync_Success = new PCID(2045272595U);
				}
				return PCID._SPFileSync_RootFolder_UnknownSync_Success;
			}
		}

		// Token: 0x17008C92 RID: 35986
		// (get) Token: 0x0601B704 RID: 112388 RVA: 0x0096589E File Offset: 0x00963A9E
		public static PCID SPFileSync_RootFolder_UnknownSync_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_UnknownSync_Fail == null)
				{
					PCID._SPFileSync_RootFolder_UnknownSync_Fail = new PCID(271983060U);
				}
				return PCID._SPFileSync_RootFolder_UnknownSync_Fail;
			}
		}

		// Token: 0x17008C93 RID: 35987
		// (get) Token: 0x0601B705 RID: 112389 RVA: 0x009658BB File Offset: 0x00963ABB
		public static PCID SPFileSync_NotSupported_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_NotSupported_NotSupported_Success == null)
				{
					PCID._SPFileSync_NotSupported_NotSupported_Success = new PCID(1910393994U);
				}
				return PCID._SPFileSync_NotSupported_NotSupported_Success;
			}
		}

		// Token: 0x17008C94 RID: 35988
		// (get) Token: 0x0601B706 RID: 112390 RVA: 0x009658D8 File Offset: 0x00963AD8
		public static PCID SPFileSync_NotSupported_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_NotSupported_NotSupported_Fail == null)
				{
					PCID._SPFileSync_NotSupported_NotSupported_Fail = new PCID(2137210084U);
				}
				return PCID._SPFileSync_NotSupported_NotSupported_Fail;
			}
		}

		// Token: 0x17008C95 RID: 35989
		// (get) Token: 0x0601B707 RID: 112391 RVA: 0x009658F5 File Offset: 0x00963AF5
		public static PCID SPFileSync_SPFileSync_SPFileSync_Success
		{
			get
			{
				if (PCID._SPFileSync_SPFileSync_SPFileSync_Success == null)
				{
					PCID._SPFileSync_SPFileSync_SPFileSync_Success = new PCID(1978244147U);
				}
				return PCID._SPFileSync_SPFileSync_SPFileSync_Success;
			}
		}

		// Token: 0x17008C96 RID: 35990
		// (get) Token: 0x0601B708 RID: 112392 RVA: 0x00965912 File Offset: 0x00963B12
		public static PCID SPFileSync_SPFileSync_SPFileSync_Fail
		{
			get
			{
				if (PCID._SPFileSync_SPFileSync_SPFileSync_Fail == null)
				{
					PCID._SPFileSync_SPFileSync_SPFileSync_Fail = new PCID(616538942U);
				}
				return PCID._SPFileSync_SPFileSync_SPFileSync_Fail;
			}
		}

		// Token: 0x17008C97 RID: 35991
		// (get) Token: 0x0601B709 RID: 112393 RVA: 0x0096592F File Offset: 0x00963B2F
		public static PCID SPFileSync_SPFileSync_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_SPFileSync_NotSupported_Success == null)
				{
					PCID._SPFileSync_SPFileSync_NotSupported_Success = new PCID(45480033U);
				}
				return PCID._SPFileSync_SPFileSync_NotSupported_Success;
			}
		}

		// Token: 0x17008C98 RID: 35992
		// (get) Token: 0x0601B70A RID: 112394 RVA: 0x0096594C File Offset: 0x00963B4C
		public static PCID SPFileSync_SPFileSync_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_SPFileSync_NotSupported_Fail == null)
				{
					PCID._SPFileSync_SPFileSync_NotSupported_Fail = new PCID(2090628463U);
				}
				return PCID._SPFileSync_SPFileSync_NotSupported_Fail;
			}
		}

		// Token: 0x17008C99 RID: 35993
		// (get) Token: 0x0601B70B RID: 112395 RVA: 0x00965969 File Offset: 0x00963B69
		public static PCID SPFileSync_Sync_SyncScope_Success
		{
			get
			{
				if (PCID._SPFileSync_Sync_SyncScope_Success == null)
				{
					PCID._SPFileSync_Sync_SyncScope_Success = new PCID(995867409U);
				}
				return PCID._SPFileSync_Sync_SyncScope_Success;
			}
		}

		// Token: 0x17008C9A RID: 35994
		// (get) Token: 0x0601B70C RID: 112396 RVA: 0x00965986 File Offset: 0x00963B86
		public static PCID SPFileSync_Sync_SyncScope_Fail
		{
			get
			{
				if (PCID._SPFileSync_Sync_SyncScope_Fail == null)
				{
					PCID._SPFileSync_Sync_SyncScope_Fail = new PCID(328664977U);
				}
				return PCID._SPFileSync_Sync_SyncScope_Fail;
			}
		}

		// Token: 0x17008C9B RID: 35995
		// (get) Token: 0x0601B70D RID: 112397 RVA: 0x009659A3 File Offset: 0x00963BA3
		public static PCID SPFileSync_Sync_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_Sync_NotSupported_Success == null)
				{
					PCID._SPFileSync_Sync_NotSupported_Success = new PCID(376242725U);
				}
				return PCID._SPFileSync_Sync_NotSupported_Success;
			}
		}

		// Token: 0x17008C9C RID: 35996
		// (get) Token: 0x0601B70E RID: 112398 RVA: 0x009659C0 File Offset: 0x00963BC0
		public static PCID SPFileSync_Sync_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_Sync_NotSupported_Fail == null)
				{
					PCID._SPFileSync_Sync_NotSupported_Fail = new PCID(1728781196U);
				}
				return PCID._SPFileSync_Sync_NotSupported_Fail;
			}
		}

		// Token: 0x17008C9D RID: 35997
		// (get) Token: 0x0601B70F RID: 112399 RVA: 0x009659DD File Offset: 0x00963BDD
		public static PCID SPFileSync_Policy_Policy_Success
		{
			get
			{
				if (PCID._SPFileSync_Policy_Policy_Success == null)
				{
					PCID._SPFileSync_Policy_Policy_Success = new PCID(1580696805U);
				}
				return PCID._SPFileSync_Policy_Policy_Success;
			}
		}

		// Token: 0x17008C9E RID: 35998
		// (get) Token: 0x0601B710 RID: 112400 RVA: 0x009659FA File Offset: 0x00963BFA
		public static PCID SPFileSync_Policy_Policy_Fail
		{
			get
			{
				if (PCID._SPFileSync_Policy_Policy_Fail == null)
				{
					PCID._SPFileSync_Policy_Policy_Fail = new PCID(1932286924U);
				}
				return PCID._SPFileSync_Policy_Policy_Fail;
			}
		}

		// Token: 0x17008C9F RID: 35999
		// (get) Token: 0x0601B711 RID: 112401 RVA: 0x00965A17 File Offset: 0x00963C17
		public static PCID SPFileSync_Policy_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_Policy_NotSupported_Success == null)
				{
					PCID._SPFileSync_Policy_NotSupported_Success = new PCID(1501897334U);
				}
				return PCID._SPFileSync_Policy_NotSupported_Success;
			}
		}

		// Token: 0x17008CA0 RID: 36000
		// (get) Token: 0x0601B712 RID: 112402 RVA: 0x00965A34 File Offset: 0x00963C34
		public static PCID SPFileSync_Policy_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_Policy_NotSupported_Fail == null)
				{
					PCID._SPFileSync_Policy_NotSupported_Fail = new PCID(650132497U);
				}
				return PCID._SPFileSync_Policy_NotSupported_Fail;
			}
		}

		// Token: 0x17008CA1 RID: 36001
		// (get) Token: 0x0601B713 RID: 112403 RVA: 0x00965A51 File Offset: 0x00963C51
		public static PCID SPFileSync_Items_BitsUpload_Success
		{
			get
			{
				if (PCID._SPFileSync_Items_BitsUpload_Success == null)
				{
					PCID._SPFileSync_Items_BitsUpload_Success = new PCID(2054998826U);
				}
				return PCID._SPFileSync_Items_BitsUpload_Success;
			}
		}

		// Token: 0x17008CA2 RID: 36002
		// (get) Token: 0x0601B714 RID: 112404 RVA: 0x00965A6E File Offset: 0x00963C6E
		public static PCID SPFileSync_Items_BitsUpload_Fail
		{
			get
			{
				if (PCID._SPFileSync_Items_BitsUpload_Fail == null)
				{
					PCID._SPFileSync_Items_BitsUpload_Fail = new PCID(1353833724U);
				}
				return PCID._SPFileSync_Items_BitsUpload_Fail;
			}
		}

		// Token: 0x17008CA3 RID: 36003
		// (get) Token: 0x0601B715 RID: 112405 RVA: 0x00965A8B File Offset: 0x00963C8B
		public static PCID SPFileSync_Items_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_Items_NotSupported_Success == null)
				{
					PCID._SPFileSync_Items_NotSupported_Success = new PCID(1390525820U);
				}
				return PCID._SPFileSync_Items_NotSupported_Success;
			}
		}

		// Token: 0x17008CA4 RID: 36004
		// (get) Token: 0x0601B716 RID: 112406 RVA: 0x00965AA8 File Offset: 0x00963CA8
		public static PCID SPFileSync_Items_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_Items_NotSupported_Fail == null)
				{
					PCID._SPFileSync_Items_NotSupported_Fail = new PCID(796652923U);
				}
				return PCID._SPFileSync_Items_NotSupported_Fail;
			}
		}

		// Token: 0x17008CA5 RID: 36005
		// (get) Token: 0x0601B717 RID: 112407 RVA: 0x00965AC5 File Offset: 0x00963CC5
		public static PCID SPFileSync_ItemResource_BitsUpload_Success
		{
			get
			{
				if (PCID._SPFileSync_ItemResource_BitsUpload_Success == null)
				{
					PCID._SPFileSync_ItemResource_BitsUpload_Success = new PCID(119169522U);
				}
				return PCID._SPFileSync_ItemResource_BitsUpload_Success;
			}
		}

		// Token: 0x17008CA6 RID: 36006
		// (get) Token: 0x0601B718 RID: 112408 RVA: 0x00965AE2 File Offset: 0x00963CE2
		public static PCID SPFileSync_ItemResource_BitsUpload_Fail
		{
			get
			{
				if (PCID._SPFileSync_ItemResource_BitsUpload_Fail == null)
				{
					PCID._SPFileSync_ItemResource_BitsUpload_Fail = new PCID(1181010709U);
				}
				return PCID._SPFileSync_ItemResource_BitsUpload_Fail;
			}
		}

		// Token: 0x17008CA7 RID: 36007
		// (get) Token: 0x0601B719 RID: 112409 RVA: 0x00965AFF File Offset: 0x00963CFF
		public static PCID SPFileSync_ItemResource_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_ItemResource_NotSupported_Success == null)
				{
					PCID._SPFileSync_ItemResource_NotSupported_Success = new PCID(133547078U);
				}
				return PCID._SPFileSync_ItemResource_NotSupported_Success;
			}
		}

		// Token: 0x17008CA8 RID: 36008
		// (get) Token: 0x0601B71A RID: 112410 RVA: 0x00965B1C File Offset: 0x00963D1C
		public static PCID SPFileSync_ItemResource_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_ItemResource_NotSupported_Fail == null)
				{
					PCID._SPFileSync_ItemResource_NotSupported_Fail = new PCID(955870275U);
				}
				return PCID._SPFileSync_ItemResource_NotSupported_Fail;
			}
		}

		// Token: 0x17008CA9 RID: 36009
		// (get) Token: 0x0601B71B RID: 112411 RVA: 0x00965B39 File Offset: 0x00963D39
		public static PCID SPFileSync_Subscription_None_Success
		{
			get
			{
				if (PCID._SPFileSync_Subscription_None_Success == null)
				{
					PCID._SPFileSync_Subscription_None_Success = new PCID(1658619605U);
				}
				return PCID._SPFileSync_Subscription_None_Success;
			}
		}

		// Token: 0x17008CAA RID: 36010
		// (get) Token: 0x0601B71C RID: 112412 RVA: 0x00965B56 File Offset: 0x00963D56
		public static PCID SPFileSync_Subscription_None_Fail
		{
			get
			{
				if (PCID._SPFileSync_Subscription_None_Fail == null)
				{
					PCID._SPFileSync_Subscription_None_Fail = new PCID(1102113047U);
				}
				return PCID._SPFileSync_Subscription_None_Fail;
			}
		}

		// Token: 0x17008CAB RID: 36011
		// (get) Token: 0x0601B71D RID: 112413 RVA: 0x00965B73 File Offset: 0x00963D73
		public static PCID SPFileSync_Subscription_SubscriptionPost_Success
		{
			get
			{
				if (PCID._SPFileSync_Subscription_SubscriptionPost_Success == null)
				{
					PCID._SPFileSync_Subscription_SubscriptionPost_Success = new PCID(659959852U);
				}
				return PCID._SPFileSync_Subscription_SubscriptionPost_Success;
			}
		}

		// Token: 0x17008CAC RID: 36012
		// (get) Token: 0x0601B71E RID: 112414 RVA: 0x00965B90 File Offset: 0x00963D90
		public static PCID SPFileSync_Subscription_SubscriptionPost_Fail
		{
			get
			{
				if (PCID._SPFileSync_Subscription_SubscriptionPost_Fail == null)
				{
					PCID._SPFileSync_Subscription_SubscriptionPost_Fail = new PCID(1873347877U);
				}
				return PCID._SPFileSync_Subscription_SubscriptionPost_Fail;
			}
		}

		// Token: 0x17008CAD RID: 36013
		// (get) Token: 0x0601B71F RID: 112415 RVA: 0x00965BAD File Offset: 0x00963DAD
		public static PCID SPFileSync_SubscriptionId_SubscriptionDelete_Success
		{
			get
			{
				if (PCID._SPFileSync_SubscriptionId_SubscriptionDelete_Success == null)
				{
					PCID._SPFileSync_SubscriptionId_SubscriptionDelete_Success = new PCID(372088115U);
				}
				return PCID._SPFileSync_SubscriptionId_SubscriptionDelete_Success;
			}
		}

		// Token: 0x17008CAE RID: 36014
		// (get) Token: 0x0601B720 RID: 112416 RVA: 0x00965BCA File Offset: 0x00963DCA
		public static PCID SPFileSync_SubscriptionId_SubscriptionDelete_Fail
		{
			get
			{
				if (PCID._SPFileSync_SubscriptionId_SubscriptionDelete_Fail == null)
				{
					PCID._SPFileSync_SubscriptionId_SubscriptionDelete_Fail = new PCID(1868906895U);
				}
				return PCID._SPFileSync_SubscriptionId_SubscriptionDelete_Fail;
			}
		}

		// Token: 0x17008CAF RID: 36015
		// (get) Token: 0x0601B721 RID: 112417 RVA: 0x00965BE7 File Offset: 0x00963DE7
		public static PCID SPFileSync_Subscription_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_Subscription_NotSupported_Success == null)
				{
					PCID._SPFileSync_Subscription_NotSupported_Success = new PCID(268556109U);
				}
				return PCID._SPFileSync_Subscription_NotSupported_Success;
			}
		}

		// Token: 0x17008CB0 RID: 36016
		// (get) Token: 0x0601B722 RID: 112418 RVA: 0x00965C04 File Offset: 0x00963E04
		public static PCID SPFileSync_Subscription_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_Subscription_NotSupported_Fail == null)
				{
					PCID._SPFileSync_Subscription_NotSupported_Fail = new PCID(173399086U);
				}
				return PCID._SPFileSync_Subscription_NotSupported_Fail;
			}
		}

		// Token: 0x17008CB1 RID: 36017
		// (get) Token: 0x0601B723 RID: 112419 RVA: 0x00965C21 File Offset: 0x00963E21
		public static PCID SPFileSync_SubscriptionId_SubscriptionGet_Success
		{
			get
			{
				if (PCID._SPFileSync_SubscriptionId_SubscriptionGet_Success == null)
				{
					PCID._SPFileSync_SubscriptionId_SubscriptionGet_Success = new PCID(1397542823U);
				}
				return PCID._SPFileSync_SubscriptionId_SubscriptionGet_Success;
			}
		}

		// Token: 0x17008CB2 RID: 36018
		// (get) Token: 0x0601B724 RID: 112420 RVA: 0x00965C3E File Offset: 0x00963E3E
		public static PCID SPFileSync_SubscriptionId_SubscriptionGet_Fail
		{
			get
			{
				if (PCID._SPFileSync_SubscriptionId_SubscriptionGet_Fail == null)
				{
					PCID._SPFileSync_SubscriptionId_SubscriptionGet_Fail = new PCID(1416208565U);
				}
				return PCID._SPFileSync_SubscriptionId_SubscriptionGet_Fail;
			}
		}

		// Token: 0x17008CB3 RID: 36019
		// (get) Token: 0x0601B725 RID: 112421 RVA: 0x00965C5B File Offset: 0x00963E5B
		public static PCID SPFileSync_SubscriptionId_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_SubscriptionId_NotSupported_Success == null)
				{
					PCID._SPFileSync_SubscriptionId_NotSupported_Success = new PCID(321559666U);
				}
				return PCID._SPFileSync_SubscriptionId_NotSupported_Success;
			}
		}

		// Token: 0x17008CB4 RID: 36020
		// (get) Token: 0x0601B726 RID: 112422 RVA: 0x00965C78 File Offset: 0x00963E78
		public static PCID SPFileSync_SubscriptionId_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_SubscriptionId_NotSupported_Fail == null)
				{
					PCID._SPFileSync_SubscriptionId_NotSupported_Fail = new PCID(255478575U);
				}
				return PCID._SPFileSync_SubscriptionId_NotSupported_Fail;
			}
		}

		// Token: 0x17008CB5 RID: 36021
		// (get) Token: 0x0601B727 RID: 112423 RVA: 0x00965C95 File Offset: 0x00963E95
		public static PCID SPFileSync_Stats_Stats_Success
		{
			get
			{
				if (PCID._SPFileSync_Stats_Stats_Success == null)
				{
					PCID._SPFileSync_Stats_Stats_Success = new PCID(2048436251U);
				}
				return PCID._SPFileSync_Stats_Stats_Success;
			}
		}

		// Token: 0x17008CB6 RID: 36022
		// (get) Token: 0x0601B728 RID: 112424 RVA: 0x00965CB2 File Offset: 0x00963EB2
		public static PCID SPFileSync_Stats_Stats_Fail
		{
			get
			{
				if (PCID._SPFileSync_Stats_Stats_Fail == null)
				{
					PCID._SPFileSync_Stats_Stats_Fail = new PCID(395748534U);
				}
				return PCID._SPFileSync_Stats_Stats_Fail;
			}
		}

		// Token: 0x17008CB7 RID: 36023
		// (get) Token: 0x0601B729 RID: 112425 RVA: 0x00965CCF File Offset: 0x00963ECF
		public static PCID SPFileSync_Stats_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_Stats_NotSupported_Success == null)
				{
					PCID._SPFileSync_Stats_NotSupported_Success = new PCID(1395276123U);
				}
				return PCID._SPFileSync_Stats_NotSupported_Success;
			}
		}

		// Token: 0x17008CB8 RID: 36024
		// (get) Token: 0x0601B72A RID: 112426 RVA: 0x00965CEC File Offset: 0x00963EEC
		public static PCID SPFileSync_Stats_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_Stats_NotSupported_Fail == null)
				{
					PCID._SPFileSync_Stats_NotSupported_Fail = new PCID(2138137764U);
				}
				return PCID._SPFileSync_Stats_NotSupported_Fail;
			}
		}

		// Token: 0x17008CB9 RID: 36025
		// (get) Token: 0x0601B72B RID: 112427 RVA: 0x00965D09 File Offset: 0x00963F09
		public static PCID SPFileSync_Telemetry_Telemetry_Success
		{
			get
			{
				if (PCID._SPFileSync_Telemetry_Telemetry_Success == null)
				{
					PCID._SPFileSync_Telemetry_Telemetry_Success = new PCID(2130569129U);
				}
				return PCID._SPFileSync_Telemetry_Telemetry_Success;
			}
		}

		// Token: 0x17008CBA RID: 36026
		// (get) Token: 0x0601B72C RID: 112428 RVA: 0x00965D26 File Offset: 0x00963F26
		public static PCID SPFileSync_Telemetry_Telemetry_Fail
		{
			get
			{
				if (PCID._SPFileSync_Telemetry_Telemetry_Fail == null)
				{
					PCID._SPFileSync_Telemetry_Telemetry_Fail = new PCID(199143488U);
				}
				return PCID._SPFileSync_Telemetry_Telemetry_Fail;
			}
		}

		// Token: 0x17008CBB RID: 36027
		// (get) Token: 0x0601B72D RID: 112429 RVA: 0x00965D43 File Offset: 0x00963F43
		public static PCID SPFileSync_Telemetry_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_Telemetry_NotSupported_Success == null)
				{
					PCID._SPFileSync_Telemetry_NotSupported_Success = new PCID(2058886759U);
				}
				return PCID._SPFileSync_Telemetry_NotSupported_Success;
			}
		}

		// Token: 0x17008CBC RID: 36028
		// (get) Token: 0x0601B72E RID: 112430 RVA: 0x00965D60 File Offset: 0x00963F60
		public static PCID SPFileSync_Telemetry_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_Telemetry_NotSupported_Fail == null)
				{
					PCID._SPFileSync_Telemetry_NotSupported_Fail = new PCID(2067275542U);
				}
				return PCID._SPFileSync_Telemetry_NotSupported_Fail;
			}
		}

		// Token: 0x17008CBD RID: 36029
		// (get) Token: 0x0601B72F RID: 112431 RVA: 0x00965D7D File Offset: 0x00963F7D
		public static PCID SPFileSync_Success
		{
			get
			{
				if (PCID._SPFileSync_Success == null)
				{
					PCID._SPFileSync_Success = new PCID(635728365U);
				}
				return PCID._SPFileSync_Success;
			}
		}

		// Token: 0x17008CBE RID: 36030
		// (get) Token: 0x0601B730 RID: 112432 RVA: 0x00965D9A File Offset: 0x00963F9A
		public static PCID SPFileSync_Fail
		{
			get
			{
				if (PCID._SPFileSync_Fail == null)
				{
					PCID._SPFileSync_Fail = new PCID(1812710333U);
				}
				return PCID._SPFileSync_Fail;
			}
		}

		// Token: 0x17008CBF RID: 36031
		// (get) Token: 0x0601B731 RID: 112433 RVA: 0x00965DB7 File Offset: 0x00963FB7
		public static PCID SPFileSync_Items_Items_Success
		{
			get
			{
				if (PCID._SPFileSync_Items_Items_Success == null)
				{
					PCID._SPFileSync_Items_Items_Success = new PCID(1150817017U);
				}
				return PCID._SPFileSync_Items_Items_Success;
			}
		}

		// Token: 0x17008CC0 RID: 36032
		// (get) Token: 0x0601B732 RID: 112434 RVA: 0x00965DD4 File Offset: 0x00963FD4
		public static PCID SPFileSync_Items_Items_Fail
		{
			get
			{
				if (PCID._SPFileSync_Items_Items_Fail == null)
				{
					PCID._SPFileSync_Items_Items_Fail = new PCID(1107574868U);
				}
				return PCID._SPFileSync_Items_Items_Fail;
			}
		}

		// Token: 0x17008CC1 RID: 36033
		// (get) Token: 0x0601B733 RID: 112435 RVA: 0x00965DF1 File Offset: 0x00963FF1
		public static PCID SPFileSync_ItemResource_None_Success
		{
			get
			{
				if (PCID._SPFileSync_ItemResource_None_Success == null)
				{
					PCID._SPFileSync_ItemResource_None_Success = new PCID(1040294013U);
				}
				return PCID._SPFileSync_ItemResource_None_Success;
			}
		}

		// Token: 0x17008CC2 RID: 36034
		// (get) Token: 0x0601B734 RID: 112436 RVA: 0x00965E0E File Offset: 0x0096400E
		public static PCID SPFileSync_ItemResource_None_Fail
		{
			get
			{
				if (PCID._SPFileSync_ItemResource_None_Fail == null)
				{
					PCID._SPFileSync_ItemResource_None_Fail = new PCID(1694077278U);
				}
				return PCID._SPFileSync_ItemResource_None_Fail;
			}
		}

		// Token: 0x17008CC3 RID: 36035
		// (get) Token: 0x0601B735 RID: 112437 RVA: 0x00965E2B File Offset: 0x0096402B
		public static PCID SPFileSync_RootFolder_ChangeBatch_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Success = new PCID(1626578067U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Success;
			}
		}

		// Token: 0x17008CC4 RID: 36036
		// (get) Token: 0x0601B736 RID: 112438 RVA: 0x00965E48 File Offset: 0x00964048
		public static PCID SPFileSync_RootFolder_ChangeBatch_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Fail = new PCID(1986772114U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Fail;
			}
		}

		// Token: 0x17008CC5 RID: 36037
		// (get) Token: 0x0601B737 RID: 112439 RVA: 0x00965E65 File Offset: 0x00964065
		public static PCID SPFileSync_NotSupported_None_Success
		{
			get
			{
				if (PCID._SPFileSync_NotSupported_None_Success == null)
				{
					PCID._SPFileSync_NotSupported_None_Success = new PCID(602048262U);
				}
				return PCID._SPFileSync_NotSupported_None_Success;
			}
		}

		// Token: 0x17008CC6 RID: 36038
		// (get) Token: 0x0601B738 RID: 112440 RVA: 0x00965E82 File Offset: 0x00964082
		public static PCID SPFileSync_NotSupported_None_Fail
		{
			get
			{
				if (PCID._SPFileSync_NotSupported_None_Fail == null)
				{
					PCID._SPFileSync_NotSupported_None_Fail = new PCID(692628589U);
				}
				return PCID._SPFileSync_NotSupported_None_Fail;
			}
		}

		// Token: 0x17008CC7 RID: 36039
		// (get) Token: 0x0601B739 RID: 112441 RVA: 0x00965E9F File Offset: 0x0096409F
		public static PCID SPFileSync_RootFolder_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_NotSupported_Success == null)
				{
					PCID._SPFileSync_RootFolder_NotSupported_Success = new PCID(1934830665U);
				}
				return PCID._SPFileSync_RootFolder_NotSupported_Success;
			}
		}

		// Token: 0x17008CC8 RID: 36040
		// (get) Token: 0x0601B73A RID: 112442 RVA: 0x00965EBC File Offset: 0x009640BC
		public static PCID SPFileSync_RootFolder_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_NotSupported_Fail == null)
				{
					PCID._SPFileSync_RootFolder_NotSupported_Fail = new PCID(2091085793U);
				}
				return PCID._SPFileSync_RootFolder_NotSupported_Fail;
			}
		}

		// Token: 0x17008CC9 RID: 36041
		// (get) Token: 0x0601B73B RID: 112443 RVA: 0x00965ED9 File Offset: 0x009640D9
		public static PCID SPFileSync_Items_ItemResource_Success
		{
			get
			{
				if (PCID._SPFileSync_Items_ItemResource_Success == null)
				{
					PCID._SPFileSync_Items_ItemResource_Success = new PCID(463663333U);
				}
				return PCID._SPFileSync_Items_ItemResource_Success;
			}
		}

		// Token: 0x17008CCA RID: 36042
		// (get) Token: 0x0601B73C RID: 112444 RVA: 0x00965EF6 File Offset: 0x009640F6
		public static PCID SPFileSync_Items_ItemResource_Fail
		{
			get
			{
				if (PCID._SPFileSync_Items_ItemResource_Fail == null)
				{
					PCID._SPFileSync_Items_ItemResource_Fail = new PCID(535845816U);
				}
				return PCID._SPFileSync_Items_ItemResource_Fail;
			}
		}

		// Token: 0x17008CCB RID: 36043
		// (get) Token: 0x0601B73D RID: 112445 RVA: 0x00965F13 File Offset: 0x00964113
		public static PCID SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success = new PCID(363922711U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success;
			}
		}

		// Token: 0x17008CCC RID: 36044
		// (get) Token: 0x0601B73E RID: 112446 RVA: 0x00965F30 File Offset: 0x00964130
		public static PCID SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail = new PCID(1336185346U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail;
			}
		}

		// Token: 0x17008CCD RID: 36045
		// (get) Token: 0x0601B73F RID: 112447 RVA: 0x00965F4D File Offset: 0x0096414D
		public static PCID SPFileSync_RootFolder_ChangeBatch_NotSet_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_NotSet_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_NotSet_Success = new PCID(829810791U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_NotSet_Success;
			}
		}

		// Token: 0x17008CCE RID: 36046
		// (get) Token: 0x0601B740 RID: 112448 RVA: 0x00965F6A File Offset: 0x0096416A
		public static PCID SPFileSync_RootFolder_ChangeBatch_NotSet_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_NotSet_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_NotSet_Fail = new PCID(1183579578U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_NotSet_Fail;
			}
		}

		// Token: 0x17008CCF RID: 36047
		// (get) Token: 0x0601B741 RID: 112449 RVA: 0x00965F87 File Offset: 0x00964187
		public static PCID SPFileSync_RootFolder_ChangeBatch_Update_Success
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Update_Success == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Update_Success = new PCID(773665229U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Update_Success;
			}
		}

		// Token: 0x17008CD0 RID: 36048
		// (get) Token: 0x0601B742 RID: 112450 RVA: 0x00965FA4 File Offset: 0x009641A4
		public static PCID SPFileSync_RootFolder_ChangeBatch_Update_Fail
		{
			get
			{
				if (PCID._SPFileSync_RootFolder_ChangeBatch_Update_Fail == null)
				{
					PCID._SPFileSync_RootFolder_ChangeBatch_Update_Fail = new PCID(1181328295U);
				}
				return PCID._SPFileSync_RootFolder_ChangeBatch_Update_Fail;
			}
		}

		// Token: 0x17008CD1 RID: 36049
		// (get) Token: 0x0601B743 RID: 112451 RVA: 0x00965FC1 File Offset: 0x009641C1
		public static PCID SPFileSync_None_NotSupported_Success
		{
			get
			{
				if (PCID._SPFileSync_None_NotSupported_Success == null)
				{
					PCID._SPFileSync_None_NotSupported_Success = new PCID(39586603U);
				}
				return PCID._SPFileSync_None_NotSupported_Success;
			}
		}

		// Token: 0x17008CD2 RID: 36050
		// (get) Token: 0x0601B744 RID: 112452 RVA: 0x00965FDE File Offset: 0x009641DE
		public static PCID SPFileSync_None_NotSupported_Fail
		{
			get
			{
				if (PCID._SPFileSync_None_NotSupported_Fail == null)
				{
					PCID._SPFileSync_None_NotSupported_Fail = new PCID(1560734085U);
				}
				return PCID._SPFileSync_None_NotSupported_Fail;
			}
		}

		// Token: 0x17008CD3 RID: 36051
		// (get) Token: 0x0601B745 RID: 112453 RVA: 0x00965FFB File Offset: 0x009641FB
		public static PCID CobaltGuidIndexInvalid
		{
			get
			{
				if (PCID._CobaltGuidIndexInvalid == null)
				{
					PCID._CobaltGuidIndexInvalid = new PCID(438923437U);
				}
				return PCID._CobaltGuidIndexInvalid;
			}
		}

		// Token: 0x17008CD4 RID: 36052
		// (get) Token: 0x0601B746 RID: 112454 RVA: 0x00966018 File Offset: 0x00964218
		public static PCID CobaltACEOverall
		{
			get
			{
				if (PCID._CobaltACEOverall == null)
				{
					PCID._CobaltACEOverall = new PCID(2013002809U);
				}
				return PCID._CobaltACEOverall;
			}
		}

		// Token: 0x17008CD5 RID: 36053
		// (get) Token: 0x0601B747 RID: 112455 RVA: 0x00966035 File Offset: 0x00964235
		public static PCID SPFileCollectionAddFail
		{
			get
			{
				if (PCID._SPFileCollectionAddFail == null)
				{
					PCID._SPFileCollectionAddFail = new PCID(2116207148U);
				}
				return PCID._SPFileCollectionAddFail;
			}
		}

		// Token: 0x17008CD6 RID: 36054
		// (get) Token: 0x0601B748 RID: 112456 RVA: 0x00966052 File Offset: 0x00964252
		public static PCID SPFileCollectionAddSuccess
		{
			get
			{
				if (PCID._SPFileCollectionAddSuccess == null)
				{
					PCID._SPFileCollectionAddSuccess = new PCID(1185266108U);
				}
				return PCID._SPFileCollectionAddSuccess;
			}
		}

		// Token: 0x17008CD7 RID: 36055
		// (get) Token: 0x0601B749 RID: 112457 RVA: 0x0096606F File Offset: 0x0096426F
		public static PCID SPFileOpenBinaryStreamFail
		{
			get
			{
				if (PCID._SPFileOpenBinaryStreamFail == null)
				{
					PCID._SPFileOpenBinaryStreamFail = new PCID(1889432778U);
				}
				return PCID._SPFileOpenBinaryStreamFail;
			}
		}

		// Token: 0x17008CD8 RID: 36056
		// (get) Token: 0x0601B74A RID: 112458 RVA: 0x0096608C File Offset: 0x0096428C
		public static PCID SPFileOpenBinaryStreamSuccess
		{
			get
			{
				if (PCID._SPFileOpenBinaryStreamSuccess == null)
				{
					PCID._SPFileOpenBinaryStreamSuccess = new PCID(997238443U);
				}
				return PCID._SPFileOpenBinaryStreamSuccess;
			}
		}

		// Token: 0x17008CD9 RID: 36057
		// (get) Token: 0x0601B74B RID: 112459 RVA: 0x009660A9 File Offset: 0x009642A9
		public static PCID SPDocumentChangeProcessingJob_NumScanOutOfSLA
		{
			get
			{
				if (PCID._SPDocumentChangeProcessingJob_NumScanOutOfSLA == null)
				{
					PCID._SPDocumentChangeProcessingJob_NumScanOutOfSLA = new PCID(1692335569U);
				}
				return PCID._SPDocumentChangeProcessingJob_NumScanOutOfSLA;
			}
		}

		// Token: 0x17008CDA RID: 36058
		// (get) Token: 0x0601B74C RID: 112460 RVA: 0x009660C6 File Offset: 0x009642C6
		public static PCID ABSBlobReadSuccess
		{
			get
			{
				if (PCID._ABSBlobReadSuccess == null)
				{
					PCID._ABSBlobReadSuccess = new PCID(763821785U);
				}
				return PCID._ABSBlobReadSuccess;
			}
		}

		// Token: 0x17008CDB RID: 36059
		// (get) Token: 0x0601B74D RID: 112461 RVA: 0x009660E3 File Offset: 0x009642E3
		public static PCID ABSBlobReadFailures
		{
			get
			{
				if (PCID._ABSBlobReadFailures == null)
				{
					PCID._ABSBlobReadFailures = new PCID(1827771681U);
				}
				return PCID._ABSBlobReadFailures;
			}
		}

		// Token: 0x17008CDC RID: 36060
		// (get) Token: 0x0601B74E RID: 112462 RVA: 0x00966100 File Offset: 0x00964300
		public static PCID ABSBlobsReadBytesPerSecond
		{
			get
			{
				if (PCID._ABSBlobsReadBytesPerSecond == null)
				{
					PCID._ABSBlobsReadBytesPerSecond = new PCID(2102871815U);
				}
				return PCID._ABSBlobsReadBytesPerSecond;
			}
		}

		// Token: 0x17008CDD RID: 36061
		// (get) Token: 0x0601B74F RID: 112463 RVA: 0x0096611D File Offset: 0x0096431D
		public static PCID ABSBlobsWriteBytesPerSecond
		{
			get
			{
				if (PCID._ABSBlobsWriteBytesPerSecond == null)
				{
					PCID._ABSBlobsWriteBytesPerSecond = new PCID(645743583U);
				}
				return PCID._ABSBlobsWriteBytesPerSecond;
			}
		}

		// Token: 0x17008CDE RID: 36062
		// (get) Token: 0x0601B750 RID: 112464 RVA: 0x0096613A File Offset: 0x0096433A
		public static PCID CobaltHighLevelExceptionThrown
		{
			get
			{
				if (PCID._CobaltHighLevelExceptionThrown == null)
				{
					PCID._CobaltHighLevelExceptionThrown = new PCID(1132808993U);
				}
				return PCID._CobaltHighLevelExceptionThrown;
			}
		}

		// Token: 0x17008CDF RID: 36063
		// (get) Token: 0x0601B751 RID: 112465 RVA: 0x00966157 File Offset: 0x00964357
		public static PCID CobaltGetVersionListOverall
		{
			get
			{
				if (PCID._CobaltGetVersionListOverall == null)
				{
					PCID._CobaltGetVersionListOverall = new PCID(2146804506U);
				}
				return PCID._CobaltGetVersionListOverall;
			}
		}

		// Token: 0x17008CE0 RID: 36064
		// (get) Token: 0x0601B752 RID: 112466 RVA: 0x00966174 File Offset: 0x00964374
		public static PCID CobaltGetVersionListDisabled
		{
			get
			{
				if (PCID._CobaltGetVersionListDisabled == null)
				{
					PCID._CobaltGetVersionListDisabled = new PCID(194374822U);
				}
				return PCID._CobaltGetVersionListDisabled;
			}
		}

		// Token: 0x17008CE1 RID: 36065
		// (get) Token: 0x0601B753 RID: 112467 RVA: 0x00966191 File Offset: 0x00964391
		public static PCID SPAntivirusScanningChangeJob_ScanStartDelay
		{
			get
			{
				if (PCID._SPAntivirusScanningChangeJob_ScanStartDelay == null)
				{
					PCID._SPAntivirusScanningChangeJob_ScanStartDelay = new PCID(1743838907U);
				}
				return PCID._SPAntivirusScanningChangeJob_ScanStartDelay;
			}
		}

		// Token: 0x17008CE2 RID: 36066
		// (get) Token: 0x0601B754 RID: 112468 RVA: 0x009661AE File Offset: 0x009643AE
		public static PCID ABSBlobReadsOverPerfThreshold
		{
			get
			{
				if (PCID._ABSBlobReadsOverPerfThreshold == null)
				{
					PCID._ABSBlobReadsOverPerfThreshold = new PCID(252326754U);
				}
				return PCID._ABSBlobReadsOverPerfThreshold;
			}
		}

		// Token: 0x17008CE3 RID: 36067
		// (get) Token: 0x0601B755 RID: 112469 RVA: 0x009661CB File Offset: 0x009643CB
		public static PCID ABSBlobWritesOverPerfThreshold
		{
			get
			{
				if (PCID._ABSBlobWritesOverPerfThreshold == null)
				{
					PCID._ABSBlobWritesOverPerfThreshold = new PCID(704688353U);
				}
				return PCID._ABSBlobWritesOverPerfThreshold;
			}
		}

		// Token: 0x17008CE4 RID: 36068
		// (get) Token: 0x0601B756 RID: 112470 RVA: 0x009661E8 File Offset: 0x009643E8
		public static PCID ABSBlobReadsUnderPerfThreshold
		{
			get
			{
				if (PCID._ABSBlobReadsUnderPerfThreshold == null)
				{
					PCID._ABSBlobReadsUnderPerfThreshold = new PCID(882377845U);
				}
				return PCID._ABSBlobReadsUnderPerfThreshold;
			}
		}

		// Token: 0x17008CE5 RID: 36069
		// (get) Token: 0x0601B757 RID: 112471 RVA: 0x00966205 File Offset: 0x00964405
		public static PCID ABSBlobWritesUnderPerfThreshold
		{
			get
			{
				if (PCID._ABSBlobWritesUnderPerfThreshold == null)
				{
					PCID._ABSBlobWritesUnderPerfThreshold = new PCID(1042019869U);
				}
				return PCID._ABSBlobWritesUnderPerfThreshold;
			}
		}

		// Token: 0x17008CE6 RID: 36070
		// (get) Token: 0x0601B758 RID: 112472 RVA: 0x00966222 File Offset: 0x00964422
		public static PCID ABSBlobTimeUntilExpirationHours
		{
			get
			{
				if (PCID._ABSBlobTimeUntilExpirationHours == null)
				{
					PCID._ABSBlobTimeUntilExpirationHours = new PCID(1700145646U);
				}
				return PCID._ABSBlobTimeUntilExpirationHours;
			}
		}

		// Token: 0x17008CE7 RID: 36071
		// (get) Token: 0x0601B759 RID: 112473 RVA: 0x0096623F File Offset: 0x0096443F
		public static PCID WnsNotificationFailures
		{
			get
			{
				if (PCID._WnsNotificationFailures == null)
				{
					PCID._WnsNotificationFailures = new PCID(1511736316U);
				}
				return PCID._WnsNotificationFailures;
			}
		}

		// Token: 0x17008CE8 RID: 36072
		// (get) Token: 0x0601B75A RID: 112474 RVA: 0x0096625C File Offset: 0x0096445C
		public static PCID WnsNotificationSuccess
		{
			get
			{
				if (PCID._WnsNotificationSuccess == null)
				{
					PCID._WnsNotificationSuccess = new PCID(2018503635U);
				}
				return PCID._WnsNotificationSuccess;
			}
		}

		// Token: 0x17008CE9 RID: 36073
		// (get) Token: 0x0601B75B RID: 112475 RVA: 0x00966279 File Offset: 0x00964479
		public static PCID WnsNotificationTotal
		{
			get
			{
				if (PCID._WnsNotificationTotal == null)
				{
					PCID._WnsNotificationTotal = new PCID(268789358U);
				}
				return PCID._WnsNotificationTotal;
			}
		}

		// Token: 0x17008CEA RID: 36074
		// (get) Token: 0x0601B75C RID: 112476 RVA: 0x00966296 File Offset: 0x00964496
		public static PCID ABSBlobNotFound
		{
			get
			{
				if (PCID._ABSBlobNotFound == null)
				{
					PCID._ABSBlobNotFound = new PCID(1000412472U);
				}
				return PCID._ABSBlobNotFound;
			}
		}

		// Token: 0x17008CEB RID: 36075
		// (get) Token: 0x0601B75D RID: 112477 RVA: 0x009662B3 File Offset: 0x009644B3
		public static PCID ABSBlobWriteFailures
		{
			get
			{
				if (PCID._ABSBlobWriteFailures == null)
				{
					PCID._ABSBlobWriteFailures = new PCID(1439143962U);
				}
				return PCID._ABSBlobWriteFailures;
			}
		}

		// Token: 0x17008CEC RID: 36076
		// (get) Token: 0x0601B75E RID: 112478 RVA: 0x009662D0 File Offset: 0x009644D0
		public static PCID ABSBlobWriteSuccess
		{
			get
			{
				if (PCID._ABSBlobWriteSuccess == null)
				{
					PCID._ABSBlobWriteSuccess = new PCID(155203418U);
				}
				return PCID._ABSBlobWriteSuccess;
			}
		}

		// Token: 0x17008CED RID: 36077
		// (get) Token: 0x0601B75F RID: 112479 RVA: 0x009662ED File Offset: 0x009644ED
		public static PCID ABSNearBlobRequestThrottle
		{
			get
			{
				if (PCID._ABSNearBlobRequestThrottle == null)
				{
					PCID._ABSNearBlobRequestThrottle = new PCID(1396788207U);
				}
				return PCID._ABSNearBlobRequestThrottle;
			}
		}

		// Token: 0x17008CEE RID: 36078
		// (get) Token: 0x0601B760 RID: 112480 RVA: 0x0096630A File Offset: 0x0096450A
		public static PCID ABSFarBlobRequestThrottle
		{
			get
			{
				if (PCID._ABSFarBlobRequestThrottle == null)
				{
					PCID._ABSFarBlobRequestThrottle = new PCID(1475702540U);
				}
				return PCID._ABSFarBlobRequestThrottle;
			}
		}

		// Token: 0x17008CEF RID: 36079
		// (get) Token: 0x0601B761 RID: 112481 RVA: 0x00966327 File Offset: 0x00964527
		public static PCID ABSAzStorServiceError
		{
			get
			{
				if (PCID._ABSAzStorServiceError == null)
				{
					PCID._ABSAzStorServiceError = new PCID(1507101821U);
				}
				return PCID._ABSAzStorServiceError;
			}
		}

		// Token: 0x17008CF0 RID: 36080
		// (get) Token: 0x0601B762 RID: 112482 RVA: 0x00966344 File Offset: 0x00964544
		public static PCID ClaimMapCacheHit_Count
		{
			get
			{
				if (PCID._ClaimMapCacheHit_Count == null)
				{
					PCID._ClaimMapCacheHit_Count = new PCID(1522829509U);
				}
				return PCID._ClaimMapCacheHit_Count;
			}
		}

		// Token: 0x17008CF1 RID: 36081
		// (get) Token: 0x0601B763 RID: 112483 RVA: 0x00966361 File Offset: 0x00964561
		public static PCID ClaimMapCacheMiss_Count
		{
			get
			{
				if (PCID._ClaimMapCacheMiss_Count == null)
				{
					PCID._ClaimMapCacheMiss_Count = new PCID(918975162U);
				}
				return PCID._ClaimMapCacheMiss_Count;
			}
		}

		// Token: 0x17008CF2 RID: 36082
		// (get) Token: 0x0601B764 RID: 112484 RVA: 0x0096637E File Offset: 0x0096457E
		public static PCID ClaimMapCacheRecalc_Count
		{
			get
			{
				if (PCID._ClaimMapCacheRecalc_Count == null)
				{
					PCID._ClaimMapCacheRecalc_Count = new PCID(2022995888U);
				}
				return PCID._ClaimMapCacheRecalc_Count;
			}
		}

		// Token: 0x17008CF3 RID: 36083
		// (get) Token: 0x0601B765 RID: 112485 RVA: 0x0096639B File Offset: 0x0096459B
		public static PCID ClaimMapCacheRecalc_AvgDuration
		{
			get
			{
				if (PCID._ClaimMapCacheRecalc_AvgDuration == null)
				{
					PCID._ClaimMapCacheRecalc_AvgDuration = new PCID(775146529U);
				}
				return PCID._ClaimMapCacheRecalc_AvgDuration;
			}
		}

		// Token: 0x17008CF4 RID: 36084
		// (get) Token: 0x0601B766 RID: 112486 RVA: 0x009663B8 File Offset: 0x009645B8
		public static PCID ClaimMapCacheRecalc_AvgDuration_Base
		{
			get
			{
				if (PCID._ClaimMapCacheRecalc_AvgDuration_Base == null)
				{
					PCID._ClaimMapCacheRecalc_AvgDuration_Base = new PCID(1133433185U);
				}
				return PCID._ClaimMapCacheRecalc_AvgDuration_Base;
			}
		}

		// Token: 0x17008CF5 RID: 36085
		// (get) Token: 0x0601B767 RID: 112487 RVA: 0x009663D5 File Offset: 0x009645D5
		public static PCID ClaimMapCacheDeserialize_Count
		{
			get
			{
				if (PCID._ClaimMapCacheDeserialize_Count == null)
				{
					PCID._ClaimMapCacheDeserialize_Count = new PCID(1075858369U);
				}
				return PCID._ClaimMapCacheDeserialize_Count;
			}
		}

		// Token: 0x17008CF6 RID: 36086
		// (get) Token: 0x0601B768 RID: 112488 RVA: 0x009663F2 File Offset: 0x009645F2
		public static PCID ClaimMapCacheDeserialize_AvgDuration
		{
			get
			{
				if (PCID._ClaimMapCacheDeserialize_AvgDuration == null)
				{
					PCID._ClaimMapCacheDeserialize_AvgDuration = new PCID(266506355U);
				}
				return PCID._ClaimMapCacheDeserialize_AvgDuration;
			}
		}

		// Token: 0x17008CF7 RID: 36087
		// (get) Token: 0x0601B769 RID: 112489 RVA: 0x0096640F File Offset: 0x0096460F
		public static PCID ClaimMapCacheDeserialize_AvgDuration_Base
		{
			get
			{
				if (PCID._ClaimMapCacheDeserialize_AvgDuration_Base == null)
				{
					PCID._ClaimMapCacheDeserialize_AvgDuration_Base = new PCID(2054078374U);
				}
				return PCID._ClaimMapCacheDeserialize_AvgDuration_Base;
			}
		}

		// Token: 0x17008CF8 RID: 36088
		// (get) Token: 0x0601B76A RID: 112490 RVA: 0x0096642C File Offset: 0x0096462C
		public static PCID ClaimMapCacheSerialize_Count
		{
			get
			{
				if (PCID._ClaimMapCacheSerialize_Count == null)
				{
					PCID._ClaimMapCacheSerialize_Count = new PCID(2021142005U);
				}
				return PCID._ClaimMapCacheSerialize_Count;
			}
		}

		// Token: 0x17008CF9 RID: 36089
		// (get) Token: 0x0601B76B RID: 112491 RVA: 0x00966449 File Offset: 0x00964649
		public static PCID ClaimMapCacheSerialize_AvgDuration
		{
			get
			{
				if (PCID._ClaimMapCacheSerialize_AvgDuration == null)
				{
					PCID._ClaimMapCacheSerialize_AvgDuration = new PCID(498228558U);
				}
				return PCID._ClaimMapCacheSerialize_AvgDuration;
			}
		}

		// Token: 0x17008CFA RID: 36090
		// (get) Token: 0x0601B76C RID: 112492 RVA: 0x00966466 File Offset: 0x00964666
		public static PCID ClaimMapCacheSerialize_AvgDuration_Base
		{
			get
			{
				if (PCID._ClaimMapCacheSerialize_AvgDuration_Base == null)
				{
					PCID._ClaimMapCacheSerialize_AvgDuration_Base = new PCID(828761363U);
				}
				return PCID._ClaimMapCacheSerialize_AvgDuration_Base;
			}
		}

		// Token: 0x17008CFB RID: 36091
		// (get) Token: 0x0601B76D RID: 112493 RVA: 0x00966483 File Offset: 0x00964683
		public static PCID SetUserClaims_AvgDuration
		{
			get
			{
				if (PCID._SetUserClaims_AvgDuration == null)
				{
					PCID._SetUserClaims_AvgDuration = new PCID(1563364258U);
				}
				return PCID._SetUserClaims_AvgDuration;
			}
		}

		// Token: 0x17008CFC RID: 36092
		// (get) Token: 0x0601B76E RID: 112494 RVA: 0x009664A0 File Offset: 0x009646A0
		public static PCID SetUserClaims_AvgDuration_Base
		{
			get
			{
				if (PCID._SetUserClaims_AvgDuration_Base == null)
				{
					PCID._SetUserClaims_AvgDuration_Base = new PCID(147370309U);
				}
				return PCID._SetUserClaims_AvgDuration_Base;
			}
		}

		// Token: 0x17008CFD RID: 36093
		// (get) Token: 0x0601B76F RID: 112495 RVA: 0x009664BD File Offset: 0x009646BD
		public static PCID UserClaimCacheSuccess_Count
		{
			get
			{
				if (PCID._UserClaimCacheSuccess_Count == null)
				{
					PCID._UserClaimCacheSuccess_Count = new PCID(180949477U);
				}
				return PCID._UserClaimCacheSuccess_Count;
			}
		}

		// Token: 0x17008CFE RID: 36094
		// (get) Token: 0x0601B770 RID: 112496 RVA: 0x009664DA File Offset: 0x009646DA
		public static PCID UserClaimCacheFail_Count
		{
			get
			{
				if (PCID._UserClaimCacheFail_Count == null)
				{
					PCID._UserClaimCacheFail_Count = new PCID(508259280U);
				}
				return PCID._UserClaimCacheFail_Count;
			}
		}

		// Token: 0x17008CFF RID: 36095
		// (get) Token: 0x0601B771 RID: 112497 RVA: 0x009664F7 File Offset: 0x009646F7
		public static PCID UserClaimCacheFallbackSuccess_Count
		{
			get
			{
				if (PCID._UserClaimCacheFallbackSuccess_Count == null)
				{
					PCID._UserClaimCacheFallbackSuccess_Count = new PCID(214531827U);
				}
				return PCID._UserClaimCacheFallbackSuccess_Count;
			}
		}

		// Token: 0x17008D00 RID: 36096
		// (get) Token: 0x0601B772 RID: 112498 RVA: 0x00966514 File Offset: 0x00964714
		public static PCID UserClaimCacheFallbackFail_Count
		{
			get
			{
				if (PCID._UserClaimCacheFallbackFail_Count == null)
				{
					PCID._UserClaimCacheFallbackFail_Count = new PCID(1748316671U);
				}
				return PCID._UserClaimCacheFallbackFail_Count;
			}
		}

		// Token: 0x17008D01 RID: 36097
		// (get) Token: 0x0601B773 RID: 112499 RVA: 0x00966531 File Offset: 0x00964731
		public static PCID UserClaimCacheDeserialize_AvgDuration
		{
			get
			{
				if (PCID._UserClaimCacheDeserialize_AvgDuration == null)
				{
					PCID._UserClaimCacheDeserialize_AvgDuration = new PCID(538594139U);
				}
				return PCID._UserClaimCacheDeserialize_AvgDuration;
			}
		}

		// Token: 0x17008D02 RID: 36098
		// (get) Token: 0x0601B774 RID: 112500 RVA: 0x0096654E File Offset: 0x0096474E
		public static PCID UserClaimCacheDeserialize_AvgDuration_Base
		{
			get
			{
				if (PCID._UserClaimCacheDeserialize_AvgDuration_Base == null)
				{
					PCID._UserClaimCacheDeserialize_AvgDuration_Base = new PCID(541880263U);
				}
				return PCID._UserClaimCacheDeserialize_AvgDuration_Base;
			}
		}

		// Token: 0x17008D03 RID: 36099
		// (get) Token: 0x0601B775 RID: 112501 RVA: 0x0096656B File Offset: 0x0096476B
		public static PCID UserClaimRecalcSuccess_Count
		{
			get
			{
				if (PCID._UserClaimRecalcSuccess_Count == null)
				{
					PCID._UserClaimRecalcSuccess_Count = new PCID(2140861980U);
				}
				return PCID._UserClaimRecalcSuccess_Count;
			}
		}

		// Token: 0x17008D04 RID: 36100
		// (get) Token: 0x0601B776 RID: 112502 RVA: 0x00966588 File Offset: 0x00964788
		public static PCID UserClaimCacheRecalcSuccess_AvgDuration
		{
			get
			{
				if (PCID._UserClaimCacheRecalcSuccess_AvgDuration == null)
				{
					PCID._UserClaimCacheRecalcSuccess_AvgDuration = new PCID(399998856U);
				}
				return PCID._UserClaimCacheRecalcSuccess_AvgDuration;
			}
		}

		// Token: 0x17008D05 RID: 36101
		// (get) Token: 0x0601B777 RID: 112503 RVA: 0x009665A5 File Offset: 0x009647A5
		public static PCID UserClaimCacheRecalcSuccess_AvgDuration_Base
		{
			get
			{
				if (PCID._UserClaimCacheRecalcSuccess_AvgDuration_Base == null)
				{
					PCID._UserClaimCacheRecalcSuccess_AvgDuration_Base = new PCID(380040645U);
				}
				return PCID._UserClaimCacheRecalcSuccess_AvgDuration_Base;
			}
		}

		// Token: 0x17008D06 RID: 36102
		// (get) Token: 0x0601B778 RID: 112504 RVA: 0x009665C2 File Offset: 0x009647C2
		public static PCID UserClaimRecalcFail_Count
		{
			get
			{
				if (PCID._UserClaimRecalcFail_Count == null)
				{
					PCID._UserClaimRecalcFail_Count = new PCID(1302336102U);
				}
				return PCID._UserClaimRecalcFail_Count;
			}
		}

		// Token: 0x17008D07 RID: 36103
		// (get) Token: 0x0601B779 RID: 112505 RVA: 0x009665DF File Offset: 0x009647DF
		public static PCID UserClaimCacheRecalcFail_AvgDuration
		{
			get
			{
				if (PCID._UserClaimCacheRecalcFail_AvgDuration == null)
				{
					PCID._UserClaimCacheRecalcFail_AvgDuration = new PCID(1652710711U);
				}
				return PCID._UserClaimCacheRecalcFail_AvgDuration;
			}
		}

		// Token: 0x17008D08 RID: 36104
		// (get) Token: 0x0601B77A RID: 112506 RVA: 0x009665FC File Offset: 0x009647FC
		public static PCID UserClaimCacheRecalcFail_AvgDuration_Base
		{
			get
			{
				if (PCID._UserClaimCacheRecalcFail_AvgDuration_Base == null)
				{
					PCID._UserClaimCacheRecalcFail_AvgDuration_Base = new PCID(558549861U);
				}
				return PCID._UserClaimCacheRecalcFail_AvgDuration_Base;
			}
		}

		// Token: 0x17008D09 RID: 36105
		// (get) Token: 0x0601B77B RID: 112507 RVA: 0x00966619 File Offset: 0x00964819
		public static PCID ClaimMapCacheHitRatio_Count
		{
			get
			{
				if (PCID._ClaimMapCacheHitRatio_Count == null)
				{
					PCID._ClaimMapCacheHitRatio_Count = new PCID(555683203U);
				}
				return PCID._ClaimMapCacheHitRatio_Count;
			}
		}

		// Token: 0x17008D0A RID: 36106
		// (get) Token: 0x0601B77C RID: 112508 RVA: 0x00966636 File Offset: 0x00964836
		public static PCID ClaimMapCacheHitRatio_Base
		{
			get
			{
				if (PCID._ClaimMapCacheHitRatio_Base == null)
				{
					PCID._ClaimMapCacheHitRatio_Base = new PCID(1800588382U);
				}
				return PCID._ClaimMapCacheHitRatio_Base;
			}
		}

		// Token: 0x17008D0B RID: 36107
		// (get) Token: 0x0601B77D RID: 112509 RVA: 0x00966653 File Offset: 0x00964853
		public static PCID UserClaimCacheHitRatio_Count
		{
			get
			{
				if (PCID._UserClaimCacheHitRatio_Count == null)
				{
					PCID._UserClaimCacheHitRatio_Count = new PCID(1303316727U);
				}
				return PCID._UserClaimCacheHitRatio_Count;
			}
		}

		// Token: 0x17008D0C RID: 36108
		// (get) Token: 0x0601B77E RID: 112510 RVA: 0x00966670 File Offset: 0x00964870
		public static PCID UserClaimCacheHitRatio_Base
		{
			get
			{
				if (PCID._UserClaimCacheHitRatio_Base == null)
				{
					PCID._UserClaimCacheHitRatio_Base = new PCID(1438745533U);
				}
				return PCID._UserClaimCacheHitRatio_Base;
			}
		}

		// Token: 0x17008D0D RID: 36109
		// (get) Token: 0x0601B77F RID: 112511 RVA: 0x0096668D File Offset: 0x0096488D
		public static PCID ClaimMapRecordInsertion_Count
		{
			get
			{
				if (PCID._ClaimMapRecordInsertion_Count == null)
				{
					PCID._ClaimMapRecordInsertion_Count = new PCID(2144646178U);
				}
				return PCID._ClaimMapRecordInsertion_Count;
			}
		}

		// Token: 0x17008D0E RID: 36110
		// (get) Token: 0x0601B780 RID: 112512 RVA: 0x009666AA File Offset: 0x009648AA
		public static PCID ClaimMapRecordDeletion_Count
		{
			get
			{
				if (PCID._ClaimMapRecordDeletion_Count == null)
				{
					PCID._ClaimMapRecordDeletion_Count = new PCID(303206091U);
				}
				return PCID._ClaimMapRecordDeletion_Count;
			}
		}

		// Token: 0x17008D0F RID: 36111
		// (get) Token: 0x0601B781 RID: 112513 RVA: 0x009666C7 File Offset: 0x009648C7
		public static PCID ClaimMapRecordAverageSizeInBytes_Count
		{
			get
			{
				if (PCID._ClaimMapRecordAverageSizeInBytes_Count == null)
				{
					PCID._ClaimMapRecordAverageSizeInBytes_Count = new PCID(963023161U);
				}
				return PCID._ClaimMapRecordAverageSizeInBytes_Count;
			}
		}

		// Token: 0x17008D10 RID: 36112
		// (get) Token: 0x0601B782 RID: 112514 RVA: 0x009666E4 File Offset: 0x009648E4
		public static PCID ClaimMapTotalSizeInBytes_Count
		{
			get
			{
				if (PCID._ClaimMapTotalSizeInBytes_Count == null)
				{
					PCID._ClaimMapTotalSizeInBytes_Count = new PCID(780495450U);
				}
				return PCID._ClaimMapTotalSizeInBytes_Count;
			}
		}

		// Token: 0x17008D11 RID: 36113
		// (get) Token: 0x0601B783 RID: 112515 RVA: 0x00966701 File Offset: 0x00964901
		public static PCID ClaimMapMaximumSizeInBytes_Count
		{
			get
			{
				if (PCID._ClaimMapMaximumSizeInBytes_Count == null)
				{
					PCID._ClaimMapMaximumSizeInBytes_Count = new PCID(1628896534U);
				}
				return PCID._ClaimMapMaximumSizeInBytes_Count;
			}
		}

		// Token: 0x17008D12 RID: 36114
		// (get) Token: 0x0601B784 RID: 112516 RVA: 0x0096671E File Offset: 0x0096491E
		public static PCID ClaimMapRecord_Count
		{
			get
			{
				if (PCID._ClaimMapRecord_Count == null)
				{
					PCID._ClaimMapRecord_Count = new PCID(1813856924U);
				}
				return PCID._ClaimMapRecord_Count;
			}
		}

		// Token: 0x17008D13 RID: 36115
		// (get) Token: 0x0601B785 RID: 112517 RVA: 0x0096673B File Offset: 0x0096493B
		public static PCID DynamicClaimFlightCheck_AvgDuration
		{
			get
			{
				if (PCID._DynamicClaimFlightCheck_AvgDuration == null)
				{
					PCID._DynamicClaimFlightCheck_AvgDuration = new PCID(316590186U);
				}
				return PCID._DynamicClaimFlightCheck_AvgDuration;
			}
		}

		// Token: 0x17008D14 RID: 36116
		// (get) Token: 0x0601B786 RID: 112518 RVA: 0x00966758 File Offset: 0x00964958
		public static PCID DynamicClaimFlightCheck_AvgDuration_Base
		{
			get
			{
				if (PCID._DynamicClaimFlightCheck_AvgDuration_Base == null)
				{
					PCID._DynamicClaimFlightCheck_AvgDuration_Base = new PCID(1976566825U);
				}
				return PCID._DynamicClaimFlightCheck_AvgDuration_Base;
			}
		}

		// Token: 0x17008D15 RID: 36117
		// (get) Token: 0x0601B787 RID: 112519 RVA: 0x00966775 File Offset: 0x00964975
		public static PCID ULSTotalCount
		{
			get
			{
				if (PCID._ULSTotalCount == null)
				{
					PCID._ULSTotalCount = new PCID(805279258U);
				}
				return PCID._ULSTotalCount;
			}
		}

		// Token: 0x17008D16 RID: 36118
		// (get) Token: 0x0601B788 RID: 112520 RVA: 0x00966792 File Offset: 0x00964992
		public static PCID ULSVerboseAndVerbExCount
		{
			get
			{
				if (PCID._ULSVerboseAndVerbExCount == null)
				{
					PCID._ULSVerboseAndVerbExCount = new PCID(1898180316U);
				}
				return PCID._ULSVerboseAndVerbExCount;
			}
		}

		// Token: 0x17008D17 RID: 36119
		// (get) Token: 0x0601B789 RID: 112521 RVA: 0x009667AF File Offset: 0x009649AF
		public static PCID ULSEvents
		{
			get
			{
				if (PCID._ULSEvents == null)
				{
					PCID._ULSEvents = new PCID(964784437U);
				}
				return PCID._ULSEvents;
			}
		}

		// Token: 0x17008D18 RID: 36120
		// (get) Token: 0x0601B78A RID: 112522 RVA: 0x009667CC File Offset: 0x009649CC
		public static PCID InvitationEmailSendingSuccess
		{
			get
			{
				if (PCID._InvitationEmailSendingSuccess == null)
				{
					PCID._InvitationEmailSendingSuccess = new PCID(924191376U);
				}
				return PCID._InvitationEmailSendingSuccess;
			}
		}

		// Token: 0x17008D19 RID: 36121
		// (get) Token: 0x0601B78B RID: 112523 RVA: 0x009667E9 File Offset: 0x009649E9
		public static PCID InvitationEmailSendingFailure
		{
			get
			{
				if (PCID._InvitationEmailSendingFailure == null)
				{
					PCID._InvitationEmailSendingFailure = new PCID(621015280U);
				}
				return PCID._InvitationEmailSendingFailure;
			}
		}

		// Token: 0x17008D1A RID: 36122
		// (get) Token: 0x0601B78C RID: 112524 RVA: 0x00966806 File Offset: 0x00964A06
		public static PCID ExternalUserLoginFailure
		{
			get
			{
				if (PCID._ExternalUserLoginFailure == null)
				{
					PCID._ExternalUserLoginFailure = new PCID(537668291U);
				}
				return PCID._ExternalUserLoginFailure;
			}
		}

		// Token: 0x17008D1B RID: 36123
		// (get) Token: 0x0601B78D RID: 112525 RVA: 0x00966823 File Offset: 0x00964A23
		public static PCID ExternalUserLoginAttempt
		{
			get
			{
				if (PCID._ExternalUserLoginAttempt == null)
				{
					PCID._ExternalUserLoginAttempt = new PCID(791315805U);
				}
				return PCID._ExternalUserLoginAttempt;
			}
		}

		// Token: 0x17008D1C RID: 36124
		// (get) Token: 0x0601B78E RID: 112526 RVA: 0x00966840 File Offset: 0x00964A40
		public static PCID InMemCacheHit_Rate
		{
			get
			{
				if (PCID._InMemCacheHit_Rate == null)
				{
					PCID._InMemCacheHit_Rate = new PCID(1833776136U);
				}
				return PCID._InMemCacheHit_Rate;
			}
		}

		// Token: 0x17008D1D RID: 36125
		// (get) Token: 0x0601B78F RID: 112527 RVA: 0x0096685D File Offset: 0x00964A5D
		public static PCID InMemCacheHitRatio_RawBase
		{
			get
			{
				if (PCID._InMemCacheHitRatio_RawBase == null)
				{
					PCID._InMemCacheHitRatio_RawBase = new PCID(2036178274U);
				}
				return PCID._InMemCacheHitRatio_RawBase;
			}
		}

		// Token: 0x17008D1E RID: 36126
		// (get) Token: 0x0601B790 RID: 112528 RVA: 0x0096687A File Offset: 0x00964A7A
		public static PCID InMemCacheHit_Ratio
		{
			get
			{
				if (PCID._InMemCacheHit_Ratio == null)
				{
					PCID._InMemCacheHit_Ratio = new PCID(286212138U);
				}
				return PCID._InMemCacheHit_Ratio;
			}
		}

		// Token: 0x17008D1F RID: 36127
		// (get) Token: 0x0601B791 RID: 112529 RVA: 0x00966897 File Offset: 0x00964A97
		public static PCID InMemCacheMiss_Rate
		{
			get
			{
				if (PCID._InMemCacheMiss_Rate == null)
				{
					PCID._InMemCacheMiss_Rate = new PCID(1829682505U);
				}
				return PCID._InMemCacheMiss_Rate;
			}
		}

		// Token: 0x17008D20 RID: 36128
		// (get) Token: 0x0601B792 RID: 112530 RVA: 0x009668B4 File Offset: 0x00964AB4
		public static PCID FileSysCacheHit_Rate
		{
			get
			{
				if (PCID._FileSysCacheHit_Rate == null)
				{
					PCID._FileSysCacheHit_Rate = new PCID(592246422U);
				}
				return PCID._FileSysCacheHit_Rate;
			}
		}

		// Token: 0x17008D21 RID: 36129
		// (get) Token: 0x0601B793 RID: 112531 RVA: 0x009668D1 File Offset: 0x00964AD1
		public static PCID FileSysCacheHitRatio_RawBase
		{
			get
			{
				if (PCID._FileSysCacheHitRatio_RawBase == null)
				{
					PCID._FileSysCacheHitRatio_RawBase = new PCID(412285666U);
				}
				return PCID._FileSysCacheHitRatio_RawBase;
			}
		}

		// Token: 0x17008D22 RID: 36130
		// (get) Token: 0x0601B794 RID: 112532 RVA: 0x009668EE File Offset: 0x00964AEE
		public static PCID FileSysCacheHit_Ratio
		{
			get
			{
				if (PCID._FileSysCacheHit_Ratio == null)
				{
					PCID._FileSysCacheHit_Ratio = new PCID(281935728U);
				}
				return PCID._FileSysCacheHit_Ratio;
			}
		}

		// Token: 0x17008D23 RID: 36131
		// (get) Token: 0x0601B795 RID: 112533 RVA: 0x0096690B File Offset: 0x00964B0B
		public static PCID FileSysCacheMiss_Rate
		{
			get
			{
				if (PCID._FileSysCacheMiss_Rate == null)
				{
					PCID._FileSysCacheMiss_Rate = new PCID(1825309203U);
				}
				return PCID._FileSysCacheMiss_Rate;
			}
		}

		// Token: 0x17008D24 RID: 36132
		// (get) Token: 0x0601B796 RID: 112534 RVA: 0x00966928 File Offset: 0x00964B28
		public static PCID FileSysCacheAverageReadTime_AverageBase
		{
			get
			{
				if (PCID._FileSysCacheAverageReadTime_AverageBase == null)
				{
					PCID._FileSysCacheAverageReadTime_AverageBase = new PCID(1685712878U);
				}
				return PCID._FileSysCacheAverageReadTime_AverageBase;
			}
		}

		// Token: 0x17008D25 RID: 36133
		// (get) Token: 0x0601B797 RID: 112535 RVA: 0x00966945 File Offset: 0x00964B45
		public static PCID FileSysCacheAverageReadTime_AverageTimer
		{
			get
			{
				if (PCID._FileSysCacheAverageReadTime_AverageTimer == null)
				{
					PCID._FileSysCacheAverageReadTime_AverageTimer = new PCID(1251673850U);
				}
				return PCID._FileSysCacheAverageReadTime_AverageTimer;
			}
		}

		// Token: 0x17008D26 RID: 36134
		// (get) Token: 0x0601B798 RID: 112536 RVA: 0x00966962 File Offset: 0x00964B62
		public static PCID FileSysCacheAverageWriteTime_AverageBase
		{
			get
			{
				if (PCID._FileSysCacheAverageWriteTime_AverageBase == null)
				{
					PCID._FileSysCacheAverageWriteTime_AverageBase = new PCID(1666884013U);
				}
				return PCID._FileSysCacheAverageWriteTime_AverageBase;
			}
		}

		// Token: 0x17008D27 RID: 36135
		// (get) Token: 0x0601B799 RID: 112537 RVA: 0x0096697F File Offset: 0x00964B7F
		public static PCID FileSysCacheWriteTime_AverageTimer
		{
			get
			{
				if (PCID._FileSysCacheWriteTime_AverageTimer == null)
				{
					PCID._FileSysCacheWriteTime_AverageTimer = new PCID(908830710U);
				}
				return PCID._FileSysCacheWriteTime_AverageTimer;
			}
		}

		// Token: 0x17008D28 RID: 36136
		// (get) Token: 0x0601B79A RID: 112538 RVA: 0x0096699C File Offset: 0x00964B9C
		public static PCID DBHit_Rate
		{
			get
			{
				if (PCID._DBHit_Rate == null)
				{
					PCID._DBHit_Rate = new PCID(1994832223U);
				}
				return PCID._DBHit_Rate;
			}
		}

		// Token: 0x17008D29 RID: 36137
		// (get) Token: 0x0601B79B RID: 112539 RVA: 0x009669B9 File Offset: 0x00964BB9
		public static PCID DBHitRatio_RawBase
		{
			get
			{
				if (PCID._DBHitRatio_RawBase == null)
				{
					PCID._DBHitRatio_RawBase = new PCID(293307515U);
				}
				return PCID._DBHitRatio_RawBase;
			}
		}

		// Token: 0x17008D2A RID: 36138
		// (get) Token: 0x0601B79C RID: 112540 RVA: 0x009669D6 File Offset: 0x00964BD6
		public static PCID DBHit_Ratio
		{
			get
			{
				if (PCID._DBHit_Ratio == null)
				{
					PCID._DBHit_Ratio = new PCID(1165855798U);
				}
				return PCID._DBHit_Ratio;
			}
		}

		// Token: 0x17008D2B RID: 36139
		// (get) Token: 0x0601B79D RID: 112541 RVA: 0x009669F3 File Offset: 0x00964BF3
		public static PCID DBAverageReadTime_AverageBase
		{
			get
			{
				if (PCID._DBAverageReadTime_AverageBase == null)
				{
					PCID._DBAverageReadTime_AverageBase = new PCID(115702652U);
				}
				return PCID._DBAverageReadTime_AverageBase;
			}
		}

		// Token: 0x17008D2C RID: 36140
		// (get) Token: 0x0601B79E RID: 112542 RVA: 0x00966A10 File Offset: 0x00964C10
		public static PCID DBAverageReadTime_AverageTimer
		{
			get
			{
				if (PCID._DBAverageReadTime_AverageTimer == null)
				{
					PCID._DBAverageReadTime_AverageTimer = new PCID(703608547U);
				}
				return PCID._DBAverageReadTime_AverageTimer;
			}
		}

		// Token: 0x17008D2D RID: 36141
		// (get) Token: 0x0601B79F RID: 112543 RVA: 0x00966A2D File Offset: 0x00964C2D
		public static PCID CacheHitsPerSecond
		{
			get
			{
				if (PCID._CacheHitsPerSecond == null)
				{
					PCID._CacheHitsPerSecond = new PCID(660286208U);
				}
				return PCID._CacheHitsPerSecond;
			}
		}

		// Token: 0x17008D2E RID: 36142
		// (get) Token: 0x0601B7A0 RID: 112544 RVA: 0x00966A4A File Offset: 0x00964C4A
		public static PCID CacheMissesPerSecond
		{
			get
			{
				if (PCID._CacheMissesPerSecond == null)
				{
					PCID._CacheMissesPerSecond = new PCID(1804250881U);
				}
				return PCID._CacheMissesPerSecond;
			}
		}

		// Token: 0x17008D2F RID: 36143
		// (get) Token: 0x0601B7A1 RID: 112545 RVA: 0x00966A67 File Offset: 0x00964C67
		public static PCID FindersPerSecond
		{
			get
			{
				if (PCID._FindersPerSecond == null)
				{
					PCID._FindersPerSecond = new PCID(75507682U);
				}
				return PCID._FindersPerSecond;
			}
		}

		// Token: 0x17008D30 RID: 36144
		// (get) Token: 0x0601B7A2 RID: 112546 RVA: 0x00966A84 File Offset: 0x00964C84
		public static PCID SpecificFindersPerSecond
		{
			get
			{
				if (PCID._SpecificFindersPerSecond == null)
				{
					PCID._SpecificFindersPerSecond = new PCID(1486018371U);
				}
				return PCID._SpecificFindersPerSecond;
			}
		}

		// Token: 0x17008D31 RID: 36145
		// (get) Token: 0x0601B7A3 RID: 112547 RVA: 0x00966AA1 File Offset: 0x00964CA1
		public static PCID GenericInvokersPerSecond
		{
			get
			{
				if (PCID._GenericInvokersPerSecond == null)
				{
					PCID._GenericInvokersPerSecond = new PCID(242792451U);
				}
				return PCID._GenericInvokersPerSecond;
			}
		}

		// Token: 0x17008D32 RID: 36146
		// (get) Token: 0x0601B7A4 RID: 112548 RVA: 0x00966ABE File Offset: 0x00964CBE
		public static PCID IdEnumeratorsPerSecond
		{
			get
			{
				if (PCID._IdEnumeratorsPerSecond == null)
				{
					PCID._IdEnumeratorsPerSecond = new PCID(1602560970U);
				}
				return PCID._IdEnumeratorsPerSecond;
			}
		}

		// Token: 0x17008D33 RID: 36147
		// (get) Token: 0x0601B7A5 RID: 112549 RVA: 0x00966ADB File Offset: 0x00964CDB
		public static PCID ScalarsPerSecond
		{
			get
			{
				if (PCID._ScalarsPerSecond == null)
				{
					PCID._ScalarsPerSecond = new PCID(1291985010U);
				}
				return PCID._ScalarsPerSecond;
			}
		}

		// Token: 0x17008D34 RID: 36148
		// (get) Token: 0x0601B7A6 RID: 112550 RVA: 0x00966AF8 File Offset: 0x00964CF8
		public static PCID AccessCheckersPerSecond
		{
			get
			{
				if (PCID._AccessCheckersPerSecond == null)
				{
					PCID._AccessCheckersPerSecond = new PCID(957882823U);
				}
				return PCID._AccessCheckersPerSecond;
			}
		}

		// Token: 0x17008D35 RID: 36149
		// (get) Token: 0x0601B7A7 RID: 112551 RVA: 0x00966B15 File Offset: 0x00964D15
		public static PCID CreatorsPerSecond
		{
			get
			{
				if (PCID._CreatorsPerSecond == null)
				{
					PCID._CreatorsPerSecond = new PCID(200385274U);
				}
				return PCID._CreatorsPerSecond;
			}
		}

		// Token: 0x17008D36 RID: 36150
		// (get) Token: 0x0601B7A8 RID: 112552 RVA: 0x00966B32 File Offset: 0x00964D32
		public static PCID UpdatersPerSecond
		{
			get
			{
				if (PCID._UpdatersPerSecond == null)
				{
					PCID._UpdatersPerSecond = new PCID(1902069442U);
				}
				return PCID._UpdatersPerSecond;
			}
		}

		// Token: 0x17008D37 RID: 36151
		// (get) Token: 0x0601B7A9 RID: 112553 RVA: 0x00966B4F File Offset: 0x00964D4F
		public static PCID DeletersPerSecond
		{
			get
			{
				if (PCID._DeletersPerSecond == null)
				{
					PCID._DeletersPerSecond = new PCID(1831783689U);
				}
				return PCID._DeletersPerSecond;
			}
		}

		// Token: 0x17008D38 RID: 36152
		// (get) Token: 0x0601B7AA RID: 112554 RVA: 0x00966B6C File Offset: 0x00964D6C
		public static PCID ChangedIdEnumeratorsPerSecond
		{
			get
			{
				if (PCID._ChangedIdEnumeratorsPerSecond == null)
				{
					PCID._ChangedIdEnumeratorsPerSecond = new PCID(606507726U);
				}
				return PCID._ChangedIdEnumeratorsPerSecond;
			}
		}

		// Token: 0x17008D39 RID: 36153
		// (get) Token: 0x0601B7AB RID: 112555 RVA: 0x00966B89 File Offset: 0x00964D89
		public static PCID DeletedIdEnumeratorsPerSecond
		{
			get
			{
				if (PCID._DeletedIdEnumeratorsPerSecond == null)
				{
					PCID._DeletedIdEnumeratorsPerSecond = new PCID(38632913U);
				}
				return PCID._DeletedIdEnumeratorsPerSecond;
			}
		}

		// Token: 0x17008D3A RID: 36154
		// (get) Token: 0x0601B7AC RID: 112556 RVA: 0x00966BA6 File Offset: 0x00964DA6
		public static PCID AssociationNavigatorsPerSecond
		{
			get
			{
				if (PCID._AssociationNavigatorsPerSecond == null)
				{
					PCID._AssociationNavigatorsPerSecond = new PCID(771984812U);
				}
				return PCID._AssociationNavigatorsPerSecond;
			}
		}

		// Token: 0x17008D3B RID: 36155
		// (get) Token: 0x0601B7AD RID: 112557 RVA: 0x00966BC3 File Offset: 0x00964DC3
		public static PCID AssociatorsPerSecond
		{
			get
			{
				if (PCID._AssociatorsPerSecond == null)
				{
					PCID._AssociatorsPerSecond = new PCID(1937846468U);
				}
				return PCID._AssociatorsPerSecond;
			}
		}

		// Token: 0x17008D3C RID: 36156
		// (get) Token: 0x0601B7AE RID: 112558 RVA: 0x00966BE0 File Offset: 0x00964DE0
		public static PCID DisassociatorsPerSecond
		{
			get
			{
				if (PCID._DisassociatorsPerSecond == null)
				{
					PCID._DisassociatorsPerSecond = new PCID(1806486009U);
				}
				return PCID._DisassociatorsPerSecond;
			}
		}

		// Token: 0x17008D3D RID: 36157
		// (get) Token: 0x0601B7AF RID: 112559 RVA: 0x00966BFD File Offset: 0x00964DFD
		public static PCID StreamAccessorsPerSecond
		{
			get
			{
				if (PCID._StreamAccessorsPerSecond == null)
				{
					PCID._StreamAccessorsPerSecond = new PCID(104514764U);
				}
				return PCID._StreamAccessorsPerSecond;
			}
		}

		// Token: 0x17008D3E RID: 36158
		// (get) Token: 0x0601B7B0 RID: 112560 RVA: 0x00966C1A File Offset: 0x00964E1A
		public static PCID BinarySecurityDescriptorAccessorsPerSecond
		{
			get
			{
				if (PCID._BinarySecurityDescriptorAccessorsPerSecond == null)
				{
					PCID._BinarySecurityDescriptorAccessorsPerSecond = new PCID(581374769U);
				}
				return PCID._BinarySecurityDescriptorAccessorsPerSecond;
			}
		}

		// Token: 0x17008D3F RID: 36159
		// (get) Token: 0x0601B7B1 RID: 112561 RVA: 0x00966C37 File Offset: 0x00964E37
		public static PCID BulkSpecificFindersPerSecond
		{
			get
			{
				if (PCID._BulkSpecificFindersPerSecond == null)
				{
					PCID._BulkSpecificFindersPerSecond = new PCID(1458245437U);
				}
				return PCID._BulkSpecificFindersPerSecond;
			}
		}

		// Token: 0x17008D40 RID: 36160
		// (get) Token: 0x0601B7B2 RID: 112562 RVA: 0x00966C54 File Offset: 0x00964E54
		public static PCID BulkAssociatedIdEnumeratorsPerSecond
		{
			get
			{
				if (PCID._BulkAssociatedIdEnumeratorsPerSecond == null)
				{
					PCID._BulkAssociatedIdEnumeratorsPerSecond = new PCID(814569143U);
				}
				return PCID._BulkAssociatedIdEnumeratorsPerSecond;
			}
		}

		// Token: 0x17008D41 RID: 36161
		// (get) Token: 0x0601B7B3 RID: 112563 RVA: 0x00966C71 File Offset: 0x00964E71
		public static PCID BulkAssociationNavigatorsPerSecond
		{
			get
			{
				if (PCID._BulkAssociationNavigatorsPerSecond == null)
				{
					PCID._BulkAssociationNavigatorsPerSecond = new PCID(672312640U);
				}
				return PCID._BulkAssociationNavigatorsPerSecond;
			}
		}

		// Token: 0x17008D42 RID: 36162
		// (get) Token: 0x0601B7B4 RID: 112564 RVA: 0x00966C8E File Offset: 0x00964E8E
		public static PCID BulkIdEnumeratorsPerSecond
		{
			get
			{
				if (PCID._BulkIdEnumeratorsPerSecond == null)
				{
					PCID._BulkIdEnumeratorsPerSecond = new PCID(115813783U);
				}
				return PCID._BulkIdEnumeratorsPerSecond;
			}
		}

		// Token: 0x17008D43 RID: 36163
		// (get) Token: 0x0601B7B5 RID: 112565 RVA: 0x00966CAB File Offset: 0x00964EAB
		public static PCID TotalCallsPerSecond
		{
			get
			{
				if (PCID._TotalCallsPerSecond == null)
				{
					PCID._TotalCallsPerSecond = new PCID(49984307U);
				}
				return PCID._TotalCallsPerSecond;
			}
		}

		// Token: 0x17008D44 RID: 36164
		// (get) Token: 0x0601B7B6 RID: 112566 RVA: 0x00966CC8 File Offset: 0x00964EC8
		public static PCID OnlineFailures
		{
			get
			{
				if (PCID._OnlineFailures == null)
				{
					PCID._OnlineFailures = new PCID(331355569U);
				}
				return PCID._OnlineFailures;
			}
		}

		// Token: 0x04014C28 RID: 85032
		private static PCID _MssGathererStatusSuccess;

		// Token: 0x04014C29 RID: 85033
		private static PCID _MssGathererStatusSuccessPerSec;

		// Token: 0x04014C2A RID: 85034
		private static PCID _MssGathererStatusError;

		// Token: 0x04014C2B RID: 85035
		private static PCID _MssGathererStatusErrorPerSec;

		// Token: 0x04014C2C RID: 85036
		private static PCID _MssGathererTransactionsProcessed;

		// Token: 0x04014C2D RID: 85037
		private static PCID _MssGathererTransactionsProcessedPerSec;

		// Token: 0x04014C2E RID: 85038
		private static PCID _MssGathererDeletes;

		// Token: 0x04014C2F RID: 85039
		private static PCID _MssGathererNotModified;

		// Token: 0x04014C30 RID: 85040
		private static PCID _MssGathererSecurityOnly;

		// Token: 0x04014C31 RID: 85041
		private static PCID _MssGathererSecurityOnlyError;

		// Token: 0x04014C32 RID: 85042
		private static PCID _MssGathererDocumentsNoIndex;

		// Token: 0x04014C33 RID: 85043
		private static PCID _MssGathererInProgress;

		// Token: 0x04014C34 RID: 85044
		private static PCID _MssGathererDelayed;

		// Token: 0x04014C35 RID: 85045
		private static PCID _MssGathererQueueLength;

		// Token: 0x04014C36 RID: 85046
		private static PCID _MssGathererCompleteTransactions;

		// Token: 0x04014C37 RID: 85047
		private static PCID _MssGathererTransactionsStarted;

		// Token: 0x04014C38 RID: 85048
		private static PCID _MssGathererTransactionsBeingFiltered;

		// Token: 0x04014C39 RID: 85049
		private static PCID _MssGathererInLockedQueue;

		// Token: 0x04014C3A RID: 85050
		private static PCID _MssGathererChangesAddModify;

		// Token: 0x04014C3B RID: 85051
		private static PCID _MssGathererChangesDelete;

		// Token: 0x04014C3C RID: 85052
		private static PCID _MssGathererChangesMoveRename;

		// Token: 0x04014C3D RID: 85053
		private static PCID _MssGathererChangesSecurityOnly;

		// Token: 0x04014C3E RID: 85054
		private static PCID _MssGathererCrawlsInProgress;

		// Token: 0x04014C3F RID: 85055
		private static PCID _MssGathererIncrementalCrawls;

		// Token: 0x04014C40 RID: 85056
		private static PCID _MssGathererPaused;

		// Token: 0x04014C41 RID: 85057
		private static PCID _MssGathererRecoveryInProgress;

		// Token: 0x04014C42 RID: 85058
		private static PCID _MssGathererLocked;

		// Token: 0x04014C43 RID: 85059
		private static PCID _MssGathererMasterFlag;

		// Token: 0x04014C44 RID: 85060
		private static PCID _MssGathererRetries;

		// Token: 0x04014C45 RID: 85061
		private static PCID _MssGathererRetriesPerSec;

		// Token: 0x04014C46 RID: 85062
		private static PCID _MssGathererLinksIncoming;

		// Token: 0x04014C47 RID: 85063
		private static PCID _MssGathererLinksProcessed2;

		// Token: 0x04014C48 RID: 85064
		private static PCID _MssGathererLinksDiscovered;

		// Token: 0x04014C49 RID: 85065
		private static PCID _MssGathererDocumentsProcessed1;

		// Token: 0x04014C4A RID: 85066
		private static PCID _MssGathererDocumentsProcessed2;

		// Token: 0x04014C4B RID: 85067
		private static PCID _AdditionalCounter35;

		// Token: 0x04014C4C RID: 85068
		private static PCID _AdditionalCounter36;

		// Token: 0x04014C4D RID: 85069
		private static PCID _AdditionalCounter37;

		// Token: 0x04014C4E RID: 85070
		private static PCID _AdditionalCounter38;

		// Token: 0x04014C4F RID: 85071
		private static PCID _AdditionalCounter39;

		// Token: 0x04014C50 RID: 85072
		private static PCID _AdditionalCounter40;

		// Token: 0x04014C51 RID: 85073
		private static PCID _MssGathererServiceAdminSources;

		// Token: 0x04014C52 RID: 85074
		private static PCID _MssGathererServiceHeartBeats;

		// Token: 0x04014C53 RID: 85075
		private static PCID _MssGathererServicePerformanceLevel;

		// Token: 0x04014C54 RID: 85076
		private static PCID _MssGathererServiceFilterObjects;

		// Token: 0x04014C55 RID: 85077
		private static PCID _MssGathererServiceRobotThreads;

		// Token: 0x04014C56 RID: 85078
		private static PCID _MssGathererServiceIdleThreads;

		// Token: 0x04014C57 RID: 85079
		private static PCID _MssGathererServiceThreadsAccessingNetwork;

		// Token: 0x04014C58 RID: 85080
		private static PCID _MssGathererServiceThreadsInPluggins;

		// Token: 0x04014C59 RID: 85081
		private static PCID _MssGathererServiceThreadsCommit;

		// Token: 0x04014C5A RID: 85082
		private static PCID _MssGathererServiceThreadsFlush;

		// Token: 0x04014C5B RID: 85083
		private static PCID _MssGathererServiceThreadsLoadTransactions;

		// Token: 0x04014C5C RID: 85084
		private static PCID _MssGathererServiceTransactionsCached;

		// Token: 0x04014C5D RID: 85085
		private static PCID _MssGathererServiceTransactionsDelayed;

		// Token: 0x04014C5E RID: 85086
		private static PCID _MssGathererServiceFilterProcessesCreated;

		// Token: 0x04014C5F RID: 85087
		private static PCID _MssGathererServiceFilterProcessesCreatedPrimary;

		// Token: 0x04014C60 RID: 85088
		private static PCID _MssGathererServiceFilterProcessesCreatedSecondary;

		// Token: 0x04014C61 RID: 85089
		private static PCID _MssGathererServiceFilterProcessesCreatedDedicated;

		// Token: 0x04014C62 RID: 85090
		private static PCID _MssGathererServiceFilterProcessesCreatedDedicatedSecondary;

		// Token: 0x04014C63 RID: 85091
		private static PCID _MssGathererServiceFilterProcessesActive;

		// Token: 0x04014C64 RID: 85092
		private static PCID _MssGathererServiceFilterProcessesActivePrimary;

		// Token: 0x04014C65 RID: 85093
		private static PCID _MssGathererServiceFilterProcessesActiveSecondary;

		// Token: 0x04014C66 RID: 85094
		private static PCID _MssGathererServiceFilterProcessesActiveDedicated;

		// Token: 0x04014C67 RID: 85095
		private static PCID _MssGathererServiceFilterProcessesActiveDedicatedSecondary;

		// Token: 0x04014C68 RID: 85096
		private static PCID _MssGathererServiceFilterProcessesTerminated1;

		// Token: 0x04014C69 RID: 85097
		private static PCID _MssGathererServiceFilterProcessesTerminatedPrimary1;

		// Token: 0x04014C6A RID: 85098
		private static PCID _MssGathererServiceFilterProcessesTerminatedSecondary1;

		// Token: 0x04014C6B RID: 85099
		private static PCID _MssGathererServiceFilterProcessesTerminatedDedicated1;

		// Token: 0x04014C6C RID: 85100
		private static PCID _MssGathererServiceFilterProcessesTerminatedDedicatedSecondary1;

		// Token: 0x04014C6D RID: 85101
		private static PCID _MssGathererServiceFilterProcessesTerminated2;

		// Token: 0x04014C6E RID: 85102
		private static PCID _MssGathererServiceFilterProcessesTerminatedPrimary2;

		// Token: 0x04014C6F RID: 85103
		private static PCID _MssGathererServiceFilterProcessesTerminatedSecondary2;

		// Token: 0x04014C70 RID: 85104
		private static PCID _MssGathererServiceFilterProcessesTerminatedDedicated2;

		// Token: 0x04014C71 RID: 85105
		private static PCID _MssGathererServiceFilterProcessesTerminatedDedicatedSecondary2;

		// Token: 0x04014C72 RID: 85106
		private static PCID _MssGathererServiceServerObjects;

		// Token: 0x04014C73 RID: 85107
		private static PCID _MssGathererServiceServerObjectsCreated;

		// Token: 0x04014C74 RID: 85108
		private static PCID _MssGathererServiceDocumentsFiltered;

		// Token: 0x04014C75 RID: 85109
		private static PCID _MssGathererServiceDocumentsFilteredPerSec;

		// Token: 0x04014C76 RID: 85110
		private static PCID _MssGathererServiceFilteredSuccess;

		// Token: 0x04014C77 RID: 85111
		private static PCID _MssGathererServiceFilteredSuccessPerSec;

		// Token: 0x04014C78 RID: 85112
		private static PCID _MssGathererServiceTotalRobotsRequests;

		// Token: 0x04014C79 RID: 85113
		private static PCID _MssGathererServiceTimeouts;

		// Token: 0x04014C7A RID: 85114
		private static PCID _MssGathererServiceServersCurrentlyUnavailable;

		// Token: 0x04014C7B RID: 85115
		private static PCID _MssGathererServiceServersUnavailable;

		// Token: 0x04014C7C RID: 85116
		private static PCID _MssGathererServiceThreadsExecutingRequests;

		// Token: 0x04014C7D RID: 85117
		private static PCID _MssGathererServiceRequestsBytesGET;

		// Token: 0x04014C7E RID: 85118
		private static PCID _MssGathererServiceThreadsWaitingPipe;

		// Token: 0x04014C7F RID: 85119
		private static PCID _MssGathererServiceRequestsBytesPOST;

		// Token: 0x04014C80 RID: 85120
		private static PCID _MssGathererServiceRequestsBytesTotal;

		// Token: 0x04014C81 RID: 85121
		private static PCID _MssGathererServiceRequestsBytesTotalPerSec;

		// Token: 0x04014C82 RID: 85122
		private static PCID _MssGathererServiceRequestsGET;

		// Token: 0x04014C83 RID: 85123
		private static PCID _MssGathererServiceRequestsPOST;

		// Token: 0x04014C84 RID: 85124
		private static PCID _MssGathererServiceRequestsTotal;

		// Token: 0x04014C85 RID: 85125
		private static PCID _MssGathererServiceRequestsTotalPerSec;

		// Token: 0x04014C86 RID: 85126
		private static PCID _MssGathererServiceRequestsTimeGET;

		// Token: 0x04014C87 RID: 85127
		private static PCID _MssGathererServiceRequestsTimePOST;

		// Token: 0x04014C88 RID: 85128
		private static PCID _MssGathererServiceRequestsTimeTotal;

		// Token: 0x04014C89 RID: 85129
		private static PCID _MssGathererServiceRequestsTimeTotalAvg;

		// Token: 0x04014C8A RID: 85130
		private static PCID _AdditionalCounter53;

		// Token: 0x04014C8B RID: 85131
		private static PCID _AdditionalCounter54;

		// Token: 0x04014C8C RID: 85132
		private static PCID _AdditionalCounter55;

		// Token: 0x04014C8D RID: 85133
		private static PCID _MssGathererServiceGlobalCacheScopes;

		// Token: 0x04014C8E RID: 85134
		private static PCID _MssGathererServiceGlobalCacheSiteCollections;

		// Token: 0x04014C8F RID: 85135
		private static PCID _MssGathererServiceGlobalCacheSites;

		// Token: 0x04014C90 RID: 85136
		private static PCID _MssGathererServiceGlobalCacheLists;

		// Token: 0x04014C91 RID: 85137
		private static PCID _MssGathererServiceGlobalCacheObjects;

		// Token: 0x04014C92 RID: 85138
		private static PCID _MssGathererServiceGlobalCacheSize;

		// Token: 0x04014C93 RID: 85139
		private static PCID _MssGathererServiceGlobalCacheHits;

		// Token: 0x04014C94 RID: 85140
		private static PCID _MssGathererServiceGlobalCacheMisses;

		// Token: 0x04014C95 RID: 85141
		private static PCID _MssGathererServiceNumObjectCaches;

		// Token: 0x04014C96 RID: 85142
		private static PCID _MssGathererServiceOneNoteSectionsTotal;

		// Token: 0x04014C97 RID: 85143
		private static PCID _MssGathererServiceOneNotePagesTotal;

		// Token: 0x04014C98 RID: 85144
		private static PCID _MssGathererServiceOneNotePageListItemXMLHits;

		// Token: 0x04014C99 RID: 85145
		private static PCID _MssGathererServiceOneNotePageListItemXMLMisses;

		// Token: 0x04014C9A RID: 85146
		private static PCID _MssGathererServiceOneNotePageDataHits;

		// Token: 0x04014C9B RID: 85147
		private static PCID _MssGathererServiceOneNotePageDataMisses;

		// Token: 0x04014C9C RID: 85148
		private static PCID _MssGathererServiceOneNotePageDataMissesDouble;

		// Token: 0x04014C9D RID: 85149
		private static PCID _MssGathererLinksProcessed;

		// Token: 0x04014C9E RID: 85150
		private static PCID _MssGathererLinksWaiting;

		// Token: 0x04014C9F RID: 85151
		private static PCID _MssGathererDocumentsInCrawlQueue;

		// Token: 0x04014CA0 RID: 85152
		private static PCID _MssGathererDocumentsInHistory;

		// Token: 0x04014CA1 RID: 85153
		private static PCID _MssGathererDatabaseSize;

		// Token: 0x04014CA2 RID: 85154
		private static PCID _MssGathererLinksTasks;

		// Token: 0x04014CA3 RID: 85155
		private static PCID _AdditionalCounter68;

		// Token: 0x04014CA4 RID: 85156
		private static PCID _AdditionalCounter69;

		// Token: 0x04014CA5 RID: 85157
		private static PCID _AdditionalCounter70;

		// Token: 0x04014CA6 RID: 85158
		private static PCID _AdditionalCounter71;

		// Token: 0x04014CA7 RID: 85159
		private static PCID _AdditionalCounter72;

		// Token: 0x04014CA8 RID: 85160
		private static PCID _AdditionalCounter73;

		// Token: 0x04014CA9 RID: 85161
		private static PCID _AdditionalCounter74;

		// Token: 0x04014CAA RID: 85162
		private static PCID _AdditionalCounter75;

		// Token: 0x04014CAB RID: 85163
		private static PCID _MssContentPIAvgBatchDocumentCount;

		// Token: 0x04014CAC RID: 85164
		private static PCID _MssContentPIAvgBatchDocumentCount_recent;

		// Token: 0x04014CAD RID: 85165
		private static PCID _MssContentPIAvgBatchSize;

		// Token: 0x04014CAE RID: 85166
		private static PCID _MssContentPIAvgBatchSize_recent;

		// Token: 0x04014CAF RID: 85167
		private static PCID _MssContentPIAvgCallbackTime;

		// Token: 0x04014CB0 RID: 85168
		private static PCID _MssContentPIAvgCallbackTime_recent;

		// Token: 0x04014CB1 RID: 85169
		private static PCID _MssContentPIAvgSubmitTime;

		// Token: 0x04014CB2 RID: 85170
		private static PCID _MssContentPIAvgSubmitTime_recent;

		// Token: 0x04014CB3 RID: 85171
		private static PCID _MssContentPIBatchesReadyByDocumentCount;

		// Token: 0x04014CB4 RID: 85172
		private static PCID _MssContentPIBatchesReadyBySize;

		// Token: 0x04014CB5 RID: 85173
		private static PCID _MssContentPIBatchesReadyByTimeout;

		// Token: 0x04014CB6 RID: 85174
		private static PCID _MssContentPIBatchesSingleDocument;

		// Token: 0x04014CB7 RID: 85175
		private static PCID _MssContentPICSSReconnects;

		// Token: 0x04014CB8 RID: 85176
		private static PCID _MssContentPICTSSessionRefresh;

		// Token: 0x04014CB9 RID: 85177
		private static PCID _MssContentPICTSSessionCreated;

		// Token: 0x04014CBA RID: 85178
		private static PCID _MssContentPICTSSessionClosed;

		// Token: 0x04014CBB RID: 85179
		private static PCID _MssContentPICTSSessionLost;

		// Token: 0x04014CBC RID: 85180
		private static PCID _MssContentPICTSSessionDocumentLost;

		// Token: 0x04014CBD RID: 85181
		private static PCID _MssContentPICTSSessionNoCallbacks;

		// Token: 0x04014CBE RID: 85182
		private static PCID _MssContentPIDocumentsFailedCallback;

		// Token: 0x04014CBF RID: 85183
		private static PCID _MssContentPIDocumentsFailedInSubmit;

		// Token: 0x04014CC0 RID: 85184
		private static PCID _MssContentPIDocumentsLost;

		// Token: 0x04014CC1 RID: 85185
		private static PCID _MssContentPIRetriesLostDocuments;

		// Token: 0x04014CC2 RID: 85186
		private static PCID _MssContentPIDocumentsRetriesAfterFailedSubmit;

		// Token: 0x04014CC3 RID: 85187
		private static PCID _MssContentPIDocumentsRetriesAfterTransientError;

		// Token: 0x04014CC4 RID: 85188
		private static PCID _MssContentPIItemsReady;

		// Token: 0x04014CC5 RID: 85189
		private static PCID _MssContentPIItemsSubmitted;

		// Token: 0x04014CC6 RID: 85190
		private static PCID _MssContentPIItemsDone;

		// Token: 0x04014CC7 RID: 85191
		private static PCID _MssContentPIItemsInPlugin;

		// Token: 0x04014CC8 RID: 85192
		private static PCID _MssContentPITimeoutExceptions;

		// Token: 0x04014CC9 RID: 85193
		private static PCID _MssContentPIMetadataBytes;

		// Token: 0x04014CCA RID: 85194
		private static PCID _MssContentPIDocumentBytes;

		// Token: 0x04014CCB RID: 85195
		private static PCID _MssAzurePIItemsReady;

		// Token: 0x04014CCC RID: 85196
		private static PCID _MssAzurePIItemsSubmitted;

		// Token: 0x04014CCD RID: 85197
		private static PCID _MssAzurePIItemsDone;

		// Token: 0x04014CCE RID: 85198
		private static PCID _MssAzurePIItemsRetried;

		// Token: 0x04014CCF RID: 85199
		private static PCID _MssAzurePIBatchesReadySize;

		// Token: 0x04014CD0 RID: 85200
		private static PCID _MssAzurePIBatchesReadyDocCount;

		// Token: 0x04014CD1 RID: 85201
		private static PCID _MssAzurePIBatchesReadyTimeout;

		// Token: 0x04014CD2 RID: 85202
		private static PCID _MssAzurePIBatchesRetried;

		// Token: 0x04014CD3 RID: 85203
		private static PCID _MssAzurePIBytesSent;

		// Token: 0x04014CD4 RID: 85204
		private static PCID _MssAzurePIItemsFailed;

		// Token: 0x04014CD5 RID: 85205
		private static PCID _MssAzurePIThreadsSubmitInProgress;

		// Token: 0x04014CD6 RID: 85206
		private static PCID _MssAzurePIBatchesDone;

		// Token: 0x04014CD7 RID: 85207
		private static PCID _MssAzurePIAverageBatchSubmitTime;

		// Token: 0x04014CD8 RID: 85208
		private static PCID _MssAzurePIAverageProcessingTime;

		// Token: 0x04014CD9 RID: 85209
		private static PCID _MssAzurePIAverageCheckStatusTime;

		// Token: 0x04014CDA RID: 85210
		private static PCID _MssAzurePIThreadsStatusInProgress;

		// Token: 0x04014CDB RID: 85211
		private static PCID _MssAzurePIItemsRequestStatus;

		// Token: 0x04014CDC RID: 85212
		private static PCID _MssAzurePIItemsReadyCC1;

		// Token: 0x04014CDD RID: 85213
		private static PCID _MssAzurePIItemsSubmittedCC1;

		// Token: 0x04014CDE RID: 85214
		private static PCID _MssAzurePIItemsDoneCC1;

		// Token: 0x04014CDF RID: 85215
		private static PCID _MssAzurePIAverageBatchSize;

		// Token: 0x04014CE0 RID: 85216
		private static PCID _MssAzurePIAverageBatchDocCount;

		// Token: 0x04014CE1 RID: 85217
		private static PCID _AdditionalCounter85;

		// Token: 0x04014CE2 RID: 85218
		private static PCID _AdditionalCounter86;

		// Token: 0x04014CE3 RID: 85219
		private static PCID _AdditionalCounter87;

		// Token: 0x04014CE4 RID: 85220
		private static PCID _AdditionalCounter88;

		// Token: 0x04014CE5 RID: 85221
		private static PCID _AdditionalCounter89;

		// Token: 0x04014CE6 RID: 85222
		private static PCID _AdditionalCounter90;

		// Token: 0x04014CE7 RID: 85223
		private static PCID _AdditionalCounter91;

		// Token: 0x04014CE8 RID: 85224
		private static PCID _AdditionalCounter92;

		// Token: 0x04014CE9 RID: 85225
		private static PCID _AdditionalCounter93;

		// Token: 0x04014CEA RID: 85226
		private static PCID _AdditionalCounter94;

		// Token: 0x04014CEB RID: 85227
		private static PCID _AdditionalCounter95;

		// Token: 0x04014CEC RID: 85228
		private static PCID _QueryLoadBalancerSuccesses;

		// Token: 0x04014CED RID: 85229
		private static PCID _QueryLoadBalancerErrors;

		// Token: 0x04014CEE RID: 85230
		private static PCID _QueryLoadBalancerTimeouts;

		// Token: 0x04014CEF RID: 85231
		private static PCID _QueryLoadBalancerRetries;

		// Token: 0x04014CF0 RID: 85232
		private static PCID _QueryDirectProbeFailures;

		// Token: 0x04014CF1 RID: 85233
		private static PCID _QueryDirectProbeTimeouts;

		// Token: 0x04014CF2 RID: 85234
		private static PCID _QueryDirectProbeLongTimeouts;

		// Token: 0x04014CF3 RID: 85235
		private static PCID _QueryDirectProbeAndExecuteFailures;

		// Token: 0x04014CF4 RID: 85236
		private static PCID _QueryDirectProbeLongTimeoutAndExecuteFailures;

		// Token: 0x04014CF5 RID: 85237
		private static PCID _QueryClientFailures;

		// Token: 0x04014CF6 RID: 85238
		private static PCID _QueryNetworkFailures;

		// Token: 0x04014CF7 RID: 85239
		private static PCID _QueryServerFailures;

		// Token: 0x04014CF8 RID: 85240
		private static PCID _QueryConsecutiveFailures;

		// Token: 0x04014CF9 RID: 85241
		private static PCID _QuerySlowChannelCreations;

		// Token: 0x04014CFA RID: 85242
		private static PCID _MssGathererDatabaseDocumentsDone;

		// Token: 0x04014CFB RID: 85243
		private static PCID _MssGathererDatabaseTransactionsInProgress;

		// Token: 0x04014CFC RID: 85244
		private static PCID _MssGathererDatabaseTransactionsCompleted;

		// Token: 0x04014CFD RID: 85245
		private static PCID _MssGathererDatabaseCountQueryCrawlDone;

		// Token: 0x04014CFE RID: 85246
		private static PCID _MssGathererDatabaseCountLoadTransactions;

		// Token: 0x04014CFF RID: 85247
		private static PCID _MssGathererDatabaseCountCommitTransactions;

		// Token: 0x04014D00 RID: 85248
		private static PCID _GlobalHeapSize_Count;

		// Token: 0x04014D01 RID: 85249
		private static PCID _NativeHeap_Count;

		// Token: 0x04014D02 RID: 85250
		private static PCID _ActiveHeap_Count;

		// Token: 0x04014D03 RID: 85251
		private static PCID _NativeHeapSize_Count;

		// Token: 0x04014D04 RID: 85252
		private static PCID _SPThread_Count;

		// Token: 0x04014D05 RID: 85253
		private static PCID _IncomingRate_Count;

		// Token: 0x04014D06 RID: 85254
		private static PCID _RejectRate_Count;

		// Token: 0x04014D07 RID: 85255
		private static PCID _CurrentRequest_Count;

		// Token: 0x04014D08 RID: 85256
		private static PCID _Response_Time;

		// Token: 0x04014D09 RID: 85257
		private static PCID _RespondedRate_Count;

		// Token: 0x04014D0A RID: 85258
		private static PCID _Execute_Sql_Count;

		// Token: 0x04014D0B RID: 85259
		private static PCID _Sql_Query_Time;

		// Token: 0x04014D0C RID: 85260
		private static PCID _ObjectCacheLive_Count;

		// Token: 0x04014D0D RID: 85261
		private static PCID _ObjectCacheLive_Size;

		// Token: 0x04014D0E RID: 85262
		private static PCID _ObjectCacheAlwaysLive_Count;

		// Token: 0x04014D0F RID: 85263
		private static PCID _ObjectCacheAlwaysLive_Size;

		// Token: 0x04014D10 RID: 85264
		private static PCID _ObjectCacheExpire_Count;

		// Token: 0x04014D11 RID: 85265
		private static PCID _ObjectCacheExpired_Size;

		// Token: 0x04014D12 RID: 85266
		private static PCID _ObjectCacheResurrected_Count;

		// Token: 0x04014D13 RID: 85267
		private static PCID _ObjectCacheHit_Count;

		// Token: 0x04014D14 RID: 85268
		private static PCID _ObjectCacheMiss_Count;

		// Token: 0x04014D15 RID: 85269
		private static PCID _ObjectCacheGC_Count;

		// Token: 0x04014D16 RID: 85270
		private static PCID _ObjectCacheGC_Size;

		// Token: 0x04014D17 RID: 85271
		private static PCID _ThrottledRequest_Count;

		// Token: 0x04014D18 RID: 85272
		private static PCID _Process_ID;

		// Token: 0x04014D19 RID: 85273
		private static PCID _TemplateCache_Size;

		// Token: 0x04014D1A RID: 85274
		private static PCID _TemplateCache_MaxSize;

		// Token: 0x04014D1B RID: 85275
		private static PCID _TemplateCacheXMLHit_Count;

		// Token: 0x04014D1C RID: 85276
		private static PCID _TemplateCacheXMLMiss_Count;

		// Token: 0x04014D1D RID: 85277
		private static PCID _TemplateCacheTotalHit_Count;

		// Token: 0x04014D1E RID: 85278
		private static PCID _TemplateCacheTotalMiss_Count;

		// Token: 0x04014D1F RID: 85279
		private static PCID _TemplateCacheScheduledTrim_Count;

		// Token: 0x04014D20 RID: 85280
		private static PCID _TemplateCacheLowMemoryTrim_Count;

		// Token: 0x04014D21 RID: 85281
		private static PCID _TemplateCacheRapidGrowthTrim_Count;

		// Token: 0x04014D22 RID: 85282
		private static PCID _TemplateCacheRecordsAdded_Count;

		// Token: 0x04014D23 RID: 85283
		private static PCID _TemplateCacheRecordsCurrent_Count;

		// Token: 0x04014D24 RID: 85284
		private static PCID _TemplateCacheRecordsEvicted_Count;

		// Token: 0x04014D25 RID: 85285
		private static PCID _TemplateCacheRecord_Age;

		// Token: 0x04014D26 RID: 85286
		private static PCID _HealthScore;

		// Token: 0x04014D27 RID: 85287
		private static PCID _RunningLocalEventReceivers_Count;

		// Token: 0x04014D28 RID: 85288
		private static PCID _RunningRemoteEventReceivers_Count;

		// Token: 0x04014D29 RID: 85289
		private static PCID _RequestUsage_Count;

		// Token: 0x04014D2A RID: 85290
		private static PCID _UserEngagementUsage_Count;

		// Token: 0x04014D2B RID: 85291
		private static PCID _AuditingEventRecord_Count;

		// Token: 0x04014D2C RID: 85292
		private static PCID _ConfigObjectFileCacheRead_Count;

		// Token: 0x04014D2D RID: 85293
		private static PCID _ConfigObjectMemoryCacheRead_Count;

		// Token: 0x04014D2E RID: 85294
		private static PCID _ConfigObjectDBRead_Count;

		// Token: 0x04014D2F RID: 85295
		private static PCID _ConfigCollectionFileCacheRead_Count;

		// Token: 0x04014D30 RID: 85296
		private static PCID _ConfigCollectionMemoryCacheRead_Count;

		// Token: 0x04014D31 RID: 85297
		private static PCID _ConfigCollectionDBRead_Count;

		// Token: 0x04014D32 RID: 85298
		private static PCID _ConfigNameFileCacheRead_Count;

		// Token: 0x04014D33 RID: 85299
		private static PCID _ConfigNameMemoryCacheRead_Count;

		// Token: 0x04014D34 RID: 85300
		private static PCID _ConfigNameDBRead_Count;

		// Token: 0x04014D35 RID: 85301
		private static PCID _ConfigObjectCacheClear_Count;

		// Token: 0x04014D36 RID: 85302
		private static PCID _ConfigCollectionCacheClear_Count;

		// Token: 0x04014D37 RID: 85303
		private static PCID _ConfigObjectMemoryUpdate_Count;

		// Token: 0x04014D38 RID: 85304
		private static PCID _ConfigObjectFileUpdate_Count;

		// Token: 0x04014D39 RID: 85305
		private static PCID _ConfigObjectDBUpdate_Count;

		// Token: 0x04014D3A RID: 85306
		private static PCID _ConfigCollectionMemoryUpdate_Count;

		// Token: 0x04014D3B RID: 85307
		private static PCID _ConfigCollectionFileUpdate_Count;

		// Token: 0x04014D3C RID: 85308
		private static PCID _ConfigNameMemoryUpdate_Count;

		// Token: 0x04014D3D RID: 85309
		private static PCID _ConfigTotalReadOperation_Count;

		// Token: 0x04014D3E RID: 85310
		private static PCID _ConfigTotalSLAReadOperation_Count;

		// Token: 0x04014D3F RID: 85311
		private static PCID _ConfigTotalWriteOperation_Count;

		// Token: 0x04014D40 RID: 85312
		private static PCID _ConfigTotalSLAWriteOperation_Count;

		// Token: 0x04014D41 RID: 85313
		private static PCID _ConfigObjectTotalDBRead_Count;

		// Token: 0x04014D42 RID: 85314
		private static PCID _ConfigCollectionTotalDBRead_Count;

		// Token: 0x04014D43 RID: 85315
		private static PCID _ConfigNameTotalDBRead_Count;

		// Token: 0x04014D44 RID: 85316
		private static PCID _ConfigObjectTotalDBUpdate_Count;

		// Token: 0x04014D45 RID: 85317
		private static PCID _ConfigDBAccess_Count;

		// Token: 0x04014D46 RID: 85318
		private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_Count;

		// Token: 0x04014D47 RID: 85319
		private static PCID _SPSiteCacheSiteIdLookupInMemCacheMiss_Count;

		// Token: 0x04014D48 RID: 85320
		private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_Count;

		// Token: 0x04014D49 RID: 85321
		private static PCID _SPSiteCacheSiteIdLookupFileSysCacheMiss_Count;

		// Token: 0x04014D4A RID: 85322
		private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_Count;

		// Token: 0x04014D4B RID: 85323
		private static PCID _SPSiteCacheSiteIdLookupDatabaseMiss_Count;

		// Token: 0x04014D4C RID: 85324
		private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_Count;

		// Token: 0x04014D4D RID: 85325
		private static PCID _SPSiteCacheWebAppIdLookupInMemCacheMiss_Count;

		// Token: 0x04014D4E RID: 85326
		private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_Count;

		// Token: 0x04014D4F RID: 85327
		private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count;

		// Token: 0x04014D50 RID: 85328
		private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_Count;

		// Token: 0x04014D51 RID: 85329
		private static PCID _SPSiteCacheWebAppIdLookupDatabaseMiss_Count;

		// Token: 0x04014D52 RID: 85330
		private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_Count;

		// Token: 0x04014D53 RID: 85331
		private static PCID _SPSiteCacheHNSCLookupInMemCacheMiss_Count;

		// Token: 0x04014D54 RID: 85332
		private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_Count;

		// Token: 0x04014D55 RID: 85333
		private static PCID _SPSiteCacheHNSCLookupFileSysCacheMiss_Count;

		// Token: 0x04014D56 RID: 85334
		private static PCID _SPSiteCacheHNSCLookupDatabaseHit_Count;

		// Token: 0x04014D57 RID: 85335
		private static PCID _SPSiteCacheHNSCLookupDatabaseMiss_Count;

		// Token: 0x04014D58 RID: 85336
		private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_PerSec;

		// Token: 0x04014D59 RID: 85337
		private static PCID _SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec;

		// Token: 0x04014D5A RID: 85338
		private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec;

		// Token: 0x04014D5B RID: 85339
		private static PCID _SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec;

		// Token: 0x04014D5C RID: 85340
		private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_PerSec;

		// Token: 0x04014D5D RID: 85341
		private static PCID _SPSiteCacheSiteIdLookupDatabaseMiss_PerSec;

		// Token: 0x04014D5E RID: 85342
		private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec;

		// Token: 0x04014D5F RID: 85343
		private static PCID _SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec;

		// Token: 0x04014D60 RID: 85344
		private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec;

		// Token: 0x04014D61 RID: 85345
		private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec;

		// Token: 0x04014D62 RID: 85346
		private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_PerSec;

		// Token: 0x04014D63 RID: 85347
		private static PCID _SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec;

		// Token: 0x04014D64 RID: 85348
		private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_PerSec;

		// Token: 0x04014D65 RID: 85349
		private static PCID _SPSiteCacheHNSCLookupInMemCacheMiss_PerSec;

		// Token: 0x04014D66 RID: 85350
		private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_PerSec;

		// Token: 0x04014D67 RID: 85351
		private static PCID _SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec;

		// Token: 0x04014D68 RID: 85352
		private static PCID _SPSiteCacheHNSCLookupDatabaseHit_PerSec;

		// Token: 0x04014D69 RID: 85353
		private static PCID _SPSiteCacheHNSCLookupDatabaseMiss_PerSec;

		// Token: 0x04014D6A RID: 85354
		private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase;

		// Token: 0x04014D6B RID: 85355
		private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase;

		// Token: 0x04014D6C RID: 85356
		private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_RatioBase;

		// Token: 0x04014D6D RID: 85357
		private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase;

		// Token: 0x04014D6E RID: 85358
		private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase;

		// Token: 0x04014D6F RID: 85359
		private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase;

		// Token: 0x04014D70 RID: 85360
		private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_RatioBase;

		// Token: 0x04014D71 RID: 85361
		private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase;

		// Token: 0x04014D72 RID: 85362
		private static PCID _SPSiteCacheHNSCLookupDatabaseHit_RatioBase;

		// Token: 0x04014D73 RID: 85363
		private static PCID _SPSiteCacheSiteIdLookupInMemCacheHit_Ratio;

		// Token: 0x04014D74 RID: 85364
		private static PCID _SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio;

		// Token: 0x04014D75 RID: 85365
		private static PCID _SPSiteCacheSiteIdLookupDatabaseHit_Ratio;

		// Token: 0x04014D76 RID: 85366
		private static PCID _SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio;

		// Token: 0x04014D77 RID: 85367
		private static PCID _SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio;

		// Token: 0x04014D78 RID: 85368
		private static PCID _SPSiteCacheWebAppIdLookupDatabaseHit_Ratio;

		// Token: 0x04014D79 RID: 85369
		private static PCID _SPSiteCacheHNSCLookupInMemCacheHit_Ratio;

		// Token: 0x04014D7A RID: 85370
		private static PCID _SPSiteCacheHNSCLookupFileSysCacheHit_Ratio;

		// Token: 0x04014D7B RID: 85371
		private static PCID _SPSiteCacheHNSCLookupDatabaseHit_Ratio;

		// Token: 0x04014D7C RID: 85372
		private static PCID _PersistedAuditEventCounts;

		// Token: 0x04014D7D RID: 85373
		private static PCID _AuditEventCountsByOperation;

		// Token: 0x04014D7E RID: 85374
		private static PCID _ProcessPoolRequestsQueued_Count;

		// Token: 0x04014D7F RID: 85375
		private static PCID _ProcessPoolRequestsActive_Count;

		// Token: 0x04014D80 RID: 85376
		private static PCID _ProcessPoolRequestsTimedoutTotal_Count;

		// Token: 0x04014D81 RID: 85377
		private static PCID _ProcessPoolRequestsTotal_Count;

		// Token: 0x04014D82 RID: 85378
		private static PCID _ProcessPoolRequestsPerSec_Count;

		// Token: 0x04014D83 RID: 85379
		private static PCID _ProcessPoolProcessesAvailable_Count;

		// Token: 0x04014D84 RID: 85380
		private static PCID _ProcessPoolProcessesStarting_Count;

		// Token: 0x04014D85 RID: 85381
		private static PCID _ProcessPoolProcessesStopping_Count;

		// Token: 0x04014D86 RID: 85382
		private static PCID _ProcessPoolProcessesAbandoned_Count;

		// Token: 0x04014D87 RID: 85383
		private static PCID _ProcessesStartedTotal_Count;

		// Token: 0x04014D88 RID: 85384
		private static PCID _DocConvQueue_Count;

		// Token: 0x04014D89 RID: 85385
		private static PCID _IncomingEmail_Rate;

		// Token: 0x04014D8A RID: 85386
		private static PCID _BSqmDatafilesReceived;

		// Token: 0x04014D8B RID: 85387
		private static PCID _BSqmDatafilesDiscarded;

		// Token: 0x04014D8C RID: 85388
		private static PCID _BSqmDatafilesOverwritten;

		// Token: 0x04014D8D RID: 85389
		private static PCID _BSqmDatafilesReceivedRate;

		// Token: 0x04014D8E RID: 85390
		private static PCID _BSqmDatafilesDiscardedRate;

		// Token: 0x04014D8F RID: 85391
		private static PCID _BSqmDatafilesOverwrittenRate;

		// Token: 0x04014D90 RID: 85392
		private static PCID _Cache_Total_Read_Requests;

		// Token: 0x04014D91 RID: 85393
		private static PCID _Cache_Read_Requests_Per_Sec;

		// Token: 0x04014D92 RID: 85394
		private static PCID _Cache_Hit_Ratio_Raw_Base;

		// Token: 0x04014D93 RID: 85395
		private static PCID _Cache_Hit_Ratio;

		// Token: 0x04014D94 RID: 85396
		private static PCID _Cache_Total_Write_Requests;

		// Token: 0x04014D95 RID: 85397
		private static PCID _Cache_Write_Requests_Per_Sec;

		// Token: 0x04014D96 RID: 85398
		private static PCID _Cache_Data_Trnsfr_Per_Sec;

		// Token: 0x04014D97 RID: 85399
		private static PCID _Cache_Miss_Count;

		// Token: 0x04014D98 RID: 85400
		private static PCID _Cachel_Hit_Count;

		// Token: 0x04014D99 RID: 85401
		private static PCID _SiteFeatures;

		// Token: 0x04014D9A RID: 85402
		private static PCID _SiteCollectionFeatures;

		// Token: 0x04014D9B RID: 85403
		private static PCID _Lists;

		// Token: 0x04014D9C RID: 85404
		private static PCID _Modules;

		// Token: 0x04014D9D RID: 85405
		private static PCID _IssueOAuthS2SApplicationOnlyToken;

		// Token: 0x04014D9E RID: 85406
		private static PCID _IssueOAuthS2SApplicationOnlyTokenErrors;

		// Token: 0x04014D9F RID: 85407
		private static PCID _IssueOAuthS2SApplicationOnlyTokenLatency;

		// Token: 0x04014DA0 RID: 85408
		private static PCID _IssueOAuthS2SUserDelegationToken;

		// Token: 0x04014DA1 RID: 85409
		private static PCID _IssueOAuthS2SUserDelegationTokenErrors;

		// Token: 0x04014DA2 RID: 85410
		private static PCID _IssueOAuthS2SUserDelegationTokenLatency;

		// Token: 0x04014DA3 RID: 85411
		private static PCID _IssueLoopbackToken;

		// Token: 0x04014DA4 RID: 85412
		private static PCID _IssueLoopbackTokenErrors;

		// Token: 0x04014DA5 RID: 85413
		private static PCID _IssueLoopbackTokenLatency;

		// Token: 0x04014DA6 RID: 85414
		private static PCID _GetAuthenticatorToken;

		// Token: 0x04014DA7 RID: 85415
		private static PCID _GetAuthenticatorTokenErrors;

		// Token: 0x04014DA8 RID: 85416
		private static PCID _GetAuthenticatorTokenLatency;

		// Token: 0x04014DA9 RID: 85417
		private static PCID _RequestSelfIssuedToken;

		// Token: 0x04014DAA RID: 85418
		private static PCID _RequestSelfIssuedTokenErrors;

		// Token: 0x04014DAB RID: 85419
		private static PCID _RequestSelfIssuedTokenLatency;

		// Token: 0x04014DAC RID: 85420
		private static PCID _RequestExternalS2SToken;

		// Token: 0x04014DAD RID: 85421
		private static PCID _RequestExternalS2STokenErrors;

		// Token: 0x04014DAE RID: 85422
		private static PCID _RequestExternalS2STokenLatency;

		// Token: 0x04014DAF RID: 85423
		private static PCID _SerializeOAuthS2SCredentials;

		// Token: 0x04014DB0 RID: 85424
		private static PCID _SerializeOAuthS2SCredentialsErrors;

		// Token: 0x04014DB1 RID: 85425
		private static PCID _SerializeOAuthS2SCredentialsLatency;

		// Token: 0x04014DB2 RID: 85426
		private static PCID _DeserializeOAuthS2SCredentials;

		// Token: 0x04014DB3 RID: 85427
		private static PCID _DeserializeOAuthS2SCredentialsErrors;

		// Token: 0x04014DB4 RID: 85428
		private static PCID _DeserializeOAuthS2SCredentialsLatency;

		// Token: 0x04014DB5 RID: 85429
		private static PCID _Marketplace_Outgoing_Hit_Count;

		// Token: 0x04014DB6 RID: 85430
		private static PCID _S2S_Incoming_Hit_Count;

		// Token: 0x04014DB7 RID: 85431
		private static PCID _Marketplace_Outgoing_Exceeding_Hit_Count;

		// Token: 0x04014DB8 RID: 85432
		private static PCID _S2S_Incoming_Exceeding_Hit_Count;

		// Token: 0x04014DB9 RID: 85433
		private static PCID _Marketplace_Incoming_Hit_Count;

		// Token: 0x04014DBA RID: 85434
		private static PCID _Marketplace_Incoming_Exceeding_Hit_Count;

		// Token: 0x04014DBB RID: 85435
		private static PCID _Loopback_Incoming_Hit_Count;

		// Token: 0x04014DBC RID: 85436
		private static PCID _Loopback_Incoming_Exceeding_Hit_Count;

		// Token: 0x04014DBD RID: 85437
		private static PCID _S2S_Incoming_RPS;

		// Token: 0x04014DBE RID: 85438
		private static PCID _S2S_Incoming_Avg_Latency;

		// Token: 0x04014DBF RID: 85439
		private static PCID _Marketplace_Incoming_RPS;

		// Token: 0x04014DC0 RID: 85440
		private static PCID _Marketplace_Incoming_Avg_Latency;

		// Token: 0x04014DC1 RID: 85441
		private static PCID _Loopback_Incoming_RPS;

		// Token: 0x04014DC2 RID: 85442
		private static PCID _Loopback_Incoming_Avg_Latency;

		// Token: 0x04014DC3 RID: 85443
		private static PCID _Marketplace_Outgoing_RPS;

		// Token: 0x04014DC4 RID: 85444
		private static PCID _Marketplace_Outgoing_Avg_Latency;

		// Token: 0x04014DC5 RID: 85445
		private static PCID _OAuth2TokenIssueCount;

		// Token: 0x04014DC6 RID: 85446
		private static PCID _OAuth2TokenIssueErrors;

		// Token: 0x04014DC7 RID: 85447
		private static PCID _OAuth2TokenIssueLatency;

		// Token: 0x04014DC8 RID: 85448
		private static PCID _Bootstrap_Offline_Count;

		// Token: 0x04014DC9 RID: 85449
		private static PCID _Bootstrap_Offline_Duration;

		// Token: 0x04014DCA RID: 85450
		private static PCID _Bootstrap_Online_Count;

		// Token: 0x04014DCB RID: 85451
		private static PCID _Bootstrap_Online_Duration;

		// Token: 0x04014DCC RID: 85452
		private static PCID _Encryption_Count;

		// Token: 0x04014DCD RID: 85453
		private static PCID _Encryption_Duration;

		// Token: 0x04014DCE RID: 85454
		private static PCID _Decryption_Count;

		// Token: 0x04014DCF RID: 85455
		private static PCID _Decryption_Duration;

		// Token: 0x04014DD0 RID: 85456
		private static PCID _GetTemplateList_Online_Count;

		// Token: 0x04014DD1 RID: 85457
		private static PCID _GetTemplateList_Online_Duration;

		// Token: 0x04014DD2 RID: 85458
		private static PCID _ConnectionsCurrent;

		// Token: 0x04014DD3 RID: 85459
		private static PCID _ConnectionsReusedPerSec;

		// Token: 0x04014DD4 RID: 85460
		private static PCID _RoutedRequestsPerSec;

		// Token: 0x04014DD5 RID: 85461
		private static PCID _ThrottledRequestsPerSec;

		// Token: 0x04014DD6 RID: 85462
		private static PCID _FailedRequestsPerSec;

		// Token: 0x04014DD7 RID: 85463
		private static PCID _AverageProcessingTime;

		// Token: 0x04014DD8 RID: 85464
		private static PCID _LastPingLatency;

		// Token: 0x04014DD9 RID: 85465
		private static PCID _ConnectionEndpointsCurrent;

		// Token: 0x04014DDA RID: 85466
		private static PCID _RoutedRequestsCurrent;

		// Token: 0x04014DDB RID: 85467
		private static PCID _SPListItemUpdateStart;

		// Token: 0x04014DDC RID: 85468
		private static PCID _SPListItemUpdateSuccess;

		// Token: 0x04014DDD RID: 85469
		private static PCID _SPListUpdateStart;

		// Token: 0x04014DDE RID: 85470
		private static PCID _SPListUpdateSuccess;

		// Token: 0x04014DDF RID: 85471
		private static PCID _SingleFileUploadStart;

		// Token: 0x04014DE0 RID: 85472
		private static PCID _SingleFileUploadSuccess;

		// Token: 0x04014DE1 RID: 85473
		private static PCID _MultipleFileUploadStart;

		// Token: 0x04014DE2 RID: 85474
		private static PCID _MultipleFileUploadSuccess;

		// Token: 0x04014DE3 RID: 85475
		private static PCID _SPAppsIMFileUploadStart;

		// Token: 0x04014DE4 RID: 85476
		private static PCID _SPAppsIMFileUploadSuccess;

		// Token: 0x04014DE5 RID: 85477
		private static PCID _PutBlobsFail;

		// Token: 0x04014DE6 RID: 85478
		private static PCID _PutBlobsSuccess;

		// Token: 0x04014DE7 RID: 85479
		private static PCID _SPAppTaskUsercodeSolutionDeploymentSuccesses;

		// Token: 0x04014DE8 RID: 85480
		private static PCID _SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses;

		// Token: 0x04014DE9 RID: 85481
		private static PCID _SPAppTaskUsercodeSolutionDeploymentFailures;

		// Token: 0x04014DEA RID: 85482
		private static PCID _SPAppTaskUsercodeSolutionDeploymentRollbackFailures;

		// Token: 0x04014DEB RID: 85483
		private static PCID _SPAppTaskRemoteWebSiteDeploymentSuccesses;

		// Token: 0x04014DEC RID: 85484
		private static PCID _SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses;

		// Token: 0x04014DED RID: 85485
		private static PCID _SPAppTaskRemoteWebSiteDeploymentFailures;

		// Token: 0x04014DEE RID: 85486
		private static PCID _SPAppTaskRemoteWebSiteDeploymentRollbackFailures;

		// Token: 0x04014DEF RID: 85487
		private static PCID _SPAppTaskDatabaseDeploymentSuccesses;

		// Token: 0x04014DF0 RID: 85488
		private static PCID _SPAppTaskDatabaseDeploymentRollbackSuccesses;

		// Token: 0x04014DF1 RID: 85489
		private static PCID _SPAppTaskDatabaseDeploymentFailures;

		// Token: 0x04014DF2 RID: 85490
		private static PCID _SPAppTaskDatabaseDeploymentRollbackFailures;

		// Token: 0x04014DF3 RID: 85491
		private static PCID _WOPIFrameLoadStart;

		// Token: 0x04014DF4 RID: 85492
		private static PCID _WOPIFrameLoadSuccess;

		// Token: 0x04014DF5 RID: 85493
		private static PCID _WOPIFrame2LoadStart;

		// Token: 0x04014DF6 RID: 85494
		private static PCID _WOPIFrame2LoadSuccess;

		// Token: 0x04014DF7 RID: 85495
		private static PCID _SendEmailStart;

		// Token: 0x04014DF8 RID: 85496
		private static PCID _SendEmailSuccess;

		// Token: 0x04014DF9 RID: 85497
		private static PCID _CobaltInvalidSerialization;

		// Token: 0x04014DFA RID: 85498
		private static PCID _CobaltStoreCorrupt;

		// Token: 0x04014DFB RID: 85499
		private static PCID _CobaltRequestsFailuresTotal;

		// Token: 0x04014DFC RID: 85500
		private static PCID _CobaltRequestsSuccessesTotal;

		// Token: 0x04014DFD RID: 85501
		private static PCID _GetBlobsByIdFail;

		// Token: 0x04014DFE RID: 85502
		private static PCID _GetBlobsByIdSuccess;

		// Token: 0x04014DFF RID: 85503
		private static PCID _GetBlobsAfterBSNFail;

		// Token: 0x04014E00 RID: 85504
		private static PCID _GetBlobsAfterBSNSuccess;

		// Token: 0x04014E01 RID: 85505
		private static PCID _ResourceQuotaCheckFailures;

		// Token: 0x04014E02 RID: 85506
		private static PCID _ResourceQuotaCheckWarnings;

		// Token: 0x04014E03 RID: 85507
		private static PCID _CobaltStorageFailure;

		// Token: 0x04014E04 RID: 85508
		private static PCID _CobaltInvalidImplementation;

		// Token: 0x04014E05 RID: 85509
		private static PCID _CobaltInvalidDataElementTopology;

		// Token: 0x04014E06 RID: 85510
		private static PCID _CobaltDataElementImmutabilityViolation;

		// Token: 0x04014E07 RID: 85511
		private static PCID _CobaltInternalImplementationFailure;

		// Token: 0x04014E08 RID: 85512
		private static PCID _CobaltInconsistentDataElementHash;

		// Token: 0x04014E09 RID: 85513
		private static PCID _SPFileSync_RootFolder_RootFolderInfo_Success;

		// Token: 0x04014E0A RID: 85514
		private static PCID _SPFileSync_RootFolder_RootFolderInfo_Fail;

		// Token: 0x04014E0B RID: 85515
		private static PCID _SPFileSync_RootFolder_FullSync_Success;

		// Token: 0x04014E0C RID: 85516
		private static PCID _SPFileSync_RootFolder_FullSync_Fail;

		// Token: 0x04014E0D RID: 85517
		private static PCID _SPFileSync_RootFolder_IncSync_Success;

		// Token: 0x04014E0E RID: 85518
		private static PCID _SPFileSync_RootFolder_IncSync_Fail;

		// Token: 0x04014E0F RID: 85519
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Create_Success;

		// Token: 0x04014E10 RID: 85520
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Create_Fail;

		// Token: 0x04014E11 RID: 85521
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success;

		// Token: 0x04014E12 RID: 85522
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail;

		// Token: 0x04014E13 RID: 85523
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success;

		// Token: 0x04014E14 RID: 85524
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail;

		// Token: 0x04014E15 RID: 85525
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success;

		// Token: 0x04014E16 RID: 85526
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail;

		// Token: 0x04014E17 RID: 85527
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success;

		// Token: 0x04014E18 RID: 85528
		private static PCID _SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail;

		// Token: 0x04014E19 RID: 85529
		private static PCID _SPFileSync_RootFolder_ChangeBatch_None_Success;

		// Token: 0x04014E1A RID: 85530
		private static PCID _SPFileSync_RootFolder_ChangeBatch_None_Fail;

		// Token: 0x04014E1B RID: 85531
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Delete_Success;

		// Token: 0x04014E1C RID: 85532
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Delete_Fail;

		// Token: 0x04014E1D RID: 85533
		private static PCID _SPFileSync_RootFolder_UnknownSync_Success;

		// Token: 0x04014E1E RID: 85534
		private static PCID _SPFileSync_RootFolder_UnknownSync_Fail;

		// Token: 0x04014E1F RID: 85535
		private static PCID _SPFileSync_NotSupported_NotSupported_Success;

		// Token: 0x04014E20 RID: 85536
		private static PCID _SPFileSync_NotSupported_NotSupported_Fail;

		// Token: 0x04014E21 RID: 85537
		private static PCID _SPFileSync_SPFileSync_SPFileSync_Success;

		// Token: 0x04014E22 RID: 85538
		private static PCID _SPFileSync_SPFileSync_SPFileSync_Fail;

		// Token: 0x04014E23 RID: 85539
		private static PCID _SPFileSync_SPFileSync_NotSupported_Success;

		// Token: 0x04014E24 RID: 85540
		private static PCID _SPFileSync_SPFileSync_NotSupported_Fail;

		// Token: 0x04014E25 RID: 85541
		private static PCID _SPFileSync_Sync_SyncScope_Success;

		// Token: 0x04014E26 RID: 85542
		private static PCID _SPFileSync_Sync_SyncScope_Fail;

		// Token: 0x04014E27 RID: 85543
		private static PCID _SPFileSync_Sync_NotSupported_Success;

		// Token: 0x04014E28 RID: 85544
		private static PCID _SPFileSync_Sync_NotSupported_Fail;

		// Token: 0x04014E29 RID: 85545
		private static PCID _SPFileSync_Policy_Policy_Success;

		// Token: 0x04014E2A RID: 85546
		private static PCID _SPFileSync_Policy_Policy_Fail;

		// Token: 0x04014E2B RID: 85547
		private static PCID _SPFileSync_Policy_NotSupported_Success;

		// Token: 0x04014E2C RID: 85548
		private static PCID _SPFileSync_Policy_NotSupported_Fail;

		// Token: 0x04014E2D RID: 85549
		private static PCID _SPFileSync_Items_BitsUpload_Success;

		// Token: 0x04014E2E RID: 85550
		private static PCID _SPFileSync_Items_BitsUpload_Fail;

		// Token: 0x04014E2F RID: 85551
		private static PCID _SPFileSync_Items_NotSupported_Success;

		// Token: 0x04014E30 RID: 85552
		private static PCID _SPFileSync_Items_NotSupported_Fail;

		// Token: 0x04014E31 RID: 85553
		private static PCID _SPFileSync_ItemResource_BitsUpload_Success;

		// Token: 0x04014E32 RID: 85554
		private static PCID _SPFileSync_ItemResource_BitsUpload_Fail;

		// Token: 0x04014E33 RID: 85555
		private static PCID _SPFileSync_ItemResource_NotSupported_Success;

		// Token: 0x04014E34 RID: 85556
		private static PCID _SPFileSync_ItemResource_NotSupported_Fail;

		// Token: 0x04014E35 RID: 85557
		private static PCID _SPFileSync_Subscription_None_Success;

		// Token: 0x04014E36 RID: 85558
		private static PCID _SPFileSync_Subscription_None_Fail;

		// Token: 0x04014E37 RID: 85559
		private static PCID _SPFileSync_Subscription_SubscriptionPost_Success;

		// Token: 0x04014E38 RID: 85560
		private static PCID _SPFileSync_Subscription_SubscriptionPost_Fail;

		// Token: 0x04014E39 RID: 85561
		private static PCID _SPFileSync_SubscriptionId_SubscriptionDelete_Success;

		// Token: 0x04014E3A RID: 85562
		private static PCID _SPFileSync_SubscriptionId_SubscriptionDelete_Fail;

		// Token: 0x04014E3B RID: 85563
		private static PCID _SPFileSync_Subscription_NotSupported_Success;

		// Token: 0x04014E3C RID: 85564
		private static PCID _SPFileSync_Subscription_NotSupported_Fail;

		// Token: 0x04014E3D RID: 85565
		private static PCID _SPFileSync_SubscriptionId_SubscriptionGet_Success;

		// Token: 0x04014E3E RID: 85566
		private static PCID _SPFileSync_SubscriptionId_SubscriptionGet_Fail;

		// Token: 0x04014E3F RID: 85567
		private static PCID _SPFileSync_SubscriptionId_NotSupported_Success;

		// Token: 0x04014E40 RID: 85568
		private static PCID _SPFileSync_SubscriptionId_NotSupported_Fail;

		// Token: 0x04014E41 RID: 85569
		private static PCID _SPFileSync_Stats_Stats_Success;

		// Token: 0x04014E42 RID: 85570
		private static PCID _SPFileSync_Stats_Stats_Fail;

		// Token: 0x04014E43 RID: 85571
		private static PCID _SPFileSync_Stats_NotSupported_Success;

		// Token: 0x04014E44 RID: 85572
		private static PCID _SPFileSync_Stats_NotSupported_Fail;

		// Token: 0x04014E45 RID: 85573
		private static PCID _SPFileSync_Telemetry_Telemetry_Success;

		// Token: 0x04014E46 RID: 85574
		private static PCID _SPFileSync_Telemetry_Telemetry_Fail;

		// Token: 0x04014E47 RID: 85575
		private static PCID _SPFileSync_Telemetry_NotSupported_Success;

		// Token: 0x04014E48 RID: 85576
		private static PCID _SPFileSync_Telemetry_NotSupported_Fail;

		// Token: 0x04014E49 RID: 85577
		private static PCID _SPFileSync_Success;

		// Token: 0x04014E4A RID: 85578
		private static PCID _SPFileSync_Fail;

		// Token: 0x04014E4B RID: 85579
		private static PCID _SPFileSync_Items_Items_Success;

		// Token: 0x04014E4C RID: 85580
		private static PCID _SPFileSync_Items_Items_Fail;

		// Token: 0x04014E4D RID: 85581
		private static PCID _SPFileSync_ItemResource_None_Success;

		// Token: 0x04014E4E RID: 85582
		private static PCID _SPFileSync_ItemResource_None_Fail;

		// Token: 0x04014E4F RID: 85583
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Success;

		// Token: 0x04014E50 RID: 85584
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Fail;

		// Token: 0x04014E51 RID: 85585
		private static PCID _SPFileSync_NotSupported_None_Success;

		// Token: 0x04014E52 RID: 85586
		private static PCID _SPFileSync_NotSupported_None_Fail;

		// Token: 0x04014E53 RID: 85587
		private static PCID _SPFileSync_RootFolder_NotSupported_Success;

		// Token: 0x04014E54 RID: 85588
		private static PCID _SPFileSync_RootFolder_NotSupported_Fail;

		// Token: 0x04014E55 RID: 85589
		private static PCID _SPFileSync_Items_ItemResource_Success;

		// Token: 0x04014E56 RID: 85590
		private static PCID _SPFileSync_Items_ItemResource_Fail;

		// Token: 0x04014E57 RID: 85591
		private static PCID _SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success;

		// Token: 0x04014E58 RID: 85592
		private static PCID _SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail;

		// Token: 0x04014E59 RID: 85593
		private static PCID _SPFileSync_RootFolder_ChangeBatch_NotSet_Success;

		// Token: 0x04014E5A RID: 85594
		private static PCID _SPFileSync_RootFolder_ChangeBatch_NotSet_Fail;

		// Token: 0x04014E5B RID: 85595
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Update_Success;

		// Token: 0x04014E5C RID: 85596
		private static PCID _SPFileSync_RootFolder_ChangeBatch_Update_Fail;

		// Token: 0x04014E5D RID: 85597
		private static PCID _SPFileSync_None_NotSupported_Success;

		// Token: 0x04014E5E RID: 85598
		private static PCID _SPFileSync_None_NotSupported_Fail;

		// Token: 0x04014E5F RID: 85599
		private static PCID _CobaltGuidIndexInvalid;

		// Token: 0x04014E60 RID: 85600
		private static PCID _CobaltACEOverall;

		// Token: 0x04014E61 RID: 85601
		private static PCID _SPFileCollectionAddFail;

		// Token: 0x04014E62 RID: 85602
		private static PCID _SPFileCollectionAddSuccess;

		// Token: 0x04014E63 RID: 85603
		private static PCID _SPFileOpenBinaryStreamFail;

		// Token: 0x04014E64 RID: 85604
		private static PCID _SPFileOpenBinaryStreamSuccess;

		// Token: 0x04014E65 RID: 85605
		private static PCID _SPDocumentChangeProcessingJob_NumScanOutOfSLA;

		// Token: 0x04014E66 RID: 85606
		private static PCID _ABSBlobReadSuccess;

		// Token: 0x04014E67 RID: 85607
		private static PCID _ABSBlobReadFailures;

		// Token: 0x04014E68 RID: 85608
		private static PCID _ABSBlobsReadBytesPerSecond;

		// Token: 0x04014E69 RID: 85609
		private static PCID _ABSBlobsWriteBytesPerSecond;

		// Token: 0x04014E6A RID: 85610
		private static PCID _CobaltHighLevelExceptionThrown;

		// Token: 0x04014E6B RID: 85611
		private static PCID _CobaltGetVersionListOverall;

		// Token: 0x04014E6C RID: 85612
		private static PCID _CobaltGetVersionListDisabled;

		// Token: 0x04014E6D RID: 85613
		private static PCID _SPAntivirusScanningChangeJob_ScanStartDelay;

		// Token: 0x04014E6E RID: 85614
		private static PCID _ABSBlobReadsOverPerfThreshold;

		// Token: 0x04014E6F RID: 85615
		private static PCID _ABSBlobWritesOverPerfThreshold;

		// Token: 0x04014E70 RID: 85616
		private static PCID _ABSBlobReadsUnderPerfThreshold;

		// Token: 0x04014E71 RID: 85617
		private static PCID _ABSBlobWritesUnderPerfThreshold;

		// Token: 0x04014E72 RID: 85618
		private static PCID _ABSBlobTimeUntilExpirationHours;

		// Token: 0x04014E73 RID: 85619
		private static PCID _WnsNotificationFailures;

		// Token: 0x04014E74 RID: 85620
		private static PCID _WnsNotificationSuccess;

		// Token: 0x04014E75 RID: 85621
		private static PCID _WnsNotificationTotal;

		// Token: 0x04014E76 RID: 85622
		private static PCID _ABSBlobNotFound;

		// Token: 0x04014E77 RID: 85623
		private static PCID _ABSBlobWriteFailures;

		// Token: 0x04014E78 RID: 85624
		private static PCID _ABSBlobWriteSuccess;

		// Token: 0x04014E79 RID: 85625
		private static PCID _ABSNearBlobRequestThrottle;

		// Token: 0x04014E7A RID: 85626
		private static PCID _ABSFarBlobRequestThrottle;

		// Token: 0x04014E7B RID: 85627
		private static PCID _ABSAzStorServiceError;

		// Token: 0x04014E7C RID: 85628
		private static PCID _ClaimMapCacheHit_Count;

		// Token: 0x04014E7D RID: 85629
		private static PCID _ClaimMapCacheMiss_Count;

		// Token: 0x04014E7E RID: 85630
		private static PCID _ClaimMapCacheRecalc_Count;

		// Token: 0x04014E7F RID: 85631
		private static PCID _ClaimMapCacheRecalc_AvgDuration;

		// Token: 0x04014E80 RID: 85632
		private static PCID _ClaimMapCacheRecalc_AvgDuration_Base;

		// Token: 0x04014E81 RID: 85633
		private static PCID _ClaimMapCacheDeserialize_Count;

		// Token: 0x04014E82 RID: 85634
		private static PCID _ClaimMapCacheDeserialize_AvgDuration;

		// Token: 0x04014E83 RID: 85635
		private static PCID _ClaimMapCacheDeserialize_AvgDuration_Base;

		// Token: 0x04014E84 RID: 85636
		private static PCID _ClaimMapCacheSerialize_Count;

		// Token: 0x04014E85 RID: 85637
		private static PCID _ClaimMapCacheSerialize_AvgDuration;

		// Token: 0x04014E86 RID: 85638
		private static PCID _ClaimMapCacheSerialize_AvgDuration_Base;

		// Token: 0x04014E87 RID: 85639
		private static PCID _SetUserClaims_AvgDuration;

		// Token: 0x04014E88 RID: 85640
		private static PCID _SetUserClaims_AvgDuration_Base;

		// Token: 0x04014E89 RID: 85641
		private static PCID _UserClaimCacheSuccess_Count;

		// Token: 0x04014E8A RID: 85642
		private static PCID _UserClaimCacheFail_Count;

		// Token: 0x04014E8B RID: 85643
		private static PCID _UserClaimCacheFallbackSuccess_Count;

		// Token: 0x04014E8C RID: 85644
		private static PCID _UserClaimCacheFallbackFail_Count;

		// Token: 0x04014E8D RID: 85645
		private static PCID _UserClaimCacheDeserialize_AvgDuration;

		// Token: 0x04014E8E RID: 85646
		private static PCID _UserClaimCacheDeserialize_AvgDuration_Base;

		// Token: 0x04014E8F RID: 85647
		private static PCID _UserClaimRecalcSuccess_Count;

		// Token: 0x04014E90 RID: 85648
		private static PCID _UserClaimCacheRecalcSuccess_AvgDuration;

		// Token: 0x04014E91 RID: 85649
		private static PCID _UserClaimCacheRecalcSuccess_AvgDuration_Base;

		// Token: 0x04014E92 RID: 85650
		private static PCID _UserClaimRecalcFail_Count;

		// Token: 0x04014E93 RID: 85651
		private static PCID _UserClaimCacheRecalcFail_AvgDuration;

		// Token: 0x04014E94 RID: 85652
		private static PCID _UserClaimCacheRecalcFail_AvgDuration_Base;

		// Token: 0x04014E95 RID: 85653
		private static PCID _ClaimMapCacheHitRatio_Count;

		// Token: 0x04014E96 RID: 85654
		private static PCID _ClaimMapCacheHitRatio_Base;

		// Token: 0x04014E97 RID: 85655
		private static PCID _UserClaimCacheHitRatio_Count;

		// Token: 0x04014E98 RID: 85656
		private static PCID _UserClaimCacheHitRatio_Base;

		// Token: 0x04014E99 RID: 85657
		private static PCID _ClaimMapRecordInsertion_Count;

		// Token: 0x04014E9A RID: 85658
		private static PCID _ClaimMapRecordDeletion_Count;

		// Token: 0x04014E9B RID: 85659
		private static PCID _ClaimMapRecordAverageSizeInBytes_Count;

		// Token: 0x04014E9C RID: 85660
		private static PCID _ClaimMapTotalSizeInBytes_Count;

		// Token: 0x04014E9D RID: 85661
		private static PCID _ClaimMapMaximumSizeInBytes_Count;

		// Token: 0x04014E9E RID: 85662
		private static PCID _ClaimMapRecord_Count;

		// Token: 0x04014E9F RID: 85663
		private static PCID _DynamicClaimFlightCheck_AvgDuration;

		// Token: 0x04014EA0 RID: 85664
		private static PCID _DynamicClaimFlightCheck_AvgDuration_Base;

		// Token: 0x04014EA1 RID: 85665
		private static PCID _ULSTotalCount;

		// Token: 0x04014EA2 RID: 85666
		private static PCID _ULSVerboseAndVerbExCount;

		// Token: 0x04014EA3 RID: 85667
		private static PCID _ULSEvents;

		// Token: 0x04014EA4 RID: 85668
		private static PCID _InvitationEmailSendingSuccess;

		// Token: 0x04014EA5 RID: 85669
		private static PCID _InvitationEmailSendingFailure;

		// Token: 0x04014EA6 RID: 85670
		private static PCID _ExternalUserLoginFailure;

		// Token: 0x04014EA7 RID: 85671
		private static PCID _ExternalUserLoginAttempt;

		// Token: 0x04014EA8 RID: 85672
		private static PCID _InMemCacheHit_Rate;

		// Token: 0x04014EA9 RID: 85673
		private static PCID _InMemCacheHitRatio_RawBase;

		// Token: 0x04014EAA RID: 85674
		private static PCID _InMemCacheHit_Ratio;

		// Token: 0x04014EAB RID: 85675
		private static PCID _InMemCacheMiss_Rate;

		// Token: 0x04014EAC RID: 85676
		private static PCID _FileSysCacheHit_Rate;

		// Token: 0x04014EAD RID: 85677
		private static PCID _FileSysCacheHitRatio_RawBase;

		// Token: 0x04014EAE RID: 85678
		private static PCID _FileSysCacheHit_Ratio;

		// Token: 0x04014EAF RID: 85679
		private static PCID _FileSysCacheMiss_Rate;

		// Token: 0x04014EB0 RID: 85680
		private static PCID _FileSysCacheAverageReadTime_AverageBase;

		// Token: 0x04014EB1 RID: 85681
		private static PCID _FileSysCacheAverageReadTime_AverageTimer;

		// Token: 0x04014EB2 RID: 85682
		private static PCID _FileSysCacheAverageWriteTime_AverageBase;

		// Token: 0x04014EB3 RID: 85683
		private static PCID _FileSysCacheWriteTime_AverageTimer;

		// Token: 0x04014EB4 RID: 85684
		private static PCID _DBHit_Rate;

		// Token: 0x04014EB5 RID: 85685
		private static PCID _DBHitRatio_RawBase;

		// Token: 0x04014EB6 RID: 85686
		private static PCID _DBHit_Ratio;

		// Token: 0x04014EB7 RID: 85687
		private static PCID _DBAverageReadTime_AverageBase;

		// Token: 0x04014EB8 RID: 85688
		private static PCID _DBAverageReadTime_AverageTimer;

		// Token: 0x04014EB9 RID: 85689
		private static PCID _CacheHitsPerSecond;

		// Token: 0x04014EBA RID: 85690
		private static PCID _CacheMissesPerSecond;

		// Token: 0x04014EBB RID: 85691
		private static PCID _FindersPerSecond;

		// Token: 0x04014EBC RID: 85692
		private static PCID _SpecificFindersPerSecond;

		// Token: 0x04014EBD RID: 85693
		private static PCID _GenericInvokersPerSecond;

		// Token: 0x04014EBE RID: 85694
		private static PCID _IdEnumeratorsPerSecond;

		// Token: 0x04014EBF RID: 85695
		private static PCID _ScalarsPerSecond;

		// Token: 0x04014EC0 RID: 85696
		private static PCID _AccessCheckersPerSecond;

		// Token: 0x04014EC1 RID: 85697
		private static PCID _CreatorsPerSecond;

		// Token: 0x04014EC2 RID: 85698
		private static PCID _UpdatersPerSecond;

		// Token: 0x04014EC3 RID: 85699
		private static PCID _DeletersPerSecond;

		// Token: 0x04014EC4 RID: 85700
		private static PCID _ChangedIdEnumeratorsPerSecond;

		// Token: 0x04014EC5 RID: 85701
		private static PCID _DeletedIdEnumeratorsPerSecond;

		// Token: 0x04014EC6 RID: 85702
		private static PCID _AssociationNavigatorsPerSecond;

		// Token: 0x04014EC7 RID: 85703
		private static PCID _AssociatorsPerSecond;

		// Token: 0x04014EC8 RID: 85704
		private static PCID _DisassociatorsPerSecond;

		// Token: 0x04014EC9 RID: 85705
		private static PCID _StreamAccessorsPerSecond;

		// Token: 0x04014ECA RID: 85706
		private static PCID _BinarySecurityDescriptorAccessorsPerSecond;

		// Token: 0x04014ECB RID: 85707
		private static PCID _BulkSpecificFindersPerSecond;

		// Token: 0x04014ECC RID: 85708
		private static PCID _BulkAssociatedIdEnumeratorsPerSecond;

		// Token: 0x04014ECD RID: 85709
		private static PCID _BulkAssociationNavigatorsPerSecond;

		// Token: 0x04014ECE RID: 85710
		private static PCID _BulkIdEnumeratorsPerSecond;

		// Token: 0x04014ECF RID: 85711
		private static PCID _TotalCallsPerSecond;

		// Token: 0x04014ED0 RID: 85712
		private static PCID _OnlineFailures;
	}
}
