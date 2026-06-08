using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200151F RID: 5407
	[ClientCallableType(Name = "ListItemVersion", ServerTypeId = "79840421-ed80-46f7-a6a5-00ee62576e15", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "VersionId", DeleteMethodClientName = "DeleteObject", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue_Client")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPListItemVersion
	{
		// Token: 0x0600DD31 RID: 56625 RVA: 0x00571CB2 File Offset: 0x0056FEB2
		internal SPListItemVersion(SPListItemVersionCollection itemversions, int iIndex)
		{
			this.m_ItemVersions = itemversions;
			this.m_iIndex = iIndex;
			this.m_Web = this.m_ItemVersions.Web;
		}

		// Token: 0x17004400 RID: 17408
		// (get) Token: 0x0600DD32 RID: 56626 RVA: 0x00571CD9 File Offset: 0x0056FED9
		public SPListItem ListItem
		{
			get
			{
				return this.m_ItemVersions.ListItem;
			}
		}

		// Token: 0x17004401 RID: 17409
		// (get) Token: 0x0600DD33 RID: 56627 RVA: 0x00571CE6 File Offset: 0x0056FEE6
		[ClientCallable]
		public int VersionId
		{
			get
			{
				return (int)this["_UIVersion"];
			}
		}

		// Token: 0x17004402 RID: 17410
		// (get) Token: 0x0600DD34 RID: 56628 RVA: 0x00571CF8 File Offset: 0x0056FEF8
		[ClientCallable]
		public string VersionLabel
		{
			get
			{
				int versionId = this.VersionId;
				return (versionId / SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + '.' + (versionId % SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x0600DD35 RID: 56629 RVA: 0x00571D40 File Offset: 0x0056FF40
		internal static string VersionLabelFromId(int Id)
		{
			return (Id / SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + '.' + (Id % SPListItem.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x17004403 RID: 17411
		// (get) Token: 0x0600DD36 RID: 56630 RVA: 0x00571D81 File Offset: 0x0056FF81
		[ClientCallable]
		public DateTime Created
		{
			get
			{
				return (DateTime)this.GetValue("Modified");
			}
		}

		// Token: 0x17004404 RID: 17412
		// (get) Token: 0x0600DD37 RID: 56631 RVA: 0x00571D94 File Offset: 0x0056FF94
		public SPFieldUserValue CreatedBy
		{
			get
			{
				string text = (string)this.GetValue("Editor");
				return new SPFieldUserValue(this.m_Web, text);
			}
		}

		// Token: 0x17004405 RID: 17413
		// (get) Token: 0x0600DD38 RID: 56632 RVA: 0x00571DBE File Offset: 0x0056FFBE
		[ClientCallable(Name = "CreatedBy")]
		internal SPUser CreatedBy_Client
		{
			get
			{
				return this.CreatedBy.User;
			}
		}

		// Token: 0x17004406 RID: 17414
		// (get) Token: 0x0600DD39 RID: 56633 RVA: 0x00571DCC File Offset: 0x0056FFCC
		[PoundPercentUnsafe(ID = "2cb1206a-d63a-45d9-8926-b4334ef89bc5", AlternateNotImplemented = true)]
		public string Url
		{
			get
			{
				if (this.IsCurrentVersion)
				{
					return this.ListItem.Url;
				}
				StringBuilder stringBuilder = new StringBuilder("_vti_history/");
				stringBuilder.Append(this.VersionId);
				stringBuilder.Append('/');
				stringBuilder.Append(this.ListItem.Url);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17004407 RID: 17415
		public object this[int index]
		{
			get
			{
				return this.GetValue(this.m_ItemVersions.GetFieldObjectForColumnNumber(index), index, false);
			}
		}

		// Token: 0x17004408 RID: 17416
		public object this[string fieldName]
		{
			get
			{
				return this.GetValue(fieldName);
			}
		}

		// Token: 0x17004409 RID: 17417
		public object this[Guid fieldId]
		{
			get
			{
				SPField fieldById = this.Fields.GetFieldById(fieldId, true);
				return this.GetValue(fieldById, -1, false);
			}
		}

		// Token: 0x0600DD3D RID: 56637 RVA: 0x00571E6C File Offset: 0x0057006C
		internal object GetFieldValue_Client(string fieldName)
		{
			if (!SPKillSwitch.IsActivated(SPListItemVersion.FieldValuesDisableKillSwitch, "08/28/2017", "ContentStore - Disable FieldValues CSOM Property"))
			{
				SPField field = this.Fields.GetField(fieldName);
				object value = this.GetValue(field, -1, false);
				string text = value as string;
				SPListItemCollection listItems = this.ListItem.ListItems;
				return SPListItem.FormatFieldValue(field, ref value, text, listItems);
			}
			return null;
		}

		// Token: 0x1700440A RID: 17418
		// (get) Token: 0x0600DD3E RID: 56638 RVA: 0x00571EC5 File Offset: 0x005700C5
		internal string[] FieldNames
		{
			get
			{
				return this.ListItem.FieldNames;
			}
		}

		// Token: 0x1700440B RID: 17419
		// (get) Token: 0x0600DD3F RID: 56639 RVA: 0x00571ED2 File Offset: 0x005700D2
		[ClientCallable]
		public SPFieldCollection Fields
		{
			get
			{
				return this.ListItem.ParentList.Fields;
			}
		}

		// Token: 0x1700440C RID: 17420
		// (get) Token: 0x0600DD40 RID: 56640 RVA: 0x00571EE4 File Offset: 0x005700E4
		[ClientCallable]
		public bool IsCurrentVersion
		{
			get
			{
				return (bool)this["_IsCurrentVersion"];
			}
		}

		// Token: 0x1700440D RID: 17421
		// (get) Token: 0x0600DD41 RID: 56641 RVA: 0x00571F04 File Offset: 0x00570104
		public SPFileLevel Level
		{
			get
			{
				int num = (int)this["_Level"];
				return (SPFileLevel)num;
			}
		}

		// Token: 0x1700440E RID: 17422
		// (get) Token: 0x0600DD42 RID: 56642 RVA: 0x00571F24 File Offset: 0x00570124
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetListItemVersionCanonicalId(this);
			}
		}

		// Token: 0x1700440F RID: 17423
		// (get) Token: 0x0600DD43 RID: 56643 RVA: 0x00571F2C File Offset: 0x0057012C
		[ClientCallable]
		public SPFileVersion FileVersion
		{
			get
			{
				if (this.ListItem != null && this.ListItem.File != null)
				{
					return this.ListItem.File.Versions.GetVersionFromID(this.VersionId);
				}
				return null;
			}
		}

		// Token: 0x0600DD44 RID: 56644 RVA: 0x00571F60 File Offset: 0x00570160
		internal object GetValue(string strName)
		{
			SPField field = this.Fields.GetField(strName);
			return this.GetValue(field, -1, false);
		}

		// Token: 0x0600DD45 RID: 56645 RVA: 0x00571F84 File Offset: 0x00570184
		private object GetValue(SPField fld, int columnNumber, bool bRaw)
		{
			string internalName = fld.InternalName;
			if (SPFieldType.Computed == fld.Type && fld.FieldReferences == null)
			{
				return string.Empty;
			}
			object obj;
			if (columnNumber >= 0)
			{
				obj = this.m_ItemVersions.GetRawValue(columnNumber, this.m_iIndex);
			}
			else
			{
				obj = this.m_ItemVersions.GetRawValue(internalName, this.m_iIndex);
			}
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

		// Token: 0x0600DD46 RID: 56646 RVA: 0x00571FF4 File Offset: 0x005701F4
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", Condition = "User does not have permissions to update this file version.", ErrorType = typeof(UnauthorizedAccessException))]
		[ClientCallableExceptionConstraint(FixedId = "notsupported", ErrorCode = -2147024846, Condition = "Recycle bin is disabled.", ErrorType = typeof(SPException))]
		public void Delete()
		{
			this.DeleteCore(DeleteOp.Delete);
		}

		// Token: 0x0600DD47 RID: 56647 RVA: 0x00571FFD File Offset: 0x005701FD
		public void Recycle()
		{
			this.DeleteCore(DeleteOp.Recycle);
		}

		// Token: 0x0600DD48 RID: 56648 RVA: 0x00572008 File Offset: 0x00570208
		private void DeleteCore(DeleteOp deleteOp)
		{
			if (this.IsCurrentVersion)
			{
				throw new SPException(SPResource.GetString("CannotDeleteCurrentVersion", new object[0]));
			}
			this.m_Web.Request.DeleteListItemVersion(this.m_Web.Url, this.ListItem.ParentList.InternalName, this.ListItem.ID, this.VersionId, (uint)deleteOp);
			this.m_ItemVersions.Dirty();
		}

		// Token: 0x04008B57 RID: 35671
		private SPListItemVersionCollection m_ItemVersions;

		// Token: 0x04008B58 RID: 35672
		private int m_iIndex;

		// Token: 0x04008B59 RID: 35673
		private SPWeb m_Web;

		// Token: 0x04008B5A RID: 35674
		private static readonly Guid FieldValuesDisableKillSwitch = new Guid("9519cbce-bff5-4f1c-91fc-012e6d73d4d1");
	}
}
