using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserProfileADImportUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "UserProfileADImport";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "UserProfileADImport";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("ImportStartTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("DcName", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("ImportEndTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("ImportSuccessCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ImportFailureCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ImportIgnoredCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ImportTimeSpentInDirectory", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ImportTimeSpentInProfile", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ImportTimeSpentInDefrag", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ImportDefragCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ImportMaxDefragTime", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RetrySuccessCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RetryFailureCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RetryIgnoredCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RetryTimeSpentInDirectory", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("RetryTimeSpentInProfile", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("Message1", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("Message2", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("Message3", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("Message4", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("Message5", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("Message6", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("Message7", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("Message8", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("NumTenants", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("NumOUs", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ExportAdds", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ExportDeletes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ExportUpdates", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("TotalUsersInDB", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("TotalGroupsInDB", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("TerminationCode", SqlDbType.TinyInt));
				list.Add(new SPColumnDefinition("TotalUsersImported", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("TotalGroupsImported", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPUserProfileADImportUsageEntry);

	public override string Description => SPResource.GetString("SPUserProfileADImportUsageDefinitionDescription");

	public static SPUserProfileADImportUsageDefinition Local => SPUsageDefinition.GetLocal<SPUserProfileADImportUsageDefinition>();

	public SPUserProfileADImportUsageDefinition()
	{
	}

	public SPUserProfileADImportUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPUserProfileADImportUsageEntry(value);
	}
}
