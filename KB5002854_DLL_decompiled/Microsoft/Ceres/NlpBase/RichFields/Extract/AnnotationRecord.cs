using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations.Schema;

namespace Microsoft.Ceres.NlpBase.RichFields.Extract;

public class AnnotationRecord : IAnnotationRecord
{
	private readonly string prefix;

	private readonly IList<KeyValuePair<AnnotationSchema, string>> preDefinedFields;

	private readonly AnnotationSchema detailLevel;

	private readonly IUpdateableRecord holder;

	private Action<IAnnotation> tmpUpdates;

	private IUpdateableInt32Field idField;

	private IUpdateableStringField nameField;

	private IUpdateableStringField originField;

	private IUpdateableInt64Field startField;

	private IUpdateableInt64Field endField;

	private IUpdateableBucketField numericalAttributesField;

	private IUpdateableBucketField stringAttributesField;

	public IUpdateableRecord Holder => holder;

	public AnnotationRecord(IUpdateableRecord holder, string prefix, AnnotationSchema detailLevel)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		this.holder = holder;
		this.prefix = (string.IsNullOrEmpty(prefix) ? string.Empty : prefix);
		this.detailLevel = detailLevel;
		PopulateUpdateActions();
	}

	public AnnotationRecord(IUpdateableRecord holder, IList<KeyValuePair<AnnotationSchema, string>> annotationFields)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		this.holder = holder;
		preDefinedFields = annotationFields;
		foreach (KeyValuePair<AnnotationSchema, string> annotationField in annotationFields)
		{
			detailLevel |= annotationField.Key;
		}
		PopulateUpdateActions();
	}

	private void PopulateUpdateActions()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected I4, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		AnnotationSchema[] annotationElements = AnnotationRecords.AnnotationElements;
		foreach (AnnotationSchema element in annotationElements)
		{
			if (!element.IsSubsetOf(detailLevel))
			{
				continue;
			}
			int num = 0;
			if (prefix == null)
			{
				string value = preDefinedFields.SingleOrDefault((KeyValuePair<AnnotationSchema, string> pair) => pair.Key == element).Value;
				num = ((IRecord)holder).Descriptor.Type[value].Position;
			}
			else
			{
				num = AnnotationRecords.GetFieldPosition(holder, prefix, element);
			}
			AnnotationSchema val = element;
			if ((int)val <= 8)
			{
				switch (val - 1)
				{
				case 3:
				{
					ref IUpdateableInt64Field reference3 = ref startField;
					IUpdateableField obj3 = holder[num];
					reference3 = (IUpdateableInt64Field)(object)((obj3 is IUpdateableInt64Field) ? obj3 : null);
					if (startField != null)
					{
						tmpUpdates = (Action<IAnnotation>)Delegate.Combine(tmpUpdates, (Action<IAnnotation>)delegate(IAnnotation annotation)
						{
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_000c: Unknown result type (might be due to invalid IL or missing references)
							IUpdateableInt64Field obj8 = startField;
							Range range = annotation.Range;
							obj8.Int64Value = ((Range)(ref range)).Start;
						});
					}
					continue;
				}
				case 0:
				{
					ref IUpdateableInt32Field reference2 = ref idField;
					IUpdateableField obj2 = holder[num];
					reference2 = (IUpdateableInt32Field)(object)((obj2 is IUpdateableInt32Field) ? obj2 : null);
					if (idField != null)
					{
						tmpUpdates = (Action<IAnnotation>)Delegate.Combine(tmpUpdates, (Action<IAnnotation>)delegate(IAnnotation annotation)
						{
							idField.Int32Value = annotation.Id;
						});
					}
					continue;
				}
				case 1:
				{
					ref IUpdateableStringField reference = ref nameField;
					IUpdateableField obj = holder[num];
					reference = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
					if (nameField != null)
					{
						tmpUpdates = (Action<IAnnotation>)Delegate.Combine(tmpUpdates, (Action<IAnnotation>)delegate(IAnnotation annotation)
						{
							nameField.StringValue = annotation.Name;
						});
					}
					continue;
				}
				case 2:
					continue;
				}
				if ((int)val != 8)
				{
					continue;
				}
				ref IUpdateableInt64Field reference4 = ref endField;
				IUpdateableField obj4 = holder[num];
				reference4 = (IUpdateableInt64Field)(object)((obj4 is IUpdateableInt64Field) ? obj4 : null);
				if (endField != null)
				{
					tmpUpdates = (Action<IAnnotation>)Delegate.Combine(tmpUpdates, (Action<IAnnotation>)delegate(IAnnotation annotation)
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						IUpdateableInt64Field obj8 = endField;
						Range range = annotation.Range;
						obj8.Int64Value = ((Range)(ref range)).End;
					});
				}
				continue;
			}
			if ((int)val != 16)
			{
				if ((int)val != 32)
				{
					if ((int)val != 64)
					{
						continue;
					}
					ref IUpdateableBucketField reference5 = ref numericalAttributesField;
					IUpdateableField obj5 = holder[num];
					reference5 = (IUpdateableBucketField)(object)((obj5 is IUpdateableBucketField) ? obj5 : null);
					if (numericalAttributesField == null)
					{
						continue;
					}
					tmpUpdates = (Action<IAnnotation>)Delegate.Combine(tmpUpdates, (Action<IAnnotation>)delegate(IAnnotation annotation)
					{
						IEnumerable<KeyValuePair<FieldOccurrence, IField>> value2 = annotation.NumericalAttributes.Select((KeyValuePair<string, double> pair, int idx) => new KeyValuePair<FieldOccurrence, IField>(new FieldOccurrence(pair.Key, (ITypeDescriptor)(object)BuiltInTypes.StringType, idx), (IField)(object)StandardFields.GetStandardDoubleField((double?)pair.Value))).ToList();
						((IUpdateableField)numericalAttributesField).Value = value2;
					});
					continue;
				}
				ref IUpdateableBucketField reference6 = ref stringAttributesField;
				IUpdateableField obj6 = holder[num];
				reference6 = (IUpdateableBucketField)(object)((obj6 is IUpdateableBucketField) ? obj6 : null);
				if (stringAttributesField == null)
				{
					continue;
				}
				tmpUpdates = (Action<IAnnotation>)Delegate.Combine(tmpUpdates, (Action<IAnnotation>)delegate(IAnnotation annotation)
				{
					IEnumerable<KeyValuePair<FieldOccurrence, IField>> value2 = annotation.Attributes.Select((KeyValuePair<string, string> pair, int idx) => new KeyValuePair<FieldOccurrence, IField>(new FieldOccurrence(pair.Key, (ITypeDescriptor)(object)BuiltInTypes.StringType, idx), (IField)(object)StandardFields.GetStandardStringField(pair.Value))).ToList();
					((IUpdateableField)stringAttributesField).Value = value2;
				});
				continue;
			}
			ref IUpdateableStringField reference7 = ref originField;
			IUpdateableField obj7 = holder[num];
			reference7 = (IUpdateableStringField)(object)((obj7 is IUpdateableStringField) ? obj7 : null);
			if (originField != null)
			{
				tmpUpdates = (Action<IAnnotation>)Delegate.Combine(tmpUpdates, (Action<IAnnotation>)delegate(IAnnotation annotation)
				{
					originField.StringValue = annotation.Origin;
				});
			}
		}
	}

	public void UpdateFrom(IAnnotation annotation)
	{
		tmpUpdates(annotation);
	}

	public void UpdateFrom(IRecord other)
	{
		holder.UpdateFrom(other);
	}

	public void UpdateFrom(IRecord other, int count)
	{
		holder.UpdateFrom(other, count);
	}

	public IUpdatableAnnotation GetAnnotation()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IUpdatableAnnotation val = AnnotationFactory.Create(nameField.StringValue, new Range(startField.Int64Value, endField.Int64Value));
		List<KeyValuePair<string, string>> attributes = new List<KeyValuePair<string, string>>();
		if (stringAttributesField != null && stringAttributesField.BucketValue != null)
		{
			attributes = stringAttributesField.BucketValue.Select((KeyValuePair<FieldOccurrence, IField> pair) => new KeyValuePair<string, string>(pair.Key.Name, (string)pair.Value.Value)).ToList();
		}
		List<KeyValuePair<string, double>> numericalAttributes = new List<KeyValuePair<string, double>>();
		if (numericalAttributesField != null && numericalAttributesField.BucketValue != null)
		{
			numericalAttributes = numericalAttributesField.BucketValue.Select((KeyValuePair<FieldOccurrence, IField> pair) => new KeyValuePair<string, double>(pair.Key.Name, (double)pair.Value.Value)).ToList();
		}
		val.Attributes = attributes;
		val.Origin = originField.StringValue;
		val.Id = idField.Int32Value;
		val.NumericalAttributes = numericalAttributes;
		return val;
	}
}
