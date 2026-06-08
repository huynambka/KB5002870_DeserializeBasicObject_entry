using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;

namespace System.Web.OData.Builder.Conventions;

internal class EntityKeyConvention : EntityTypeConvention
{
	public override void Apply(EntityTypeConfiguration entity, ODataConventionModelBuilder model)
	{
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		if (!entity.Keys.Any() && !entity.EnumKeys.Any() && (entity.BaseType == null || !entity.BaseType.Keys().Any()))
		{
			PropertyConfiguration keyProperty = GetKeyProperty(entity);
			if (keyProperty != null)
			{
				entity.HasKey(keyProperty.PropertyInfo);
			}
		}
	}

	private static PropertyConfiguration GetKeyProperty(EntityTypeConfiguration entityType)
	{
		IEnumerable<PropertyConfiguration> source = entityType.Properties.Where((PropertyConfiguration p) => (p.Name.Equals(entityType.Name + "Id", StringComparison.OrdinalIgnoreCase) || p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase)) && (EdmLibHelpers.GetEdmPrimitiveTypeOrNull(p.PropertyInfo.PropertyType) != null || TypeHelper.IsEnum(p.PropertyInfo.PropertyType)));
		if (source.Count() == 1)
		{
			return source.Single();
		}
		return null;
	}
}
