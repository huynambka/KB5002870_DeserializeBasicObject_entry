using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.DimensionDesigner,Microsoft.AnalysisServices.Design", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("1E3D786D-BE27-4c3b-B139-49A43155C9C7")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Dimension : ProcessableMajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private class BfsNode
	{
		internal BfsNode parent;

		internal BfsNode next;

		internal AttributeRelationship relationship;

		internal DimensionAttribute attribute;

		internal BfsNode(BfsNode parent, BfsNode next, AttributeRelationship relationship, DimensionAttribute attribute)
		{
			this.parent = parent;
			this.next = next;
			this.relationship = relationship;
			this.attribute = attribute;
		}

		internal bool CheckLoop(AttributeRelationship attributeRelationship, DimensionAttribute relatedAttribute, Dictionary<AttributeRelationship, bool> loops, Dictionary<DimensionAttribute, bool> attributesInLoops)
		{
			bool flag = false;
			for (BfsNode bfsNode = this; bfsNode != null; bfsNode = bfsNode.parent)
			{
				if (bfsNode.attribute == relatedAttribute)
				{
					flag = true;
				}
			}
			if (flag)
			{
				loops.Add(attributeRelationship, value: true);
				for (BfsNode bfsNode2 = this; bfsNode2 != null; bfsNode2 = bfsNode2.parent)
				{
					if (!attributesInLoops.ContainsKey(bfsNode2.attribute))
					{
						attributesInLoops.Add(bfsNode2.attribute, value: true);
					}
					if (bfsNode2.attribute == relatedAttribute)
					{
						break;
					}
					loops.Add(bfsNode2.relationship, value: true);
				}
			}
			return flag;
		}
	}

	Database IMajorObject.ParentDatabase => ParentOrNull;

	Server IMajorObject.ParentServer => ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(Dimension);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<DimensionID>" + ((NamedComponent)this).ID + "</DimensionID>";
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
					objectReference.DimensionID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(Dimension);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private DimensionBody Body => (DimensionBody)(object)((MajorObject)this).Body;

	[Browsable(false)]
	[XmlIgnore]
	public DimensionAttribute KeyAttribute
	{
		get
		{
			DimensionAttributeCollection attributes = Attributes;
			int i = 0;
			for (int count = ((ModelComponentCollection)attributes).Count; i < count; i++)
			{
				if (attributes[i].Usage == AttributeUsage.Key)
				{
					return attributes[i];
				}
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public bool IsParentChild
	{
		get
		{
			DimensionAttribute keyAttribute = KeyAttribute;
			if (keyAttribute == null)
			{
				return false;
			}
			foreach (AttributeRelationship item in (ModelComponentCollection)keyAttribute.AttributeRelationships)
			{
				DimensionAttribute attributeOrNull = item.AttributeOrNull;
				if (attributeOrNull != null && attributeOrNull.Usage == AttributeUsage.Parent)
				{
					return true;
				}
			}
			return false;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public bool IsLinked => Source is DimensionBinding;

	[Editor("Microsoft.AnalysisServices.Design.DimensionSourcePropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_Source")]
	[MergableProperty(false)]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DimensionSourceTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public Binding Source
	{
		get
		{
			return Body.source;
		}
		set
		{
			Body.source = Binding.ChangeValue(this, Body.source, value);
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_MiningModelID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string MiningModelID
	{
		get
		{
			return Body.miningModelID;
		}
		set
		{
			Body.miningModelID = Utils.Trim(value);
		}
	}

	[DefaultValue(DimensionType.Regular)]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_Dimension_Type")]
	public DimensionType Type
	{
		get
		{
			return Body.type;
		}
		set
		{
			Body.type = value;
		}
	}

	[DefaultValue(UnknownMemberBehavior.None)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_UnknownMember")]
	public UnknownMemberBehavior UnknownMember
	{
		get
		{
			return Body.unknownMember;
		}
		set
		{
			Body.unknownMember = value;
		}
	}

	[DefaultValue(null)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_ErrorConfiguration")]
	[XmlElement(IsNullable = false)]
	public ErrorConfiguration ErrorConfiguration
	{
		get
		{
			return Body.errorConfiguration;
		}
		set
		{
			Body.errorConfiguration = Utils.ChangeValue((MajorObject)(object)this, Body.errorConfiguration, value);
		}
	}

	[DefaultValue(DimensionStorageMode.Molap)]
	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_Dimension_StorageMode")]
	[RefreshProperties(RefreshProperties.All)]
	public DimensionStorageMode StorageMode
	{
		get
		{
			return Body.storageMode;
		}
		set
		{
			Body.storageMode = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_CurrentStorageMode")]
	[ReadOnly(true)]
	public DimensionStorageMode CurrentStorageMode
	{
		get
		{
			return Body.currentStorageMode;
		}
		set
		{
			Body.currentStorageMode = value;
		}
	}

	[DefaultValue(false)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_WriteEnabled")]
	public bool WriteEnabled
	{
		get
		{
			return Body.writeEnabled;
		}
		set
		{
			Body.writeEnabled = value;
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_ProcessingPriority")]
	public int ProcessingPriority
	{
		get
		{
			return Body.processingPriority;
		}
		set
		{
			Body.processingPriority = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public DimensionPermissionCollection DimensionPermissions => Body.dimensionPermissions;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_DependsOnDimensionID")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DependsOnDimensionTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string DependsOnDimensionID
	{
		get
		{
			return Body.dependsOnDimensionID;
		}
		set
		{
			Body.dependsOnDimensionID = Utils.Trim(value);
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_Language")]
	[TypeConverter("Microsoft.AnalysisServices.Design.LanguageIdTypeConverter, Microsoft.AnalysisServices.Design")]
	public int Language
	{
		get
		{
			return Body.language;
		}
		set
		{
			Body.language = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.CollationPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_Dimension_Collation")]
	[TypeConverter("Microsoft.AnalysisServices.Design.CollationTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Collation
	{
		get
		{
			return Body.collation;
		}
		set
		{
			Body.collation = Utils.Trim(value);
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_UnknownMemberName")]
	[XmlElement(IsNullable = false)]
	public string UnknownMemberName
	{
		get
		{
			return Body.unknownMemberName;
		}
		set
		{
			Body.unknownMemberName = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("UnknownMemberTranslation")]
	[XmlArray]
	public TranslationCollection UnknownMemberTranslations => Body.unknownMemberTranslations;

	[DefaultValue(ProcessingMode.Regular)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_ProcessingMode")]
	public ProcessingMode ProcessingMode
	{
		get
		{
			return Body.processingMode;
		}
		set
		{
			Body.processingMode = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => Body.translations;

	[Browsable(false)]
	[XmlArrayItem("Attribute")]
	[XmlArray]
	public DimensionAttributeCollection Attributes => Body.attributes;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_AttributeAllMemberName")]
	[XmlElement(IsNullable = false)]
	public string AttributeAllMemberName
	{
		get
		{
			return Body.attributeAllMemberName;
		}
		set
		{
			Body.attributeAllMemberName = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[XmlArrayItem("AttributeAllMemberTranslation")]
	[XmlArray]
	public TranslationCollection AttributeAllMemberTranslations => Body.attributeAllMemberTranslations;

	[Browsable(false)]
	[XmlArray]
	public HierarchyCollection Hierarchies => Body.hierarchies;

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.ProactiveCachingTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_Dimension_ProactiveCaching")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.ProactiveCachingTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public ProactiveCaching ProactiveCaching
	{
		get
		{
			return Body.proactiveCaching;
		}
		set
		{
			Body.proactiveCaching = ProactiveCaching.ChangeValue((ModelComponent)(object)this, Body.proactiveCaching, value);
		}
	}

	[DefaultValue(MdxMissingMemberMode.Default)]
	[LocalizedDescription("PropertyDescription_Dimension_MdxMissingMemberMode")]
	public MdxMissingMemberMode MdxMissingMemberMode
	{
		get
		{
			return Body.mdxMissingMemberMode;
		}
		set
		{
			Body.mdxMissingMemberMode = value;
		}
	}

	[DefaultValue(ProcessingGroup.ByAttribute)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_ProcessingGroup")]
	public ProcessingGroup ProcessingGroup
	{
		get
		{
			return Body.processingGroup;
		}
		set
		{
			Body.processingGroup = value;
		}
	}

	[DefaultValue(ProcessingRecommendation.None)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_ProcessingRecommendation")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200")]
	public ProcessingRecommendation ProcessingRecommendation
	{
		get
		{
			return Body.processingRecommendation;
		}
		set
		{
			Body.processingRecommendation = value;
		}
	}

	[DefaultValue(1050)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_StringStoresCompatibilityLevel")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public int StringStoresCompatibilityLevel
	{
		get
		{
			return Body.stringStoresCompatibilityLevel;
		}
		set
		{
			Body.stringStoresCompatibilityLevel = value;
		}
	}

	[DefaultValue(1050)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_CurrentStringStoresCompatibilityLevel")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public int CurrentStringStoresCompatibilityLevel
	{
		get
		{
			return Body.currentStringStoresCompatibilityLevel;
		}
		set
		{
			Body.currentStringStoresCompatibilityLevel = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Dimension_ProcessingState")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public ProcessingState ProcessingState
	{
		get
		{
			return Body.processingState;
		}
		set
		{
			Body.processingState = value;
		}
	}

	[Browsable(false)]
	[XmlArray(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	public RelationshipCollection Relationships => Body.relationships;

	[Browsable(false)]
	[XmlIgnore]
	public DataSource DataSource => BindingResolver.GetDataSource(ParentOrNull, Source, followReferences: true);

	[Browsable(false)]
	[XmlIgnore]
	public DataSourceView DataSourceView => BindingResolver.GetDataSourceView(ParentOrNull, Source, followReferences: true);

	[Browsable(false)]
	[XmlIgnore]
	internal DataSet SourceSchema => DataSourceView?.Schema;

	[Browsable(false)]
	[XmlIgnore]
	internal Dimension SourceDimension => BindingResolver.GetDimension(ParentOrNull, Source);

	internal Cube SourceCube => BindingResolver.GetCube(this, Source);

	[Browsable(false)]
	[XmlIgnore]
	public MiningModel MiningModel
	{
		get
		{
			if (MiningModelID != null)
			{
				return MiningModelOrException;
			}
			return null;
		}
	}

	internal MiningModel MiningModelOrException
	{
		get
		{
			string miningModelID = MiningModelID;
			MiningModel miningModel = null;
			if (miningModelID == null)
			{
				throw Utils.CreateItemNotFoundException(miningModelID, "ID", typeof(MiningModel).Name);
			}
			foreach (MiningStructure item in (ModelComponentCollection)ParentOrException.MiningStructures)
			{
				miningModel = item.MiningModels.Find(miningModelID);
				if (miningModel != null)
				{
					return miningModel;
				}
			}
			throw Utils.CreateItemNotFoundException(miningModelID, "ID", typeof(MiningModel).Name);
		}
	}

	internal MiningModel MiningModelOrNull
	{
		get
		{
			Database parentOrNull = ParentOrNull;
			string miningModelID = MiningModelID;
			MiningModel miningModel = null;
			if (miningModelID == null || parentOrNull == null)
			{
				return null;
			}
			foreach (MiningStructure item in (ModelComponentCollection)parentOrNull.MiningStructures)
			{
				miningModel = item.MiningModels.Find(miningModelID);
				if (miningModel != null)
				{
					return miningModel;
				}
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Dimension DependsOnDimension
	{
		get
		{
			if (DependsOnDimensionID != null)
			{
				return DependsOnDimensionOrException;
			}
			return null;
		}
	}

	internal Dimension DependsOnDimensionOrException => ParentOrException.Dimensions[DependsOnDimensionID];

	internal Dimension DependsOnDimensionOrNull => ParentOrNull?.Dimensions.Find(DependsOnDimensionID);

	internal bool HasRolapSettings
	{
		get
		{
			if (StorageMode == DimensionStorageMode.Rolap)
			{
				return true;
			}
			ProactiveCaching proactiveCaching = ProactiveCaching;
			if (proactiveCaching != null && proactiveCaching.Enabled)
			{
				return proactiveCaching.OnlineMode == ProactiveCachingOnlineMode.Immediate;
			}
			return false;
		}
	}

	private bool HasPollingQueryWithNoProcessingQuery
	{
		get
		{
			ProactiveCaching proactiveCaching = ProactiveCaching;
			if (proactiveCaching != null && proactiveCaching.Enabled)
			{
				return proactiveCaching.HasPollingQueryWithNoProcessingQuery;
			}
			return false;
		}
	}

	private bool AllAttributesAreFlexible
	{
		get
		{
			foreach (DimensionAttribute item in (ModelComponentCollection)Attributes)
			{
				foreach (AttributeRelationship item2 in (ModelComponentCollection)item.AttributeRelationships)
				{
					if (item2.RelationshipType == RelationshipType.Rigid)
					{
						return false;
					}
				}
			}
			return true;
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
		writer.WriteElementString("DimensionID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new DimensionBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj || ParentServerOrNull == obj)
		{
			return true;
		}
		if (Parent != obj.ParentDatabase)
		{
			return false;
		}
		Database parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return false;
		}
		if (obj is DataSource)
		{
			if (BindingResolver.GetDataSource(parentOrNull, Source, followReferences: false) == obj)
			{
				return true;
			}
		}
		else if (obj is DataSourceView)
		{
			if (BindingResolver.GetDataSourceView(parentOrNull, Source, followReferences: false) == obj)
			{
				return true;
			}
		}
		else if (obj is Dimension)
		{
			if (DependsOnDimensionOrNull == obj)
			{
				return true;
			}
		}
		else if (obj is MiningModel)
		{
			if (MiningModelOrNull == obj)
			{
				return true;
			}
		}
		else if (obj is MiningStructure)
		{
			MiningModel miningModelOrNull = MiningModelOrNull;
			if (miningModelOrNull != null && miningModelOrNull.Parent == obj)
			{
				return true;
			}
		}
		else if (obj is Role)
		{
			foreach (DimensionPermission item in (ModelComponentCollection)DimensionPermissions)
			{
				if (item.RoleOrNull == obj)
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
		((MajorObject)this).body = (MajorObjectBody)(object)new DimensionBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Dimension());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Dimension();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Dimension dimension))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((ProcessableMajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			Binding source = Source;
			ProactiveCaching proactiveCaching = ProactiveCaching;
			dimension.Source = source?.Clone();
			dimension.MiningModelID = MiningModelID;
			dimension.Type = Type;
			dimension.UnknownMember = UnknownMember;
			dimension.StorageMode = StorageMode;
			dimension.CurrentStorageMode = CurrentStorageMode;
			dimension.ErrorConfiguration = ((ErrorConfiguration == null) ? null : ErrorConfiguration.Clone());
			dimension.WriteEnabled = WriteEnabled;
			dimension.ProcessingPriority = ProcessingPriority;
			((MajorObjectCollection)DimensionPermissions).CopyTo((MajorObjectCollection)(object)dimension.DimensionPermissions, forceBodyLoading);
			dimension.DependsOnDimensionID = DependsOnDimensionID;
			dimension.Language = Language;
			dimension.Collation = Collation;
			dimension.UnknownMemberName = UnknownMemberName;
			((ModelComponentCollection)UnknownMemberTranslations).CopyTo((ModelComponentCollection)(object)dimension.UnknownMemberTranslations);
			dimension.ProcessingMode = ProcessingMode;
			((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)dimension.Translations);
			((ModelComponentCollection)Attributes).CopyTo((ModelComponentCollection)(object)dimension.Attributes);
			dimension.AttributeAllMemberName = AttributeAllMemberName;
			((ModelComponentCollection)AttributeAllMemberTranslations).CopyTo((ModelComponentCollection)(object)dimension.AttributeAllMemberTranslations);
			((ModelComponentCollection)Hierarchies).CopyTo((ModelComponentCollection)(object)dimension.Hierarchies);
			dimension.ProactiveCaching = proactiveCaching?.Clone();
			dimension.MdxMissingMemberMode = MdxMissingMemberMode;
			dimension.ProcessingGroup = ProcessingGroup;
			dimension.ProcessingRecommendation = ProcessingRecommendation;
			dimension.StringStoresCompatibilityLevel = StringStoresCompatibilityLevel;
			dimension.CurrentStringStoresCompatibilityLevel = CurrentStringStoresCompatibilityLevel;
			((ModelComponentCollection)Relationships).CopyTo((ModelComponentCollection)(object)dimension.Relationships);
			dimension.ProcessingState = ProcessingState;
		}
	}

	public Dimension()
	{
	}

	public Dimension(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public Dimension(string name, string id)
		: base(name, id)
	{
	}

	public Dimension Clone()
	{
		return CopyTo(new Dimension());
	}

	public Dimension CopyTo(Dimension obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public override bool CanProcess(ProcessType processType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if ((int)processType != 5 && (int)processType != 0 && (int)processType != 1 && (int)processType != 2 && (int)processType != 3 && (int)processType != 4 && (int)processType != 6)
		{
			return (int)processType == 11;
		}
		return true;
	}

	internal void UpdateDependents()
	{
		Database parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		foreach (Cube item in (ModelComponentCollection)parentOrNull.Cubes)
		{
			if (!((MajorObject)item).IsLoaded)
			{
				continue;
			}
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (item2.DimensionOrNull == this)
				{
					item2.UpdateDependents();
				}
			}
		}
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((MajorObject)this).InternalState == 0)
		{
			UpdateDependents();
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		((ModelComponent)this).BeforeRemove(cleanUp);
		if (!cleanUp)
		{
			return;
		}
		Database parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (Dimension item in (ModelComponentCollection)parentOrNull.Dimensions)
		{
			if (item != this && Utils.AreIDsEqual(item.DependsOnDimensionID, iD))
			{
				item.DependsOnDimensionID = null;
			}
		}
		foreach (Cube item2 in (ModelComponentCollection)parentOrNull.Cubes)
		{
			StringCollection stringCollection = new StringCollection();
			CubeDimensionCollection dimensions = item2.Dimensions;
			foreach (CubeDimension item3 in (ModelComponentCollection)dimensions)
			{
				if (item3.DimensionOrNull == this)
				{
					stringCollection.Add(((NamedComponent)item3).ID);
				}
			}
			int i = 0;
			for (int count = stringCollection.Count; i < count; i++)
			{
				dimensions.Remove(stringCollection[i]);
			}
		}
	}

	internal override void RefreshMajorChildren(RefreshType type)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (DimensionPermission item in (ModelComponentCollection)DimensionPermissions)
		{
			((MajorObject)item).Refresh(true, type);
		}
	}

	private void GetAttributesRelatedWithTheKey(Hashtable hashtable, DimensionAttribute startAttribute)
	{
		hashtable.Add(startAttribute, null);
		foreach (AttributeRelationship item in (ModelComponentCollection)startAttribute.AttributeRelationships)
		{
			DimensionAttribute attributeOrNull = item.AttributeOrNull;
			if (attributeOrNull != null && !hashtable.Contains(attributeOrNull))
			{
				GetAttributesRelatedWithTheKey(hashtable, attributeOrNull);
			}
		}
	}

	internal override bool IsCompatible(ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!((MajorObject)this).IsBodyLoadable())
		{
			error = null;
			return true;
		}
		foreach (DimensionAttribute item in (ModelComponentCollection)Body.attributes)
		{
			if (!((ModelComponent)item).IsCompatible(modelType, compatibilityLevel, ref error))
			{
				return false;
			}
		}
		foreach (Hierarchy item2 in (ModelComponentCollection)Body.hierarchies)
		{
			if (!((ModelComponent)item2).IsCompatible(modelType, compatibilityLevel, ref error))
			{
				return false;
			}
		}
		error = null;
		return true;
	}

	public void Rename(string name, FixUpExpressions fixupExpressions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Server.SendRenameTable(this, name, fixupExpressions);
	}

	public void RenameScriptMeasure(string measureName, string name, FixUpExpressions fixupExpressions)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Server.SendRenameScriptMeasure(this, measureName, name, fixupExpressions);
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return Validate(errors, includeDetailedErrors, validateBindings: true, serverEdition);
	}

	public bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, bool validateBindings, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Expected O, but got Unknown
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Expected O, but got Unknown
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		bool flag = false;
		DimensionAttributeCollection attributes = Attributes;
		if (Utils.IsStandardEdition(serverEdition))
		{
			if (IsLinked)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_LinkedMeasureNotAllow);
			}
			if (((ModelComponentCollection)Translations).Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
			}
			if (WriteEnabled)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_WritebackNotAllow);
			}
		}
		if (!Utils.IsEnterpriseEdition(serverEdition) && ProactiveCaching != null && ProactiveCaching.Enabled)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ProactiveCaching_CanNotEnable);
		}
		if (validateBindings)
		{
			Binding source = Source;
			if (source == null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.SourceIsMissing);
			}
			else if (source is DataSourceViewBinding)
			{
				((DataSourceViewBinding)source).Validate((ModelComponent)(object)this, AllowedBindingsHelper.DimensionSource, errors, DataSourceView, serverEdition);
			}
			else if (source is DimensionBinding)
			{
				((DimensionBinding)source).Validate((ModelComponent)(object)this, AllowedBindingsHelper.DimensionSource, errors, DataSource, SourceDimension, serverEdition);
			}
			else if (source is CubeDimensionBinding)
			{
				((CubeDimensionBinding)source).Validate((ModelComponent)(object)this, AllowedBindingsHelper.DimensionSource, ParentOrNull, errors, serverEdition);
			}
			else if (!(source is DsvTableBinding) && !(source is QueryBinding) && !(source is TimeBinding))
			{
				Type[] allowedBindingTypes = AllowedBindingsHelper.GetAllowedBindingTypes(this, AllowedBindingsHelper.DimensionSource);
				errors.Add((IModelComponent)(object)this, ValidationSR.BindingProperty_InvalidType(AllowedBindingsHelper.DimensionSource, source.GetType().Name, Utils.GetLocalizedList(allowedBindingTypes)));
			}
		}
		if (DependsOnDimensionID != null && DependsOnDimensionOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_DependsOnDimensionIsUnknown(DependsOnDimensionID));
		}
		if (MiningModelID != null)
		{
			if (MiningModelOrNull == null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.MiningModel, MiningModelID, "MiningModelID"));
			}
			else
			{
				DimensionAttribute dimensionAttribute = attributes.Find("NODE_UNIQUE_NAME");
				DimensionAttribute dimensionAttribute2 = attributes.Find("PARENT_UNIQUE_NAME");
				DimensionAttribute dimensionAttribute3 = attributes.Find("ATTRIBUTE_NAME");
				bool flag2 = true;
				if (dimensionAttribute == null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_DM_DataMiningDimensionRequiresAnAttributeWithID("NODE_UNIQUE_NAME"));
					flag2 = false;
				}
				else if (dimensionAttribute.Usage != AttributeUsage.Key)
				{
					errors.Add((IModelComponent)(object)dimensionAttribute, ValidationSR.Dimension_DM_NodeUniqueNameAttributeIsNotKey);
				}
				if (dimensionAttribute2 == null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_DM_DataMiningDimensionRequiresAnAttributeWithID("PARENT_UNIQUE_NAME"));
					flag2 = false;
				}
				else if (dimensionAttribute2.Usage != AttributeUsage.Parent)
				{
					errors.Add((IModelComponent)(object)dimensionAttribute2, ValidationSR.Dimension_DM_ParentUniqueNameAttributeIsNotParent);
				}
				if (dimensionAttribute3 == null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_DM_DataMiningDimensionRequiresAnAttributeWithID("ATTRIBUTE_NAME"));
					flag2 = false;
				}
				if (flag2)
				{
					AttributeRelationshipCollection attributeRelationships = dimensionAttribute.AttributeRelationships;
					if (!attributeRelationships.Contains("PARENT_UNIQUE_NAME"))
					{
						errors.Add((IModelComponent)(object)dimensionAttribute2, ValidationSR.Dimension_DM_AttributeIsNotRelatedWithTheKey);
					}
					if (!attributeRelationships.Contains("ATTRIBUTE_NAME"))
					{
						errors.Add((IModelComponent)(object)dimensionAttribute3, ValidationSR.Dimension_DM_AttributeIsNotRelatedWithTheKey);
					}
				}
			}
		}
		if (((ModelComponentCollection)attributes).Count == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_NoAttributesDefined);
			return false;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		foreach (DimensionAttribute item in (ModelComponentCollection)attributes)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
			flag |= item.AttributeHierarchyEnabled;
			if (item.Usage == AttributeUsage.Key)
			{
				arrayList.Add(item);
			}
			if (item.Usage == AttributeUsage.Parent)
			{
				arrayList2.Add(item);
			}
		}
		if (arrayList.Count > 1)
		{
			string text = ValidationSR.Dimension_MultipleKeysDefined(Utils.GetLocalizedList(arrayList));
			errors.Add((IModelComponent)(object)this, text);
			if (includeDetailedErrors)
			{
				foreach (DimensionAttribute item2 in arrayList)
				{
					errors.Add((IModelComponent)(object)item2, text, (ErrorPriority)1);
				}
			}
			return false;
		}
		if (arrayList2.Count > 1)
		{
			string text2 = ValidationSR.Dimension_MultipleParentsDefined(Utils.GetLocalizedList(arrayList2));
			errors.Add((IModelComponent)(object)this, text2);
			if (includeDetailedErrors)
			{
				foreach (DimensionAttribute item3 in arrayList2)
				{
					errors.Add((IModelComponent)(object)item3, text2, (ErrorPriority)1);
				}
			}
			return false;
		}
		if (arrayList.Count == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_NoKeyAttributeDefined);
		}
		else
		{
			DimensionAttribute dimensionAttribute7 = (DimensionAttribute)arrayList[0];
			Hashtable hashtable = new Hashtable();
			GetAttributesRelatedWithTheKey(hashtable, dimensionAttribute7);
			if (hashtable.Count != ((ModelComponentCollection)attributes).Count)
			{
				foreach (DimensionAttribute item4 in (ModelComponentCollection)attributes)
				{
					if (!hashtable.Contains(item4))
					{
						errors.Add((IModelComponent)(object)item4, ValidationSR.Attribute_NotRelatedToTheKeyAttribute(((NamedComponent)dimensionAttribute7).Name));
					}
				}
			}
			hashtable.Clear();
			hashtable = null;
			if (arrayList2.Count > 0)
			{
				DimensionAttribute dimensionAttribute9 = (DimensionAttribute)arrayList2[0];
				if (dimensionAttribute9.KeyColumns.Count != dimensionAttribute7.KeyColumns.Count)
				{
					errors.Add((IModelComponent)(object)dimensionAttribute9, ValidationSR.Attribute_KeyColumnsOfParentAttributeDoNotCorrespondToOnesOfKeyAttribute(((NamedComponent)dimensionAttribute9).Name, ((NamedComponent)dimensionAttribute7).Name));
				}
				else
				{
					IEnumerator enumerator5 = ((IEnumerable)dimensionAttribute9.KeyColumns).GetEnumerator();
					IEnumerator enumerator6 = ((IEnumerable)dimensionAttribute7.KeyColumns).GetEnumerator();
					while (enumerator5.MoveNext() && enumerator6.MoveNext())
					{
						DataItem dataItem = (DataItem)enumerator5.Current;
						DataItem dataItem2 = (DataItem)enumerator6.Current;
						if (dataItem2.DataType != dataItem.DataType)
						{
							errors.Add((IModelComponent)(object)dimensionAttribute9, ValidationSR.Attribute_KeyColumnsOfParentAttributeDoNotCorrespondToOnesOfKeyAttribute(((NamedComponent)dimensionAttribute9).Name, ((NamedComponent)dimensionAttribute7).Name));
							break;
						}
					}
				}
				bool flag3 = false;
				foreach (AttributeRelationship item5 in (ModelComponentCollection)dimensionAttribute7.AttributeRelationships)
				{
					if (item5.AttributeOrNull == dimensionAttribute9)
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					errors.Add((IModelComponent)(object)dimensionAttribute9, ValidationSR.Attribute_ParentAttributeMustBeRelatedToTheKeyAttribute);
				}
			}
		}
		foreach (DimensionPermission item6 in (ModelComponentCollection)DimensionPermissions)
		{
			((ModelComponent)item6).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Translation item7 in (ModelComponentCollection)Translations)
		{
			Translation val = item7;
			((ModelComponent)val).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Translation item8 in (ModelComponentCollection)UnknownMemberTranslations)
		{
			Translation val2 = item8;
			((ModelComponent)val2).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (((ModelComponentCollection)Hierarchies).Count == 0)
		{
			if (!flag)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_NoHierarchiesDefined);
			}
		}
		else
		{
			foreach (Hierarchy item9 in (ModelComponentCollection)Hierarchies)
			{
				((ModelComponent)item9).Validate(errors, includeDetailedErrors, serverEdition);
			}
		}
		if (WriteEnabled)
		{
			if (Source is DataSourceViewBinding)
			{
				string tableName = null;
				foreach (DimensionAttribute item10 in (ModelComponentCollection)attributes)
				{
					if (!AreAttributeBindingsBasedOnDataTable(item10, ref tableName))
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_WritebackOnlyPossibleForStarSchemas);
						break;
					}
					if (item10.DiscretizationMethod != DiscretizationMethod.None)
					{
						errors.Add((IModelComponent)(object)item10, ValidationSR.Attribute_DiscretizationMethod_ShouldBeNoneForWriteEnabledDimensions);
					}
				}
			}
			else
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Dimension_WritebackRequiresDataSourceViewBinding);
			}
		}
		return count == errors.Count;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Validate(results, flags, serverEdition, dismissedRules, dismissedResults, out var _);
	}

	internal void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults, out bool isParentChildWithOutlineCalcs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		((MajorObject)this).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		DimensionAttribute dimensionAttribute = null;
		DimensionAttribute dimensionAttribute2 = null;
		DimensionAttributeCollection attributes = Attributes;
		bool flag = false;
		bool flag2 = false;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		bool[] array = new bool[Utils.AttributeTypeCategorySize];
		foreach (DimensionAttribute item in (ModelComponentCollection)attributes)
		{
			if (item.Usage == AttributeUsage.Parent)
			{
				dimensionAttribute2 = item;
				if (dimensionAttribute != null)
				{
					break;
				}
			}
			else if (item.Usage == AttributeUsage.Key)
			{
				dimensionAttribute = item;
				if (dimensionAttribute2 != null)
				{
					break;
				}
			}
		}
		foreach (DimensionAttribute item2 in (ModelComponentCollection)attributes)
		{
			item2.Validate(results, flags, serverEdition, dismissedRules, dismissedResults, dimensionAttribute, dimensionAttribute2);
			if (!item2.IsAggregatable)
			{
				arrayList2.Add(item2);
			}
			if (item2.UnaryOperatorColumn != null || item2.CustomRollupColumn != null || item2.CustomRollupPropertiesColumn != null)
			{
				flag = true;
			}
			array[(int)AttributeTypeCategory.GetDimensionType(item2.Type)] = true;
		}
		isParentChildWithOutlineCalcs = dimensionAttribute2 != null && flag;
		Dictionary<AttributeRelationship, bool> attributeRelationshipsFormingLoops = GetAttributeRelationshipsFormingLoops();
		if (attributeRelationshipsFormingLoops.Count > 0)
		{
			results.AddError((ModelComponent)(object)this, ValidationSR.Dimension_AttributesFormLoops);
			if ((flags & 2) != 0)
			{
				foreach (AttributeRelationship key in attributeRelationshipsFormingLoops.Keys)
				{
					results.AddError((ModelComponent)(object)key, ValidationSR.AttributeRelationship_CreatesLoops);
				}
			}
		}
		foreach (Hierarchy item3 in (ModelComponentCollection)Hierarchies)
		{
			item3.Validate(results, flags, serverEdition, dismissedRules, dismissedResults, out var isNatural);
			switch (isNatural)
			{
			case TriStateBool.True:
				flag2 = true;
				break;
			case TriStateBool.Undefined:
				arrayList.Add(item3);
				break;
			}
		}
		if ((flags & 4) != 0)
		{
			if (arrayList2.Count > 1)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DimensionHasMultipleNonAggregatableAttributes, dismissedRules, dismissedResults, new string[1] { Utils.GetLocalizedList(arrayList2) });
			}
			if (UnknownMember == UnknownMemberBehavior.Hidden)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DimensionHasUnknownMemberSetToHidden, dismissedRules, dismissedResults, new string[0]);
			}
			if (dimensionAttribute2 == null && ((ModelComponentCollection)Hierarchies).Count == 0 && ((ModelComponentCollection)attributes).Count > 1)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.Dimension_IsNotParentChildAndHasNoHierarchy, dismissedRules, dismissedResults, new string[0]);
			}
			if (flag && HasRolapSettings)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.Dimension_RolapWithUnaryOperatorsOrCustomRollups, dismissedRules, dismissedResults, new string[0]);
			}
			if (dimensionAttribute2 != null && dimensionAttribute != null && dimensionAttribute.EstimatedCount >= 500000)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.ParentChildDimensionWithLargeKey, dismissedRules, dismissedResults, new string[0]);
			}
			if (((ModelComponentCollection)attributes).Count >= 4 && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.DiamondShapeRelationships)))
			{
				CheckDiamondShapes(results, dismissedResults, attributeRelationshipsFormingLoops);
			}
			ErrorConfiguration errorConfiguration = ErrorConfiguration;
			if (errorConfiguration == null || (errorConfiguration != null && (int)errorConfiguration.KeyDuplicate == 0))
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DimensionIgnoresDuplicateKeys, dismissedRules, dismissedResults, new string[0]);
			}
			if ((dismissedRules == null || !dismissedRules.Contains(ValidationRule.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy, new string[0])))
			{
				bool flag3 = false;
				foreach (Hierarchy item4 in (ModelComponentCollection)Hierarchies)
				{
					foreach (Level item5 in (ModelComponentCollection)item4.Levels)
					{
						DimensionAttribute sourceAttributeOrNull = item5.SourceAttributeOrNull;
						if (sourceAttributeOrNull != null && sourceAttributeOrNull.AttributeHierarchyEnabled && sourceAttributeOrNull.AttributeHierarchyVisible)
						{
							flag3 = true;
							break;
						}
					}
					if (flag3)
					{
						break;
					}
				}
				if (flag3)
				{
					results.Add((ModelComponent)(object)this, ValidationRule.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy, new string[0]);
				}
			}
			if (HasPollingQueryWithNoProcessingQuery)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DimensionWithPollingQuery, dismissedRules, dismissedResults, new string[0]);
			}
			DimensionType type = Type;
			switch (type)
			{
			case DimensionType.Time:
			case DimensionType.Accounts:
				if (!array[(int)type])
				{
					results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DimensionTypeAccountOrTimeNeedsMatchingAttribute, dismissedRules, dismissedResults, new string[1] { type.ToString() });
				}
				break;
			default:
				if (!array[(int)type])
				{
					results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DimensionTypeNeedsMatchingAttribute, dismissedRules, dismissedResults, new string[1] { type.ToString() });
				}
				break;
			case DimensionType.Regular:
			case DimensionType.Quantitative:
				break;
			}
			int num = 0;
			for (int num2 = array.Length - 1; num2 >= 0; num2--)
			{
				if (num2 != 0 && array[num2])
				{
					num++;
				}
			}
			if (num > 1)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.AttributesTypesDontMatch, dismissedRules, dismissedResults, new string[0]);
			}
			if ((dismissedRules == null || !dismissedRules.Contains(ValidationRule.DimensionAndRelationshipTypes)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.DimensionAndRelationshipTypes, new string[0])) && AllAttributesAreFlexible)
			{
				if (!flag2)
				{
					foreach (Hierarchy item6 in arrayList)
					{
						if (item6.IsNatural)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					results.Add((ModelComponent)(object)this, ValidationRule.DimensionAndRelationshipTypes, new string[0]);
				}
			}
			if (ProcessingGroup == ProcessingGroup.ByTable)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DimensionProcessByTable, dismissedRules, dismissedResults, new string[0]);
			}
			if (IsLinked)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.LinkedDimensionWithOutlineCalculations, dismissedRules, dismissedResults, new string[0]);
			}
		}
		arrayList.Clear();
		arrayList = null;
		arrayList2.Clear();
		arrayList2 = null;
	}

	private bool IsDataItemBasedOnDataTable(DataItem dataItem, ref string tableName)
	{
		if (dataItem != null && dataItem.Source != null)
		{
			if (dataItem.Source is ColumnBinding columnBinding)
			{
				if (tableName == null)
				{
					tableName = columnBinding.TableID;
					return true;
				}
				return 0 == string.Compare(tableName, columnBinding.TableID, ignoreCase: true, CultureInfo.InvariantCulture);
			}
			return false;
		}
		return true;
	}

	private bool AreDataItemsBasedOnDataTable(DataItemCollection dataItems, ref string tableName)
	{
		int i = 0;
		for (int count = dataItems.Count; i < count; i++)
		{
			if (!IsDataItemBasedOnDataTable(dataItems[i], ref tableName))
			{
				return false;
			}
		}
		return true;
	}

	private bool AreAttributeBindingsBasedOnDataTable(DimensionAttribute attribute, ref string tableName)
	{
		if (AreDataItemsBasedOnDataTable(attribute.KeyColumns, ref tableName) && IsDataItemBasedOnDataTable(attribute.NameColumn, ref tableName) && IsDataItemBasedOnDataTable(attribute.UnaryOperatorColumn, ref tableName) && IsDataItemBasedOnDataTable(attribute.CustomRollupColumn, ref tableName) && IsDataItemBasedOnDataTable(attribute.CustomRollupPropertiesColumn, ref tableName))
		{
			foreach (AttributeTranslation item in (ModelComponentCollection)attribute.Translations)
			{
				if (!IsDataItemBasedOnDataTable(item.CaptionColumn, ref tableName))
				{
					return false;
				}
			}
			return true;
		}
		return false;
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
			if (!dependents.Contains(item) && item.DependsOnDimensionOrNull == this)
			{
				dependents.Add(item, this);
				((MajorObject)item).GetDependents(dependents);
			}
		}
		foreach (Cube item2 in (ModelComponentCollection)parentOrNull.Cubes)
		{
			if (dependents.Contains(item2))
			{
				continue;
			}
			foreach (CubeDimension item3 in (ModelComponentCollection)item2.Dimensions)
			{
				if (item3.DimensionOrNull == this)
				{
					dependents.Add(item2, this);
					((MajorObject)item2).GetDependents(dependents);
					break;
				}
			}
		}
		return dependents;
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		references = ((MajorObject)this).GetReferences(references, forMajorChildrenAlso);
		Database parentOrNull = ParentOrNull;
		Binding source = Source;
		MajorObject val = null;
		val = (MajorObject)(object)DependsOnDimensionOrNull;
		if (val != null)
		{
			references[val] = null;
		}
		val = (MajorObject)(object)MiningModelOrNull;
		if (val != null)
		{
			references[val] = null;
		}
		val = (MajorObject)(object)BindingResolver.GetDataSourceView(parentOrNull, source, followReferences: false);
		if (val != null)
		{
			references[val] = null;
		}
		val = (MajorObject)(object)BindingResolver.GetDataSource(parentOrNull, source, followReferences: false);
		if (val != null)
		{
			references[val] = null;
		}
		val = (MajorObject)(object)BindingResolver.GetDimension(parentOrNull, source);
		if (val != null)
		{
			references[val] = null;
		}
		if (forMajorChildrenAlso)
		{
			foreach (DimensionPermission item in (ModelComponentCollection)DimensionPermissions)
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

	protected internal override void GetDropDependents(Hashtable dependentsToAlter, Hashtable dependentsToDrop)
	{
		((MajorObject)this).GetDependents(dependentsToAlter);
	}

	private void CheckDiamondShapes(ValidationResultCollection results, DismissedValidationResultCollection dismissedResults, Dictionary<AttributeRelationship, bool> loops)
	{
		Hashtable incomingAttributesHashtable = GetIncomingAttributesHashtable();
		foreach (DictionaryEntry item in incomingAttributesHashtable)
		{
			DimensionAttribute dimensionAttribute = (DimensionAttribute)item.Key;
			DimensionAttribute[] array = (DimensionAttribute[])item.Value;
			if (array.Length == 1)
			{
				continue;
			}
			int num = array.Length;
			for (int i = 0; i < array.Length; i++)
			{
				AttributeRelationship attributeRelationship = array[i].AttributeRelationships[((NamedComponent)dimensionAttribute).ID];
				if (attributeRelationship.IsRedundant || loops.ContainsKey(attributeRelationship))
				{
					array[i] = null;
					num--;
				}
			}
			if (num <= 1)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] != null)
				{
					AttributeRelationship attributeRelationship2 = array[j].AttributeRelationships[((NamedComponent)dimensionAttribute).ID];
					if ((dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)attributeRelationship2, ValidationRule.DiamondShapeRelationships, new string[0])) && !HasHierarchyCoverage(array[j], dimensionAttribute))
					{
						results.Add((ModelComponent)(object)attributeRelationship2, ValidationRule.DiamondShapeRelationships, new string[0]);
					}
				}
			}
		}
		incomingAttributesHashtable.Clear();
		incomingAttributesHashtable = null;
	}

	private Hashtable GetIncomingAttributesHashtable()
	{
		DimensionAttributeCollection attributes = Attributes;
		Hashtable hashtable = new Hashtable(((ModelComponentCollection)attributes).Count);
		foreach (DimensionAttribute item in (ModelComponentCollection)attributes)
		{
			foreach (AttributeRelationship item2 in (ModelComponentCollection)item.AttributeRelationships)
			{
				DimensionAttribute attributeOrNull = item2.AttributeOrNull;
				if (attributeOrNull != null && attributeOrNull != item)
				{
					DimensionAttribute[] array = (DimensionAttribute[])hashtable[attributeOrNull];
					if (array == null)
					{
						hashtable.Add(attributeOrNull, new DimensionAttribute[1] { item });
						continue;
					}
					DimensionAttribute[] array2 = new DimensionAttribute[array.Length + 1];
					array2[0] = item;
					array.CopyTo(array2, 1);
					hashtable[attributeOrNull] = array2;
				}
			}
		}
		return hashtable;
	}

	private bool HasHierarchyCoverage(DimensionAttribute a1, DimensionAttribute a2)
	{
		string iD = ((NamedComponent)a1).ID;
		string iD2 = ((NamedComponent)a2).ID;
		foreach (Hierarchy item in (ModelComponentCollection)Hierarchies)
		{
			LevelCollection levels = item.Levels;
			int num = ((ModelComponentCollection)levels).Count - 1;
			while (num > 0 && !Utils.AreTrimmedIDsEqual(levels[num].SourceAttributeID, iD))
			{
				num--;
			}
			if (num > 0)
			{
				int num2 = num - 1;
				while (num2 >= 0 && !Utils.AreTrimmedIDsEqual(levels[num2].SourceAttributeID, iD2))
				{
					num2--;
				}
				if (num2 >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private Dictionary<AttributeRelationship, bool> GetAttributeRelationshipsFormingLoops()
	{
		Dictionary<AttributeRelationship, bool> dictionary = new Dictionary<AttributeRelationship, bool>();
		Dictionary<DimensionAttribute, bool> dictionary2 = new Dictionary<DimensionAttribute, bool>();
		foreach (DimensionAttribute item in (ModelComponentCollection)Attributes)
		{
			if (dictionary2.ContainsKey(item) || ((ModelComponentCollection)item.AttributeRelationships).Count == 0)
			{
				continue;
			}
			BfsNode bfsNode = new BfsNode(null, null, null, item);
			BfsNode bfsNode2 = bfsNode;
			do
			{
				foreach (AttributeRelationship item2 in (ModelComponentCollection)bfsNode.attribute.AttributeRelationships)
				{
					if (dictionary.ContainsKey(item2))
					{
						continue;
					}
					DimensionAttribute attributeOrNull = item2.AttributeOrNull;
					if (attributeOrNull != null)
					{
						if (bfsNode.CheckLoop(item2, attributeOrNull, dictionary, dictionary2))
						{
							bfsNode = bfsNode2;
							break;
						}
						bfsNode2.next = new BfsNode(bfsNode, null, item2, attributeOrNull);
						bfsNode2 = bfsNode2.next;
					}
				}
				bfsNode = bfsNode.next;
			}
			while (bfsNode != null);
		}
		return dictionary;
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

	internal override object GetErrorConfigurationValue(ErrorConfiguration errorConfiguration, object defaultValue)
	{
		return (string)errorConfiguration.parent.GetConfigurationValue("DimensionKeyErrorLogFiles", new string[1] { ((NamedComponent)errorConfiguration.parent).ID }, defaultValue);
	}

	internal override void SetErrorConfigurationValue(ErrorConfiguration errorConfiguration, string value)
	{
		errorConfiguration.parent.SetConfigurationValue("DimensionKeyErrorLogFiles", new string[1] { ((NamedComponent)errorConfiguration.parent).ID }, (object)value);
	}
}
