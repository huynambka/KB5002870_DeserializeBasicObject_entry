using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class UpdateVariationsAction : ConsoleAction, ICallbackEventHandler
{
	[DataContract]
	internal class JsonUpdatePageVariation
	{
		[DataMember]
		internal string url;
	}

	private const string UpdateVariationsPostBackEventArgument = "updateVariationsPage";

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeFalse | AuthoringStates.IsPublishingSiteTrue | AuthoringStates.CheckedInVersionExistsTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)2;

	public override string NavigateUrl => "javascript:" + UpdateVariationPostBack();

	public UpdateVariationsAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UpdateVariations"));
	}

	private static bool enqueuePageVariationsUpdateJob(string webUrl, string sourcePageUrl, int itemId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		bool ret = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(webUrl);
			try
			{
				SPWeb elevatedWeb = val.OpenWeb();
				try
				{
					CachedVariationSettings variationSettings = CachedVariationSettings.CreateVariationSettings(val);
					ret = TargetVariationsAreAvailable(elevatedWeb, variationSettings, itemId);
					VariationWorkItemHelper.EnqueuePropagatePageWorkItem(val, elevatedWeb, itemId, VariationJobType.SyncPagesButtonClick, DateTime.UtcNow, null);
					SecurityUtilities.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
					{
						using (new ThreadCultureScope(variationSettings.RootWebLocale, variationSettings.RootWebUICulture))
						{
							IVariationsLog variationsLog = VariationsLogFactory.CreateLogger(Resources.GetString("VariationsSpawnPagesBackgroundJobTitle"), LongRunningOperationJob.OperationType.VariationPagePropagation, elevatedWeb);
							variationsLog.AddSuccess(Resources.GetFormattedString("PropagateVariationPagesJobSubmitted", sourcePageUrl));
							variationsLog.CloseSiteAndWeb();
						}
					});
				}
				finally
				{
					if (elevatedWeb != null)
					{
						((IDisposable)elevatedWeb).Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return ret;
	}

	private static bool TargetVariationsAreAvailable(SPWeb sourceWeb, CachedVariationSettings variationSettings, int itemId)
	{
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(sourceWeb);
		PublishingPage publishingPage = publishingWeb.GetPublishingPage(itemId);
		bool result = false;
		foreach (VariationLabel spawnedLabel in variationSettings.SpawnedLabels)
		{
			string variationUrl = publishingPage.GetVariationUrl(spawnedLabel);
			if (!string.IsNullOrEmpty(variationUrl))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_00f2: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!(eventArgument == "updateVariationsPage"))
		{
			return;
		}
		try
		{
			SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
			int iD = ((SPItem)contextualListItem).ID;
			PublishingPage publishingPage = PublishingPage.GetPublishingPage(contextualListItem);
			PublishingWeb publishingWeb = publishingPage.PublishingWeb;
			string url = publishingWeb.Url;
			string url2 = publishingPage.Url;
			string text = CommonUtilities.ConcatUrls(url, url2);
			string text2 = CommonUtilities.ConcatUrls(publishingWeb.Web.ServerRelativeUrl, url2);
			enqueuePageVariationsUpdateJob(url, url2, iD);
			string secondPart = string.Format(CultureInfo.InvariantCulture, SubmitVariationsPage.submitVariationsPageUrl, new object[3]
			{
				SPHttpUtility.UrlKeyValueEncode(text2),
				SPHttpUtility.UrlKeyValueEncode(SubmitVariationsPage.submitVariationTypeUpdatePage),
				SPHttpUtility.UrlKeyValueEncode(text)
			});
			secondPart = CommonUtilities.ConcatUrls(SPUtility.GetWebLayoutsFolder(publishingWeb.Web), secondPart);
			SPUtility.Redirect(secondPart, (SPRedirectFlags)0, Context);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459554u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to Update Page Variation", ((Exception)(object)ex2).Message);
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
		//IL_0067: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		try
		{
			SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
			int iD = ((SPItem)contextualListItem).ID;
			PublishingPage publishingPage = PublishingPage.GetPublishingPage(contextualListItem);
			PublishingWeb publishingWeb = publishingPage.PublishingWeb;
			if (enqueuePageVariationsUpdateJob(publishingWeb.Url, publishingPage.Url, iD))
			{
				return "OK";
			}
			return "VariationsListUpdateNoTargetVariations";
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1672347u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to Update Page Variation", ((Exception)(object)ex2).Message);
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
		return "fail";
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
			if (contextualListItemCached is ICachedPage { IsMarkedAsInVariationSourceHierarchy: false })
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

	internal string UpdateVariationPostBack()
	{
		return Page.ClientScript.GetPostBackEventReference(this, "updateVariationsPage");
	}

	internal string UpdateVariationCallback()
	{
		return Page.ClientScript.GetCallbackEventReference(this, "''", "Pub.Ribbon.PubCommands.variationsUpdateCallbackComplete", string.Empty);
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		JsonUpdatePageVariation jsonUpdatePageVariation = new JsonUpdatePageVariation();
		if (ConsoleUtilities.ContextualSite.CompatibilityLevel < 15)
		{
			jsonUpdatePageVariation.url = UpdateVariationPostBack();
		}
		else
		{
			jsonUpdatePageVariation.url = UpdateVariationCallback();
		}
		jsonUpdatePageVariation.OutputJson(Page, "updatePageVariation");
	}
}
