using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[CLSCompliant(true)]
[Serializable]
public class ReadStatusIncrementalResult
{
	private Lazy<HashSet<Guid>> _deletedAssns;

	private Lazy<IList<AssignmentUpdate>> _updatedAssns;

	public IEnumerable<Guid> DeletedAssignments
	{
		get
		{
			if (!_deletedAssns.IsValueCreated)
			{
				return Enumerable.Empty<Guid>();
			}
			return _deletedAssns.Value;
		}
	}

	public IEnumerable<AssignmentUpdate> UpdatedAssignments
	{
		get
		{
			if (!_updatedAssns.IsValueCreated)
			{
				return Enumerable.Empty<AssignmentUpdate>();
			}
			return _updatedAssns.Value;
		}
	}

	internal void AddedDeletedAssignment(Guid assnUid)
	{
		_deletedAssns.Value.Add(assnUid);
	}

	internal void AddUpdateAssignment(AssignmentUpdate update)
	{
		_updatedAssns.Value.Add(update);
	}

	public ReadStatusIncrementalResult()
	{
		_updatedAssns = new Lazy<IList<AssignmentUpdate>>(() => new List<AssignmentUpdate>());
		_deletedAssns = new Lazy<HashSet<Guid>>(() => new HashSet<Guid>());
	}
}
