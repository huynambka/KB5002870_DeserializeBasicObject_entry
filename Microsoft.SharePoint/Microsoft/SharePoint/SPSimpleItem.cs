using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200164B RID: 5707
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSimpleItem : SPItem
	{
		// Token: 0x0600E836 RID: 59446 RVA: 0x005B14C4 File Offset: 0x005AF6C4
		public SPSimpleItem(SPFieldCollection fieldCollection, object[] itemData)
		{
			this.m_Fields = fieldCollection;
			this.m_rgFieldValue = itemData;
		}

		// Token: 0x0600E837 RID: 59447 RVA: 0x005B14DA File Offset: 0x005AF6DA
		public SPSimpleItem(SPFieldCollection fieldCollection, string xmlData)
		{
			this.m_Fields = fieldCollection;
			this.m_rgFieldValue = new object[this.m_Fields.Count];
			this.DeserializeXmlData(xmlData);
		}

		// Token: 0x170046D8 RID: 18136
		public override object this[int index]
		{
			get
			{
				return this.m_rgFieldValue[index];
			}
			set
			{
				if (!(value is string))
				{
					this.m_rgFieldValue[index] = value;
					return;
				}
				SPField spfield = this.Fields[index];
				if (spfield.Type == SPFieldType.User && SPUtility.StsBinaryCompareIndexOf((string)value, ";#") < 0)
				{
					this.m_rgFieldValue[index] = value;
					return;
				}
				this.m_rgFieldValue[index] = spfield.GetFieldValue((string)value);
			}
		}

		// Token: 0x170046D9 RID: 18137
		public override object this[string fieldName]
		{
			get
			{
				int num = this.IndexOfFieldName(fieldName);
				if (num < 0)
				{
					return null;
				}
				return this[num];
			}
			set
			{
				int num = this.IndexOfFieldName(fieldName);
				if (num < 0)
				{
					return;
				}
				this[num] = value;
			}
		}

		// Token: 0x170046DA RID: 18138
		// (get) Token: 0x0600E83C RID: 59452 RVA: 0x005B15C0 File Offset: 0x005AF7C0
		internal string RequestUniqueId
		{
			get
			{
				if (string.IsNullOrEmpty(this.requestUniqueId))
				{
					this.requestUniqueId = Guid.NewGuid().ToString();
				}
				return this.requestUniqueId;
			}
		}

		// Token: 0x0600E83D RID: 59453 RVA: 0x005B15F9 File Offset: 0x005AF7F9
		public override void Delete()
		{
		}

		// Token: 0x0600E83E RID: 59454 RVA: 0x005B15FB File Offset: 0x005AF7FB
		public override void Update()
		{
		}

		// Token: 0x170046DB RID: 18139
		// (get) Token: 0x0600E83F RID: 59455 RVA: 0x005B1600 File Offset: 0x005AF800
		public virtual string Xml
		{
			get
			{
				NameValuePair[] array = new NameValuePair[this.Fields.Count];
				for (int i = 0; i < this.Fields.Count; i++)
				{
					SPField spfield = this.Fields[i];
					array[i] = new NameValuePair();
					array[i].Name = spfield.InternalName;
					if (this[i] == null || spfield.FieldValueType.IsPrimitive || spfield.FieldValueType == typeof(string) || spfield.FieldValueType == typeof(DateTime))
					{
						array[i].Value = this[i];
					}
					else
					{
						array[i].Value = this[i].ToString();
					}
				}
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(NameValuePair[]));
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.OmitXmlDeclaration = true;
				xmlWriterSettings.Indent = false;
				xmlWriterSettings.NewLineHandling = NewLineHandling.None;
				xmlWriterSettings.NewLineOnAttributes = false;
				StringBuilder stringBuilder = new StringBuilder(256);
				XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
				XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add("", "");
				xmlSerializer.Serialize(xmlWriter, array, xmlSerializerNamespaces);
				xmlWriter.Close();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600E840 RID: 59456 RVA: 0x005B1748 File Offset: 0x005AF948
		public Hashtable ToHashtable()
		{
			if (this.Fields == null)
			{
				return null;
			}
			int num = 0;
			Hashtable hashtable = new Hashtable();
			foreach (object obj in this.Fields)
			{
				SPField spfield = (SPField)obj;
				hashtable[spfield.InternalName] = this[num++];
			}
			return hashtable;
		}

		// Token: 0x0600E841 RID: 59457 RVA: 0x005B17C8 File Offset: 0x005AF9C8
		private void DeserializeXmlData(string xmlData)
		{
			if (xmlData == null)
			{
				return;
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(NameValuePair[]));
			StringReader stringReader = new StringReader(xmlData);
			NameValuePair[] array = (NameValuePair[])xmlSerializer.Deserialize(stringReader);
			stringReader.Dispose();
			for (int i = 0; i < array.Length; i++)
			{
				string name = array[i].Name;
				object value = array[i].Value;
				int num = this.IndexOfFieldName(name);
				if (num >= 0)
				{
					SPField spfield = this.m_Fields[num];
					if (value == null || spfield.FieldValueType.IsPrimitive || spfield.FieldValueType == typeof(string) || spfield.FieldValueType == typeof(DateTime))
					{
						this.m_rgFieldValue[num] = value;
					}
					else
					{
						this.m_rgFieldValue[num] = spfield.GetFieldValue((string)value);
					}
				}
			}
		}

		// Token: 0x0600E842 RID: 59458 RVA: 0x005B18B0 File Offset: 0x005AFAB0
		private int IndexOfFieldName(string fieldName)
		{
			if (this.m_Fields == null)
			{
				return -1;
			}
			for (int i = 0; i < this.m_Fields.Count; i++)
			{
				if (this.m_Fields[i].InternalName == fieldName)
				{
					return i;
				}
			}
			for (int j = 0; j < this.m_Fields.Count; j++)
			{
				if (this.m_Fields[j].Title == fieldName)
				{
					return j;
				}
			}
			return -1;
		}

		// Token: 0x04009209 RID: 37385
		private object[] m_rgFieldValue;

		// Token: 0x0400920A RID: 37386
		private string requestUniqueId;
	}
}
