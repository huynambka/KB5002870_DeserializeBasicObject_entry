using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.External;

[Serializable]
public class FunctionMetadata
{
	public string Name { get; private set; }

	public string Description { get; private set; }

	public IEnumerable<string> Groups { get; private set; }

	public string ReturnType { get; private set; }

	public IEnumerable<ParameterMetadata> Parameters { get; private set; }

	public string DescriptiveName
	{
		get
		{
			string text = Name + "(";
			bool flag = true;
			foreach (ParameterMetadata parameter in Parameters)
			{
				if (!flag)
				{
					text += ", ";
				}
				flag = false;
				text = text + parameter.Name + " : " + parameter.ParameterType;
			}
			return text + ") : " + ReturnType;
		}
	}

	internal FunctionMetadata(string name, string returnType, IEnumerable<ParameterMetadata> parameters, string description, IList<string> groups)
	{
		Name = name;
		ReturnType = returnType;
		Parameters = parameters;
		Description = description;
		Groups = groups;
	}

	public override string ToString()
	{
		return DescriptiveName;
	}
}
