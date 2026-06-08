using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("3D3D6721-8FAA-4E5F-A21B-581EE02C8EB3")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageSandboxRequestProvider : SPUsageProvider
{
	internal const string NameOfTable = "SandboxRequests";

	internal const string SiteIdColumnName = "SiteId";

	internal const string SolutionIdColumnName = "SolutionId";

	internal const string SolutionHashColumnName = "SolutionHash";

	internal const string DurationInMsColumnName = "DurationInMs";

	internal const string WasRequestRetriedColumnName = "WasRequestRetried";

	internal const string SandboxRequestServerColumnName = "SandboxRequestServer";

	internal const string SandboxWrapperTypeColumnName = "SandboxWrapperType";

	internal const string DidRequestSucceedColumnName = "DidRequestSucceed";

	internal const string SiteFullUrlColumnName = "SiteFullUrl";

	internal const string ServerRelativeRequestUrlColumnName = "ServerRelativeRequestUrl";

	internal const int MaxSolutionHashNameLength = 44;

	private const int MaxSandboxWrapperTypeLength = 256;

	private List<SPColumnDefinition> m_Columns;

	private static SPUsageTableDefinition table;

	public static SPUsageTableDefinition TableDefinition
	{
		get
		{
			if (table == null)
			{
				SPUsageTableDefinition sPUsageTableDefinition = new SPUsageTableDefinition("SandboxRequests");
				sPUsageTableDefinition.AddColumn("SiteId", SqlDbType.UniqueIdentifier);
				sPUsageTableDefinition.AddColumn("SolutionId", SqlDbType.UniqueIdentifier);
				sPUsageTableDefinition.AddColumn("SolutionHash", SqlDbType.NVarChar, 44);
				sPUsageTableDefinition.AddColumn("DurationInMs", SqlDbType.BigInt);
				sPUsageTableDefinition.AddColumn("WasRequestRetried", SqlDbType.Bit);
				sPUsageTableDefinition.AddColumn("SandboxRequestServer", SqlDbType.NVarChar, 256);
				sPUsageTableDefinition.AddColumn("SandboxWrapperType", SqlDbType.NVarChar, 256);
				sPUsageTableDefinition.AddColumn("DidRequestSucceed", SqlDbType.Bit);
				sPUsageTableDefinition.AddColumn("SiteFullUrl", SqlDbType.NVarChar, 256);
				sPUsageTableDefinition.AddColumn("ServerRelativeRequestUrl", SqlDbType.NVarChar, 512);
				Interlocked.CompareExchange(ref table, sPUsageTableDefinition, null);
			}
			return table;
		}
	}

	public override string TableName => TableDefinition.Name;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				SPUsageTableDefinition tableDefinition = TableDefinition;
				foreach (SPUsageColumnDefinition item in tableDefinition)
				{
					if (-1 != item.Length)
					{
						list.Add(new SPColumnDefinition(item.Name, item.Type, item.Length));
					}
					else
					{
						list.Add(new SPColumnDefinition(item.Name, item.Type));
					}
				}
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPUsageSandboxRequestEntry);

	public override string Description => SPResource.GetString("SandboxRequestsUsageProviderDescription");

	public SPUsageSandboxRequestProvider()
	{
	}

	public SPUsageSandboxRequestProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPUsageSandboxRequestEntry(value);
	}
}
