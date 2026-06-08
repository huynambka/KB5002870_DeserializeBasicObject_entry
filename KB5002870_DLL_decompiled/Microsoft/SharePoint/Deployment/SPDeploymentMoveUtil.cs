using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment;

internal static class SPDeploymentMoveUtil
{
	internal static void CleanupFolders(Uri[] exportObjectUris, SPUserToken userToken, DeploymentRealtimeLogger realTimeLogger)
	{
		using SPSite sPSite = new SPSite(exportObjectUris[0].ToString(), userToken);
		using (SPWeb sPWeb = sPSite.OpenWeb())
		{
			foreach (Uri uri in exportObjectUris)
			{
				List<SPFolder> list = new List<SPFolder>();
				int j = 0;
				try
				{
					SPListItem listItem;
					try
					{
						listItem = sPWeb.GetListItem(uri.AbsoluteUri);
					}
					catch (FileNotFoundException)
					{
						goto end_IL_0030;
					}
					if (listItem.Folder != null && listItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
					{
						ULS.SendTraceTag(24922274u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Prepare to cleanup folder '{0}', id '{1}'", listItem.Folder.Url, listItem.Folder.UniqueId);
						list.Add(listItem.Folder);
						for (; j < list.Count; j++)
						{
							SPFolder sPFolder = list[j];
							foreach (SPFolder subFolder in sPFolder.SubFolders)
							{
								list.Add(subFolder);
							}
						}
					}
					goto IL_0261;
					end_IL_0030:;
				}
				catch (Exception ex2)
				{
					if (DeploymentLogger.IsCatastrophicSystemError(ex2))
					{
						throw;
					}
					ULS.SendTraceTag(24922275u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "SPDeploymentMoveUtil: Failed to process object '{0}' for cleanup. Error: {1}", uri, ex2);
					LogError(DeploymentLogSeverity.Error, null, -2147213292, ex2.GetType().FullName, $"{ex2.Message} CallStack -- {ex2.StackTrace}", realTimeLogger);
					goto IL_0261;
				}
				continue;
				IL_0261:
				while (j != 0)
				{
					SPFolder sPFolder = list[j - 1];
					try
					{
						if (sPFolder.Item.ComplianceInfo.TagPolicyHold && !SPKillSwitch.IsActivated(new Guid("7a6b6437-f46f-4763-8cc9-4a94aef1d9c1"), "01/17/2018", "IgnoreComplianceInFolderDelete"))
						{
							sPFolder.RecyclebyRetention(deleteOnlyIfEmpty: true, sPFolder.ETag);
						}
						else
						{
							sPFolder.Recycle(deleteOnlyIfEmpty: true, sPFolder.ETag);
						}
					}
					catch (Exception ex3)
					{
						if (DeploymentLogger.IsCatastrophicSystemError(ex3))
						{
							throw;
						}
						ULS.SendTraceTag(24922305u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Failed to process or delete folder '{0}'. Error: [{1}]", sPFolder.Url, ex3);
						LogError(DeploymentLogSeverity.Error, sPFolder, -2147213293, ex3.GetType().FullName, $"{ex3.Message} CallStack -- {ex3.StackTrace}", realTimeLogger);
					}
					j--;
				}
			}
		}
		ULS.SendTraceTag(24922306u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished source folder cleanup for copy move operation.");
	}

	private static void LogError(DeploymentLogSeverity severity, SPFolder folder, int errorCode, string errorType, string errorMessage, DeploymentRealtimeLogger realTimeLogger)
	{
		if (realTimeLogger != null)
		{
			IDictionary<RealTimerLoggerErrorField, string> dictionary = new Dictionary<RealTimerLoggerErrorField, string>();
			if (folder != null)
			{
				dictionary.Add(RealTimerLoggerErrorField.ObjectType, SPDeploymentObjectType.Folder.ToString());
				dictionary.Add(RealTimerLoggerErrorField.Url, folder.Url);
				dictionary.Add(RealTimerLoggerErrorField.Id, folder.UniqueId.ToString());
				dictionary.Add(RealTimerLoggerErrorField.SourceListItemIntId, folder.CanonicalId);
			}
			if (errorCode != 0)
			{
				dictionary[RealTimerLoggerErrorField.ErrorCode] = errorCode.ToString();
			}
			if (!string.IsNullOrEmpty(errorType))
			{
				dictionary[RealTimerLoggerErrorField.ErrorType] = errorType;
			}
			if (!string.IsNullOrEmpty(errorMessage))
			{
				dictionary[RealTimerLoggerErrorField.Message] = errorMessage;
			}
			realTimeLogger.LogJobError(severity.ToString(), dictionary);
		}
	}
}
