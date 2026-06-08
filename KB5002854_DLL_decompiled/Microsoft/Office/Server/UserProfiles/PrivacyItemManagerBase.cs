using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class PrivacyItemManagerBase<T> where T : PrivacyItem
{
	protected internal UserProfile m_objOwnerProfile;

	public abstract PrivacyPolicyItem DefaultPolicy { get; }

	internal bool HasRightsToPrivacy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public T this[long itemId]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PrivacyItemManagerBase(UserProfile objProfile, Microsoft.Office.Server.UserProfiles.InternalQueryType queryType)
	{
	}

	public DataSet GetDataSet()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public DataSet GetDataSet(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal DataSet GetDataSet(Privacy privacyLevel, Comparison<T> sortOperator)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal virtual void ModifyDataRow(DataRow dataRow, T privacyItem)
	{
	}

	protected internal virtual void ModifyDataTable(DataTable dataTable)
	{
	}

	public virtual T[] GetItems()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public T[] GetItems(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal T[] GetItems(Privacy privacyLevel, Comparison<T> sortOperator)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int CompareByGroupAndTitle(T item1, T item2)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<T> MergeJoin(T[] dataset1, T[] dataset2)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal virtual object RepresentedObjectUniqueIdentifier(T item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal virtual bool RepresentedObjectEquals(T item1, T item2)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal abstract T[] GetItemsFromPrivacyItemLoader(Microsoft.Office.Server.UserProfiles.PrivacyItemLoader privacyItemLoader, Privacy privacyLevel);

	public virtual StringCollection GetGroupList()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected internal void AppendUniqueGroupList(StringCollection strCollection)
	{
	}

	public void DeleteAll()
	{
	}
}
