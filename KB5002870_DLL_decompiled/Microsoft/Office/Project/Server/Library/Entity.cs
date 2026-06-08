using System;
using System.Collections;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "91585F46-A1C2-40C2-B5B4-7C29A3FB40FF", Name = "EntityType")]
public class Entity
{
	private bool intrinsic;

	private string name;

	private PropertyCollection properties;

	private Property uniqueIdProperty;

	private int winProjIdMask;

	internal Hashtable pidToProperty;

	internal Hashtable nameToProperty;

	private string uniqueId;

	private Guid uid;

	public string UniqueId => uniqueId;

	[ClientCallableProperty(Name = "ID")]
	public Guid Uid => uid;

	public bool Intrinsic => intrinsic;

	[ClientCallableProperty]
	public string Name => name;

	public PropertyCollection Properties => properties;

	public Property UniqueIdProperty => uniqueIdProperty;

	public int WinProjIdMask => winProjIdMask;

	internal Entity(string name, bool intrinsic, int winProjIdMask, Property uniqueIdProperty, int pidCapacity, string uniqueId)
	{
		this.name = name;
		this.intrinsic = intrinsic;
		this.winProjIdMask = winProjIdMask;
		this.uniqueIdProperty = uniqueIdProperty;
		properties = new PropertyCollection();
		pidToProperty = new Hashtable(pidCapacity);
		nameToProperty = new Hashtable(pidCapacity);
		this.uniqueId = uniqueId;
		if (!Guid.TryParse(uniqueId, out uid))
		{
			uid = Guid.Empty;
		}
	}

	public Property GetProperty(int pid)
	{
		return (Property)pidToProperty[pid];
	}

	public Property GetProperty(string name)
	{
		if (!nameToProperty.ContainsKey(name))
		{
			return null;
		}
		return (Property)nameToProperty[name];
	}
}
