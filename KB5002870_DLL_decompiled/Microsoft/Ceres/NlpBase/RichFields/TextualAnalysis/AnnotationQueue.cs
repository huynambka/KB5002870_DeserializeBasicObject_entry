using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;

namespace Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

public class AnnotationQueue<T> : Queue<T> where T : IAnnotationRange
{
	public void DequeueUntilPostion(long position)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (position <= 0)
		{
			return;
		}
		while (true)
		{
			Range range = ((IAnnotationRange)Peek()).Range;
			if (((Range)(ref range)).End < position)
			{
				Dequeue();
				continue;
			}
			break;
		}
	}
}
