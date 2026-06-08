using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.MiningModelComponentDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Guid("AB0A80A1-D3FB-45f0-8D3A-37455E7BF4DB")]
[XmlRoot(ElementName = "MiningModel", Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class MiningModel : ProcessableMajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Database IMajorObject.ParentDatabase => ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(MiningModel);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<MiningModelID>" + ((NamedComponent)this).ID + "</MiningModelID>";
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
					objectReference.MiningModelID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(MiningModel);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<MiningModelID>" + ((NamedComponent)this).ID + "</MiningModelID>";
		}
	}

	IObjectReference IMajorObject.ObjectReference
	{
		get
		{
			IMajorObject parent = Parent;
			if (parent != null)
			{
				ObjectReference objectReference = parent.ObjectReference;
				if (objectReference != null)
				{
					objectReference.MiningModelID = ((NamedComponent)this).ID;
					return (IObjectReference)(object)objectReference;
				}
			}
			return null;
		}
	}

	private MiningModelBody Body => (MiningModelBody)(object)((MajorObject)this).Body;

	internal MiningModelColumn KeyColumn
	{
		get
		{
			foreach (MiningModelColumn item in (ModelComponentCollection)Columns)
			{
				if (item.IsKey)
				{
					return item;
				}
			}
			return null;
		}
	}

	[LocalizedCategory("PropertyCategory_Algorithm")]
	[LocalizedDescription("PropertyDescription_MiningModel_Algorithm")]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelAlgorithmTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Algorithm
	{
		get
		{
			return Body.algorithm;
		}
		set
		{
			Body.algorithm = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.MiningModelFlagsPropertyEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Algorithm")]
	[LocalizedDescription("PropertyDescription_MiningModel_AlgorithmParameters")]
	[MergableProperty(false)]
	[ReadOnly(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelParametersTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem(typeof(AlgorithmParameter), ElementName = "AlgorithmParameter")]
	public AlgorithmParameterCollection AlgorithmParameters => Body.parameters;

	[Browsable(false)]
	[XmlArrayItem(typeof(Translation), ElementName = "Translation")]
	public TranslationCollection Translations => Body.translations;

	[Browsable(false)]
	[XmlArrayItem(typeof(MiningModelColumn), ElementName = "Column")]
	public MiningModelColumnCollection Columns => Body.columns;

	[DefaultValue(false)]
	[LocalizedDescription("PropertyDescription_MiningModel_AllowDrillThrough")]
	public bool AllowDrillThrough
	{
		get
		{
			return Body.allowDrillThrough;
		}
		set
		{
			Body.allowDrillThrough = value;
		}
	}

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.FilterPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_MiningModel_Filter")]
	[TypeConverter(typeof(StringConverter))]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public string Filter
	{
		get
		{
			return Body.filter;
		}
		set
		{
			Body.filter = value;
		}
	}

	[LocalizedDescription("PropertyDescription_MiningModel_FoldingParameters")]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public FoldingParameters FoldingParameters
	{
		get
		{
			return Body.foldingParameters;
		}
		set
		{
			Body.foldingParameters = FoldingParameters.ChangeValue(this, Body.foldingParameters, value);
		}
	}

	[Browsable(false)]
	[XmlArray]
	public MiningModelPermissionCollection MiningModelPermissions => Body.permissions;

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MiningModel_Language")]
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
	[LocalizedDescription("PropertyDescription_MiningModel_Collation")]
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

	internal MiningStructure ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MiningStructure));
			}
			return (MiningStructure)(object)parent;
		}
	}

	internal MiningStructure ParentOrNull => (MiningStructure)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public MiningStructure Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MiningStructure));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MiningStructure));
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

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("MiningModelID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new MiningModelBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj || ParentDatabaseOrNull == obj || ParentServerOrNull == obj)
		{
			return true;
		}
		if (ParentDatabaseOrNull != obj.ParentDatabase)
		{
			return false;
		}
		if (obj is Role)
		{
			foreach (MiningModelPermission item in (ModelComponentCollection)MiningModelPermissions)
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
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("MiningModelID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new MiningModelBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if ((object)Parent == obj || (object)ParentDatabaseOrNull == obj || (object)ParentServerOrNull == obj)
		{
			return true;
		}
		if ((object)ParentDatabaseOrNull != obj.ParentDatabase)
		{
			return false;
		}
		if (obj is Role)
		{
			foreach (MiningModelPermission item in (ModelComponentCollection)MiningModelPermissions)
			{
				if ((object)item.RoleOrNull == obj)
				{
					return true;
				}
			}
		}
		return false;
	}

	object ICloneable.Clone()
	{
		return CopyTo(new MiningModel());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new MiningModel();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is MiningModel miningModel))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((ProcessableMajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			miningModel.Algorithm = Algorithm;
			AlgorithmParameters.CopyTo(miningModel.AlgorithmParameters);
			((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)miningModel.Translations);
			((ModelComponentCollection)Columns).CopyTo((ModelComponentCollection)(object)miningModel.Columns);
			miningModel.AllowDrillThrough = AllowDrillThrough;
			((MajorObjectCollection)MiningModelPermissions).CopyTo((MajorObjectCollection)(object)miningModel.MiningModelPermissions, forceBodyLoading);
			miningModel.Filter = Filter;
			miningModel.Language = Language;
			miningModel.Collation = Collation;
			miningModel.FoldingParameters = FoldingParameters?.Clone();
		}
	}

	public MiningModel()
	{
	}

	public MiningModel(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public MiningModel(string name, string id)
		: base(name, id)
	{
	}

	public MiningModel CopyTo(MiningModel obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public MiningModel Clone()
	{
		return CopyTo(new MiningModel());
	}

	public MiningModelColumn FindRelatedColumn(MiningStructureColumn structureColumn)
	{
		MiningModelColumnCollection miningModelColumnCollection = null;
		MiningModelColumn result = null;
		if (((ModelComponent)structureColumn).Parent is TableMiningStructureColumn)
		{
			MiningModelColumn miningModelColumn = FindRelatedColumn((MiningStructureColumn)(object)((ModelComponent)structureColumn).Parent);
			if (miningModelColumn != null)
			{
				miningModelColumnCollection = miningModelColumn.Columns;
			}
		}
		else
		{
			miningModelColumnCollection = Columns;
		}
		if (miningModelColumnCollection != null)
		{
			foreach (MiningModelColumn item in (ModelComponentCollection)miningModelColumnCollection)
			{
				if (item.SourceColumnID == ((NamedComponent)structureColumn).ID)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		_ = ParentOrException;
		bool flag = false;
		bool flag2 = false;
		if (!Utils.IsEnterpriseEdition(serverEdition) && !MiningModelAlgorithms.IsStandardMicrosoftAlgorithm(Algorithm))
		{
			throw new AmoException(ValidationSR.MiningModel_PluginAlgorithmNotAllowed(Algorithm));
		}
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		foreach (MiningModelColumn item in (ModelComponentCollection)Columns)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
			if (!flag && item.IsKey)
			{
				flag = true;
			}
			if (!flag2)
			{
				if (item.IsPredictable)
				{
					flag2 = true;
				}
				else if (item.HasPredictableColumn)
				{
					flag2 = true;
				}
			}
		}
		if (!flag)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MiningModel_KeyColumnNotDefined);
		}
		if (!flag2 && (string.Compare(Algorithm, "Microsoft_Decision_Trees", ignoreCase: true, CultureInfo.InvariantCulture) == 0 || string.Compare(Algorithm, "Microsoft_Association_Rules", ignoreCase: true, CultureInfo.InvariantCulture) == 0 || string.Compare(Algorithm, "Microsoft_Naive_Bayes", ignoreCase: true, CultureInfo.InvariantCulture) == 0 || string.Compare(Algorithm, "Microsoft_Neural_Network", ignoreCase: true, CultureInfo.InvariantCulture) == 0))
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MiningModel_PredictColumnNotDefined);
		}
		return count == errors.Count;
	}

	public override bool CanProcess(ProcessType processType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)processType != 5 && (int)processType != 0)
		{
			return (int)processType == 6;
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
