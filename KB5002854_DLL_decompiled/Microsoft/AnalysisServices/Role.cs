using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.RoleDesigner,Microsoft.AnalysisServices.Design", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("28199D46-92B9-47a0-AA19-4ECF2498F30F")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Role : Role, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable, ICloneable
{
	private IMajorObject ParentOrException
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			IMajorObject val = (IMajorObject)((ModelComponent)this).Parent;
			if (val == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(IMajorObject));
			}
			return val;
		}
	}

	Database IMajorObject.ParentDatabase => ((ModelComponent)this).Parent as Database;

	Type IMajorObject.BaseType => typeof(Role);

	Server IMajorObject.ParentServer
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent is Database database)
			{
				return database.Parent;
			}
			return parent as Server;
		}
	}

	string IMajorObject.Path => ((!(((ModelComponent)this).Parent is IMajorObject majorObject)) ? string.Empty : majorObject.Path) + "<RoleID>" + ((NamedComponent)this).ID + "</RoleID>";

	ObjectReference IMajorObject.ObjectReference => (ObjectReference)(object)((MajorObject)this).GetObjectReference();

	private RoleBody Body => (RoleBody)((MajorObject)this).Body;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		ParentOrException.WriteRef(writer);
		writer.WriteElementString("RoleID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		((MajorObject)this).body = (MajorObjectBody)new RoleBody((Role)(object)this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		return ((ModelComponent)this).Parent == obj;
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Role());
	}

	internal override IObjectReference GetObjectReference()
	{
		IMajorObject majorObject = ((ModelComponent)this).Parent as IMajorObject;
		if (majorObject is Server)
		{
			ObjectReference objectReference = new ObjectReference();
			objectReference.RoleID = ((NamedComponent)this).ID;
			return (IObjectReference)(object)objectReference;
		}
		if (majorObject is Database)
		{
			ObjectReference objectReference2 = majorObject.ObjectReference;
			if (objectReference2 != null)
			{
				objectReference2.RoleID = ((NamedComponent)this).ID;
				return (IObjectReference)(object)objectReference2;
			}
		}
		return null;
	}

	internal override Type GetBaseType()
	{
		return typeof(Role);
	}

	internal override void CreateBodyInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		((MajorObject)this).body = (MajorObjectBody)new RoleBody((Role)(object)this);
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Role();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Role))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((Role)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded)
		{
		}
	}

	public Role()
	{
	}

	public Role(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public Role(string name, string id)
		: base(name, id)
	{
	}

	public Role CopyTo(Role obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public Role Clone()
	{
		return CopyTo(new Role());
	}

	protected internal override void GetDropDependents(Hashtable dependentsToAlter, Hashtable dependentsToDrop)
	{
		if (dependentsToAlter == null)
		{
			throw new ArgumentNullException("dependentsToAlter");
		}
		if (dependentsToDrop == null)
		{
			throw new ArgumentNullException("dependentsToDrop");
		}
		((MajorObject)this).GetDependents(dependentsToDrop);
	}

	public override Hashtable GetDependents(Hashtable dependents)
	{
		if (dependents == null)
		{
			throw new ArgumentNullException("dependents");
		}
		if (!(((ModelComponent)this).Parent is Database database))
		{
			return dependents;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (DatabasePermission item in (ModelComponentCollection)database.DatabasePermissions)
		{
			if (Utils.AreIDsEqual(iD, item.RoleID))
			{
				dependents[item] = this;
			}
		}
		foreach (DataSource item2 in (ModelComponentCollection)database.DataSources)
		{
			foreach (DataSourcePermission item3 in (ModelComponentCollection)item2.DataSourcePermissions)
			{
				if (Utils.AreIDsEqual(iD, item3.RoleID))
				{
					dependents[item3] = this;
				}
			}
		}
		foreach (Dimension item4 in (ModelComponentCollection)database.Dimensions)
		{
			foreach (DimensionPermission item5 in (ModelComponentCollection)item4.DimensionPermissions)
			{
				if (Utils.AreIDsEqual(iD, item5.RoleID))
				{
					dependents[item5] = this;
				}
			}
		}
		foreach (Cube item6 in (ModelComponentCollection)database.Cubes)
		{
			foreach (CubePermission item7 in (ModelComponentCollection)item6.CubePermissions)
			{
				if (Utils.AreIDsEqual(iD, item7.RoleID))
				{
					dependents[item7] = this;
				}
			}
		}
		foreach (MiningStructure item8 in (ModelComponentCollection)database.MiningStructures)
		{
			foreach (MiningStructurePermission item9 in (ModelComponentCollection)item8.MiningStructurePermissions)
			{
				if (Utils.AreIDsEqual(iD, item9.RoleID))
				{
					dependents[item9] = this;
				}
			}
			foreach (MiningModel item10 in (ModelComponentCollection)item8.MiningModels)
			{
				foreach (MiningModelPermission item11 in (ModelComponentCollection)item10.MiningModelPermissions)
				{
					if (Utils.AreIDsEqual(iD, item11.RoleID))
					{
						dependents[item11] = this;
					}
				}
			}
		}
		return dependents;
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		if (!cleanUp || !(((ModelComponent)this).Parent is Database database))
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		DatabasePermissionCollection databasePermissions = database.DatabasePermissions;
		for (int num = ((ModelComponentCollection)databasePermissions).Count - 1; num >= 0; num--)
		{
			if (Utils.AreIDsEqual(databasePermissions[num].RoleID, iD))
			{
				((ModelComponentCollection)databasePermissions).RemoveAt(num);
			}
		}
		foreach (DataSource item in (ModelComponentCollection)database.DataSources)
		{
			DataSourcePermissionCollection dataSourcePermissions = item.DataSourcePermissions;
			for (int num2 = ((ModelComponentCollection)dataSourcePermissions).Count - 1; num2 >= 0; num2--)
			{
				if (Utils.AreIDsEqual(dataSourcePermissions[num2].RoleID, iD))
				{
					((ModelComponentCollection)dataSourcePermissions).RemoveAt(num2);
				}
			}
		}
		foreach (Dimension item2 in (ModelComponentCollection)database.Dimensions)
		{
			DimensionPermissionCollection dimensionPermissions = item2.DimensionPermissions;
			for (int num3 = ((ModelComponentCollection)dimensionPermissions).Count - 1; num3 >= 0; num3--)
			{
				if (Utils.AreIDsEqual(dimensionPermissions[num3].RoleID, iD))
				{
					((ModelComponentCollection)dimensionPermissions).RemoveAt(num3);
				}
			}
		}
		foreach (Cube item3 in (ModelComponentCollection)database.Cubes)
		{
			CubePermissionCollection cubePermissions = item3.CubePermissions;
			for (int num4 = ((ModelComponentCollection)cubePermissions).Count - 1; num4 >= 0; num4--)
			{
				if (Utils.AreIDsEqual(cubePermissions[num4].RoleID, iD))
				{
					((ModelComponentCollection)cubePermissions).RemoveAt(num4);
				}
			}
		}
		foreach (MiningStructure item4 in (ModelComponentCollection)database.MiningStructures)
		{
			foreach (MiningModel item5 in (ModelComponentCollection)item4.MiningModels)
			{
				MiningModelPermissionCollection miningModelPermissions = item5.MiningModelPermissions;
				for (int num5 = ((ModelComponentCollection)miningModelPermissions).Count - 1; num5 >= 0; num5--)
				{
					if (Utils.AreIDsEqual(miningModelPermissions[num5].RoleID, iD))
					{
						((ModelComponentCollection)miningModelPermissions).RemoveAt(num5);
					}
				}
			}
			MiningStructurePermissionCollection miningStructurePermissions = item4.MiningStructurePermissions;
			for (int num6 = ((ModelComponentCollection)miningStructurePermissions).Count - 1; num6 >= 0; num6--)
			{
				if (Utils.AreIDsEqual(miningStructurePermissions[num6].RoleID, iD))
				{
					((ModelComponentCollection)miningStructurePermissions).RemoveAt(num6);
				}
			}
		}
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
