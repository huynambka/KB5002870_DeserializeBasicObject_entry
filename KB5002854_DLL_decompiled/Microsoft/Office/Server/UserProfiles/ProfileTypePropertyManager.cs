using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileTypePropertyManager : PropertyBaseManager<ProfileTypeProperty>
{
	internal CorePropertyManager CorePropertyManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileTypePropertyManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, CorePropertyManager manager, ProfileType type)
	{
	}

	public ProfileTypeProperty Create(CoreProperty coreProperty)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public sealed override void Reset()
	{
	}

	internal sealed override SqlCommand LoadPropertyDataFromDB(out SqlSession sqlSession)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal sealed override SqlCommand LoadPropertyLocalizationDataFromDB(out SqlSession sqlSession)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected sealed override void PostLoadPropertyDataFromDB(SqlCommand cmd)
	{
	}

	protected sealed override ProfileTypeProperty CreateManagedClass(IDataRecord record)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override int OrderCompare(ProfileTypeProperty propertyA, ProfileTypeProperty propertyB)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void Remove(string propertyURI, string propertyName, string sectionName)
	{
	}
}
