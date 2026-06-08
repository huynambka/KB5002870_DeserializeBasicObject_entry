using System;
using System.Collections;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileSubtype
{
	public string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileType ProfileType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileSubtypePropertyManager Properties
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ArrayList PropertiesWithSection
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int SubtypeID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileSubtype(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, IDataRecord record)
	{
	}

	internal ProfileSubtype(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, ProfileType typeID, string name, string displayName)
	{
	}

	public void Delete()
	{
	}
}
