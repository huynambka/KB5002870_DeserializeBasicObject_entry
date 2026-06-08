namespace Microsoft.Office.DocumentManagement.DocumentSets;

public struct DocumentSetVersionItem
{
	private int m_InternalId;

	private string m_Title;

	private string m_VersionLabel;

	private string m_ItemUrl;

	private string m_LinkToDocumentUrl;

	private bool m_IsItemFound;

	public int InternalId
	{
		get
		{
			return m_InternalId;
		}
		set
		{
			m_InternalId = value;
		}
	}

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	public string VersionLabel
	{
		get
		{
			return m_VersionLabel;
		}
		set
		{
			m_VersionLabel = value;
		}
	}

	public string ItemUrl
	{
		get
		{
			return m_ItemUrl;
		}
		set
		{
			m_ItemUrl = value;
		}
	}

	public string LinkToDocumentUrl
	{
		get
		{
			return m_LinkToDocumentUrl;
		}
		set
		{
			m_LinkToDocumentUrl = value;
		}
	}

	public bool IsItemFound
	{
		get
		{
			return m_IsItemFound;
		}
		set
		{
			m_IsItemFound = value;
		}
	}
}
