using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

internal sealed class TokenEnumerator : IEnumerator<IAnnotation>, IDisposable, IEnumerator
{
	private readonly Range window;

	private IEnumerator<IAnnotation> tokenAnnotations;

	private IAnnotationStoreReader annotationstoreReader;

	private SeekableTextReader textualFieldText;

	private bool emittedPunctuation;

	private IAnnotation currentAnnotation;

	private bool moreTokens;

	public IAnnotation Current => currentAnnotation;

	object IEnumerator.Current => Current;

	public TokenEnumerator(ITextualField field, Range window)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		Range val = new Range(0L, field.ContentSize);
		this.window = ((Range)(ref val)).Intersect(window);
		annotationstoreReader = ((IAnnotatableField)field).AnnotationStore.OpenReader();
		textualFieldText = field.GetContentReader(((Range)(ref this.window)).Start, ((Range)(ref this.window)).End);
		tokenAnnotations = AnnotationStoreReaderConvenience.Query(annotationstoreReader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "token"), ((Range)(ref this.window)).Start, ((Range)(ref this.window)).End).GetEnumerator();
		currentAnnotation = (IAnnotation)(object)AnnotationFactory.Create(string.Empty, new Range(((Range)(ref this.window)).Start, ((Range)(ref this.window)).Start));
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			((TextReader)(object)textualFieldText).Dispose();
			tokenAnnotations.Dispose();
			((IDisposable)annotationstoreReader).Dispose();
		}
	}

	public bool MoveNext()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (!emittedPunctuation)
		{
			moreTokens = tokenAnnotations.MoveNext();
			if (!moreTokens)
			{
				Range range = Current.Range;
				long end = ((Range)(ref range)).End;
				Range val = window;
				if (end != ((Range)(ref val)).End)
				{
					Range val2 = window;
					if (ScanForNonWhiteSpace(((Range)(ref val2)).End))
					{
						return true;
					}
				}
				return false;
			}
		}
		if (!moreTokens)
		{
			Range val3 = window;
			if (ScanForNonWhiteSpace(((Range)(ref val3)).End))
			{
				return true;
			}
			return false;
		}
		Range range2 = tokenAnnotations.Current.Range;
		long start = ((Range)(ref range2)).Start;
		Range range3 = Current.Range;
		if (start > ((Range)(ref range3)).End)
		{
			Range range4 = tokenAnnotations.Current.Range;
			if (ScanForNonWhiteSpace(((Range)(ref range4)).Start))
			{
				return true;
			}
		}
		Range range5 = tokenAnnotations.Current.Range;
		long start2 = ((Range)(ref range5)).Start;
		Range val4 = window;
		if (start2 >= ((Range)(ref val4)).Start)
		{
			Range range6 = tokenAnnotations.Current.Range;
			long end2 = ((Range)(ref range6)).End;
			Range val5 = window;
			if (end2 <= ((Range)(ref val5)).End)
			{
				currentAnnotation = tokenAnnotations.Current;
				emittedPunctuation = false;
				return true;
			}
		}
		return false;
	}

	private bool ScanForNonWhiteSpace(long scanningEndPosition)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Range range = Current.Range;
		long end = ((Range)(ref range)).End;
		Range val = window;
		long num = end - ((Range)(ref val)).Start;
		textualFieldText.Seek(num);
		Range range2 = Current.Range;
		long num2 = ((Range)(ref range2)).End;
		long num3 = -1L;
		for (; num2 < scanningEndPosition; num2++)
		{
			int num4 = ((TextReader)(object)textualFieldText).Read();
			if (num4 > 0 && !char.IsWhiteSpace((char)num4))
			{
				if (num3 < 0)
				{
					num3 = num2;
				}
			}
			else if (num3 >= 0)
			{
				currentAnnotation = (IAnnotation)(object)AnnotationFactory.Create(string.Empty, new Range(num3, num2));
				emittedPunctuation = true;
				return true;
			}
		}
		if (num3 >= 0)
		{
			currentAnnotation = (IAnnotation)(object)AnnotationFactory.Create(string.Empty, new Range(num3, num2));
			emittedPunctuation = true;
			return true;
		}
		return false;
	}

	public void Reset()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		tokenAnnotations.Dispose();
		IAnnotationStoreReader obj = annotationstoreReader;
		Func<IAnnotation, bool> obj2 = (IAnnotation x) => x.Name == "token";
		Range val = window;
		long start = ((Range)(ref val)).Start;
		Range val2 = window;
		tokenAnnotations = AnnotationStoreReaderConvenience.Query(obj, obj2, start, ((Range)(ref val2)).End).GetEnumerator();
		emittedPunctuation = false;
		textualFieldText.Seek(0L);
		string empty = string.Empty;
		Range val3 = window;
		long start2 = ((Range)(ref val3)).Start;
		Range val4 = window;
		currentAnnotation = (IAnnotation)(object)AnnotationFactory.Create(empty, new Range(start2, ((Range)(ref val4)).Start));
	}
}
