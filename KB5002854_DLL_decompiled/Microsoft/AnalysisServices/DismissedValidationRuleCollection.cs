using System;
using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices;

public sealed class DismissedValidationRuleCollection : ICollection, IEnumerable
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

	internal DismissedValidationRuleCollection(AnnotationCollection parent)
	{
		ArrayList arrayList = new ArrayList();
		Annotation annotation = parent.Find("CA1792B06E6B48BDAD71EFE2A95A0F02");
		if (annotation != null)
		{
			XmlNode value = annotation.Value;
			if (value != null)
			{
				foreach (XmlNode childNode in value.ChildNodes)
				{
					DismissedValidationRule dismissedValidationRule = DismissedValidationRule.TryToLoadFrom(childNode);
					if (dismissedValidationRule != null)
					{
						arrayList.Add(dismissedValidationRule);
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

	public DismissedValidationRule Add(ValidationRule validationRule, string comments)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
		if (validationRule == null)
		{
			throw new ArgumentNullException("validationRule");
		}
		if (validationRule.Type == ValidationRuleType.Error)
		{
			throw new ArgumentException(SR.CannotDismissValidationErrors, "validationRule");
		}
		if (Find(validationRule) != null)
		{
			throw new InvalidOperationException(SR.Collections_ItemAlreadyExists);
		}
		DismissedValidationRule dismissedValidationRule = new DismissedValidationRule(validationRule, parent, comments);
		items.Add(dismissedValidationRule);
		return dismissedValidationRule;
	}

	public void Remove(DismissedValidationRule item)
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

	private DismissedValidationRule Find(ValidationRule validationRule)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			DismissedValidationRule dismissedValidationRule = (DismissedValidationRule)items[i];
			if (dismissedValidationRule.ValidationRule == validationRule)
			{
				return dismissedValidationRule;
			}
		}
		return null;
	}

	internal bool Contains(ValidationRule rule)
	{
		return Find(rule) != null;
	}

	internal void Dispose()
	{
		disposed = true;
		items = null;
		parent = null;
	}
}
