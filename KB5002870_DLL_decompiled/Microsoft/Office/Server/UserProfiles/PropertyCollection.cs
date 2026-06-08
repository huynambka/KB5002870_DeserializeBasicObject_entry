using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Obsolete("PropertyCollection is replaced by ProfileSubtypePropertyManager.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PropertyCollection : IEnumerable
{
	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int DefaultLanguage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsSynchronized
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

	public string SubtypeName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public object SyncRoot
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("PropertyCollection needs to be constructed with subtypeName.")]
	internal PropertyCollection(SPServiceContext serviceContext)
	{
	}

	[Obsolete("PropertyCollection needs to be constructed with subtypeName.")]
	internal PropertyCollection(SPServiceContext serviceContext, bool fIncludeSection)
	{
	}

	internal PropertyCollection(SPServiceContext serviceContext, string subtypeName)
	{
	}

	internal PropertyCollection(SPServiceContext serviceContext, string subtypeName, bool fIncludeSection)
	{
	}

	[Obsolete("PropertyCollection needs to be constructed with subtypeName.")]
	internal PropertyCollection(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	[Obsolete("PropertyCollection needs to be constructed with subtypeName.")]
	internal PropertyCollection(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool fIncludeSection)
	{
	}

	internal PropertyCollection(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, string subtypeName)
	{
	}

	internal PropertyCollection(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, string subtypeName, bool fIncludeSection)
	{
	}

	public Property GetPropertyByURI(string strPropURI)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Property GetSectionByName(string strSectionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Property GetPropertyByName(string strPropName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Property GetPropertyById(long propertyId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IEnumerator GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Property Create(bool fIsSection)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Add(Property property)
	{
	}

	public void RemovePropertyByURI(string strPropURI)
	{
	}

	public void RemovePropertyByName(string strPropName)
	{
	}

	public void RemoveSectionByName(string strSectionName)
	{
	}

	public void RemoveByName(string strName, bool fIsSection)
	{
	}

	public void SetDisplayOrderByPropertyURI(string strPropURI, int nDisplayOrder)
	{
	}

	public void SetDisplayOrderByPropertyName(string strPropName, int nDisplayOrder)
	{
	}

	public void SetDisplayOrderBySectionName(string strSectionName, int nDisplayOrder)
	{
	}

	public void SetDisplayOrderByName(string strName, bool fIsSection, int nDisplayOrder)
	{
	}

	public void CommitDisplayOrder()
	{
	}
}
