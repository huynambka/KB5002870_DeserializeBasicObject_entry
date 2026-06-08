using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001520 RID: 5408
	[SubsetCallableType]
	[ClientCallableType(Name = "ListItemVersionCollection", ServerTypeId = "00f9666d-f344-4c6d-a5d7-b2a2e73cd799", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPListItemVersion))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPListItemVersionCollection : SPBaseCollection
	{
		// Token: 0x0600DD4A RID: 56650 RVA: 0x0057208C File Offset: 0x0057028C
		internal SPListItemVersionCollection(SPWeb web, SPListItem item)
		{
			this.m_Web = web;
			this.m_Item = item;
		}

		// Token: 0x17004410 RID: 17424
		// (get) Token: 0x0600DD4B RID: 56651 RVA: 0x005720A2 File Offset: 0x005702A2
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x17004411 RID: 17425
		// (get) Token: 0x0600DD4C RID: 56652 RVA: 0x005720AA File Offset: 0x005702AA
		public SPListItem ListItem
		{
			get
			{
				return this.m_Item;
			}
		}

		// Token: 0x17004412 RID: 17426
		// (get) Token: 0x0600DD4D RID: 56653 RVA: 0x005720B2 File Offset: 0x005702B2
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureVersionsData();
				return this.m_cVersions;
			}
		}

		// Token: 0x17004413 RID: 17427
		public SPListItemVersion this[int iIndex]
		{
			get
			{
				this.EnsureVersionsData();
				if (iIndex < 0 || iIndex >= this.m_cVersions)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPListItemVersion(this, iIndex);
			}
		}

		// Token: 0x17004414 RID: 17428
		private object this[int iColumn, int iIndex]
		{
			get
			{
				this.EnsureVersionsData();
				if (iIndex < 0 || iIndex >= this.m_cVersions)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (iColumn < 0 || iColumn >= this.m_cColumns)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.m_arrItemVersionsData[iColumn, iIndex];
			}
		}

		// Token: 0x0600DD50 RID: 56656 RVA: 0x0057211D File Offset: 0x0057031D
		internal override object ItemAtIndex(int iIndex)
		{
			this.EnsureVersionsData();
			return this[iIndex];
		}

		// Token: 0x17004415 RID: 17429
		// (get) Token: 0x0600DD51 RID: 56657 RVA: 0x0057212C File Offset: 0x0057032C
		internal override bool IsDirty
		{
			get
			{
				return null == this.m_mapFields;
			}
		}

		// Token: 0x0600DD52 RID: 56658 RVA: 0x00572137 File Offset: 0x00570337
		internal void Dirty()
		{
			this.m_cVersions = 0;
			this.m_arrItemVersionsData = null;
			this.m_mapFields = null;
			this.m_mapIdToVersion = null;
		}

		// Token: 0x0600DD53 RID: 56659 RVA: 0x00572155 File Offset: 0x00570355
		internal override void Undirty()
		{
			this.EnsureVersionsData();
		}

		// Token: 0x0600DD54 RID: 56660 RVA: 0x0057215D File Offset: 0x0057035D
		internal SPField GetFieldObjectForColumnNumber(int iCol)
		{
			this.EnsureVersionsData();
			return this.m_mapFields.GetFieldObject(iCol);
		}

		// Token: 0x0600DD55 RID: 56661 RVA: 0x00572174 File Offset: 0x00570374
		internal object GetRawValue(string fieldname, int iIndex)
		{
			this.EnsureVersionsData();
			try
			{
				int columnNumber = this.m_mapFields.GetColumnNumber(fieldname);
				return this.GetRawValue(columnNumber, iIndex);
			}
			catch (ArgumentException)
			{
			}
			return null;
		}

		// Token: 0x0600DD56 RID: 56662 RVA: 0x005721B8 File Offset: 0x005703B8
		internal object GetRawValue(int iCol, int iIndex)
		{
			this.EnsureVersionsData();
			if (iIndex < 0 || iIndex >= this.m_cVersions)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (iCol < 0 || iCol >= this.m_cColumns)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.m_arrItemVersionsData[iCol, iIndex];
		}

		// Token: 0x0600DD57 RID: 56663 RVA: 0x005721F4 File Offset: 0x005703F4
		private void EnsureFields()
		{
			if (this.m_scFields != null)
			{
				return;
			}
			this.m_scFields = new StringCollection();
			foreach (object obj in this.m_Item.ParentList.Fields)
			{
				SPField spfield = (SPField)obj;
				if (spfield.Type != SPFieldType.Computed && spfield.Type != SPFieldType.PageSeparator)
				{
					this.m_scFields.Add(spfield.InternalName);
				}
			}
		}

		// Token: 0x0600DD58 RID: 56664 RVA: 0x0057228C File Offset: 0x0057048C
		private void EnsureQuery()
		{
			if (this.m_Query != null)
			{
				return;
			}
			this.EnsureFields();
			this.m_Query = new SPQuery();
			this.m_Query.List = this.m_Item.ParentList;
			this.m_Query.DatesInUtc = true;
			this.m_Query.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			this.m_Query.MeetingInstanceId = -1;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in this.m_scFields)
			{
				stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", text);
			}
			this.m_Query.ViewFields = stringBuilder.ToString();
			stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"integer\">");
			stringBuilder.Append(this.m_Item["ID"].ToString());
			stringBuilder.Append("</Value></Eq></Where><OrderBy><FieldRef Name=\"_UIVersion\" Ascending=\"FALSE\"/></OrderBy>");
			this.m_Query.Query = stringBuilder.ToString();
		}

		// Token: 0x0600DD59 RID: 56665 RVA: 0x005723A0 File Offset: 0x005705A0
		private void EnsureVersionsData()
		{
			if (this.m_mapFields != null)
			{
				return;
			}
			if (this.m_Item.HasExternalDataSource)
			{
				this.m_cVersions = 0;
				this.m_cColumns = 0;
				this.m_arrItemVersionsData = null;
				this.m_mapFields = new SPFieldMap(this.m_Item.ParentList, string.Empty);
				return;
			}
			this.EnsureQuery();
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			SPStringCallback spstringCallback = new SPStringCallback();
			SPRequest request = this.m_Web.Request;
			request.SetVar(this.m_Web.Url, "IncludeVersions", "TRUE");
			request.SetVar(this.m_Web.Url, "ExpandUserField", "TRUE");
			if (this.m_Query.MeetingInstanceId != -3)
			{
				request.SetVar(this.m_Web.Url, "InstanceID", this.m_Query.MeetingInstanceId.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				request.SetVar(this.m_Web.Url, "InstanceID", null);
				if (SPMeeting.IsMeetingWorkspaceWeb(this.m_Web))
				{
					this.m_Web.MeetingInformation.InitInstanceInfo();
				}
			}
			bool flag = false;
			this.m_Web.Request.GetListItemDataWithCallback(this.m_Web.Url, this.m_Query.List.InternalName, null, this.m_Query.ViewXml, this.m_Query.SafeArrayFlags, sp2DSafeArrayWriter, null, spstringCallback, out flag);
			this.m_cVersions = sp2DSafeArrayWriter.RowCount;
			this.m_cColumns = sp2DSafeArrayWriter.ColumnCount;
			this.m_arrItemVersionsData = sp2DSafeArrayWriter.DataArray;
			this.m_mapFields = new SPFieldMap(this.m_Item.ParentList, spstringCallback.StringResult);
		}

		// Token: 0x0600DD5A RID: 56666 RVA: 0x00572548 File Offset: 0x00570748
		private void EnsureVersionsMap()
		{
			if (this.m_mapIdToVersion != null)
			{
				return;
			}
			this.EnsureVersionsData();
			int columnNumber = this.m_mapFields.GetColumnNumber("_UIVersion");
			this.m_mapIdToVersion = new Hashtable();
			for (int i = 0; i < this.m_cVersions; i++)
			{
				int num = Convert.ToInt32(this.m_arrItemVersionsData[columnNumber, i], CultureInfo.InvariantCulture);
				this.m_mapIdToVersion[num] = i;
			}
		}

		// Token: 0x0600DD5B RID: 56667 RVA: 0x005725C0 File Offset: 0x005707C0
		public SPListItemVersion GetVersionFromLabel(string versionLabel)
		{
			int num = SPListItemVersionCollection.ParseVersion(versionLabel);
			return this.GetVersionFromID(num);
		}

		// Token: 0x0600DD5C RID: 56668 RVA: 0x005725DC File Offset: 0x005707DC
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		public SPListItemVersion GetVersionFromID(int versionId)
		{
			this.EnsureVersionsMap();
			object obj = this.m_mapIdToVersion[versionId];
			if (obj == null)
			{
				return null;
			}
			int num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			return this[num];
		}

		// Token: 0x0600DD5D RID: 56669 RVA: 0x00572619 File Offset: 0x00570819
		public void DeleteAll()
		{
			this.m_Web.Request.DeleteAllListItemVersions(this.m_Web.Url, this.m_Item.ParentList.InternalName, this.m_Item.ID, 3U);
			this.Dirty();
		}

		// Token: 0x0600DD5E RID: 56670 RVA: 0x00572658 File Offset: 0x00570858
		public void RecycleAll()
		{
			this.m_Web.Request.DeleteAllListItemVersions(this.m_Web.Url, this.m_Item.ParentList.InternalName, this.m_Item.ID, 4U);
			this.Dirty();
		}

		// Token: 0x0600DD5F RID: 56671 RVA: 0x00572698 File Offset: 0x00570898
		public void RestoreByLabel(string versionLabel)
		{
			int num = SPListItemVersionCollection.ParseVersion(versionLabel);
			this.RestoreByID(num);
		}

		// Token: 0x0600DD60 RID: 56672 RVA: 0x005726B3 File Offset: 0x005708B3
		public void RestoreByID(int versionId)
		{
			this.RestoreByIDInternal(versionId, false);
		}

		// Token: 0x0600DD61 RID: 56673 RVA: 0x005726C0 File Offset: 0x005708C0
		internal void RestoreByIDInternal(int versionId, bool bWorkflowTask)
		{
			this.EnsureVersionsMap();
			object obj = this.m_mapIdToVersion[versionId];
			if (obj == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			int num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			this.RestoreInternal(num, bWorkflowTask);
		}

		// Token: 0x0600DD62 RID: 56674 RVA: 0x00572702 File Offset: 0x00570902
		public void Restore(int iIndex)
		{
			this.RestoreInternal(iIndex, false);
		}

		// Token: 0x0600DD63 RID: 56675 RVA: 0x0057270C File Offset: 0x0057090C
		internal void RestoreInternal(int iIndex, bool bWorkflowTask)
		{
			if (iIndex < 0 || iIndex >= this.m_cVersions)
			{
				throw new ArgumentOutOfRangeException();
			}
			List<string> list = new List<string>();
			foreach (object obj in this.m_Item.ParentList.Fields)
			{
				SPField spfield = (SPField)obj;
				SPBusinessDataField spbusinessDataField = spfield as SPBusinessDataField;
				if (spbusinessDataField != null)
				{
					list.Add(spbusinessDataField.RelatedField);
					string property = spbusinessDataField.GetProperty("SecondaryFieldWssNames");
					if (!string.IsNullOrEmpty(property))
					{
						string[] array = BdcClientUtil.SplitStrings(property);
						if (array != null)
						{
							list.AddRange(array);
						}
					}
				}
			}
			foreach (object obj2 in this.m_Item.ParentList.Fields)
			{
				SPField spfield2 = (SPField)obj2;
				if (spfield2.Id == SPBuiltInFieldId.ContentType || (!spfield2.ReadOnlyField && spfield2.Type != SPFieldType.Attachments && spfield2.Type != SPFieldType.Computed) || list.Contains(spfield2.InternalName))
				{
					string internalName = spfield2.InternalName;
					try
					{
						object obj3 = this.GetRawValue(internalName, iIndex);
						obj3 = SPListItem.ValueFromSafeArrayObject(obj3, spfield2);
						this.m_Item[internalName] = obj3;
					}
					catch (SPException)
					{
					}
					catch (ArgumentException)
					{
					}
				}
			}
			this.m_Item.ListItems.QueryInternal.DatesInUtc = true;
			if (bWorkflowTask)
			{
				SPField spfield3 = this.m_Item.ParentList.Fields[SPBuiltInFieldId.WorkflowVersion];
				string internalName2 = spfield3.InternalName;
				object obj4 = this.GetRawValue(internalName2, iIndex);
				obj4 = SPListItem.ValueFromSafeArrayObject(obj4, spfield3);
				this.m_Item[internalName2] = obj4;
				this.m_Item.SystemUpdate();
			}
			else
			{
				this.m_Item.Update();
			}
			this.Dirty();
		}

		// Token: 0x0600DD64 RID: 56676 RVA: 0x00572930 File Offset: 0x00570B30
		internal static int ParseVersion(string versionLabel)
		{
			string[] array = versionLabel.Split(new char[] { '.' });
			int num = 0;
			int num2 = int.Parse(array[0], CultureInfo.InvariantCulture);
			if (array.Length > 1)
			{
				num = int.Parse(array[1], CultureInfo.InvariantCulture);
			}
			return num2 * SPListItem.MAX_MINORVERSION + num;
		}

		// Token: 0x04008B5B RID: 35675
		private SPWeb m_Web;

		// Token: 0x04008B5C RID: 35676
		private SPListItem m_Item;

		// Token: 0x04008B5D RID: 35677
		private StringCollection m_scFields;

		// Token: 0x04008B5E RID: 35678
		private SPQuery m_Query;

		// Token: 0x04008B5F RID: 35679
		private int m_cVersions;

		// Token: 0x04008B60 RID: 35680
		private int m_cColumns;

		// Token: 0x04008B61 RID: 35681
		private object[,] m_arrItemVersionsData;

		// Token: 0x04008B62 RID: 35682
		private SPFieldMap m_mapFields;

		// Token: 0x04008B63 RID: 35683
		private Hashtable m_mapIdToVersion;
	}
}
