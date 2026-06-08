using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD2 RID: 7122
	internal class IRReferenceProvider
	{
		// Token: 0x06011B32 RID: 72498 RVA: 0x006D7FE0 File Offset: 0x006D61E0
		internal static bool ValidateSharedWithContext(SharedWithContext context)
		{
			if (context.SourceItem == null)
			{
				ULS.SendTraceTag(23130775U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SourceItem is null");
				return false;
			}
			if (context.SourceItem.File == null && context.SourceItem.Folder == null)
			{
				ULS.SendTraceTag(24479557U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The source item is neither a file nor a folder.");
				return false;
			}
			if (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(context.SourceItem))
			{
				ULS.SendTraceTag(24127046U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The source item was a OneNote Section Group. Item ID: {0}", new object[] { context.SourceItem.UniqueId });
				return false;
			}
			if ((context.SharedWithEntryPointType == SharedWithEntryPointType.Direct || context.SharedWithEntryPointType == SharedWithEntryPointType.PreRedeem) && context.SharedByUser == null)
			{
				ULS.SendTraceTag(23130776U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SharedByUser is null.");
				return false;
			}
			if (context.SharingInitiator == null)
			{
				ULS.SendTraceTag(23130777U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SharingInitiator is null.");
				return false;
			}
			if (context.SharedToPrincipals == null || context.SharedToPrincipals.Count == 0)
			{
				ULS.SendTraceTag(23130778U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SharedToPrincipals is null or there is no elements within it.");
				return false;
			}
			return true;
		}

		// Token: 0x06011B33 RID: 72499 RVA: 0x006D8100 File Offset: 0x006D6300
		internal static IRReference GetIRReference(SharedWithContext context)
		{
			BaseHandler[] array = new BaseHandler[]
			{
				new PreComputedPropertiesHandler(false)
				{
					ContinueOnError = false
				},
				new RemoteItemIDsHandler
				{
					ContinueOnError = false
				},
				new SyncStatusHandler(DateTime.UtcNow, false, null)
				{
					ContinueOnError = true
				},
				new OwnerHandler
				{
					ContinueOnError = true
				},
				new OthersHandler
				{
					ContinueOnError = true
				},
				new RemoteItemHandler
				{
					ContinueOnError = true
				},
				new RemoteItemCreatorHandler
				{
					ContinueOnError = true
				},
				new RemoteItemModiferHandler
				{
					ContinueOnError = true
				},
				new RemoteItemUrlHandler
				{
					ContinueOnError = true
				},
				new SWMHandler
				{
					ContinueOnError = true
				},
				new VideoHandler
				{
					ContinueOnError = true
				},
				new PhotoHandler
				{
					ContinueOnError = true
				},
				new AudioHandler
				{
					ContinueOnError = true
				}
			};
			return IRReferenceProvider.GetIRReference(context, array);
		}

		// Token: 0x06011B34 RID: 72500 RVA: 0x006D8240 File Offset: 0x006D6440
		internal static IRReference GetIRReferenceForCheckingUpdate(SharedWithContext context, DateTime syncDateTime)
		{
			IRReference irreference;
			using (new SPMonitoredScope("IRReferenceProvider.GetIRReferenceForCheckingUpdate", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(2),
				new SPExecutionTimeCounter(100U)
			}))
			{
				BaseHandler[] array = new BaseHandler[]
				{
					new PreComputedPropertiesHandler(true)
					{
						ContinueOnError = false
					},
					new RemoteItemIDsHandler
					{
						ContinueOnError = false
					},
					new SyncStatusHandler(syncDateTime, false, null)
					{
						ContinueOnError = true
					},
					new OthersHandler
					{
						ContinueOnError = true
					},
					new RemoteItemHandler
					{
						ContinueOnError = true
					},
					new RemoteItemModiferHandler(true)
					{
						ContinueOnError = true
					},
					new RemoteItemUrlHandler
					{
						ContinueOnError = true
					},
					new VideoHandler
					{
						ContinueOnError = true
					},
					new PhotoHandler
					{
						ContinueOnError = true
					},
					new AudioHandler
					{
						ContinueOnError = true
					}
				};
				irreference = IRReferenceProvider.GetIRReference(context, array);
			}
			return irreference;
		}

		// Token: 0x06011B35 RID: 72501 RVA: 0x006D8388 File Offset: 0x006D6588
		internal static IRReference GetIRReferenceForInaccessibleItem(Guid referenceId, Guid tenantId, Guid siteId, Guid webId, Guid listId, int itemId, DateTime inaccessibleDateTime, DateTime syncDateTime)
		{
			IRReference irreference = new IRReference
			{
				ReferenceId = referenceId,
				OwnerTenantId = tenantId,
				RemoteItemSiteId = siteId,
				RemoteItemWebId = webId,
				RemoteItemListId = listId,
				RemoteItemItemId = itemId
			};
			SyncStatusHandler syncStatusHandler = new SyncStatusHandler(syncDateTime, true, new DateTime?(inaccessibleDateTime));
			syncStatusHandler.UpdateIRReference(irreference);
			return irreference;
		}

		// Token: 0x06011B36 RID: 72502 RVA: 0x006D83E4 File Offset: 0x006D65E4
		private static IRReference GetIRReference(SharedWithContext context, BaseHandler[] handlers)
		{
			IRReference irreference = new IRReference();
			return IRReferenceProvider.GetIRReference(context, handlers, irreference);
		}

		// Token: 0x06011B37 RID: 72503 RVA: 0x006D8400 File Offset: 0x006D6600
		internal static IRReference GetIRReferenceForSharingEventWithIR(SharedWithContext context, IRReference iRReference)
		{
			if (!IRReferenceProvider.CheckIfSameItem(context.SourceItem, iRReference))
			{
				throw new ArgumentException("iRReference can not be null, or it is different from the source item");
			}
			BaseHandler[] array = new BaseHandler[]
			{
				new SWMHandler
				{
					ContinueOnError = true
				}
			};
			return IRReferenceProvider.GetIRReference(context, array, iRReference);
		}

		// Token: 0x06011B38 RID: 72504 RVA: 0x006D8448 File Offset: 0x006D6648
		private static IRReference GetIRReference(SharedWithContext context, BaseHandler[] handlers, IRReference aIRReference)
		{
			for (int i = 0; i < handlers.Length - 1; i++)
			{
				handlers[i].SetSuccessor(handlers[i + 1]);
			}
			handlers[0].HandleRequest(context, aIRReference);
			return aIRReference;
		}

		// Token: 0x06011B39 RID: 72505 RVA: 0x006D8480 File Offset: 0x006D6680
		private static bool CheckIfSameItem(SPListItem sourceItem, IRReference iRReference)
		{
			return sourceItem != null && iRReference != null && sourceItem.Web.Site.ID == iRReference.RemoteItemSiteId && sourceItem.Web.ID == iRReference.RemoteItemWebId && sourceItem.ParentList.ID == iRReference.RemoteItemListId && sourceItem.ID == iRReference.RemoteItemItemId;
		}
	}
}
