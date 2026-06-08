using System;

namespace Microsoft.AnalysisServices.Tabular;

public class PropertyChangeEntry
{
	public MetadataObject Object { get; internal set; }

	public string PropertyName { get; internal set; }

	public Type PropertyType { get; internal set; }

	public object OriginalValue { get; internal set; }

	public object NewValue { get; internal set; }

	internal PropertyFlags Flags { get; set; }

	internal ObjectPath OriginalPath { get; set; }

	internal ObjectPath NewPath { get; set; }

	internal bool IsDDLProperty => (Flags & PropertyFlags.Ddl) == PropertyFlags.Ddl;

	internal bool IsUserProperty => (Flags & PropertyFlags.User) == PropertyFlags.User;

	internal bool IsReadOnlyProperty => (Flags & PropertyFlags.ReadOnly) == PropertyFlags.ReadOnly;

	internal PropertyChangeEntry()
	{
	}
}
