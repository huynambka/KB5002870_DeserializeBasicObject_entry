using System;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
internal class NameIdMapping
{
	private Guid _id;

	private string _name;

	public Guid ID
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public NameIdMapping()
	{
	}

	public NameIdMapping(string id, string name)
	{
		_id = new Guid(id);
		_name = name;
	}

	public NameIdMapping(Guid id, string name)
	{
		_id = id;
		_name = name;
	}
}
