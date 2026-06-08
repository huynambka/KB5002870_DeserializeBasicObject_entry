using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "TeamChannelManager", ServerTypeId = "9C3B73DF-2147-4E44-AFF6-DAF69B75EF2B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPTeamChannelManager
{
	private static Guid s_AddTeamChannelKillSwitch = new Guid("4B492DE1-3450-463C-AFE6-6CD3CD9B170B");

	private static Guid s_PromoteTeamChannelKillSwitch = new Guid("A6F4A700-B954-40D6-9BDE-C2C977FF7361");

	private static string MKEY_TeamChannelUrl = "vti_teamchannelurl";

	internal static string TeamChannelProgId = "Team.Channel";

	[ClientCallableMethod(IsBeta = true)]
	public static SPFolder AddTeamChannel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath parentFolderPath, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath newFolderPath, string teamChannelUrl)
	{
		if (SPKillSwitch.IsActivated(s_AddTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
		{
			return null;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddTeamChannel", TaggingUtilities.ReserveTag(36827485u), TaggingUtilities.ReserveTag(36827486u), TaggingUtilities.ReserveTag(36827487u));
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827488u), "No Web");
				return null;
			}
			SPFolder folder = SPContext.Current.Web.GetFolder(parentFolderPath);
			if (folder == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827489u), "No folder");
				return null;
			}
			SPList parentList = folder.ParentList;
			if (parentList == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827490u), "No List");
				return null;
			}
			SPListItem sPListItem = parentList.CreateContainerDocument(newFolderPath, folder, TeamChannelProgId);
			bool flag = false;
			string fullName = typeof(SPTeamChanneLEventReceiver).FullName;
			string fullName2 = typeof(SPTeamChanneLEventReceiver).Assembly.FullName;
			foreach (SPEventReceiverDefinition eventReceiver in parentList.EventReceivers)
			{
				if (eventReceiver.Class == fullName && eventReceiver.Assembly == fullName2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				parentList.EventReceivers.Add(SPEventReceiverType.ItemDeleting, fullName2, fullName);
				parentList.EventReceivers.Add(SPEventReceiverType.ItemUpdating, fullName2, fullName);
			}
			SetTeamChannelUrl(sPListItem.Folder, teamChannelUrl);
			sPListItem.Folder.Update();
			sPReliabilityMonitor.Success();
			return sPListItem.Folder;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(36827491u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during AddTeamChannel call. FolderPath is {0}.", newFolderPath.DecodedUrl);
			throw;
		}
	}

	[ClientCallableMethod(Name = "PromoteToTeamChannelById", IsBeta = true)]
	public static bool PromoteToTeamChannel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] Guid folderId, string teamChannelUrl, string channelName)
	{
		if (SPKillSwitch.IsActivated(s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
		{
			return false;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PromoteToTeamChannelWithFolderId", TaggingUtilities.ReserveTag(36827520u), TaggingUtilities.ReserveTag(36827521u), TaggingUtilities.ReserveTag(36827522u));
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827523u), "No Web");
				return false;
			}
			return PromoteToTeamChannelInternal(sPReliabilityMonitor, SPContext.Current.Web.GetFolder(folderId), teamChannelUrl, channelName);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(36827526u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during PromoteToTeamChannel call. FolderId is {0}.", folderId);
			throw;
		}
	}

	[ClientCallableMethod(Name = "PromoteToTeamChannelByPath", IsBeta = true)]
	public static bool PromoteToTeamChannel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath folderPath, string teamChannelUrl, string channelName)
	{
		if (SPKillSwitch.IsActivated(s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
		{
			return false;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PromoteToTeamChanneWithFolderpath", TaggingUtilities.ReserveTag(37038162u), TaggingUtilities.ReserveTag(37038163u), TaggingUtilities.ReserveTag(37038164u));
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37038165u), "No Web");
				return false;
			}
			return PromoteToTeamChannelInternal(sPReliabilityMonitor, SPContext.Current.Web.GetFolder(folderPath), teamChannelUrl, channelName);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(37038166u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during PromoteToTeamChannel call. FolderPath is {0}.", folderPath.DecodedUrl);
			throw;
		}
	}

	[ClientCallableMethod(Name = "DemoteTeamChannelByPath", IsBeta = true)]
	public static bool DemoteTeamChannel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath folderPath)
	{
		if (SPKillSwitch.IsActivated(s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
		{
			return false;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DemoteTeamChannelWithFolderPath", TaggingUtilities.ReserveTag(36827527u), TaggingUtilities.ReserveTag(36827528u), TaggingUtilities.ReserveTag(36827529u));
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37038167u), "No folder");
				return false;
			}
			return DemoteTeamChannelInternal(sPReliabilityMonitor, SPContext.Current.Web.GetFolder(folderPath));
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(36827533u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during DemoteTeamChannel call. FolderPath is {0}.", folderPath.DecodedUrl);
			throw;
		}
	}

	[ClientCallableMethod(Name = "DemoteTeamChannelById", IsBeta = true)]
	public static bool DemoteTeamChannel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] Guid folderId)
	{
		if (SPKillSwitch.IsActivated(s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
		{
			return false;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DemoteTeamChannelWithFolderId", TaggingUtilities.ReserveTag(37038168u), TaggingUtilities.ReserveTag(37038169u), TaggingUtilities.ReserveTag(37038170u));
		try
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37038171u), "No Web");
				return false;
			}
			return DemoteTeamChannelInternal(sPReliabilityMonitor, SPContext.Current.Web.GetFolder(folderId));
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(37038172u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during DemoteTeamChannel call. FolderId is {0}.", folderId);
			throw;
		}
	}

	private static bool PromoteToTeamChannelInternal(SPReliabilityMonitor monitor, SPFolder currentFolder, string channelUrl, string channelName)
	{
		if (currentFolder == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827524u), "No folder");
			return false;
		}
		if (!string.IsNullOrEmpty(currentFolder.Item.ProgId))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827525u), "can't convert to teamchannel with existing progid " + currentFolder.Item.ProgId);
			throw new NotSupportedException("Can't convert folde with exsting ProgId to Team Channel");
		}
		SetTeamChannelUrl(currentFolder, channelUrl);
		currentFolder.Update();
		currentFolder.Item.ProgId = TeamChannelProgId;
		if (!string.IsNullOrEmpty(channelName))
		{
			currentFolder.Item["FileLeafRef"] = channelName;
		}
		currentFolder.Item.Update();
		monitor.Success();
		return true;
	}

	private static bool DemoteTeamChannelInternal(SPReliabilityMonitor monitor, SPFolder currentFolder)
	{
		if (currentFolder == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827531u), "No folder");
			return false;
		}
		if (currentFolder.Item.ProgId != TeamChannelProgId)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827532u), "No Team channel");
			throw new NotSupportedException("Not Team Channel");
		}
		currentFolder.Item.ProgId = "";
		currentFolder.Item.Update();
		monitor.Success();
		return true;
	}

	internal static bool IsTeamChannel(SPFolder folder)
	{
		if (folder.Exists)
		{
			return folder.ProgID == TeamChannelProgId;
		}
		return false;
	}

	private static void SetTeamChannelUrl(SPFolder folder, string url)
	{
		folder.Properties[MKEY_TeamChannelUrl] = url;
	}
}
