using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200148C RID: 5260
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFieldIndexCollection : SPBaseCollection
	{
		// Token: 0x0600D4DF RID: 54495 RVA: 0x005455D1 File Offset: 0x005437D1
		internal SPFieldIndexCollection(SPList list)
		{
			this.m_list = list;
		}

		// Token: 0x0600D4E0 RID: 54496 RVA: 0x005455E8 File Offset: 0x005437E8
		private Guid Add(ArrayList fields)
		{
			if (fields == null)
			{
				throw new ArgumentNullException("fields");
			}
			if (this.Count >= SPFieldIndexCollection.Capacity)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (fields.Count == 1)
			{
				Guid guid = this.IndexOneField(fields[0], true);
				if (guid == Guid.Empty)
				{
					throw new ArgumentException();
				}
				this.MakeDirty();
				return guid;
			}
			else
			{
				if (fields.Count != 2)
				{
					throw new ArgumentException();
				}
				Guid guid2 = Guid.NewGuid();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Index ID=\"");
				stringBuilder.Append(guid2.ToString("B").ToUpper(CultureInfo.InvariantCulture));
				stringBuilder.Append("\">");
				int i = 0;
				while (i < fields.Count)
				{
					object obj = fields[i];
					SPField fieldObject = this.GetFieldObject(obj);
					if (fieldObject == null)
					{
						throw new ArgumentException();
					}
					SPFieldType spfieldType = fieldObject.Type;
					if (spfieldType == SPFieldType.Invalid)
					{
						SPFieldTypeDefinition fieldTypeDefinition = fieldObject.FieldTypeDefinition;
						try
						{
							spfieldType = (SPFieldType)Enum.Parse(typeof(SPFieldType), fieldTypeDefinition.BaseRenderingTypeName);
						}
						catch (ArgumentException)
						{
						}
					}
					switch (spfieldType)
					{
					case SPFieldType.Integer:
					case SPFieldType.Boolean:
					case SPFieldType.Number:
					case SPFieldType.Currency:
					case SPFieldType.User:
					case SPFieldType.ContentTypeId:
						break;
					case SPFieldType.Text:
					case SPFieldType.Note:
					case SPFieldType.Counter:
					case SPFieldType.Choice:
					case SPFieldType.URL:
					case SPFieldType.Computed:
					case SPFieldType.Threading:
					case SPFieldType.Guid:
					case SPFieldType.MultiChoice:
					case SPFieldType.GridChoice:
					case SPFieldType.Calculated:
					case SPFieldType.File:
					case SPFieldType.Attachments:
					case SPFieldType.Recurrence:
					case SPFieldType.CrossProjectLink:
					case SPFieldType.ModStat:
					case SPFieldType.Error:
					case SPFieldType.PageSeparator:
					case SPFieldType.ThreadIndex:
					case SPFieldType.WorkflowStatus:
					case SPFieldType.AllDayEvent:
					case SPFieldType.WorkflowEventType:
					case SPFieldType.Geolocation:
						goto IL_01B9;
					case SPFieldType.DateTime:
						if (i == 0)
						{
							throw new ArgumentException();
						}
						break;
					case SPFieldType.Lookup:
					{
						SPFieldLookup spfieldLookup = (SPFieldLookup)fieldObject;
						if (spfieldLookup != null && (spfieldLookup.AllowMultipleValues || spfieldLookup.CountRelated))
						{
							throw new ArgumentException();
						}
						break;
					}
					default:
						goto IL_01B9;
					}
					stringBuilder.Append("<FieldRef ID=\"");
					stringBuilder.Append(fieldObject.Id.ToString("B").ToUpper(CultureInfo.InvariantCulture));
					stringBuilder.Append("\" />");
					i++;
					continue;
					IL_01B9:
					throw new ArgumentException();
				}
				stringBuilder.Append("</Index>");
				string text = stringBuilder.ToString();
				this.Request.AddOrDeleteCompoundFieldIndex(this.m_list.Lists.Web.Url, this.m_list.InternalName, text, null);
				this.MakeDirty();
				this.m_list.DirtyProps();
				return guid2;
			}
		}

		// Token: 0x0600D4E1 RID: 54497 RVA: 0x00545868 File Offset: 0x00543A68
		public Guid Add(SPField field)
		{
			return this.Add(field, false);
		}

		// Token: 0x0600D4E2 RID: 54498 RVA: 0x00545874 File Offset: 0x00543A74
		internal Guid Add(SPField field, bool autoIndexed)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (this.Count >= SPFieldIndexCollection.Capacity)
			{
				throw new ArgumentOutOfRangeException();
			}
			Guid guid = this.IndexOneField(field, true, autoIndexed);
			if (guid == Guid.Empty)
			{
				throw new ArgumentException();
			}
			return guid;
		}

		// Token: 0x0600D4E3 RID: 54499 RVA: 0x005458C0 File Offset: 0x00543AC0
		internal Guid Add(SPField field, TimeSpan? duration)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (this.Count >= SPFieldIndexCollection.Capacity)
			{
				throw new ArgumentOutOfRangeException();
			}
			DateTime? dateTime = ((duration == null) ? null : (DateTime.UtcNow + duration));
			Guid guid = this.IndexOneField(field, true, true, dateTime);
			if (guid == Guid.Empty)
			{
				throw new ArgumentException();
			}
			return guid;
		}

		// Token: 0x0600D4E4 RID: 54500 RVA: 0x00545954 File Offset: 0x00543B54
		public Guid Add(SPField primaryField, SPField secondaryField)
		{
			if (primaryField == null)
			{
				throw new ArgumentNullException("primaryField");
			}
			if (secondaryField == null)
			{
				throw new ArgumentNullException("secondaryField");
			}
			if (primaryField.Id.Equals(secondaryField.Id))
			{
				throw new ArgumentException();
			}
			if (this.Count >= SPFieldIndexCollection.Capacity)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.Add(new ArrayList(2) { primaryField, secondaryField });
		}

		// Token: 0x0600D4E5 RID: 54501 RVA: 0x005459CC File Offset: 0x00543BCC
		internal static bool AddAsXml(SPWeb web, SPList list, string strDeploymentXml)
		{
			bool flag = true;
			string internalName = list.InternalName;
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			try
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(strDeploymentXml, XmlNodeType.Element, null))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					if (!xmlTextReader.Read())
					{
						return false;
					}
					xmlTextReader.ReadStartElement("FieldIndexes");
					while (!xmlTextReader.EOF)
					{
						if (xmlTextReader.NodeType == XmlNodeType.EndElement)
						{
							if (xmlTextReader.Name != "FieldIndexes")
							{
								return false;
							}
							break;
						}
						else
						{
							if (xmlTextReader.NodeType != XmlNodeType.Element)
							{
								return false;
							}
							if (xmlTextReader.Name != "Index")
							{
								return false;
							}
							string attribute = xmlTextReader.GetAttribute("ID");
							string text = xmlTextReader.ReadOuterXml();
							if (string.IsNullOrEmpty(text))
							{
								return false;
							}
							if (string.IsNullOrEmpty(attribute))
							{
								flag = false;
							}
							else
							{
								try
								{
									Guid guid = new Guid(attribute);
									dictionary[guid] = text;
								}
								catch (FormatException)
								{
									flag = false;
								}
							}
						}
					}
				}
				Dictionary<Guid, bool> dictionary2 = new Dictionary<Guid, bool>();
				foreach (object obj in list.FieldIndexes)
				{
					SPFieldIndex spfieldIndex = (SPFieldIndex)obj;
					if (spfieldIndex.FieldCount >= 2)
					{
						if (dictionary.ContainsKey(spfieldIndex.Id))
						{
							dictionary.Remove(spfieldIndex.Id);
						}
						else
						{
							dictionary2[spfieldIndex.Id] = true;
						}
					}
				}
				foreach (Guid guid2 in dictionary2.Keys)
				{
					SPFieldIndex fieldIndexById = list.FieldIndexes.GetFieldIndexById(guid2, false);
					if (fieldIndexById != null)
					{
						fieldIndexById.Delete();
					}
				}
				foreach (string text2 in dictionary.Values)
				{
					web.Request.AddOrDeleteCompoundFieldIndex(web.Url, internalName, text2, null);
				}
			}
			catch (XmlException)
			{
				return false;
			}
			return flag;
		}

		// Token: 0x0600D4E6 RID: 54502 RVA: 0x00545C80 File Offset: 0x00543E80
		private Guid IndexOneField(object field, bool bIndexed)
		{
			return this.IndexOneField(field, bIndexed, false, null);
		}

		// Token: 0x0600D4E7 RID: 54503 RVA: 0x00545CA0 File Offset: 0x00543EA0
		private Guid IndexOneField(object field, bool bIndexed, bool bAutoIndexed)
		{
			return this.IndexOneField(field, bIndexed, bAutoIndexed, null);
		}

		// Token: 0x0600D4E8 RID: 54504 RVA: 0x00545CC0 File Offset: 0x00543EC0
		private Guid IndexOneField(object field, bool bIndexed, bool bAutoIndexed, DateTime? expiration)
		{
			SPField fieldObject = this.GetFieldObject(field);
			if (fieldObject == null)
			{
				return Guid.Empty;
			}
			fieldObject.SetFieldIndexedValues(bIndexed, bAutoIndexed, expiration);
			fieldObject.Update();
			return fieldObject.Id;
		}

		// Token: 0x17004103 RID: 16643
		// (get) Token: 0x0600D4E9 RID: 54505 RVA: 0x00545CF4 File Offset: 0x00543EF4
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureIndexesSafeArray();
				return this.m_arrCmpFldIx.Count;
			}
		}

		// Token: 0x17004104 RID: 16644
		public SPFieldIndex this[int index]
		{
			get
			{
				this.EnsureIndexesSafeArray();
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (index >= this.m_arrCmpFldIx.Count)
				{
					throw new ArgumentException();
				}
				return (SPFieldIndex)this.m_arrCmpFldIx[index];
			}
		}

		// Token: 0x17004105 RID: 16645
		public SPFieldIndex this[Guid uniqueId]
		{
			get
			{
				return this.GetFieldIndexById(uniqueId, true);
			}
		}

		// Token: 0x0600D4EC RID: 54508 RVA: 0x00545D48 File Offset: 0x00543F48
		internal SPFieldIndex GetFieldIndexById(Guid uniqueId, bool bThrowException)
		{
			this.EnsureIndexesSafeArray();
			for (int i = 0; i < this.m_arrCmpFldIx.Count; i++)
			{
				SPFieldIndex spfieldIndex = (SPFieldIndex)this.m_arrCmpFldIx[i];
				if (spfieldIndex.Id == uniqueId)
				{
					return spfieldIndex;
				}
			}
			if (bThrowException)
			{
				throw new ArgumentException();
			}
			return null;
		}

		// Token: 0x0600D4ED RID: 54509 RVA: 0x00545DA0 File Offset: 0x00543FA0
		public void Delete(Guid uniqueId)
		{
			SPFieldIndex spfieldIndex = this[uniqueId];
			if (spfieldIndex.FieldCount == 1)
			{
				Guid guid = this.IndexOneField(spfieldIndex.GetField(0), false);
				if (guid == Guid.Empty)
				{
					throw new ArgumentException();
				}
			}
			else
			{
				this.Request.AddOrDeleteCompoundFieldIndex(this.m_list.Lists.Web.Url, this.m_list.InternalName, null, spfieldIndex.Id.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			}
			this.MakeDirty();
		}

		// Token: 0x17004106 RID: 16646
		// (get) Token: 0x0600D4EE RID: 54510 RVA: 0x00545E34 File Offset: 0x00544034
		public static int Capacity
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x0600D4EF RID: 54511 RVA: 0x00545E38 File Offset: 0x00544038
		private SPField GetFieldObject(object fldRef)
		{
			Guid guid;
			if (fldRef is Guid)
			{
				guid = (Guid)fldRef;
			}
			else if (fldRef is string)
			{
				guid = new Guid((string)fldRef);
			}
			else if (fldRef is byte[])
			{
				guid = new Guid((byte[])fldRef);
			}
			else
			{
				if (!(fldRef is SPField))
				{
					return null;
				}
				guid = ((SPField)fldRef).Id;
			}
			return this.m_list.Fields[guid];
		}

		// Token: 0x17004107 RID: 16647
		// (get) Token: 0x0600D4F0 RID: 54512 RVA: 0x00545EAF File Offset: 0x005440AF
		private SPRequest Request
		{
			get
			{
				return this.m_list.Lists.Web.Request;
			}
		}

		// Token: 0x0600D4F1 RID: 54513 RVA: 0x00545EC6 File Offset: 0x005440C6
		private void EnsureIndexesSafeArray()
		{
			if (this.IsDirty)
			{
				this.Undirty();
			}
		}

		// Token: 0x17004108 RID: 16648
		// (get) Token: 0x0600D4F2 RID: 54514 RVA: 0x00545ED6 File Offset: 0x005440D6
		internal override bool IsDirty
		{
			get
			{
				return this.m_bDirty;
			}
		}

		// Token: 0x0600D4F3 RID: 54515 RVA: 0x00545EDE File Offset: 0x005440DE
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D4F4 RID: 54516 RVA: 0x00545EE8 File Offset: 0x005440E8
		internal override void Undirty()
		{
			SP1DSafeArrayWriter sp1DSafeArrayWriter = new SP1DSafeArrayWriter();
			this.Request.GetFieldIndexesSafeArray(this.m_list.Lists.Web.Url, this.m_list.InternalName, sp1DSafeArrayWriter);
			object[] dataArray = sp1DSafeArrayWriter.DataArray;
			this.m_arrCmpFldIx = new ArrayList();
			int i = 0;
			while (i < sp1DSafeArrayWriter.ElementCount)
			{
				Guid guid = (Guid)dataArray[i++];
				bool flag = true;
				ArrayList arrayList = null;
				Guid guid2 = Guid.Empty;
				while (i < sp1DSafeArrayWriter.ElementCount)
				{
					guid2 = (Guid)dataArray[i++];
					if (guid2 == Guid.Empty)
					{
						break;
					}
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					arrayList.Add(guid2);
				}
				if (!SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndex") && arrayList == null)
				{
					SPField fieldById = this.m_list.Fields.GetFieldById(guid, false);
					if (fieldById != null)
					{
						flag = fieldById.IndexStatus == SPFieldIndexStatus.Indexed;
					}
				}
				SPFieldIndex spfieldIndex = new SPFieldIndex(this, guid, arrayList, flag);
				this.m_arrCmpFldIx.Add(spfieldIndex);
			}
			this.m_bDirty = false;
		}

		// Token: 0x0600D4F5 RID: 54517 RVA: 0x00546007 File Offset: 0x00544207
		private void MakeDirty()
		{
			this.m_arrCmpFldIx = null;
			this.m_bDirty = true;
		}

		// Token: 0x0600D4F6 RID: 54518 RVA: 0x00546018 File Offset: 0x00544218
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPFieldIndex[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException();
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (array.Rank != 1 || index >= array.Length || this.Count + index > array.Length)
			{
				throw new ArgumentException();
			}
			int i = 0;
			int num = index;
			while (i < this.Count)
			{
				array.SetValue(this[i++], num++);
			}
		}

		// Token: 0x040086BA RID: 34490
		private const int c_cfldMaximum = 20;

		// Token: 0x040086BB RID: 34491
		private const string c_strTagIndexStart = "<Index ID=\"";

		// Token: 0x040086BC RID: 34492
		private const string c_strTagIndexEnd = "</Index>";

		// Token: 0x040086BD RID: 34493
		private SPList m_list;

		// Token: 0x040086BE RID: 34494
		private ArrayList m_arrCmpFldIx;

		// Token: 0x040086BF RID: 34495
		private bool m_bDirty = true;
	}
}
