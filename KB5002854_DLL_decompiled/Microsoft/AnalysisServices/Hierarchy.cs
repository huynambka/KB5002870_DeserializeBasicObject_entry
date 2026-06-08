using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("DDF80B10-1300-436a-ACC8-E8EFF1AB8CB1")]
public sealed class Hierarchy : NamedComponent, ICloneable
{
	private string displayFolder;

	private TranslationCollection translations;

	private string allMemberName;

	private TranslationCollection allMemberTranslations;

	private bool memberNamesUnique;

	private MemberKeysUnique memberKeysUnique;

	private bool allowDuplicateNames = true;

	private LevelCollection levels;

	private HierarchyVisualizationProperties visualizationProperties;

	private ProcessingState processingState;

	private HierarchyStructureType structureType;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Hierarchy_DisplayFolder")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DisplayFolderConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		set
		{
			displayFolder = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => translations;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Hierarchy_AllMemberName")]
	[XmlElement(IsNullable = false)]
	public string AllMemberName
	{
		get
		{
			return allMemberName;
		}
		set
		{
			allMemberName = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("AllMemberTranslation")]
	[XmlArray]
	public TranslationCollection AllMemberTranslations => allMemberTranslations;

	[DefaultValue(false)]
	[LocalizedDescription("PropertyDescription_Hierarchy_MemberNamesUnique")]
	public bool MemberNamesUnique
	{
		get
		{
			return memberNamesUnique;
		}
		set
		{
			memberNamesUnique = value;
		}
	}

	[DefaultValue(MemberKeysUnique.NotUnique)]
	[LocalizedDescription("PropertyDescription_Hierarchy_MemberKeysUnique")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine/2")]
	public MemberKeysUnique MemberKeysUnique
	{
		get
		{
			return memberKeysUnique;
		}
		set
		{
			memberKeysUnique = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedDescription("PropertyDescription_Hierarchy_AllowDuplicateNames")]
	public bool AllowDuplicateNames
	{
		get
		{
			return allowDuplicateNames;
		}
		set
		{
			allowDuplicateNames = value;
		}
	}

	[DefaultValue(ProcessingState.Unprocessed)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Hierarchy_ProcessingState")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public ProcessingState ProcessingState
	{
		get
		{
			return processingState;
		}
		set
		{
			processingState = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public LevelCollection Levels => levels;

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public HierarchyVisualizationProperties VisualizationProperties
	{
		get
		{
			return visualizationProperties;
		}
		set
		{
			visualizationProperties = value;
		}
	}

	[DefaultValue(HierarchyStructureType.Unknown)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Hierarchy_StructureType")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public HierarchyStructureType StructureType
	{
		get
		{
			return structureType;
		}
		set
		{
			structureType = value;
		}
	}

	internal bool IsNatural
	{
		get
		{
			int count = ((ModelComponentCollection)levels).Count;
			if (count >= 2)
			{
				DimensionAttribute dimensionAttribute = levels[0].SourceAttributeOrNull;
				DimensionAttribute dimensionAttribute2 = null;
				for (int i = 1; i < count; i++)
				{
					dimensionAttribute2 = levels[i].SourceAttributeOrNull;
					if (dimensionAttribute == null || !DimensionAttribute.PathExists(dimensionAttribute2, dimensionAttribute, new Hashtable()))
					{
						return false;
					}
					dimensionAttribute = dimensionAttribute2;
				}
			}
			return true;
		}
	}

	internal Dimension ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			return (Dimension)(object)parent;
		}
	}

	internal Dimension ParentOrNull => (Dimension)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Dimension Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentDatabaseOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Database)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase => ParentDatabaseOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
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
			parent = parent.Parent;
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

	private void Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)this);
		allMemberTranslations = new TranslationCollection((ModelComponent)(object)this);
		levels = new LevelCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Hierarchy());
	}

	public Hierarchy()
	{
		Initialize();
	}

	public Hierarchy(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
		Initialize();
	}

	public Hierarchy(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public Hierarchy CopyTo(Hierarchy obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		obj.DisplayFolder = DisplayFolder;
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		obj.AllMemberName = AllMemberName;
		((ModelComponentCollection)AllMemberTranslations).CopyTo((ModelComponentCollection)(object)obj.AllMemberTranslations);
		obj.MemberNamesUnique = MemberNamesUnique;
		obj.MemberKeysUnique = MemberKeysUnique;
		obj.AllowDuplicateNames = AllowDuplicateNames;
		obj.VisualizationProperties = HierarchyVisualizationProperties.CopyTo(VisualizationProperties, obj.VisualizationProperties);
		obj.ProcessingState = ProcessingState;
		obj.StructureType = StructureType;
		((ModelComponentCollection)Levels).CopyTo((ModelComponentCollection)(object)obj.Levels);
		return obj;
	}

	public Hierarchy Clone()
	{
		return CopyTo(new Hierarchy());
	}

	internal void UpdateDependents(int index)
	{
		IContainer container = ((Component)this).Container;
		if (container != null)
		{
			((ModelComponent)this).AddToContainer(container);
		}
		Dimension parent = Parent;
		if (parent == null)
		{
			return;
		}
		Database parentOrNull = parent.ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		string iD2 = ((NamedComponent)parent).ID;
		foreach (Cube item in (ModelComponentCollection)parentOrNull.Cubes)
		{
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (Utils.AreIDsEqual(item2.DimensionID, iD2))
				{
					CubeHierarchyCollection hierarchies = item2.Hierarchies;
					if (hierarchies.Contains(iD))
					{
						hierarchies.Move(iD, Math.Min(index, ((ModelComponentCollection)hierarchies).Count));
					}
					else
					{
						hierarchies.Insert(Math.Min(index, ((ModelComponentCollection)hierarchies).Count), iD);
					}
				}
			}
		}
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dimension parent = Parent;
		if (parent != null && (int)((MajorObject)parent).InternalState == 0)
		{
			UpdateDependents(index);
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		if (!cleanUp)
		{
			return;
		}
		Dimension parent = Parent;
		if (parent == null)
		{
			return;
		}
		Database parentOrNull = parent.ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (Cube item in (ModelComponentCollection)parentOrNull.Cubes)
		{
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (item2.DimensionOrNull == parent)
				{
					CubeHierarchyCollection hierarchies = item2.Hierarchies;
					if (hierarchies.Contains(iD))
					{
						hierarchies.Remove(iD, cleanUp: true);
					}
				}
			}
		}
	}

	protected internal override void AfterMove(int fromIndex, int toIndex)
	{
		Dimension parent = Parent;
		Database parentDatabase = ParentDatabase;
		if (parent == null || parentDatabase == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		string iD2 = ((NamedComponent)parent).ID;
		foreach (Cube item in (ModelComponentCollection)parentDatabase.Cubes)
		{
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (item2.DimensionID == iD2)
				{
					item2.Hierarchies.Move(iD, toIndex);
				}
			}
		}
	}

	internal override bool IsCompatible(ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).IsCompatible(modelType, compatibilityLevel, ref error))
		{
			return false;
		}
		foreach (Level item in (ModelComponentCollection)Levels)
		{
			if (!((ModelComponent)item).IsCompatible(modelType, compatibilityLevel, ref error))
			{
				return false;
			}
		}
		error = null;
		return true;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		Hashtable hashtable = new Hashtable();
		LevelCollection levelCollection = Levels;
		int count2 = ((ModelComponentCollection)levelCollection).Count;
		bool flag = false;
		for (int i = 0; i < count2; i++)
		{
			Level level = levelCollection[i];
			((ModelComponent)level).Validate(errors, includeDetailedErrors, serverEdition);
			DimensionAttribute sourceAttributeOrNull = level.SourceAttributeOrNull;
			if (sourceAttributeOrNull != null)
			{
				ArrayList arrayList = (ArrayList)hashtable[sourceAttributeOrNull];
				if (arrayList == null)
				{
					arrayList = (ArrayList)(hashtable[sourceAttributeOrNull] = new ArrayList());
				}
				arrayList.Add(level);
				if (sourceAttributeOrNull.Usage == AttributeUsage.Parent)
				{
					errors.Add((IModelComponent)(object)level, ValidationSR.Hierarchy_LevelBasedOnAttributeMarkedAsParentMustNotBeInHierarchy);
				}
				if (sourceAttributeOrNull.IsAggregatable)
				{
					flag = true;
				}
				else if (flag)
				{
					errors.Add((IModelComponent)(object)level, ValidationSR.Hierarchy_NoneAggregatableLevelCantHaveLevelsAboveIt);
				}
			}
		}
		foreach (DictionaryEntry item in hashtable)
		{
			ArrayList arrayList3 = (ArrayList)item.Value;
			int count3 = arrayList3.Count;
			if (count3 <= 1)
			{
				continue;
			}
			DimensionAttribute dimensionAttribute = (DimensionAttribute)item.Key;
			string localizedList = Utils.GetLocalizedList(arrayList3);
			foreach (Level item2 in arrayList3)
			{
				errors.Add((IModelComponent)(object)item2, ValidationSR.Hierarchy_ManyLevelsReuseTheSameAttribute(localizedList, ((NamedComponent)dimensionAttribute).Name));
			}
		}
		return count == errors.Count;
	}

	internal void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults, out TriStateBool isNatural)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		isNatural = TriStateBool.Undefined;
		if ((flags & 4) == 0)
		{
			return;
		}
		if ((dismissedRules == null || !dismissedRules.Contains(ValidationRule.HierarchyIsUnNatural)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.HierarchyIsUnNatural, new string[0])))
		{
			if (IsNatural)
			{
				isNatural = TriStateBool.True;
			}
			else
			{
				isNatural = TriStateBool.False;
				results.Add((ModelComponent)(object)this, ValidationRule.HierarchyIsUnNatural, new string[0]);
			}
		}
		if (((ModelComponentCollection)levels).Count < 2 || (dismissedRules != null && dismissedRules.Contains(ValidationRule.LevelHasFewerMembersThanUpperLevel)))
		{
			return;
		}
		DimensionAttribute dimensionAttribute = levels[0].SourceAttributeOrNull;
		int i = 1;
		for (int count = ((ModelComponentCollection)levels).Count; i < count; i++)
		{
			Level level = levels[i];
			DimensionAttribute sourceAttributeOrNull = level.SourceAttributeOrNull;
			if (sourceAttributeOrNull != null && dimensionAttribute != null && sourceAttributeOrNull.EstimatedCount > 0 && sourceAttributeOrNull.EstimatedCount < dimensionAttribute.EstimatedCount)
			{
				results.AddIfAllowed((ModelComponent)(object)level, ValidationRule.LevelHasFewerMembersThanUpperLevel, (DismissedValidationRuleCollection)null, dismissedResults, new string[0]);
			}
			dimensionAttribute = sourceAttributeOrNull;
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
