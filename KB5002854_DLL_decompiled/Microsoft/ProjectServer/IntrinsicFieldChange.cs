using System;
using System.Reflection;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.ProjectServer;

internal class IntrinsicFieldChange : IIntrinsicFieldChange, IChangeBase, IRevisionTrackedEntity
{
	public Type EntityType { get; internal set; }

	public PropertyInfo Field { get; internal set; }

	public Guid Id { get; internal set; }

	public Guid ProjectId { get; internal set; }

	public string Revision { get; internal set; }

	public object Value { get; internal set; }
}
