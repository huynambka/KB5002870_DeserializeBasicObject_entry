using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class Column : NamedMetadataObject
{
	internal class Body : NamedMetadataObjectBody<Column>
	{
		internal string ExplicitName;

		internal string InferredName;

		internal DataType ExplicitDataType;

		internal DataType InferredDataType;

		internal string DataCategory;

		internal string Description;

		internal bool IsHidden;

		internal ObjectState State;

		internal bool IsUnique;

		internal bool IsKey;

		internal bool IsNullable;

		internal Alignment Alignment;

		internal int TableDetailPosition;

		internal bool IsDefaultLabel;

		internal bool IsDefaultImage;

		internal AggregateFunction SummarizeBy;

		internal ColumnType Type;

		internal string SourceColumn;

		internal string Expression;

		internal string FormatString;

		internal bool IsAvailableInMDX;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal DateTime RefreshedTime;

		internal bool KeepUniqueRows;

		internal int DisplayOrdinal;

		internal string ErrorMessage;

		internal string SourceProviderType;

		internal string DisplayFolder;

		internal ParentLink<Column, Table> TableID;

		internal CrossLink<Column, Column> ColumnOriginID;

		internal CrossLink<Column, Column> SortByColumnID;

		internal ChildLink<Column, AttributeHierarchy> AttributeHierarchyID;

		private void OnBeforeCopyFrom(Body other, CopyContext context)
		{
			if (!string.IsNullOrEmpty(owner.ComputeName(this)) && !PropertyHelper.AreValuesIdentical(owner.ComputeName(this), other.owner.ComputeName(other)) && (context.Flags & CopyFlags.DontTrackObjectChanges) != CopyFlags.DontTrackObjectChanges)
			{
				ObjectChangeTracker.RegisterPropertyChanging(base.Owner, "Name", typeof(string), base.Owner.Name, other.owner.ComputeName(other));
				string name = base.Owner.Name;
				base.Owner.Name = other.owner.ComputeName(other);
				ObjectChangeTracker.RegisterPropertyChanged(base.Owner, "Name", typeof(string), name, other.owner.ComputeName(other));
			}
		}

		public Body(Column owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			StructureModifiedTime = DateTime.MinValue;
			RefreshedTime = DateTime.MinValue;
			TableID = new ParentLink<Column, Table>(owner, "Table");
			ColumnOriginID = new CrossLink<Column, Column>(owner, "ColumnOrigin");
			SortByColumnID = new CrossLink<Column, Column>(owner, "SortByColumn");
			AttributeHierarchyID = new ChildLink<Column, AttributeHierarchy>(owner, "AttributeHierarchy");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(ExplicitName, other.ExplicitName))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(InferredName, other.InferredName))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(ExplicitDataType, other.ExplicitDataType))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(InferredDataType, other.InferredDataType))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DataCategory, other.DataCategory))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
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
			if (!PropertyHelper.AreValuesIdentical(IsUnique, other.IsUnique))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsKey, other.IsKey))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsNullable, other.IsNullable))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Alignment, other.Alignment))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(TableDetailPosition, other.TableDetailPosition))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsDefaultLabel, other.IsDefaultLabel))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IsDefaultImage, other.IsDefaultImage))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(SummarizeBy, other.SummarizeBy))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(SourceColumn, other.SourceColumn))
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
			if (!PropertyHelper.AreValuesIdentical(IsAvailableInMDX, other.IsAvailableInMDX))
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
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(KeepUniqueRows, other.KeepUniqueRows))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayOrdinal, other.DisplayOrdinal))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(SourceProviderType, other.SourceProviderType))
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
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!ColumnOriginID.IsEqualTo(other.ColumnOriginID, context))
				{
					return false;
				}
				ColumnOriginID.CopyFrom(other.ColumnOriginID, context);
			}
			if (!SortByColumnID.IsEqualTo(other.SortByColumnID, context))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!AttributeHierarchyID.IsEqualTo(other.AttributeHierarchyID, context))
				{
					return false;
				}
				AttributeHierarchyID.CopyFrom(other.AttributeHierarchyID, context);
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
			OnBeforeCopyFrom(other, context);
			ExplicitName = other.ExplicitName;
			InferredName = other.InferredName;
			ExplicitDataType = other.ExplicitDataType;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				InferredDataType = other.InferredDataType;
			}
			DataCategory = other.DataCategory;
			Description = other.Description;
			IsHidden = other.IsHidden;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				State = other.State;
			}
			IsUnique = other.IsUnique;
			IsKey = other.IsKey;
			IsNullable = other.IsNullable;
			Alignment = other.Alignment;
			TableDetailPosition = other.TableDetailPosition;
			IsDefaultLabel = other.IsDefaultLabel;
			IsDefaultImage = other.IsDefaultImage;
			SummarizeBy = other.SummarizeBy;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				Type = other.Type;
			}
			SourceColumn = other.SourceColumn;
			Expression = other.Expression;
			FormatString = other.FormatString;
			IsAvailableInMDX = other.IsAvailableInMDX;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				StructureModifiedTime = other.StructureModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				RefreshedTime = other.RefreshedTime;
			}
			KeepUniqueRows = other.KeepUniqueRows;
			DisplayOrdinal = other.DisplayOrdinal;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ErrorMessage = other.ErrorMessage;
			}
			SourceProviderType = other.SourceProviderType;
			DisplayFolder = other.DisplayFolder;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				TableID.CopyFrom(other.TableID, context);
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ColumnOriginID.CopyFrom(other.ColumnOriginID, context);
			}
			SortByColumnID.CopyFrom(other.SortByColumnID, context);
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				AttributeHierarchyID.CopyFrom(other.AttributeHierarchyID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			ExplicitName = other.ExplicitName;
			InferredName = other.InferredName;
			ExplicitDataType = other.ExplicitDataType;
			InferredDataType = other.InferredDataType;
			DataCategory = other.DataCategory;
			Description = other.Description;
			IsHidden = other.IsHidden;
			State = other.State;
			IsUnique = other.IsUnique;
			IsKey = other.IsKey;
			IsNullable = other.IsNullable;
			Alignment = other.Alignment;
			TableDetailPosition = other.TableDetailPosition;
			IsDefaultLabel = other.IsDefaultLabel;
			IsDefaultImage = other.IsDefaultImage;
			SummarizeBy = other.SummarizeBy;
			Type = other.Type;
			SourceColumn = other.SourceColumn;
			Expression = other.Expression;
			FormatString = other.FormatString;
			IsAvailableInMDX = other.IsAvailableInMDX;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			RefreshedTime = other.RefreshedTime;
			KeepUniqueRows = other.KeepUniqueRows;
			DisplayOrdinal = other.DisplayOrdinal;
			ErrorMessage = other.ErrorMessage;
			SourceProviderType = other.SourceProviderType;
			DisplayFolder = other.DisplayFolder;
			TableID.CopyFrom(other.TableID, ObjectChangeTracker.BodyCloneContext);
			ColumnOriginID.CopyFrom(other.ColumnOriginID, ObjectChangeTracker.BodyCloneContext);
			SortByColumnID.CopyFrom(other.SortByColumnID, ObjectChangeTracker.BodyCloneContext);
			AttributeHierarchyID.CopyFrom(other.AttributeHierarchyID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<Column> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(DataCategory, other.DataCategory))
			{
				context.RegisterPropertyChange(base.Owner, "DataCategory", typeof(string), PropertyFlags.DdlAndUser, other.DataCategory, DataCategory);
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				context.RegisterPropertyChange(base.Owner, "Description", typeof(string), PropertyFlags.DdlAndUser, other.Description, Description);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				context.RegisterPropertyChange(base.Owner, "IsHidden", typeof(bool), PropertyFlags.DdlAndUser, other.IsHidden, IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				context.RegisterPropertyChange(base.Owner, "State", typeof(ObjectState), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.State, State);
			}
			if (!PropertyHelper.AreValuesIdentical(IsUnique, other.IsUnique))
			{
				context.RegisterPropertyChange(base.Owner, "IsUnique", typeof(bool), PropertyFlags.DdlAndUser, other.IsUnique, IsUnique);
			}
			if (!PropertyHelper.AreValuesIdentical(IsKey, other.IsKey))
			{
				context.RegisterPropertyChange(base.Owner, "IsKey", typeof(bool), PropertyFlags.DdlAndUser, other.IsKey, IsKey);
			}
			if (!PropertyHelper.AreValuesIdentical(IsNullable, other.IsNullable))
			{
				context.RegisterPropertyChange(base.Owner, "IsNullable", typeof(bool), PropertyFlags.DdlAndUser, other.IsNullable, IsNullable);
			}
			if (!PropertyHelper.AreValuesIdentical(Alignment, other.Alignment))
			{
				context.RegisterPropertyChange(base.Owner, "Alignment", typeof(Alignment), PropertyFlags.DdlAndUser, other.Alignment, Alignment);
			}
			if (!PropertyHelper.AreValuesIdentical(TableDetailPosition, other.TableDetailPosition))
			{
				context.RegisterPropertyChange(base.Owner, "TableDetailPosition", typeof(int), PropertyFlags.DdlAndUser, other.TableDetailPosition, TableDetailPosition);
			}
			if (!PropertyHelper.AreValuesIdentical(IsDefaultLabel, other.IsDefaultLabel))
			{
				context.RegisterPropertyChange(base.Owner, "IsDefaultLabel", typeof(bool), PropertyFlags.DdlAndUser, other.IsDefaultLabel, IsDefaultLabel);
			}
			if (!PropertyHelper.AreValuesIdentical(IsDefaultImage, other.IsDefaultImage))
			{
				context.RegisterPropertyChange(base.Owner, "IsDefaultImage", typeof(bool), PropertyFlags.DdlAndUser, other.IsDefaultImage, IsDefaultImage);
			}
			if (!PropertyHelper.AreValuesIdentical(SummarizeBy, other.SummarizeBy))
			{
				context.RegisterPropertyChange(base.Owner, "SummarizeBy", typeof(AggregateFunction), PropertyFlags.DdlAndUser, other.SummarizeBy, SummarizeBy);
			}
			if (!PropertyHelper.AreValuesIdentical(SourceColumn, other.SourceColumn))
			{
				context.RegisterPropertyChange(base.Owner, "SourceColumn", typeof(string), PropertyFlags.DdlAndUser, other.SourceColumn, SourceColumn);
			}
			if (!PropertyHelper.AreValuesIdentical(Expression, other.Expression))
			{
				context.RegisterPropertyChange(base.Owner, "Expression", typeof(string), PropertyFlags.DdlAndUser, other.Expression, Expression);
			}
			if (!PropertyHelper.AreValuesIdentical(FormatString, other.FormatString))
			{
				context.RegisterPropertyChange(base.Owner, "FormatString", typeof(string), PropertyFlags.DdlAndUser, other.FormatString, FormatString);
			}
			if (!PropertyHelper.AreValuesIdentical(IsAvailableInMDX, other.IsAvailableInMDX))
			{
				context.RegisterPropertyChange(base.Owner, "IsAvailableInMDX", typeof(bool), PropertyFlags.DdlAndUser, other.IsAvailableInMDX, IsAvailableInMDX);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "StructureModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.StructureModifiedTime, StructureModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(RefreshedTime, other.RefreshedTime))
			{
				context.RegisterPropertyChange(base.Owner, "RefreshedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.RefreshedTime, RefreshedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(KeepUniqueRows, other.KeepUniqueRows))
			{
				context.RegisterPropertyChange(base.Owner, "KeepUniqueRows", typeof(bool), PropertyFlags.DdlAndUser, other.KeepUniqueRows, KeepUniqueRows);
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayOrdinal, other.DisplayOrdinal))
			{
				context.RegisterPropertyChange(base.Owner, "DisplayOrdinal", typeof(int), PropertyFlags.DdlAndUser, other.DisplayOrdinal, DisplayOrdinal);
			}
			if (!PropertyHelper.AreValuesIdentical(ErrorMessage, other.ErrorMessage))
			{
				context.RegisterPropertyChange(base.Owner, "ErrorMessage", typeof(string), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ErrorMessage, ErrorMessage);
			}
			if (!PropertyHelper.AreValuesIdentical(SourceProviderType, other.SourceProviderType))
			{
				context.RegisterPropertyChange(base.Owner, "SourceProviderType", typeof(string), PropertyFlags.DdlAndUser, other.SourceProviderType, SourceProviderType);
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayFolder, other.DisplayFolder))
			{
				context.RegisterPropertyChange(base.Owner, "DisplayFolder", typeof(string), PropertyFlags.DdlAndUser, other.DisplayFolder, DisplayFolder);
			}
			TableID.CompareWith(other.TableID, "TableID", "Table", PropertyFlags.ReadOnly, context);
			ColumnOriginID.CompareWith(other.ColumnOriginID, "ColumnOriginID", "ColumnOrigin", PropertyFlags.ReadOnly, context);
			SortByColumnID.CompareWith(other.SortByColumnID, "SortByColumnID", "SortByColumn", PropertyFlags.None, context);
			AttributeHierarchyID.CompareWith(other.AttributeHierarchyID, "AttributeHierarchyID", "AttributeHierarchy", PropertyFlags.ReadOnly, context);
			if (!PropertyHelper.AreValuesIdentical(ExplicitName, other.ExplicitName) && !base.RenameRequestedThroughAPI)
			{
				context.RegisterPropertyChange(base.Owner, "ExplicitName", typeof(string), PropertyFlags.Ddl, other.ExplicitName, ExplicitName);
			}
			if (!PropertyHelper.AreValuesIdentical(base.Owner.ComputeName(this), other.Owner.ComputeName(other)))
			{
				context.RegisterPropertyChange(base.Owner, "Name", typeof(string), PropertyFlags.User, other.Owner.ComputeName(other), base.Owner.ComputeName(this));
			}
			if (!PropertyHelper.AreValuesIdentical(ExplicitDataType, other.ExplicitDataType))
			{
				context.RegisterPropertyChange(base.Owner, "ExplicitDataType", typeof(DataType), PropertyFlags.Ddl, other.ExplicitDataType, ExplicitDataType);
			}
			if (!PropertyHelper.AreValuesIdentical(base.Owner.ComputeDataType(this), other.Owner.ComputeDataType(other)))
			{
				context.RegisterPropertyChange(base.Owner, "DataType", typeof(DataType), PropertyFlags.User, other.Owner.ComputeDataType(other), base.Owner.ComputeDataType(this));
			}
			if (!PropertyHelper.AreValuesIdentical(InferredName, other.InferredName))
			{
				context.RegisterPropertyChange(base.Owner, "InferredName", typeof(string), PropertyFlags.Ddl | PropertyFlags.ReadOnly, other.InferredName, InferredName);
			}
			if (!PropertyHelper.AreValuesIdentical(base.Owner.ComputeIsNameInferred(this), other.Owner.ComputeIsNameInferred(other)))
			{
				context.RegisterPropertyChange(base.Owner, "IsNameInferred", typeof(bool), PropertyFlags.User, other.Owner.ComputeIsNameInferred(other), base.Owner.ComputeIsNameInferred(this));
			}
			if (!PropertyHelper.AreValuesIdentical(InferredDataType, other.InferredDataType))
			{
				context.RegisterPropertyChange(base.Owner, "InferredDataType", typeof(DataType), PropertyFlags.Ddl | PropertyFlags.ReadOnly, other.InferredDataType, InferredDataType);
			}
			if (!PropertyHelper.AreValuesIdentical(base.Owner.ComputeIsDataTypeInferred(this), other.Owner.ComputeIsDataTypeInferred(other)))
			{
				context.RegisterPropertyChange(base.Owner, "IsDataTypeInferred", typeof(bool), PropertyFlags.User, other.Owner.ComputeIsDataTypeInferred(other), base.Owner.ComputeIsDataTypeInferred(this));
			}
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private ColumnAnnotationCollection _Annotations;

	public override string Name
	{
		get
		{
			return ComputeName(body);
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(Name, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Name", typeof(string), Name, value);
				string name = Name;
				body.ExplicitName = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Name", typeof(string), name, value);
			}
		}
	}

	internal bool IsNameInferred
	{
		get
		{
			return ComputeIsNameInferred(body);
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(IsNameInferred, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsNameInferred", typeof(string), IsNameInferred, value);
				bool isNameInferred = IsNameInferred;
				if (value)
				{
					body.InferredName = body.ExplicitName;
					body.ExplicitName = string.Empty;
				}
				else
				{
					body.ExplicitName = body.InferredName;
				}
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsNameInferred", typeof(string), isNameInferred, value);
			}
		}
	}

	public DataType DataType
	{
		get
		{
			return ComputeDataType(body);
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(DataType, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DataType", typeof(DataType), DataType, value);
				DataType dataType = DataType;
				body.ExplicitDataType = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DataType", typeof(DataType), dataType, value);
			}
		}
	}

	internal bool IsDataTypeInferred
	{
		get
		{
			return ComputeIsDataTypeInferred(body);
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(IsDataTypeInferred, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsDataTypeInferred", typeof(bool), IsDataTypeInferred, value);
				bool isDataTypeInferred = IsDataTypeInferred;
				if (value)
				{
					body.InferredDataType = body.ExplicitDataType;
					body.ExplicitDataType = DataType.Automatic;
				}
				else
				{
					body.ExplicitDataType = body.InferredDataType;
				}
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsDataTypeInferred", typeof(bool), isDataTypeInferred, value);
			}
		}
	}

	public override ObjectType ObjectType => ObjectType.Column;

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

	public ColumnAnnotationCollection Annotations => _Annotations;

	internal string ExplicitName
	{
		get
		{
			return body.ExplicitName;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ExplicitName, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ExplicitName", typeof(string), body.ExplicitName, value);
				string explicitName = body.ExplicitName;
				body.ExplicitName = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ExplicitName", typeof(string), explicitName, value);
			}
		}
	}

	internal string InferredName
	{
		get
		{
			return body.InferredName;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.InferredName, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "InferredName", typeof(string), body.InferredName, value);
				string inferredName = body.InferredName;
				body.InferredName = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "InferredName", typeof(string), inferredName, value);
			}
		}
	}

	internal DataType ExplicitDataType
	{
		get
		{
			return body.ExplicitDataType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ExplicitDataType, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ExplicitDataType", typeof(DataType), body.ExplicitDataType, value);
				DataType explicitDataType = body.ExplicitDataType;
				body.ExplicitDataType = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ExplicitDataType", typeof(DataType), explicitDataType, value);
			}
		}
	}

	internal DataType InferredDataType
	{
		get
		{
			return body.InferredDataType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.InferredDataType, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "InferredDataType", typeof(DataType), body.InferredDataType, value);
				DataType inferredDataType = body.InferredDataType;
				body.InferredDataType = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "InferredDataType", typeof(DataType), inferredDataType, value);
			}
		}
	}

	public string DataCategory
	{
		get
		{
			return body.DataCategory;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DataCategory, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DataCategory", typeof(string), body.DataCategory, value);
				string dataCategory = body.DataCategory;
				body.DataCategory = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DataCategory", typeof(string), dataCategory, value);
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

	public bool IsUnique
	{
		get
		{
			return body.IsUnique;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsUnique, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsUnique", typeof(bool), body.IsUnique, value);
				bool isUnique = body.IsUnique;
				body.IsUnique = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsUnique", typeof(bool), isUnique, value);
			}
		}
	}

	public bool IsKey
	{
		get
		{
			return body.IsKey;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsKey, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsKey", typeof(bool), body.IsKey, value);
				bool isKey = body.IsKey;
				body.IsKey = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsKey", typeof(bool), isKey, value);
			}
		}
	}

	public bool IsNullable
	{
		get
		{
			return body.IsNullable;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsNullable, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsNullable", typeof(bool), body.IsNullable, value);
				bool isNullable = body.IsNullable;
				body.IsNullable = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsNullable", typeof(bool), isNullable, value);
			}
		}
	}

	public Alignment Alignment
	{
		get
		{
			return body.Alignment;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Alignment, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Alignment", typeof(Alignment), body.Alignment, value);
				Alignment alignment = body.Alignment;
				body.Alignment = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Alignment", typeof(Alignment), alignment, value);
			}
		}
	}

	public int TableDetailPosition
	{
		get
		{
			return body.TableDetailPosition;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TableDetailPosition, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "TableDetailPosition", typeof(int), body.TableDetailPosition, value);
				int tableDetailPosition = body.TableDetailPosition;
				body.TableDetailPosition = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "TableDetailPosition", typeof(int), tableDetailPosition, value);
			}
		}
	}

	public bool IsDefaultLabel
	{
		get
		{
			return body.IsDefaultLabel;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsDefaultLabel, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsDefaultLabel", typeof(bool), body.IsDefaultLabel, value);
				bool isDefaultLabel = body.IsDefaultLabel;
				body.IsDefaultLabel = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsDefaultLabel", typeof(bool), isDefaultLabel, value);
			}
		}
	}

	public bool IsDefaultImage
	{
		get
		{
			return body.IsDefaultImage;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsDefaultImage, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsDefaultImage", typeof(bool), body.IsDefaultImage, value);
				bool isDefaultImage = body.IsDefaultImage;
				body.IsDefaultImage = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsDefaultImage", typeof(bool), isDefaultImage, value);
			}
		}
	}

	public AggregateFunction SummarizeBy
	{
		get
		{
			return body.SummarizeBy;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.SummarizeBy, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "SummarizeBy", typeof(AggregateFunction), body.SummarizeBy, value);
				AggregateFunction summarizeBy = body.SummarizeBy;
				body.SummarizeBy = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "SummarizeBy", typeof(AggregateFunction), summarizeBy, value);
			}
		}
	}

	public ColumnType Type
	{
		get
		{
			return body.Type;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Type, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Type", typeof(ColumnType), body.Type, value);
				ColumnType type = body.Type;
				body.Type = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Type", typeof(ColumnType), type, value);
			}
		}
	}

	internal string SourceColumn
	{
		get
		{
			return body.SourceColumn;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.SourceColumn, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "SourceColumn", typeof(string), body.SourceColumn, value);
				string sourceColumn = body.SourceColumn;
				body.SourceColumn = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "SourceColumn", typeof(string), sourceColumn, value);
			}
		}
	}

	internal string Expression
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

	public bool IsAvailableInMDX
	{
		get
		{
			return body.IsAvailableInMDX;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IsAvailableInMDX, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IsAvailableInMDX", typeof(bool), body.IsAvailableInMDX, value);
				bool isAvailableInMDX = body.IsAvailableInMDX;
				body.IsAvailableInMDX = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IsAvailableInMDX", typeof(bool), isAvailableInMDX, value);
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

	public bool KeepUniqueRows
	{
		get
		{
			return body.KeepUniqueRows;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.KeepUniqueRows, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "KeepUniqueRows", typeof(bool), body.KeepUniqueRows, value);
				bool keepUniqueRows = body.KeepUniqueRows;
				body.KeepUniqueRows = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "KeepUniqueRows", typeof(bool), keepUniqueRows, value);
			}
		}
	}

	public int DisplayOrdinal
	{
		get
		{
			return body.DisplayOrdinal;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DisplayOrdinal, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DisplayOrdinal", typeof(int), body.DisplayOrdinal, value);
				int displayOrdinal = body.DisplayOrdinal;
				body.DisplayOrdinal = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DisplayOrdinal", typeof(int), displayOrdinal, value);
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

	public string SourceProviderType
	{
		get
		{
			return body.SourceProviderType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.SourceProviderType, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "SourceProviderType", typeof(string), body.SourceProviderType, value);
				string sourceProviderType = body.SourceProviderType;
				body.SourceProviderType = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "SourceProviderType", typeof(string), sourceProviderType, value);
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

	internal Column ColumnOrigin
	{
		get
		{
			return body.ColumnOriginID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ColumnOriginID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ColumnOrigin", typeof(Column), body.ColumnOriginID.Object, value);
				Column oldValue = body.ColumnOriginID.Object;
				body.ColumnOriginID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ColumnOrigin", typeof(Column), oldValue, value);
			}
		}
	}

	internal ObjectId _ColumnOriginID
	{
		get
		{
			return body.ColumnOriginID.ObjectID;
		}
		set
		{
			body.ColumnOriginID.ObjectID = value;
		}
	}

	public Column SortByColumn
	{
		get
		{
			return body.SortByColumnID.Object;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.SortByColumnID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "SortByColumn", typeof(Column), body.SortByColumnID.Object, value);
				Column oldValue = body.SortByColumnID.Object;
				body.SortByColumnID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "SortByColumn", typeof(Column), oldValue, value);
			}
		}
	}

	internal ObjectId _SortByColumnID
	{
		get
		{
			return body.SortByColumnID.ObjectID;
		}
		set
		{
			body.SortByColumnID.ObjectID = value;
		}
	}

	public AttributeHierarchy AttributeHierarchy
	{
		get
		{
			return body.AttributeHierarchyID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.AttributeHierarchyID.Object, value))
			{
				Stack<string> requestingPaths = null;
				if (value != null)
				{
					requestingPaths = ValidateCompatLevelRequirement(value.CompatLevelRequirement, $"[{GetFormattedObjectPath()}]::{value.CompatLevelRequestingPath}");
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "AttributeHierarchy", typeof(AttributeHierarchy), body.AttributeHierarchyID.Object, value);
				if (value != null)
				{
					SetCompatLevelRequirement(value.CompatLevelRequirement, requestingPaths);
				}
				else
				{
					ResetCompatLevelRequirement();
				}
				AttributeHierarchy oldValue = body.AttributeHierarchyID.Object;
				body.AttributeHierarchyID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "AttributeHierarchy", typeof(AttributeHierarchy), oldValue, value);
			}
		}
	}

	internal ObjectId _AttributeHierarchyID
	{
		get
		{
			return body.AttributeHierarchyID.ObjectID;
		}
		set
		{
			body.AttributeHierarchyID.ObjectID = value;
		}
	}

	private string ComputeName(Body body)
	{
		if (string.IsNullOrEmpty(body.ExplicitName))
		{
			return body.InferredName;
		}
		return body.ExplicitName;
	}

	private bool ComputeIsNameInferred(Body body)
	{
		return string.IsNullOrEmpty(body.ExplicitName);
	}

	private DataType ComputeDataType(Body body)
	{
		if (body.ExplicitDataType == (DataType)0 || body.ExplicitDataType == DataType.Automatic)
		{
			return body.InferredDataType;
		}
		return body.ExplicitDataType;
	}

	private bool ComputeIsDataTypeInferred(Body body)
	{
		return body.ExplicitDataType == DataType.Automatic;
	}

	internal override string GetFormattedObjectPath()
	{
		if (Table != null)
		{
			return TomSR.ObjectPath_Column_2Args(Name, Table.Name);
		}
		return TomSR.ObjectPath_Column_1Arg(Name);
	}

	internal Column()
	{
		body = new Body(this);
		body.ExplicitName = string.Empty;
		body.InferredName = string.Empty;
		body.ExplicitDataType = PropertyHelper.DataTypeDefaultFromXsd(1);
		body.InferredDataType = PropertyHelper.DataTypeDefaultFromXsd(19);
		body.DataCategory = string.Empty;
		body.Description = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		body.IsNullable = true;
		body.Alignment = PropertyHelper.AlignmentDefaultFromXsd(1);
		body.TableDetailPosition = -1;
		body.SummarizeBy = PropertyHelper.AggregateFunctionDefaultFromXsd(1);
		body.Type = PropertyHelper.ColumnTypeDefaultFromXsd(1);
		body.SourceColumn = string.Empty;
		body.Expression = string.Empty;
		body.FormatString = string.Empty;
		body.IsAvailableInMDX = true;
		body.KeepUniqueRows = false;
		body.ErrorMessage = string.Empty;
		body.SourceProviderType = string.Empty;
		body.DisplayFolder = string.Empty;
		_Annotations = new ColumnAnnotationCollection(this);
	}

	internal Column(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.ExplicitName = string.Empty;
		body.InferredName = string.Empty;
		body.ExplicitDataType = PropertyHelper.DataTypeDefaultFromXsd(1);
		body.InferredDataType = PropertyHelper.DataTypeDefaultFromXsd(19);
		body.DataCategory = string.Empty;
		body.Description = string.Empty;
		body.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		body.IsNullable = true;
		body.Alignment = PropertyHelper.AlignmentDefaultFromXsd(1);
		body.TableDetailPosition = -1;
		body.SummarizeBy = PropertyHelper.AggregateFunctionDefaultFromXsd(1);
		body.Type = PropertyHelper.ColumnTypeDefaultFromXsd(1);
		body.SourceColumn = string.Empty;
		body.Expression = string.Empty;
		body.FormatString = string.Empty;
		body.IsAvailableInMDX = true;
		body.KeepUniqueRows = false;
		body.ErrorMessage = string.Empty;
		body.SourceProviderType = string.Empty;
		body.DisplayFolder = string.Empty;
		_Annotations = new ColumnAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((Table)parent).Columns;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.TableID.ResolveById(objectMap, throwIfCantResolve);
		body.ColumnOriginID.ResolveById(objectMap, throwIfCantResolve);
		body.SortByColumnID.ResolveById(objectMap, throwIfCantResolve);
		body.AttributeHierarchyID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((Table)Parent).Columns.Add(this);
		}
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.ColumnOriginID.ResolveById(objectMap, throwIfCantResolve);
		body.SortByColumnID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.TableID;
		yield return body.ColumnOriginID;
		yield return body.SortByColumnID;
		yield return body.AttributeHierarchyID;
	}

	internal void CopyFrom(Column other, CopyContext context)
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
		CopyFrom((Column)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Column other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Column other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Column Clone()
	{
		return CloneInternal<Column>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.TableID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "TableID", body.TableID.Object, writeOptions);
		}
		ValidationUtil.ValidateCrossLink(body.SortByColumnID, null, throwOnError: true);
		if (body.SortByColumnID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "SortByColumnID", body.SortByColumnID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.ExplicitName))
		{
			writer.WriteProperty("ExplicitName", body.ExplicitName);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.InferredName))
		{
			writer.WriteProperty("InferredName", body.InferredName);
		}
		if (body.ExplicitDataType != PropertyHelper.DataTypeDefaultFromXsd(1))
		{
			writer.WriteProperty("ExplicitDataType", body.ExplicitDataType);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.DataCategory))
		{
			writer.WriteProperty("DataCategory", body.DataCategory);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsHidden))
		{
			writer.WriteProperty("IsHidden", body.IsHidden);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsUnique))
		{
			writer.WriteProperty("IsUnique", body.IsUnique);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsKey))
		{
			writer.WriteProperty("IsKey", body.IsKey);
		}
		if (!body.IsNullable)
		{
			writer.WriteProperty("IsNullable", body.IsNullable);
		}
		if (body.Alignment != PropertyHelper.AlignmentDefaultFromXsd(1))
		{
			writer.WriteProperty("Alignment", body.Alignment);
		}
		if (body.TableDetailPosition != -1)
		{
			writer.WriteProperty("TableDetailPosition", body.TableDetailPosition);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsDefaultLabel))
		{
			writer.WriteProperty("IsDefaultLabel", body.IsDefaultLabel);
		}
		if (!PropertyHelper.IsDefaultValueForBoolean(body.IsDefaultImage))
		{
			writer.WriteProperty("IsDefaultImage", body.IsDefaultImage);
		}
		if (body.SummarizeBy != PropertyHelper.AggregateFunctionDefaultFromXsd(1))
		{
			writer.WriteProperty("SummarizeBy", body.SummarizeBy);
		}
		if (body.Type != PropertyHelper.ColumnTypeDefaultFromXsd(1))
		{
			writer.WriteProperty("Type", body.Type);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.SourceColumn))
		{
			writer.WriteProperty("SourceColumn", body.SourceColumn);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Expression))
		{
			writer.WriteProperty("Expression", body.Expression);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.FormatString))
		{
			writer.WriteProperty("FormatString", body.FormatString);
		}
		if (!body.IsAvailableInMDX)
		{
			writer.WriteProperty("IsAvailableInMDX", body.IsAvailableInMDX);
		}
		if (body.KeepUniqueRows)
		{
			writer.WriteProperty("KeepUniqueRows", body.KeepUniqueRows);
		}
		if (!PropertyHelper.IsDefaultValueForInt32(body.DisplayOrdinal))
		{
			writer.WriteProperty("DisplayOrdinal", body.DisplayOrdinal);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.SourceProviderType))
		{
			writer.WriteProperty("SourceProviderType", body.SourceProviderType);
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
		if (reader.TryReadProperty<ObjectId>("ColumnOriginID", out var propValue2))
		{
			body.ColumnOriginID.ObjectID = propValue2;
		}
		if (reader.TryReadProperty<ObjectId>("SortByColumnID", out var propValue3))
		{
			body.SortByColumnID.ObjectID = propValue3;
		}
		if (reader.TryReadProperty<ObjectId>("AttributeHierarchyID", out var propValue4))
		{
			body.AttributeHierarchyID.ObjectID = propValue4;
		}
		if (reader.TryReadProperty<string>("ExplicitName", out var propValue5))
		{
			body.ExplicitName = propValue5;
		}
		if (reader.TryReadProperty<string>("InferredName", out var propValue6))
		{
			body.InferredName = propValue6;
		}
		if (reader.TryReadProperty<DataType>("ExplicitDataType", out var propValue7))
		{
			body.ExplicitDataType = propValue7;
		}
		if (reader.TryReadProperty<DataType>("InferredDataType", out var propValue8))
		{
			body.InferredDataType = propValue8;
		}
		if (reader.TryReadProperty<string>("DataCategory", out var propValue9))
		{
			body.DataCategory = propValue9;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue10))
		{
			body.Description = propValue10;
		}
		if (reader.TryReadProperty<bool>("IsHidden", out var propValue11))
		{
			body.IsHidden = propValue11;
		}
		if (reader.TryReadProperty<ObjectState>("State", out var propValue12))
		{
			body.State = propValue12;
		}
		if (reader.TryReadProperty<bool>("IsUnique", out var propValue13))
		{
			body.IsUnique = propValue13;
		}
		if (reader.TryReadProperty<bool>("IsKey", out var propValue14))
		{
			body.IsKey = propValue14;
		}
		if (reader.TryReadProperty<bool>("IsNullable", out var propValue15))
		{
			body.IsNullable = propValue15;
		}
		if (reader.TryReadProperty<Alignment>("Alignment", out var propValue16))
		{
			body.Alignment = propValue16;
		}
		if (reader.TryReadProperty<int>("TableDetailPosition", out var propValue17))
		{
			body.TableDetailPosition = propValue17;
		}
		if (reader.TryReadProperty<bool>("IsDefaultLabel", out var propValue18))
		{
			body.IsDefaultLabel = propValue18;
		}
		if (reader.TryReadProperty<bool>("IsDefaultImage", out var propValue19))
		{
			body.IsDefaultImage = propValue19;
		}
		if (reader.TryReadProperty<AggregateFunction>("SummarizeBy", out var propValue20))
		{
			body.SummarizeBy = propValue20;
		}
		if (reader.TryReadProperty<ColumnType>("Type", out var propValue21))
		{
			body.Type = propValue21;
		}
		if (reader.TryReadProperty<string>("SourceColumn", out var propValue22))
		{
			body.SourceColumn = propValue22;
		}
		if (reader.TryReadProperty<string>("Expression", out var propValue23))
		{
			body.Expression = propValue23;
		}
		if (reader.TryReadProperty<string>("FormatString", out var propValue24))
		{
			body.FormatString = propValue24;
		}
		if (reader.TryReadProperty<bool>("IsAvailableInMDX", out var propValue25))
		{
			body.IsAvailableInMDX = propValue25;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue26))
		{
			body.ModifiedTime = propValue26;
		}
		if (reader.TryReadProperty<DateTime>("StructureModifiedTime", out var propValue27))
		{
			body.StructureModifiedTime = propValue27;
		}
		if (reader.TryReadProperty<DateTime>("RefreshedTime", out var propValue28))
		{
			body.RefreshedTime = propValue28;
		}
		if (reader.TryReadProperty<bool>("KeepUniqueRows", out var propValue29))
		{
			body.KeepUniqueRows = propValue29;
		}
		if (reader.TryReadProperty<int>("DisplayOrdinal", out var propValue30))
		{
			body.DisplayOrdinal = propValue30;
		}
		if (reader.TryReadProperty<string>("ErrorMessage", out var propValue31))
		{
			body.ErrorMessage = propValue31;
		}
		if (reader.TryReadProperty<string>("SourceProviderType", out var propValue32))
		{
			body.SourceProviderType = propValue32;
		}
		if (reader.TryReadProperty<string>("DisplayFolder", out var propValue33))
		{
			body.DisplayFolder = propValue33;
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
				PerspectiveColumn obj = pt.PerspectiveColumns.Find(objectName);
				if (obj != null)
				{
					yield return obj;
				}
			}
		}
	}
}
