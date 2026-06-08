using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingPageStatusIndicator : WebControl
{
	private const string StatusAnchorOnClickFormat = "var mgr = SP.Ribbon.PageManager.get_instance(); if(mgr && (mgr.get_commandDispatcher()).isCommandEnabled('{0}')) (mgr.get_commandDispatcher()).executeCommand('{0}', null); return CancelEvent(event);";

	private const string StatusScheduledAnchorOnClickFormat = "Pub.Ribbon.ManageCommands.editProperties();";

	private const string StatusAnchorOpenMarkup = "<a href=\"javascript:{{}}\" onclick=\"{0}\" style=\"text-decoration: underline\">";

	private const string StatusAnchorCloseTag = "</a>";

	private static readonly Guid PublishingPageStatusIndicatorStatusStringKillSwitch = new Guid("{EC5A02EB-EA88-457B-825F-DE31CC390000}");

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write(RenderStatusString(Page, CssClass, ID, out var _));
	}

	public static string RenderStatusString(Page page, string cssClass, string id)
	{
		string customStatusKey = null;
		return RenderStatusString(page, cssClass, id, out customStatusKey);
	}

	internal static string RenderStatusString(Page page, string cssClass, string id, out string customStatusKey)
	{
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Invalid comparison between Unknown and I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Invalid comparison between Unknown and I4
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		customStatusKey = null;
		if (!SPKillSwitch.IsActivated(PublishingPageStatusIndicatorStatusStringKillSwitch, "08/01/2017", "PublishingPageStatusIndicatorStatusString"))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingPageStatusIndicator_RenderStatusString", TaggingUtilities.ReserveTag(24129625u), TaggingUtilities.ReserveTag(24129626u), TaggingUtilities.ReserveTag(24129627u), (SPLogType)0);
			bool flag2 = true;
			try
			{
				if (SPContext.Current.ListItem == null)
				{
					stringBuilder.Append(SPHttpUtility.HtmlEncode(Resources.GetString("NoPublishingDatesDefined")));
				}
				else
				{
					if (!SPContext.RenderingFromCurrentMetainfo && SPContext.Current.File == null)
					{
						flag = true;
						stringBuilder.Append(ConsoleUtilities.GeneratePageDetailsHyperlinkOpenTag(null, page, cssClass, id));
					}
					AppendTranslationStatus(stringBuilder);
					if (page == null || WebPartManager.GetCurrentWebPartManager(page) == null || WebPartManager.GetCurrentWebPartManager(page).Personalization == null)
					{
						flag2 = false;
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24129628u), "WebPartManager is null.");
					}
					else if (WebPartManager.GetCurrentWebPartManager(page).Personalization.Scope == PersonalizationScope.User)
					{
						stringBuilder.Append(SPHttpUtility.HtmlEncode(Resources.GetString("PageStatusPersonalized")));
					}
					else if (ConsoleUtilities.CheckPermissions((SPBasePermissions)4) || (int)SPContext.Current.FileLevel == 255)
					{
						ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
						if (contextualListItemCached != null)
						{
							if (contextualListItemCached.HasFile && IsLockedAsSystem(contextualListItemCached))
							{
								stringBuilder.Append(SPHttpUtility.HtmlEncode(Resources.GetString("PageStatusCheckedOutToSystem")));
							}
							else if (contextualListItemCached.IsPublishingPage)
							{
								if (SPContext.Current.Site.CompatibilityLevel >= 15)
								{
									AppendPublishingStatusString15(stringBuilder, contextualListItemCached, out customStatusKey);
								}
								else
								{
									AppendPublishingStatusString(stringBuilder, contextualListItemCached);
								}
							}
						}
					}
				}
				if (flag)
				{
					stringBuilder.Append(ConsoleUtilities.GeneratePageDetailsHyperlinkCloseTag());
				}
			}
			catch (NullReferenceException ex)
			{
				flag2 = false;
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24129629u), ex);
				ULS.SendExceptionTag(24129630u, ULSCat.msoulscat_CMS_Publishing, ex, "PublishingPageStatusIndicator.RenderStatusString NullReferenceException.");
				stringBuilder = new StringBuilder();
			}
			if (flag2)
			{
				sPReliabilityMonitor.Success();
			}
		}
		else
		{
			if (SPContext.Current.ListItem == null)
			{
				stringBuilder.Append(SPHttpUtility.HtmlEncode(Resources.GetString("NoPublishingDatesDefined")));
			}
			else
			{
				if (!SPContext.RenderingFromCurrentMetainfo && SPContext.Current.File == null)
				{
					flag = true;
					stringBuilder.Append(ConsoleUtilities.GeneratePageDetailsHyperlinkOpenTag(null, page, cssClass, id));
				}
				AppendTranslationStatus(stringBuilder);
				if (WebPartManager.GetCurrentWebPartManager(page).Personalization.Scope == PersonalizationScope.User)
				{
					stringBuilder.Append(SPHttpUtility.HtmlEncode(Resources.GetString("PageStatusPersonalized")));
				}
				else if (ConsoleUtilities.CheckPermissions((SPBasePermissions)4) || (int)SPContext.Current.FileLevel == 255)
				{
					ICachedListItem contextualListItemCached2 = ConsoleUtilities.ContextualListItemCached;
					if (contextualListItemCached2 != null)
					{
						if (contextualListItemCached2.HasFile && IsLockedAsSystem(contextualListItemCached2))
						{
							stringBuilder.Append(SPHttpUtility.HtmlEncode(Resources.GetString("PageStatusCheckedOutToSystem")));
						}
						else if (contextualListItemCached2.IsPublishingPage)
						{
							if (SPContext.Current.Site.CompatibilityLevel >= 15)
							{
								AppendPublishingStatusString15(stringBuilder, contextualListItemCached2, out customStatusKey);
							}
							else
							{
								AppendPublishingStatusString(stringBuilder, contextualListItemCached2);
							}
						}
					}
				}
			}
			if (flag)
			{
				stringBuilder.Append(ConsoleUtilities.GeneratePageDetailsHyperlinkCloseTag());
			}
		}
		return stringBuilder.ToString();
	}

	private static void AppendPublishingStatusString(StringBuilder sb, ICachedListItem myListItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		if ((int)myListItem.Level == 255)
		{
			sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusBeingEdited"))));
		}
		else if (myListItem.ModerationStatusHasValue)
		{
			SPModerationStatusType moderationStatus = myListItem.ModerationStatus;
			if (WorkflowUtilities.IsDefaultApprovalWorkflowRunning(myListItem) && (int)moderationStatus != 0 && (int)moderationStatus != 4)
			{
				sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusPending"))));
			}
			else if ((int)moderationStatus == 3)
			{
				sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusUnderReview"))));
			}
			else if ((int)moderationStatus == 2)
			{
				sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusPending"))));
			}
			else if ((int)moderationStatus == 4)
			{
				ICachedPage cachedPage = myListItem as ICachedPage;
				DateTime dateTime = ConsoleUtilities.CorrectDate(cachedPage.StartDate.ToLocalTime());
				sb.Append(SPHttpUtility.HtmlEncode(Resources.GetFormattedString("PageStatusScheduled", SPUtility.FormatDate(ConsoleUtilities.ContextualWeb, dateTime, (SPDateFormat)0))));
				ConsoleUtilities.VerifyScheduledState();
			}
			else if ((int)moderationStatus == 1)
			{
				sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusDenied"))));
			}
			else if ((int)moderationStatus == 0)
			{
				RenderApprovedPageText(sb);
			}
		}
		else if ((int)myListItem.Level == 2)
		{
			sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusUnderReview"))));
		}
		else
		{
			RenderApprovedPageText(sb);
		}
	}

	private static void ConditionalAppend(StringBuilder sb, string text)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (!SPContext.Current.Site.IsSmallBusinessWebsite() || (int)SPContext.Current.Web.AnonymousState != 0)
		{
			sb.Append(text);
		}
	}

	private static void AppendPublishingStatusString15(StringBuilder sb, ICachedListItem myListItem, out string customStatusKey)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Invalid comparison between Unknown and I4
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Invalid comparison between Unknown and I4
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Invalid comparison between Unknown and I4
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Invalid comparison between Unknown and I4
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Invalid comparison between Unknown and I4
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		customStatusKey = null;
		if (myListItem.HasMajorVersion)
		{
			if ((int)myListItem.Level == 255)
			{
				ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusPublishedBeingEdited15", "PageStateGroupCheckin"));
				customStatusKey = GetStatusHeader("PageStatusHeaderCheckedOutToCurrentUser");
			}
			else if (myListItem.ModerationStatusHasValue)
			{
				SPModerationStatusType moderationStatus = myListItem.ModerationStatus;
				if ((WorkflowUtilities.IsDefaultApprovalWorkflowRunning(myListItem) && (int)moderationStatus != 0 && (int)moderationStatus != 4) || (int)moderationStatus == 2)
				{
					ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusPublishedPending15", "PageStateGroupApprove"));
					customStatusKey = GetStatusHeader("PageStatusHeaderWaitingForApproval");
				}
				else if ((int)moderationStatus == 3)
				{
					string commandHandler = (WorkflowUtilities.IsDefaultApprovalWorkflowConfigured(myListItem) ? "PageStateGroupSubmitForApproval" : "PageStateGroupPublish");
					ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusPublishedUnderReview15", commandHandler));
					customStatusKey = GetStatusHeader("PageStatusHeaderUnPublishedDraft");
				}
				else if ((int)moderationStatus == 4)
				{
					ICachedPage cachedPage = myListItem as ICachedPage;
					DateTime date = ConsoleUtilities.CorrectDate(cachedPage.StartDate.ToLocalTime());
					ConditionalAppend(sb, GetScheduledStatusMessage("PageStatusScheduled15"));
					customStatusKey = GetStatusHeaderWithDate("PageStatusHeaderScheduledOn", date);
					ConsoleUtilities.VerifyScheduledState();
				}
				else if ((int)moderationStatus == 1)
				{
					sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusDenied"))));
				}
				else if ((int)moderationStatus != 0)
				{
				}
			}
			else if ((int)myListItem.Level == 2)
			{
				string commandHandler2 = (WorkflowUtilities.IsDefaultApprovalWorkflowConfigured(myListItem) ? "PageStateGroupSubmitForApproval" : "PageStateGroupPublish");
				ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusPublishedUnderReview15", commandHandler2));
				customStatusKey = GetStatusHeader("PageStatusHeaderUnPublishedDraft");
			}
		}
		else if ((int)myListItem.Level == 255)
		{
			ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusBeingEdited15", "PageStateGroupCheckin"));
			customStatusKey = GetStatusHeader("PageStatusHeaderCheckedOutToCurrentUser");
		}
		else if (myListItem.ModerationStatusHasValue)
		{
			SPModerationStatusType moderationStatus2 = myListItem.ModerationStatus;
			if ((WorkflowUtilities.IsDefaultApprovalWorkflowRunning(myListItem) && (int)moderationStatus2 != 0 && (int)moderationStatus2 != 4) || (int)moderationStatus2 == 2)
			{
				ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusPending15", "PageStateGroupApprove"));
				customStatusKey = GetStatusHeader("PageStatusHeaderWaitingForApproval");
			}
			else if ((int)moderationStatus2 == 3)
			{
				string commandHandler3 = (WorkflowUtilities.IsDefaultApprovalWorkflowConfigured(myListItem) ? "PageStateGroupSubmitForApproval" : "PageStateGroupPublish");
				ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusUnderReview15", commandHandler3));
				customStatusKey = GetStatusHeader("PageStatusHeaderNotPublished");
			}
			else if ((int)moderationStatus2 == 4)
			{
				ICachedPage cachedPage2 = myListItem as ICachedPage;
				DateTime date2 = ConsoleUtilities.CorrectDate(cachedPage2.StartDate.ToLocalTime());
				ConditionalAppend(sb, GetScheduledStatusMessage("PageStatusScheduled15"));
				customStatusKey = GetStatusHeaderWithDate("PageStatusHeaderScheduledOn", date2);
				ConsoleUtilities.VerifyScheduledState();
			}
			else if ((int)moderationStatus2 == 1)
			{
				sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("PageStatusDenied"))));
			}
			else if ((int)moderationStatus2 != 0)
			{
			}
		}
		else if ((int)myListItem.Level == 2)
		{
			ConditionalAppend(sb, GetFormattedStatusMessage("PageStatusUnderReview15", "PageStateGroupPublish"));
			customStatusKey = GetStatusHeader("PageStatusHeaderNotPublished");
		}
	}

	private static string GetFormattedStatusMessage(string resourceId, string commandHandler)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "var mgr = SP.Ribbon.PageManager.get_instance(); if(mgr && (mgr.get_commandDispatcher()).isCommandEnabled('{0}')) (mgr.get_commandDispatcher()).executeCommand('{0}', null); return CancelEvent(event);", new object[1] { commandHandler });
		string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"javascript:{{}}\" onclick=\"{0}\" style=\"text-decoration: underline\">", new object[1] { text });
		return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(Resources.GetString(resourceId)), new object[2] { text2, "</a>" });
	}

	private static string GetScheduledStatusMessage(string resourceId)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "<a href=\"javascript:{{}}\" onclick=\"{0}\" style=\"text-decoration: underline\">", new object[1] { "Pub.Ribbon.ManageCommands.editProperties();" });
		return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(Resources.GetString(resourceId)), new object[2] { text, "</a>" });
	}

	private static string GetStatusHeader(string resourceId)
	{
		return SPHttpUtility.HtmlEncode(Resources.GetString(resourceId));
	}

	private static string GetStatusHeaderWithDate(string resourceId, DateTime date)
	{
		string text = SPUtility.FormatDate(ConsoleUtilities.ContextualWeb, date, (SPDateFormat)0);
		return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(Resources.GetString(resourceId)), new object[1] { text });
	}

	private static void RenderApprovedPageText(StringBuilder sb)
	{
		sb.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PageStatusLive"))));
	}

	internal static bool IsLockedAsSystem(ICachedListItem item)
	{
		bool result = false;
		if (item.CheckedOutByUserId == 1073741823 && !ConsoleUtilities.IsCheckedOutToCurrentUser(item))
		{
			result = true;
		}
		return result;
	}

	private static void AppendTranslationStatus(StringBuilder sb)
	{
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		SPSite contextualSite = ConsoleUtilities.ContextualSite;
		if (managerForContextSite == null || contextualSite == null || contextualSite.Features[SmsFeatureIds.Translation] == null)
		{
			return;
		}
		try
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached == null)
			{
				ULS.SendTraceTag(8746315u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Cached list item is null");
			}
			else
			{
				if (!(contextualListItemCached.GetFieldContents(FieldId.TranslationStatusFieldId, refetchIfFieldNotFound: true) is string text) || !contextualListItemCached.IsPublishingPage)
				{
					return;
				}
				ICachedArea cachedArea = managerForContextSite.ObjectFactory.CreateWebFromWebId(contextualListItemCached.WebId);
				if (cachedArea == null)
				{
					ULS.SendTraceTag(8746316u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Cached area is null");
					return;
				}
				string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_pending;", (string)null, checked((uint)CultureUtility.GetCultureInfo(cachedArea.Locale).LCID));
				if (text == localizedString)
				{
					if (ConsoleUtilities.ContextualList.EnableVersioning)
					{
						sb.Append(SPHttpUtility.HtmlEncode(Resources.GetString("VariationsVersionedPageOutForTranslation")));
					}
					else
					{
						sb.Append(SPHttpUtility.HtmlEncode(Resources.GetString("VariationsUnversionedPageOutForTranslation")));
					}
					sb.Append("<br/>");
				}
			}
		}
		catch (ArgumentException)
		{
		}
	}
}
