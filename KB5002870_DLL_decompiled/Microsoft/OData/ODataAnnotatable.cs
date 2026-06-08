using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.OData;

public abstract class ODataAnnotatable
{
	private ICollection<ODataInstanceAnnotation> instanceAnnotations = new Collection<ODataInstanceAnnotation>();

	public ODataTypeAnnotation TypeAnnotation { get; set; }

	internal ICollection<ODataInstanceAnnotation> GetInstanceAnnotations()
	{
		return instanceAnnotations;
	}

	internal void SetInstanceAnnotations(ICollection<ODataInstanceAnnotation> value)
	{
		ExceptionUtils.CheckArgumentNotNull(value, "value");
		instanceAnnotations = value;
	}
}
