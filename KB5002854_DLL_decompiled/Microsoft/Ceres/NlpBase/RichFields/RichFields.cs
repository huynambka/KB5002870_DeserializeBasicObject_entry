using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.NlpBase.RichFields;

public static class RichFields
{
	private static readonly TreeNodeType treeNodeType = TreeNodeType.Instance;

	private static readonly TypeRegistration treeNodeReg = new TypeRegistration((ITypeDescriptor)(object)treeNodeType, (IFieldImplDescriptor)(object)new TreeNodeDescriptor(treeNodeType), (IFieldImplDescriptor)null);

	public static TypeRegistration TreeNodeReg => treeNodeReg;

	public static AbstractTreeNodeDescriptor StandardTreeNodeDescriptor => (AbstractTreeNodeDescriptor)(object)treeNodeReg.StandardImplementation;

	public static IUpdateableTreeNodeField GetStandardTreeNodeField(TreeNode value)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		IUpdateableTreeNodeField val = (IUpdateableTreeNodeField)((FieldImplDescriptorBase<TreeNodeType>)StandardTreeNodeDescriptor).CreateField();
		((IUpdateableField)val).Value = value;
		return val;
	}
}
