using System;
using System.Collections;

namespace Microsoft.SharePoint.Linq.Provider;

internal abstract class SPDataField
{
	public abstract bool Hidden { get; }

	public abstract bool Required { get; }

	public abstract bool ReadOnlyField { get; }

	public abstract string Title { get; }

	public abstract string InternalName { get; }

	public abstract string Description { get; }

	public abstract Guid Id { get; }

	public abstract SPDataFieldType FieldType { get; }

	public abstract bool FillInChoice { get; }

	public abstract IEnumerable Choices { get; }

	public abstract bool AllowMultipleValues { get; }

	public abstract string LookupList { get; }

	public abstract string LookupDisplayColumn { get; }

	public abstract string PrimaryFieldId { get; }

	public abstract bool IsCalculated { get; }
}
