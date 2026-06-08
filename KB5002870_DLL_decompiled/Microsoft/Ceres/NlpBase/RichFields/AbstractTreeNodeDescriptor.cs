using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

public abstract class AbstractTreeNodeDescriptor : FieldImplDescriptorBase<TreeNodeType>
{
	protected AbstractTreeNodeDescriptor(TreeNodeType type)
		: base(type)
	{
	}
}
