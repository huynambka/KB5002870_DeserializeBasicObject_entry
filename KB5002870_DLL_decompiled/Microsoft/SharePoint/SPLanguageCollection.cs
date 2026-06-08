using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "LanguageCollection", ServerTypeId = "A3BACB34-297F-4EB5-A478-9F0820B247AC", CollectionChildItemType = typeof(SPLanguage), CollectionIndexerMethodClientName = "GetById")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPLanguageCollection : SPBaseCollection
{
	private ArrayList m_rgCollection;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rgCollection.Count;
		}
	}

	public SPLanguage this[int index]
	{
		get
		{
			if (index >= 0 && index < m_rgCollection.Count)
			{
				return (SPLanguage)m_rgCollection[index];
			}
			throw new ArgumentOutOfRangeException("index", SPResource.GetString("CollectionIndexOutOfRange"));
		}
	}

	internal override bool IsDirty => false;

	internal SPLanguageCollection(object[,] rgObj)
	{
		m_rgCollection = new ArrayList();
		int length = rgObj.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			int lcid = Convert.ToInt32(rgObj[0, i], CultureInfo.InvariantCulture);
			string name = Convert.ToString(rgObj[1, i], CultureInfo.InvariantCulture);
			SPLanguage value = new SPLanguage(lcid, name);
			m_rgCollection.Add(value);
		}
	}

	internal SPLanguageCollection(SPLanguage[] rgObj)
	{
		m_rgCollection = new ArrayList();
		int num = rgObj.Length;
		for (int i = 0; i < num; i++)
		{
			int lCID = rgObj[i].LCID;
			string displayName = rgObj[i].DisplayName;
			string languageTag = rgObj[i].LanguageTag;
			SPLanguage value = new SPLanguage(lCID, displayName, languageTag);
			m_rgCollection.Add(value);
		}
	}

	[ClientCallableMethod(CacheReturnValue = true)]
	internal SPLanguage GetById(int id)
	{
		foreach (SPLanguage item in m_rgCollection)
		{
			if (item.LCID == id)
			{
				return item;
			}
		}
		return null;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}
}
