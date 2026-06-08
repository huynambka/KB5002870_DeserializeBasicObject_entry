using System;

namespace Microsoft.SharePoint.Administration.Claims;

public class SPClaimProviderDefinitionArguments
{
	private string m_DisplayName;

	private string m_Description;

	private string m_AssemblyName;

	private string m_TypeName;

	public string DisplayName => m_DisplayName;

	public string Description => m_Description;

	public string AssemblyName => m_AssemblyName;

	public string TypeName => m_TypeName;

	public SPClaimProviderDefinitionArguments(string displayName, string description, string assemblyName, string typeName)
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
		m_DisplayName = displayName;
		m_Description = description;
		m_AssemblyName = assemblyName;
		m_TypeName = typeName;
	}
}
