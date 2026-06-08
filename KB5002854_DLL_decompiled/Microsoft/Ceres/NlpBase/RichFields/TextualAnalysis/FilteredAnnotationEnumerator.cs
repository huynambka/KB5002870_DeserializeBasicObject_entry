using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;

namespace Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

public class FilteredAnnotationEnumerator : IEnumerator<IAnnotation>, IDisposable, IEnumerator
{
	private IEnumerator<IAnnotation> wrappedEnumerator;

	private IEnumerator<IAnnotation> filterEnumerator;

	private IAnnotation current;

	private bool haveAnnotationsToFilter;

	public IAnnotation Current => current;

	object IEnumerator.Current => Current;

	public FilteredAnnotationEnumerator(IEnumerator<IAnnotation> wrappedEnumerator, IEnumerator<IAnnotation> filterEnumerator)
	{
		this.wrappedEnumerator = wrappedEnumerator;
		this.filterEnumerator = filterEnumerator;
		haveAnnotationsToFilter = this.filterEnumerator != null && this.filterEnumerator.MoveNext();
	}

	public bool MoveNext()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!wrappedEnumerator.MoveNext())
		{
			return false;
		}
		long end = 0L;
		Range range = wrappedEnumerator.Current.Range;
		if (FindFilteredRange(((Range)(ref range)).End, ref end))
		{
			while (true)
			{
				Range range2 = wrappedEnumerator.Current.Range;
				if (((Range)(ref range2)).Start > end)
				{
					break;
				}
				if (!wrappedEnumerator.MoveNext())
				{
					return false;
				}
			}
		}
		IAnnotation val = wrappedEnumerator.Current;
		current = val;
		return true;
	}

	private bool FindFilteredRange(long pos, ref long end)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		while (haveAnnotationsToFilter)
		{
			Range range = filterEnumerator.Current.Range;
			if (((Range)(ref range)).Start > pos)
			{
				break;
			}
			Range range2 = filterEnumerator.Current.Range;
			long start = ((Range)(ref range2)).Start;
			Range range3 = filterEnumerator.Current.Range;
			if (start == ((Range)(ref range3)).End)
			{
				if (!filterEnumerator.MoveNext())
				{
					haveAnnotationsToFilter = false;
				}
				continue;
			}
			result = true;
			Range range4 = filterEnumerator.Current.Range;
			long end2 = ((Range)(ref range4)).End;
			if (end2 > end)
			{
				end = end2;
			}
			if (!filterEnumerator.MoveNext())
			{
				haveAnnotationsToFilter = false;
			}
		}
		return result;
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
			if (wrappedEnumerator != null)
			{
				wrappedEnumerator.Dispose();
				wrappedEnumerator = null;
			}
			if (filterEnumerator != null)
			{
				filterEnumerator.Dispose();
				filterEnumerator = null;
			}
		}
	}

	public void Reset()
	{
		throw new NotSupportedException("Annotationstore does not support Reset().");
	}
}
