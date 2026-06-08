using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class MSysAso : IMSysAso
{
	private delegate bool EntryTypeConditionDelegate(MSysAsoItem item);

	internal const string MSysAsoId = "___MSysASOId";

	private const int ConditionFieldSize = 128;

	private Guid m_id = Guid.Empty;

	private int m_cachedId;

	private int m_cachedList;

	private SPWeb m_web;

	private SPList m_list;

	private Dictionary<string, List<MSysAsoItem>> m_entryCache = new Dictionary<string, List<MSysAsoItem>>(StringComparer.OrdinalIgnoreCase);

	public SPList List
	{
		get
		{
			if (Interlocked.CompareExchange(ref m_cachedList, 1, 0) == 0)
			{
				try
				{
					m_list = m_web.Lists.GetList(ID, false, false);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1635347563u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "MSysASO.List: Cannot find the MSysASO list using its ID. {{{0}}}", ex);
					throw new MSysASOMissingException();
				}
			}
			return m_list;
		}
	}

	public Guid ID
	{
		get
		{
			if (Interlocked.CompareExchange(ref m_cachedId, 1, 0) == 0 && m_web.AllProperties.ContainsKey("___MSysASOId"))
			{
				m_id = new Guid((string)m_web.AllProperties["___MSysASOId"]);
				try
				{
					m_web.Lists.GetList(m_id, false);
				}
				catch (SPException)
				{
					ULS.SendTraceTag(963868464u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "MSysASO.ID: Invalid cached MSysASO list id.");
					m_id = Guid.Empty;
				}
			}
			if (Guid.Empty == m_id)
			{
				ULS.SendTraceTag(963868465u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "MSysASO.ID: Failed to get cached MSysASO list id. Look it up the slow way and cache it.");
				EnsureGuid(force: true);
			}
			return m_id;
		}
		set
		{
			m_cachedId = 1;
			m_id = value;
		}
	}

	public CultureInfo CollationLocale => new CultureInfo(DataUtilities.CollationLCIDFromWeb(m_web));

	public SPWeb Web => m_web;

	internal MSysAso(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
	}

	public IMSysAsoItem FindItem(string objectName, AccessServerObjectType objectType)
	{
		MSysAsoItem mSysAsoItem = null;
		if (objectName != null && m_entryCache.ContainsKey(objectName))
		{
			EntryTypeConditionDelegate entryTypeConditionDelegate = (MSysAsoItem entry) => entry.ObjectType == objectType;
			if (objectType == AccessServerObjectType.Query || objectType == AccessServerObjectType.Entity)
			{
				entryTypeConditionDelegate = (MSysAsoItem entry) => entry.ObjectType == AccessServerObjectType.Query || entry.ObjectType == AccessServerObjectType.Entity;
			}
			foreach (MSysAsoItem item2 in m_entryCache[objectName])
			{
				if (entryTypeConditionDelegate(item2))
				{
					mSysAsoItem = item2;
					break;
				}
			}
		}
		if (mSysAsoItem == null)
		{
			SPListItem item = GetItem(objectName, objectType);
			try
			{
				if (item == null)
				{
					return null;
				}
			}
			catch (SPException)
			{
				return null;
			}
			mSysAsoItem = new MSysAsoItem(this, item, validate: false);
			if (objectName != null)
			{
				if (!m_entryCache.ContainsKey(objectName))
				{
					m_entryCache.Add(objectName, new List<MSysAsoItem>());
				}
				m_entryCache[objectName].Add(mSysAsoItem);
			}
		}
		return mSysAsoItem;
	}

	public SPListItem GetItem(string objectName, AccessServerObjectType objectType)
	{
		if (objectType == AccessServerObjectType.Unknown)
		{
			throw new ArgumentOutOfRangeException("objectType");
		}
		return GetItem(objectName, (int)objectType);
	}

	private SPListItem GetItem(string objectName, int objectTypeNum)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		CamlBuilder camlBuilder = new CamlBuilder();
		camlBuilder.WriteBeginWhere();
		if (objectName != null)
		{
			camlBuilder.WriteBeginAnd();
			camlBuilder.WriteEq("Title", (SPFieldType)2, objectName);
		}
		if (objectTypeNum == 0 || objectTypeNum == 1)
		{
			camlBuilder.WriteBeginOr();
			camlBuilder.WriteEq("Type", (SPFieldType)1, 0);
			camlBuilder.WriteEq("Type", (SPFieldType)1, 1);
			camlBuilder.WriteEndOr();
		}
		else
		{
			camlBuilder.WriteEq("Type", (SPFieldType)1, objectTypeNum);
		}
		if (objectName != null)
		{
			camlBuilder.WriteEndAnd();
		}
		camlBuilder.WriteEndWhere();
		val.IncludeMandatoryColumns = false;
		val.RowLimit = 1u;
		val.Query = camlBuilder.ToString();
		val.IncludeAllUserPermissions = false;
		val.IncludeAttachmentUrls = false;
		val.IncludePermissions = false;
		SPListItemCollection items = List.GetItems(val);
		if (((SPBaseCollection)items).Count > 0)
		{
			return items[0];
		}
		return null;
	}

	public void Update()
	{
		if (m_cachedId > 0)
		{
			if (Guid.Empty != m_id)
			{
				m_web.AllProperties["___MSysASOId"] = m_id.ToString();
				m_web.Update();
			}
			else if (m_web.AllProperties.ContainsKey("___MSysASOId"))
			{
				m_web.AllProperties.Remove("___MSysASOId");
				m_web.Update();
			}
		}
	}

	internal static bool Equals(SPList list)
	{
		return string.Equals(list.Title, "MSysASO", StringComparison.OrdinalIgnoreCase);
	}

	internal bool ExceedMaxRecordsThrottle()
	{
		return List.ItemCount > Math.Min(2000u, m_web.Site.WebApplication.MaxItemsPerThrottledOperation);
	}

	internal bool CurrentUserCanEdit()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I8
		return (long)(((SPSecurableObject)m_web).EffectiveBasePermissions & 0x800) != 0;
	}

	internal void AddItem(string name, AccessServerObjectType type, AccessServerObjectFlags flags, string content)
	{
		AddItem(name, type, flags, content, isServerObject: true, null);
	}

	internal void AddItem(string name, AccessServerObjectType type, AccessServerObjectFlags flags, string content, bool isServerObject)
	{
		AddItem(name, type, flags, content, isServerObject, null);
	}

	internal void AddItem(string name, AccessServerObjectType type, AccessServerObjectFlags flags, string content, bool isServerObject, string clientObjectProperties)
	{
		//IL_009f: Expected O, but got Unknown
		string text = ((!isServerObject) ? "ClientObject" : "ServerObject");
		try
		{
			SPListItem val = List.AddItem();
			((SPItem)val)["Title"] = name;
			((SPItem)val)["Type"] = (int)type;
			((SPItem)val)["Revision"] = 1;
			((SPItem)val)["Flags"] = (int)flags;
			((SPItem)val)["ClientObjectProperties"] = clientObjectProperties;
			((SPItem)val)[text] = content;
			((SPItem)val)["UniqueNameType"] = GetUniqueNameFromType(name, type);
			((SPItem)val)["Status"] = 0;
			((SPItem)val).Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULSEvent.eventAccSrv14CannotAlterMSysASO_sss.Send(BrandStrings.AccessServices, m_web.Url, ((Exception)(object)ex2).Message);
			throw;
		}
	}

	internal void AddItem(string name, string attachmentFileName, AccessServerObjectType type, byte[] attachment)
	{
		//IL_0040: Expected O, but got Unknown
		try
		{
			SPListItem val = List.AddItem();
			((SPItem)val)["Title"] = name;
			((SPItem)val)["Type"] = (int)type;
			val.Attachments.Add(attachmentFileName, attachment);
			((SPItem)val).Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULSEvent.eventAccSrv14CannotAlterMSysASO_sss.Send(BrandStrings.AccessServices, m_web.Url, ((Exception)(object)ex2).Message);
			throw;
		}
	}

	internal void DeleteItem(string name, AccessServerObjectType type, AccessServerObjectFlags flags)
	{
		//IL_005a: Expected O, but got Unknown
		try
		{
			SPListItem item = GetItem(name, type);
			if (item != null)
			{
				AccessServerObjectFlags accessServerObjectFlags = AccessServerObjectFlags.None;
				object obj = ((SPItem)item)["Flags"];
				if (obj != null)
				{
					accessServerObjectFlags = (AccessServerObjectFlags)(int)obj;
				}
				if ((accessServerObjectFlags & flags) != flags)
				{
					ULS.SendTraceTag(963392119u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "MSysASO.DeleteItem: Not deleting item '{0}' because flags don't match requested flags.", name);
				}
				else
				{
					((SPItem)item).Delete();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULSEvent.eventAccSrv14CannotAlterMSysASO_sss.Send(BrandStrings.AccessServices, m_web.Url, ((Exception)(object)ex2).Message);
			throw;
		}
	}

	internal void EnsureGuid()
	{
		EnsureGuid(force: false);
	}

	internal void EnsureGuid(bool force)
	{
		//IL_00a3: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!force && Guid.Empty != ID)
		{
			return;
		}
		SPList val2;
		try
		{
			val2 = m_web.Lists["MSysASO"];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1635347565u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "MSysAso.EnsureGuid: Could not find MSysASO from site '{0}'. The site may have been deleted by user.", m_web.Url);
			throw new MSysASOMissingException();
		}
		bool allowUnsafeUpdates = m_web.AllowUnsafeUpdates;
		m_web.AllowUnsafeUpdates = true;
		try
		{
			ID = val2.ID;
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					Update();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(1635347809u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "MSysAso.EnsureGuid: Could not update web property bag with MSysASO's GUID. {{{0}}}", ex3);
		}
		finally
		{
			m_web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal void ProcessItems(bool forceRecompile, ContentIterator.ItemsProcessor itemsProcessor, ContentIterator.ItemsProcessorErrorCallout errorCallout)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewFields = "<FieldRef Name=\"Title\"/><FieldRef Name=\"Type\"/><FieldRef Name=\"ServerObject\"/><FieldRef Name=\"ServerObjectLastCompiled\"/><FieldRef Name=\"ServerObjectLastUpdated\"/><FieldRef Name=\"ServerObjectProperties\"/><FieldRef Name=\"Status\"/><FieldRef Name=\"SupportingObjectNames\"/><FieldRef Name=\"Revision\"/><FieldRef Name=\"Attachments\"/>";
		CamlBuilder camlBuilder = new CamlBuilder();
		camlBuilder.WriteBeginWhere();
		if (forceRecompile)
		{
			camlBuilder.WriteBeginAnd();
			camlBuilder.WriteNeq("Status", (SPFieldType)1, 4);
			camlBuilder.WriteNeq("Flags", (SPFieldType)1, 1);
			camlBuilder.WriteEndAnd();
		}
		else
		{
			camlBuilder.WriteBeginOr();
			camlBuilder.WriteEq("Status", (SPFieldType)1, 0);
			camlBuilder.WriteEq("Status", (SPFieldType)1, 3);
			camlBuilder.WriteEndOr();
		}
		camlBuilder.WriteEndWhere();
		camlBuilder.WriteOrderByClause("<FieldRef Name='Type' Ascending='True'/>");
		val.IncludeMandatoryColumns = false;
		val.IncludeAttachmentUrls = true;
		val.Query = camlBuilder.ToString();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(List, val, itemsProcessor, errorCallout);
	}

	internal void ProcessItemsOfType(AccessServerObjectType objectType, AccessServerObjectFlags flag, ContentIterator.ItemsProcessor itemsProcessor, ContentIterator.ItemsProcessorErrorCallout errorCallout)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewFields = "<FieldRef Name=\"Title\"/><FieldRef Name=\"Status\"/><FieldRef Name=\"ServerObjectProperties\"/>";
		CamlBuilder camlBuilder = new CamlBuilder();
		camlBuilder.WriteBeginWhere();
		camlBuilder.WriteBeginAnd();
		camlBuilder.WriteEq("Type", (SPFieldType)1, (int)objectType);
		camlBuilder.WriteEq("Flags", (SPFieldType)1, (int)flag);
		camlBuilder.WriteEndAnd();
		camlBuilder.WriteEndWhere();
		val.IncludeMandatoryColumns = false;
		val.Query = camlBuilder.ToString();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(List, val, itemsProcessor, errorCallout);
	}

	internal void ProcessSupportingItems(IList<Dependency> dependencies, ContentIterator.ItemsProcessor itemsProcessor, ContentIterator.ItemsProcessorErrorCallout errorCallout)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		if (dependencies.Count == 0)
		{
			return;
		}
		SPQuery val = new SPQuery();
		val.ViewFields = "<FieldRef Name=\"Title\"/><FieldRef Name=\"Type\"/><FieldRef Name=\"Status\"/><FieldRef Name=\"ServerObject\"/>";
		int num = dependencies.Count;
		int num2 = Math.Min(num, 20);
		while (num > 0)
		{
			CamlBuilder camlBuilder = new CamlBuilder();
			camlBuilder.WriteBeginWhere();
			for (int i = 0; i < num2 - 1; i++)
			{
				camlBuilder.WriteBeginOr();
			}
			bool flag = true;
			int num3 = dependencies.Count - num;
			for (int j = num3; j < num3 + num2; j++)
			{
				Dependency dependency = dependencies[j];
				camlBuilder.WriteBeginAnd();
				camlBuilder.WriteEq("Title", (SPFieldType)2, dependency.Name);
				if (dependency.ObjectType == AccessServerObjectType.Entity || dependency.ObjectType == AccessServerObjectType.Query)
				{
					camlBuilder.WriteBeginOr();
					camlBuilder.WriteEq("Type", (SPFieldType)1, 0);
					camlBuilder.WriteEq("Type", (SPFieldType)1, 1);
					camlBuilder.WriteEndOr();
				}
				else
				{
					camlBuilder.WriteEq("Type", (SPFieldType)1, (int)dependency.ObjectType);
				}
				camlBuilder.WriteEndAnd();
				if (flag)
				{
					flag = false;
				}
				else
				{
					camlBuilder.WriteEndOr();
				}
			}
			camlBuilder.WriteEndWhere();
			ContentIterator contentIterator = new ContentIterator();
			val.Query = camlBuilder.ToString();
			contentIterator.ProcessListItems(List, val, itemsProcessor, errorCallout);
			num -= num2;
			num2 = Math.Min(num, 20);
		}
	}

	internal void ProcessDependingItems(string objectName, AccessServerObjectType objectType, ContentIterator.ItemsProcessor itemsProcessor, ContentIterator.ItemsProcessorErrorCallout errorCallout)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewFields = "<FieldRef Name=\"Title\"/><FieldRef Name=\"ObjectGuid\"/><FieldRef Name=\"Type\"/><FieldRef Name=\"ServerObject\"/><FieldRef Name=\"ServerObjectLastCompiled\"/><FieldRef Name=\"ServerObjectLastUpdated\"/><FieldRef Name=\"ServerObjectProperties\"/><FieldRef Name=\"Status\"/><FieldRef Name=\"Revision\"/><FieldRef Name=\"SupportingObjectNames\"/>";
		CamlBuilder camlBuilder = new CamlBuilder();
		camlBuilder.WriteBeginWhere();
		if (objectType == AccessServerObjectType.Entity || objectType == AccessServerObjectType.Query)
		{
			camlBuilder.WriteBeginOr();
			camlBuilder.WriteContains("SupportingObjectNames", (SPFieldType)3, new Dependency(objectName, AccessServerObjectType.Entity).ToString());
			camlBuilder.WriteContains("SupportingObjectNames", (SPFieldType)3, new Dependency(objectName, AccessServerObjectType.Query).ToString());
			camlBuilder.WriteEndOr();
		}
		else
		{
			camlBuilder.WriteContains("SupportingObjectNames", (SPFieldType)3, new Dependency(objectName, objectType).ToString());
		}
		camlBuilder.WriteEndWhere();
		val.Query = camlBuilder.ToString();
		ULS.SendTraceTag(1684631858u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "MSysASO.ProcessDependingItems for {0}, query: {1}.", objectName, val.Query);
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(List, val, itemsProcessor, errorCallout);
	}

	internal void ProcessSystemQueries(string objectName, AccessServerObjectType objectType, ContentIterator.ItemsProcessor itemsProcessor, ContentIterator.ItemsProcessorErrorCallout errorCallout)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		string[] array;
		switch (objectType)
		{
		default:
			return;
		case AccessServerObjectType.Report:
			array = new string[1] { "_sq_r" };
			break;
		case AccessServerObjectType.Form:
			array = new string[2] { "_sq_f", "_sq_c" };
			break;
		}
		SPQuery val = new SPQuery();
		val.ViewFields = "<FieldRef Name=\"Title\"/>";
		CamlBuilder camlBuilder = new CamlBuilder();
		camlBuilder.WriteBeginWhere();
		camlBuilder.WriteBeginAnd();
		camlBuilder.WriteEq("Type", (SPFieldType)1, 1);
		camlBuilder.WriteBeginAnd();
		if (array.Length > 1)
		{
			camlBuilder.WriteBeginOr();
		}
		for (int i = 0; i < array.Length; i++)
		{
			camlBuilder.WriteBeginsWith("Title", (SPFieldType)2, array[i] + objectName + '_');
		}
		if (array.Length > 1)
		{
			camlBuilder.WriteEndOr();
		}
		camlBuilder.WriteEq("Flags", (SPFieldType)1, 1);
		camlBuilder.WriteEndAnd();
		camlBuilder.WriteEndAnd();
		camlBuilder.WriteEndWhere();
		val.Query = camlBuilder.ToString();
		ULS.SendTraceTag(1718581049u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "MSysASO.ProcessSystemQueries: for {0}, query: {1}.", objectName, val.Query);
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(List, val, itemsProcessor, errorCallout);
	}

	internal void ProcessListsWithDataMacros(ContentIterator.ItemsProcessor itemsProcessor, ContentIterator.ItemsProcessorErrorCallout errorCallout)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		CamlBuilder camlBuilder = new CamlBuilder();
		val.ViewFields = "<FieldRef Name=\"Title\"/><FieldRef Name=\"Type\"/><FieldRef Name=\"ObjectGuid\"/>";
		camlBuilder.WriteBeginWhere();
		camlBuilder.WriteBeginAnd();
		camlBuilder.WriteEq("Type", (SPFieldType)1, 0);
		camlBuilder.WriteBeginsWith("ServerObject", (SPFieldType)2, "<?");
		camlBuilder.WriteEndAnd();
		camlBuilder.WriteEndWhere();
		val.IncludeMandatoryColumns = false;
		val.IncludeAllUserPermissions = false;
		val.IncludeAttachmentUrls = false;
		val.IncludePermissions = false;
		val.Query = camlBuilder.ToString();
		ULS.SendTraceTag(1718775864u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "MSysASO.ProcessListsWithDataMacros. Query: {0}.", val.Query);
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(List, val, itemsProcessor, errorCallout);
	}

	internal static string GetUniqueNameFromType(string name, AccessServerObjectType type)
	{
		if (type == AccessServerObjectType.Entity || type == AccessServerObjectType.Query)
		{
			return name + "/" + "Data";
		}
		return name + "/" + type;
	}
}
