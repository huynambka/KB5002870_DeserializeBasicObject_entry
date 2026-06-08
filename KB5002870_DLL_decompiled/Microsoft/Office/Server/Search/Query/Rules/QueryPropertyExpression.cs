using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QueryPropertyExpression
{
	private const int ExpressionMaxLength = 2048;

	private const int PropertyNameMaxLength = 256;

	[DataMember]
	private string _Expression;

	[DataMember]
	internal Dictionary<string, string> _InputParameters;

	[DataMember]
	private string _PropertyName;

	internal QueryTransform Parent { get; set; }

	[DataMember]
	public Guid Id { get; internal set; }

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
			return _InputParameters.ToDictionary((KeyValuePair<string, string> pair) => pair.Key, (KeyValuePair<string, string> pair) => Type.GetType(pair.Value)).GetEnumerator();
		}
	}

	public string PropertyName
	{
		get
		{
			return _PropertyName;
		}
		protected set
		{
			DataVerification.ThrowIfInvalidString(value, "PropertyName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 256);
			_PropertyName = value;
		}
	}

	internal QueryPropertyExpression(QueryTransform parent, Guid id, string propertyName, string expression, Dictionary<string, Type> inputParameters)
	{
		Parent = parent;
		Id = id;
		Expression = expression;
		SetInputParameters(inputParameters);
		_PropertyName = propertyName;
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
			return _InputParameters.ToDictionary((KeyValuePair<string, string> pair) => pair.Key, (KeyValuePair<string, string> pair) => Type.GetType(pair.Value));
		}
		return null;
	}

	internal QueryPropertyExpression Copy(QueryTransform targetParent)
	{
		return new QueryPropertyExpression(targetParent, Guid.NewGuid(), PropertyName, Expression, GetInputParameters());
	}

	internal void Validate()
	{
		PropertyBasedExpression<object> propertyBasedExpression = new PropertyBasedExpression<object>(GetInputParameters());
		propertyBasedExpression.Compile(Expression);
	}
}
