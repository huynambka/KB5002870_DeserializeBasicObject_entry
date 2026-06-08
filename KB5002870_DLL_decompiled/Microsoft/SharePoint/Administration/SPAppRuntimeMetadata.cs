using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPAppRuntimeMetadata
{
	private Guid m_appInstanceId;

	private SPAppRuntimeMetadataCollection m_appRuntimeMetadataCollection;

	private bool m_dataFetched;

	private Dictionary<string, string> m_baseTokens;

	private string m_oauthAppId;

	private bool m_isUpgrading;

	private bool m_isInstalled;

	private bool m_isKilled;

	internal Guid AppInstanceId => m_appInstanceId;

	internal bool DataFetched
	{
		get
		{
			return m_dataFetched;
		}
		set
		{
			m_dataFetched = value;
		}
	}

	internal SPAppRuntimeMetadata(SPAppRuntimeMetadataCollection metadataCollection, Guid appInstanceId)
	{
		m_appInstanceId = appInstanceId;
		m_appRuntimeMetadataCollection = metadataCollection;
	}

	internal Dictionary<string, string> GetTokens()
	{
		EnsureDataFetched();
		return m_baseTokens;
	}

	internal string GetOAuthAppId()
	{
		EnsureDataFetched();
		return m_oauthAppId;
	}

	internal bool GetIsUpgrading()
	{
		EnsureDataFetched();
		return m_isUpgrading;
	}

	internal bool GetIsInstalled()
	{
		EnsureDataFetched();
		return m_isInstalled;
	}

	internal bool GetIsKilled()
	{
		EnsureDataFetched();
		return m_isKilled;
	}

	internal void SetRuntimeMetaData(string oAuthAppId, bool isUpgrading, bool isInstalled, bool isKilled)
	{
		m_oauthAppId = oAuthAppId;
		m_isUpgrading = isUpgrading;
		m_isInstalled = isInstalled;
		m_isKilled = isKilled;
	}

	internal void AddToken(string valueKey, string value)
	{
		if (m_baseTokens == null)
		{
			m_baseTokens = new Dictionary<string, string>(StringComparer.Ordinal);
		}
		m_baseTokens[valueKey] = value;
	}

	private void EnsureDataFetched()
	{
		if (!m_dataFetched)
		{
			m_appRuntimeMetadataCollection.EnsureFetchedAppInstanceIdData(m_appInstanceId);
		}
	}
}
