using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPersistedTypeDescription
{
	private string m_Name;

	private string m_Description;

	public string Name => m_Name;

	public string Description => m_Description;

	public SPPersistedTypeDescription(string typeName, string typeDescription)
	{
		if (typeName == null)
		{
			throw new ArgumentNullException("typeName");
		}
		m_Name = typeName;
		m_Description = typeDescription;
	}
}
