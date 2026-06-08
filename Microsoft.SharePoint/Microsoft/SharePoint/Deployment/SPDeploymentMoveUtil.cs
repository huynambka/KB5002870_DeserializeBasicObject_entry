using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001810 RID: 6160
	internal static class SPDeploymentMoveUtil
	{
		// Token: 0x0600FE6A RID: 65130 RVA: 0x00641324 File Offset: 0x0063F524
		internal static void CleanupFolders(Uri[] exportObjectUris, SPUserToken userToken, DeploymentRealtimeLogger realTimeLogger)
		{
			using (SPSite spsite = new SPSite(exportObjectUris[0].ToString(), userToken))
			{
				using (SPWeb spweb = spsite.OpenWeb())
				{
					int i = 0;
					while (i < exportObjectUris.Length)
					{
						Uri uri = exportObjectUris[i];
						List<SPFolder> list = new List<SPFolder>();
						int j = 0;
						SPFolder spfolder;
						try
						{
							SPListItem listItem;
							try
							{
								listItem = spweb.GetListItem(uri.AbsoluteUri);
							}
							catch (FileNotFoundException)
							{
								goto IL_0268;
							}
							if (listItem.Folder != null && listItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
							{
								ULS.SendTraceTag(24922274U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Prepare to cleanup folder '{0}', id '{1}'", new object[]
								{
									listItem.Folder.Url,
									listItem.Folder.UniqueId
								});
								list.Add(listItem.Folder);
								while (j < list.Count)
								{
									spfolder = list[j];
									foreach (object obj in spfolder.SubFolders)
									{
										SPFolder spfolder2 = (SPFolder)obj;
										list.Add(spfolder2);
									}
									j++;
								}
							}
							goto IL_0261;
						}
						catch (Exception ex)
						{
							if (DeploymentLogger.IsCatastrophicSystemError(ex))
							{
								throw;
							}
							ULS.SendTraceTag(24922275U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "SPDeploymentMoveUtil: Failed to process object '{0}' for cleanup. Error: {1}", new object[] { uri, ex });
							SPDeploymentMoveUtil.LogError(DeploymentLogSeverity.Error, null, -2147213292, ex.GetType().FullName, string.Format("{0} CallStack -- {1}", ex.Message, ex.StackTrace), realTimeLogger);
							goto IL_0261;
						}
						goto IL_018B;
						IL_0268:
						i++;
						continue;
						IL_0261:
						if (j == 0)
						{
							goto IL_0268;
						}
						IL_018B:
						spfolder = list[j - 1];
						try
						{
							if (spfolder.Item.ComplianceInfo.TagPolicyHold && !SPKillSwitch.IsActivated(new Guid("7a6b6437-f46f-4763-8cc9-4a94aef1d9c1"), "01/17/2018", "IgnoreComplianceInFolderDelete"))
							{
								spfolder.RecyclebyRetention(true, spfolder.ETag);
							}
							else
							{
								spfolder.Recycle(true, spfolder.ETag);
							}
						}
						catch (Exception ex2)
						{
							if (DeploymentLogger.IsCatastrophicSystemError(ex2))
							{
								throw;
							}
							ULS.SendTraceTag(24922305U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Failed to process or delete folder '{0}'. Error: [{1}]", new object[] { spfolder.Url, ex2 });
							SPDeploymentMoveUtil.LogError(DeploymentLogSeverity.Error, spfolder, -2147213293, ex2.GetType().FullName, string.Format("{0} CallStack -- {1}", ex2.Message, ex2.StackTrace), realTimeLogger);
						}
						j--;
						goto IL_0261;
					}
				}
				ULS.SendTraceTag(24922306U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished source folder cleanup for copy move operation.");
			}
		}

		// Token: 0x0600FE6B RID: 65131 RVA: 0x0064166C File Offset: 0x0063F86C
		private static void LogError(DeploymentLogSeverity severity, SPFolder folder, int errorCode, string errorType, string errorMessage, DeploymentRealtimeLogger realTimeLogger)
		{
			if (realTimeLogger == null)
			{
				return;
			}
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
