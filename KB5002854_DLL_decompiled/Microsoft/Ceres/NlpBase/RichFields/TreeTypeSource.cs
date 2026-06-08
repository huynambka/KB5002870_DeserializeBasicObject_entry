using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

[DynamicComponent]
public class TreeTypeSource
{
	[Exposed]
	public ITypeRegistration TreeNodeTypeRegistration
	{
		get
		{
			TreeNodeTypeRegistration treeNodeTypeRegistration = new TreeNodeTypeRegistration();
			TreeNodeDescriptor standardImplementation = (TreeNodeDescriptor)(object)(treeNodeTypeRegistration.PrimitiveImplementation = (IFieldImplDescriptor)(object)new TreeNodeDescriptor(TreeNodeType.Instance));
			treeNodeTypeRegistration.StandardImplementation = (IFieldImplDescriptor)(object)standardImplementation;
			return (ITypeRegistration)(object)treeNodeTypeRegistration;
		}
	}
}
