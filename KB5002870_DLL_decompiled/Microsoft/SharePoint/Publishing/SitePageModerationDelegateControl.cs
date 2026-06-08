using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.GlobalEnums;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing;

internal sealed class SitePageModerationDelegateControl : Control, IFormDelegateControlSource
{
	private const string ListItem = "ListItem";

	private const string ModerationComments = "ModerationComments";

	private const string ModerationStatus = "ModerationStatus";

	private static Dictionary<string, Type> expectedArguments = new Dictionary<string, Type>
	{
		{
			"ListItem",
			typeof(SPListItem)
		},
		{
			"ModerationStatus",
			typeof(SPModerationStatusType)
		}
	};

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		if (objOfInterest == null)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageModerationDelegateControl.OnFormSave", TaggingUtilities.ReserveTag(24965837u), TaggingUtilities.ReserveTag(24965838u), TaggingUtilities.ReserveTag(24965839u), SPComponentId.Publishing, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_SetModerationStatus, (SPLogType)0);
		try
		{
			Dictionary<string, object> arguments = objOfInterest as Dictionary<string, object>;
			if (!ValidateArguments(arguments))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24965840u), "SitePageModerationDelegateControl::OnFormSave : invalid arguments");
				return;
			}
			GetArguments(arguments, out var listItem, out var comments, out var moderationStatus);
			if ((int)moderationStatus == 1 || (int)moderationStatus == 0)
			{
				listItem.ModerationInformation.Status = moderationStatus;
				listItem.ModerationInformation.Comment = comments;
				((SPItem)listItem).Update();
			}
			if ((int)moderationStatus == 0)
			{
				try
				{
					SitePageCollection sitePageCollection = new SitePageCollection();
					SitePage.PromoteIfRequired(sitePageCollection.GetById(((SPItem)listItem).ID).ListItem, useSystemUpdate: true);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(TaggingUtilities.ReserveTag(36714721u), ULSCat.msoulscat_CMS_Publishing, ex);
				}
			}
			else
			{
				if ((int)moderationStatus == 4)
				{
					throw new NotSupportedException();
				}
				if ((int)moderationStatus == 2)
				{
					listItem.File.Publish(comments);
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24965841u), ex2);
			throw;
		}
	}

	private void GetArguments(Dictionary<string, object> arguments, out SPListItem listItem, out string comments, out SPModerationStatusType moderationStatus)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		listItem = (SPListItem)arguments["ListItem"];
		moderationStatus = (SPModerationStatusType)(int)(SPModerationStatusType)arguments["ModerationStatus"];
		if (arguments["ModerationComments"] != null)
		{
			comments = arguments["ModerationComments"].ToString();
		}
		else
		{
			comments = string.Empty;
		}
	}

	private bool ValidateArguments(Dictionary<string, object> arguments)
	{
		if (arguments == null)
		{
			return false;
		}
		foreach (KeyValuePair<string, Type> expectedArgument in expectedArguments)
		{
			if (!arguments.ContainsKey(expectedArgument.Key) || arguments[expectedArgument.Key].GetType() != expectedArguments[expectedArgument.Key])
			{
				return false;
			}
		}
		if (arguments.ContainsKey("ModerationComments") && arguments["ModerationComments"] != null)
		{
			return arguments["ModerationComments"].GetType() == typeof(string);
		}
		return true;
	}
}
