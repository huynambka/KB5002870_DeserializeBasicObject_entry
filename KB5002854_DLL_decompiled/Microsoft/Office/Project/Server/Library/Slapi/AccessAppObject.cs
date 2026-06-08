using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class AccessAppObject : SPSimpleUsageEvent
{
	internal string DatabaseName;

	internal int ID;

	internal string Type;

	internal int TypeNumber;

	internal string Definition;

	internal string DescendantCountSerialization;

	internal int ParentID;

	internal string CreatedBy;

	internal string ModifiedBy;

	internal DateTime LastModified;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("ID", ID);
			dictionary.Add("Type", Type);
			dictionary.Add("TypeNumber", TypeNumber);
			dictionary.Add("Definition", Definition);
			dictionary.Add("DescendantCountSerialization", DescendantCountSerialization);
			dictionary.Add("ParentID", ParentID);
			dictionary.Add("CreatedBy", CreatedBy);
			dictionary.Add("ModifiedBy", ModifiedBy);
			dictionary.Add("LastModified", LastModified);
			return dictionary;
		}
	}

	public AccessAppObject(string pDatabaseName, int pID, string pType, int pTypeNumber, string pDefinition, string pDescendantCountSerialization, int pParentID, string pCreatedBy, string pModifiedBy, DateTime pLastModified)
	{
		DatabaseName = pDatabaseName;
		ID = pID;
		Type = pType;
		TypeNumber = pTypeNumber;
		Definition = pDefinition;
		DescendantCountSerialization = pDescendantCountSerialization;
		ParentID = pParentID;
		CreatedBy = pCreatedBy;
		ModifiedBy = pModifiedBy;
		LastModified = pLastModified;
	}

	internal AccessAppObject()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("AccessAppObject", PropertyDictionary);
	}

	public static void WriteLog(string pDatabaseName, int pID, string pType, int pTypeNumber, string pDefinition, string pDescendantCountSerialization, int pParentID, string pCreatedBy, string pModifiedBy, DateTime pLastModified)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("ID", pID);
		dictionary.Add("Type", pType);
		dictionary.Add("TypeNumber", pTypeNumber);
		dictionary.Add("Definition", pDefinition);
		dictionary.Add("DescendantCountSerialization", pDescendantCountSerialization);
		dictionary.Add("ParentID", pParentID);
		dictionary.Add("CreatedBy", pCreatedBy);
		dictionary.Add("ModifiedBy", pModifiedBy);
		dictionary.Add("LastModified", pLastModified);
		SPSimpleUsageEventLog.WriteLog("AccessAppObject", dictionary);
	}
}
