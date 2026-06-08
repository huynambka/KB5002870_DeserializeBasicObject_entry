using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Expressions;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes.Textual;
using Microsoft.Ceres.NlpBase.RichTypes.Textual.BackingMechanisms;

namespace Microsoft.Ceres.NlpBase.RichFields;

[FunctionClassInfo(typeof(TextualFunctions), "Textual functions class")]
public static class TextualFunctions
{
	internal class NullableConverter
	{
		private readonly Func<IFieldTuple, IAnnotation, bool?> query;

		public NullableConverter(Func<IFieldTuple, IAnnotation, bool?> query)
		{
			this.query = query;
		}

		public bool Execute(IFieldTuple a, IAnnotation b)
		{
			return query(a, b) == true;
		}
	}

	private delegate void AlterAnnotation(ref IUpdatableAnnotation x, string value);

	private sealed class ChangeAttribute
	{
		private readonly string AttributeName;

		public ChangeAttribute(string attributeName)
		{
			AttributeName = attributeName;
		}

		public void Execute(ref IUpdatableAnnotation x, string value)
		{
			((IUpdatableAnnotationAttributes)x).SetAttribute(AttributeName, value);
		}
	}

	private enum Operations
	{
		Add,
		Remove,
		Update
	}

	private static string componentName = "TextualFunctions";

	private static readonly ParameterExpression AnnotationParameterExpression = Expression.Parameter(typeof(IAnnotation), "x");

	private static readonly ParameterExpression StringExpression = Expression.Parameter(typeof(string), "name");

	private static readonly Dictionary<string, object> AnnotationFieldMappings = new Dictionary<string, object>
	{
		{
			"Id",
			Expression.Property(AnnotationParameterExpression, "Id")
		},
		{
			"Start",
			Expression.Property(Expression.Property(AnnotationParameterExpression, "Range"), "Start")
		},
		{
			"End",
			Expression.Property(Expression.Property(AnnotationParameterExpression, "Range"), "End")
		},
		{
			"Name",
			Expression.Property(AnnotationParameterExpression, "Name")
		},
		{
			"Origin",
			Expression.Property(AnnotationParameterExpression, "Origin")
		},
		{
			"GetAttribute",
			Expression.Lambda(Expression.Call(AnnotationParameterExpression, typeof(IAnnotationAttributes).GetMethod("GetAttribute"), StringExpression), StringExpression)
		},
		{
			"GetNumericalAttribute",
			Expression.Lambda(Expression.Call(AnnotationParameterExpression, typeof(IAnnotationAttributes).GetMethod("GetNumericalAttribute"), StringExpression), StringExpression)
		}
	};

	private static readonly BoundedDictionary<string, Func<IAnnotation, bool>> CompiledPredicates = new BoundedDictionary<string, Func<IAnnotation, bool>>(20);

	private static readonly ReaderWriterLockSlim PredicateLock = new ReaderWriterLockSlim();

	public static long ToStringDefaultLimit => 65536L;

	public static ParameterExpression AnnotationExpression => AnnotationParameterExpression;

	public static Dictionary<string, object> AnnotationMappings => AnnotationFieldMappings;

