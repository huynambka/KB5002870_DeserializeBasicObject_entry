using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmDirectValueAnnotationsManager : IEdmDirectValueAnnotationsManager
{
	private VersioningDictionary<IEdmElement, object> annotationsDictionary;

	private object annotationsDictionaryLock = new object();

	private VersioningList<IEdmElement> unsortedElements = VersioningList<IEdmElement>.Create();

	private object unsortedElementsLock = new object();

	public EdmDirectValueAnnotationsManager()
	{
		annotationsDictionary = VersioningDictionary<IEdmElement, object>.Create(CompareElements);
	}

	public IEnumerable<IEdmDirectValueAnnotation> GetDirectValueAnnotations(IEdmElement element)
	{
		VersioningDictionary<IEdmElement, object> annotationsDictionary = this.annotationsDictionary;
		IEnumerable<IEdmDirectValueAnnotation> immutableAnnotations = GetAttachedAnnotations(element);
		object transientAnnotations = GetTransientAnnotations(element, annotationsDictionary);
		if (immutableAnnotations != null)
		{
			foreach (IEdmDirectValueAnnotation existingAnnotation in immutableAnnotations)
			{
				if (!IsDead(existingAnnotation.NamespaceUri, existingAnnotation.Name, transientAnnotations))
				{
					yield return existingAnnotation;
				}
			}
		}
		foreach (IEdmDirectValueAnnotation item in TransientAnnotations(transientAnnotations))
		{
			yield return item;
		}
	}

	public void SetAnnotationValue(IEdmElement element, string namespaceName, string localName, object value)
	{
		lock (annotationsDictionaryLock)
		{
			VersioningDictionary<IEdmElement, object> versioningDictionary = annotationsDictionary;
			SetAnnotationValue(element, namespaceName, localName, value, ref versioningDictionary);
			annotationsDictionary = versioningDictionary;
		}
	}

	public void SetAnnotationValues(IEnumerable<IEdmDirectValueAnnotationBinding> annotations)
	{
		lock (annotationsDictionaryLock)
		{
			VersioningDictionary<IEdmElement, object> versioningDictionary = annotationsDictionary;
			foreach (IEdmDirectValueAnnotationBinding annotation in annotations)
			{
				SetAnnotationValue(annotation.Element, annotation.NamespaceUri, annotation.Name, annotation.Value, ref versioningDictionary);
			}
			annotationsDictionary = versioningDictionary;
		}
	}

	public object GetAnnotationValue(IEdmElement element, string namespaceName, string localName)
	{
		VersioningDictionary<IEdmElement, object> versioningDictionary = annotationsDictionary;
		return GetAnnotationValue(element, namespaceName, localName, versioningDictionary);
	}

	public object[] GetAnnotationValues(IEnumerable<IEdmDirectValueAnnotationBinding> annotations)
	{
		VersioningDictionary<IEdmElement, object> versioningDictionary = annotationsDictionary;
		object[] array = new object[annotations.Count()];
		int num = 0;
		foreach (IEdmDirectValueAnnotationBinding annotation in annotations)
		{
			array[num++] = GetAnnotationValue(annotation.Element, annotation.NamespaceUri, annotation.Name, versioningDictionary);
		}
		return array;
	}

	protected virtual IEnumerable<IEdmDirectValueAnnotation> GetAttachedAnnotations(IEdmElement element)
	{
		return null;
	}

	private static void SetAnnotation(IEnumerable<IEdmDirectValueAnnotation> immutableAnnotations, ref object transientAnnotations, string namespaceName, string localName, object value)
	{
		bool flag = false;
		if (immutableAnnotations != null && immutableAnnotations.Any((IEdmDirectValueAnnotation existingAnnotation) => existingAnnotation.NamespaceUri == namespaceName && existingAnnotation.Name == localName))
		{
			flag = true;
		}
		if (value == null && !flag)
		{
			RemoveTransientAnnotation(ref transientAnnotations, namespaceName, localName);
			return;
		}
		if (namespaceName == "http://schemas.microsoft.com/ado/2011/04/edm/documentation" && value != null && !(value is IEdmDocumentation))
		{
			throw new InvalidOperationException(Strings.Annotations_DocumentationPun(value.GetType().Name));
		}
		IEdmDirectValueAnnotation edmDirectValueAnnotation = ((value != null) ? new EdmDirectValueAnnotation(namespaceName, localName, value) : new EdmDirectValueAnnotation(namespaceName, localName));
		if (transientAnnotations == null)
		{
			transientAnnotations = edmDirectValueAnnotation;
			return;
		}
		if (transientAnnotations is IEdmDirectValueAnnotation edmDirectValueAnnotation2)
		{
			if (edmDirectValueAnnotation2.NamespaceUri == namespaceName && edmDirectValueAnnotation2.Name == localName)
			{
				transientAnnotations = edmDirectValueAnnotation;
			}
			else
			{
				transientAnnotations = VersioningList<IEdmDirectValueAnnotation>.Create().Add(edmDirectValueAnnotation2).Add(edmDirectValueAnnotation);
			}
			return;
		}
		VersioningList<IEdmDirectValueAnnotation> versioningList = (VersioningList<IEdmDirectValueAnnotation>)transientAnnotations;
		for (int num = 0; num < versioningList.Count; num++)
		{
			IEdmDirectValueAnnotation edmDirectValueAnnotation3 = versioningList[num];
			if (edmDirectValueAnnotation3.NamespaceUri == namespaceName && edmDirectValueAnnotation3.Name == localName)
			{
				versioningList = versioningList.RemoveAt(num);
				break;
			}
		}
		transientAnnotations = versioningList.Add(edmDirectValueAnnotation);
	}

	private static IEdmDirectValueAnnotation FindTransientAnnotation(object transientAnnotations, string namespaceName, string localName)
	{
		if (transientAnnotations != null)
		{
			if (!(transientAnnotations is IEdmDirectValueAnnotation edmDirectValueAnnotation))
			{
				VersioningList<IEdmDirectValueAnnotation> source = (VersioningList<IEdmDirectValueAnnotation>)transientAnnotations;
				return source.FirstOrDefault((IEdmDirectValueAnnotation existingAnnotation) => existingAnnotation.NamespaceUri == namespaceName && existingAnnotation.Name == localName);
			}
			if (edmDirectValueAnnotation.NamespaceUri == namespaceName && edmDirectValueAnnotation.Name == localName)
			{
				return edmDirectValueAnnotation;
			}
		}
		return null;
	}

	private static void RemoveTransientAnnotation(ref object transientAnnotations, string namespaceName, string localName)
	{
		if (transientAnnotations == null)
		{
			return;
		}
		if (transientAnnotations is IEdmDirectValueAnnotation edmDirectValueAnnotation)
		{
			if (edmDirectValueAnnotation.NamespaceUri == namespaceName && edmDirectValueAnnotation.Name == localName)
			{
				transientAnnotations = null;
			}
			return;
		}
		VersioningList<IEdmDirectValueAnnotation> versioningList = (VersioningList<IEdmDirectValueAnnotation>)transientAnnotations;
		for (int i = 0; i < versioningList.Count; i++)
		{
			IEdmDirectValueAnnotation edmDirectValueAnnotation2 = versioningList[i];
			if (edmDirectValueAnnotation2.NamespaceUri == namespaceName && edmDirectValueAnnotation2.Name == localName)
			{
				versioningList = versioningList.RemoveAt(i);
				if (versioningList.Count == 1)
				{
					transientAnnotations = versioningList.Single();
				}
				else
				{
					transientAnnotations = versioningList;
				}
				break;
			}
		}
	}

	private static IEnumerable<IEdmDirectValueAnnotation> TransientAnnotations(object transientAnnotations)
	{
		if (transientAnnotations == null)
		{
			yield break;
		}
		if (transientAnnotations is IEdmDirectValueAnnotation singleAnnotation)
		{
			if (singleAnnotation.Value != null)
			{
				yield return singleAnnotation;
			}
			yield break;
		}
		VersioningList<IEdmDirectValueAnnotation> annotationsList = (VersioningList<IEdmDirectValueAnnotation>)transientAnnotations;
		foreach (IEdmDirectValueAnnotation existingAnnotation in annotationsList)
		{
			if (existingAnnotation.Value != null)
			{
				yield return existingAnnotation;
			}
		}
	}

	private static bool IsDead(string namespaceName, string localName, object transientAnnotations)
	{
		return FindTransientAnnotation(transientAnnotations, namespaceName, localName) != null;
	}

	private static object GetTransientAnnotations(IEdmElement element, VersioningDictionary<IEdmElement, object> annotationsDictionary)
	{
		annotationsDictionary.TryGetValue(element, out var value);
		return value;
	}

	private void SetAnnotationValue(IEdmElement element, string namespaceName, string localName, object value, ref VersioningDictionary<IEdmElement, object> annotationsDictionary)
	{
		object transientAnnotations = GetTransientAnnotations(element, annotationsDictionary);
		object obj = transientAnnotations;
		SetAnnotation(GetAttachedAnnotations(element), ref transientAnnotations, namespaceName, localName, value);
		if (transientAnnotations != obj)
		{
			annotationsDictionary = annotationsDictionary.Set(element, transientAnnotations);
		}
	}

	private object GetAnnotationValue(IEdmElement element, string namespaceName, string localName, VersioningDictionary<IEdmElement, object> annotationsDictionary)
	{
		IEdmDirectValueAnnotation edmDirectValueAnnotation = FindTransientAnnotation(GetTransientAnnotations(element, annotationsDictionary), namespaceName, localName);
		if (edmDirectValueAnnotation != null)
		{
			return edmDirectValueAnnotation.Value;
		}
		IEnumerable<IEdmDirectValueAnnotation> attachedAnnotations = GetAttachedAnnotations(element);
		if (attachedAnnotations != null)
		{
			foreach (IEdmDirectValueAnnotation item in attachedAnnotations)
			{
				if (item.NamespaceUri == namespaceName && item.Name == localName)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	private int CompareElements(IEdmElement left, IEdmElement right)
	{
		if (left == right)
		{
			return 0;
		}
		int hashCode = left.GetHashCode();
		int hashCode2 = right.GetHashCode();
		if (hashCode < hashCode2)
		{
			return -1;
		}
		if (hashCode > hashCode2)
		{
			return 1;
		}
		IEdmNamedElement edmNamedElement = left as IEdmNamedElement;
		IEdmNamedElement edmNamedElement2 = right as IEdmNamedElement;
		if (edmNamedElement == null)
		{
			if (edmNamedElement2 != null)
			{
				return -1;
			}
		}
		else
		{
			if (edmNamedElement2 == null)
			{
				return 1;
			}
			int num = string.Compare(edmNamedElement.Name, edmNamedElement2.Name, StringComparison.Ordinal);
			if (num != 0)
			{
				return num;
			}
		}
		while (true)
		{
			foreach (IEdmElement unsortedElement in unsortedElements)
			{
				if (unsortedElement == left)
				{
					return 1;
				}
				if (unsortedElement == right)
				{
					return -1;
				}
			}
			lock (unsortedElementsLock)
			{
				unsortedElements = unsortedElements.Add(left);
			}
		}
	}
}
