using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http;

namespace System.Web.OData.Builder.Conventions.Attributes;

internal class DataContractAttributeEnumTypeConvention : AttributeEdmTypeConvention<EnumTypeConfiguration>
{
	public DataContractAttributeEnumTypeConvention()
		: base((Func<Attribute, bool>)((Attribute attribute) => attribute.GetType() == typeof(DataContractAttribute)), allowMultiple: false)
	{
	}

	public override void Apply(EnumTypeConfiguration enumTypeConfiguration, ODataConventionModelBuilder model, Attribute attribute)
	{
		if (enumTypeConfiguration == null)
		{
			throw Error.ArgumentNull("enumTypeConfiguration");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (!enumTypeConfiguration.AddedExplicitly && model.ModelAliasingEnabled)
		{
			if (attribute is DataContractAttribute dataContractAttribute)
			{
				if (dataContractAttribute.Name != null)
				{
					enumTypeConfiguration.Name = dataContractAttribute.Name;
				}
				if (dataContractAttribute.Namespace != null)
				{
					enumTypeConfiguration.Namespace = dataContractAttribute.Namespace;
				}
			}
			enumTypeConfiguration.AddedExplicitly = false;
		}
		IEnumerable<EnumMemberConfiguration> enumerable = enumTypeConfiguration.Members.ToArray();
		foreach (EnumMemberConfiguration item in enumerable)
		{
			EnumMemberAttribute enumMemberAttribute = enumTypeConfiguration.ClrType.GetField(item.Name).GetCustomAttributes(typeof(EnumMemberAttribute), inherit: true).FirstOrDefault() as EnumMemberAttribute;
			if (item.AddedExplicitly)
			{
				continue;
			}
			if (model.ModelAliasingEnabled && enumMemberAttribute != null)
			{
				if (!string.IsNullOrWhiteSpace(enumMemberAttribute.Value))
				{
					item.Name = enumMemberAttribute.Value;
				}
			}
			else
			{
				enumTypeConfiguration.RemoveMember(item.MemberInfo);
			}
		}
	}
}
