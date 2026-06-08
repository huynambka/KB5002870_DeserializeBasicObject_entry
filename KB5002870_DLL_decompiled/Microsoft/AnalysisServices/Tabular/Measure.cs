using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Measure : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Measure>
	{
		internal string Name;

		internal string Description;

		internal DataType DataType;

		internal string Expression;

		internal string FormatString;

		internal bool IsHidden;

		internal ObjectState State;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal bool IsSimpleMeasure;

		internal string ErrorMessage;

		internal string DisplayFolder;

		internal ParentLink<Measure, Table> TableID;

		internal ChildLink<Measure, KPI> KPIID;

		public Body(Measure owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			StructureModifiedTime = DateTime.MinValue;
			TableID = new ParentLink<Measure, Table>(owner, "Table");
			KPIID = new ChildLink<Measure, KPI>(owner, "KPI");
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
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(DataType, other.DataType))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Expression, other.Expression))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(FormatString, other.FormatString))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(State, other.State))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsSimpleMeasure, other.IsSimpleMeasure))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayFolder, other.DisplayFolder))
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
			if (!KPIID.IsEqualTo(other.KPIID, context))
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
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				DataType = other.DataType;
			}
			Expression = other.Expression;
			FormatString = other.FormatString;
			IsHidden = other.IsHidden;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				State = other.State;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				StructureModifiedTime = other.StructureModifiedTime;
			}
			IsSimpleMeasure = other.IsSimpleMeasure;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ErrorMessage = other.ErrorMessage;
			}
			DisplayFolder = other.DisplayFolder;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				TableID.CopyFrom(other.TableID, context);
			}
			KPIID.CopyFrom(other.KPIID, context);
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			Description = other.Description;
			DataType = other.DataType;
			Expression = other.Expression;
			FormatString = other.FormatString;
			IsHidden = other.IsHidden;
			State = other.State;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			IsSimpleMeasure = other.IsSimpleMeasure;
			ErrorMessage = other.ErrorMessage;
			DisplayFolder = other.DisplayFolder;
			TableID.CopyFrom(other.TableID, ObjectChangeTracker.BodyCloneContext);
			KPIID.CopyFrom(other.KPIID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Measure> other, CopyContext context)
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
			if (!PropertyHelper.AreValuesIdentical(DataType, other.DataType))
			{
				context.RegisterPropertyChange(base.Owner, "DataType", typeof(DataType), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.DataType, DataType);
			}
			if (!PropertyHelper.AreValuesIdentical(Expression, other.Expression))
			{
				context.RegisterPropertyChange(base.Owner, "Expression", typeof(string), PropertyFlags.DdlAndUser, other.Expression, Expression);
			}
			if (!PropertyHelper.AreValuesIdentical(FormatString, other.FormatString))
			{
				context.RegisterPropertyChange(base.Owner, "FormatString", typeof(string), PropertyFlags.DdlAndUser, other.FormatString, FormatString);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				context.RegisterPropertyChange(base.Owner, "IsHidden", typeof(bool), PropertyFlags.DdlAndUser, other.IsHidden, IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				context.RegisterPropertyChange(base.Owner, "State", typeof(ObjectState), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.State, State);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "StructureModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.StructureModifiedTime, StructureModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(IsSimpleMeasure, other.IsSimpleMeasure))
			{
				context.RegisterPropertyChange(base.Owner, "IsSimpleMeasure", typeof(bool), PropertyFlags.DdlAndUser, other.IsSimpleMeasure, IsSimpleMeasure);
			}
			if (!PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				context.RegisterPropertyChange(base.Owner, "ErrorMessage", typeof(string), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ErrorMessage, ErrorMessage);
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayFolder, other.DisplayFolder))
			{
				context.RegisterPropertyChange(base.Owner, "DisplayFolder", typeof(string), PropertyFlags.DdlAndUser, other.DisplayFolder, DisplayFolder);
			}
			TableID.CompareWith(other.TableID, "TableID", "Table", PropertyFlags.ReadOnly, context);
			KPIID.CompareWith(other.KPIID, "KPIID", "KPI", PropertyFlags.None, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private MeasureAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.Measure;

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

	public MeasureAnnotationCollection Annotations => _Annotations;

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

	public DataType DataType
	{
		get
		{
			return body.DataType;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DataType, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DataType", typeof(DataType), body.DataType, value);
				DataType dataType = body.DataType;
				body.DataType = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DataType", typeof(DataType), dataType, value);
			}
		}
	}

	public string Expression
	{
		get
		{
			return body.Expression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Expression, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Expression", typeof(string), body.Expression, value);
				string expression = body.Expression;
				body.Expression = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Expression", typeof(string), expression, value);
			}
		}
	}

	public string FormatString
	{
		get
		{
			return body.FormatString;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.FormatString, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "FormatString", typeof(string), body.FormatString, value);
				string formatString = body.FormatString;
				body.FormatString = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "FormatString", typeof(string), formatString, value);
			}
		}
	}

	public bool IsHidden
	{
		get
		{
			return body.IsHidden;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsHidden, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsHidden", typeof(bool), body.IsHidden, value);
				bool isHidden = body.IsHidden;
				body.IsHidden = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsHidden", typeof(bool), isHidden, value);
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

	public DateTime StructureModifiedTime
	{
		get
		{
			return body.StructureModifiedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.StructureModifiedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "StructureModifiedTime", typeof(DateTime), body.StructureModifiedTime, value);
				DateTime structureModifiedTime = body.StructureModifiedTime;
				body.StructureModifiedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "StructureModifiedTime", typeof(DateTime), structureModifiedTime, value);
			}
		}
	}

	public bool IsSimpleMeasure
	{
		get
		{
			return body.IsSimpleMeasure;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsSimpleMeasure, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsSimpleMeasure", typeof(bool), body.IsSimpleMeasure, value);
				bool isSimpleMeasure = body.IsSimpleMeasure;
				body.IsSimpleMeasure = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsSimpleMeasure", typeof(bool), isSimpleMeasure, value);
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

	public string DisplayFolder
	{
		get
		{
			return body.DisplayFolder;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DisplayFolder, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DisplayFolder", typeof(string), body.DisplayFolder, value);
				string displayFolder = body.DisplayFolder;
				body.DisplayFolder = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DisplayFolder", typeof(string), displayFolder, value);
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

	public KPI KPI
	{
		get
		{
			return body.KPIID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.KPIID.Object, value))
			{
				Stack<string> requestingPaths = null;
				if (value != null)
				{
					requestingPaths = ValidateCompatLevelRequirement(value.CompatLevelRequirement, $"[{GetFormattedObjectPath()}]::{value.CompatLevelRequestingPath}");
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "KPI", typeof(KPI), body.KPIID.Object, value);
				if (value != null)
				{
					SetCompatLevelRequirement(value.CompatLevelRequirement, requestingPaths);
				}
				else
				{
					ResetCompatLevelRequirement();
				}
				KPI oldValue = body.KPIID.Object;
				body.KPIID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "KPI", typeof(KPI), oldValue, value);
			}
		}
	}

	internal ObjectId _KPIID
	{
		get
		{
			return body.KPIID.ObjectID;
		}
		set
		{
			body.KPIID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		if (Table != null)
		{
			return TomSR.ObjectPath_Measure_2Args(Name, Table.Name);
		}
		return TomSR.ObjectPath_Measure_1Arg(Name);
	}

	public Measure()
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.DataType = PropertyHelper.DataTypeDefaultFromXsd(19);
		body.Expression = string.Empty;
		body.FormatString = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		body.ErrorMessage = string.Empty;
		body.DisplayFolder = string.Empty;
		_Annotations = new MeasureAnnotationCollection(this);
	}

	internal Measure(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = string.Empty;
		body.Description = string.Empty;
		body.DataType = PropertyHelper.DataTypeDefaultFromXsd(19);
		body.Expression = string.Empty;
		body.FormatString = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		body.ErrorMessage = string.Empty;
		body.DisplayFolder = string.Empty;
		_Annotations = new MeasureAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Measure();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Table)parent).Measures;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
		body.KPIID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Table)Parent).Measures.Add(this);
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
		yield return body.TableID;
		yield return body.KPIID;
	}

	internal void CopyFrom(Measure other, CopyContext context)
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
		CopyFrom((Measure)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Measure other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Measure other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Measure Clone()
	{
		return CloneInternal<Measure>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.TableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "TableID", body.TableID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Name))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Expression))
		{
			writer.WriteProperty("Expression", body.Expression);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.FormatString))
		{
			writer.WriteProperty("FormatString", body.FormatString);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsHidden))
		{
			writer.WriteProperty("IsHidden", body.IsHidden);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsSimpleMeasure))
		{
			writer.WriteProperty("IsSimpleMeasure", body.IsSimpleMeasure);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.DisplayFolder))
		{
			writer.WriteProperty("DisplayFolder", body.DisplayFolder);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("TableID", out var propValue))
		{
			body.TableID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<ObjectId>("KPIID", out var propValue2))
		{
			body.KPIID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<string>("Name", out var propValue3))
		{
			body.Name = propValue3;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue4))
		{
			body.Description = propValue4;
		}
		if (reader.TryReadProperty<DataType>("DataType", out var propValue5))
		{
			body.DataType = propValue5;
		}
		if (reader.TryReadProperty<string>("Expression", out var propValue6))
		{
			body.Expression = propValue6;
		}
		if (reader.TryReadProperty<string>("FormatString", out var propValue7))
		{
			body.FormatString = propValue7;
		}
		if (reader.TryReadProperty<bool>("IsHidden", out var propValue8))
		{
			body.IsHidden = propValue8;
		}
		if (reader.TryReadProperty<ObjectState>("State", out var propValue9))
		{
			body.State = propValue9;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue10))
		{
			body.ModifiedTime = propValue10;
		}
		if (reader.TryReadProperty<DateTime>("StructureModifiedTime", out var propValue11))
		{
			body.StructureModifiedTime = propValue11;
		}
		if (reader.TryReadProperty<bool>("IsSimpleMeasure", out var propValue12))
		{
			body.IsSimpleMeasure = propValue12;
		}
		if (reader.TryReadProperty<string>("ErrorMessage", out var propValue13))
		{
			body.ErrorMessage = propValue13;
		}
		if (reader.TryReadProperty<string>("DisplayFolder", out var propValue14))
		{
			body.DisplayFolder = propValue14;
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

	internal override IEnumerable<MetadataObject> GetNameLinkedObjects(string objectName = null)
	{
		if (objectName == null)
		{
			objectName = Name;
		}
		if (Table == null || base.Model == null)
		{
			yield break;
		}
		foreach (Perspective p in base.Model.Perspectives)
		{
			PerspectiveTable pt = p.PerspectiveTables.Find(Table.Name);
			if (pt != null)
			{
				PerspectiveMeasure obj = pt.PerspectiveMeasures.Find(objectName);
				if (obj != null)
				{
					yield return obj;
				}
			}
		}
	}
}
