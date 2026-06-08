using System.Collections.Generic;
using System.Text;

namespace Microsoft.AnalysisServices.Tabular;

internal class ObjectPath : List<KeyValuePair<ObjectType, string>>
{
	public bool IsEmpty => base.Count == 0;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{ ");
		for (int i = 0; i < base.Count; i++)
		{
			ObjectType key = base[i].Key;
			string value = base[i].Value;
			stringBuilder.Append($"\"{Utils.GetUserFriendlyNameOfObjectType(key)}\" : \"{value}\"");
			if (i + 1 < base.Count)
			{
				stringBuilder.Append(" , ");
			}
		}
		stringBuilder.Append(" }");
		return stringBuilder.ToString();
	}

	public ObjectPath Clone()
	{
		ObjectPath objectPath = new ObjectPath();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<ObjectType, string> current = enumerator.Current;
			objectPath.Add(new KeyValuePair<ObjectType, string>(current.Key, current.Value));
		}
		return objectPath;
	}

	public bool IsEqualTo(ObjectPath other)
	{
		if (base.Count != other.Count)
		{
			return false;
		}
		for (int i = 0; i < base.Count; i++)
		{
			if (base[i].Key != other[i].Key || base[i].Value != other[i].Value)
			{
				return false;
			}
		}
		return true;
	}

	public ObjectPath Push(ObjectType objectType, string objectName)
	{
		Add(new KeyValuePair<ObjectType, string>(objectType, objectName));
		return this;
	}

	public void Pop()
	{
		Utils.Verify(base.Count > 0);
		RemoveAt(base.Count - 1);
	}

	public ObjectPath Prepend(ObjectType objectType, string objectName)
	{
		Insert(0, new KeyValuePair<ObjectType, string>(objectType, objectName));
		return this;
	}

	public void Normalize()
	{
		Sort(CompareObjectPathElements);
	}

	private static int CompareObjectPathElements(KeyValuePair<ObjectType, string> a, KeyValuePair<ObjectType, string> b)
	{
		ObjectType key = a.Key;
		ObjectType key2 = b.Key;
		return ObjectTreeHelper.GetObjectTypeTopologicalOrder(key) - ObjectTreeHelper.GetObjectTypeTopologicalOrder(key2);
	}
}
