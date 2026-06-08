using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.SharePoint.Client;

[ClientCallableType(ServerTypeId = "1614a4e8-648a-43c4-bbb7-eff8b3d668a9", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public sealed class MethodInformation
{
	private Collection<ParameterInformation> m_parameters;

	[ClientCallableProperty(SetProperty = false)]
	public string Name { get; set; }

	public string OriginalName { get; set; }

	public OperationType OperationType { get; set; }

	public bool IsStatic { get; set; }

	public bool RESTfulExtensionMethod { get; set; }

	public ResourceUsageHints ResourceUsageHints { get; set; }

	public ClientLibraryTargets ClientLibraryTargets { get; set; }

	public Type ReturnType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ReturnTypeFullName { get; set; }

	public ODataType ReturnODataType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public Collection<ParameterInformation> Parameters
	{
		get
		{
			if (m_parameters == null)
			{
				m_parameters = new Collection<ParameterInformation>();
			}
			return m_parameters;
		}
	}

	public bool WildcardPath { get; set; }

	public ResourceRight RequiredRight { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsBeta { get; set; }

	internal IEdmFunctionImport FunctionImport { get; set; }

	internal int GetParameterIndex(string parameterName)
	{
		if (m_parameters == null)
		{
			return -1;
		}
		for (int i = 0; i < m_parameters.Count; i++)
		{
			if (string.Equals(parameterName, m_parameters[i].Name, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return -1;
	}

	internal ParameterInformation GetParameter(string parameterName)
	{
		if (m_parameters == null)
		{
			throw new InvalidClientQueryException(Resources.GetString("ParameterNotExitsInMethod", parameterName, Name));
		}
		ParameterInformation parameterInformation = m_parameters.FirstOrDefault((ParameterInformation p) => string.Equals(parameterName, p.Name, StringComparison.OrdinalIgnoreCase));
		if (parameterInformation == null)
		{
			throw new InvalidClientQueryException(Resources.GetString("ParameterNotExitsInMethod", parameterName, Name));
		}
		return parameterInformation;
	}

	internal MethodInformation CloneAndRemoveFirstParameter()
	{
		MethodInformation methodInformation = (MethodInformation)MemberwiseClone();
		methodInformation.m_parameters = new Collection<ParameterInformation>();
		for (int i = 1; i < Parameters.Count; i++)
		{
			methodInformation.Parameters.Add(Parameters[i]);
		}
		return methodInformation;
	}

	internal MethodInformation CloneAndKeepAllParameters()
	{
		MethodInformation methodInformation = (MethodInformation)MemberwiseClone();
		methodInformation.m_parameters = new Collection<ParameterInformation>();
		for (int i = 0; i < Parameters.Count; i++)
		{
			methodInformation.Parameters.Add(Parameters[i]);
		}
		return methodInformation;
	}
}
