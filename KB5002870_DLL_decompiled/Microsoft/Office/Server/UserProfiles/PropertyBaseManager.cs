using System;
using System.Collections;
using System.Collections.Generic;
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
public abstract class PropertyBaseManager<T> : IEnumerable<T>, IEnumerable where T : PropertyBase
{
	internal Hashtable m_PropertiesByID;

	internal Hashtable m_PropertiesByName;

	internal Hashtable m_PropertiesByURI;

	internal Hashtable m_SectionsByID;

	internal Hashtable m_SectionsByName;

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy m_UserProfileApplicationProxy;

	internal Guid m_partitionID;

	protected ConnectionManager ConnectionManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int CountProperties
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int CountSections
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

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected internal ArrayList Properties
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

	internal PropertyBaseManager(SPServiceContext serviceContext)
	{
	}

	internal PropertyBaseManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	public T GetPropertyByURI(string propertyURI)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public T GetSectionByName(string sectionName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public T GetPropertyByName(string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal T GetPropertyById(long propertyID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal T GetSectionById(long propertyID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IEnumerator<T> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerator<T> GetConditionalEnumerator(bool includeSections)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Add(T property)
	{
	}

	public void RemovePropertyByURI(string propertyURI)
	{
	}

	public void RemovePropertyByName(string propertyName)
	{
	}

	public void RemoveSectionByName(string sectionName)
	{
	}

	public void RemoveByName(string name, bool isSection)
	{
	}

	public virtual void Reset()
	{
	}

	internal abstract SqlCommand LoadPropertyDataFromDB(out SqlSession sqlSession);

	protected abstract T CreateManagedClass(IDataRecord record);

	protected abstract int OrderCompare(T propertyA, T propertyB);

	protected virtual void PostLoadPropertyDataFromDB(SqlCommand cmd)
	{
	}

	internal virtual SqlCommand LoadPropertyLocalizationDataFromDB(out SqlSession sqlSession)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual void LoadProperties()
	{
	}

	protected abstract void Remove(string propertyURI, string propertyName, string sectionName);

	protected void Remove(T property)
	{
	}

	internal void AddToCollections(T property)
	{
	}

	internal void RemoveFromCollections(T property)
	{
	}

	internal void AdminCheck(string message)
	{
	}

	internal T GetProperty(string propertyURI, string propertyName, object propertyID, string sectionName, object sectionPropertyID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
