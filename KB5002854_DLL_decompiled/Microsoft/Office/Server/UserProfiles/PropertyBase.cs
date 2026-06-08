using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PropertyBase
{
	public enum DBAction
	{
		Delete = 2,
		Insert = 0,
		Update = 1
	}

	internal bool m_IsChanged;

	internal bool m_IsUpgrade;

	internal bool m_IsUpgradePrivate;

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy m_UserProfileApplicationProxy;

	internal Guid m_partitionID;

	internal const string xmlATR_ID = "ID";

	internal const string xmlATR_PropertyName = "PropertyName";

	internal const string xmlATR_PropertyType = "PropertyType";

	internal const string xmlATR_UpdateFlag = "bUpdate";

	internal const string xmlELE_Property = "PROPERTY";

	internal const string xmlROOT = "MSPROFILE";

	internal ConnectionManager ConnectionManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsNewProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public abstract bool IsSection { get; }

	public virtual bool IsUpgrade
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public virtual bool IsUpgradePrivate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public abstract string Name { get; set; }

	protected internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfilePropertyManager ProfilePropertyManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal abstract long PropertyID { get; }

	internal abstract string URI { get; }

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy UserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PropertyBase(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal PropertyBase(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, IDataRecord record)
	{
	}

	public abstract void Commit();

	internal void ExclusiveCheck(bool isExclusive, string property)
	{
	}

	internal abstract void ActionValidate(DBAction action);

	internal abstract void TypeValidate(DBAction action);

	internal virtual void InitializeLocalizedText(SqlDataReader dr)
	{
	}

	internal void RemoveAllMappings()
	{
	}

	protected virtual void UpdateLocalizedData()
	{
	}

	internal void AdminCheck(string message)
	{
	}

	protected void Commit(bool forceChange)
	{
	}

	protected abstract void AddToCollection();

	protected virtual void PostAddedCleanup()
	{
	}

	protected virtual void PostUpdatedCleanup()
	{
	}

	protected abstract void LoadPropertyDefinition();

	protected abstract void LoadPropertyDefinition(IDataRecord record);

	internal void LoadPropertyDefinition(SqlSession sqlSession, SqlCommand cmd, bool isSection)
	{
	}

	protected abstract void WriteRemovePropertyAttributesXML(XmlTextWriter xmlDoc);

	protected abstract void WriteUpdatePropertyAttributesXML(XmlTextWriter xmlDoc, DBAction action);

	internal static void Update(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, IEnumerable addPropertyList, IEnumerable updatePropertyList, IEnumerable removePropertyList)
	{
	}
}
