using System.Collections.Generic;

namespace System.Web.OData.Builder;

public class EntityCollectionConfiguration<TEntityType> : CollectionTypeConfiguration
{
	internal EntityCollectionConfiguration(EntityTypeConfiguration elementType)
		: base(elementType, typeof(IEnumerable<TEntityType>))
	{
	}

	public ActionConfiguration Action(string name)
	{
		ActionConfiguration actionConfiguration = base.ModelBuilder.Action(name);
		actionConfiguration.SetBindingParameter("bindingParameter", this);
		return actionConfiguration;
	}

	public FunctionConfiguration Function(string name)
	{
		FunctionConfiguration functionConfiguration = base.ModelBuilder.Function(name);
		functionConfiguration.SetBindingParameter("bindingParameter", this);
		return functionConfiguration;
	}
}
