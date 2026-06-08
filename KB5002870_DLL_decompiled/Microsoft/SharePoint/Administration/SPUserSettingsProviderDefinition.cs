using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserSettingsProviderDefinition : SPAutoSerializingObject
{
	[Persisted]
	private string m_displayName;

	[Persisted]
	private string m_assemblyName;

	[Persisted]
	private string m_typeName;

	public string DisplayName => m_displayName;

	public Type UserSettingsProviderType
	{
		get
		{
			Type type = null;
			try
			{
				Assembly assembly = Assembly.Load(m_assemblyName);
				type = assembly.GetType(m_typeName, throwOnError: true, ignoreCase: true);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(820609u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error loading User Settings Provider assembly '{0}' with type {1}.", m_assemblyName, m_typeName, ex);
			}
			if (null != type && !type.IsSubclassOf(typeof(SPUserSettingsProvider)))
			{
				throw new NotSupportedException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderExceptionNotAUserSettingsProvider"));
			}
			return type;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPUserSettingsProviderDefinition()
	{
	}

	internal SPUserSettingsProviderDefinition(string displayName, string assemblyName, string typeName)
	{
		m_displayName = displayName;
		m_assemblyName = assemblyName;
		m_typeName = typeName;
	}
}
