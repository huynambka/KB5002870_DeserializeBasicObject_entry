using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Partition : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Partition>
	{
		internal string Name;

		internal string Description;

		internal string QueryDefinition;

		internal ObjectState State;

		internal PartitionSourceType Type;

		internal ModeType Mode;

		internal DataViewType DataView;

		internal DateTime ModifiedTime;

		internal DateTime RefreshedTime;

		internal string ErrorMessage;

		internal ParentLink<Partition, Table> TableID;

		internal CrossLink<Partition, DataSource> DataSourceID;

		private void OnAfterCompareWith(Body other, CompareContext context)
		{
			bool flag = Type != other.Type;
			string text;
			string customizedPropertyName;
			if (!PropertyHelper.AreValuesIdentical(QueryDefinition, other.QueryDefinition))
			{
				text = "QueryDefinition";
				customizedPropertyName = base.Owner.GetCustomizedPropertyName("QueryDefinition");
				if (text == customizedPropertyName)
				{
					context.RegisterPropertyChange(base.Owner, text, typeof(string), flag ? PropertyFlags.Ddl : PropertyFlags.DdlAndUser, other.QueryDefinition, QueryDefinition);
				}
				else
				{
					if (!flag)
					{
						context.RegisterPropertyChange(base.Owner, customizedPropertyName, typeof(string), PropertyFlags.User, other.QueryDefinition, QueryDefinition);
					}
					context.RegisterPropertyChange(base.Owner, text, typeof(string), PropertyFlags.Ddl, other.QueryDefinition, QueryDefinition);
				}
			}
			text = "DataSourceID";
			customizedPropertyName = base.Owner.GetCustomizedPropertyName("DataSourceID");
			DataSourceID.CompareWith(other.DataSourceID, text, flag ? null : customizedPropertyName, PropertyFlags.None, context);
		}

		public Body(Partition owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			RefreshedTime = DateTime.MinValue;
			TableID = new ParentLink<Partition, Table>(owner, "Table");
			DataSourceID = new CrossLink<Partition, DataSource>(owner, "DataSource");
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
			if (!PropertyHelper.AreValuesIdentical(QueryDefinition, other.QueryDefinition))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(State, other.State))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Mode, other.Mode))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DataView, other.DataView))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!TableID.IsEqualTo(other.TableID, context))
				{
					return false;
				}
				TableID.CopyFrom(other.TableID, context);
			}
			if (!DataSourceID.IsEqualTo(other.DataSourceID, context))
			{
				return false;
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
			QueryDefinition = other.QueryDefinition;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				State = other.State;
			}
			Type = other.Type;
			Mode = other.Mode;
			DataView = other.DataView;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				RefreshedTime = other.RefreshedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ErrorMessage = other.ErrorMessage;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				TableID.CopyFrom(other.TableID, context);
			}
			DataSourceID.CopyFrom(other.DataSourceID, context);
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			Description = other.Description;
			QueryDefinition = other.QueryDefinition;
			State = other.State;
			Type = other.Type;
			Mode = other.Mode;
			DataView = other.DataView;
			ModifiedTime = other.ModifiedTime;
			RefreshedTime = other.RefreshedTime;
			ErrorMessage = other.ErrorMessage;
			TableID.CopyFrom(other.TableID, ObjectChangeTracker.BodyCloneContext);
			DataSourceID.CopyFrom(other.DataSourceID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Partition> other, CopyContext context)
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
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				context.RegisterPropertyChange(base.Owner, "State", typeof(ObjectState), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.State, State);
			}
			if (!PropertyHelper.AreValuesIdentical(Mode, other.Mode))
			{
				context.RegisterPropertyChange(base.Owner, "Mode", typeof(ModeType), PropertyFlags.DdlAndUser, other.Mode, Mode);
			}
			if (!PropertyHelper.AreValuesIdentical(DataView, other.DataView))
			{
				context.RegisterPropertyChange(base.Owner, "DataView", typeof(DataViewType), PropertyFlags.DdlAndUser, other.DataView, DataView);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				context.RegisterPropertyChange(base.Owner, "RefreshedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.RefreshedTime, RefreshedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				context.RegisterPropertyChange(base.Owner, "ErrorMessage", typeof(string), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ErrorMessage, ErrorMessage);
			}
			if (!PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				string text = "Type";
				string customizedPropertyName = base.Owner.GetCustomizedPropertyName("Type");
				if (text == customizedPropertyName)
				{
					context.RegisterPropertyChange(base.Owner, text, typeof(PartitionSourceType), PropertyFlags.DdlAndUser, other.Type, Type);
				}
				else
				{
					context.RegisterPropertyChange(base.Owner, customizedPropertyName, typeof(PartitionSourceType), PropertyFlags.User, other.Type, Type);
					context.RegisterPropertyChange(base.Owner, text, typeof(PartitionSourceType), PropertyFlags.Ddl, other.Type, Type);
				}
			}
			TableID.CompareWith(other.TableID, "TableID", "Table", PropertyFlags.ReadOnly, context);
			OnAfterCompareWith(other, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	private PartitionSource source;

	internal Body body;

	private PartitionAnnotationCollection _Annotations;

	public PartitionSourceType SourceType => body.Type;

	public PartitionSource Source
	{
		get
		{
			return source;
		}
		set
		{
			if (value == source)
			{
				return;
			}
			if (source != null)
			{
				source.DetachFromPartition();
				QueryDefinition = string.Empty;
				DataSource = null;
			}
			if (value != null)
			{
				if (value.Partition != null)
				{
					throw new InvalidOperationException(TomSR.Exception_PartitionSourceAlreadyAttached);
				}
				if (value.IsRemoved)
				{
					throw new InvalidOperationException(TomSR.Exception_PartitionSourceAlreadyRemoved);
				}
				value.AttachToPartition(this, moveDataToPartition: true);
			}
			source = value;
			Type = value?.Type ?? PartitionSourceType.None;
		}
	}

	public override ObjectType ObjectType => ObjectType.Partition;

	public override MetadataObject Parent
	{
		get
		{
			return body.TableID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.TableID, (Table)value);
		}
	}

	internal override ObjectId ParentId => body.TableID.ObjectID;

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

	public PartitionAnnotationCollection Annotations => _Annotations;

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

	internal string QueryDefinition
	{
		get
		{
			return body.QueryDefinition;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.QueryDefinition, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "QueryDefinition", typeof(string), body.QueryDefinition, value);
				string queryDefinition = body.QueryDefinition;
				body.QueryDefinition = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "QueryDefinition", typeof(string), queryDefinition, value);
			}
		}
	}

	public ObjectState State
	{
		get
		{
			return body.State;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.State, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "State", typeof(ObjectState), body.State, value);
				ObjectState state = body.State;
				body.State = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "State", typeof(ObjectState), state, value);
			}
		}
	}

	internal PartitionSourceType Type
	{
		get
		{
			return body.Type;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Type, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Type", typeof(PartitionSourceType), body.Type, value);
				PartitionSourceType type = body.Type;
				body.Type = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Type", typeof(PartitionSourceType), type, value);
			}
		}
	}

	public ModeType Mode
	{
		get
		{
			return body.Mode;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Mode, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Mode", typeof(ModeType), body.Mode, value);
				ModeType mode = body.Mode;
				body.Mode = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Mode", typeof(ModeType), mode, value);
			}
		}
	}

	public DataViewType DataView
	{
		get
		{
			return body.DataView;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DataView, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DataView", typeof(DataViewType), body.DataView, value);
				DataViewType dataView = body.DataView;
				body.DataView = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DataView", typeof(DataViewType), dataView, value);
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

	public DateTime RefreshedTime
	{
		get
		{
			return body.RefreshedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.RefreshedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "RefreshedTime", typeof(DateTime), body.RefreshedTime, value);
				DateTime refreshedTime = body.RefreshedTime;
				body.RefreshedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "RefreshedTime", typeof(DateTime), refreshedTime, value);
			}
		}
	}

	public string ErrorMessage
	{
		get
		{
			return body.ErrorMessage;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ErrorMessage, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ErrorMessage", typeof(string), body.ErrorMessage, value);
				string errorMessage = body.ErrorMessage;
				body.ErrorMessage = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ErrorMessage", typeof(string), errorMessage, value);
			}
		}
	}

	public Table Table
	{
		get
		{
			return body.TableID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TableID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Table", typeof(Table), body.TableID.Object, value);
				Table oldValue = body.TableID.Object;
				body.TableID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Table", typeof(Table), oldValue, value);
			}
		}
	}

	internal ObjectId _TableID
	{
		get
		{
			return body.TableID.ObjectID;
		}
		set
		{
			body.TableID.ObjectID = value;
		}
	}

	internal DataSource DataSource
	{
		get
		{
			return body.DataSourceID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DataSourceID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DataSource", typeof(DataSource), body.DataSourceID.Object, value);
				DataSource oldValue = body.DataSourceID.Object;
				body.DataSourceID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DataSource", typeof(DataSource), oldValue, value);
			}
		}
	}

	internal ObjectId _DataSourceID
	{
		get
		{
			return body.DataSourceID.ObjectID;
		}
		set
		{
			body.DataSourceID.ObjectID = value;
		}
	}

	private void OnAfterReadAllBodyProperties(IPropertyReader reader)
	{
		RecreatePartitionSourceIfMismatchWithPartitionType();
	}

	private void OnAfterCopyFrom(Partition other, CopyContext context)
	{
		RecreatePartitionSourceIfMismatchWithPartitionType();
	}

	internal override void OnAfterBodyReverted()
	{
		base.OnAfterBodyReverted();
		RecreatePartitionSourceIfMismatchWithPartitionType();
	}

	private void RecreatePartitionSourceIfMismatchWithPartitionType()
	{
		PartitionSourceType partitionSourceType = ((Source != null) ? Source.Type : PartitionSourceType.None);
		PartitionSourceType type = Type;
		if (partitionSourceType != type)
		{
			PartitionSource partitionSource = null;
			if (type != PartitionSourceType.None)
			{
				partitionSource = ObjectFactory.CreatePartitionSourceFromType(type);
				partitionSource.LoadDataFromPartition(this);
			}
			Source = partitionSource;
		}
	}

	internal override IEnumerable<CustomizedPropertyName> GetCustomizedPropertyNames()
	{
		yield return new CustomizedPropertyName("Type", "SourceType");
		if (source == null)
		{
			yield break;
		}
		foreach (CustomizedPropertyName customizedPropertyName in source.GetCustomizedPropertyNames())
		{
			yield return customizedPropertyName;
		}
	}

	public void RequestMerge(IEnumerable<Partition> sources)
	{
		if (sources == null)
		{
			throw new ArgumentNullException("sources");
		}
		ObjectChangeTracker.RegisterPartitionsMerging(this, sources.ToList());
		ObjectChangeTracker.RegisterPartitionsMerged(this);
	}

	internal override string GetFormattedObjectPath()
	{
		if (Table != null)
		{
			return TomSR.ObjectPath_Partition_2Args(Name, Table.Name);
		}
		return TomSR.ObjectPath_Partition_1Arg(Name);
	}

	public Partition()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.QueryDefinition = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(3);
		body.Type = PropertyHelper.PartitionSourceTypeDefaultFromXsd(3);
		body.Mode = PropertyHelper.ModeTypeDefaultFromXsd(2);
		body.DataView = PropertyHelper.DataViewTypeDefaultFromXsd(3);
		body.ErrorMessage = string.Empty;
		_Annotations = new PartitionAnnotationCollection(this);
	}

	internal Partition(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.QueryDefinition = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(3);
		body.Type = PropertyHelper.PartitionSourceTypeDefaultFromXsd(3);
		body.Mode = PropertyHelper.ModeTypeDefaultFromXsd(2);
		body.DataView = PropertyHelper.DataViewTypeDefaultFromXsd(3);
		body.ErrorMessage = string.Empty;
		_Annotations = new PartitionAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Partition();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Table)parent).Partitions;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
		body.DataSourceID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Table)Parent).Partitions.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.DataSourceID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.TableID;
		yield return body.DataSourceID;
	}

	internal void CopyFrom(Partition other, CopyContext context)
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
		OnAfterCopyFrom(other, context);
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((Partition)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Partition other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Partition other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Partition Clone()
	{
		return CloneInternal<Partition>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.TableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "TableID", body.TableID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.DataSourceID, null, throwOnError: true);
		if (body.DataSourceID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "DataSourceID", body.DataSourceID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.QueryDefinition))
		{
			writer.WriteProperty("QueryDefinition", body.QueryDefinition);
		}
		if (body.Type != PropertyHelper.PartitionSourceTypeDefaultFromXsd(3))
		{
			writer.WriteProperty("Type", body.Type);
		}
		if (body.Mode != PropertyHelper.ModeTypeDefaultFromXsd(2))
		{
			writer.WriteProperty("Mode", body.Mode);
		}
		if (body.DataView != PropertyHelper.DataViewTypeDefaultFromXsd(3))
		{
			writer.WriteProperty("DataView", body.DataView);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("TableID", out var propValue))
		{
			body.TableID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("DataSourceID", out var propValue2))
		{
			body.DataSourceID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue3))
		{
			body.Name = propValue3;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue4))
		{
			body.Description = propValue4;
		}
		if (reader.TryReadProperty<string>("QueryDefinition", out var propValue5))
		{
			body.QueryDefinition = propValue5;
		}
		if (reader.TryReadProperty<ObjectState>("State", out var propValue6))
		{
			body.State = propValue6;
		}
		if (reader.TryReadProperty<PartitionSourceType>("Type", out var propValue7))
		{
			body.Type = propValue7;
		}
		if (reader.TryReadProperty<ModeType>("Mode", out var propValue8))
		{
			body.Mode = propValue8;
		}
		if (reader.TryReadProperty<DataViewType>("DataView", out var propValue9))
		{
			body.DataView = propValue9;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue10))
		{
			body.ModifiedTime = propValue10;
		}
		if (reader.TryReadProperty<DateTime>("RefreshedTime", out var propValue11))
		{
			body.RefreshedTime = propValue11;
		}
		if (reader.TryReadProperty<string>("ErrorMessage", out var propValue12))
		{
			body.ErrorMessage = propValue12;
		}
		OnAfterReadAllBodyProperties(reader);
	}

	[Obsolete("Deprecated. Use RequestRefresh method instead.", false)]
	public void Refresh(RefreshType type)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type);
	}

	[Obsolete("Deprecated. Use RequestRefresh method instead.", false)]
	public void Refresh(RefreshType type, ICollection<OverrideCollection> overrides)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type, overrides);
	}

	public void RequestRefresh(RefreshType type)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type);
	}

	public void RequestRefresh(RefreshType type, ICollection<OverrideCollection> overrides)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type, overrides);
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
