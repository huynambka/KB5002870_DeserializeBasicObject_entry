using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.ProjectServer;

internal class Change : IChange, IChangeBase, IRevisionTrackedEntity
{
	private List<ICustomFieldChange> customFieldChanges = new List<ICustomFieldChange>();

	private List<IIntrinsicFieldChange> intrinsicFieldChanges = new List<IIntrinsicFieldChange>();

	public ChangeType ChangeType { get; internal set; }

	public IEnumerable<ICustomFieldChange> CustomFieldChanges => customFieldChanges;

	public Type EntityType { get; internal set; }

	public Guid Id { get; internal set; }

	public IEnumerable<IIntrinsicFieldChange> IntrinsicFieldChanges => intrinsicFieldChanges;

	public Guid ProjectId { get; internal set; }

	public string Revision { get; internal set; }

	internal void AddFieldChange(IIntrinsicFieldChange fieldChange)
	{
		if (fieldChange == null)
		{
			throw new ArgumentNullException("fieldChange");
		}
		intrinsicFieldChanges.Add(fieldChange);
	}

	internal void AddFieldChange(ICustomFieldChange fieldChange)
	{
		if (fieldChange == null)
		{
			throw new ArgumentNullException("fieldChange");
		}
		customFieldChanges.Add(fieldChange);
	}
}
