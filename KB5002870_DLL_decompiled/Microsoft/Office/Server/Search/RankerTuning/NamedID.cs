using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.RankerTuning;

[DataContract]
[Serializable]
public class NamedID<T> : INamedID<T>
{
	[DataMember]
	protected string _Name;

	[DataMember]
	protected T _ID;

	public virtual string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	internal string NameForSql => _Name.Replace("'", "''");

	public T ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public NamedID()
	{
	}

	internal NamedID(string name, T id)
	{
		_Name = name;
		_ID = id;
	}

	internal NamedID(NamedID<T> r)
	{
		_Name = r.Name;
		_ID = r.ID;
	}

	public override string ToString()
	{
		return $"{Name} ID:{ID}";
	}
}
