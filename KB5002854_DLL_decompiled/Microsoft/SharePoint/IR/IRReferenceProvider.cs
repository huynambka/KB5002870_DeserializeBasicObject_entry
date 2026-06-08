using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class IRReferenceProvider
{
	internal static bool ValidateSharedWithContext(SharedWithContext context)
	{
		if (context.SourceItem == null)
		{
			ULS.SendTraceTag(23130775u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SourceItem is null");
			return false;
		}
		if (context.SourceItem.File == null && context.SourceItem.Folder == null)
		{
			ULS.SendTraceTag(24479557u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The source item is neither a file nor a folder.");
			return false;
		}
		if (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(context.SourceItem))
		{
			ULS.SendTraceTag(24127046u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The source item was a OneNote Section Group. Item ID: {0}", context.SourceItem.UniqueId);
			return false;
		}
		if ((context.SharedWithEntryPointType == SharedWithEntryPointType.Direct || context.SharedWithEntryPointType == SharedWithEntryPointType.PreRedeem) && context.SharedByUser == null)
		{
			ULS.SendTraceTag(23130776u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SharedByUser is null.");
			return false;
		}
		if (context.SharingInitiator == null)
		{
			ULS.SendTraceTag(23130777u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SharingInitiator is null.");
			return false;
		}
		if (context.SharedToPrincipals == null || context.SharedToPrincipals.Count == 0)
		{
			ULS.SendTraceTag(23130778u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidateSharedWithContext: The SharedToPrincipals is null or there is no elements within it.");
			return false;
		}
		return true;
	}

	internal static IRReference GetIRReference(SharedWithContext context)
	{
		BaseHandler[] handlers = new BaseHandler[13]
		{
			new PreComputedPropertiesHandler
			{
				ContinueOnError = false
			},
			new RemoteItemIDsHandler
			{
				ContinueOnError = false
			},
			new SyncStatusHandler(DateTime.UtcNow, inaccessible: false)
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
		return GetIRReference(context, handlers);
	}

	internal static IRReference GetIRReferenceForCheckingUpdate(SharedWithContext context, DateTime syncDateTime)
	{
		using (new SPMonitoredScope("IRReferenceProvider.GetIRReferenceForCheckingUpdate", TraceSeverity.High, new SPSqlQueryCounter(2), new SPExecutionTimeCounter(100u)))
		{
			BaseHandler[] handlers = new BaseHandler[10]
			{
				new PreComputedPropertiesHandler(forCheckingUpdate: true)
				{
					ContinueOnError = false
				},
				new RemoteItemIDsHandler
				{
					ContinueOnError = false
				},
				new SyncStatusHandler(syncDateTime, inaccessible: false)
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
				new RemoteItemModiferHandler(forCheckingUpdate: true)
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
			return GetIRReference(context, handlers);
		}
	}

	internal static IRReference GetIRReferenceForInaccessibleItem(Guid referenceId, Guid tenantId, Guid siteId, Guid webId, Guid listId, int itemId, DateTime inaccessibleDateTime, DateTime syncDateTime)
	{
		IRReference iRReference = new IRReference();
		iRReference.ReferenceId = referenceId;
		iRReference.OwnerTenantId = tenantId;
		iRReference.RemoteItemSiteId = siteId;
		iRReference.RemoteItemWebId = webId;
		iRReference.RemoteItemListId = listId;
		iRReference.RemoteItemItemId = itemId;
		IRReference iRReference2 = iRReference;
		SyncStatusHandler syncStatusHandler = new SyncStatusHandler(syncDateTime, inaccessible: true, inaccessibleDateTime);
		syncStatusHandler.UpdateIRReference(iRReference2);
		return iRReference2;
	}

	private static IRReference GetIRReference(SharedWithContext context, BaseHandler[] handlers)
	{
		IRReference aIRReference = new IRReference();
		return GetIRReference(context, handlers, aIRReference);
	}

	internal static IRReference GetIRReferenceForSharingEventWithIR(SharedWithContext context, IRReference iRReference)
	{
		if (!CheckIfSameItem(context.SourceItem, iRReference))
		{
			throw new ArgumentException("iRReference can not be null, or it is different from the source item");
		}
		BaseHandler[] handlers = new BaseHandler[1]
		{
			new SWMHandler
			{
				ContinueOnError = true
			}
		};
		return GetIRReference(context, handlers, iRReference);
	}

	private static IRReference GetIRReference(SharedWithContext context, BaseHandler[] handlers, IRReference aIRReference)
	{
		for (int i = 0; i < handlers.Length - 1; i++)
		{
			handlers[i].SetSuccessor(handlers[i + 1]);
		}
		handlers[0].HandleRequest(context, aIRReference);
		return aIRReference;
	}

	private static bool CheckIfSameItem(SPListItem sourceItem, IRReference iRReference)
	{
		return sourceItem != null && iRReference != null && sourceItem.Web.Site.ID == iRReference.RemoteItemSiteId && sourceItem.Web.ID == iRReference.RemoteItemWebId && sourceItem.ParentList.ID == iRReference.RemoteItemListId && sourceItem.ID == iRReference.RemoteItemItemId;
	}
}
