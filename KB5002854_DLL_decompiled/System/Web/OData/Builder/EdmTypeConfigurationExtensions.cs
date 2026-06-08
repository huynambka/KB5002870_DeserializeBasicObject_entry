using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace System.Web.OData.Builder;

internal static class EdmTypeConfigurationExtensions
{
	public static IEnumerable<PropertyConfiguration> DerivedProperties(this StructuralTypeConfiguration structuralType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (structuralType == null)
		{
			throw Error.ArgumentNull("structuralType");
		}
		if ((int)structuralType.Kind == 2)
		{
			return ((EntityTypeConfiguration)structuralType).DerivedProperties();
		}
		if ((int)structuralType.Kind == 3)
		{
			return ((ComplexTypeConfiguration)structuralType).DerivedProperties();
		}
		return Enumerable.Empty<PropertyConfiguration>();
	}

	public static IEnumerable<PropertyConfiguration> DerivedProperties(this EntityTypeConfiguration entity)
	{
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		for (EntityTypeConfiguration baseType = entity.BaseType; baseType != null; baseType = baseType.BaseType)
		{
			foreach (PropertyConfiguration property in baseType.Properties)
			{
				yield return property;
			}
		}
	}

	public static IEnumerable<PropertyConfiguration> DerivedProperties(this ComplexTypeConfiguration complex)
	{
		if (complex == null)
		{
			throw Error.ArgumentNull("complex");
		}
		for (ComplexTypeConfiguration baseType = complex.BaseType; baseType != null; baseType = baseType.BaseType)
		{
			foreach (PropertyConfiguration property in baseType.Properties)
			{
				yield return property;
			}
		}
	}

	public static IEnumerable<PropertyConfiguration> Keys(this EntityTypeConfiguration entity)
	{
		if (entity.Keys.Any() || entity.EnumKeys.Any())
		{
			return entity.Keys.OfType<PropertyConfiguration>().Concat(entity.EnumKeys);
		}
		if (entity.BaseType == null)
		{
			return Enumerable.Empty<PropertyConfiguration>();
		}
		return entity.BaseType.Keys();
	}

	public static IEnumerable<StructuralTypeConfiguration> ThisAndBaseTypes(this StructuralTypeConfiguration structuralType)
	{
		return structuralType.BaseTypes().Concat(new StructuralTypeConfiguration[1] { structuralType });
	}

	public static IEnumerable<StructuralTypeConfiguration> ThisAndBaseAndDerivedTypes(this ODataModelBuilder modelBuilder, StructuralTypeConfiguration structuralType)
	{
		return structuralType.BaseTypes().Concat(new StructuralTypeConfiguration[1] { structuralType }).Concat(modelBuilder.DerivedTypes(structuralType));
	}

	public static IEnumerable<StructuralTypeConfiguration> BaseTypes(this StructuralTypeConfiguration structuralType)
	{
		if ((int)structuralType.Kind == 2)
		{
			EntityTypeConfiguration entity = (EntityTypeConfiguration)structuralType;
			for (entity = entity.BaseType; entity != null; entity = entity.BaseType)
			{
				yield return entity;
			}
		}
		if ((int)structuralType.Kind == 3)
		{
			ComplexTypeConfiguration complex = (ComplexTypeConfiguration)structuralType;
			for (complex = complex.BaseType; complex != null; complex = complex.BaseType)
			{
				yield return complex;
			}
		}
	}

	public static IEnumerable<StructuralTypeConfiguration> DerivedTypes(this ODataModelBuilder modelBuilder, StructuralTypeConfiguration structuralType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (modelBuilder == null)
		{
			throw Error.ArgumentNull("modelBuilder");
		}
		if (structuralType == null)
		{
			throw Error.ArgumentNull("structuralType");
		}
		if ((int)structuralType.Kind == 2)
		{
			return modelBuilder.DerivedTypes((EntityTypeConfiguration)structuralType);
		}
		if ((int)structuralType.Kind == 3)
		{
			return modelBuilder.DerivedTypes((ComplexTypeConfiguration)structuralType);
		}
		return Enumerable.Empty<StructuralTypeConfiguration>();
	}

	public static IEnumerable<EntityTypeConfiguration> DerivedTypes(this ODataModelBuilder modelBuilder, EntityTypeConfiguration entity)
	{
		if (modelBuilder == null)
		{
			throw Error.ArgumentNull("modelBuilder");
		}
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		IEnumerable<EntityTypeConfiguration> derivedEntities = from e in modelBuilder.StructuralTypes.OfType<EntityTypeConfiguration>()
			where e.BaseType == entity
			select e;
		foreach (EntityTypeConfiguration derivedType in derivedEntities)
		{
			yield return derivedType;
			foreach (EntityTypeConfiguration item in modelBuilder.DerivedTypes(derivedType))
			{
				yield return item;
			}
		}
	}

	public static IEnumerable<ComplexTypeConfiguration> DerivedTypes(this ODataModelBuilder modelBuilder, ComplexTypeConfiguration complex)
	{
		if (modelBuilder == null)
		{
			throw Error.ArgumentNull("modelBuilder");
		}
		if (complex == null)
		{
			throw Error.ArgumentNull("complex");
		}
		IEnumerable<ComplexTypeConfiguration> derivedComplexs = from e in modelBuilder.StructuralTypes.OfType<ComplexTypeConfiguration>()
			where e.BaseType == complex
			select e;
		foreach (ComplexTypeConfiguration derivedType in derivedComplexs)
		{
			yield return derivedType;
			foreach (ComplexTypeConfiguration item in modelBuilder.DerivedTypes(derivedType))
			{
				yield return item;
			}
		}
	}

	public static bool IsAssignableFrom(this StructuralTypeConfiguration baseStructuralType, StructuralTypeConfiguration structuralType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if ((int)structuralType.Kind == 2 && (int)baseStructuralType.Kind == 2)
		{
			for (EntityTypeConfiguration entityTypeConfiguration = (EntityTypeConfiguration)structuralType; entityTypeConfiguration != null; entityTypeConfiguration = entityTypeConfiguration.BaseType)
			{
				if (baseStructuralType == entityTypeConfiguration)
				{
					return true;
				}
			}
		}
		else if ((int)structuralType.Kind == 3 && (int)baseStructuralType.Kind == 3)
		{
			for (ComplexTypeConfiguration complexTypeConfiguration = (ComplexTypeConfiguration)structuralType; complexTypeConfiguration != null; complexTypeConfiguration = complexTypeConfiguration.BaseType)
			{
				if (baseStructuralType == complexTypeConfiguration)
				{
					return true;
				}
			}
		}
		return false;
	}
}
