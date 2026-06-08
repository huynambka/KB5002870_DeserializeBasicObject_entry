using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

public class TextualTypeRegistration : ITypeRegistration
{
	public ITypeDescriptor Type => (ITypeDescriptor)(object)TextualType.Singleton;

	public IFieldImplDescriptor StandardImplementation { get; set; }

	public IFieldImplDescriptor PrimitiveImplementation { get; set; }
}
