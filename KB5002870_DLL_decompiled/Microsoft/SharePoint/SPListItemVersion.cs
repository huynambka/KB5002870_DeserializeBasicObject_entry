using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListItemVersion", ServerTypeId = "79840421-ed80-46f7-a6a5-00ee62576e15", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "VersionId", DeleteMethodClientName = "DeleteObject", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue_Client")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPListItemVersion
{
	private SPListItemVersionCollection m_ItemVersions;

	private int m_iIndex;

	private SPWeb m_Web;

	private static readonly Guid FieldValuesDisableKillSwitch = new Guid("9519cbce-bff5-4f1c-91fc-012e6d73d4d1");

	public SPListItem ListItem => m_ItemVersions.ListItem;

	[ClientCallable]
	public int VersionId => (int)this["_UIVersion"];

	[ClientCallable]
	public string VersionLabel
	{
		get
		{
			int versionId = VersionId;
			return (versionId / SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + '.' + (versionId % SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
		}
	}

	[ClientCallable]
	public DateTime Created => (DateTime)GetValue("Modified");

	public SPFieldUserValue CreatedBy
	{
		get
		{
			string fieldValue = (string)GetValue("Editor");
			return new SPFieldUserValue(m_Web, fieldValue);
		}
	}

	[ClientCallable(Name = "CreatedBy")]
	internal SPUser CreatedBy_Client => CreatedBy.User;

	[PoundPercentUnsafe(ID = "2cb1206a-d63a-45d9-8926-b4334ef89bc5", AlternateNotImplemented = true)]
	public string Url
	{
		get
		{
			if (IsCurrentVersion)
			{
				return ListItem.Url;
			}
			StringBuilder stringBuilder = new StringBuilder("_vti_history/");
			stringBuilder.Append(VersionId);
			stringBuilder.Append('/');
			stringBuilder.Append(ListItem.Url);
			return stringBuilder.ToString();
		}
	}

	public object this[int index] => GetValue(m_ItemVersions.GetFieldObjectForColumnNumber(index), index, bRaw: false);

	public object this[string fieldName] => GetValue(fieldName);

	public object this[Guid fieldId]
	{
		get
		{
			SPField fieldById = Fields.GetFieldById(fieldId, bThrowException: true);
			return GetValue(fieldById, -1, bRaw: false);
		}
	}

	internal string[] FieldNames => ListItem.FieldNames;

	[ClientCallable]
	public SPFieldCollection Fields => ListItem.ParentList.Fields;

	[ClientCallable]
	public bool IsCurrentVersion => (bool)this["_IsCurrentVersion"];

	public SPFileLevel Level
	{
		get
		{
			int num = (int)this["_Level"];
			return (SPFileLevel)num;
		}
	}

	internal string CanonicalId => SPObjectFactory.GetListItemVersionCanonicalId(this);

	[ClientCallable]
	public SPFileVersion FileVersion
	{
		get
		{
			if (ListItem != null && ListItem.File != null)
			{
				return ListItem.File.Versions.GetVersionFromID(VersionId);
			}
			return null;
		}
	}

	internal SPListItemVersion(SPListItemVersionCollection itemversions, int iIndex)
	{
		m_ItemVersions = itemversions;
		m_iIndex = iIndex;
		m_Web = m_ItemVersions.Web;
	}

	internal static string VersionLabelFromId(int Id)
	{
		return (Id / SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + '.' + (Id % SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
	}

	internal object GetFieldValue_Client(string fieldName)
	{
		if (!SPKillSwitch.IsActivated(FieldValuesDisableKillSwitch, "08/28/2017", "ContentStore - Disable FieldValues CSOM Property"))
		{
			SPField field = Fields.GetField(fieldName);
			object obj = GetValue(field, -1, bRaw: false);
			string strValue = obj as string;
			SPListItemCollection listItems = ListItem.ListItems;
			return SPListItem.FormatFieldValue(field, ref obj, strValue, listItems);
		}
		return null;
	}

	internal object GetValue(string strName)
	{
		SPField field = Fields.GetField(strName);
		return GetValue(field, -1, bRaw: false);
	}

	private object GetValue(SPField fld, int columnNumber, bool bRaw)
	{
		string internalName = fld.InternalName;
		if (SPFieldType.Computed == fld.Type && fld.FieldReferences == null)
		{
			return string.Empty;
		}
		object obj = null;
		obj = ((columnNumber < 0) ? m_ItemVersions.GetRawValue(internalName, m_iIndex) : m_ItemVersions.GetRawValue(columnNumber, m_iIndex));
		if (obj == DBNull.Value)
		{
			return null;
		}
		if (bRaw)
		{
			return obj;
		}
		return SPListItem.ValueFromSafeArrayObject(obj, fld);
	}

	[ClientCallableExceptionConstraint(FixedId = "accessdenied", Condition = "User does not have permissions to update this file version.", ErrorType = typeof(UnauthorizedAccessException))]
	[ClientCallableExceptionConstraint(FixedId = "notsupported", ErrorCode = -2147024846, Condition = "Recycle bin is disabled.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		DeleteCore(DeleteOp.Delete);
	}

	public void Recycle()
	{
		DeleteCore(DeleteOp.Recycle);
	}

	private void DeleteCore(DeleteOp deleteOp)
	{
		if (IsCurrentVersion)
		{
			throw new SPException(SPResource.GetString("CannotDeleteCurrentVersion"));
		}
		m_Web.Request.DeleteListItemVersion(m_Web.Url, ListItem.ParentList.InternalName, ListItem.ID, VersionId, (uint)deleteOp);
		m_ItemVersions.Dirty();
	}
}
