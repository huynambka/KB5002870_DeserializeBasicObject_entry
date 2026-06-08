using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("This class is for Internal use only", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMFPDManager
{
	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy m_UPAProxy;

	internal bool IsAdmin
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMFPDManager()
	{
	}

	public SPMFPDManager(SPServiceContext serviceContext)
	{
	}

	public SPMFPDefinition GetMicrofeedPostDefinition(string definitionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMFPDefinition GetMicrofeedPostDefinition(long definitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<SPMFPDefinition> GetMicrofeedPostDefinitions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMFPDefinition NewMicrofeedPostDefinition(string definitionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMFPDefinition UpdateMicrofeedPostDefinition(SPMFPDefinition postDefinition)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool DeleteMicrofeedPostDefinition(SPMFPDefinition postDefinition)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ThrowIfNotAdmin()
	{
	}

	internal string GetDefinitionName(long definitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
