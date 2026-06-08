using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("B3B83AED-F915-4377-A06E-10107C6F9E01")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFileUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "FileUsage";

	private List<SPColumnDefinition> m_Columns;

	public override bool UsageDatabaseEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override string TableName => "FileUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("Url", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("Partition", SqlDbType.TinyInt));
				list.Add(new SPColumnDefinition("OperationType", SqlDbType.NVarChar, 2000));
				list.Add(new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("WebApplicationId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("PreviousFileSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("NewFileSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ExistingDataMaintained", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("NewDataCopied", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ExistingSubgraphsMaintained", SqlDbType.Int));
				list.Add(new SPColumnDefinition("NewNodesAdded", SqlDbType.Int));
				list.Add(new SPColumnDefinition("FirstLevelUnitsOfChange", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TotalUnitsOfChangeCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Roundtrips", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Queries", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ReadBlobsFounds", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ReadBlobsNotFound", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ReadBlobBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("EffectiveReadBlobBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ChangeQueriedBlobs", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ChangeQueriedBlobBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("Updates", SqlDbType.Int));
				list.Add(new SPColumnDefinition("WrittenBlobs", SqlDbType.Int));
				list.Add(new SPColumnDefinition("WrittenBlobBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("EffectiveWrittenBlobBytes", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPFileUsageDefinition);

	public static SPFileUsageDefinition Local => SPUsageDefinition.GetLocal<SPFileUsageDefinition>();

	public override string Description => SPResource.GetString("SPFileUsageDefinitionDescription");

	public SPFileUsageDefinition()
	{
	}

	public SPFileUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPFileUsageEntry(value);
	}
}
