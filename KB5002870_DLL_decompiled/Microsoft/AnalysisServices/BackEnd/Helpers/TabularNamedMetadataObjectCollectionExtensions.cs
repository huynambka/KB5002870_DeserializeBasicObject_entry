using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd.Helpers;

internal static class TabularNamedMetadataObjectCollectionExtensions
{
	public static void SetAnnotationValue<P>(this NamedMetadataObjectCollection<Annotation, P> annotations, string annotationName, string annotationValue) where P : MetadataObject
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (annotations.Contains(annotationName))
		{
			annotations[annotationName].Value = annotationValue;
			return;
		}
		Annotation val = new Annotation();
		((NamedMetadataObject)val).Name = annotationName;
		val.Value = annotationValue;
		((MetadataObjectCollection<Annotation, P>)(object)annotations).Add(val);
	}

	public static string GetAnnotationValue<P>(this NamedMetadataObjectCollection<Annotation, P> annotations, string annotationName) where P : MetadataObject
	{
		if (annotations.Contains(annotationName))
		{
			return annotations[annotationName].Value;
		}
		return null;
	}

	public static XmlElement GetAnnotationAsXmlElement<P>(this NamedMetadataObjectCollection<Annotation, P> annotations, string annotationName) where P : MetadataObject
	{
		string annotationValue = annotations.GetAnnotationValue<P>(annotationName);
		if (string.IsNullOrEmpty(annotationValue))
		{
			return null;
		}
		XmlReader reader = XmlReader.Create(new StringReader(annotationValue));
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		return xmlDocument.DocumentElement;
	}

	public static void RemoveAll<T, P>(this NamedMetadataObjectCollection<T, P> collection, Func<T, bool> pred) where T : NamedMetadataObject where P : MetadataObject
	{
		T[] array = ((IEnumerable<T>)collection).Where(pred).ToArray();
		T[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			T val = array2[i];
			collection.Remove(((NamedMetadataObject)val).Name);
		}
	}
}
