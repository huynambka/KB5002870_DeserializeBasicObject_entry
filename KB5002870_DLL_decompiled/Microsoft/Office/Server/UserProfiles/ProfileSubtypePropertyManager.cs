using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileSubtypePropertyManager : PropertyBaseManager<ProfileSubtypeProperty>
{
	internal CorePropertyManager CorePropertyManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int ReplicableSchemaVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileTypePropertyManager TypePropertyManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileSubtypePropertyManager(SPServiceContext serviceContext, ProfileTypePropertyManager manager, int profileSubtypeID)
	{
	}

	internal ProfileSubtypePropertyManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, ProfileTypePropertyManager manager, int profileSubtypeID)
	{
	}

	public sealed override void Reset()
	{
	}

	public ProfileSubtypeProperty Create(ProfileTypeProperty typeProperty)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetDisplayOrderByPropertyURI(string propertyURI, int displayOrder)
	{
	}

	public void SetDisplayOrderByPropertyName(string propertyName, int displayOrder)
	{
	}

	public void SetDisplayOrderBySectionName(string sectionName, int displayOrder)
	{
	}

	public void SetDisplayOrderByName(string name, bool isSection, int displayOrder)
	{
	}

	public void CommitDisplayOrder()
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

	protected sealed override ProfileSubtypeProperty CreateManagedClass(IDataRecord record)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override int OrderCompare(ProfileSubtypeProperty propertyA, ProfileSubtypeProperty propertyB)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void Remove(string propertyURI, string propertyName, string sectionName)
	{
	}
}
