using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public static class PrimitivePropertyConfigurationExtensions
{
	public static PrimitivePropertyConfiguration AsDate(this PrimitivePropertyConfiguration property)
	{
		if (property == null)
		{
			throw Error.ArgumentNull("property");
		}
		if (!TypeHelper.IsDateTime(property.RelatedClrType))
		{
			throw Error.Argument("property", SRResources.MustBeDateTimeProperty, property.PropertyInfo.Name, property.DeclaringType.FullName);
		}
		property.TargetEdmTypeKind = (EdmPrimitiveTypeKind)32;
		return property;
	}

	public static PrimitivePropertyConfiguration AsTimeOfDay(this PrimitivePropertyConfiguration property)
	{
		if (property == null)
		{
			throw Error.ArgumentNull("property");
		}
		if (!TypeHelper.IsTimeSpan(property.RelatedClrType))
		{
			throw Error.Argument("property", SRResources.MustBeTimeSpanProperty, property.PropertyInfo.Name, property.DeclaringType.FullName);
		}
		property.TargetEdmTypeKind = (EdmPrimitiveTypeKind)33;
		return property;
	}
}
