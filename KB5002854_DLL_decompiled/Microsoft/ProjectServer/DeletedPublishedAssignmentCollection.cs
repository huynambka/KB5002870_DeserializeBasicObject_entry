using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "45C9D9BB-B585-4222-807C-35365FAB0F70", CollectionChildItemType = typeof(DeletedPublishedAssignment))]
public class DeletedPublishedAssignmentCollection : PJClientCallable, IEnumerable<DeletedPublishedAssignment>, IEnumerable
{
	private Lazy<IEnumerable<DeletedPublishedAssignment>> _deletedAssignmentList;

	public IEnumerator<DeletedPublishedAssignment> GetEnumerator()
	{
		return _deletedAssignmentList.Value.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal static DeletedPublishedAssignmentCollection Instance(DateTime deletedDate)
	{
		return PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new DeletedPublishedAssignmentCollection().GetDeletedPublishedAssignments(deletedDate)).Value;
	}

	private DeletedAssignmentsDataSet InitDeletedAssignmentsData(DateTime deletedDate)
	{
		return CallPSITag(0u, (PSI psi) => psi.CSOMWebService.ReadDeletedAssignments(deletedDate));
	}

	private DeletedPublishedAssignmentCollection()
	{
	}

	private DeletedPublishedAssignmentCollection GetDeletedPublishedAssignments(DateTime deletedDate)
	{
		Lazy<DeletedAssignmentsDataSet> _deletedAssignmentsData = new Lazy<DeletedAssignmentsDataSet>(() => InitDeletedAssignmentsData(deletedDate));
		_deletedAssignmentList = new Lazy<IEnumerable<DeletedPublishedAssignment>>(() => (from r in _deletedAssignmentsData.Value.Assignments.OfType<DeletedAssignmentsDataSet.AssignmentsRow>()
			select CreateDeletedAssignment(r)).ToList());
		return this;
	}

	private DeletedPublishedAssignment CreateDeletedAssignment(DeletedAssignmentsDataSet.AssignmentsRow row)
	{
		DeletedPublishedAssignment deletedPublishedAssignment = new DeletedPublishedAssignment();
		deletedPublishedAssignment.AssignmentsRow = row;
		return deletedPublishedAssignment;
	}
}
