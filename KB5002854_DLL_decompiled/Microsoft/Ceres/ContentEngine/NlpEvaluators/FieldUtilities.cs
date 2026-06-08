using System;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

public static class FieldUtilities
{
	public static SeekableTextReader GetContentReader(this IField field)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		ITextualField val = (ITextualField)(object)((field is ITextualField) ? field : null);
		if (val != null)
		{
			return ((IContentReaderCursorField)val).ContentReader;
		}
		return (SeekableTextReader)new SeekableStringReader(field.Value.ToString());
	}

	public static long TextLength(this IField field)
	{
		ITextualField val = (ITextualField)(object)((field is ITextualField) ? field : null);
		if (val != null)
		{
			return val.ContentSize;
		}
		return field.Value.ToString().Length;
	}

	public static string GetSubstring(this IField field, Range range)
	{
		ITextualField val = (ITextualField)(object)((field is ITextualField) ? field : null);
		if (val != null)
		{
			return ((IAnnotatableField)val).Read(((Range)(ref range)).Start, ((Range)(ref range)).End);
		}
		string text = field.Value.ToString();
		return text.Substring((int)Math.Max(0L, Math.Min(text.Length, ((Range)(ref range)).Start)), (int)Math.Min(text.Length, Math.Max(0L, ((Range)(ref range)).End)));
	}
}
