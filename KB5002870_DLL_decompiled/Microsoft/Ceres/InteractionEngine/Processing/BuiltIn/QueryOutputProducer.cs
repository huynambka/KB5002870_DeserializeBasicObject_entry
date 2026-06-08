using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class QueryOutputProducer
{
	private bool allFieldsReused;

	private int[] queryUpdateMapping;

	private ISettableRecord holder;

	public ISettableRecord QueryOutputHolder => holder;

	protected IUpdateableField[] HolderFields { get; private set; }

	public IUpdateableBucketField MetadataHolder { get; private set; }

	internal void Initialize(RecordSetProperties queryInput, IRecordTypeDescriptor outputType, string metadataOutputFieldName, IEnumerable<string> retainFields)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		int[] array = BuildFieldMappings(queryInput, retainFields);
		IField[] array2 = (IField[])(object)new IField[outputType.Count];
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(outputType);
		HolderFields = (IUpdateableField[])(object)new IUpdateableField[outputType.Count];
		for (int i = 0; i < queryUpdateMapping.Length; i++)
		{
			if (array[i] >= 0)
			{
				array2[i] = ((IFieldTuple)queryInput.Holder)[array[i]];
				continue;
			}
			allFieldsReused = false;
			HolderFields[i] = val[i].CreateField();
			array2[i] = (IField)(object)HolderFields[i];
		}
		for (int j = queryUpdateMapping.Length; j < outputType.Count; j++)
		{
			HolderFields[j] = val[j].CreateField();
			array2[j] = (IField)(object)HolderFields[j];
		}
		holder = val.CreateSettableRecord();
		holder.SetFields(array2);
		if (metadataOutputFieldName != null)
		{
			MetadataHolder = (IUpdateableBucketField)HolderFields[outputType.Position(metadataOutputFieldName)];
			IUpdateableInt64Field val2 = (IUpdateableInt64Field)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.Int64Type).CreateField();
			MetadataHolder.AddImmutableField("TotalHits", (IField)(object)val2, (ITypeDescriptor)(object)BuiltInTypes.Int64Type);
		}
	}

	internal void TransferQueryRecord(IRecord queryRecord)
	{
		if (allFieldsReused)
		{
			return;
		}
		for (int i = 0; i < queryUpdateMapping.Length; i++)
		{
			if (queryUpdateMapping[i] >= 0)
			{
				HolderFields[i].UpdateFrom(((IFieldTuple)queryRecord)[queryUpdateMapping[i]]);
			}
		}
	}

	private int[] BuildFieldMappings(RecordSetProperties queryInput, IEnumerable<string> retainFields)
	{
		IRecordTypeDescriptor recordType = queryInput.RecordSetType.RecordType;
		int[] array = new int[retainFields.Count()];
		queryUpdateMapping = new int[retainFields.Count()];
		int num = 0;
		foreach (string retainField in retainFields)
		{
			int num2 = recordType.Position(retainField);
			bool flag = queryInput.ReusesField(num2);
			queryUpdateMapping[num] = (flag ? (-1) : num2);
			array[num++] = (flag ? num2 : (-1));
		}
		return array;
	}
}
