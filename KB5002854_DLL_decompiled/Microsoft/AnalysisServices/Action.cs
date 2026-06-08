using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("346F355E-6A1D-4326-A7EE-EC1D99BD62A1")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
[XmlInclude(typeof(DrillThroughAction))]
[XmlInclude(typeof(ReportAction))]
[XmlInclude(typeof(StandardAction))]
public abstract class Action : NamedComponent, ICloneable
{
	private string caption;

	private bool captionIsMdx;

	private TranslationCollection translations;

	private ActionTargetType targetType;

	private string target;

	private string condition;

	private ActionType type = ActionType.Proprietary;

	private ActionInvocation invocation;

	private string application;

	[Browsable(true)]
	[LocalizedDescription("PropertyDescription_Action_Caption")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Caption
	{
		get
		{
			return caption;
		}
		set
		{
			caption = value;
		}
	}

	[DefaultValue(false)]
	[LocalizedDescription("PropertyDescription_Action_CaptionIsMdx")]
	public bool CaptionIsMdx
	{
		get
		{
			return captionIsMdx;
		}
		set
		{
			captionIsMdx = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => translations;

	[LocalizedDescription("PropertyDescription_Action_TargetType")]
	[ReadOnly(true)]
	public ActionTargetType TargetType
	{
		get
		{
			return targetType;
		}
		set
		{
			targetType = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Action_Target")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Target
	{
		get
		{
			return target;
		}
		set
		{
			target = value;
		}
	}

	[Browsable(true)]
	[LocalizedDescription("PropertyDescription_Action_Condition")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Condition
	{
		get
		{
			return condition;
		}
		set
		{
			condition = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Action_Type")]
	[ReadOnly(true)]
	public ActionType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[DefaultValue(ActionInvocation.Interactive)]
	[LocalizedDescription("PropertyDescription_Action_Invocation")]
	public ActionInvocation Invocation
	{
		get
		{
			return invocation;
		}
		set
		{
			invocation = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Action_Application")]
	[XmlElement(IsNullable = false)]
	public string Application
	{
		get
		{
			return application;
		}
		set
		{
			application = value;
		}
	}

	internal Cube ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentOrNull => (Cube)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Cube Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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
		translations = new TranslationCollection((ModelComponent)(object)this);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	protected Action()
	{
		Initialize();
	}

	protected Action(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public abstract Action Clone();

	protected Action CopyTo(Action obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		obj.Caption = Caption;
		obj.CaptionIsMdx = CaptionIsMdx;
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		obj.TargetType = TargetType;
		obj.Target = Target;
		obj.Condition = Condition;
		obj.Type = Type;
		obj.Invocation = Invocation;
		obj.Application = Application;
		return obj;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		if (target == null && targetType != ActionTargetType.Cells && targetType != ActionTargetType.Cube && targetType != ActionTargetType.Set)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Action_TargetNotDefined);
		}
		return count == errors.Count;
	}
}
