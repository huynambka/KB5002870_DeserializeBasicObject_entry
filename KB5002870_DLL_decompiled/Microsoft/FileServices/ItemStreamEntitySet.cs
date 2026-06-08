using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", CollectionChildItemType = typeof(ItemStream), RequiredRight = ResourceRight.None, ServerTypeId = "369E9B23-3E27-4965-8B15-1A68338374CC", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionIndexerMethodClientName = "GetByName", OnRESTfulQueryingMethodName = "GetRESTfulQueryResult")]
internal sealed class ItemStreamEntitySet : IEnumerable<ItemStream>, IEnumerable
{
	private Drive m_drive;

	private SPFile m_file;

	private string m_fileId;

	private SPFileLevel? m_fileLevelOverride;

	private SPFileVersion m_fileVersion;

	private string m_versionLabel;

	private string m_hostUrl;

	private IDictionary<string, ItemStream> m_itemStreamList;

	internal IDictionary<string, ItemStream> ItemStreamList
	{
		get
		{
			if (m_itemStreamList == null)
			{
				m_itemStreamList = new Dictionary<string, ItemStream>();
				string versionLabel = (m_fileLevelOverride.HasValue ? m_fileLevelOverride.ToString() : m_versionLabel);
				string text = UrlHelper.GenerateItemStreamUrl(m_hostUrl, m_drive, m_fileId, versionLabel);
				if (m_file != null)
				{
					m_itemStreamList = FileItemStreamHelper.EnumerateFileItemStreams(m_file, text, m_fileLevelOverride);
				}
				else
				{
					string url = SPUrlUtility.CombineUrl(new string[3] { text, "content", "streamContent" });
					m_itemStreamList = new Dictionary<string, ItemStream> { 
					{
						"content",
						new ItemStream("content", Guid.Empty, 0u, url, m_fileVersion)
					} };
				}
			}
			return m_itemStreamList;
		}
	}

	internal ItemStreamEntitySet(Drive drive, SPFileVersion fileVersion, string fileId, string versionLabel, string hostUrl)
		: this(drive, null, fileId, versionLabel, hostUrl, fileVersion)
	{
	}

	internal ItemStreamEntitySet(Drive drive, SPFile file, string fileId, string versionLabel, string hostUrl, SPFileVersion fileVersion = null, SPFileLevel? fileLevelOverride = null)
	{
		m_drive = drive;
		m_file = file;
		m_fileId = fileId;
		m_fileLevelOverride = fileLevelOverride;
		m_fileVersion = fileVersion;
		m_versionLabel = versionLabel;
		m_hostUrl = hostUrl;
	}

	public IEnumerator<ItemStream> GetEnumerator()
	{
		return ItemStreamList.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public ItemStream GetByName(string name)
	{
		string versionLabel = (m_fileLevelOverride.HasValue ? m_fileLevelOverride.ToString() : m_versionLabel);
		string url = UrlHelper.GenerateItemStreamUrl(m_hostUrl, m_drive, m_fileId, versionLabel, name);
		if (m_file != null)
		{
			return new ItemStream(name, url, m_file, m_fileVersion, m_fileLevelOverride);
		}
		return new ItemStream(name, url, m_fileVersion);
	}

	internal void GetRESTfulQueryResult(RESTfulQuery query)
	{
		GetEnumerator();
	}
}
