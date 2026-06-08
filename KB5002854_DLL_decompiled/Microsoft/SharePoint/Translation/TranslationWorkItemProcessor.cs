using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Translation;

internal abstract class TranslationWorkItemProcessor
{
	protected TranslationPayload Payload { get; private set; }

	protected SPWorkItem WorkItem { get; private set; }

	protected SPWorkItemCollection WorkItems { get; private set; }

	protected SPJobState JobState { get; private set; }

	protected TranslatableSite TranslatableSite { get; private set; }

	protected SPSite Site { get; private set; }

	protected SPWeb Web { get; set; }

	protected SPUser User { get; private set; }

	protected RecordCollection Records { get; private set; }

	protected IVariationsLog LroLogger { get; private set; }

	protected long MaximumFileSize => GetMaximumFileSizeInBytes(Site.WebApplication);

	protected DateTime YieldTime { get; private set; }

	internal TranslationWorkItemProcessor(SPWorkItem workItem, SPWorkItemCollection workItems, SPJobState jobState, SPWeb web, RecordCollection records, IVariationsLog lroLogger, DateTime yieldTime)
	{
		//IL_00f9: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)workItem, "workItem");
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		CommonUtilities.ConfirmNotNull((object)jobState, "jobState");
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNull((object)records, "records");
		if (workItem.Type != TranslationExportTimerJobDefinition.WorkItemGuid && workItem.Type != TranslationImportTimerJobDefinition.WorkItemGuid)
		{
			throw new ArgumentOutOfRangeException("workItem");
		}
		WorkItem = workItem;
		WorkItems = workItems;
		JobState = jobState;
		Records = records;
		LroLogger = lroLogger;
		YieldTime = yieldTime;
		Web = web;
		Site = web.Site;
		Payload = TranslationPayload.Create(workItem.TextPayload);
		TranslatableSite = TranslatableSite.GetTranslatableSite(web.Site);
		TranslatableSite.EnsureTranslationPackagesLibraryAccessible();
		try
		{
			User = web.AllUsers.GetByID(workItem.UserId);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1639427u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationWorkItemProcessor: Failed to retrieve user.  (Id: {0}, Exception: {1})", workItem.UserId, ex2);
			throw;
		}
	}

	internal abstract ProcessWorkItemResult Process(out TranslationPayload updatedPayload, out Guid packageGroupId);

	internal static long GetMaximumFileSizeInBytes(SPWebApplication webApp)
	{
		CommonUtilities.ConfirmNotNull((object)webApp, "webApp");
		long num = webApp.MaximumFileSize;
		return checked(num * 1024 * 1024);
	}

	internal static long GetMaximumFileSizeInBytes(SPSite site, TranslationType translationType, string extension)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		CommonUtilities.ConfirmNotNullOrEmptyString(extension, "extension");
		long num = 0L;
		long maximumFileSizeInBytes = GetMaximumFileSizeInBytes(site.WebApplication);
		if (translationType == TranslationType.Vendor)
		{
			return maximumFileSizeInBytes;
		}
		long val = 0L;
		SPServiceContext context = SPServiceContext.GetContext(site);
		string empty = string.Empty;
		empty = ((!extension.StartsWith(".", StringComparison.Ordinal)) ? extension : extension.Substring(1));
		if (TranslationJob.IsFileExtensionSupported(context, empty))
		{
			val = TranslationJob.GetMaximumFileSize(context, empty);
		}
		return Math.Min(maximumFileSizeInBytes, val);
	}

	protected SPList GetListById(Guid listId)
	{
		CommonUtilities.ConfirmNotNull((object)listId, "listId");
		SPList result = default(SPList);
		if (!CommonUtilities.TryGetListByID(Web, listId, false, ref result))
		{
			throw new ArgumentException(string.Empty, "listId");
		}
		return result;
	}
}
