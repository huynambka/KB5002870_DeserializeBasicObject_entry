using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPAppRuntimeMetadataCollection
{
	private SPSite m_site;

	private Dictionary<Guid, SPAppRuntimeMetadata> m_appRuntimeMetadataDictionary;

	private object m_syncRoot = new object();

	internal SPAppRuntimeMetadataCollection(SPSite site)
	{
		m_site = site;
		m_appRuntimeMetadataDictionary = new Dictionary<Guid, SPAppRuntimeMetadata>();
	}

	internal void RegisterAppInstanceId(Guid appInstanceId)
	{
		if (m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out var value))
		{
			return;
		}
		lock (m_syncRoot)
		{
			if (!m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out value))
			{
				value = new SPAppRuntimeMetadata(this, appInstanceId);
				m_appRuntimeMetadataDictionary.Add(appInstanceId, value);
			}
		}
	}

	internal static void GetUrlTokens(SPWeb web, Guid appInstanceId, out string appWebUrl, out string remoteAppUrl)
	{
		appWebUrl = null;
		remoteAppUrl = null;
		SPAppRuntimeMetadataCollection appRuntimeMetadataCollection = web.Site.AppRuntimeMetadataCollection;
		SPAppRuntimeMetadata sPAppRuntimeMetadata = null;
		Dictionary<string, string> dictionary = null;
		if (appRuntimeMetadataCollection != null)
		{
			appRuntimeMetadataCollection.RegisterAppInstanceId(appInstanceId);
			appRuntimeMetadataCollection.EnsureFetchedAppInstanceIdData(appInstanceId);
			sPAppRuntimeMetadata = appRuntimeMetadataCollection.GetAppInstanceIdData(appInstanceId);
			if (sPAppRuntimeMetadata != null)
			{
				dictionary = sPAppRuntimeMetadata.GetTokens();
			}
		}
		if (dictionary != null)
		{
			remoteAppUrl = (dictionary.ContainsKey("remoteAppUrl") ? dictionary["remoteAppUrl"] : null);
			appWebUrl = (dictionary.ContainsKey("appWebUrl") ? dictionary["appWebUrl"] : null);
		}
		else
		{
			ULS.SendTraceTag(2102925u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "trying to get app tokens for site: {0} Unable to load app tokens from appInstanceId: {1}", web.ID.ToString(), appInstanceId);
		}
	}

	internal SPAppRuntimeMetadata GetAppInstanceIdData(Guid appInstanceId)
	{
		if (!m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out var value))
		{
			return null;
		}
		return value;
	}

	internal void EnsureFetchedAppInstanceIdData(Guid appInstanceIdCaller)
	{
		lock (m_syncRoot)
		{
			SqlSession sqlSession = m_site.SqlSession;
			SPStoredProceduresContent.tvpArrayOfGuids AppInstanceIds;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetRuntimeMetadata(m_site.ID, out AppInstanceIds);
			foreach (Guid key in m_appRuntimeMetadataDictionary.Keys)
			{
				SPAppRuntimeMetadata sPAppRuntimeMetadata = m_appRuntimeMetadataDictionary[key];
				if (!sPAppRuntimeMetadata.DataFetched)
				{
					AppInstanceIds.Add(key);
					sPAppRuntimeMetadata.DataFetched = true;
				}
			}
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				Guid appInstanceId = (Guid)sqlDataReader["AppInstanceId"];
				string oauthAppId = sqlDataReader["OAuthAppId"] as string;
				bool isUpgrading = (bool)sqlDataReader["IsUpgrading"];
				bool isInstalled = (bool)sqlDataReader["IsInstalled"];
				bool isKilled = (bool)sqlDataReader["IsKilled"];
				AddAppInstanceData(appInstanceId, oauthAppId, isUpgrading, isInstalled, isKilled);
			}
			if (!sqlDataReader.NextResult())
			{
				return;
			}
			while (sqlDataReader.Read())
			{
				Guid guid = (Guid)sqlDataReader["AppInstanceId"];
				string text = sqlDataReader["ValueKey"] as string;
				string text2 = sqlDataReader["Value"] as string;
				if (string.Compare(text, "appWebUrl", StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(2154767u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AppWebUrlToken doesn't have an associated web. AppInstanceId: {0}", guid);
						continue;
					}
					string[] array = text2.Split('|');
					if (2 == array.Length)
					{
						text2 = m_site.BuildFullAppWebUrl(array[0], array[1]);
					}
				}
				AddAppInstanceToken(guid, text, text2);
			}
		}
	}

	private void AddAppInstanceData(Guid appInstanceId, string oauthAppId, bool isUpgrading, bool isInstalled, bool isKilled)
	{
		SPAppRuntimeMetadata value = null;
		if (m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out value))
		{
			value.SetRuntimeMetaData(oauthAppId, isUpgrading, isInstalled, isKilled);
		}
	}

	private void AddAppInstanceToken(Guid appInstanceId, string valueKey, string value)
	{
		if (m_appRuntimeMetadataDictionary.TryGetValue(appInstanceId, out var value2))
		{
			value2.AddToken(valueKey, value);
		}
	}
}
