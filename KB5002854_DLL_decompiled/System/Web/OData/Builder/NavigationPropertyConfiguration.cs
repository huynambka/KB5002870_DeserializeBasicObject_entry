using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class NavigationPropertyConfiguration : PropertyConfiguration
{
	private readonly Type _relatedType;

	private readonly IDictionary<PropertyInfo, PropertyInfo> _referentialConstraint = new Dictionary<PropertyInfo, PropertyInfo>();

	public EdmMultiplicity Multiplicity { get; private set; }

	public bool ContainsTarget { get; private set; }

	public override Type RelatedClrType => _relatedType;

	public override PropertyKind Kind => PropertyKind.Navigation;

	public EdmOnDeleteAction OnDeleteAction { get; set; }

	public IEnumerable<PropertyInfo> DependentProperties => _referentialConstraint.Keys;

	public IEnumerable<PropertyInfo> PrincipalProperties => _referentialConstraint.Values;

	public NavigationPropertyConfiguration(PropertyInfo property, EdmMultiplicity multiplicity, StructuralTypeConfiguration declaringType)
		: base(property, declaringType)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (property == null)
		{
			throw Error.ArgumentNull("property");
		}
		Multiplicity = multiplicity;
		_relatedType = property.PropertyType;
		if ((int)multiplicity == 3)
		{
			if (!_relatedType.IsCollection(out var elementType))
			{
				throw Error.Argument("property", SRResources.ManyToManyNavigationPropertyMustReturnCollection, property.Name, property.ReflectedType.Name);
			}
			_relatedType = elementType;
		}
		OnDeleteAction = (EdmOnDeleteAction)0;
	}

	public NavigationPropertyConfiguration Optional()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Multiplicity == 3)
		{
			throw Error.InvalidOperation(SRResources.ManyNavigationPropertiesCannotBeChanged, base.Name);
		}
		Multiplicity = (EdmMultiplicity)1;
		return this;
	}

	public NavigationPropertyConfiguration Required()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Multiplicity == 3)
		{
			throw Error.InvalidOperation(SRResources.ManyNavigationPropertiesCannotBeChanged, base.Name);
		}
		Multiplicity = (EdmMultiplicity)2;
		return this;
	}

	public NavigationPropertyConfiguration Contained()
	{
		ContainsTarget = true;
		return this;
	}

	public NavigationPropertyConfiguration NonContained()
	{
		ContainsTarget = false;
		return this;
	}

	public NavigationPropertyConfiguration AutomaticallyExpand(bool disableWhenSelectIsPresent)
	{
		base.AutoExpand = true;
		base.DisableAutoExpandWhenSelectIsPresent = disableWhenSelectIsPresent;
		return this;
	}

	public NavigationPropertyConfiguration CascadeOnDelete()
	{
		CascadeOnDelete(cascade: true);
		return this;
	}

	public NavigationPropertyConfiguration CascadeOnDelete(bool cascade)
	{
		OnDeleteAction = (EdmOnDeleteAction)(cascade ? 1 : 0);
		return this;
	}

	public NavigationPropertyConfiguration HasConstraint(PropertyInfo dependentPropertyInfo, PropertyInfo principalPropertyInfo)
	{
		return HasConstraint(new KeyValuePair<PropertyInfo, PropertyInfo>(dependentPropertyInfo, principalPropertyInfo));
	}

	public NavigationPropertyConfiguration HasConstraint(KeyValuePair<PropertyInfo, PropertyInfo> constraint)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		if (constraint.Key == null)
		{
			throw Error.ArgumentNull("dependentPropertyInfo");
		}
		if (constraint.Value == null)
		{
			throw Error.ArgumentNull("principalPropertyInfo");
		}
		if ((int)Multiplicity == 3)
		{
			throw Error.NotSupported(SRResources.ReferentialConstraintOnManyNavigationPropertyNotSupported, base.Name, base.DeclaringType.ClrType.FullName);
		}
		if (ValidateConstraint(constraint))
		{
			return this;
		}
		EntityTypeConfiguration entityTypeConfiguration = base.DeclaringType.ModelBuilder.StructuralTypes.OfType<EntityTypeConfiguration>().FirstOrDefault((EntityTypeConfiguration e) => e.ClrType == RelatedClrType);
		PrimitivePropertyConfiguration primitivePropertyConfiguration = entityTypeConfiguration.AddProperty(constraint.Value);
		PrimitivePropertyConfiguration primitivePropertyConfiguration2 = base.DeclaringType.AddProperty(constraint.Key);
		if ((int)Multiplicity == 1 || primitivePropertyConfiguration.OptionalProperty)
		{
			primitivePropertyConfiguration2.OptionalProperty = true;
		}
		if ((int)Multiplicity == 2 && !primitivePropertyConfiguration.OptionalProperty)
		{
			primitivePropertyConfiguration2.OptionalProperty = false;
		}
		_referentialConstraint.Add(constraint);
		return this;
	}

	private bool ValidateConstraint(KeyValuePair<PropertyInfo, PropertyInfo> constraint)
	{
		if (_referentialConstraint.Contains(constraint))
		{
			return true;
		}
		if (_referentialConstraint.TryGetValue(constraint.Key, out var value))
		{
			throw Error.InvalidOperation(SRResources.ReferentialConstraintAlreadyConfigured, "dependent", constraint.Key.Name, "principal", value.Name);
		}
		if (PrincipalProperties.Any((PropertyInfo p) => p == constraint.Value))
		{
			PropertyInfo key = _referentialConstraint.First((KeyValuePair<PropertyInfo, PropertyInfo> r) => r.Value == constraint.Value).Key;
			throw Error.InvalidOperation(SRResources.ReferentialConstraintAlreadyConfigured, "principal", constraint.Value.Name, "dependent", key.Name);
		}
		Type type = Nullable.GetUnderlyingType(constraint.Key.PropertyType) ?? constraint.Key.PropertyType;
		Type type2 = Nullable.GetUnderlyingType(constraint.Value.PropertyType) ?? constraint.Value.PropertyType;
		if (type != type2)
		{
			throw Error.InvalidOperation(SRResources.DependentAndPrincipalTypeNotMatch, constraint.Key.PropertyType.FullName, constraint.Value.PropertyType.FullName);
		}
		if (EdmLibHelpers.GetEdmPrimitiveTypeOrNull(constraint.Key.PropertyType) == null)
		{
			throw Error.InvalidOperation(SRResources.ReferentialConstraintPropertyTypeNotValid, constraint.Key.PropertyType.FullName);
		}
		return false;
	}
}
