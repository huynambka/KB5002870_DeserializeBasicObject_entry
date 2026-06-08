using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PullPageVariationsAction : ConsoleAction, ICallbackEventHandler
{
	[DataContract]
	internal class JsonPullPageVariation
	{
		[DataMember]
		internal string url;
	}

	private const string PullPagePostBackEventArgument = "pullVariationsSourcePage";

	public override AuthoringStates RequiredStates => AuthoringStates.CheckedOutVersionExistsFalse | AuthoringStates.InEditModeFalse | AuthoringStates.IsPublishingSiteTrue | AuthoringStates.CheckedInVersionExistsTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)2;

	public override string NavigateUrl => "javascript:" + PullPagePostBack();

	public PullPageVariationsAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PullPage"));
	}

	private static bool enqueuePullPageVariationsJob(string webUrl, string sourcePageUrl, SPListItem currentItem)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		int itemID = 0;
		SPUser currentUser = currentItem.Web.CurrentUser;
		bool success = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(webUrl);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					string text = CommonUtilities.ConcatUrls(val2.Url, currentItem.Url);
					SPListItem listItem = val2.GetListItem(text);
					PublishingPage publishingPage = PublishingPage.GetPublishingPage(listItem);
					ReadOnlyCollection<VariationLabel> labels = new ReadOnlyCollection<VariationLabel>(new List<VariationLabel> { publishingPage.Label });
					PublishingPage sourceVariation = publishingPage.GetSourceVariation();
					SPWeb val3 = null;
					if (sourceVariation != null)
					{
						val3 = sourceVariation.ListItem.Web;
					}
					if (sourceVariation != null && sourceVariation.ListItem.DoesUserHavePermissions(currentUser, (SPBasePermissions)1))
					{
						itemID = ((SPItem)sourceVariation.ListItem).ID;
						VariationWorkItemHelper.EnqueuePropagatePageWorkItem(val3.Site, val3, ((SPItem)sourceVariation.ListItem).ID, VariationJobType.SyncPagePullPage, DateTime.UtcNow, labels);
						CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(val);
						using (new ThreadCultureScope(cachedVariationSettings.RootWebLocale, cachedVariationSettings.RootWebUICulture))
						{
							IVariationsLog variationsLog = VariationsLogFactory.CreateLogger(Resources.GetString("VariationsSpawnPagesBackgroundJobTitle"), LongRunningOperationJob.OperationType.VariationPagePropagation, val2);
							variationsLog.AddSuccess(Resources.GetFormattedString("PullPageJobSubmitted", sourcePageUrl));
							variationsLog.CloseSiteAndWeb();
						}
						success = true;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return success;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0151: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!(eventArgument == "pullVariationsSourcePage"))
		{
			return;
		}
		try
		{
			SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
			string url = contextualListItem.Web.Url;
			string empty = string.Empty;
			string text = string.Empty;
			string text2 = string.Empty;
			SPSite val = new SPSite(url);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					string text3 = CommonUtilities.ConcatUrls(val2.Url, contextualListItem.Url);
					SPListItem listItem = val2.GetListItem(text3);
					PublishingPage publishingPage = PublishingPage.GetPublishingPage(listItem);
					PublishingWeb publishingWeb = publishingPage.PublishingWeb;
					empty = publishingPage.Url;
					text = CommonUtilities.ConcatUrls(url, empty);
					text2 = CommonUtilities.ConcatUrls(publishingWeb.Web.ServerRelativeUrl, empty);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (enqueuePullPageVariationsJob(url, text, contextualListItem))
			{
				string secondPart = string.Format(CultureInfo.InvariantCulture, SubmitVariationsPage.submitVariationsPageUrl, new object[3]
				{
					SPHttpUtility.UrlKeyValueEncode(text2),
					SPHttpUtility.UrlKeyValueEncode(SubmitVariationsPage.submitVariationTypeUpdatePage),
					SPHttpUtility.UrlKeyValueEncode(text)
				});
				secondPart = CommonUtilities.ConcatUrls(SPUtility.GetWebLayoutsFolder(contextualListItem.Web), secondPart);
				SPUtility.Redirect(secondPart, (SPRedirectFlags)0, Context);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(129168u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Console: Failed to Pull Page from the Source of Variation", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "declinePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		//IL_00f7: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		bool flag = false;
		try
		{
			SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
			string url = contextualListItem.Web.Url;
			string empty = string.Empty;
			string sourcePageUrl = string.Empty;
			SPSite val = new SPSite(url);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					string text = CommonUtilities.ConcatUrls(val2.Url, contextualListItem.Url);
					SPListItem listItem = val2.GetListItem(text);
					PublishingPage publishingPage = PublishingPage.GetPublishingPage(listItem);
					empty = publishingPage.Url;
					sourcePageUrl = CommonUtilities.ConcatUrls(url, empty);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (enqueuePullPageVariationsJob(url, sourcePageUrl, contextualListItem))
			{
				return string.Format(CultureInfo.CurrentCulture, Resources.GetString("VariationsPullPageSuccessfullyEnqueued"));
			}
			return string.Format(CultureInfo.CurrentCulture, Resources.GetString("VariationsPullPageSourcePageDeleted"));
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1855586u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to Update Page Variation", ((Exception)(object)ex2).Message);
			return string.Format(CultureInfo.CurrentCulture, Resources.GetString("VariationsPullPageFailed"));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (!ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			return false;
		}
		ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached == null)
		{
			return false;
		}
		try
		{
			if (contextualListItemCached is ICachedPage { IsMarkedAsInVariationSourceHierarchy: not false })
			{
				return false;
			}
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (SPException)
		{
			return false;
		}
		AuthoringStates currentState2 = ConsoleNode.CurrentState(Page);
		return ConsoleNode.IsValidStateForNode(RequiredStates, currentState2);
	}

	internal string PullPagePostBack()
	{
		return Page.ClientScript.GetPostBackEventReference(this, "pullVariationsSourcePage");
	}

	internal string PullPageCallback()
	{
		return Page.ClientScript.GetCallbackEventReference(this, "''", "Pub.Ribbon.PubCommands.pullPageCallbackComplete", string.Empty);
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		JsonPullPageVariation jsonPullPageVariation = new JsonPullPageVariation();
		if (ConsoleUtilities.ContextualSite.CompatibilityLevel < 15)
		{
			jsonPullPageVariation.url = PullPagePostBack();
		}
		else
		{
			jsonPullPageVariation.url = PullPageCallback();
		}
		jsonPullPageVariation.OutputJson(Page, "pullPageVariation");
	}
}
