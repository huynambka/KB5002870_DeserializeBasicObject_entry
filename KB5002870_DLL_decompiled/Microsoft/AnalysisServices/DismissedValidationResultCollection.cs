using System;
using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices;

public sealed class DismissedValidationResultCollection : ICollection, IEnumerable
{
	private bool disposed;

	private AnnotationCollection parent;

	private ArrayList items;

	bool ICollection.IsSynchronized
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(ToString());
			}
			return false;
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(ToString());
			}
			return this;
		}
	}

	public int Count
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(ToString());
			}
			return items.Count;
		}
	}

	internal DismissedValidationResultCollection(AnnotationCollection parent)
	{
		ArrayList arrayList = new ArrayList();
		Annotation annotation = parent.Find("B77886FF900E4C18A95F79A6BFA488A9");
		if (annotation != null)
		{
			XmlNode value = annotation.Value;
			if (value != null)
			{
				foreach (XmlNode childNode in value.ChildNodes)
				{
					DismissedValidationResult dismissedValidationResult = DismissedValidationResult.TryToLoadFrom(childNode);
					if (dismissedValidationResult != null)
					{
						arrayList.Add(dismissedValidationResult);
					}
				}
			}
		}
		this.parent = parent;
		items = arrayList;
	}

	void ICollection.CopyTo(Array array, int index)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
		items.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
		return items.GetEnumerator();
	}

	public DismissedValidationResult Add(ValidationResult validationResult, string comments)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
		if (validationResult == null)
		{
			throw new ArgumentNullException("validationResult");
		}
		if (validationResult.Rule.Type == ValidationRuleType.Error)
		{
			throw new ArgumentException(SR.CannotDismissValidationErrors, "validationResult");
		}
		if (Find(validationResult) != null)
		{
			throw new InvalidOperationException(SR.Collections_ItemAlreadyExists);
		}
		DismissedValidationResult dismissedValidationResult = new DismissedValidationResult(validationResult, parent, comments);
		items.Add(dismissedValidationResult);
		return dismissedValidationResult;
	}

	public void Remove(DismissedValidationResult item)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
		int num = items.IndexOf(item);
		if (num >= 0)
		{
			item.RemoveFromAnnotations();
			items.RemoveAt(num);
		}
	}

	private DismissedValidationResult Find(ValidationResult validationResult)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			DismissedValidationResult dismissedValidationResult = (DismissedValidationResult)items[i];
			if (validationResult.IsTheSame(dismissedValidationResult.ValidationResult))
			{
				return dismissedValidationResult;
			}
		}
		return null;
	}

	internal bool Contains(ModelComponent obj, ValidationRule rule, params string[] parameters)
	{
		return Find(new ValidationResult(obj, rule, parameters)) != null;
	}

	internal void Dispose()
	{
		disposed = true;
		items = null;
		parent = null;
	}
}
