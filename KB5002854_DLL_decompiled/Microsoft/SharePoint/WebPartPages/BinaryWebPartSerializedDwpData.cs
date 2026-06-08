using System;

namespace Microsoft.SharePoint.WebPartPages;

internal class BinaryWebPartSerializedDwpData : IBinaryWebPartDatabaseSerializedData
{
	private byte[] m_sharedData;

	private byte[] m_userData;

	private string[] m_links;

	private SerializationMode m_serializationMode;

	private bool m_sharedDataSet;

	private bool m_userDataSet;

	private bool m_sharedLinkDataSet;

	internal BinaryWebPartSerializedDwpData(SerializationMode serializationMode)
	{
		m_serializationMode = serializationMode;
	}

	internal void SetSharedData(byte[] sharedData)
	{
		m_sharedDataSet = true;
		m_sharedData = sharedData;
	}

	internal void SetUserData(byte[] userData)
	{
		m_userDataSet = true;
		m_userData = userData;
	}

	internal void SetSharedDataLinks(string[] links)
	{
		m_sharedLinkDataSet = true;
		m_links = links;
	}

	byte[] IBinaryWebPartDatabaseSerializedData.GetSharedData()
	{
		if (!m_sharedDataSet || SerializationMode.UserAndShared != m_serializationMode)
		{
			throw new InvalidOperationException();
		}
		return m_sharedData;
	}

	byte[] IBinaryWebPartDatabaseSerializedData.GetUserData()
	{
		if (!m_userDataSet)
		{
			throw new InvalidOperationException();
		}
		return m_userData;
	}

	string[] IBinaryWebPartDatabaseSerializedData.GetSharedDataLinks()
	{
		if (!m_sharedLinkDataSet || SerializationMode.UserAndShared != m_serializationMode)
		{
			throw new InvalidOperationException();
		}
		return m_links;
	}
}
