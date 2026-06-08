using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class RefinerProducer
{
	private IUpdateableRecord refinerOutputHolder;

	private IUpdateableStringField nameField;

	private IUpdateableStringField displayNameField;

	private IUpdateableStringField typeField;

	private IUpdateableStringField modifierField;

	private IUpdateableDoubleField scoreField;

	private IUpdateableInt64Field uniqueCountField;

	private IUpdateableInt64Field hitCountField;

	private IUpdateableInt64Field nonZeroCountField;

	private IUpdateableDoubleField ratioField;

	private IUpdateableDoubleField minField;

	private IUpdateableDoubleField maxField;

	private IUpdateableDoubleField meanField;

	private IUpdateableDoubleField entropyField;

	private IUpdateableDoubleField sumField;

	private IUpdateableStringField entryNameField;

	private IUpdateableStringField entryModifierField;

	private IUpdateableInt64Field entryCountField;

	private IEnumerator<IRefinerResult> refiners;

	private IEnumerator<IRefinerEntry> refinerEntries;

	private LinkedList<RefinerSpec> specs;

	internal IUpdateableRecord Holder => refinerOutputHolder;

	public RecordSetProperties OutputProperties { get; private set; }

	public void Initialize(IRecordSetTypeDescriptor refinerOutputType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(refinerOutputType.RecordType);
		refinerOutputHolder = val.CreateUpdatableRecord();
		nameField = (IUpdateableStringField)refinerOutputHolder[0];
		displayNameField = (IUpdateableStringField)refinerOutputHolder[1];
		typeField = (IUpdateableStringField)refinerOutputHolder[2];
		modifierField = (IUpdateableStringField)refinerOutputHolder[3];
		scoreField = (IUpdateableDoubleField)refinerOutputHolder[4];
		uniqueCountField = (IUpdateableInt64Field)refinerOutputHolder[5];
		hitCountField = (IUpdateableInt64Field)refinerOutputHolder[6];
		nonZeroCountField = (IUpdateableInt64Field)refinerOutputHolder[7];
		ratioField = (IUpdateableDoubleField)refinerOutputHolder[8];
		minField = (IUpdateableDoubleField)refinerOutputHolder[9];
		maxField = (IUpdateableDoubleField)refinerOutputHolder[10];
		meanField = (IUpdateableDoubleField)refinerOutputHolder[11];
		entropyField = (IUpdateableDoubleField)refinerOutputHolder[12];
		sumField = (IUpdateableDoubleField)refinerOutputHolder[13];
		entryNameField = (IUpdateableStringField)refinerOutputHolder[14];
		entryModifierField = (IUpdateableStringField)refinerOutputHolder[15];
		entryCountField = (IUpdateableInt64Field)refinerOutputHolder[16];
		OutputProperties = new RecordSetProperties(refinerOutputType, (IRecord)(object)Holder, val);
	}

	public void InitRefinerResult(QueryResult newResults, IEnumerable<RefinerSpec> specs)
	{
		refiners = (IEnumerator<IRefinerResult>)((newResults.Refiners != null) ? newResults.Refiners.GetEnumerator() : ((object)new List<IRefinerResult>(0).GetEnumerator()));
		this.specs = new LinkedList<RefinerSpec>(specs);
	}

	private string GetResultName(string normalizedRefinerName)
	{
		LinkedListNode<RefinerSpec> linkedListNode = specs.First;
		while (linkedListNode != null && linkedListNode.Value.NormalizedName != normalizedRefinerName)
		{
			linkedListNode = linkedListNode.Next;
		}
		if (linkedListNode == null)
		{
			return null;
		}
		specs.Remove(linkedListNode);
		return linkedListNode.Value.ResultName;
	}

	public bool ProduceNextResult()
	{
		if (refinerEntries == null)
		{
			if (!refiners.MoveNext())
			{
				return false;
			}
			string resultName = GetResultName(refiners.Current.Name);
			nameField.StringValue = resultName ?? refiners.Current.Name;
			displayNameField.StringValue = refiners.Current.DisplayName;
			typeField.StringValue = refiners.Current.Type;
			modifierField.StringValue = refiners.Current.Modifier;
			scoreField.DoubleValue = refiners.Current.Score;
			uniqueCountField.Int64Value = refiners.Current.UniqueCount;
			hitCountField.Int64Value = refiners.Current.HitCount;
			nonZeroCountField.Int64Value = refiners.Current.NonZeroCount;
			ratioField.DoubleValue = refiners.Current.Ratio;
			minField.DoubleValue = refiners.Current.Min;
			maxField.DoubleValue = refiners.Current.Max;
			meanField.DoubleValue = refiners.Current.Mean;
			entropyField.DoubleValue = refiners.Current.Entropy;
			sumField.DoubleValue = refiners.Current.Sum;
			refinerEntries = refiners.Current.Entries.GetEnumerator();
		}
		if (refinerEntries.MoveNext())
		{
			entryNameField.StringValue = refinerEntries.Current.Name;
			entryModifierField.StringValue = refinerEntries.Current.Modifier;
			entryCountField.Int64Value = refinerEntries.Current.Count;
			return true;
		}
		refinerEntries = null;
		return ProduceNextResult();
	}
}
