using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

public class TreeNodeDescriptor : AbstractTreeNodeDescriptor
{
	public override Type FieldClass => typeof(TreeNodeField);

	public TreeNodeDescriptor(TreeNodeType type)
		: base(type)
	{
	}

	public override IUpdateableField CreateField()
	{
		return (IUpdateableField)(object)new TreeNodeField();
	}

	public override IUpdateableField CopyField(IField field)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsNull(field))
		{
			return (IUpdateableField)(object)new TreeNodeField();
		}
		ITreeNodeField val = (ITreeNodeField)(object)((field is ITreeNodeField) ? field : null);
		if (val != null)
		{
			TreeNodeField treeNodeField = new TreeNodeField();
			((UpdateableField)treeNodeField).Value = ((IField)val).Value;
			return (IUpdateableField)(object)treeNodeField;
		}
		throw new SchemaException("Source field is not a " + typeof(ITreeNodeField).FullName + ": " + ((object)field).GetType().FullName);
	}

	public override bool IsInstance(IField field)
	{
		return field is TreeNodeField;
	}
}
