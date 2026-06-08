using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000680 RID: 1664
	internal class SPAppRuntimeMetadataCollection
	{
		// Token: 0x060041A7 RID: 16807 RVA: 0x0020C1DE File Offset: 0x0020A3DE
		internal SPAppRuntimeMetadataCollection(SPSite site)
		{
			this.m_site = site;
			this.m_appRuntimeMetadataDictionary = new Dictionary<Guid, SPAppRuntimeMetadata>();
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x0020C204 File Offset: 0x0020A404
		internal void RegisterAppInstanceId(Guid appInstanceId)
		{
			SPAppRuntimeMetadata spappRuntimeMetadata;
			if (!this.m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out spappRuntimeMetadata))
			{
				lock (this.m_syncRoot)
				{
					if (!this.m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out spappRuntimeMetadata))
					{
						spappRuntimeMetadata = new SPAppRuntimeMetadata(this, appInstanceId);
						this.m_appRuntimeMetadataDictionary.Add(appInstanceId, spappRuntimeMetadata);
					}
				}
			}
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x0020C274 File Offset: 0x0020A474
		internal static void GetUrlTokens(SPWeb web, Guid appInstanceId, out string appWebUrl, out string remoteAppUrl)
		{
			appWebUrl = null;
			remoteAppUrl = null;
			SPAppRuntimeMetadataCollection appRuntimeMetadataCollection = web.Site.AppRuntimeMetadataCollection;
			Dictionary<string, string> dictionary = null;
			if (appRuntimeMetadataCollection != null)
			{
				appRuntimeMetadataCollection.RegisterAppInstanceId(appInstanceId);
				appRuntimeMetadataCollection.EnsureFetchedAppInstanceIdData(appInstanceId);
				SPAppRuntimeMetadata appInstanceIdData = appRuntimeMetadataCollection.GetAppInstanceIdData(appInstanceId);
				if (appInstanceIdData != null)
				{
					dictionary = appInstanceIdData.GetTokens();
				}
			}
			if (dictionary != null)
			{
				remoteAppUrl = (dictionary.ContainsKey("remoteAppUrl") ? dictionary["remoteAppUrl"] : null);
				appWebUrl = (dictionary.ContainsKey("appWebUrl") ? dictionary["appWebUrl"] : null);
				return;
			}
			ULS.SendTraceTag(2102925U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "trying to get app tokens for site: {0} Unable to load app tokens from appInstanceId: {1}", new object[]
			{
				web.ID.ToString(),
				appInstanceId
			});
		}

		// Token: 0x060041AA RID: 16810 RVA: 0x0020C338 File Offset: 0x0020A538
		internal SPAppRuntimeMetadata GetAppInstanceIdData(Guid appInstanceId)
		{
			SPAppRuntimeMetadata spappRuntimeMetadata;
			if (!this.m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out spappRuntimeMetadata))
			{
				spappRuntimeMetadata = null;
			}
			return spappRuntimeMetadata;
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x0020C358 File Offset: 0x0020A558
		internal void EnsureFetchedAppInstanceIdData(Guid appInstanceIdCaller)
		{
			lock (this.m_syncRoot)
			{
				SqlSession sqlSession = this.m_site.SqlSession;
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetRuntimeMetadata(new Guid?(this.m_site.ID), out tvpArrayOfGuids))
				{
					foreach (Guid guid in this.m_appRuntimeMetadataDictionary.Keys)
					{
						SPAppRuntimeMetadata spappRuntimeMetadata = this.m_appRuntimeMetadataDictionary[guid];
						if (!spappRuntimeMetadata.DataFetched)
						{
							tvpArrayOfGuids.Add(guid);
							spappRuntimeMetadata.DataFetched = true;
						}
					}
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid2 = (Guid)sqlDataReader["AppInstanceId"];
							string text = sqlDataReader["OAuthAppId"] as string;
							bool flag2 = (bool)sqlDataReader["IsUpgrading"];
							bool flag3 = (bool)sqlDataReader["IsInstalled"];
							bool flag4 = (bool)sqlDataReader["IsKilled"];
							this.AddAppInstanceData(guid2, text, flag2, flag3, flag4);
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								Guid guid3 = (Guid)sqlDataReader["AppInstanceId"];
								string text2 = sqlDataReader["ValueKey"] as string;
								string text3 = sqlDataReader["Value"] as string;
								if (string.Compare(text2, "appWebUrl", StringComparison.OrdinalIgnoreCase) == 0)
								{
									if (string.IsNullOrEmpty(text3))
									{
										ULS.SendTraceTag(2154767U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AppWebUrlToken doesn't have an associated web. AppInstanceId: {0}", new object[] { guid3 });
										continue;
									}
									string[] array = text3.Split(new char[] { '|' });
									if (2 == array.Length)
									{
										text3 = this.m_site.BuildFullAppWebUrl(array[0], array[1]);
									}
								}
								this.AddAppInstanceToken(guid3, text2, text3);
							}
						}
					}
				}
			}
		}

		// Token: 0x060041AC RID: 16812 RVA: 0x0020C5E8 File Offset: 0x0020A7E8
		private void AddAppInstanceData(Guid appInstanceId, string oauthAppId, bool isUpgrading, bool isInstalled, bool isKilled)
		{
			SPAppRuntimeMetadata spappRuntimeMetadata = null;
			if (this.m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out spappRuntimeMetadata))
			{
				spappRuntimeMetadata.SetRuntimeMetaData(oauthAppId, isUpgrading, isInstalled, isKilled);
			}
		}

		// Token: 0x060041AD RID: 16813 RVA: 0x0020C614 File Offset: 0x0020A814
		private void AddAppInstanceToken(Guid appInstanceId, string valueKey, string value)
		{
			SPAppRuntimeMetadata spappRuntimeMetadata;
			if (this.m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out spappRuntimeMetadata))
			{
				spappRuntimeMetadata.AddToken(valueKey, value);
			}
		}

		// Token: 0x04002A3E RID: 10814
		private SPSite m_site;

		// Token: 0x04002A3F RID: 10815
		private Dictionary<Guid, SPAppRuntimeMetadata> m_appRuntimeMetadataDictionary;

		// Token: 0x04002A40 RID: 10816
		private object m_syncRoot = new object();
	}
}
