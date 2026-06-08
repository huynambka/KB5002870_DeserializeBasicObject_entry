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

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PickerEntity
{
	private string m_Key = string.Empty;

	private string m_DisplayText = string.Empty;

	private bool m_IsResolved;

	private bool m_IsBlocked;

	private bool m_IsBlockedOnODB;

	private string m_Description = string.Empty;

	private Hashtable m_EntityData = new Hashtable();

	[DataMember]
	private ArrayList m_MultipleMatches = new ArrayList();

	private string m_Type = string.Empty;

	private string m_EntityGroupName = string.Empty;

	private SPClaim m_Claim;

	private string m_ProviderName = string.Empty;

	private object m_hierarchyIdentifier;

	private string m_ProviderDisplayName = string.Empty;

	[DataMember]
	[XmlIgnore]
	public SPClaim Claim
	{
		get
		{
			SPClaim sPClaim = m_Claim;
			if (sPClaim == null && !string.IsNullOrEmpty(m_Key) && SPClaimEncodingManager.IsEncodedClaim(m_Key))
			{
				sPClaim = SPClaimEncodingManager.DecodeClaim(m_Key);
			}
			return sPClaim;
		}
		set
		{
			m_Claim = value;
		}
	}

	[DataMember]
	public string Key
	{
		get
		{
			string result = m_Key;
			if (m_Claim != null && SPClaimEncodingManager.IsClaimEncodable(m_Claim))
			{
				result = SPClaimEncodingManager.EncodeClaim(m_Claim);
			}
			return result;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_Key = value;
		}
	}

	[DataMember]
	public string DisplayText
	{
		get
		{
			return m_DisplayText;
		}
		set
		{
			m_DisplayText = value;
		}
	}

	[DataMember]
	public bool IsResolved
	{
		get
		{
			return m_IsResolved;
		}
		set
		{
			m_IsResolved = value;
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			m_Description = value;
		}
	}

	[DataMember]
	public string EntityType
	{
		get
		{
			return m_Type;
		}
		set
		{
			m_Type = value;
		}
	}

	[DataMember]
	public string EntityGroupName
	{
		get
		{
			return m_EntityGroupName;
		}
		set
		{
			m_EntityGroupName = value;
		}
	}

	[DataMember]
	public object HierarchyIdentifier
	{
		get
		{
			return m_hierarchyIdentifier;
		}
		set
		{
			m_hierarchyIdentifier = value;
		}
	}

	[DataMember]
	[XmlIgnore]
	public Hashtable EntityData
	{
		get
		{
			return m_EntityData;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (m_EntityData == null)
			{
				m_EntityData = new Hashtable();
			}
			m_EntityData = value;
		}
	}

	public List<Pair> EntityDataElements
	{
		get
		{
			List<Pair> list = new List<Pair>(m_EntityData.Count);
			foreach (DictionaryEntry entityDatum in m_EntityData)
			{
				list.Add(new Pair(entityDatum.Key, entityDatum.Value));
			}
			return list;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_EntityData.Clear();
			foreach (Pair item in value)
			{
				m_EntityData.Add(item.First, item.Second);
			}
		}
	}

	[DataMember]
	public ArrayList MultipleMatches
	{
		get
		{
			return m_MultipleMatches;
		}
		set
		{
			m_MultipleMatches = value;
		}
	}

	[DataMember]
	public string ProviderName
	{
		get
		{
			return m_ProviderName;
		}
		set
		{
			m_ProviderName = value;
		}
	}

	[DataMember]
	public string ProviderDisplayName
	{
		get
		{
			return m_ProviderDisplayName;
		}
		set
		{
			m_ProviderDisplayName = value;
		}
	}

	internal string EntityLookupId
	{
		get
		{
			string text = EntityData[PeopleEditor.PeopleInfo.SPUserId] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			string text2 = EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
			if (!string.IsNullOrEmpty(text2))
			{
				return text2;
			}
			return "-1";
		}
	}

	internal string EntityLookupValue
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			string key = Key;
			string text = EntityData[PeopleEditor.PeopleInfo.AccountName] as string;
			string text2 = EntityData[PeopleEditor.PeopleInfo.Email] as string;
			string text3 = EntityData[PeopleEditor.PeopleInfo.SIPAddress] as string;
			string displayText = DisplayText;
			string empty = string.Empty;
			string text4 = EntityData[PeopleEditor.PeopleInfo.Department] as string;
			string text5 = EntityData[PeopleEditor.PeopleInfo.JobTitle] as string;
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

	internal bool IsBlocked
	{
		get
		{
			return m_IsBlocked;
		}
		set
		{
			m_IsBlocked = value;
		}
	}

	internal bool IsBlockedOnODB
	{
		get
		{
			return m_IsBlockedOnODB;
		}
		set
		{
			m_IsBlockedOnODB = value;
		}
	}

	internal string GetEntityData(string key)
	{
		if (m_EntityData == null || string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		if (!m_EntityData.ContainsKey(key))
		{
			return string.Empty;
		}
		return m_EntityData[key] as string;
	}

	internal void SetEntityData(string key, string value)
	{
		if (m_EntityData == null)
		{
			m_EntityData = new Hashtable();
		}
		if (!string.IsNullOrEmpty(key))
		{
			m_EntityData[key] = value;
		}
	}

	public string ToXmlData(bool isIE)
	{
		return ToXmlData();
	}

	public string ToXmlData()
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		WriteToXml(xmlTextWriter, includeMultipleMatches: true);
		xmlTextWriter.Close();
		return stringBuilder.ToString();
	}

	private void WriteToXml(XmlTextWriter writer, bool includeMultipleMatches)
	{
		writer.WriteStartElement("Entity");
		writer.WriteAttributeString("Key", Key);
		writer.WriteAttributeString("DisplayText", DisplayText);
		writer.WriteAttributeString("IsResolved", IsResolved.ToString());
		writer.WriteAttributeString("Description", Description);
		if (EntityData != null && EntityData.Count != 0)
		{
			writer.WriteStartElement("ExtraData");
			DictionaryEntry[] array = new DictionaryEntry[EntityData.Count];
			EntityData.CopyTo(array, 0);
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
			foreach (PickerEntity multipleMatch in MultipleMatches)
			{
				multipleMatch.WriteToXml(writer, includeMultipleMatches: false);
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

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
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.NodeType != XmlNodeType.Element || !(childNode.Name == "Entity"))
			{
				continue;
			}
			PickerEntity pickerEntity = new PickerEntity();
			XmlElement xmlElement = (XmlElement)childNode;
			pickerEntity.Key = xmlElement.GetAttribute("Key");
			pickerEntity.DisplayText = xmlElement.GetAttribute("DisplayText");
			string attribute = xmlElement.GetAttribute("IsResolved");
			bool result = false;
			if (bool.TryParse(attribute, out result))
			{
				pickerEntity.IsResolved = result;
			}
			pickerEntity.Description = xmlElement.GetAttribute("Description");
			if (xmlElement.SelectSingleNode("ExtraData") is XmlElement xmlElement2)
			{
				XmlElement xmlElement3 = null;
				foreach (XmlNode childNode2 in xmlElement2.ChildNodes)
				{
					if (childNode2.NodeType == XmlNodeType.Element)
					{
						xmlElement3 = childNode2 as XmlElement;
						break;
					}
				}
				if (xmlElement3 != null)
				{
					XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xmlElement3.OuterXml));
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					DictionaryEntry[] array = (DictionaryEntry[])xmlSerializer.Deserialize(xmlTextReader2);
					DictionaryEntry[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						DictionaryEntry dictionaryEntry = array2[i];
						pickerEntity.EntityData[dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
			list.Add(pickerEntity);
		}
		return list;
	}

	internal static string ConvertEntitiesToXmlData(IEnumerable entities)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		xmlTextWriter.WriteStartElement("Entities");
		foreach (PickerEntity entity in entities)
		{
			entity.WriteToXml(xmlTextWriter, includeMultipleMatches: false);
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Close();
		return stringBuilder.ToString();
	}

	public void Clear()
	{
		DisplayText = Key;
		Description = string.Empty;
		EntityData.Clear();
		IsResolved = false;
	}
}