	[FunctionInfo("Convert a textual field to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(TextualObject textualObject)
	{
		if (textualObject.ContentSize > ToStringDefaultLimit)
		{
			ULS.SendTraceTag(2241543u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Input is {0} characters long, but ToString(textualField) only supports strings up to {1} characters. Input will be truncated. Consider using ToString(textualField, length) instead.", new object[2] { textualObject.ContentSize, ToStringDefaultLimit });
		}
		return ToString(textualObject, 0L, ToStringDefaultLimit);
	}

	[FunctionInfo("Convert a textual field to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(TextualObject textualObject, long length)
	{
		return ToString(textualObject, 0L, length);
	}

	[FunctionInfo("Convert a textual field to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(TextualObject textualObject, long offset, long length)
	{
		if (textualObject == null)
		{
			return null;
		}
		if (offset >= textualObject.ContentSize)
		{
			return null;
		}
		if (offset < 0 || length < 0)
		{
			return null;
		}
		return textualObject.BackingMechanism.Substring(offset, offset + length);
	}

	[FunctionInfo("Convert a string to textual field")]
	[Groups("Convert")]
	public static TextualObject ToTextual([FunctionParameterInfo("string value to be converted to textual.", "value")] string value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return new TextualObject(value);
	}

	private static void ChangeName(ref IUpdatableAnnotation x, string value)
	{
		x.Name = value;
	}

	[FunctionInfo("Convert a string to textual field")]
	[Groups("Convert")]
	public static TextualObject EditAnnotations([FunctionParameterInfo("textual field containing annotations.", "input")] TextualObject input, [FunctionParameterInfo("Query for annotations to be processed.", "query")] string query, [FunctionParameterInfo("The annotation field to apply the expression to.", "target")] string target, [FunctionParameterInfo("Expression", "expression")] string expression)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		Func<IFieldTuple, IAnnotation, bool?> query2 = ParseExpression<bool?>(query, null, null);
		IAnnotationStoreReadWriter val = input.AnnotationStore.OpenReadWriter("EditAnnotations(" + query + "," + expression + ")");
		NullableConverter nullableConverter = new NullableConverter(query2);
		Func<IAnnotation, bool> func = CreateWrapper(nullableConverter.Execute, null);
		IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query(input.AnnotationStore.OpenReader(), func, false);
		Func<IFieldTuple, IAnnotation, string> func2 = ParseExpression<string>(expression, null, null);
		AlterAnnotation alterAnnotation;
		if (target == "Name")
		{
			alterAnnotation = ChangeName;
		}
		else if (target.StartsWith("Attributes", StringComparison.Ordinal))
		{
			string text = target.Substring(target.IndexOf("\"", StringComparison.Ordinal) + 1);
			string attributeName = text.Substring(0, text.IndexOf("\"", StringComparison.Ordinal));
			alterAnnotation = new ChangeAttribute(attributeName).Execute;
		}
		else
		{
			if (!target.StartsWith("NumericalAttributes", StringComparison.Ordinal))
			{
				throw new ArgumentException("illegal target");
			}
			string text2 = target.Substring(target.IndexOf("\"", StringComparison.Ordinal) + 1);
			string attribute = text2.Substring(0, text2.IndexOf("\"", StringComparison.Ordinal));
			alterAnnotation = delegate(ref IUpdatableAnnotation reference, string s)
			{
				((IUpdatableAnnotationAttributes)reference).SetNumericalAttribute(attribute, double.Parse(s));
			};
		}
		foreach (IAnnotation item in enumerable)
		{
			IUpdatableAnnotation x = item.ForUpdate();
			string value = func2(null, item);
			alterAnnotation(ref x, value);
			val.Update(x);
		}
		val.Checkpoint(Range.MaxRange);
		((IAnnotationStoreReader)val).Close();
		return input;
	}

	private static Func<IFieldTuple, IAnnotation, TReturn> ParseExpression<TReturn>(string predicate, IEvaluationContext context, IRecordTypeDescriptor typeDescriptor)
	{
		if (string.IsNullOrEmpty(predicate))
		{
			Expression body = Expression.Constant(true, typeof(bool?));
			Expression<Func<IFieldTuple, IAnnotation, TReturn>> expression = Expression.Lambda<Func<IFieldTuple, IAnnotation, TReturn>>(body, new ParameterExpression[2]
			{
				Expression.Parameter(typeof(IFieldTuple), null),
				Expression.Parameter(typeof(IAnnotation), string.Empty)
			});
			return expression.Compile();
		}
		return EvaluatorFunctionBinder.BindFunction<IAnnotation, TReturn>(predicate, context, typeDescriptor, AnnotationExpression, AnnotationMappings);
	}

	private static Func<IAnnotation, TReturn> CreateWrapper<TReturn>(Func<IFieldTuple, IAnnotation, TReturn> original, IFieldTuple record)
	{
		return (IAnnotation x) => original(record, x);
	}

	[FunctionInfo("Cuts annotations out of a textual field and returns a new textual field without them.")]
	[Groups("Convert")]
	public static TextualObject ClipOutTextual([FunctionParameterInfo("textual field containing annotations to be clipped out.", "input")] TextualObject input, [FunctionParameterInfo("name of the annotation to be removed.", "names")] string name)
	{
		return ClipOutTextual(input, new List<string> { name });
	}

	[FunctionInfo("Cuts annotations out of a textual field and returns a new textual field without them.")]
	[Groups("Convert")]
	public static TextualObject ClipOutTextual([FunctionParameterInfo("textual field containing annotations to be clipped.", "input")] TextualObject input, [FunctionParameterInfo("annotations to be removed.", "names")] IList<string> names)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> enumerable = val.Query((Func<IAnnotation, bool>)((IAnnotation x) => names.Contains(x.Name)), (SortOrder)1, true);
			if (IsAnnotationListEmpty(enumerable))
			{
				return new TextualObject(input);
			}
			TextualObject val2 = new TextualObject();
			IAnnotationStoreReadWriter val3 = val2.AnnotationStore.OpenReadWriter("TextualClip");
			try
			{
				Dictionary<IAnnotation, long> unclosedAnnotations = new Dictionary<IAnnotation, long>();
				long num = 0L;
				long num2 = 0L;
				long num3 = 0L;
				foreach (IAnnotation item in enumerable)
				{
					Range range = item.Range;
					if (((Range)(ref range)).End <= num3)
					{
						continue;
					}
					Range range2 = item.Range;
					long start = ((Range)(ref range2)).Start;
					Range range3 = item.Range;
					long end = ((Range)(ref range3)).End;
					if (start == end)
					{
						continue;
					}
					if (start > num3)
					{
						if (val2.ContentSize > 0)
						{
							val2.Append(" ");
							num--;
						}
						val2.Append(input.BackingMechanism.Substring(num3, start));
						AnnotateRegion(val, val3, num2, num3, start, end, num, unclosedAnnotations);
						num2 = start;
						num3 = end;
						num += end - start;
					}
					else if (end > num3)
					{
						num += end - num3;
						num3 = end;
					}
				}
				if (input.ContentSize > num3)
				{
					if (num3 > num2)
					{
						val2.Append(" ");
						num--;
					}
					val2.Append(input.BackingMechanism.Substring(num3, input.ContentSize));
					AnnotateRegion(val, val3, num2, num3, input.ContentSize, input.ContentSize, num, unclosedAnnotations);
				}
				val3.Checkpoint(Range.MaxRange);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			val2.Seal();
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool IsAnnotationListEmpty(IEnumerable<IAnnotation> annotations)
	{
		IEnumerator<IAnnotation> enumerator = annotations.GetEnumerator();
		enumerator.MoveNext();
		return enumerator.Current == null;
	}

	private static void AnnotateRegion(IAnnotationStoreReader annotationReader, IAnnotationStoreReadWriter annotationWriter, long previousClipStart, long previousClipEnd, long nextClipStart, long nextClipEnd, long numRemovedChars, IDictionary<IAnnotation, long> unclosedAnnotations)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query(annotationReader, (Func<IAnnotation, bool>)delegate(IAnnotation x)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			Range range3 = x.Range;
			if (((Range)(ref range3)).Start < nextClipStart)
			{
				Range range4 = x.Range;
				if (((Range)(ref range4)).End > previousClipEnd)
				{
					Range range5 = x.Range;
					if (((Range)(ref range5)).End <= nextClipEnd)
					{
						goto IL_0086;
					}
				}
			}
			Range range6 = x.Range;
			if (((Range)(ref range6)).End > previousClipEnd)
			{
				Range range7 = x.Range;
				if (((Range)(ref range7)).Start >= previousClipStart)
				{
					Range range8 = x.Range;
					if (((Range)(ref range8)).Start < nextClipStart)
					{
						goto IL_0086;
					}
				}
			}
			return false;
			IL_0086:
			Range range9 = x.Range;
			long start = ((Range)(ref range9)).Start;
			Range range10 = x.Range;
			return start != ((Range)(ref range10)).End;
		}, false);
		foreach (IAnnotation item in enumerable)
		{
			Range range = item.Range;
			if (((Range)(ref range)).Start < previousClipStart)
			{
				long num = unclosedAnnotations[item];
				long num2 = ComputeAnnotationEnd(item, numRemovedChars, nextClipStart);
				annotationWriter.Add(item.Name, new Range(num, num2));
				unclosedAnnotations.Remove(item);
				continue;
			}
			long num3 = ComputeAnnotationStart(item, numRemovedChars, previousClipEnd);
			Range range2 = item.Range;
			if (((Range)(ref range2)).End > nextClipEnd)
			{
				unclosedAnnotations[item] = num3;
				continue;
			}
			long num4 = ComputeAnnotationEnd(item, numRemovedChars, nextClipStart);
			annotationWriter.Add(item.Name, new Range(num3, num4));
		}
	}

	private static long ComputeAnnotationStart(IAnnotation annotation, long numRemovedChars, long previousClipEnd)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Range range = annotation.Range;
		if (((Range)(ref range)).Start >= previousClipEnd)
		{
			Range range2 = annotation.Range;
			return ((Range)(ref range2)).Start - numRemovedChars;
		}
		return previousClipEnd - numRemovedChars;
	}

	private static long ComputeAnnotationEnd(IAnnotation annotation, long numRemovedChars, long nextClipStart)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Range range = annotation.Range;
		if (((Range)(ref range)).End <= nextClipStart)
		{
			Range range2 = annotation.Range;
			return ((Range)(ref range2)).End - numRemovedChars;
		}
		return nextClipStart - numRemovedChars + 1;
	}

	[FunctionInfo("Cuts annotations out of a textual field and returns them as a new textual field.")]
	[Groups("Convert")]
	public static TextualObject ClipTextual([FunctionParameterInfo("textual field containing annotations to be clipped.", "input")] TextualObject input, [FunctionParameterInfo("annotation name whose offsets will be used for clipping.", "name")] string name, [FunctionParameterInfo("set to true to keep input even if no annotations named from name are found.", "preserve")] bool preserve)
	{
		return ClipTextual(input, new List<string> { name }, preserve);
	}

	[FunctionInfo("Cuts annotations out of a textual field and returns them as a new textual field.")]
	[Groups("Convert")]
	public static TextualObject ClipTextual([FunctionParameterInfo("textual field containing annotations to be clipped.", "input")] TextualObject input, [FunctionParameterInfo("annotation names whose offsets will be used for clipping.", "name")] IList<string> names, [FunctionParameterInfo("set to true to keep input even if no annotations named from name are found.", "preserve")] bool preserve)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> enumerable = val.Query((Func<IAnnotation, bool>)((IAnnotation x) => names.Contains(x.Name)), (SortOrder)1, true);
			if (IsAnnotationListEmpty(enumerable))
			{
				return preserve ? new TextualObject(input) : new TextualObject(string.Empty);
			}
			TextualObject val2 = new TextualObject();
			IAnnotationStoreReadWriter val3 = val2.AnnotationStore.OpenReadWriter("TextualClip");
			try
			{
				Dictionary<IAnnotation, long> dictionary = new Dictionary<IAnnotation, long>();
				long num = 0L;
				long previousClipStart = 0L;
				long previousClipEnd = 0L;
				long num2 = 0L;
				foreach (IAnnotation item in enumerable)
				{
					Range range = item.Range;
					long start = ((Range)(ref range)).Start;
					Range range2 = item.Range;
					long end = ((Range)(ref range2)).End;
					if (end <= num2 || start == end)
					{
						continue;
					}
					if (start > num2)
					{
						if (val2.ContentSize > 0)
						{
							val2.Append(" ");
							num--;
						}
						num += start - num2;
						previousClipStart = num2;
						previousClipEnd = start;
					}
					val2.Append(input.BackingMechanism.Substring(start, end));
					AnnotateRegion(val, val3, previousClipStart, previousClipEnd, end, end, num, dictionary);
					previousClipStart = end;
					previousClipEnd = end;
					num2 = end;
				}
				foreach (KeyValuePair<IAnnotation, long> item2 in dictionary)
				{
					val3.Add(item2.Key.Name, new Range(item2.Value, val2.ContentSize));
				}
				val3.Checkpoint(Range.MaxRange);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			val2.Seal();
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[FunctionInfo("Adds a New String Attribute to an Annotation.")]
	[Groups("String")]
	public static TextualObject AddAnnotationAttribute(TextualObject input, string query, string attributeName, string attributeValue, bool forceOperation, bool copyField)
	{
		return UpdateAnnotationStringAttributes(input, query, Operations.Add, attributeName, attributeValue, forceOperation, copyField);
	}

	[FunctionInfo("Adds a New Numerical Attribute to an Annotation.")]
	[Groups("String")]
	public static TextualObject AddAnnotationAttribute(TextualObject input, string query, string attributeName, double attributeValue, bool forceOperation, bool copyField)
	{
		return UpdateAnnotationNumericalAttributes(input, query, Operations.Add, attributeName, attributeValue, forceOperation, copyField);
	}

	[FunctionInfo("Deletes an Attribute from an Annotation.")]
	[Groups("String")]
	public static TextualObject RemoveAnnotationAttribute(TextualObject input, string query, string attributeName, bool copyField)
	{
		TextualObject input2 = UpdateAnnotationStringAttributes(input, query, Operations.Remove, attributeName, string.Empty, forceOperation: false, copyField);
		return UpdateAnnotationNumericalAttributes(input2, query, Operations.Remove, attributeName, 0.0, forceOperation: false, copyField: false);
	}

	[FunctionInfo("Updates a String Attribute in an Annotation.")]
	[Groups("String")]
	public static TextualObject UpdateAnnotationAttribute(TextualObject input, string query, string attributeName, string attributeValue, bool forceOperation, bool copyField)
	{
		return UpdateAnnotationStringAttributes(input, query, Operations.Update, attributeName, attributeValue, forceOperation, copyField);
	}

	[FunctionInfo("Updates a Numerical Attribute in an Annotation.")]
	[Groups("String")]
	public static TextualObject UpdateAnnotationAttribute(TextualObject input, string query, string attributeName, double attributeValue, bool forceOperation, bool copyField)
	{
		return UpdateAnnotationNumericalAttributes(input, query, Operations.Update, attributeName, attributeValue, forceOperation, copyField);
	}

	private static IEnumerable<IAnnotation> GetAnnotations(IAnnotationStoreReader inputReader, string query)
	{
		if (string.IsNullOrEmpty(query))
		{
			return inputReader.Query((SortOrder)0);
		}
		PredicateLock.EnterUpgradeableReadLock();
		Func<IAnnotation, bool> func = default(Func<IAnnotation, bool>);
		try
		{
			if (!CompiledPredicates.TryGetValue(query, ref func))
			{
				PredicateLock.EnterWriteLock();
				try
				{
					Expression<Func<IAnnotation, bool>> expression = ParsePredicate(query);
					if (expression == null)
					{
						return null;
					}
					func = expression.Compile();
					CompiledPredicates.Add(query, func);
				}
				finally
				{
					PredicateLock.ExitWriteLock();
				}
			}
		}
		finally
		{
			PredicateLock.ExitUpgradeableReadLock();
		}
		return inputReader.Query(func, (SortOrder)0, true);
	}

	private static TextualObject UpdateAnnotationStringAttributes(TextualObject input, string query, Operations operation, string attributeName, string attributeValue, bool forceOperation, bool copyField)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		if (input == null || string.IsNullOrEmpty(attributeName) || query == null)
		{
			ULS.SendTraceTag(2241544u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : A required parameter is invalid. Returning the input field without any alternation.");
			return input;
		}
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> annotations = GetAnnotations(val, query);
			if (annotations == null)
			{
				ULS.SendTraceTag(2241545u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Could not retrieve the annotations. Returning the input field without any alternation.");
				return input;
			}
			TextualObject val2 = (TextualObject)((!copyField) ? ((object)input) : ((object)new TextualObject(input)));
			IAnnotationStoreReadWriter val3 = val2.AnnotationStore.OpenReadWriter("ExpressionEngine");
			try
			{
				foreach (IAnnotation item in annotations)
				{
					IUpdatableAnnotation val4 = item.ForUpdate();
					switch (operation)
					{
					case Operations.Add:
						if (forceOperation || ((IAnnotationAttributes)val4).GetAttribute(attributeName) == null)
						{
							((IUpdatableAnnotationAttributes)val4).SetAttribute(attributeName, attributeValue);
							break;
						}
						ULS.SendTraceTag(2241546u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Failed to add the new attribute. The attribute {0} already exists.", new object[1] { attributeName });
						break;
					case Operations.Remove:
						val4.Remove(attributeName);
						break;
					case Operations.Update:
						if (forceOperation || ((IAnnotationAttributes)val4).GetAttribute(attributeName) != null)
						{
							((IUpdatableAnnotationAttributes)val4).SetAttribute(attributeName, attributeValue);
							break;
						}
						ULS.SendTraceTag(2241547u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Failed to update the attribute contents. The requested attribute {0} does not exist.", new object[1] { attributeName });
						break;
					}
					val3.Update(val4);
				}
				val3.Checkpoint(Range.MaxRange);
				return val2;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[FunctionInfo("Gets the value of all annotations as a list.")]
	[Groups("String")]
	public static IList<string> AppendAnnotationAttributeValues(IList<string> list, TextualObject input, string query, string attributeName)
	{
		return AppendAnnotationAttributeValues(list, input, query, attributeName, fallBackToSurfaceForm: false);
	}

	[FunctionInfo("Gets the value of all annotations as a list.")]
	[Groups("String")]
	public static IList<string> AppendAnnotationAttributeValues(IList<string> list, TextualObject input, string query, string attributeName, bool fallBackToSurfaceForm)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (input == null || query == null)
		{
			return list;
		}
		if (list == null)
		{
			list = new List<string>();
		}
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> annotations = GetAnnotations(val, query);
			if (annotations == null)
			{
				return list;
			}
			foreach (IAnnotation item in annotations)
			{
				string text = ((IAnnotationAttributes)item).GetAttribute(attributeName);
				if (text == null && fallBackToSurfaceForm)
				{
					ITextualFieldBackingMechanism backingMechanism = input.BackingMechanism;
					Range range = item.Range;
					long start = ((Range)(ref range)).Start;
					Range range2 = item.Range;
					text = backingMechanism.Substring(start, ((Range)(ref range2)).End);
				}
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2241548u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200, componentName + " : Extracted Annotations: <name>" + string.Join(",", list) + "</name>");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return list;
	}

	[FunctionInfo("Gets the value of all annotations as a list.")]
	[Groups("String")]
	public static IList<string> GetAnnotationAttributeValues(TextualObject input, string query, string attributeName, bool removeDuplicates)
	{
		return GetAnnotationAttributeValues(input, query, attributeName, removeDuplicates, fallBackToSurfaceForm: false);
	}

	[FunctionInfo("Gets the value of all annotations as a list.")]
	[Groups("String")]
	public static IList<string> GetAnnotationAttributeValues(TextualObject input, string query, string attributeName, bool removeDuplicates, bool fallBackToSurfaceForm)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		if (input == null || query == null)
		{
			return null;
		}
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> annotations = GetAnnotations(val, query);
			if (annotations == null)
			{
				return null;
			}
			if (!removeDuplicates)
			{
				foreach (IAnnotation item in annotations)
				{
					string text = ((IAnnotationAttributes)item).GetAttribute(attributeName);
					if (text == null && fallBackToSurfaceForm)
					{
						ITextualFieldBackingMechanism backingMechanism = input.BackingMechanism;
						Range range = item.Range;
						long start = ((Range)(ref range)).Start;
						Range range2 = item.Range;
						text = backingMechanism.Substring(start, ((Range)(ref range2)).End);
					}
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
				return list;
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (IAnnotation item2 in annotations)
			{
				string text2 = ((IAnnotationAttributes)item2).GetAttribute(attributeName);
				if (text2 == null && fallBackToSurfaceForm)
				{
					ITextualFieldBackingMechanism backingMechanism2 = input.BackingMechanism;
					Range range3 = item2.Range;
					long start2 = ((Range)(ref range3)).Start;
					Range range4 = item2.Range;
					text2 = backingMechanism2.Substring(start2, ((Range)(ref range4)).End);
				}
				if (!string.IsNullOrEmpty(text2) && !hashSet.Contains(text2))
				{
					list.Add(text2);
					hashSet.Add(text2);
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[FunctionInfo("Gets the value of all annotations as a list.")]
	[Groups("String")]
	public static List<string> GetAnnotationSurfaceForms(TextualObject input, string query, bool removeDuplicates)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		if (input == null || query == null)
		{
			return null;
		}
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> annotations = GetAnnotations(val, query);
			if (annotations == null)
			{
				return null;
			}
			if (!removeDuplicates)
			{
				return annotations.Select(delegate(IAnnotation annotation)
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					ITextualFieldBackingMechanism backingMechanism2 = input.BackingMechanism;
					Range range3 = annotation.Range;
					long start2 = ((Range)(ref range3)).Start;
					Range range4 = annotation.Range;
					return backingMechanism2.Substring(start2, ((Range)(ref range4)).End);
				}).ToList();
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (IAnnotation item2 in annotations)
			{
				ITextualFieldBackingMechanism backingMechanism = input.BackingMechanism;
				Range range = item2.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = item2.Range;
				string item = backingMechanism.Substring(start, ((Range)(ref range2)).End);
				if (!hashSet.Contains(item))
				{
					list.Add(item);
					hashSet.Add(item);
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[FunctionInfo("Gets the value of all annotations as a string.")]
	[Groups("String")]
	public static string GetAnnotationSurfaceForms(TextualObject input, string query, string delimiter, bool removeDuplicates)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		if (input == null || query == null || string.IsNullOrEmpty(delimiter))
		{
			return null;
		}
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> annotations = GetAnnotations(val, query);
			if (annotations == null)
			{
				return null;
			}
			HashSet<string> hashSet = new HashSet<string>();
			bool flag2 = false;
			foreach (IAnnotation item in annotations)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					flag2 = true;
				}
				ITextualFieldBackingMechanism backingMechanism = input.BackingMechanism;
				Range range = item.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = item.Range;
				string text = backingMechanism.Substring(start, ((Range)(ref range2)).End);
				if (removeDuplicates)
				{
					if (!hashSet.Contains(text))
					{
						if (flag2)
						{
							stringBuilder.Append(delimiter);
						}
						stringBuilder.Append(text);
						hashSet.Add(text);
					}
				}
				else
				{
					if (flag2)
					{
						stringBuilder.Append(delimiter);
					}
					stringBuilder.Append(text);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return stringBuilder.ToString();
	}

	private static TextualObject UpdateAnnotationNumericalAttributes(TextualObject input, string query, Operations operation, string attributeName, double attributeValue, bool forceOperation, bool copyField)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		if (input == null || string.IsNullOrEmpty(attributeName) || query == null)
		{
			ULS.SendTraceTag(2241549u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : A required parameter is invalid. Returning the input field without any alternation.");
			return input;
		}
		IAnnotationStoreReader val = input.AnnotationStore.OpenReader();
		try
		{
			IEnumerable<IAnnotation> annotations = GetAnnotations(val, query);
			if (annotations == null)
			{
				ULS.SendTraceTag(2241550u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Could not retrieve the annotations. Returning the input field without any alternation.");
				return input;
			}
			TextualObject val2 = (TextualObject)((!copyField) ? ((object)input) : ((object)new TextualObject(input)));
			IAnnotationStoreReadWriter val3 = val2.AnnotationStore.OpenReadWriter("ExpressionEngine");
			try
			{
				foreach (IAnnotation item in annotations)
				{
					IUpdatableAnnotation val4 = item.ForUpdate();
					switch (operation)
					{
					case Operations.Add:
						if (forceOperation || ((IAnnotationAttributes)val4).GetNumericalAttribute(attributeName) == -1.0)
						{
							((IUpdatableAnnotationAttributes)val4).SetNumericalAttribute(attributeName, attributeValue);
							break;
						}
						ULS.SendTraceTag(2241551u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Failed to add the new attribute. The attribute {0} already exists.", new object[1] { attributeName });
						break;
					case Operations.Remove:
						val4.RemoveNumerical(attributeName);
						break;
					case Operations.Update:
						if (forceOperation || ((IAnnotationAttributes)val4).GetNumericalAttribute(attributeName) != -1.0)
						{
							((IUpdatableAnnotationAttributes)val4).SetNumericalAttribute(attributeName, attributeValue);
							break;
						}
						ULS.SendTraceTag(2241552u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Failed to update the attribute contents. The requested attribute {0} does not exist.", new object[1] { attributeName });
						break;
					}
					val3.Update(val4);
				}
				val3.Checkpoint(Range.MaxRange);
				return val2;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static Expression<Func<IAnnotation, bool>> ParsePredicate(string predicate)
	{
		FunctionRegistry instance = FunctionRegistry.Instance;
		try
		{
			return (Expression<Func<IAnnotation, bool>>)FunctionBinder.BindPredicate(new ParameterExpression[1] { AnnotationParameterExpression }, typeof(bool), predicate, instance, AnnotationFieldMappings);
		}
		catch (ParseException)
		{
			ULS.SendTraceTag(2241553u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, componentName + " : Failed to parse the predicate - <name>{0}</name>", new object[1] { predicate });
			return null;
		}
	}
}
