using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData;

[DebuggerDisplay("{ErrorCode}: {Message}")]
public sealed class ODataError : ODataAnnotatable
{
	public string ErrorCode { get; set; }

	public string Message { get; set; }

	public string Target { get; set; }

	public ICollection<ODataErrorDetail> Details { get; set; }

	public ODataInnerError InnerError { get; set; }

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
