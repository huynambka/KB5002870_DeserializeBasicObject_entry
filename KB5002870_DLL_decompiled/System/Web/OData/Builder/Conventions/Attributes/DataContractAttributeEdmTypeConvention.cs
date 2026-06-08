using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class DataContractAttributeEdmTypeConvention : AttributeEdmTypeConvention<StructuralTypeConfiguration>
{
	public DataContractAttributeEdmTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(DataContractAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(StructuralTypeConfiguration edmTypeConfiguration, ODataConventionModelBuilder model, Attribute attribute)
	{
		if (edmTypeConfiguration == null)
		{
			throw Error.ArgumentNull("edmTypeConfiguration");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (!edmTypeConfiguration.AddedExplicitly && model.ModelAliasingEnabled)
		{
			if (attribute is DataContractAttribute dataContractAttribute)
			{
				if (dataContractAttribute.Name != null)
				{
					edmTypeConfiguration.Name = dataContractAttribute.Name;
				}
				if (dataContractAttribute.Namespace != null)
				{
					edmTypeConfiguration.Namespace = dataContractAttribute.Namespace;
				}
			}
			edmTypeConfiguration.AddedExplicitly = false;
		}
		IEnumerable<PropertyConfiguration> enumerable = edmTypeConfiguration.Properties.ToArray();
		foreach (PropertyConfiguration item in enumerable)
		{
			if (!item.PropertyInfo.GetCustomAttributes(typeof(DataMemberAttribute), inherit: true).Any() && !item.AddedExplicitly)
			{
				edmTypeConfiguration.RemoveProperty(item.PropertyInfo);
			}
		}
	}
}
