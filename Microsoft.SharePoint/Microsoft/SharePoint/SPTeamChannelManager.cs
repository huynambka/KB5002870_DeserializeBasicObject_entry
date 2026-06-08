using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F21 RID: 7969
	[ClientCallableType(Name = "TeamChannelManager", ServerTypeId = "9C3B73DF-2147-4E44-AFF6-DAF69B75EF2B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPTeamChannelManager
	{
		// Token: 0x06013C0B RID: 80907 RVA: 0x007A9A10 File Offset: 0x007A7C10
		[ClientCallableMethod(IsBeta = true)]
		public static SPFolder AddTeamChannel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath parentFolderPath, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath newFolderPath, string teamChannelUrl)
		{
			if (SPKillSwitch.IsActivated(SPTeamChannelManager.s_AddTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
			{
				return null;
			}
			SPFolder spfolder;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddTeamChannel", TaggingUtilities.ReserveTag(36827485U), TaggingUtilities.ReserveTag(36827486U), TaggingUtilities.ReserveTag(36827487U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current == null || SPContext.Current.Web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827488U), "No Web", null);
						spfolder = null;
					}
					else
					{
						SPFolder folder = SPContext.Current.Web.GetFolder(parentFolderPath);
						if (folder == null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827489U), "No folder", null);
							spfolder = null;
						}
						else
						{
							SPList parentList = folder.ParentList;
							if (parentList == null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827490U), "No List", null);
								spfolder = null;
							}
							else
							{
								SPListItem splistItem = parentList.CreateContainerDocument(newFolderPath, folder, SPTeamChannelManager.TeamChannelProgId);
								bool flag = false;
								string fullName = typeof(SPTeamChanneLEventReceiver).FullName;
								string fullName2 = typeof(SPTeamChanneLEventReceiver).Assembly.FullName;
								foreach (object obj in parentList.EventReceivers)
								{
									SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
									if (speventReceiverDefinition.Class == fullName && speventReceiverDefinition.Assembly == fullName2)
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
								SPTeamChannelManager.SetTeamChannelUrl(splistItem.Folder, teamChannelUrl);
								splistItem.Folder.Update();
								spreliabilityMonitor.Success(null);
								spfolder = splistItem.Folder;
							}
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(36827491U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during AddTeamChannel call. FolderPath is {0}.", new object[] { newFolderPath.DecodedUrl });
					throw;
				}
			}
			return spfolder;
		}

		// Token: 0x06013C0C RID: 80908 RVA: 0x007A9C60 File Offset: 0x007A7E60
		[ClientCallableMethod(Name = "PromoteToTeamChannelById", IsBeta = true)]
		public static bool PromoteToTeamChannel([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid folderId, string teamChannelUrl, string channelName)
		{
			if (SPKillSwitch.IsActivated(SPTeamChannelManager.s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
			{
				return false;
			}
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PromoteToTeamChannelWithFolderId", TaggingUtilities.ReserveTag(36827520U), TaggingUtilities.ReserveTag(36827521U), TaggingUtilities.ReserveTag(36827522U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current == null || SPContext.Current.Web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827523U), "No Web", null);
						flag = false;
					}
					else
					{
						flag = SPTeamChannelManager.PromoteToTeamChannelInternal(spreliabilityMonitor, SPContext.Current.Web.GetFolder(folderId), teamChannelUrl, channelName);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(36827526U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during PromoteToTeamChannel call. FolderId is {0}.", new object[] { folderId });
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06013C0D RID: 80909 RVA: 0x007A9D54 File Offset: 0x007A7F54
		[ClientCallableMethod(Name = "PromoteToTeamChannelByPath", IsBeta = true)]
		public static bool PromoteToTeamChannel([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath folderPath, string teamChannelUrl, string channelName)
		{
			if (SPKillSwitch.IsActivated(SPTeamChannelManager.s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
			{
				return false;
			}
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PromoteToTeamChanneWithFolderpath", TaggingUtilities.ReserveTag(37038162U), TaggingUtilities.ReserveTag(37038163U), TaggingUtilities.ReserveTag(37038164U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current == null || SPContext.Current.Web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37038165U), "No Web", null);
						flag = false;
					}
					else
					{
						flag = SPTeamChannelManager.PromoteToTeamChannelInternal(spreliabilityMonitor, SPContext.Current.Web.GetFolder(folderPath), teamChannelUrl, channelName);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(37038166U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during PromoteToTeamChannel call. FolderPath is {0}.", new object[] { folderPath.DecodedUrl });
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06013C0E RID: 80910 RVA: 0x007A9E48 File Offset: 0x007A8048
		[ClientCallableMethod(Name = "DemoteTeamChannelByPath", IsBeta = true)]
		public static bool DemoteTeamChannel([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath folderPath)
		{
			if (SPKillSwitch.IsActivated(SPTeamChannelManager.s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
			{
				return false;
			}
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DemoteTeamChannelWithFolderPath", TaggingUtilities.ReserveTag(36827527U), TaggingUtilities.ReserveTag(36827528U), TaggingUtilities.ReserveTag(36827529U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current == null || SPContext.Current.Web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37038167U), "No folder", null);
						flag = false;
					}
					else
					{
						flag = SPTeamChannelManager.DemoteTeamChannelInternal(spreliabilityMonitor, SPContext.Current.Web.GetFolder(folderPath));
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(36827533U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during DemoteTeamChannel call. FolderPath is {0}.", new object[] { folderPath.DecodedUrl });
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06013C0F RID: 80911 RVA: 0x007A9F38 File Offset: 0x007A8138
		[ClientCallableMethod(Name = "DemoteTeamChannelById", IsBeta = true)]
		public static bool DemoteTeamChannel([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid folderId)
		{
			if (SPKillSwitch.IsActivated(SPTeamChannelManager.s_PromoteTeamChannelKillSwitch, "03/14/2018", "AddTeamChannel method"))
			{
				return false;
			}
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DemoteTeamChannelWithFolderId", TaggingUtilities.ReserveTag(37038168U), TaggingUtilities.ReserveTag(37038169U), TaggingUtilities.ReserveTag(37038170U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPContext.Current == null || SPContext.Current.Web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(37038171U), "No Web", null);
						flag = false;
					}
					else
					{
						flag = SPTeamChannelManager.DemoteTeamChannelInternal(spreliabilityMonitor, SPContext.Current.Web.GetFolder(folderId));
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(37038172U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failure during DemoteTeamChannel call. FolderId is {0}.", new object[] { folderId });
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06013C10 RID: 80912 RVA: 0x007AA028 File Offset: 0x007A8228
		private static bool PromoteToTeamChannelInternal(SPReliabilityMonitor monitor, SPFolder currentFolder, string channelUrl, string channelName)
		{
			if (currentFolder == null)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827524U), "No folder", null);
				return false;
			}
			if (!string.IsNullOrEmpty(currentFolder.Item.ProgId))
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827525U), "can't convert to teamchannel with existing progid " + currentFolder.Item.ProgId, null);
				throw new NotSupportedException("Can't convert folde with exsting ProgId to Team Channel");
			}
			SPTeamChannelManager.SetTeamChannelUrl(currentFolder, channelUrl);
			currentFolder.Update();
			currentFolder.Item.ProgId = SPTeamChannelManager.TeamChannelProgId;
			if (!string.IsNullOrEmpty(channelName))
			{
				currentFolder.Item["FileLeafRef"] = channelName;
			}
			currentFolder.Item.Update();
			monitor.Success(null);
			return true;
		}

		// Token: 0x06013C11 RID: 80913 RVA: 0x007AA0DC File Offset: 0x007A82DC
		private static bool DemoteTeamChannelInternal(SPReliabilityMonitor monitor, SPFolder currentFolder)
		{
			if (currentFolder == null)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827531U), "No folder", null);
				return false;
			}
			if (currentFolder.Item.ProgId != SPTeamChannelManager.TeamChannelProgId)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(36827532U), "No Team channel", null);
				throw new NotSupportedException("Not Team Channel");
			}
			currentFolder.Item.ProgId = "";
			currentFolder.Item.Update();
			monitor.Success(null);
			return true;
		}

		// Token: 0x06013C12 RID: 80914 RVA: 0x007AA15F File Offset: 0x007A835F
		internal static bool IsTeamChannel(SPFolder folder)
		{
			return folder.Exists && folder.ProgID == SPTeamChannelManager.TeamChannelProgId;
		}

		// Token: 0x06013C13 RID: 80915 RVA: 0x007AA17B File Offset: 0x007A837B
		private static void SetTeamChannelUrl(SPFolder folder, string url)
		{
			folder.Properties[SPTeamChannelManager.MKEY_TeamChannelUrl] = url;
		}

		// Token: 0x0400CEF3 RID: 52979
		private static Guid s_AddTeamChannelKillSwitch = new Guid("4B492DE1-3450-463C-AFE6-6CD3CD9B170B");

		// Token: 0x0400CEF4 RID: 52980
		private static Guid s_PromoteTeamChannelKillSwitch = new Guid("A6F4A700-B954-40D6-9BDE-C2C977FF7361");

		// Token: 0x0400CEF5 RID: 52981
		private static string MKEY_TeamChannelUrl = "vti_teamchannelurl";

		// Token: 0x0400CEF6 RID: 52982
		internal static string TeamChannelProgId = "Team.Channel";
	}
}
