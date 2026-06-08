using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("54CA12DB-C7A7-4AA8-87F5-D79D62933F2A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPRegistryUpdateJobDefinition : SPJobDefinition
{
	[Persisted]
	private string m_keyPath;

	[Persisted]
	private string m_keyName;

	[Persisted]
	private string m_value;

	public override string DisplayName => SPResource.GetString("RegistryUpdateJobDefinition", m_keyName);

	public override string Description => SPResource.GetString("RegistryUpdateJobDescription");

	public SPRegistryUpdateJobDefinition()
	{
	}

	[Obsolete("Use the simplified SPRegistryUpdateJobDefinition constructor", false)]
	public SPRegistryUpdateJobDefinition(string keyPath, string keyName, string value, SPService service, SPServer originatingServer)
		: this(keyPath, keyName, value, service)
	{
	}

	public SPRegistryUpdateJobDefinition(string keyPath, string keyName, string value, SPService service)
		: base("Updating registry key " + keyName, service, null, SPJobLockType.None)
	{
		m_keyPath = keyPath;
		m_keyName = keyName;
		m_value = value;
		base.SkipOriginatingServer = true;
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(m_keyPath, m_keyName, m_value);
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS7042.Send(m_keyPath, m_keyName, m_value, ex.Message);
		}
	}
}
