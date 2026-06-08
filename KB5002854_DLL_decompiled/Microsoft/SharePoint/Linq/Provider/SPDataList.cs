using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Linq.Provider;

internal abstract class SPDataList
{
	public abstract Guid Id { get; }

	public abstract bool Hidden { get; }

	public abstract bool IsVirtual { get; }

	public abstract bool IsUserInfoList { get; }

	public abstract bool EnableAttachments { get; }

	public abstract string Name { get; }

	public abstract string Description { get; }

	public abstract string ServerRelativeUrl { get; }

	public abstract SPDataBaseType BaseType { get; }

	public abstract IEnumerable<SPDataField> Fields { get; }

	public abstract IEnumerable<SPDataContentType> ContentTypes { get; }
}
