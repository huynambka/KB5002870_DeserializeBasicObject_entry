using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "3FF47EA9-4E65-426A-87A9-10918521FFEE")]
public class DeletedPublishedAssignment : PJClientCallable
{
	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(3)
	{
		{ "ASSN_UID", "Id" },
		{ "PROJ_UID", "ProjectId" },
		{ "DELETED_DATE", "DeletedDate" }
	});

	internal DeletedAssignmentsDataSet.AssignmentsRow AssignmentsRow { get; set; }

	[ClientCallableProperty]
	public Guid Id => AssignmentsRow.ASSN_UID;

	[ClientCallableProperty]
	public Guid ProjectId => AssignmentsRow.PROJ_UID;

	[ClientCallableProperty]
	public DateTime DeletedDate => AssignmentsRow.DELETED_DATE;

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;
}
