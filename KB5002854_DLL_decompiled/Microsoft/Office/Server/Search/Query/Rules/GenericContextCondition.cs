using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GenericContextCondition : ContextCondition
{
	private const int ExpressionMaxLength = 2048;

	[DataMember]
	private string _Expression;

	[DataMember]
	internal Dictionary<string, string> _InputParameters;

	internal override ContextConditionType Type => ContextConditionType.Generic;

	public string Expression
	{
		get
		{
			return _Expression;
		}
		protected set
		{
			DataVerification.ThrowIfInvalidString(value, "expression", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 2048);
			_Expression = value;
		}
	}

	public Dictionary<string, Type>.Enumerator InputParameters
	{
		get
		{
			if (_InputParameters == null)
			{
				return new Dictionary<string, Type>().GetEnumerator();
			}
			return _InputParameters.ToDictionary((KeyValuePair<string, string> pair) => pair.Key, (KeyValuePair<string, string> pair) => System.Type.GetType(pair.Value)).GetEnumerator();
		}
	}

	internal GenericContextCondition(QueryRule parent, Guid id, string expression, Dictionary<string, Type> inputParameters)
		: base(parent, id)
	{
		base.Parent = parent;
		base.Id = id;
		Expression = expression;
		SetInputParameters(inputParameters);
	}

	internal void SetInputParameters(Dictionary<string, Type> inputParameters)
	{
		if (inputParameters != null)
		{
			_InputParameters = inputParameters.ToDictionary((KeyValuePair<string, Type> pair) => pair.Key, (KeyValuePair<string, Type> pair) => pair.Value.ToString());
		}
		else
		{
			_InputParameters = null;
		}
	}

	internal Dictionary<string, Type> GetInputParameters()
	{
		if (_InputParameters != null)
		{
			return _InputParameters.ToDictionary((KeyValuePair<string, string> pair) => pair.Key, (KeyValuePair<string, string> pair) => System.Type.GetType(pair.Value));
		}
		return null;
	}

	internal override ContextCondition Copy(QueryRule targetParent)
	{
		return new GenericContextCondition(targetParent, Guid.NewGuid(), Expression, GetInputParameters());
	}

	internal override void Validate()
	{
		PropertyBasedExpression<bool?> propertyBasedExpression = new PropertyBasedExpression<bool?>(GetInputParameters());
		propertyBasedExpression.Compile(Expression);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Context Condition: Type={0}, Id={1}, Expression={2}. ", new object[3] { Type, base.Id, Expression });
	}
}
