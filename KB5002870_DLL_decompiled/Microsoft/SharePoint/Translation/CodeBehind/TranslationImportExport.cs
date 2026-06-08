using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Translation.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TranslationImportExport : BasePublishingPage
{
	protected Button buttonConfirm;

	protected Button buttonCancel;

	protected Label labelFeedback;

	protected HtmlInputFile fileInputControl;

	protected SPListItem packageItem;

	private List<int> importPackagesList;

	private bool preprocessorVerified;

	private LongRunningOperationStatus preprocessorStatus;

	private NameValueCollection preprocessorQueryString;

	protected PeopleEditor translationCompletionRecipients;

	protected SPList spListToExportFrom;

	protected InputFormTextBox textBoxTranslatorName;

	private List<int> listOfItemIdsToExport;

	protected Literal browserWindowTitle;

	protected Literal pageTitle;

	protected Label descriptionLabel;

	protected HtmlControl idImportDiv;

	protected HtmlControl idTextAndEmailDiv;

	protected HiddenField referrerTermSetIdHiddenField;

	protected HiddenField referrerTermIdHiddenField;

	private bool IsImport => string.CompareOrdinal("import", QueryString["type"]) == 0;

	private bool InferExport => string.CompareOrdinal("1", QueryString["infer"]) == 0;

	private TranslationType TranslationType
	{
		get
		{
			if (!string.IsNullOrEmpty(QueryString.Get("mt")))
			{
				return TranslationType.Machine;
			}
			return TranslationType.Vendor;
		}
	}

	private SPList ListName => SPContext.Current.Web.Lists[new Guid(SPHttpUtility.HtmlDecode(QueryString["sourcelist"]))];

	private NameValueCollection QueryString
	{
		get
		{
			if (PreprocessorJobStatus == null)
			{
				return ((Page)this).Request.QueryString;
			}
			return preprocessorQueryString;
		}
	}

	private LongRunningOperationStatus PreprocessorJobStatus
	{
		get
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Invalid comparison between Unknown and I4
			if (!preprocessorVerified)
			{
				Guid guid;
				try
				{
					string text = SPHttpUtility.HtmlDecode(((Page)this).Request.QueryString["LROJ"]);
					if (string.IsNullOrEmpty(text))
					{
						preprocessorVerified = true;
						return null;
					}
					guid = new Guid(text);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1638748u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "The user tried to make URL injection. Unsucceeded Long Running Operation Job was specified");
					throw;
				}
				catch (OverflowException)
				{
					ULS.SendTraceTag(1638749u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "The user tried to make URL injection. Unsucceeded Long Running Operation Job was specified");
					throw;
				}
				catch (ArgumentOutOfRangeException)
				{
					preprocessorVerified = true;
					return null;
				}
				preprocessorStatus = LongRunningOperationStatus.GetJob(SPContext.Current.Site, guid);
				if ((int)preprocessorStatus.Status != 3)
				{
					ULS.SendTraceTag(1638750u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "The user tried to make URL injection. Unsucceeded Long Running Operation Job was specified");
					throw new InvalidOperationException();
				}
				string text2 = SPEncode.HtmlDecode(preprocessorStatus.SuccessesEncountered);
				int num = text2.IndexOf("querystring:", StringComparison.Ordinal);
				if (num == -1)
				{
					ULS.SendTraceTag(1638751u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "The user tried to make URL injection. Long Running Operation Job does not contain query string parameters.");
					throw new InvalidOperationException();
				}
				checked
				{
					int num2 = text2.IndexOf('<', num + "querystring:".Length);
					if (num2 == -1)
					{
						ULS.SendTraceTag(1638752u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "The user tried to make URL injection. Long Running Operation Job does not contain query string parameters.");
						throw new InvalidOperationException();
					}
					string text3 = text2.Substring(num + "querystring:".Length, num2 - num - "querystring:".Length);
					if (text3.Length == 0)
					{
						ULS.SendTraceTag(1638753u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "The user tried to make URL injection. Long Running Operation Job does not contain query string parameters.");
						throw new InvalidOperationException();
					}
					preprocessorQueryString = HttpUtility.ParseQueryString(text3);
					preprocessorVerified = true;
				}
			}
			return preprocessorStatus;
		}
	}

	private List<int> ImportPackages
	{
		get
		{
			if (importPackagesList == null && IsImport && IsDecisionDone)
			{
				importPackagesList = new List<int>();
				string[] array = QueryString["packages"].Split('|');
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text))
					{
						importPackagesList.Add(int.Parse(text, CultureInfo.InvariantCulture));
					}
				}
			}
			return importPackagesList;
		}
	}

	private SyncFailureType AsyncFallbackReason
	{
		get
		{
			string value = QueryString["fallbackReason"];
			if (string.IsNullOrEmpty(value))
			{
				return SyncFailureType.None;
			}
			return (SyncFailureType)Enum.Parse(typeof(SyncFailureType), value);
		}
	}

	private bool IsDecisionDone => PreprocessorJobStatus != null;

	private List<int> ItemIds
	{
		get
		{
			if (listOfItemIdsToExport == null && !InferExport)
			{
				listOfItemIdsToExport = new List<int>();
				string[] array = QueryString["ids"].Split('|');
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text))
					{
						listOfItemIdsToExport.Add(IntegerParserWrapper(text));
					}
				}
			}
			return listOfItemIdsToExport;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((BasePublishingPage)this).OnLoad(e);
		if (((Page)this).IsPostBack)
		{
			return;
		}
		referrerTermSetIdHiddenField.Value = Guid.Empty.ToString();
		referrerTermIdHiddenField.Value = Guid.Empty.ToString();
		if (SPContext.Current == null && SPContext.Current.Site == null)
		{
			ULS.SendTraceTag(1638727u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImport.OnLoad: SPContext.Current is null, this operation can only be run in the context of a SharePoint site.");
			throw new InvalidOperationException();
		}
		if (QueryString != null || QueryString.Count != 0)
		{
			if (!IsDecisionDone && CheckQueryStringForNavigationRequest())
			{
				return;
			}
			if (!string.IsNullOrEmpty(QueryString["type"]))
			{
				SetReferrerFriendlyUrlTerm();
				bool flag = IsEmailEnabled();
				SetPageDescription(flag);
				if (!flag)
				{
					((Control)(object)translationCompletionRecipients).Visible = false;
				}
				if (!IsImport && !IsDecisionDone)
				{
					CallLongRunningOperationJob();
				}
				if (IsImport)
				{
					if (SPContext.Current == null && SPContext.Current.Site == null)
					{
						ULS.SendTraceTag(1638728u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImport.OnLoad: SPContext.Current is null, this operation can only be run in the context of a SharePoint site.");
						throw new InvalidOperationException();
					}
					if (IsDecisionDone)
					{
						browserWindowTitle.Text = TranslationResources.GetString("TranslationImportExportAsyncImportTitle");
						pageTitle.Text = TranslationResources.GetString("TranslationImportExportAsyncImportTitle");
						idImportDiv.Visible = false;
						idTextAndEmailDiv.Visible = true;
					}
					else
					{
						browserWindowTitle.Text = TranslationResources.GetString("TranslationImportExportImportUploadTitle");
						pageTitle.Text = TranslationResources.GetString("TranslationImportExportImportUploadTitle");
						idImportDiv.Visible = true;
						idTextAndEmailDiv.Visible = false;
						descriptionLabel.Text = string.Empty;
					}
				}
				else if (QueryString != null)
				{
					spListToExportFrom = ListName;
					SetupExportUI();
				}
				string loginName = ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).LoginName;
				if (!string.IsNullOrWhiteSpace(loginName))
				{
					translationCompletionRecipients.CommaSeparatedAccounts = loginName;
				}
				return;
			}
			ULS.SendTraceTag(1638729u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImport.OnLoad: QueryString must contain a 'type' key.");
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(1638730u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImport.OnLoad: QueryString should not be empty.");
		throw new InvalidOperationException();
	}

	protected void ButtonConfirmClicked(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (!IsDecisionDone)
		{
			CallLongRunningOperationJob();
		}
		else
		{
			CreateImportOrExportJob();
		}
	}

	protected void ButtonCancelClicked(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		CloseModalDialog();
	}

	private void CreateImportOrExportJob()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		List<string> list = new List<string>();
		foreach (PickerEntity resolvedEntity in ((EntityEditor)translationCompletionRecipients).ResolvedEntities)
		{
			PickerEntity val = resolvedEntity;
			list.Add(val.EntityData["Email"] as string);
		}
		try
		{
			if (IsImport)
			{
				if (ImportPackages != null && ImportPackages.Count > 0)
				{
					string text = SPHttpUtility.UrlKeyValueDecode(QueryString["translator"]);
					if (text == null)
					{
						text = string.Empty;
					}
					TranslationImportTimerJobDefinition.EnqueueWorkItem(list, text, ((UnsecuredLayoutsPageBase)this).Site, ((UnsecuredLayoutsPageBase)this).Web, ImportPackages);
				}
			}
			else
			{
				CultureInfo sourceLanguage = new CultureInfo(IntegerParserWrapper(QueryString["sourceLocale"]));
				CultureInfo translationLanguage = new CultureInfo(IntegerParserWrapper(QueryString["targetLocale"]));
				if (InferExport)
				{
					TranslationExportTimerJobDefinition.EnqueueInferWorkItem(list, TranslationType, sourceLanguage, translationLanguage, ListName);
				}
				else
				{
					TranslationExportTimerJobDefinition.EnqueueExplicitWorkItem(list, TranslationType, sourceLanguage, translationLanguage, ListName, ItemIds);
				}
			}
			CloseModalDialog();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1896841u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImportExport.CreateImportOrExportJob: Encountered error enqueuing work item. (Exception: {0})", ex);
			DeletePackageFiles();
			throw new SPException(ex.Message, ex);
		}
	}

	private void DeletePackageFiles()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (ImportPackages == null || ImportPackages.Count == 0)
		{
			return;
		}
		CommonUtilities.RunWithElevatedSiteAndWebEx(((UnsecuredLayoutsPageBase)this).Site, ((UnsecuredLayoutsPageBase)this).Site.RootWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
		{
			TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(elevatedSite);
			SPList val = elevatedWeb.Lists[translatableSite.TranslationPackagesLibrary.ID];
			foreach (int importPackage in ImportPackages)
			{
				SPListItem itemById = val.GetItemById(importPackage);
				SPFolder val2 = ((itemById.File != null) ? itemById.File.ParentFolder : null);
				((SPItem)itemById).Delete();
				if (val2 != null && val2.ItemCount == 0 && val2 != translatableSite.TranslationPackagesLibrary.RootFolder)
				{
					val2.Delete();
				}
			}
		});
	}

	private bool CheckQueryStringForNavigationRequest()
	{
		string text = QueryString["refreshPage"];
		string text2 = QueryString["downloadFile"];
		if (!string.IsNullOrEmpty(text))
		{
			switch (IntegerParserWrapper(text))
			{
			case 1:
				CloseModalDialogAndRefresh();
				return true;
			case 0:
				CloseModalDialog();
				return true;
			default:
				ULS.SendTraceTag(1638733u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportExport.OnLoad: Incorrect query string parameter: refreshPage");
				throw new InvalidOperationException();
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			int num = IntegerParserWrapper(text2);
			try
			{
				TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(SPContext.Current.Site);
				SPListItem itemById = translatableSite.TranslationPackagesLibrary.GetItemById(num);
				if (itemById.File == null)
				{
					ULS.SendTraceTag(1638734u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportExport.CheckQueryStringForNavigationRequest: List item does not contain file (List: {0}, ID: {1}, ", translatableSite.TranslationPackagesLibrary.ID, num);
					throw new InvalidOperationException();
				}
				string text3 = CommonUtilities.ConcatUrls(translatableSite.Site.Url, itemById.File.Url);
				((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "');window.frameElement.cancelPopUp();</script>");
				((Control)(object)this).Context.Response.Flush();
				((Control)(object)this).Context.Response.End();
				return true;
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ULS.SendTraceTag(1638735u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportExport.OnLoad: No such item in the list. (Exception: {0})", ex);
				throw new InvalidOperationException(string.Empty, ex);
			}
			catch (ArgumentException ex2)
			{
				ULS.SendTraceTag(1638736u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportExport.OnLoad: Site is not translatable. (Exception: {0})", ex2);
				throw;
			}
		}
		if (ShouldNavigateToFriendlyUrl(out var friendlyUrlTerm))
		{
			NavigateToFriendlyUrl(friendlyUrlTerm);
			return true;
		}
		return false;
	}

	private void CallLongRunningOperationJob()
	{
		JobPreprocessor processor = null;
		try
		{
			CallLongRunningOperationJobCore(out processor);
		}
		finally
		{
			if (processor != null)
			{
				processor.Dispose();
				processor = null;
			}
		}
	}

	private void CallLongRunningOperationJobCore(out JobPreprocessor processor)
	{
		ULS.SendTraceTag(1638737u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Preprocessor creation started");
		string empty = string.Empty;
		processor = null;
		if (!Guid.TryParse(referrerTermSetIdHiddenField.Value, out var result) || !Guid.TryParse(referrerTermIdHiddenField.Value, out var result2))
		{
			result = Guid.Empty;
			result2 = Guid.Empty;
		}
		RecordCollection recordCollection = new RecordCollection();
		Guid guid = Guid.Empty;
		string text = ((TextBox)(object)textBoxTranslatorName).Text;
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			if (IsImport)
			{
				List<Stream> list = new List<Stream>();
				Stream inputStream = fileInputControl.PostedFile.InputStream;
				if (inputStream != null)
				{
					list.Add(inputStream);
				}
				ULS.SendTraceTag(1638738u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Import Preprocessor creation");
				bool flag = ItemIds.Count > 0;
				try
				{
					flag &= Convert.ToBoolean(QueryString["isPage"], CultureInfo.InvariantCulture);
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(1638739u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportExport.CallLongRunningOperationJob: Incorrect query string parameter {0}. (Exception: {1})", "isPage", ex);
					throw new InvalidOperationException(string.Empty, ex);
				}
				if (flag)
				{
					processor = new ImportPreprocessor(ListName, text, list, ItemIds[0], result, result2, recordCollection);
				}
				else
				{
					processor = new ImportPreprocessor(ListName, text, list, null, result, result2, recordCollection);
				}
				ULS.SendTraceTag(1638740u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Import Preprocessor created");
			}
			else if (TranslationType == TranslationType.Machine)
			{
				ULS.SendTraceTag(1638741u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation preprocessor creation");
				processor = new TranslationPreprocessor(ListName, ItemIds, result, result2, recordCollection);
				ULS.SendTraceTag(1638742u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Translation preprocessor created");
			}
			else
			{
				ULS.SendTraceTag(1638743u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Export preprocessor creation");
				processor = new ExportPreprocessor(ListName, recordCollection, ItemIds);
				ULS.SendTraceTag(1638744u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Export preprocessor created");
			}
			guid = processor.PackageGroupId;
		}
		catch (Exception exception)
		{
			guid = ((guid != Guid.Empty) ? guid : Guid.NewGuid());
			recordCollection.Add(new BatchRecord(guid, (!IsImport) ? RecordOperation.Export : RecordOperation.Import, BatchRecordResult.BatchEnd));
			recordCollection.Add(new WorkItemRecord(guid, (!IsImport) ? RecordOperation.Export : RecordOperation.Import, WorkItemRecordResult.WorkItemFailed, 0L, text, string.Empty, TranslationType, exception));
			UpdateStateItem(recordCollection, utcNow);
			throw;
		}
		bool allowUnsafeUpdates = SPContext.Current.Web.AllowUnsafeUpdates;
		SPContext.Current.Web.AllowUnsafeUpdates = true;
		ULS.SendTraceTag(1638745u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Instantiating Long Running Operation Job");
		InstantLongRunningOperations instantLongRunningOperations = new InstantLongRunningOperations(processor.GetMemento());
		((LongRunningOperationJob)instantLongRunningOperations).NavigateWhenDoneUrl = CommonUtilities.ConcatUrls(CommonUtilities.ConcatUrls(SPContext.Current.Web.Url, SPUtility.ContextLayoutsFolder), "/TranslationImportExport.aspx?refreshPage=1");
		if (IsImport)
		{
			((LongRunningOperationJob)instantLongRunningOperations).StatusDescription = TranslationResources.GetString("ImportPreprocessorDialogMessage");
		}
		else if (TranslationType == TranslationType.Machine)
		{
			((LongRunningOperationJob)instantLongRunningOperations).StatusDescription = TranslationResources.GetString("TranslationPreprocessorDialogMessage");
		}
		else
		{
			((LongRunningOperationJob)instantLongRunningOperations).StatusDescription = TranslationResources.GetString("ExportPreprocessorDialogMessage");
		}
		ULS.SendTraceTag(1638746u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Starting Long Running Operation Job");
		empty = ((LongRunningOperationJob)instantLongRunningOperations).Start(SPContext.Current.Web);
		empty += "&DlgCancelAction=refresh";
		ULS.SendTraceTag(1638747u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Long Running Operation Job started. Navigating to the wait dialog");
		SPContext.Current.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		SPUtility.Redirect(empty, (SPRedirectFlags)0, HttpContext.Current);
	}

	private void UpdateStateItem(RecordCollection records, DateTime jobStartTime)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		CommonUtilities.RunWithElevatedSiteAndWebEx(((UnsecuredLayoutsPageBase)this).Site, ((UnsecuredLayoutsPageBase)this).Site.RootWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
		{
			SPList val = null;
			CommonUtilities.TryGetListByUrl(elevatedWeb, "Translation Status", ref val);
			if (val != null)
			{
				StateVisitor visitor = new StateVisitor(val, ((UnsecuredLayoutsPageBase)this).Web, currentUser, jobStartTime);
				records.Accept(visitor, RecordVisitOrder.None, latestSuccessesOnly: false, excludePreviouslyVisited: false);
			}
		});
	}

	private static bool IsEmailEnabled()
	{
		CachedVariationSettings val = CachedVariationSettings.CreateVariationSettings(SPContext.Current.Site);
		return val.SendNotificationEmail;
	}

	private void SetPageDescription(bool isEmailEnabled)
	{
		string empty = string.Empty;
		empty = AsyncFallbackReason switch
		{
			SyncFailureType.MTQueueFull => isEmailEnabled ? TranslationResources.GetString("TranslationImportExportMachineTranslationMTFullDescription") : TranslationResources.GetString("TranslationImportExportMachineTranslationMTFullDescriptionNoEmail"), 
			SyncFailureType.NoTranslationFields => isEmailEnabled ? TranslationResources.GetString("TranslationImportExportFirstTimeFallbackDescription") : TranslationResources.GetString("TranslationImportExportFirstTimeFallbackDescriptionNoEmail"), 
			SyncFailureType.NeedToIndexStateFields => isEmailEnabled ? TranslationResources.GetString("TranslationImportExportIndexFieldsFallbackDescription") : TranslationResources.GetString("TranslationImportExportIndexFieldsFallbackDescriptionNoEmail"), 
			SyncFailureType.XliffUnfocusedItem => isEmailEnabled ? TranslationResources.GetString("TranslationImportExportImportOutOfScopeDescription") : TranslationResources.GetString("TranslationImportExportImportOutOfScopeDescriptionNoEmail"), 
			_ => (!IsImport) ? ((TranslationType != TranslationType.Machine) ? (isEmailEnabled ? TranslationResources.GetString("TranslationImportExportExportForTranslatorDescription") : TranslationResources.GetString("TranslationImportExportExportForTranslatorDescriptionNoEmail")) : (isEmailEnabled ? TranslationResources.GetString("TranslationImportExportMachineTranslationDescription") : TranslationResources.GetString("TranslationImportExportMachineTranslationDescriptionNoEmail"))) : (isEmailEnabled ? TranslationResources.GetString("TranslationImportExportImportManyItemsDescription") : TranslationResources.GetString("TranslationImportExportImportManyItemsDescriptionNoEmail")), 
		};
		descriptionLabel.Text = empty;
	}

	private void CloseModalDialog()
	{
		((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.ApplicationInstance.CompleteRequest();
	}

	private void CloseModalDialogAndRefresh()
	{
		((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.ApplicationInstance.CompleteRequest();
	}

	private void SetReferrerFriendlyUrlTerm()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		if (((Page)this).Request.UrlReferrer == null || string.IsNullOrEmpty(((Page)this).Request.UrlReferrer.AbsolutePath) || ((BasePublishingPage)this).CurrentPublishingWeb == null)
		{
			return;
		}
		Dictionary<string, NavigationTermSet> cachedNavigationTermSets = ((BasePublishingPage)this).CurrentPublishingWeb.GetCachedNavigationTermSets(true, false, false);
		foreach (NavigationTermSet value in cachedNavigationTermSets.Values)
		{
			NavigationTerm val = value.FindTermForUrl(((Page)this).Request.UrlReferrer.AbsolutePath);
			if (val != null && (int)((NavigationTermSetItem)val).LinkType == 1)
			{
				referrerTermSetIdHiddenField.Value = ((NavigationTermSetItem)val.TermSet).Id.ToString();
				referrerTermIdHiddenField.Value = ((NavigationTermSetItem)val).Id.ToString();
				break;
			}
		}
	}

	private bool ShouldNavigateToFriendlyUrl(out NavigationTerm friendlyUrlTerm)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		friendlyUrlTerm = null;
		string text = QueryString["termSet"];
		string text2 = QueryString["term"];
		if (((BasePublishingPage)this).CurrentPublishingWeb != null && !string.IsNullOrWhiteSpace(text) && Guid.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(text2) && Guid.TryParse(text2, out var result2) && result != Guid.Empty && result2 != Guid.Empty)
		{
			Dictionary<string, NavigationTermSet> cachedNavigationTermSets = ((BasePublishingPage)this).CurrentPublishingWeb.GetCachedNavigationTermSets(true, true, false);
			foreach (NavigationTermSet value in cachedNavigationTermSets.Values)
			{
				if (((NavigationTermSetItem)value).Id == result)
				{
					NavigationTermSetLookup val = new NavigationTermSetLookup(value);
					friendlyUrlTerm = val.FindTermForId(result2);
					break;
				}
			}
		}
		return friendlyUrlTerm != null;
	}

	private void NavigateToFriendlyUrl(NavigationTerm friendlyUrlTerm)
	{
		string fullyQualifiedFriendlyUrl = FriendlyUrlUtilities.GetFullyQualifiedFriendlyUrl((NavigationTermSetItem)(object)friendlyUrlTerm, SPContext.Current.Site);
		string s = "<script type='text/javascript'>window.frameElement.navigateParent('" + fullyQualifiedFriendlyUrl + "');window.frameElement.cancelPopUp();</script>";
		((Control)(object)this).Context.Response.Write(s);
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.Response.End();
	}

	private void SetupExportUI()
	{
		idImportDiv.Visible = false;
		if (TranslationType == TranslationType.Vendor)
		{
			browserWindowTitle.Text = TranslationResources.GetString("TranslationImportExportExportForTranslatorTitle");
			pageTitle.Text = TranslationResources.GetString("TranslationImportExportExportForTranslatorTitle");
		}
		else
		{
			browserWindowTitle.Text = TranslationResources.GetString("TranslationImportExportMachineTranslationTitle");
			pageTitle.Text = TranslationResources.GetString("TranslationImportExportMachineTranslationTitle");
		}
	}

	private static int IntegerParserWrapper(string data)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(data, "data");
		try
		{
			return int.Parse(data, CultureInfo.InvariantCulture);
		}
		catch (OverflowException ex)
		{
			ULS.SendTraceTag(1638754u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportExport.IntegerParserWrapper: Incorrect query string parameter {0}. (Exception: {1})", data, ex);
			throw new InvalidOperationException(string.Empty, ex);
		}
		catch (FormatException ex2)
		{
			ULS.SendTraceTag(1638755u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportExport.IntegerParserWrapper: Incorrect query string parameter {0}. (Exception: {1})", data, ex2);
			throw new InvalidOperationException(string.Empty, ex2);
		}
	}
}
