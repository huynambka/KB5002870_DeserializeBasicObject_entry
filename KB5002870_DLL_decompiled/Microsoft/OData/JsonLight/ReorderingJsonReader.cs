using System;
using System.Collections.Generic;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ReorderingJsonReader : BufferingJsonReader
{
	private sealed class BufferedObject
	{
		private readonly Dictionary<string, object> propertyCache;

		private readonly HashSet<string> dataProperties;

		private readonly List<KeyValuePair<string, string>> propertyNamesWithAnnotations;

		internal BufferedNode ObjectStart { get; set; }

		internal BufferedProperty CurrentProperty { get; private set; }

		internal BufferedObject()
		{
			propertyNamesWithAnnotations = new List<KeyValuePair<string, string>>();
			dataProperties = new HashSet<string>(StringComparer.Ordinal);
			propertyCache = new Dictionary<string, object>(StringComparer.Ordinal);
		}

		internal void AddBufferedProperty(string propertyName, string annotationName, BufferedProperty bufferedProperty)
		{
			CurrentProperty = bufferedProperty;
			string key = propertyName ?? annotationName;
			if (propertyName == null)
			{
				propertyNamesWithAnnotations.Add(new KeyValuePair<string, string>(annotationName, null));
			}
			else if (!dataProperties.Contains(propertyName))
			{
				if (annotationName == null)
				{
					dataProperties.Add(propertyName);
				}
				propertyNamesWithAnnotations.Add(new KeyValuePair<string, string>(propertyName, annotationName));
			}
			if (propertyCache.TryGetValue(key, out var value))
			{
				List<BufferedProperty> list;
				if (value is BufferedProperty item)
				{
					list = new List<BufferedProperty>(4);
					list.Add(item);
					propertyCache[key] = list;
				}
				else
				{
					list = (List<BufferedProperty>)value;
				}
				list.Add(bufferedProperty);
			}
			else
			{
				propertyCache.Add(key, bufferedProperty);
			}
		}

		internal void Reorder()
		{
			BufferedNode node = ObjectStart;
			IEnumerable<string> enumerable = SortPropertyNames();
			foreach (string item in enumerable)
			{
				object obj = propertyCache[item];
				if (obj is BufferedProperty bufferedProperty)
				{
					bufferedProperty.InsertAfter(node);
					node = bufferedProperty.EndOfPropertyValueNode;
					continue;
				}
				IEnumerable<BufferedProperty> enumerable2 = SortBufferedProperties((IList<BufferedProperty>)obj);
				foreach (BufferedProperty item2 in enumerable2)
				{
					item2.InsertAfter(node);
					node = item2.EndOfPropertyValueNode;
				}
			}
		}

		private static IEnumerable<BufferedProperty> SortBufferedProperties(IList<BufferedProperty> bufferedProperties)
		{
			List<BufferedProperty> delayedProperties = null;
			for (int i = 0; i < bufferedProperties.Count; i++)
			{
				BufferedProperty bufferedProperty = bufferedProperties[i];
				string annotationName = bufferedProperty.PropertyAnnotationName;
				if (annotationName == null || !IsODataInstanceAnnotation(annotationName))
				{
					if (delayedProperties == null)
					{
						delayedProperties = new List<BufferedProperty>();
					}
					delayedProperties.Add(bufferedProperty);
				}
				else
				{
					yield return bufferedProperty;
				}
			}
			if (delayedProperties != null)
			{
				for (int j = 0; j < delayedProperties.Count; j++)
				{
					yield return delayedProperties[j];
				}
			}
		}

		private static bool IsODataInstanceAnnotation(string annotationName)
		{
			return annotationName.StartsWith("odata.", StringComparison.Ordinal);
		}

		private static bool IsODataContextAnnotation(string annotationName)
		{
			return string.CompareOrdinal("odata.context", annotationName) == 0;
		}

		private static bool IsODataTypeAnnotation(string annotationName)
		{
			return string.CompareOrdinal("odata.type", annotationName) == 0;
		}

		private static bool IsODataIdAnnotation(string annotationName)
		{
			return string.CompareOrdinal("odata.id", annotationName) == 0;
		}

		private static bool IsODataETagAnnotation(string annotationName)
		{
			return string.CompareOrdinal("odata.etag", annotationName) == 0;
		}

		private IEnumerable<string> SortPropertyNames()
		{
			string contextAnnotationName = null;
			string typeAnnotationName = null;
			string idAnnotationName = null;
			string etagAnnotationName = null;
			List<string> odataAnnotationNames = null;
			List<string> otherNames = null;
			foreach (KeyValuePair<string, string> propertyNamesWithAnnotation in propertyNamesWithAnnotations)
			{
				string key = propertyNamesWithAnnotation.Key;
				if (propertyNamesWithAnnotation.Value != null && dataProperties.Contains(key))
				{
					continue;
				}
				dataProperties.Add(key);
				if (IsODataContextAnnotation(key))
				{
					contextAnnotationName = key;
				}
				else if (IsODataTypeAnnotation(key))
				{
					typeAnnotationName = key;
				}
				else if (IsODataIdAnnotation(key))
				{
					idAnnotationName = key;
				}
				else if (IsODataETagAnnotation(key))
				{
					etagAnnotationName = key;
				}
				else if (IsODataInstanceAnnotation(key))
				{
					if (odataAnnotationNames == null)
					{
						odataAnnotationNames = new List<string>();
					}
					odataAnnotationNames.Add(key);
				}
				else
				{
					if (otherNames == null)
					{
						otherNames = new List<string>();
					}
					otherNames.Add(key);
				}
			}
			if (contextAnnotationName != null)
			{
				yield return contextAnnotationName;
			}
			if (typeAnnotationName != null)
			{
				yield return typeAnnotationName;
			}
			if (idAnnotationName != null)
			{
				yield return idAnnotationName;
			}
			if (etagAnnotationName != null)
			{
				yield return etagAnnotationName;
			}
			if (odataAnnotationNames != null)
			{
				foreach (string item in odataAnnotationNames)
				{
					yield return item;
				}
			}
			if (otherNames == null)
			{
				yield break;
			}
			foreach (string item2 in otherNames)
			{
				yield return item2;
			}
		}
	}

	private sealed class BufferedProperty
	{
		internal string PropertyAnnotationName { get; set; }

		internal BufferedNode PropertyNameNode { get; set; }

		internal BufferedNode EndOfPropertyValueNode { get; set; }

		internal void InsertAfter(BufferedNode node)
		{
			BufferedNode previous = PropertyNameNode.Previous;
			BufferedNode bufferedNode = (previous.Next = EndOfPropertyValueNode.Next);
			bufferedNode.Previous = previous;
			bufferedNode = node.Next;
			node.Next = PropertyNameNode;
			PropertyNameNode.Previous = node;
			EndOfPropertyValueNode.Next = bufferedNode;
			if (bufferedNode != null)
			{
				bufferedNode.Previous = EndOfPropertyValueNode;
			}
		}
	}

	internal ReorderingJsonReader(IJsonReader innerReader, int maxInnerErrorDepth)
		: base(innerReader, "error", maxInnerErrorDepth)
	{
	}

	protected override void ProcessObjectValue()
	{
		Stack<BufferedObject> stack = new Stack<BufferedObject>();
		while (true)
		{
			switch (currentBufferedNode.NodeType)
			{
			case JsonNodeType.StartObject:
			{
				BufferedObject bufferedObject3 = new BufferedObject();
				bufferedObject3.ObjectStart = currentBufferedNode;
				BufferedObject bufferedObject4 = bufferedObject3;
				stack.Push(bufferedObject4);
				base.ProcessObjectValue();
				currentBufferedNode = bufferedObject4.ObjectStart;
				ReadInternal();
				break;
			}
			case JsonNodeType.EndObject:
			{
				BufferedObject bufferedObject2 = stack.Pop();
				if (bufferedObject2.CurrentProperty != null)
				{
					bufferedObject2.CurrentProperty.EndOfPropertyValueNode = currentBufferedNode.Previous;
				}
				bufferedObject2.Reorder();
				if (stack.Count == 0)
				{
					return;
				}
				ReadInternal();
				break;
			}
			case JsonNodeType.Property:
			{
				BufferedObject bufferedObject = stack.Peek();
				if (bufferedObject.CurrentProperty != null)
				{
					bufferedObject.CurrentProperty.EndOfPropertyValueNode = currentBufferedNode.Previous;
				}
				BufferedProperty bufferedProperty = new BufferedProperty();
				bufferedProperty.PropertyNameNode = currentBufferedNode;
				ReadPropertyName(out var propertyName, out var annotationName);
				bufferedProperty.PropertyAnnotationName = annotationName;
				bufferedObject.AddBufferedProperty(propertyName, annotationName, bufferedProperty);
				if (annotationName != null)
				{
					BufferValue();
				}
				break;
			}
			default:
				ReadInternal();
				break;
			}
		}
	}

	private void ReadPropertyName(out string propertyName, out string annotationName)
	{
		string propertyName2 = this.GetPropertyName();
		ReadInternal();
		if (propertyName2.StartsWith("@", StringComparison.Ordinal))
		{
			propertyName = null;
			annotationName = propertyName2.Substring(1);
			return;
		}
		int num = propertyName2.IndexOf('@');
		if (num > 0)
		{
			propertyName = propertyName2.Substring(0, num);
			annotationName = propertyName2.Substring(num + 1);
			return;
		}
		int num2 = propertyName2.IndexOf('.');
		if (num2 < 0)
		{
			propertyName = propertyName2;
			annotationName = null;
			return;
		}
		if (ODataJsonLightUtils.IsMetadataReferenceProperty(propertyName2))
		{
			propertyName = null;
			annotationName = propertyName2;
			return;
		}
		throw new ODataException(Strings.JsonReaderExtensions_UnexpectedInstanceAnnotationName(propertyName2));
	}

	private void BufferValue()
	{
		int num = 0;
		do
		{
			switch (base.NodeType)
			{
			case JsonNodeType.StartObject:
			case JsonNodeType.StartArray:
				num++;
				break;
			case JsonNodeType.EndObject:
			case JsonNodeType.EndArray:
				num--;
				break;
			}
			ReadInternal();
		}
		while (num > 0);
	}
}
