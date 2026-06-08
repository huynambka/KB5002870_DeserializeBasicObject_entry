using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.OData;

[DebuggerDisplay("{Url.OriginalString}")]
public sealed class ODataEntityReferenceLink : ODataItem
{
	public Uri Url { get; set; }

	public ICollection<ODataInstanceAnnotation> InstanceAnnotations
	{
		get
		{
			return GetInstanceAnnotations();
		}
		set
		{
			SetInstanceAnnotations(value);
		}
	}
}
