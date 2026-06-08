using System.Linq;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Util;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

public class TextualTypeExtendingRecordSetBuilder
{
	private readonly IRecordSetTypeDescriptor inputSetType;

	private readonly string inputField;

	public TextualType OutputTextualType { get; private set; }

	public IRecordSetTypeDescriptor OutputRecordSetType { get; private set; }

	public TextualTypeExtendingRecordSetBuilder(IRecordSetTypeDescriptor input, string inputField)
	{
		inputSetType = input;
		this.inputField = inputField;
	}

	public void Build()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		FieldOccurrence val = ((inputSetType != null) ? inputSetType.RecordType[inputField] : null);
		if (val != null)
		{
			ITypeDescriptor type = val.Type;
			TextualType val2 = (TextualType)(object)((type is TextualType) ? type : null);
			if ((AbstractTypeDescriptor)(object)val2 != (object)null)
			{
				TextualType val3 = val2;
				FieldOccurrence outputField = new FieldOccurrence(inputField, (ITypeDescriptor)(object)val3, inputSetType.RecordType.Position(inputField), inputSetType.RecordType[inputField].CanBeNull);
				OutputRecordSetType = CieValidationUtils.AppendOrReplace(inputSetType, (FieldOccurrence[])(object)new FieldOccurrence[1] { outputField });
				OutputRecordSetType = RecordSetTypeDescriptors.ChangeProperties(OutputRecordSetType, inputSetType.SortedPrefix, inputSetType.PrimaryKeys.Select((FieldOccurrence x) => (!(x.Name == inputField)) ? x : outputField));
				OutputTextualType = val3;
				return;
			}
		}
		OutputRecordSetType = inputSetType;
	}
}
