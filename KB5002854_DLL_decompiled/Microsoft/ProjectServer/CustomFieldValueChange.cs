using System;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.ProjectServer;

internal class CustomFieldValueChange : ICustomFieldChange, IChangeBase, IRevisionTrackedEntity
{
	public Guid CustomFieldUid { get; internal set; }

	public Type EntityType { get; internal set; }

	public Guid Id { get; internal set; }

	public bool IsLocalCustomField { get; internal set; }

	public Guid ProjectId { get; internal set; }

	public string Revision { get; internal set; }

	public object Value { get; internal set; }
}
