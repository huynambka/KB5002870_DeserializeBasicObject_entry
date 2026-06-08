using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class SyncProcessor
{
	internal LongRunningOperationJob LongRunningOperationWrapper { get; set; }

	internal Guid PackageGroupId { get; private set; }

	internal TranslatableList List { get; private set; }

	internal RecordCollection Records { get; private set; }

	protected RecordOperation Operation { get; set; }

	protected internal string Translator { get; protected set; }

	protected virtual TranslationType TranslationType => TranslationType.Vendor;

	protected bool WrapperRequestedCancel
	{
		get
		{
			if (LongRunningOperationWrapper == null)
			{
				return false;
			}
			if (!LongRunningOperationWrapper.UserRequestedCancel)
			{
				LongRunningOperationWrapper.UpdateStatusRunning();
			}
			return LongRunningOperationWrapper.UserRequestedCancel;
		}
	}

	protected SyncProcessor(TranslatableList list, RecordCollection records, Guid packageGroupId)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		List = list;
		Records = records;
		PackageGroupId = packageGroupId;
		Translator = string.Empty;
	}

	protected void UpdateLROWrapperStatusText(string id)
	{
		if (LongRunningOperationWrapper != null)
		{
			LongRunningOperationWrapper.StatusDescription = TranslationResources.GetString(id);
			LongRunningOperationWrapper.UpdateStatusRunning();
		}
	}

	internal SyncProcessor Process()
	{
		try
		{
			return ProcessCore();
		}
		catch (Exception exception)
		{
			if (Records != null)
			{
				Records.Add(new BatchRecord(PackageGroupId, Operation, BatchRecordResult.BatchEnd));
				Records.Add(new WorkItemRecord(PackageGroupId, Operation, WorkItemRecordResult.WorkItemFailed, 0L, Translator, string.Empty, TranslationType, exception));
				UpdateState(List.TranslatableSite.Site, List.TranslatableWeb.Web, List.TranslatableWeb.Web.CurrentUser, DateTime.UtcNow);
			}
			throw;
		}
	}

	protected abstract SyncProcessor ProcessCore();

	protected void UpdateState(SPSite site, SPWeb translatableWeb, SPUser currentUser, DateTime jobStartTime, bool excludePreviouslyVisited = true)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		if (Records == null)
		{
			return;
		}
		SPWeb rootWeb = site.RootWeb;
		if (val == null)
		{
			val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
			{
				SPList val2 = null;
				CommonUtilities.TryGetListByUrl(elevatedWeb, "Translation Status", ref val2);
				if (val2 != null)
				{
					StateVisitor visitor = new StateVisitor(val2, translatableWeb, currentUser, jobStartTime);
					Records.Accept(visitor, RecordVisitOrder.None, latestSuccessesOnly: false, excludePreviouslyVisited);
				}
			};
		}
		CommonUtilities.RunWithElevatedSiteAndWebEx(site, rootWeb, true, false, val);
	}
}
