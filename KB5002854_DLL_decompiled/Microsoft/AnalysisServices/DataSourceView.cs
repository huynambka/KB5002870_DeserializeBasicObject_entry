using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.DataSourceDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Designer("Microsoft.AnalysisServices.Design.DataSourceDesigner, Microsoft.AnalysisServices.Design", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("66A0FB41-ADB5-4729-B315-C191F7FD3E90")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
[XmlRoot("DataSourceView", Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class DataSourceView : MajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Database IMajorObject.ParentDatabase => ParentOrNull;

	Server IMajorObject.ParentServer => ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(DataSourceView);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<DataSourceViewID>" + ((NamedComponent)this).ID + "</DataSourceViewID>";
		}
	}

	ObjectReference IMajorObject.ObjectReference
	{
		get
		{
			IMajorObject parent = Parent;
			if (parent != null)
			{
				ObjectReference objectReference = parent.ObjectReference;
				if (objectReference != null)
				{
					objectReference.DataSourceViewID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(DataSourceView);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private DataSourceViewBody Body => (DataSourceViewBody)(object)((MajorObject)this).Body;

	[LocalizedDescription("PropertyDescription_DataSourceView_DataSourceID")]
	[XmlElement(IsNullable = false)]
	public string DataSourceID
	{
		get
		{
			return Body.dataSourceID;
		}
		set
		{
			Body.dataSourceID = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public DataSet Schema
	{
		get
		{
			return Body.schema;
		}
		set
		{
			Body.schema = ChangeValue(this, Body.schema, value);
		}
	}

	[Browsable(false)]
	[LocalizedDescription("PropertyDescription_DataSourceView_DataSourceID")]
	[XmlIgnore]
	public DataSource DataSource
	{
		get
		{
			if (DataSourceID != null)
			{
				return DataSourceOrExceptionOrNull;
			}
			return null;
		}
	}

	internal DataSource DataSourceOrExceptionOrNull
	{
		get
		{
			string dataSourceID = DataSourceID;
			if (!(dataSourceID == "."))
			{
				return ParentOrException.DataSources[dataSourceID];
			}
			return null;
		}
	}

	internal DataSource DataSourceOrNull => ParentOrNull?.DataSources.Find(DataSourceID);

	internal Database ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentOrNull => (Database)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Database Parent => ParentOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentServerOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("DataSourceViewID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new DataSourceViewBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (ParentOrNull == obj || ParentServerOrNull == obj)
		{
			return true;
		}
		if (obj is DataSource)
		{
			return DataSourceOrNull == obj;
		}
		return false;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new DataSourceViewBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	internal static DataSet ChangeValue(DataSourceView obj, DataSet oldValue, DataSet newValue)
	{
		if (oldValue != newValue)
		{
			IContainer container = ((Component)(object)obj).Container;
			if (container != null)
			{
				if (oldValue != null)
				{
					foreach (DataTable table in oldValue.Tables)
					{
						foreach (DataColumn column in table.Columns)
						{
							container.Remove(column);
						}
						container.Remove(table);
					}
					container.Remove(oldValue);
				}
				if (newValue != null)
				{
					container.Add(newValue);
					foreach (DataTable table2 in newValue.Tables)
					{
						container.Add(table2);
						foreach (DataColumn column2 in table2.Columns)
						{
							container.Add(column2);
						}
					}
				}
			}
		}
		return newValue;
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new DataSourceView();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is DataSourceView dataSourceView))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			dataSourceView.DataSourceID = DataSourceID;
			dataSourceView.Schema = Schema?.Copy();
		}
	}

	public DataSourceView()
	{
	}

	public DataSourceView(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public DataSourceView(string name, string id)
		: base(name, id)
	{
	}

	public DataSourceView CopyTo(DataSourceView obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public DataSourceView Clone()
	{
		return CopyTo(new DataSourceView());
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		references = ((MajorObject)this).GetReferences(references, forMajorChildrenAlso);
		DataSource dataSourceOrNull = DataSourceOrNull;
		if (dataSourceOrNull != null)
		{
			references[dataSourceOrNull] = null;
		}
		return references;
	}

	public override Hashtable GetDependents(Hashtable dependents)
	{
		if (dependents == null)
		{
			throw new ArgumentNullException("dependents");
		}
		Database parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return dependents;
		}
		foreach (Dimension item in (ModelComponentCollection)parentOrNull.Dimensions)
		{
			if (!dependents.Contains(item) && item.DataSourceView == this)
			{
				dependents.Add(item, this);
				((MajorObject)item).GetDependents(dependents);
			}
		}
		foreach (Cube item2 in (ModelComponentCollection)parentOrNull.Cubes)
		{
			if (!dependents.Contains(item2) && item2.DataSourceView == this)
			{
				dependents.Add(item2, this);
				((MajorObject)item2).GetDependents(dependents);
			}
		}
		foreach (MiningStructure item3 in (ModelComponentCollection)parentOrNull.MiningStructures)
		{
			if (!dependents.Contains(item3) && item3.DataSourceView == this)
			{
				dependents.Add(item3, this);
				((MajorObject)item3).GetDependents(dependents);
			}
		}
		return dependents;
	}

	protected internal override void GetCreateReferences(Hashtable createReferences, bool considerPermissions, bool considerPartitions)
	{
	}

	protected internal override void GetDropDependents(Hashtable dependentsToAlter, Hashtable dependentsToDrop)
	{
		Database parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		foreach (Dimension item in (ModelComponentCollection)parentOrNull.Dimensions)
		{
			if (!dependentsToDrop.Contains(item) && item.DataSourceView == this)
			{
				dependentsToDrop.Add(item, this);
				((MajorObject)item).GetDropDependents(dependentsToAlter, dependentsToDrop);
			}
		}
		foreach (Cube item2 in (ModelComponentCollection)parentOrNull.Cubes)
		{
			if (dependentsToDrop.Contains(item2))
			{
				continue;
			}
			if (item2.DataSourceView == this)
			{
				dependentsToDrop.Add(item2, this);
				((MajorObject)item2).GetDropDependents(dependentsToAlter, dependentsToDrop);
				continue;
			}
			foreach (MeasureGroup item3 in (ModelComponentCollection)item2.MeasureGroups)
			{
				foreach (Partition item4 in (ModelComponentCollection)item3.Partitions)
				{
					if (!dependentsToDrop.Contains(item4) && item4.DataSourceView == this)
					{
						dependentsToDrop.Add(item4, this);
						((MajorObject)item4).GetDropDependents(dependentsToAlter, dependentsToDrop);
					}
				}
			}
		}
		foreach (MiningStructure item5 in (ModelComponentCollection)parentOrNull.MiningStructures)
		{
			if (!dependentsToDrop.Contains(item5) && item5.DataSourceView == this)
			{
				dependentsToDrop.Add(item5, this);
				((MajorObject)item5).GetDropDependents(dependentsToAlter, dependentsToDrop);
			}
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		string dataSourceID = DataSourceID;
		if (dataSourceID == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.DataSourceView_DataSourceNotSpecified);
			return false;
		}
		if (dataSourceID != "." && DataSourceOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.DataSource, dataSourceID, "DataSourceID"));
			return false;
		}
		return true;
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
