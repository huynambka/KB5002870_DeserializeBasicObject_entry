using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.InteractionEngine.Component;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class RecordInputData : InputData
{
	private readonly IRecord record;

	public IEnumerable<KeyValuePair<string, object>> AdditionalFields { get; set; }

	public override bool Debug => false;

	public RecordInputData(IRecord record)
	{
		this.record = record;
	}

	public override IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		foreach (FieldOccurrence field in (IEnumerable<FieldOccurrence>)record.Descriptor.Type)
		{
			yield return new KeyValuePair<string, object>(field.Name, record[field.Name].Value);
		}
		if (AdditionalFields == null)
		{
			yield break;
		}
		foreach (KeyValuePair<string, object> additionalField in AdditionalFields)
		{
			yield return additionalField;
		}
	}
}
