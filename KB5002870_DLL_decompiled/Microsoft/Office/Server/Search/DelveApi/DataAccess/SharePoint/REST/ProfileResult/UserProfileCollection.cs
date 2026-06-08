using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
[JsonObject(/*Could not decode attribute arguments.*/)]
internal class UserProfileCollection<T> : UserProfileResults<List<T>>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	public T this[int index]
	{
		get
		{
			return base.Results[index];
		}
		set
		{
			base.Results[index] = value;
		}
	}

	public int Count => base.Results.Count;

	public bool IsReadOnly => false;

	public int IndexOf(T item)
	{
		return base.Results.IndexOf(item);
	}

	public void Insert(int index, T item)
	{
		base.Results.Insert(index, item);
	}

	public void RemoveAt(int index)
	{
		base.Results.RemoveAt(index);
	}

	public void Add(T item)
	{
		base.Results.Add(item);
	}

	public void Clear()
	{
		base.Results.Clear();
	}

	public bool Contains(T item)
	{
		return base.Results.Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		base.Results.CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		return base.Results.Remove(item);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return base.Results.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return base.Results.GetEnumerator();
	}

	public List<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter)
	{
		return base.Results.ConvertAll(converter);
	}
}
