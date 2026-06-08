using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices;

[Guid("0ED37961-C686-4557-BAA3-559098C73205")]
public sealed class DataSourceViewCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(DataSourceView);

	public DataSourceView this[string id] => (DataSourceView)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public DataSourceView this[int index] => (DataSourceView)(object)((ModelComponentCollection)this)[index];

	internal DataSourceViewCollection(Database parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal override bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, out error);
	}

	internal override bool IsSyntacticallyValidID(string id, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(id, type, out error);
	}

	internal override string GetSyntacticallyValidName(string namePrefix, Type type, ModelType modelType, int compatibilityLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.GetSyntacticallyValidName(namePrefix, type, modelType, compatibilityLevel);
	}

	internal override string GetSyntacticallyValidID(string idPrefix, Type type)
	{
		return Utils.GetSyntacticallyValidID(idPrefix, type);
	}

	public DataSourceView Find(string id)
	{
		return (DataSourceView)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public DataSourceView GetByName(string name)
	{
		return (DataSourceView)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public DataSourceView FindByName(string name)
	{
		return (DataSourceView)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(DataSourceView item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public DataSourceView Add(string name, string id)
	{
		DataSourceView dataSourceView = new DataSourceView(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)dataSourceView);
		return dataSourceView;
	}

	public DataSourceView Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DataSourceView Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, DataSourceView item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public DataSourceView Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		DataSourceView dataSourceView = new DataSourceView(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)dataSourceView);
		return dataSourceView;
	}

	public DataSourceView Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DataSourceView Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(DataSourceView item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(DataSourceView item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string id)
	{
		((ModelComponentCollection)this).Remove(id, true);
	}

	public void Remove(string id, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(id, cleanUp);
	}

	public DataSourceView Move(int fromIndex, int toIndex)
	{
		return (DataSourceView)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public DataSourceView Move(string id, int toIndex)
	{
		return (DataSourceView)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(DataSourceView item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(DataSourceView item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(DataSourceView item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public DataSourceView AddNew(string key)
	{
		return (DataSourceView)(object)((ModelComponentCollection)this).AddNew(key, typeof(DataSourceView));
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public DataSourceView AddNew(string name, string key)
	{
		return (DataSourceView)(object)((ModelComponentCollection)this).AddNew(name, key, typeof(DataSourceView));
	}
}
