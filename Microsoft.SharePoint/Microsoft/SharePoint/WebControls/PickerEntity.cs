using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F82 RID: 3970
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PickerEntity
	{
		// Token: 0x17003163 RID: 12643
		// (get) Token: 0x0600A1BF RID: 41407 RVA: 0x00417214 File Offset: 0x00415414
		// (set) Token: 0x0600A1C0 RID: 41408 RVA: 0x00417252 File Offset: 0x00415452
		[DataMember]
		[XmlIgnore]
		public SPClaim Claim
		{
			get
			{
				SPClaim spclaim = this.m_Claim;
				if (spclaim == null && !string.IsNullOrEmpty(this.m_Key) && SPClaimEncodingManager.IsEncodedClaim(this.m_Key))
				{
					spclaim = SPClaimEncodingManager.DecodeClaim(this.m_Key);
				}
				return spclaim;
			}
			set
			{
				this.m_Claim = value;
			}
		}

		// Token: 0x17003164 RID: 12644
		// (get) Token: 0x0600A1C1 RID: 41409 RVA: 0x0041725C File Offset: 0x0041545C
		// (set) Token: 0x0600A1C2 RID: 41410 RVA: 0x00417292 File Offset: 0x00415492
		[DataMember]
		public string Key
		{
			get
			{
				string text = this.m_Key;
				if (this.m_Claim != null && SPClaimEncodingManager.IsClaimEncodable(this.m_Claim))
				{
					text = SPClaimEncodingManager.EncodeClaim(this.m_Claim);
				}
				return text;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Key = value;
			}
		}

		// Token: 0x17003165 RID: 12645
		// (get) Token: 0x0600A1C3 RID: 41411 RVA: 0x004172A9 File Offset: 0x004154A9
		// (set) Token: 0x0600A1C4 RID: 41412 RVA: 0x004172B1 File Offset: 0x004154B1
		[DataMember]
		public string DisplayText
		{
			get
			{
				return this.m_DisplayText;
			}
			set
			{
				this.m_DisplayText = value;
			}
		}

		// Token: 0x17003166 RID: 12646
		// (get) Token: 0x0600A1C5 RID: 41413 RVA: 0x004172BA File Offset: 0x004154BA
		// (set) Token: 0x0600A1C6 RID: 41414 RVA: 0x004172C2 File Offset: 0x004154C2
		[DataMember]
		public bool IsResolved
		{
			get
			{
				return this.m_IsResolved;
			}
			set
			{
				this.m_IsResolved = value;
			}
		}

		// Token: 0x17003167 RID: 12647
		// (get) Token: 0x0600A1C7 RID: 41415 RVA: 0x004172CB File Offset: 0x004154CB
		// (set) Token: 0x0600A1C8 RID: 41416 RVA: 0x004172D3 File Offset: 0x004154D3
		[DataMember]
		public string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				this.m_Description = value;
			}
		}

		// Token: 0x17003168 RID: 12648
		// (get) Token: 0x0600A1C9 RID: 41417 RVA: 0x004172DC File Offset: 0x004154DC
		// (set) Token: 0x0600A1CA RID: 41418 RVA: 0x004172E4 File Offset: 0x004154E4
		[DataMember]
		public string EntityType
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x17003169 RID: 12649
		// (get) Token: 0x0600A1CB RID: 41419 RVA: 0x004172ED File Offset: 0x004154ED
		// (set) Token: 0x0600A1CC RID: 41420 RVA: 0x004172F5 File Offset: 0x004154F5
		[DataMember]
		public string EntityGroupName
		{
			get
			{
				return this.m_EntityGroupName;
			}
			set
			{
				this.m_EntityGroupName = value;
			}
		}

		// Token: 0x1700316A RID: 12650
		// (get) Token: 0x0600A1CD RID: 41421 RVA: 0x004172FE File Offset: 0x004154FE
		// (set) Token: 0x0600A1CE RID: 41422 RVA: 0x00417306 File Offset: 0x00415506
		[DataMember]
		public object HierarchyIdentifier
		{
			get
			{
				return this.m_hierarchyIdentifier;
			}
			set
			{
				this.m_hierarchyIdentifier = value;
			}
		}

		// Token: 0x1700316B RID: 12651
		// (get) Token: 0x0600A1CF RID: 41423 RVA: 0x0041730F File Offset: 0x0041550F
		// (set) Token: 0x0600A1D0 RID: 41424 RVA: 0x00417317 File Offset: 0x00415517
		[DataMember]
		[XmlIgnore]
		public Hashtable EntityData
		{
			get
			{
				return this.m_EntityData;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.m_EntityData == null)
				{
					this.m_EntityData = new Hashtable();
				}
				this.m_EntityData = value;
			}
		}

		// Token: 0x1700316C RID: 12652
		// (get) Token: 0x0600A1D1 RID: 41425 RVA: 0x00417344 File Offset: 0x00415544
		// (set) Token: 0x0600A1D2 RID: 41426 RVA: 0x004173C4 File Offset: 0x004155C4
		public List<Pair> EntityDataElements
		{
			get
			{
				List<Pair> list = new List<Pair>(this.m_EntityData.Count);
				foreach (object obj in this.m_EntityData)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					list.Add(new Pair(dictionaryEntry.Key, dictionaryEntry.Value));
				}
				return list;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_EntityData.Clear();
				foreach (Pair pair in value)
				{
					this.m_EntityData.Add(pair.First, pair.Second);
				}
			}
		}

		// Token: 0x1700316D RID: 12653
		// (get) Token: 0x0600A1D3 RID: 41427 RVA: 0x0041743C File Offset: 0x0041563C
		// (set) Token: 0x0600A1D4 RID: 41428 RVA: 0x00417444 File Offset: 0x00415644
		[DataMember]
		public ArrayList MultipleMatches
		{
			get
			{
				return this.m_MultipleMatches;
			}
			set
			{
				this.m_MultipleMatches = value;
			}
		}

		// Token: 0x1700316E RID: 12654
		// (get) Token: 0x0600A1D5 RID: 41429 RVA: 0x0041744D File Offset: 0x0041564D
		// (set) Token: 0x0600A1D6 RID: 41430 RVA: 0x00417455 File Offset: 0x00415655
		[DataMember]
		public string ProviderName
		{
			get
			{
				return this.m_ProviderName;
			}
			set
			{
				this.m_ProviderName = value;
			}
		}

		// Token: 0x1700316F RID: 12655
		// (get) Token: 0x0600A1D7 RID: 41431 RVA: 0x0041745E File Offset: 0x0041565E
		// (set) Token: 0x0600A1D8 RID: 41432 RVA: 0x00417466 File Offset: 0x00415666
		[DataMember]
		public string ProviderDisplayName
		{
			get
			{
				return this.m_ProviderDisplayName;
			}
			set
			{
				this.m_ProviderDisplayName = value;
			}
		}

		// Token: 0x17003170 RID: 12656
		// (get) Token: 0x0600A1D9 RID: 41433 RVA: 0x00417470 File Offset: 0x00415670
		internal string EntityLookupId
		{
			get
			{
				string text = this.EntityData[PeopleEditor.PeopleInfo.SPUserId] as string;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				string text2 = this.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
				return "-1";
			}
		}

		// Token: 0x17003171 RID: 12657
		// (get) Token: 0x0600A1DA RID: 41434 RVA: 0x004174C4 File Offset: 0x004156C4
		internal string EntityLookupValue
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				string key = this.Key;
				string text = this.EntityData[PeopleEditor.PeopleInfo.AccountName] as string;
				string text2 = this.EntityData[PeopleEditor.PeopleInfo.Email] as string;
				string text3 = this.EntityData[PeopleEditor.PeopleInfo.SIPAddress] as string;
				string displayText = this.DisplayText;
				string empty = string.Empty;
				string text4 = this.EntityData[PeopleEditor.PeopleInfo.Department] as string;
				string text5 = this.EntityData[PeopleEditor.PeopleInfo.JobTitle] as string;
				stringBuilder.Append(string.IsNullOrEmpty(key) ? string.Empty : key);
				stringBuilder.Append(",#");
				stringBuilder.Append(string.IsNullOrEmpty(text) ? key : text);
				stringBuilder.Append(",#");
				stringBuilder.Append(string.IsNullOrEmpty(text2) ? string.Empty : text2);
				stringBuilder.Append(",#");
				stringBuilder.Append(string.IsNullOrEmpty(text3) ? string.Empty : text3);
				stringBuilder.Append(",#");
				stringBuilder.Append(string.IsNullOrEmpty(displayText) ? string.Empty : displayText);
				stringBuilder.Append(",#");
				stringBuilder.Append(string.IsNullOrEmpty(empty) ? string.Empty : empty);
				stringBuilder.Append(",#");
				stringBuilder.Append(string.IsNullOrEmpty(text4) ? string.Empty : text4);
				stringBuilder.Append(",#");
				stringBuilder.Append(string.IsNullOrEmpty(text5) ? string.Empty : text5);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17003172 RID: 12658
		// (get) Token: 0x0600A1DB RID: 41435 RVA: 0x00417676 File Offset: 0x00415876
		// (set) Token: 0x0600A1DC RID: 41436 RVA: 0x0041767E File Offset: 0x0041587E
		internal bool IsBlocked
		{
			get
			{
				return this.m_IsBlocked;
			}
			set
			{
				this.m_IsBlocked = value;
			}
		}

		// Token: 0x17003173 RID: 12659
		// (get) Token: 0x0600A1DD RID: 41437 RVA: 0x00417687 File Offset: 0x00415887
		// (set) Token: 0x0600A1DE RID: 41438 RVA: 0x0041768F File Offset: 0x0041588F
		internal bool IsBlockedOnODB
		{
			get
			{
				return this.m_IsBlockedOnODB;
			}
			set
			{
				this.m_IsBlockedOnODB = value;
			}
		}

		// Token: 0x0600A1DF RID: 41439 RVA: 0x00417698 File Offset: 0x00415898
		internal string GetEntityData(string key)
		{
			if (this.m_EntityData == null || string.IsNullOrEmpty(key))
			{
				return string.Empty;
			}
			if (!this.m_EntityData.ContainsKey(key))
			{
				return string.Empty;
			}
			return this.m_EntityData[key] as string;
		}

		// Token: 0x0600A1E0 RID: 41440 RVA: 0x004176D5 File Offset: 0x004158D5
		internal void SetEntityData(string key, string value)
		{
			if (this.m_EntityData == null)
			{
				this.m_EntityData = new Hashtable();
			}
			if (string.IsNullOrEmpty(key))
			{
				return;
			}
			this.m_EntityData[key] = value;
		}

		// Token: 0x0600A1E1 RID: 41441 RVA: 0x00417700 File Offset: 0x00415900
		public string ToXmlData(bool isIE)
		{
			return this.ToXmlData();
		}

		// Token: 0x0600A1E2 RID: 41442 RVA: 0x00417708 File Offset: 0x00415908
		public string ToXmlData()
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			this.WriteToXml(xmlTextWriter, true);
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0600A1E3 RID: 41443 RVA: 0x00417740 File Offset: 0x00415940
		private void WriteToXml(XmlTextWriter writer, bool includeMultipleMatches)
		{
			writer.WriteStartElement("Entity");
			writer.WriteAttributeString("Key", this.Key);
			writer.WriteAttributeString("DisplayText", this.DisplayText);
			writer.WriteAttributeString("IsResolved", this.IsResolved.ToString());
			writer.WriteAttributeString("Description", this.Description);
			if (this.EntityData != null && this.EntityData.Count != 0)
			{
				writer.WriteStartElement("ExtraData");
				DictionaryEntry[] array = new DictionaryEntry[this.EntityData.Count];
				this.EntityData.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					TypeCode typeCode = Convert.GetTypeCode(array[i].Value);
					if (typeCode == TypeCode.Object || typeCode == TypeCode.DBNull)
					{
						array[i].Value = Convert.ToString(array[i].Value, CultureInfo.InvariantCulture);
					}
				}
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(DictionaryEntry[]));
				xmlSerializer.Serialize(writer, array);
				writer.WriteEndElement();
			}
			if (includeMultipleMatches)
			{
				writer.WriteStartElement("MultipleMatches");
				foreach (object obj in this.MultipleMatches)
				{
					PickerEntity pickerEntity = (PickerEntity)obj;
					pickerEntity.WriteToXml(writer, false);
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600A1E4 RID: 41444 RVA: 0x004178C4 File Offset: 0x00415AC4
		internal static List<PickerEntity> ParseEntitiesFromXml(string str)
		{
			List<PickerEntity> list = new List<PickerEntity>();
			if (string.IsNullOrEmpty(str))
			{
				return list;
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DictionaryEntry[]));
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(str)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name == "Entity")
				{
					PickerEntity pickerEntity = new PickerEntity();
					XmlElement xmlElement = (XmlElement)xmlNode;
					pickerEntity.Key = xmlElement.GetAttribute("Key");
					pickerEntity.DisplayText = xmlElement.GetAttribute("DisplayText");
					string attribute = xmlElement.GetAttribute("IsResolved");
					bool flag = false;
					if (bool.TryParse(attribute, out flag))
					{
						pickerEntity.IsResolved = flag;
					}
					pickerEntity.Description = xmlElement.GetAttribute("Description");
					XmlElement xmlElement2 = xmlElement.SelectSingleNode("ExtraData") as XmlElement;
					if (xmlElement2 != null)
					{
						XmlElement xmlElement3 = null;
						foreach (object obj2 in xmlElement2.ChildNodes)
						{
							XmlNode xmlNode2 = (XmlNode)obj2;
							if (xmlNode2.NodeType == XmlNodeType.Element)
							{
								xmlElement3 = xmlNode2 as XmlElement;
								break;
							}
						}
						if (xmlElement3 != null)
						{
							DictionaryEntry[] array = (DictionaryEntry[])xmlSerializer.Deserialize(new XmlTextReader(new StringReader(xmlElement3.OuterXml))
							{
								DtdProcessing = DtdProcessing.Prohibit
							});
							foreach (DictionaryEntry dictionaryEntry in array)
							{
								pickerEntity.EntityData[dictionaryEntry.Key] = dictionaryEntry.Value;
							}
						}
					}
					list.Add(pickerEntity);
				}
			}
			return list;
		}

		// Token: 0x0600A1E5 RID: 41445 RVA: 0x00417B2C File Offset: 0x00415D2C
		internal static string ConvertEntitiesToXmlData(IEnumerable entities)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("Entities");
			foreach (object obj in entities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				pickerEntity.WriteToXml(xmlTextWriter, false);
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0600A1E6 RID: 41446 RVA: 0x00417BB8 File Offset: 0x00415DB8
		public void Clear()
		{
			this.DisplayText = this.Key;
			this.Description = string.Empty;
			this.EntityData.Clear();
			this.IsResolved = false;
		}

		// Token: 0x04005CFB RID: 23803
		private string m_Key = string.Empty;

		// Token: 0x04005CFC RID: 23804
		private string m_DisplayText = string.Empty;

		// Token: 0x04005CFD RID: 23805
		private bool m_IsResolved;

		// Token: 0x04005CFE RID: 23806
		private bool m_IsBlocked;

		// Token: 0x04005CFF RID: 23807
		private bool m_IsBlockedOnODB;

		// Token: 0x04005D00 RID: 23808
		private string m_Description = string.Empty;

		// Token: 0x04005D01 RID: 23809
		private Hashtable m_EntityData = new Hashtable();

		// Token: 0x04005D02 RID: 23810
		[DataMember]
		private ArrayList m_MultipleMatches = new ArrayList();

		// Token: 0x04005D03 RID: 23811
		private string m_Type = string.Empty;

		// Token: 0x04005D04 RID: 23812
		private string m_EntityGroupName = string.Empty;

		// Token: 0x04005D05 RID: 23813
		private SPClaim m_Claim;

		// Token: 0x04005D06 RID: 23814
		private string m_ProviderName = string.Empty;

		// Token: 0x04005D07 RID: 23815
		private object m_hierarchyIdentifier;

		// Token: 0x04005D08 RID: 23816
		private string m_ProviderDisplayName = string.Empty;
	}
}
