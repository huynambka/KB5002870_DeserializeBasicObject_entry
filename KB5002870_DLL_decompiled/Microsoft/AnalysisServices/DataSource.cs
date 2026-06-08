using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.DataSource.DataSourcePopupDesigner, Microsoft.AnalysisServices.Design.DataSource", typeof(IDesigner))]
[Designer("Microsoft.AnalysisServices.Design.DataSource.DataSourcePopupDesigner, Microsoft.AnalysisServices.Design.DataSource", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("D592FE72-4B71-4366-BB6D-6FD97A338DFC")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
[XmlInclude(typeof(OlapDataSource))]
[XmlInclude(typeof(RelationalDataSource))]
[XmlRoot("DataSource", Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class DataSource : MajorObject, IMajorObject, ICloneable, IConnectionStringHolder, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private bool returnPassword = true;

	Database IMajorObject.ParentDatabase => Parent;

	Type IMajorObject.BaseType => typeof(DataSource);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<DataSourceID>" + ((NamedComponent)this).ID + "</DataSourceID>";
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
					objectReference.DataSourceID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)Parent;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(DataSource);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	bool IConnectionStringHolder.ReturnPassword
	{
		get
		{
			return returnPassword;
		}
		set
		{
			returnPassword = value;
		}
	}

	private DataSourceBody Body => (DataSourceBody)(object)((MajorObject)this).Body;

	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_DataSource_ConnectionString")]
	[XmlElement(IsNullable = false)]
	public string ConnectionString
	{
		get
		{
			string text = (string)((MajorObject)this).GetConfigurationValue("ConnectionMappings", new string[1] { ((NamedComponent)this).ID }, (object)Body.connectionString);
			if (text != null && !returnPassword)
			{
				int num = text.IndexOf("pwd", StringComparison.OrdinalIgnoreCase);
				if (num == -1)
				{
					num = text.IndexOf("password", StringComparison.OrdinalIgnoreCase);
				}
				if (num == -1)
				{
					return text;
				}
				int num2 = text.IndexOf(';', num);
				if (num2 == -1)
				{
					return text.Substring(0, num);
				}
				return text.Remove(num, num2 - num + 1);
			}
			return text;
		}
		set
		{
			string text = Utils.Trim(value);
			((MajorObject)this).SetConfigurationValue("ConnectionMappings", new string[1] { ((NamedComponent)this).ID }, (object)text);
			Body.connectionString = text;
		}
	}

	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_DataSource_ConnectionStringSecurity")]
	[ReadOnly(true)]
	public ConnectionStringSecurity ConnectionStringSecurity
	{
		get
		{
			return (ConnectionStringSecurity)((MajorObject)this).GetConfigurationValue("ConnectionSecurityMappings", new string[1] { ((NamedComponent)this).ID }, (object)Body.connectionStringSecurity);
		}
		set
		{
			((MajorObject)this).SetConfigurationValue("ConnectionSecurityMappings", new string[1] { ((NamedComponent)this).ID }, (object)value);
			Body.connectionStringSecurity = value;
		}
	}

	[LocalizedDescription("PropertyDescription_DataSource_ImpersonationInfo")]
	[XmlElement(IsNullable = false)]
	public ImpersonationInfo ImpersonationInfo
	{
		get
		{
			return Body.impersonationInfo;
		}
		set
		{
			Body.impersonationInfo = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Security")]
	[LocalizedDescription("PropertyDescription_DataSource_QueryImpersonationInfo")]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public ImpersonationInfo QueryImpersonationInfo
	{
		get
		{
			return Body.queryImpersonationInfo;
		}
		set
		{
			Body.queryImpersonationInfo = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DataSource_QueryHints")]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public string QueryHints
	{
		get
		{
			return Body.queryHints;
		}
		set
		{
			Body.queryHints = value;
		}
	}

	[DefaultValue(DataSourceIsolation.ReadCommitted)]
	[LocalizedDescription("PropertyDescription_DataSource_Isolation")]
	public DataSourceIsolation Isolation
	{
		get
		{
			return Body.isolation;
		}
		set
		{
			Body.isolation = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_DataSource_ManagedProvider")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string ManagedProvider
	{
		get
		{
			return (string)((MajorObject)this).GetConfigurationValue("ConnectionProviderMappings", new string[1] { ((NamedComponent)this).ID }, (object)Body.managedProvider);
		}
		set
		{
			((MajorObject)this).SetConfigurationValue("ConnectionProviderMappings", new string[1] { ((NamedComponent)this).ID }, (object)value);
			Body.managedProvider = value;
		}
	}

	[LocalizedDescription("PropertyDescription_DataSource_Timeout")]
	public TimeSpan Timeout
	{
		get
		{
			return Body.timeout;
		}
		set
		{
			Body.timeout = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("DataSourcePermission", typeof(DataSourcePermission))]
	[XmlArray]
	public DataSourcePermissionCollection DataSourcePermissions => Body.dataSourcePermissions;

	[DefaultValue(10)]
	[LocalizedDescription("PropertyDescription_DataSource_MaxActiveConnections")]
	public int MaxActiveConnections
	{
		get
		{
			return Body.maxActiveConnections;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.DataSource_MaxActiveConnections_OutOfRange);
			}
			Body.maxActiveConnections = value;
		}
	}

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
		writer.WriteElementString("DataSourceID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new DataSourceBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		Database parent = Parent;
		if (parent == null || parent != obj.ParentDatabase)
		{
			return false;
		}
		if (parent == obj || ParentServer == obj)
		{
			return true;
		}
		if (obj is Role)
		{
			string iD = ((INamedComponent)obj).ID;
			foreach (DataSourcePermission item in (ModelComponentCollection)DataSourcePermissions)
			{
				if (Utils.AreIDsEqual(item.RoleID, iD))
				{
					return true;
				}
			}
		}
		return false;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new DataSourceBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is DataSource dataSource))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			dataSource.ConnectionString = ConnectionString;
			dataSource.ConnectionStringSecurity = ConnectionStringSecurity;
			dataSource.ImpersonationInfo = ((ImpersonationInfo == null) ? null : ImpersonationInfo.Clone());
			dataSource.Isolation = Isolation;
			dataSource.ManagedProvider = ManagedProvider;
			dataSource.Timeout = Timeout;
			((MajorObjectCollection)DataSourcePermissions).CopyTo((MajorObjectCollection)(object)dataSource.DataSourcePermissions, forceBodyLoading);
			dataSource.MaxActiveConnections = MaxActiveConnections;
			dataSource.QueryHints = QueryHints;
			dataSource.QueryImpersonationInfo = ((QueryImpersonationInfo == null) ? null : QueryImpersonationInfo.Clone());
		}
	}

	protected DataSource()
	{
	}

	protected DataSource(string name, string id)
		: base(name, id)
	{
	}

	public abstract DataSource Clone();

	public override Hashtable GetDependents(Hashtable dependents)
	{
		if (dependents == null)
		{
			throw new ArgumentNullException("dependents");
		}
		Database parent = Parent;
		if (parent == null)
		{
			return dependents;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (DataSourceView item in (ModelComponentCollection)parent.DataSourceViews)
		{
			if (!dependents.Contains(item) && Utils.AreIDsEqual(item.DataSourceID, iD))
			{
				dependents.Add(item, this);
				((MajorObject)item).GetDependents(dependents);
			}
		}
		return dependents;
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		references = ((MajorObject)this).GetReferences(references, forMajorChildrenAlso);
		_ = Parent;
		if (forMajorChildrenAlso)
		{
			foreach (DataSourcePermission item in (ModelComponentCollection)DataSourcePermissions)
			{
				Role roleOrNull = item.RoleOrNull;
				if (roleOrNull != null)
				{
					references[roleOrNull] = null;
				}
			}
		}
		return references;
	}

	public string GetProvider()
	{
		string connectionString = ConnectionString;
		if (string.IsNullOrEmpty(connectionString))
		{
			return null;
		}
		int num = connectionString.IndexOf("Provider", StringComparison.OrdinalIgnoreCase);
		if (num != 0)
		{
			return null;
		}
		num = connectionString.IndexOf('=', num);
		if (num == -1)
		{
			return null;
		}
		int num2 = connectionString.IndexOf(';', num);
		if (num2 != -1)
		{
			return connectionString.Substring(num + 1, num2 - num - 1);
		}
		return connectionString.Substring(num + 1);
	}

	protected internal override void GetDropDependents(Hashtable dependentsToAlter, Hashtable dependentsToDrop)
	{
		Database parent = Parent;
		if (parent == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (DataSourceView item in (ModelComponentCollection)parent.DataSourceViews)
		{
			if (Utils.AreIDsEqual(iD, item.DataSourceID) && !dependentsToDrop.Contains(item))
			{
				dependentsToDrop.Add(item, this);
				((MajorObject)item).GetDropDependents(dependentsToAlter, dependentsToDrop);
			}
		}
		foreach (Dimension item2 in (ModelComponentCollection)parent.Dimensions)
		{
			if (!dependentsToDrop.Contains(item2) && item2.DataSource == this)
			{
				dependentsToDrop.Add(item2, this);
				((MajorObject)item2).GetDropDependents(dependentsToAlter, dependentsToDrop);
			}
		}
		foreach (Cube item3 in (ModelComponentCollection)parent.Cubes)
		{
			if (dependentsToDrop.Contains(item3))
			{
				continue;
			}
			if (item3.DataSource == this)
			{
				dependentsToDrop.Add(item3, this);
				((MajorObject)item3).GetDropDependents(dependentsToAlter, dependentsToDrop);
				continue;
			}
			foreach (MeasureGroup item4 in (ModelComponentCollection)item3.MeasureGroups)
			{
				if (dependentsToDrop.Contains(item4))
				{
					continue;
				}
				if (item4.SourceDataSource == this)
				{
					dependentsToDrop.Add(item4, this);
					((MajorObject)item4).GetDropDependents(dependentsToAlter, dependentsToDrop);
					continue;
				}
				foreach (Partition item5 in (ModelComponentCollection)item4.Partitions)
				{
					if (!dependentsToDrop.Contains(item5) && item5.DataSource == this)
					{
						dependentsToDrop.Add(item5, this);
						((MajorObject)item5).GetDropDependents(dependentsToAlter, dependentsToDrop);
					}
				}
			}
		}
		foreach (MiningStructure item6 in (ModelComponentCollection)parent.MiningStructures)
		{
			if (!dependentsToDrop.Contains(item6) && item6.DataSource == this)
			{
				dependentsToDrop.Add(item6, this);
				((MajorObject)item6).GetDropDependents(dependentsToAlter, dependentsToDrop);
			}
		}
	}

	internal override void RefreshMajorChildren(RefreshType type)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (DataSourcePermission item in (ModelComponentCollection)DataSourcePermissions)
		{
			((MajorObject)item).Refresh(true, type);
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		foreach (DataSourcePermission item in (ModelComponentCollection)DataSourcePermissions)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}
}
