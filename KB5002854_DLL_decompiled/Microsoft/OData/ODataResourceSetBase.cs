using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData;

public abstract class ODataResourceSetBase : ODataItem
{
	private Uri nextPageLink;

	private Uri deltaLink;

	public long? Count { get; set; }

	public Uri Id { get; set; }

	public Uri NextPageLink
	{
		get
		{
			return nextPageLink;
		}
		set
		{
			if (DeltaLink != null && value != null)
			{
				throw new ODataException(Strings.ODataResourceSet_MustNotContainBothNextPageLinkAndDeltaLink);
			}
			nextPageLink = value;
		}
	}

	public Uri DeltaLink
	{
		get
		{
			return deltaLink;
		}
		set
		{
			if (NextPageLink != null && value != null)
			{
				throw new ODataException(Strings.ODataResourceSet_MustNotContainBothNextPageLinkAndDeltaLink);
			}
			deltaLink = value;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "We want to allow the same instance annotation collection instance to be shared across ODataLib OM instances.")]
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
