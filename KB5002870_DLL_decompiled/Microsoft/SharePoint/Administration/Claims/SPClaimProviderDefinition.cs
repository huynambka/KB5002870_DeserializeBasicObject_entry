using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPClaimProviderDefinition : SPAutoSerializingObject
{
	[Persisted]
	private string m_DisplayName;

	[Persisted]
	private string m_Description;

	[Persisted]
	private bool m_IsEnabled;

	[Persisted]
	private bool m_IsUsedByDefault;

	[Persisted]
	private bool m_IsVisible;

	[Persisted]
	private string m_AssemblyName;

	[Persisted]
	private string m_TypeName;

	private SPClaimProvider m_ClaimProvider;

	public string DisplayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
			}
			m_DisplayName = value;
		}
	}

	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
			}
			m_Description = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return m_IsEnabled;
		}
		set
		{
			m_IsEnabled = value;
		}
	}

	public bool IsUsedByDefault
	{
		get
		{
			return m_IsUsedByDefault;
		}
		set
		{
			m_IsUsedByDefault = value;
		}
	}

	public bool IsVisible
	{
		get
		{
			return m_IsVisible;
		}
		set
		{
			m_IsVisible = value;
		}
	}

	public string AssemblyName => m_AssemblyName;

	public string TypeName => m_TypeName;

	public SPClaimProvider ClaimProvider
	{
		get
		{
			if (m_ClaimProvider == null)
			{
				m_ClaimProvider = CreateClaimProvider();
			}
			return m_ClaimProvider;
		}
	}

	public Type ClaimProviderType
	{
		get
		{
			Type type = null;
			if (m_AssemblyName == null)
			{
				throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionUndefinedAssembly"));
			}
			if (m_TypeName == null)
			{
				throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionUndefinedType"));
			}
			type = GetClaimProviderType(m_AssemblyName, m_TypeName);
			CheckTypeForClaimProviderInheritance(type);
			return type;
		}
	}

	public bool IsValid
	{
		get
		{
			bool result = true;
			try
			{
				Type claimProviderType = ClaimProviderType;
				if (null == claimProviderType)
				{
					result = false;
				}
			}
			catch (SPClaimProviderException)
			{
				result = false;
			}
			catch (MissingMethodException)
			{
				result = false;
			}
			return result;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPClaimProviderDefinition()
	{
		m_IsVisible = true;
	}

	public SPClaimProviderDefinition(string displayName, string description, string assemblyName, string typeName)
	{
		if (displayName == null)
		{
			throw new ArgumentNullException("displayName");
		}
		if (string.IsNullOrEmpty(displayName))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "displayName");
		}
		if (description == null)
		{
			throw new ArgumentNullException("description");
		}
		if (string.IsNullOrEmpty(description))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "description");
		}
		CheckAssemblyAndTypeName(assemblyName, typeName);
		m_DisplayName = displayName;
		m_Description = description;
		m_IsVisible = true;
		m_AssemblyName = assemblyName;
		m_TypeName = typeName;
	}

	public SPClaimProviderDefinition(SPClaimProviderDefinitionArguments arguments)
	{
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		CheckAssemblyAndTypeName(arguments.AssemblyName, arguments.TypeName);
		m_DisplayName = arguments.DisplayName;
		m_Description = arguments.Description;
		m_IsVisible = true;
		m_AssemblyName = arguments.AssemblyName;
		m_TypeName = arguments.TypeName;
	}

	protected internal virtual void CheckTypeForClaimProviderInheritance(Type type)
	{
		if (!type.IsSubclassOf(typeof(SPClaimProvider)))
		{
			ULS.SendTraceTag(22595611u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Item is not subsclass of SPClaimProvider. Type: '{0}'.", type.ToString());
			throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionNotAClaimProvider"));
		}
		ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(string) });
		if (constructor == null)
		{
			ULS.SendTraceTag(22595612u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No construction with single string parameter. Type: '{0}'.", type.ToString());
			throw new MissingMethodException(SPResource.GetString("ClaimProviderExceptionNoValidContructor", type.ToString()));
		}
	}

	private static Type GetClaimProviderTypeFromCurrentAssembly(string assemblyName, string typeName)
	{
		Type result = null;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		AssemblyName assemblyName2 = new AssemblyName(assemblyName);
		if (string.Equals(executingAssembly.FullName, assemblyName2.FullName, StringComparison.Ordinal))
		{
			result = executingAssembly.GetType(typeName, throwOnError: true, ignoreCase: true);
		}
		return result;
	}

	private static Type GetClaimProviderType(string assemblyName, string typeName)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22595613u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "assemblyName", assemblyName);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22595614u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "typeName", typeName);
		Type type = null;
		try
		{
			Assembly assembly = Assembly.Load(assemblyName);
			type = assembly.GetType(typeName, throwOnError: true, ignoreCase: true);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1647458352u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading the claim provider assembly '{0}' with type '{1}'.", assemblyName, typeName);
			if (null == (type = GetClaimProviderTypeFromCurrentAssembly(assemblyName, typeName)))
			{
				throw;
			}
		}
		catch (FileLoadException)
		{
			ULS.SendTraceTag(1647458353u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading the claim provider assembly '{0}' with type '{1}'.", assemblyName, typeName);
			if (null == (type = GetClaimProviderTypeFromCurrentAssembly(assemblyName, typeName)))
			{
				throw;
			}
		}
		return type;
	}

	protected virtual SPClaimProvider CreateClaimProvider()
	{
		SPClaimProvider sPClaimProvider = null;
		Type type = null;
		try
		{
			type = ClaimProviderType;
		}
		catch (SPClaimProviderException)
		{
		}
		if (null != type)
		{
			sPClaimProvider = (SPClaimProvider)Activator.CreateInstance(type, DisplayName);
		}
		if (sPClaimProvider != null)
		{
			sPClaimProvider.DisplayName = DisplayName;
		}
		return sPClaimProvider;
	}

	private void CheckAssemblyAndTypeName(string assemblyName, string typeName)
	{
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		if (string.IsNullOrEmpty(assemblyName))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "assemblyName");
		}
		if (typeName == null)
		{
			throw new ArgumentNullException("typeName");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "typeName");
		}
		Type claimProviderType = GetClaimProviderType(assemblyName, typeName);
		CheckTypeForClaimProviderInheritance(claimProviderType);
	}
}
