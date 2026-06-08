using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[DataContract(Name = "DatabaseMoniker", Namespace = "urn:schemas-microsoft-com:analysis-services:1.0:databasemoniker")]
public sealed class DatabaseMoniker : IExtensibleDataObject
{
	[DataContract(Name = "ClusterDatabaseLocator", Namespace = "urn:schemas-microsoft-com:analysis-services:1.0:clusterdatabaselocator")]
	private sealed class ClusterDatabaseLocator : IExtensibleDataObject
	{
		[DataMember(Name = "ManagementEndpointUrl", IsRequired = true)]
		public string ManagementEendpointUrl { get; set; }

		[DataMember(Name = "VirtualServer", IsRequired = true)]
		public string VirtualServer { get; private set; }

		[DataMember(Name = "DatabaseName", IsRequired = true)]
		public string DatabaseName { get; private set; }

		public ExtensionDataObject ExtensionData { get; set; }

		public ClusterDatabaseLocator(string mgmtEpUrl, string vs, string dbName)
		{
			ManagementEendpointUrl = mgmtEpUrl;
			VirtualServer = vs;
			DatabaseName = dbName;
		}

		public override string ToString()
		{
			return $"MgmtEp={ManagementEendpointUrl}, Vs={VirtualServer}, Db={DatabaseName}";
		}

		public bool IsValid()
		{
			if (ManagementEendpointUrl != null && VirtualServer != null)
			{
				return DatabaseName != null;
			}
			return false;
		}
	}

	[DataMember(Name = "DatabaseLocator")]
	private ClusterDatabaseLocator m_databaseLocator;

	public string VirtualServer => m_databaseLocator.VirtualServer;

	public string DatabaseName => m_databaseLocator.DatabaseName;

	public string ManagementEndpointUrl
	{
		get
		{
			return m_databaseLocator.ManagementEendpointUrl;
		}
		set
		{
			m_databaseLocator.ManagementEendpointUrl = value;
		}
	}

	public ExtensionDataObject ExtensionData { get; set; }

	public DatabaseMoniker(string mgmtEpUrl, string vs, string dbName)
	{
		m_databaseLocator = new ClusterDatabaseLocator(mgmtEpUrl, vs, dbName);
	}

	public override string ToString()
	{
		return $"DbLocator({m_databaseLocator})";
	}

	public bool IsValid()
	{
		if (m_databaseLocator != null)
		{
			return m_databaseLocator.IsValid();
		}
		return false;
	}
}
