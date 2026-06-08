using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

public abstract class AbstractTextualDescriptor : FieldImplDescriptorBase<TextualType>
{
	protected AbstractTextualDescriptor(TextualType type)
		: base(type)
	{
	}
}
