using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

public class TextualDescriptor : AbstractTextualDescriptor
{
	public override Type FieldClass => typeof(TextualField);

	public TextualDescriptor(TextualType type)
		: base(type)
	{
	}

	public override IUpdateableField CopyField(IField field)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsNull(field))
		{
			return (IUpdateableField)(object)new TextualField(null);
		}
		if (field is TextualField otherField)
		{
			TextualField textualField = new TextualField();
			textualField.CopyField((ITextualField)(object)otherField);
			return (IUpdateableField)(object)textualField;
		}
		throw new SchemaException("Source field is not a TextualField field");
	}

	public override IUpdateableField CreateField()
	{
		return (IUpdateableField)(object)new TextualField(null);
	}

	public override bool IsInstance(IField field)
	{
		return field is TextualField;
	}
}
