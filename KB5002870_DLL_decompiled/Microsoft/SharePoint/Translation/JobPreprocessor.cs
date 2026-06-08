using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class JobPreprocessor : IDisposable
{
	internal abstract class State
	{
		private Guid WebId { get; set; }

		private Guid ListId { get; set; }

		private Guid RedirectTermSetId { get; set; }

		private Guid RedirectTermId { get; set; }

		private SyncFailureType FallToAsyncReason { get; set; }

		private RecordCollection Records { get; set; }

		private Guid PackageGroupId { get; set; }

		protected State(JobPreprocessor preprocessor)
		{
			WebId = preprocessor.webId;
			ListId = preprocessor.listId;
			RedirectTermSetId = preprocessor.RedirectTermSetId;
			RedirectTermId = preprocessor.RedirectTermId;
			FallToAsyncReason = preprocessor.FallToAsyncReason;
			PackageGroupId = preprocessor.PackageGroupId;
			Records = preprocessor.Records;
		}

		internal void WriteTo(JobPreprocessor preprocessor)
		{
			preprocessor.webId = WebId;
			preprocessor.listId = ListId;
			preprocessor.RedirectTermSetId = RedirectTermSetId;
			preprocessor.RedirectTermId = RedirectTermId;
			preprocessor.FallToAsyncReason = FallToAsyncReason;
			preprocessor.Records = Records;
			preprocessor.PackageGroupId = PackageGroupId;
		}
	}

	protected const int MaxSynchronousTermSetItems = 100;

	private Guid listId;

	private Guid webId;

	internal SPSite Site { get; private set; }

	internal SPWeb Web { get; private set; }

	internal SPList List { get; private set; }

	protected SyncFailureType FallToAsyncReason { get; set; }

	internal TranslatableList TranslatableList { get; private set; }

	protected Guid RedirectTermSetId { get; private set; }

	protected Guid RedirectTermId { get; private set; }

	internal RecordCollection Records { get; private set; }

	internal Guid PackageGroupId { get; set; }

	protected bool IsWebInVariationTargetHierarchy => TranslatableList.TranslatableWeb.IsVariationTarget;

	protected CultureInfo SiteSourceCulture => TranslatableList.TranslatableWeb.SiteSourceCulture;

	protected CultureInfo TargetLocale => TranslatableList.TranslatableWeb.Locale;

	protected CultureInfo TargetVendorCulture => TranslatableList.TranslatableWeb.VendorTranslationLanguage;

	protected CultureInfo TargetMachineCulture => TranslatableList.TranslatableWeb.MachineTranslationLanguage;

	internal JobPreprocessor(SPList list, Guid redirectTermSetId, Guid redirectTermId, RecordCollection records)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		CommonUtilities.ConfirmNotNull((object)list.ParentWeb, "web");
		CommonUtilities.ConfirmNotNull((object)list.ParentWeb.Site, "site");
		listId = list.ID;
		webId = list.ParentWeb.ID;
		RedirectTermSetId = redirectTermSetId;
		RedirectTermId = redirectTermId;
		FallToAsyncReason = SyncFailureType.None;
		Records = records;
		PackageGroupId = Guid.NewGuid();
	}

	internal JobPreprocessor(PreprocessorMemento memento)
	{
		CommonUtilities.ConfirmNotNull((object)memento, "memento");
		CommonUtilities.ConfirmNotNull((object)memento.State, "memento.State");
		memento.State.WriteTo(this);
	}

	internal abstract PreprocessorMemento GetMemento();

	internal SyncProcessor Process(SPSite site)
	{
		Site = site;
		RefetchListWeb();
		BaseChecks();
		return InternalProcess();
	}

	protected abstract SyncProcessor InternalProcess();

	protected void CheckUserMultipleExportPermissions()
	{
		if (!TranslatableList.MayUserExportMultipleItems(Web.CurrentUser))
		{
			ULS.SendTraceTag(1639000u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.CheckUserMultyExportPermissions: User has insufficient permissions to export this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, Web.ID, Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientExportPermissions"));
		}
	}

	protected void CheckUserMultipleImportPermissions()
	{
		if (!TranslatableList.MayUserImportMultipleItems(Web.CurrentUser))
		{
			ULS.SendTraceTag(1639001u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.CheckUserMultyImportPermissions: User has insufficient permissions to import this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, Web.ID, Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientImportPermissions"));
		}
	}

	protected void CheckUserSingleExportPermissions()
	{
		if (!TranslatableList.MayUserExportSingleItem(Web.CurrentUser))
		{
			ULS.SendTraceTag(1639002u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.CheckUserSingleExportPermissions: User has insufficient permissions to export this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, Web.ID, Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientExportPermissions"));
		}
	}

	protected void CheckUserSingleImportPermissions()
	{
		if (!TranslatableList.MayUserImportSingleItem(Web.CurrentUser))
		{
			ULS.SendTraceTag(1639003u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.CheckUserSingleImportPermissions: User has insufficient permissions to import this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, Web.ID, Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientImportPermissions"));
		}
	}

	protected SPListItem GetListItemById(int id)
	{
		try
		{
			SPListItem itemById = List.GetItemById(id);
			if (itemById == null)
			{
				ULS.SendTraceTag(1639004u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.GetListItemById: List item does not correspond to list");
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableVariantItemListNotParent"));
			}
			return itemById;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1639005u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "JobPreprocessor.GetListItemById: incorrect item selected. Exception: {0}", ex);
			throw;
		}
	}

	protected SPListItem GetListItemByUniqueId(Guid id)
	{
		try
		{
			SPListItem itemByUniqueId = List.GetItemByUniqueId(id);
			if (itemByUniqueId == null)
			{
				ULS.SendTraceTag(1639006u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.GetListItemByUniqueId: List item does not correspond to list");
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableVariantItemListNotParent"));
			}
			return itemByUniqueId;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1639007u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "JobPreprocessor.GetListItemByUniqueId: incorrect item selected. Exception: {0}", ex);
			throw;
		}
	}

	protected TranslatableVariantItem GetTranslatableItem(SPListItem itemToProcess)
	{
		CommonUtilities.ConfirmNotNull((object)itemToProcess, "itemToProcess");
		try
		{
			return TranslatableVariantItem.GetTranslatableVariantItem(itemToProcess, TranslatableList, Records);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639008u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.GetTranslatableItem: Specified item is locked or checked out  (Item: {0}, Title: {1}, Id: {2}, Web: {3}, Site: {4}). Inner exception: {5}", ((SPItem)itemToProcess).ID, List.Title, List.ID, Web.ID, Site.ID, ex);
			throw;
		}
	}

	protected bool ShouldFallbackToIndexStateList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		bool shouldFallback = false;
		CommonUtilities.RunWithElevatedSiteAndWebEx(Site, Site.RootWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			SPList val = default(SPList);
			if (CommonUtilities.TryGetListByUrl(webElev, "Translation Status", ref val))
			{
				val = webElev.Lists[val.ID];
				shouldFallback = StateVisitor.ShouldEnableIndexingOnStateList(val);
			}
		});
		return shouldFallback;
	}

	protected void RefetchListWeb()
	{
		Web = Site.OpenWeb(webId);
		List = Web.Lists[listId];
	}

	protected void BaseChecks()
	{
		TranslatableList = TranslatableList.GetTranslatableList(List);
	}

	public virtual void Dispose()
	{
		if (Web != null)
		{
			Web.Dispose();
			Web = null;
		}
	}
}
