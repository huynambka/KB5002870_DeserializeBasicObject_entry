using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowRulesTypeProvider : ITypeProvider
{
	private const string AuthorizedRuleTypes = "System.Workflow.ComponentModel.WorkflowCompiler/authorizedRuleTypes";

	private static List<Assembly> m_referencedAssemblies = new List<Assembly>(0);

	private Assembly m_localAssembly;

	private static Dictionary<string, Type> _types = new Dictionary<string, Type>();

	private List<AuthorizedType> m_authorizedTypes;

	public Assembly LocalAssembly => m_localAssembly;

	public ICollection<Assembly> ReferencedAssemblies => m_referencedAssemblies;

	public IDictionary<object, Exception> TypeLoadErrors
	{
		get
		{
			this.TypesChanged(this, null);
			this.TypeLoadErrorsChanged(this, null);
			return null;
		}
	}

	public event EventHandler TypesChanged;

	public event EventHandler TypeLoadErrorsChanged;

	internal SPWorkflowRulesTypeProvider(Type contextObjectType, SPWeb web)
	{
		m_authorizedTypes = SPWorkflowManager.GetAuthorizedTypes(web.Site, "System.Workflow.ComponentModel.WorkflowCompiler/authorizedRuleTypes");
		RebaseType(contextObjectType);
	}

	internal void RebaseType(Type contextObjectType)
	{
		m_localAssembly = contextObjectType.Assembly;
		ValidateType(contextObjectType);
	}

	public Type GetType(string name)
	{
		return GetType(name, throwOnError: true);
	}

	public Type GetType(string name, bool throwOnError)
	{
		Type type = null;
		lock (_types)
		{
			if (_types.ContainsKey(name))
			{
				type = _types[name];
			}
		}
		if (type != null)
		{
			return type;
		}
		type = Type.GetType(name, throwOnError, ignoreCase: false);
		if (type != null)
		{
			return ValidateType(type);
		}
		throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowRulesTypeAuthorizationError"), new object[1] { name }));
	}

	public Type[] GetTypes()
	{
		lock (_types)
		{
			Type[] array = new Type[_types.Values.Count];
			_types.Values.CopyTo(array, 0);
			return array;
		}
	}

	private Type ValidateType(Type type)
	{
		string assemblyQualifiedName = type.AssemblyQualifiedName;
		bool flag = false;
		if (m_authorizedTypes != null)
		{
			foreach (AuthorizedType authorizedType in m_authorizedTypes)
			{
				if (string.Compare(type.Assembly.FullName, authorizedType.Assembly, StringComparison.OrdinalIgnoreCase) == 0 && authorizedType.RegularExpression.IsMatch(assemblyQualifiedName))
				{
					flag = string.Compare(bool.TrueString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase) == 0;
					if (!flag)
					{
						break;
					}
				}
			}
		}
		if (flag)
		{
			lock (_types)
			{
				_types[assemblyQualifiedName] = type;
			}
		}
		if (!flag)
		{
			throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowRulesTypeAuthorizationError"), new object[1] { assemblyQualifiedName }));
		}
		return type;
	}
}
