using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("BE6D7E2F-AE93-4389-95C0-0B9689338C80")]
public sealed class StandardAction : Action
{
	private string expression;

	[Browsable(true)]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Expression
	{
		get
		{
			return expression;
		}
		set
		{
			expression = value;
		}
	}

	public StandardAction()
	{
	}

	public StandardAction(string name, string id)
		: base(name, id)
	{
	}

	public override Action Clone()
	{
		return CopyTo(new StandardAction());
	}

	public StandardAction CopyTo(StandardAction obj)
	{
		CopyTo((Action)obj);
		obj.Expression = Expression;
		return obj;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (Expression == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Action_ExpressionNotDefined);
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
