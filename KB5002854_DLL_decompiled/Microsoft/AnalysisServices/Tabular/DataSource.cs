using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class DataSource : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<DataSource>
	{
		internal string Name;

		internal string Description;

		internal DataSourceType Type;

		internal string ConnectionString;

		internal ImpersonationMode ImpersonationMode;

		internal string Account;

		internal string Password;

		internal int MaxConnections;

		internal DatasourceIsolation Isolation;

		internal int Timeout;

		internal string Provider;

		internal DateTime ModifiedTime;

		internal ParentLink<DataSource, Model> ModelID;

		public Body(DataSource owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			ModelID = new ParentLink<DataSource, Model>(owner, "Model");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(ConnectionString, other.ConnectionString))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(ImpersonationMode, other.ImpersonationMode))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Account, other.Account))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Password, other.Password))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(MaxConnections, other.MaxConnections))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Isolation, other.Isolation))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Timeout, other.Timeout))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Provider, other.Provider))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!ModelID.IsEqualTo(other.ModelID, context))
				{
					return false;
				}
				ModelID.CopyFrom(other.ModelID, context);
			}
			return true;
		}

		internal void CopyFrom(Body other, CopyContext context)
		{
			if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
			{
				CopyFrom(other);
				return;
			}
			base.Owner.Name = other.Name;
			Description = other.Description;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				Type = other.Type;
			}
			if ((context.Flags & CopyFlags.Incremental) != CopyFlags.Incremental)
			{
				ConnectionString = other.ConnectionString;
			}
			ImpersonationMode = other.ImpersonationMode;
			Account = other.Account;
			if ((context.Flags & CopyFlags.Incremental) != CopyFlags.Incremental)
			{
				Password = other.Password;
			}
			MaxConnections = other.MaxConnections;
			Isolation = other.Isolation;
			Timeout = other.Timeout;
			Provider = other.Provider;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModelID.CopyFrom(other.ModelID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			Description = other.Description;
			Type = other.Type;
			ConnectionString = other.ConnectionString;
			ImpersonationMode = other.ImpersonationMode;
			Account = other.Account;
			Password = other.Password;
			MaxConnections = other.MaxConnections;
			Isolation = other.Isolation;
			Timeout = other.Timeout;
			Provider = other.Provider;
			ModifiedTime = other.ModifiedTime;
			ModelID.CopyFrom(other.ModelID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<DataSource> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				PropertyFlags propertyFlags = (base.RenameRequestedThroughAPI ? PropertyFlags.User : PropertyFlags.DdlAndUser);
				context.RegisterPropertyChange(base.Owner, "Name", typeof(string), propertyFlags, other.Name, Name);
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				context.RegisterPropertyChange(base.Owner, "Description", typeof(string), PropertyFlags.DdlAndUser, other.Description, Description);
			}
			if (!PropertyHelper.AreValuesIdentical(ConnectionString, other.ConnectionString))
			{
				context.RegisterPropertyChange(base.Owner, "ConnectionString", typeof(string), PropertyFlags.DdlAndUser, other.ConnectionString, ConnectionString);
			}
			if (!PropertyHelper.AreValuesIdentical(ImpersonationMode, other.ImpersonationMode))
			{
				context.RegisterPropertyChange(base.Owner, "ImpersonationMode", typeof(ImpersonationMode), PropertyFlags.DdlAndUser, other.ImpersonationMode, ImpersonationMode);
			}
			if (!PropertyHelper.AreValuesIdentical(Account, other.Account))
			{
				context.RegisterPropertyChange(base.Owner, "Account", typeof(string), PropertyFlags.DdlAndUser, other.Account, Account);
			}
			if (!PropertyHelper.AreValuesIdentical(Password, other.Password))
			{
				context.RegisterPropertyChange(base.Owner, "Password", typeof(string), PropertyFlags.DdlAndUser, other.Password, Password);
			}
			if (!PropertyHelper.AreValuesIdentical(MaxConnections, other.MaxConnections))
			{
				context.RegisterPropertyChange(base.Owner, "MaxConnections", typeof(int), PropertyFlags.DdlAndUser, other.MaxConnections, MaxConnections);
			}
			if (!PropertyHelper.AreValuesIdentical(Isolation, other.Isolation))
			{
				context.RegisterPropertyChange(base.Owner, "Isolation", typeof(DatasourceIsolation), PropertyFlags.DdlAndUser, other.Isolation, Isolation);
			}
			if (!PropertyHelper.AreValuesIdentical(Timeout, other.Timeout))
			{
				context.RegisterPropertyChange(base.Owner, "Timeout", typeof(int), PropertyFlags.DdlAndUser, other.Timeout, Timeout);
			}
			if (!PropertyHelper.AreValuesIdentical(Provider, other.Provider))
			{
				context.RegisterPropertyChange(base.Owner, "Provider", typeof(string), PropertyFlags.DdlAndUser, other.Provider, Provider);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			ModelID.CompareWith(other.ModelID, "ModelID", "Model", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private DataSourceAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.DataSource;

	public override MetadataObject Parent
	{
		get
		{
			return body.ModelID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.ModelID, (Model)value);
		}
	}

	internal override ObjectId ParentId => body.ModelID.ObjectID;

	internal override IMetadataObjectBody _Body
	{
		get
		{
			return body;
		}
		set
		{
			body = (Body)value;
		}
	}

	public DataSourceAnnotationCollection Annotations => _Annotations;

	public override string Name
	{
		get
		{
			return body.Name;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Name, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Name", typeof(string), body.Name, value);
				string name = body.Name;
				body.Name = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Name", typeof(string), name, value);
			}
		}
	}

	public string Description
	{
		get
		{
			return body.Description;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Description, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Description", typeof(string), body.Description, value);
				string description = body.Description;
				body.Description = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Description", typeof(string), description, value);
			}
		}
	}

	public DataSourceType Type
	{
		get
		{
			return body.Type;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Type, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Type", typeof(DataSourceType), body.Type, value);
				DataSourceType type = body.Type;
				body.Type = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Type", typeof(DataSourceType), type, value);
			}
		}
	}

	internal string ConnectionString
	{
		get
		{
			return body.ConnectionString;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ConnectionString, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ConnectionString", typeof(string), body.ConnectionString, value);
				string connectionString = body.ConnectionString;
				body.ConnectionString = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ConnectionString", typeof(string), connectionString, value);
			}
		}
	}

	internal ImpersonationMode ImpersonationMode
	{
		get
		{
			return body.ImpersonationMode;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ImpersonationMode, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ImpersonationMode", typeof(ImpersonationMode), body.ImpersonationMode, value);
				ImpersonationMode impersonationMode = body.ImpersonationMode;
				body.ImpersonationMode = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ImpersonationMode", typeof(ImpersonationMode), impersonationMode, value);
			}
		}
	}

	internal string Account
	{
		get
		{
			return body.Account;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Account, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Account", typeof(string), body.Account, value);
				string account = body.Account;
				body.Account = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Account", typeof(string), account, value);
			}
		}
	}

	internal string Password
	{
		get
		{
			return body.Password;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Password, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Password", typeof(string), body.Password, value);
				string password = body.Password;
				body.Password = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Password", typeof(string), password, value);
			}
		}
	}

	internal int MaxConnections
	{
		get
		{
			return body.MaxConnections;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.MaxConnections, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "MaxConnections", typeof(int), body.MaxConnections, value);
				int maxConnections = body.MaxConnections;
				body.MaxConnections = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "MaxConnections", typeof(int), maxConnections, value);
			}
		}
	}

	internal DatasourceIsolation Isolation
	{
		get
		{
			return body.Isolation;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Isolation, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Isolation", typeof(DatasourceIsolation), body.Isolation, value);
				DatasourceIsolation isolation = body.Isolation;
				body.Isolation = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Isolation", typeof(DatasourceIsolation), isolation, value);
			}
		}
	}

	internal int Timeout
	{
		get
		{
			return body.Timeout;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Timeout, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Timeout", typeof(int), body.Timeout, value);
				int timeout = body.Timeout;
				body.Timeout = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Timeout", typeof(int), timeout, value);
			}
		}
	}

	internal string Provider
	{
		get
		{
			return body.Provider;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Provider, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Provider", typeof(string), body.Provider, value);
				string provider = body.Provider;
				body.Provider = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Provider", typeof(string), provider, value);
			}
		}
	}

	public DateTime ModifiedTime
	{
		get
		{
			return body.ModifiedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ModifiedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ModifiedTime", typeof(DateTime), body.ModifiedTime, value);
				DateTime modifiedTime = body.ModifiedTime;
				body.ModifiedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ModifiedTime", typeof(DateTime), modifiedTime, value);
			}
		}
	}

	internal ObjectId _ModelID
	{
		get
		{
			return body.ModelID.ObjectID;
		}
		set
		{
			body.ModelID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		return TomSR.ObjectPath_DataSource_1Arg(Name);
	}

	internal DataSource()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.Type = PropertyHelper.DataSourceTypeDefaultFromXsd(1);
		body.ConnectionString = string.Empty;
		body.ImpersonationMode = PropertyHelper.ImpersonationModeDefaultFromXsd(1);
		body.Account = string.Empty;
		body.Password = string.Empty;
		body.MaxConnections = 10;
		body.Isolation = PropertyHelper.DatasourceIsolationDefaultFromXsd(1);
		body.Provider = string.Empty;
		_Annotations = new DataSourceAnnotationCollection(this);
	}

	internal DataSource(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.Type = PropertyHelper.DataSourceTypeDefaultFromXsd(1);
		body.ConnectionString = string.Empty;
		body.ImpersonationMode = PropertyHelper.ImpersonationModeDefaultFromXsd(1);
		body.Account = string.Empty;
		body.Password = string.Empty;
		body.MaxConnections = 10;
		body.Isolation = PropertyHelper.DatasourceIsolationDefaultFromXsd(1);
		body.Provider = string.Empty;
		_Annotations = new DataSourceAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Model)parent).DataSources;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ModelID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Model)Parent).DataSources.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.ModelID;
	}

	internal void CopyFrom(DataSource other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((DataSource)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(DataSource other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(DataSource other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public DataSource Clone()
	{
		return CloneInternal<DataSource>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (body.Type != PropertyHelper.DataSourceTypeDefaultFromXsd(1))
		{
			writer.WriteProperty("Type", body.Type);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.ConnectionString))
		{
			writer.WriteProperty("ConnectionString", body.ConnectionString);
		}
		if (body.ImpersonationMode != PropertyHelper.ImpersonationModeDefaultFromXsd(1))
		{
			writer.WriteProperty("ImpersonationMode", body.ImpersonationMode);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Account))
		{
			writer.WriteProperty("Account", body.Account);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Password))
		{
			writer.WriteProperty("Password", body.Password);
		}
		if (body.MaxConnections != 10)
		{
			writer.WriteProperty("MaxConnections", body.MaxConnections);
		}
		if (body.Isolation != PropertyHelper.DatasourceIsolationDefaultFromXsd(1))
		{
			writer.WriteProperty("Isolation", body.Isolation);
		}
		if (!PropertyHelper.IsDefaultValueForInt32(body.Timeout))
		{
			writer.WriteProperty("Timeout", body.Timeout);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Provider))
		{
			writer.WriteProperty("Provider", body.Provider);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("ModelID", out var propValue))
		{
			body.ModelID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue2))
		{
			body.Name = propValue2;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue3))
		{
			body.Description = propValue3;
		}
		if (reader.TryReadProperty<DataSourceType>("Type", out var propValue4))
		{
			body.Type = propValue4;
		}
		if (reader.TryReadProperty<string>("ConnectionString", out var propValue5))
		{
			body.ConnectionString = propValue5;
		}
		if (reader.TryReadProperty<ImpersonationMode>("ImpersonationMode", out var propValue6))
		{
			body.ImpersonationMode = propValue6;
		}
		if (reader.TryReadProperty<string>("Account", out var propValue7))
		{
			body.Account = propValue7;
		}
		if (reader.TryReadProperty<string>("Password", out var propValue8))
		{
			body.Password = propValue8;
		}
		if (reader.TryReadProperty<int>("MaxConnections", out var propValue9))
		{
			body.MaxConnections = propValue9;
		}
		if (reader.TryReadProperty<DatasourceIsolation>("Isolation", out var propValue10))
		{
			body.Isolation = propValue10;
		}
		if (reader.TryReadProperty<int>("Timeout", out var propValue11))
		{
			body.Timeout = propValue11;
		}
		if (reader.TryReadProperty<string>("Provider", out var propValue12))
		{
			body.Provider = propValue12;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue13))
		{
			body.ModifiedTime = propValue13;
		}
	}

	[Obsolete("Deprecated. Use RequestRename method instead.", false)]
	public void Rename(string newName)
	{
		ObjectChangeTracker.RegisterObjectRenaming(this);
		Name = newName;
		INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)_Body;
		namedMetadataObjectBody.RenameRequestedThroughAPI = true;
		ObjectChangeTracker.RegisterObjectRenamed(this);
	}

	public void RequestRename(string newName)
	{
		ObjectChangeTracker.RegisterObjectRenaming(this);
		Name = newName;
		INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)_Body;
		namedMetadataObjectBody.RenameRequestedThroughAPI = true;
		ObjectChangeTracker.RegisterObjectRenamed(this);
	}
}
