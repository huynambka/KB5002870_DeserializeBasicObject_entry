using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Fields;

public class ResultTableCollectionDescriptor : AbstractResultTableCollectionDescriptor
{
	public override Type FieldClass => typeof(ResultTableCollectionField);

	public ResultTableCollectionDescriptor(ResultTableCollectionType type)
		: base(type)
	{
	}

	public override IUpdateableField CreateField()
	{
		return (IUpdateableField)(object)new ResultTableCollectionField();
	}

	public override IUpdateableField CopyField(IField field)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsNull(field))
		{
			return (IUpdateableField)(object)new ResultTableCollectionField();
		}
		if (field is IResultTableCollectionField resultTableCollectionField)
		{
			ResultTableCollectionField resultTableCollectionField2 = new ResultTableCollectionField();
			((UpdateableField)resultTableCollectionField2).Value = ((IField)resultTableCollectionField).Value;
			return (IUpdateableField)(object)resultTableCollectionField2;
		}
		throw new SchemaException("Source field is not a " + typeof(IResultTableCollectionField).FullName + ": " + ((object)field).GetType().FullName);
	}

	public override bool IsInstance(IField field)
	{
		return field is ResultTableCollectionField;
	}
}
