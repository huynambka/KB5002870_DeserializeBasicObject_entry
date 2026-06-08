using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal sealed class SPManifestInfo : SPAutoSerializingObject
{
	[Persisted]
	private Guid m_ManifestId;

	[Persisted]
	private string m_Project;

	[Persisted]
	private bool m_IsLive;

	[Persisted]
	private bool m_IsDogfood;

	[Persisted]
	private int m_EntryState;

	[Persisted]
	private string m_Data;

	[Persisted]
	private int m_DeploymentPercentage;

	[Persisted]
	private DateTime m_CreateDate;

	[Persisted]
	private string m_RowKey;

	[Persisted]
	private ManifestType m_Type;

	[DataMember]
	internal Guid ManifestId
	{
		get
		{
			return m_ManifestId;
		}
		set
		{
			m_ManifestId = value;
		}
	}

	[DataMember]
	internal string Project
	{
		get
		{
			return m_Project;
		}
		set
		{
			m_Project = value;
		}
	}

	[DataMember]
	internal bool IsLive
	{
		get
		{
			return m_IsLive;
		}
		set
		{
			m_IsLive = value;
		}
	}

	[DataMember]
	internal bool IsDogfood
	{
		get
		{
			return m_IsDogfood;
		}
		set
		{
			m_IsDogfood = value;
		}
	}

	[DataMember]
	internal int EntryState
	{
		get
		{
			return m_EntryState;
		}
		set
		{
			m_EntryState = value;
		}
	}

	[DataMember]
	internal string Data
	{
		get
		{
			return m_Data;
		}
		set
		{
			m_Data = value;
		}
	}

	[DataMember]
	internal int DeploymentPercentage
	{
		get
		{
			return m_DeploymentPercentage;
		}
		set
		{
			m_DeploymentPercentage = value;
		}
	}

	[DataMember(Name = "CreateDate")]
	internal string CreateDateString
	{
		get
		{
			return m_CreateDate.ToString();
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_CreateDate = DateTime.Parse(value, CultureInfo.InvariantCulture);
			}
		}
	}

	internal DateTime CreateDate
	{
		get
		{
			return m_CreateDate;
		}
		set
		{
			m_CreateDate = value;
		}
	}

	[DataMember]
	internal string RowKey
	{
		get
		{
			return m_RowKey;
		}
		set
		{
			m_RowKey = value;
		}
	}

	[DataMember]
	internal ManifestType Type
	{
		get
		{
			return m_Type;
		}
		set
		{
			m_Type = value;
		}
	}
}
