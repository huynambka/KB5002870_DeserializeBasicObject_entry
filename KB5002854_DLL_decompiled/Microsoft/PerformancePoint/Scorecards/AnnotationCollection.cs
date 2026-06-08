using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Annotation))]
[Serializable]
public class AnnotationCollection : ICollection, IEnumerable, ICloneable
{
	private Hashtable annotationCache = new Hashtable();

	private ArrayList annotationList = new ArrayList();

	public Annotation this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return annotationList[index] as Annotation;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", Helper.GetString("CanNotInsertNullValues", Helper.GetCurrentUICulture()));
			}
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			annotationCache.Remove((annotationList[index] as Annotation).GenerateKey());
			annotationCache.Add(value.GenerateKey(), value);
			annotationList[index] = value;
		}
	}

	public int Count => annotationCache.Count;

	public bool IsSynchronized => annotationCache.IsSynchronized;

	public object SyncRoot => annotationCache.SyncRoot;

	public object Clone()
	{
		AnnotationCollection annotationCollection = new AnnotationCollection();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Annotation annotation = (Annotation)enumerator.Current;
				annotationCollection.Add((Annotation)annotation.Clone());
			}
			return annotationCollection;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public void Add(Annotation annotation)
	{
		if (annotation == null)
		{
			throw new ArgumentNullException("annotation");
		}
		string text = annotation.GenerateKey();
		if (annotationCache.ContainsKey(text))
		{
			for (int i = 0; i < annotationList.Count; i++)
			{
				if ((annotationList[i] as Annotation).GenerateKey().Equals(text))
				{
					annotationList.RemoveAt(i);
				}
			}
			annotationCache.Remove(text);
		}
		annotationCache.Add(annotation.GenerateKey(), annotation);
		annotationList.Add(annotation);
	}

	public virtual bool Contains(Annotation annotation)
	{
		if (annotation == null)
		{
			throw new ArgumentNullException("annotation");
		}
		return annotationCache.ContainsKey(annotation.GenerateKey());
	}

	public void Remove(Annotation annotation)
	{
		if (annotation == null)
		{
			throw new ArgumentNullException("annotation");
		}
		string text = annotation.GenerateKey();
		if (!annotationCache.ContainsKey(text))
		{
			return;
		}
		for (int i = 0; i < annotationList.Count; i++)
		{
			if ((annotationList[i] as Annotation).GenerateKey().Equals(text))
			{
				annotationList.RemoveAt(i);
			}
		}
		annotationCache.Remove(text);
	}

	public void CopyTo(Array list, int index)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Annotation value = (Annotation)enumerator.Current;
				list.SetValue(value, index++);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public void CopyTo(Annotation[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		((ICollection)this).CopyTo((Array)array, index);
	}

	public IEnumerator GetEnumerator()
	{
		return annotationCache.Values.GetEnumerator();
	}
}
