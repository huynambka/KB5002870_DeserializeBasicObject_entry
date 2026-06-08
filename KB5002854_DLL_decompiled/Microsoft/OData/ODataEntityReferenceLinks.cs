using System;
using System.Collections.Generic;

namespace Microsoft.OData;

public sealed class ODataEntityReferenceLinks : ODataAnnotatable
{
	public long? Count { get; set; }

	public Uri NextPageLink { get; set; }

	public IEnumerable<ODataEntityReferenceLink> Links { get; set; }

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
