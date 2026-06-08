using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Administration;

internal static class SPServiceCallUsageFields
{
	internal static readonly SPServiceCallUsageField ID = new SPServiceCallUsageField(0, "ID", SqlDbType.NVarChar);

	internal static readonly SPServiceCallUsageField ParentID = new SPServiceCallUsageField(1, "ParentID", SqlDbType.NVarChar);

	internal static readonly SPServiceCallUsageField Action = new SPServiceCallUsageField(2, "Action", SqlDbType.NVarChar);

	internal static readonly SPServiceCallUsageField ClientDuration = new SPServiceCallUsageField(3, "ClientDuration", SqlDbType.Int);

	internal static readonly SPServiceCallUsageField ServerDuration = new SPServiceCallUsageField(4, "ServerDuration", SqlDbType.Int);

	internal static readonly SPServiceCallUsageField ServerName = new SPServiceCallUsageField(5, "ServerName", SqlDbType.NVarChar);

	internal static IList<SPColumnDefinition> BuildColumnDefinitionList()
	{
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(ID.GetColumnDefinition());
		list.Add(ParentID.GetColumnDefinition());
		list.Add(Action.GetColumnDefinition());
		list.Add(ClientDuration.GetColumnDefinition());
		list.Add(ServerDuration.GetColumnDefinition());
		list.Add(ServerName.GetColumnDefinition());
		return list;
	}
}
