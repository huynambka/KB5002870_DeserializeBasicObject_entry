using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders;

public class ComplexModelDto
{
	public ModelMetadata ModelMetadata { get; private set; }

	public Collection<ModelMetadata> PropertyMetadata { get; private set; }

	public IDictionary<ModelMetadata, ComplexModelDtoResult> Results { get; private set; }

	public ComplexModelDto(ModelMetadata modelMetadata, IEnumerable<ModelMetadata> propertyMetadata)
	{
		if (modelMetadata == null)
		{
			throw Error.ArgumentNull("modelMetadata");
		}
		if (propertyMetadata == null)
		{
			throw Error.ArgumentNull("propertyMetadata");
		}
		ModelMetadata = modelMetadata;
		PropertyMetadata = new Collection<ModelMetadata>(propertyMetadata.ToList());
		Results = new Dictionary<ModelMetadata, ComplexModelDtoResult>();
	}
}
