using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData;

public sealed class ODataProperty : ODataAnnotatable
{
	private ODataValue odataValue;

	private ODataPropertySerializationInfo serializationInfo;

	public string Name { get; set; }

	public object Value
	{
		get
		{
			if (odataValue == null)
			{
				return null;
			}
			return odataValue.FromODataValue();
		}
		set
		{
			odataValue = value.ToODataValue();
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

	internal ODataValue ODataValue => odataValue;

	internal ODataPropertySerializationInfo SerializationInfo
	{
		get
		{
			return serializationInfo;
		}
		set
		{
			serializationInfo = value;
		}
	}
}
