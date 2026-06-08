using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageSandboxRequestEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_siteId;

	private Guid m_solutionId;

	private string m_solutionHash;

	private long m_durationInMs;

	private bool m_wasRequestRetried;

	private string m_sandboxedRequestServer;

	private string m_sandboxWrapperType;

	private bool m_didRequestSucceed;

	private string m_siteFullUrl;

	private string m_serverRelativeRequestUrl;

	public override Type ParentType => typeof(SPUsageSandboxRequestProvider);

	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			m_siteId = value;
		}
	}

	public Guid SolutionId
	{
		get
		{
			return m_solutionId;
		}
		set
		{
			m_solutionId = value;
		}
	}

	public string SolutionHash
	{
		get
		{
			return m_solutionHash;
		}
		set
		{
			m_solutionHash = value;
		}
	}

	public long DurationInMs
	{
		get
		{
			return m_durationInMs;
		}
		set
		{
			m_durationInMs = value;
		}
	}

	public bool WasRequestRetried
	{
		get
		{
			return m_wasRequestRetried;
		}
		set
		{
			m_wasRequestRetried = value;
		}
	}

	public string SandboxedRequestServer
	{
		get
		{
			return m_sandboxedRequestServer;
		}
		set
		{
			m_sandboxedRequestServer = value;
		}
	}

	public string SandboxWrapperType
	{
		get
		{
			return m_sandboxWrapperType;
		}
		set
		{
			m_sandboxWrapperType = value;
		}
	}

	public bool DidRequestSucceed
	{
		get
		{
			return m_didRequestSucceed;
		}
		set
		{
			m_didRequestSucceed = value;
		}
	}

	public string SiteFullUrl
	{
		get
		{
			return m_siteFullUrl;
		}
		set
		{
			m_siteFullUrl = value;
		}
	}

	public string ServerRelativeRequestUrl
	{
		get
		{
			return m_serverRelativeRequestUrl;
		}
		set
		{
			m_serverRelativeRequestUrl = value;
		}
	}

	public SPUsageSandboxRequestEntry()
	{
	}

	public SPUsageSandboxRequestEntry(object[] value)
		: base(value)
	{
		m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SiteId"].Position];
		m_solutionId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SolutionId"].Position];
		m_solutionHash = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SolutionHash"].Position];
		m_durationInMs = (long)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["DurationInMs"].Position];
		m_wasRequestRetried = (bool)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["WasRequestRetried"].Position];
		m_sandboxedRequestServer = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SandboxRequestServer"].Position];
		m_sandboxWrapperType = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SandboxWrapperType"].Position];
		m_didRequestSucceed = (bool)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["DidRequestSucceed"].Position];
		m_siteFullUrl = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SiteFullUrl"].Position];
		m_serverRelativeRequestUrl = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["ServerRelativeRequestUrl"].Position];
	}

	public SPUsageSandboxRequestEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out m_siteId);
		info.TryGetValue<Guid>("SolutionId", out m_solutionId);
		info.TryGetValue<string>("SolutionHash", out m_solutionHash);
		info.TryGetValue<long>("DurationInMs", out m_durationInMs);
		info.TryGetValue<bool>("WasRequestRetried", out m_wasRequestRetried);
		info.TryGetValue<string>("SandboxRequestServer", out m_sandboxedRequestServer);
		info.TryGetValue<string>("SandboxWrapperType", out m_sandboxWrapperType);
		info.TryGetValue<bool>("DidRequestSucceed", out m_didRequestSucceed);
		info.TryGetValue<string>("SiteFullUrl", out m_siteFullUrl);
		info.TryGetValue<string>("ServerRelativeRequestUrl", out m_serverRelativeRequestUrl);
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", m_siteId);
		info.AddValue("SolutionId", m_solutionId);
		info.AddValue("SolutionHash", m_solutionHash);
		info.AddValue("DurationInMs", m_durationInMs);
		info.AddValue("WasRequestRetried", m_wasRequestRetried);
		info.AddValue("SandboxRequestServer", m_sandboxedRequestServer);
		info.AddValue("SandboxWrapperType", m_sandboxWrapperType);
		info.AddValue("DidRequestSucceed", m_didRequestSucceed);
		info.AddValue("SiteFullUrl", m_siteFullUrl);
		info.AddValue("ServerRelativeRequestUrl", m_serverRelativeRequestUrl);
	}
}
