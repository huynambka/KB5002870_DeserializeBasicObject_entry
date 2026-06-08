using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Synchronization;

namespace Microsoft.SharePoint.SoapServer;

internal class ListDataImpl : SPBaseImpl, IListData
{
	internal const string GuidFormat = "B";

	internal const string ListWebFilePropertySuffix = "_file";

	internal const string KnowledgeSchemaUrl = "http://schemas.microsoft.com/2008/03/sync/";

	private string m_strViewName;

	private string m_strRootFolder;

	private ItemsCache m_itemsCacheForUpdates;

	private bool m_bThreadedDiscussionBoard;

	private bool m_bIndividualProperties;

	private bool m_bDateInUtc;

	private int m_cHiddenVersion;

	private uint m_cClientVersion;

	private uint m_cServerVersion;

	private bool m_bCalendarList;

	public ListDataImpl(WebService webService)
		: base(webService)
	{
	}

	internal static void AppendAlternateUrls(SPChunkedStringBuffer buf, SPSite site, bool includeAttributeName)
	{
		SPListItemChangesHelper.AppendAlternateUrls(buf, site, includeAttributeName);
	}

	internal SPChunkedStringBuffer ExecuteQuery(bool bUseDefaultViewQueryWhenEmpty, string strRootFolder, string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strSince, string strQueryOptions, string strContains, SPWeb web, SPQueryOpt queryOpts, Hashtable updates)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool bGetMetaData = !string.IsNullOrEmpty(strViewName);
		SPList sPList = GetSPList(strListName, bGetMetaData, bGetSecurityData: true);
		SPListItemChangesHelper val = new SPListItemChangesHelper(base.Context, sPList, strViewName);
		return val.ExecuteQuery(bUseDefaultViewQueryWhenEmpty, strRootFolder, strListName, strViewName, strQuery, strViewFields, strRowLimit, strSince, strQueryOptions, strContains, web, queryOpts, updates);
	}

	private XmlDocument ResyncBeforeUpdates(string strXmlData, string strListName)
	{
		if (strXmlData == null || strListName == null)
		{
			return null;
		}
		using (StringReader input = new StringReader(strXmlData))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			SPChunkedStringBuffer val = null;
			try
			{
				val = GetOriginalData(strListName, xmlTextReader);
				if (val != null)
				{
					return val.CreateXmlDoc();
				}
			}
			finally
			{
				if (val != null)
				{
					val.Dispose();
				}
			}
		}
		return null;
	}

	private static bool MatchTag(XmlTextReader rdr, string strName, int depth, bool fOpenTag)
	{
		while (rdr.Read() && rdr.Depth >= depth)
		{
			if (rdr.Depth == depth && ((fOpenTag && rdr.NodeType == XmlNodeType.Element && !rdr.IsEmptyElement) || (!fOpenTag && rdr.NodeType == XmlNodeType.EndElement)))
			{
				if (XmlUtil.AssertNotEmpty(rdr.Name) && rdr.Name == strName)
				{
					return true;
				}
				string message = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SoapXmlArgumentError", new object[0]), new object[2] { strName, "updates" });
				throw new ArgumentException(message);
			}
		}
		return false;
	}

	private void WriteMethodBlockGlobals(string strVersion, string strLockSchema, bool bDateInUtc, ref XmlTextWriter xw)
	{
		if (XmlUtil.AssertNotEmpty(strVersion))
		{
			WriteSetVar("SetVar", "Name", "ListVersion", strVersion, ref xw);
		}
		if (XmlUtil.AssertNotEmpty(strLockSchema))
		{
			WriteSetVar("SetVar", "Name", "LockSchema", strLockSchema, ref xw);
		}
		if (m_itemsCacheForUpdates != null)
		{
			WriteSetVar("SetList", "Scope", "Request", m_itemsCacheForUpdates.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture), ref xw);
		}
		WriteSetVar("SetVar", "Name", "DatesInGregorian", "TRUE", ref xw);
		if (bDateInUtc)
		{
			WriteSetVar("SetVar", "Name", "TimesInUTC", "TRUE", ref xw);
		}
	}

	private void ErrorNonexistingView(string strListName, string strViewName)
	{
		if (XmlUtil.AssertNotEmpty(strListName))
		{
			m_itemsCacheForUpdates = new ItemsCache(this, strListName, strViewName);
			if (XmlUtil.AssertNotEmpty(strViewName))
			{
				_ = m_itemsCacheForUpdates.View;
			}
			else
			{
				GetSPList(strListName, bGetMetaData: false, bGetSecurityData: true);
			}
		}
	}

	private void StoreListState()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if (m_itemsCacheForUpdates != null)
		{
			m_bThreadedDiscussionBoard = (int)m_itemsCacheForUpdates.List.BaseType == 3 && m_itemsCacheForUpdates.View.Threaded;
			m_bCalendarList = (int)m_itemsCacheForUpdates.List.BaseTemplate == 106;
		}
	}

	private string ConstructCaml(string strListName, string strXmlData, bool useHarmonicaKnowledge, bool useVersionHistory)
	{
		if (!XmlUtil.AssertNotEmpty(strXmlData))
		{
			return null;
		}
		string text = "";
		MemoryStream memoryStream = new MemoryStream();
		XmlTextWriter xw = new XmlTextWriter(memoryStream, Encoding.Unicode);
		StringReader stringReader = new StringReader(strXmlData);
		XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		try
		{
			if (MatchTag(xmlTextReader, "Batch", 0, fOpenTag: true))
			{
				XmlDocument xdTopResync = null;
				bool flag = false;
				string text2 = xmlTextReader.GetAttribute("OnError");
				string attribute = xmlTextReader.GetAttribute("LockSchema");
				string attribute2 = xmlTextReader.GetAttribute("ListVersion");
				m_strViewName = xmlTextReader.GetAttribute("ViewName");
				m_bIndividualProperties = XmlUtil.ParseBool(xmlTextReader.GetAttribute("Properties"));
				m_bDateInUtc = XmlUtil.ParseBool(xmlTextReader.GetAttribute("DateInUtc"));
				ErrorNonexistingView(strListName, m_strViewName);
				StoreListState();
				m_strRootFolder = xmlTextReader.GetAttribute("RootFolder");
				if (!XmlUtil.AssertNotEmpty(text2))
				{
					text2 = "Continue";
				}
				xw.WriteStartElement("ows:Batch");
				xw.WriteAttributeString(null, "OnError", null, text2);
				while (MatchTag(xmlTextReader, "Method", 1, fOpenTag: true))
				{
					XmlNode xnRow = null;
					Hashtable htRowColNameValue = new Hashtable();
					m_cHiddenVersion = 0;
					m_cClientVersion = 0u;
					m_cServerVersion = 0u;
					string attribute3 = xmlTextReader.GetAttribute("ID");
					string attribute4 = xmlTextReader.GetAttribute("Cmd");
					if (!XmlUtil.AssertNotEmpty(attribute3) || !XmlUtil.AssertNotEmpty(attribute4))
					{
						string text3 = "ID or Cmd";
						string message = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SoapXmlArgumentAttributeError", new object[0]), new object[3] { text3, "Method", "updates" });
						throw new ArgumentException(message);
					}
					WriteMethodBlockGlobals(attribute2, attribute, m_bDateInUtc, ref xw);
					xw.WriteStartElement("Method");
					xw.WriteAttributeString(null, "ID", null, attribute3 + "," + attribute4);
					if (attribute4 == "New")
					{
						WriteCmdVar("Save", "New", ref xw);
					}
					if ((attribute4 == "Update" || attribute4 == "Moderate") && !flag)
					{
						xdTopResync = ResyncBeforeUpdates(strXmlData, strListName);
						flag = true;
					}
					while (xmlTextReader.Read() && xmlTextReader.Depth >= 2)
					{
						if (xmlTextReader.Depth != 2 || xmlTextReader.NodeType != XmlNodeType.Element || !XmlUtil.AssertNotEmpty(xmlTextReader.Name))
						{
							continue;
						}
						string attribute5 = xmlTextReader.GetAttribute("Name");
						if (XmlUtil.AssertNotEmpty(attribute5) && attribute5 == "ID")
						{
							string text4 = xmlTextReader.ReadString();
							switch (attribute4)
							{
							case "Delete":
								WriteCmdVar(attribute4, text4, ref xw);
								break;
							case "Update":
								WriteCmdVar("Save", text4, ref xw);
								break;
							case "Moderate":
								WriteCmdVar("Moderate", text4, ref xw);
								break;
							case "Move":
								WriteCmdVar("Move", text4, ref xw);
								break;
							}
							if (!(attribute4 == "Update") && !(attribute4 == "Moderate"))
							{
								continue;
							}
							xnRow = GetCurrentRowData(xdTopResync, text4);
							if (xnRow == null)
							{
								continue;
							}
							string name = "ows__ModerationStatus";
							XmlAttribute xmlAttribute = null;
							xmlAttribute = xnRow.Attributes[name];
							if (xmlAttribute != null)
							{
								WriteSetVar("SetVar", "Name", "owshiddenmodstatus", xmlAttribute.Value, ref xw);
							}
							name = "ows__Level";
							xmlAttribute = null;
							xmlAttribute = xnRow.Attributes[name];
							if (xmlAttribute != null)
							{
								WriteSetVar("SetVar", "Name", "owsitemlevel", xmlAttribute.Value, ref xw);
							}
							if (useHarmonicaKnowledge)
							{
								name = "ows_owshiddenversion";
								xmlAttribute = null;
								xmlAttribute = xnRow.Attributes[name];
								if (xmlAttribute != null)
								{
									WriteSetVar("SetVar", "Name", "syncupdatehiddenversion", xmlAttribute.Value, ref xw);
								}
							}
						}
						else
						{
							BuildDataBlock(xmlTextReader, attribute4, ref htRowColNameValue, ref xw);
						}
					}
					if (attribute4 == "Update" || attribute4 == "Moderate")
					{
						MergeUpdateAndResyncRow(htRowColNameValue, ref xnRow, ref xw);
						FillinValuesForUpdates(xnRow, ref xw);
					}
					if (m_strRootFolder != null)
					{
						WriteSetVar("SetVar", "Name", "RootFolder", m_strRootFolder, ref xw);
					}
					if (m_cClientVersion != 0 && useVersionHistory)
					{
						WriteSetVar("SetVar", "Name", "ClientUpdate", "TRUE", ref xw);
						WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#MetaInfo#vti_externalversion", m_cHiddenVersion.ToString(), ref xw);
						WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#MetaInfo#vti_clientversion", m_cClientVersion.ToString(), ref xw);
					}
					if (m_cServerVersion != 0)
					{
						WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#MetaInfo#vti_serverversion", m_cServerVersion.ToString(), ref xw);
					}
					if (useHarmonicaKnowledge)
					{
						WriteSetVar("SetVar", "Name", "ClientUpdateWithKnowledge", "TRUE", ref xw);
					}
					xw.WriteEndElement();
				}
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			xmlTextReader?.Close();
			stringReader?.Close();
			if (xw != null && xw.WriteState != WriteState.Start)
			{
				xw.WriteEndElement();
				xw.Flush();
				memoryStream.Position = 0L;
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					text = streamReader.ReadToEnd();
				}
				text = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + text;
				xw.Close();
			}
			memoryStream?.Close();
		}
		return text;
	}

	private void WriteCmdVar(string strCmd, string rowID, ref XmlTextWriter xw)
	{
		if (strCmd != null && rowID != null && xw != null)
		{
			WriteSetVar("SetVar", "Name", "Cmd", strCmd, ref xw);
			WriteSetVar("SetVar", "Name", "ID", rowID, ref xw);
		}
	}

	private void WriteSetVar(string strElement, string strAttribute, string strAttriValue, string strText, ref XmlTextWriter xw)
	{
		if (strElement != null)
		{
			xw.WriteStartElement(strElement);
			if (strAttribute != null && strAttriValue != null)
			{
				xw.WriteAttributeString(null, strAttribute, null, strAttriValue);
			}
			if (strText != null)
			{
				xw.WriteString(strText);
			}
			xw.WriteEndElement();
		}
	}

	private XmlNode GetCurrentRowData(XmlDocument xdTopResync, string strServerRowID)
	{
		if (xdTopResync == null || !XmlUtil.AssertNotEmpty(strServerRowID))
		{
			return null;
		}
		string text = "//*[@";
		text += "ows_ID";
		text += " = \"";
		text += strServerRowID;
		text += "\"]";
		return xdTopResync.DocumentElement.FirstChild?.SelectSingleNode(text);
	}

	private bool IsReadOnlyColumn(string strNameAttribute, ref SPField spFld)
	{
		spFld = null;
		if (IsInternalColumnName(strNameAttribute, ref spFld) && IsReadOnlyField(spFld, strNameAttribute))
		{
			return true;
		}
		return false;
	}

	private bool IsReadOnlyField(SPField spFld, string strNameAttribute)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (spFld != null && (spFld.ReadOnlyField || (int)spFld.Type == 12) && strNameAttribute != "_ModerationStatus" && strNameAttribute != "_ModerationComments")
		{
			return true;
		}
		return false;
	}

	private bool IsInternalColumnName(string strNameAttribute, ref SPField spFld)
	{
		bool result = false;
		spFld = null;
		if (m_itemsCacheForUpdates == null && !XmlUtil.AssertNotEmpty(strNameAttribute))
		{
			return result;
		}
		if (m_itemsCacheForUpdates.List.Fields != null)
		{
			try
			{
				spFld = m_itemsCacheForUpdates.List.Fields.GetFieldByInternalName(strNameAttribute);
				result = true;
			}
			catch
			{
			}
		}
		return result;
	}

	private string MapReadonlyCol(string strColName)
	{
		if (!XmlUtil.AssertNotEmpty(strColName))
		{
			return strColName;
		}
		switch (strColName)
		{
		case "FileRef":
			return "owsfileref";
		case "BaseName":
			return "owsnewfileref";
		case "FSObjType":
			return "Type";
		case "ContentType":
		case "ContentTypeId":
			return "urn:schemas-microsoft-com:office:office#" + strColName;
		default:
			return strColName;
		}
	}

	private unsafe void BuildDataBlock(XmlTextReader reader, string strCmd, ref Hashtable htRowColNameValue, ref XmlTextWriter xw)
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		if (reader == null || xw == null || !reader.IsStartElement())
		{
			return;
		}
		string text = reader.GetAttribute("Name");
		SPField spFld = null;
		if (IsReadOnlyColumn(text, ref spFld))
		{
			string text2 = reader.ReadString();
			WriteSetVar("SetVar", "Name", MapReadonlyCol(text), text2, ref xw);
			if (text == "owshiddenversion" && text2 != null)
			{
				m_cHiddenVersion = int.Parse(text2);
			}
			if (m_strRootFolder == null && strCmd == "New" && text == "FileRef" && m_itemsCacheForUpdates != null && m_itemsCacheForUpdates.List != null)
			{
				string serverRelativeUrlFromUrl = m_itemsCacheForUpdates.List.ParentWeb.GetServerRelativeUrlFromUrl(text2, false, true);
				int num = serverRelativeUrlFromUrl.LastIndexOf('/');
				if (num != -1)
				{
					m_strRootFolder = serverRelativeUrlFromUrl.Substring(0, (num == 0) ? 1 : num);
				}
			}
			return;
		}
		if (XmlUtil.AssertNotEmpty(reader.Name) && reader.Name != "Method" && reader.Name == "Field")
		{
			if (!XmlUtil.AssertNotEmpty(text))
			{
				string message = string.Format(SPResource.GetString("SoapXmlArgumentAttributeError", new object[0]), "Name", "Field", "updates");
				throw new ArgumentException(message);
			}
			string attribute = reader.GetAttribute("Property");
			string strColValue = reader.ReadString();
			if (XmlUtil.AssertNotEmpty(attribute))
			{
				if (text == "MetaInfo")
				{
					if (attribute == "vti_versionhistory")
					{
						SPVersionHistory val = new SPVersionHistory(strColValue);
						m_cClientVersion = val.CurrentVersion();
						m_cServerVersion = val.RemoveVersion(m_itemsCacheForUpdates.List.ID);
						strColValue = ((object)val).ToString();
					}
					else if (attribute == "vti_clientid")
					{
						WriteSetVar("SetVar", "Name", "ClientId", strColValue, ref xw);
						return;
					}
				}
				text = text + "#" + attribute;
			}
			if (m_bCalendarList && m_itemsCacheForUpdates != null && text == "XMLTZone" && !string.IsNullOrEmpty(strColValue))
			{
				ushort Id = 0;
				XmlTimeZoneUtil xmlTimeZoneUtil = XmlTimeZoneUtil.GetXmlTimeZoneUtil();
				if (xmlTimeZoneUtil.GetTimeZoneIDFromXML(strColValue, m_itemsCacheForUpdates.List.ParentWeb.RegionalSettings, out Id))
				{
					if (strCmd == "Update" || strCmd == "Moderate")
					{
						htRowColNameValue.Add("TimeZone", Id.ToString(CultureInfo.InvariantCulture));
					}
					else
					{
						WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#TimeZone", Id.ToString(CultureInfo.InvariantCulture), ref xw);
					}
				}
			}
			switch (strCmd)
			{
			case "Update":
			case "Moderate":
				htRowColNameValue.Add(text, strColValue);
				return;
			case "Move":
				if (text == "MoveNewUrl")
				{
					WriteSetVar("SetVar", "Name", "owsnewfileref", strColValue, ref xw);
				}
				return;
			}
			if (m_bCalendarList && text == "Participants" && m_itemsCacheForUpdates != null && !string.IsNullOrEmpty(strColValue))
			{
				SPList list = m_itemsCacheForUpdates.List;
				string text3 = null;
				if (list.EnablePeopleSelector && list.EnableResourceSelector)
				{
					SPContentTypeId scheduleAndResourceReservation = SPBuiltInContentTypeId.ScheduleAndResourceReservation;
					text3 = ((object)(*(SPContentTypeId*)(&scheduleAndResourceReservation))/*cast due to .constrained prefix*/).ToString();
				}
				else if (list.EnablePeopleSelector)
				{
					SPContentTypeId schedule = SPBuiltInContentTypeId.Schedule;
					text3 = ((object)(*(SPContentTypeId*)(&schedule))/*cast due to .constrained prefix*/).ToString();
				}
				if (text3 != null)
				{
					WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#ContentTypeId", text3, ref xw);
				}
				int num2 = int.Parse(strColValue.Substring(2, strColValue.Length - 4), CultureInfo.InvariantCulture);
				SPUser byIDNoThrow = list.ParentWeb.SiteUsers.GetByIDNoThrow(num2);
				WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#ParticipantsPicker", ((SPMember)byIDNoThrow).ID.ToString(CultureInfo.InvariantCulture), ref xw);
			}
			else
			{
				HandleDateTime(text, ref strColValue);
				WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#" + text, strColValue, ref xw);
			}
			return;
		}
		string message2 = string.Format(SPResource.GetString("SoapXmlArgumentError", new object[0]), "Field", "updates");
		throw new ArgumentException(message2);
	}

	private void MergeUpdateAndResyncRow(Hashtable htRowColNameValue, ref XmlNode xnRow, ref XmlTextWriter xw)
	{
		if (htRowColNameValue == null)
		{
			return;
		}
		IDictionaryEnumerator enumerator = htRowColNameValue.GetEnumerator();
		while (enumerator != null && enumerator.MoveNext())
		{
			XmlAttribute xmlAttribute = null;
			if (xnRow != null)
			{
				xmlAttribute = xnRow.Attributes["ows_" + enumerator.Key.ToString()];
			}
			if (xmlAttribute != null)
			{
				xmlAttribute.Value = enumerator.Value.ToString();
				continue;
			}
			string strColValue = enumerator.Value.ToString();
			HandleDateTime(enumerator.Key.ToString(), ref strColValue);
			WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#" + enumerator.Key.ToString(), strColValue, ref xw);
		}
	}

	private void HandleDateTime(string strInternalColName, ref string strColValue)
	{
		if (strInternalColName != null && strColValue != null && !m_bDateInUtc)
		{
			SPField spFld = null;
			if (IsInternalColumnName(strInternalColName, ref spFld) && spFld != null && spFld.TypeAsString == "DateTime")
			{
				ChangeDatetimeToUTCFormat(ref strColValue);
			}
		}
	}

	private void ChangeDatetimeToUTCFormat(ref string strColValue)
	{
		if (!XmlUtil.AssertNotEmpty(strColValue))
		{
			return;
		}
		string text = strColValue.Trim();
		int num = text.IndexOf(' ');
		int num2 = text.LastIndexOf(' ');
		int num3 = text.LastIndexOf('Z');
		if (num3 <= -1)
		{
			if (num == -1)
			{
				strColValue = text;
				strColValue += "T";
				strColValue += "00:00:00";
				strColValue += "Z";
			}
			else
			{
				strColValue = text.Substring(0, num);
				strColValue += "T";
				strColValue += text.Substring(num2 + 1, text.Length - num2 - 1);
				strColValue += "Z";
			}
		}
	}

	private void FillinValuesForUpdates(XmlNode xnRow, ref XmlTextWriter xw)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (xnRow == null || xw == null || m_itemsCacheForUpdates == null)
		{
			return;
		}
		XmlAttributeCollection attributes = xnRow.Attributes;
		SPField spFld = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		int num = 0;
		for (int i = 0; i < attributes.Count; i++)
		{
			text = attributes[i].Name;
			if (!text.StartsWith("ows_"))
			{
				continue;
			}
			text = text.Substring("ows_".Length, text.Length - "ows_".Length);
			if (!IsReadOnlyColumn(text, ref spFld) && spFld != null)
			{
				text2 = spFld.TypeAsString;
				text3 = attributes[i].Value;
				switch (text2)
				{
				case "User":
				case "Lookup":
					if (text3 != null && (!(spFld is SPFieldLookup) || !((SPFieldLookup)spFld).AllowMultipleValues) && (!(spFld is SPFieldUser) || !SPUtility.StsStartsWith(text3, "-1;#")))
					{
						num = text3.IndexOf(";#");
						if (num > 0)
						{
							text3 = text3.Substring(0, num);
						}
						break;
					}
					goto default;
				default:
					if (text2 == "DateTime" && XmlUtil.AssertNotEmpty(text3) && !m_bDateInUtc)
					{
						ChangeDatetimeToUTCFormat(ref text3);
					}
					else if (text == "FileLeafRef")
					{
						continue;
					}
					break;
				case "Invalid":
					continue;
				}
				WriteSetVar("SetVar", "Name", "urn:schemas-microsoft-com:office:office#" + text, text3, ref xw);
			}
			else if (text == "FileRef")
			{
				text3 = attributes[i].Value;
				num = text3.IndexOf(";#");
				if (num > 0)
				{
					text3 = "/" + text3.Substring(num + ";#".Length);
				}
				WriteSetVar("SetVar", "Name", "owsfileref", text3, ref xw);
			}
			else if (text == "FSObjType")
			{
				WriteSetVar("SetVar", "Name", "Type", attributes[i].Value, ref xw);
			}
			spFld = null;
			text = null;
			text2 = null;
			text3 = null;
			num = 0;
		}
	}

	private SPChunkedStringBuffer GetOriginalData(string strListName, XmlTextReader reader)
	{
		if (reader == null || strListName == null)
		{
			return null;
		}
		string strInnerQuery = null;
		int num = 0;
		if (MatchTag(reader, "Batch", 0, fOpenTag: true))
		{
			while (MatchTag(reader, "Method", 1, fOpenTag: true))
			{
				string attribute = reader.GetAttribute("Cmd");
				if (attribute != "Update" && attribute != "Moderate")
				{
					continue;
				}
				string text = null;
				while (reader.Read() && reader.Depth >= 2)
				{
					if (reader.Depth == 2 && XmlUtil.AssertNotEmpty(reader.Name) && reader.NodeType == XmlNodeType.Element)
					{
						string attribute2 = reader.GetAttribute("Name");
						if (XmlUtil.AssertNotEmpty(attribute2) && attribute2 == "ID")
						{
							text = reader.ReadString();
						}
					}
				}
				if (text != null)
				{
					BatchInnerQuery(text, ref strInnerQuery);
					num++;
				}
			}
		}
		if (num >= 1 && strInnerQuery != null)
		{
			if (!string.IsNullOrEmpty(strInnerQuery))
			{
				strInnerQuery += "</Values></In>";
			}
			return GetItemsFromQuery(strListName, strInnerQuery, "<ViewFields/>", num.ToString(), bRemoveInvalidXmlCharacters: false);
		}
		return null;
	}

	private SPChunkedStringBuffer GetItemsFromQuery(string strListName, string strInnerQuery, string strViewFields, string strRowLimit, bool bRemoveInvalidXmlCharacters)
	{
		if (!XmlUtil.AssertNotEmpty(strInnerQuery) || !XmlUtil.AssertNotEmpty(strListName))
		{
			return null;
		}
		string text = null;
		text = "<Query><Where>";
		text += strInnerQuery;
		text += "</Where><OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy></Query>";
		string text2 = "<QueryOptions><ViewAttributes Scope=\"RecursiveAll\" /><RecurrencePatternXMLVersion>v3</RecurrencePatternXMLVersion>";
		if (m_bDateInUtc)
		{
			text2 += "<DateInUtc>TRUE</DateInUtc>";
		}
		if (strViewFields == "<ViewFields Properties=\"True\" />")
		{
			text2 += "<IncludePermissions>TRUE</IncludePermissions>";
		}
		if (bRemoveInvalidXmlCharacters)
		{
			text2 += "<RemoveInvalidXmlCharacters>TRUE</RemoveInvalidXmlCharacters>";
		}
		text2 += "</QueryOptions>";
		return ExecuteQuery(bUseDefaultViewQueryWhenEmpty: true, m_strRootFolder, strListName, m_strViewName, text, strViewFields, m_bThreadedDiscussionBoard ? "0" : strRowLimit, null, text2, null, null, (SPQueryOpt)10, null);
	}

	private void BatchInnerQuery(string strID, ref string strInnerQuery)
	{
		if (strID != null)
		{
			string text = null;
			text = "<Value Type=\"Number\">";
			text += strID;
			text += "</Value>";
			if (strInnerQuery != null)
			{
				strInnerQuery += text;
				return;
			}
			strInnerQuery = "<In><FieldRef Name=\"ID\"/><Values>";
			strInnerQuery += text;
		}
	}

	private string GetResyncID(XmlTextReader xtrData)
	{
		if (xtrData == null)
		{
			return null;
		}
		string result = null;
		while (xtrData.Read())
		{
			if (xtrData.IsStartElement())
			{
				string attribute = xtrData.GetAttribute("Name");
				if (attribute != null && attribute == "ID")
				{
					result = xtrData.ReadString();
				}
			}
			else if (xtrData.Name == "Method")
			{
				break;
			}
		}
		return result;
	}

	private Guid ParseUniqueId(string strUniqueId)
	{
		Guid empty = Guid.Empty;
		int num = SPUtility.StsBinaryCompareIndexOf(strUniqueId, ";#");
		if (num >= 0)
		{
			string text = strUniqueId.Substring(num + ";#".Length);
			SPUtility.TryParseGuid(text, ref empty);
		}
		return empty;
	}

	private SPChunkedStringBuffer GetResyncResults(string strListName, SPChunkedStringBuffer bufResults, string strMethod)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (bufResults == null || strMethod == null || strListName == null)
		{
			return null;
		}
		StringReader stringReader = new StringReader(strMethod);
		XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		SPXmlTextReader val = new SPXmlTextReader(bufResults);
		((XmlTextReader)(object)val).WhitespaceHandling = WhitespaceHandling.Significant;
		string strInnerQuery = null;
		int num = 0;
		try
		{
			while (((XmlReader)(object)val).Read())
			{
				if (!(((XmlReader)(object)val).Name == "Result") || !((XmlReader)(object)val).IsStartElement())
				{
					continue;
				}
				string text = null;
				string text2 = null;
				bool flag = true;
				text = ((XmlReader)(object)val).GetAttribute("ID");
				flag = ((XmlReader)(object)val).GetAttribute("Code") == "0";
				if ((text.EndsWith("Delete") && !flag) || text.EndsWith("Update") || text.EndsWith("Moderate"))
				{
					if ((text2 = GetResyncID(xmlTextReader)) != null)
					{
						BatchInnerQuery(text2, ref strInnerQuery);
						num++;
					}
				}
				else if (text.EndsWith("Delete") && flag)
				{
					GetResyncID(xmlTextReader);
				}
				else
				{
					if (!text.EndsWith("New"))
					{
						continue;
					}
					if (flag)
					{
						while (((XmlReader)(object)val).Read())
						{
							if (((XmlReader)(object)val).Name == "ID" && ((XmlReader)(object)val).IsStartElement())
							{
								text2 = ((XmlReader)(object)val).ReadInnerXml();
								BatchInnerQuery(text2, ref strInnerQuery);
								num++;
								break;
							}
						}
					}
					GetResyncID(xmlTextReader);
				}
			}
		}
		finally
		{
			xmlTextReader?.Close();
			stringReader?.Close();
			((XmlReader)(object)val)?.Close();
		}
		if (num != 0 && strInnerQuery != null)
		{
			if (!string.IsNullOrEmpty(strInnerQuery))
			{
				strInnerQuery += "</Values></In>";
			}
			return GetItemsFromQuery(strListName, strInnerQuery, m_bIndividualProperties ? "<ViewFields Properties=\"True\" />" : "<ViewFields/>", num.ToString(), bRemoveInvalidXmlCharacters: true);
		}
		return null;
	}

	private SPChunkedStringBuffer GenerateResult(SPChunkedStringBuffer bufResults, string strXmlData, string strListName, out bool atleastOneSuccess, List<Guid> exceptionGuids)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		atleastOneSuccess = false;
		if (strListName == null || bufResults == null || strXmlData == null)
		{
			return null;
		}
		XmlDocument xdResyncResult = null;
		SPChunkedStringBuffer resyncResults = GetResyncResults(strListName, bufResults, strXmlData);
		try
		{
			if (resyncResults != null)
			{
				xdResyncResult = resyncResults.CreateXmlDoc();
			}
		}
		finally
		{
			((IDisposable)resyncResults)?.Dispose();
		}
		SPChunkedStringBuffer val = new SPChunkedStringBuffer(((SPChunkedArrayList<char>)(object)bufResults).Length);
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		StringReader stringReader = new StringReader(strXmlData);
		XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		SPXmlTextReader val3 = new SPXmlTextReader(bufResults);
		((XmlTextReader)(object)val3).WhitespaceHandling = WhitespaceHandling.Significant;
		try
		{
			while (((XmlReader)(object)val3).Read())
			{
				if (!((XmlReader)(object)val3).IsStartElement())
				{
					((XmlWriter)(object)val2).WriteEndElement();
					continue;
				}
				if (((XmlReader)(object)val3).Name != "Result")
				{
					((XmlWriter)(object)val2).WriteStartElement(((XmlReader)(object)val3).Name);
					continue;
				}
				string text = null;
				string text2 = null;
				bool flag = true;
				string text3 = null;
				text = ((XmlReader)(object)val3).GetAttribute("ID");
				flag = ((XmlReader)(object)val3).GetAttribute("Code") == "0";
				if (flag)
				{
					atleastOneSuccess = true;
				}
				((XmlWriter)(object)val2).WriteStartElement("Result");
				for (int i = 0; i < ((XmlReader)(object)val3).AttributeCount; i++)
				{
					((XmlReader)(object)val3).MoveToAttribute(i);
					if (((XmlReader)(object)val3).Name != "Code")
					{
						((XmlWriter)(object)val2).WriteAttributeString(((XmlReader)(object)val3).Name, ((XmlReader)(object)val3).Value);
					}
					else
					{
						text3 = "0x" + Convert.ToInt32(((XmlReader)(object)val3).Value).ToString("x8");
					}
				}
				if (text3 != null)
				{
					((XmlWriter)(object)val2).WriteElementString("ErrorCode", text3);
				}
				((XmlReader)(object)val3).MoveToElement();
				while (((XmlReader)(object)val3).Read())
				{
					if (((XmlReader)(object)val3).IsStartElement())
					{
						if (((XmlReader)(object)val3).Name == "ID")
						{
							text2 = ((XmlReader)(object)val3).ReadString();
						}
						((XmlWriter)(object)val2).WriteElementString(((XmlReader)(object)val3).Name, ((XmlReader)(object)val3).ReadString());
					}
					else if (((XmlReader)(object)val3).Name == "Result")
					{
						break;
					}
				}
				if ((text.EndsWith("Delete") && !flag) || text.EndsWith("Update") || text.EndsWith("Moderate"))
				{
					if ((text2 = GetResyncID(xmlTextReader)) != null)
					{
						XmlNode xn = MatchandPatch(text2, xdResyncResult, (XmlTextWriter)(object)val2);
						if (!flag && exceptionGuids != null)
						{
							Guid uniqueIdFromResyncRow = GetUniqueIdFromResyncRow(xn);
							if (uniqueIdFromResyncRow != Guid.Empty)
							{
								exceptionGuids.Add(uniqueIdFromResyncRow);
							}
						}
					}
				}
				else if (text.EndsWith("Delete") && flag)
				{
					GetResyncID(xmlTextReader);
				}
				else if (text.EndsWith("New"))
				{
					if (flag && text2 != null)
					{
						MatchandPatch(text2, xdResyncResult, (XmlTextWriter)(object)val2);
					}
					GetResyncID(xmlTextReader);
				}
				((XmlWriter)(object)val2).WriteEndElement();
			}
			return val;
		}
		finally
		{
			xmlTextReader?.Close();
			stringReader?.Close();
			((XmlReader)(object)val3)?.Close();
			if (val2 != null)
			{
				((XmlWriter)(object)val2).Flush();
				((XmlWriter)(object)val2).Close();
			}
		}
	}

	private Guid GetUniqueIdFromResyncRow(XmlNode xn)
	{
		Guid result = Guid.Empty;
		if (xn == null)
		{
			return result;
		}
		string text = SPUtility.XmlGetAttrVal(xn, "ows_UniqueId");
		if (!string.IsNullOrEmpty(text))
		{
			result = ParseUniqueId(text);
		}
		return result;
	}

	private XmlNode MatchandPatch(string strServerID, XmlDocument xdResyncResult, XmlTextWriter xw)
	{
		if (strServerID == null || xdResyncResult == null)
		{
			return null;
		}
		XmlNode currentRowData = GetCurrentRowData(xdResyncResult, strServerID);
		if (currentRowData != null)
		{
			xw?.WriteRaw(currentRowData.OuterXml);
		}
		return currentRowData;
	}

	public SPChunkedStringBuffer GetListItems(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strWebID)
	{
		SPWeb val = null;
		try
		{
			Guid guid = default(Guid);
			if (SPUtility.TryParseGuid(strWebID, ref guid))
			{
				val = base.Site.OpenWeb(guid);
				if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, val.Site.Url))
				{
					return null;
				}
			}
			return ExecuteQuery(bUseDefaultViewQueryWhenEmpty: true, null, strListName, strViewName, strQuery, strViewFields, strRowLimit, null, strQueryOptions, null, val, (SPQueryOpt)0, null);
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
		}
	}

	public SPChunkedStringBuffer GetListItemChanges(string strListName, string strViewFields, string strSince, string strContains)
	{
		if (strSince == null)
		{
			strSince = "1900-01-01T12:00:00Z";
		}
		DateTime dateTime = DateTime.Parse(strSince).ToUniversalTime();
		if (dateTime.Year < 1900)
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)8, new object[0]);
		}
		string text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime);
		string text2 = "<QueryOptions>";
		text2 += "<RecurrenceOrderBy>TRUE</RecurrenceOrderBy>";
		text2 += "<ViewAttributes Scope=\"Recursive\" />";
		text2 += "<DateInUtc>TRUE</DateInUtc>";
		text2 += "</QueryOptions>";
		string strQuery = ((strContains != null) ? ("<Query><Where><And>" + strContains + "<Gt><FieldRef Name=\"Modified\" /><Value Type=\"DateTime\" IncludeTimeValue=\"TRUE\" StorageTZ=\"TRUE\">" + text + "</Value></Gt></And></Where></Query>") : ("<Query><Where><Gt><FieldRef Name=\"Modified\" /><Value Type=\"DateTime\" IncludeTimeValue=\"TRUE\" StorageTZ=\"TRUE\">" + text + "</Value></Gt></Where></Query>"));
		try
		{
			return ExecuteQuery(bUseDefaultViewQueryWhenEmpty: false, null, strListName, null, strQuery, strViewFields, "0", strSince, text2, strContains, null, (SPQueryOpt)0, null);
		}
		catch (FileNotFoundException)
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)6, new object[0]);
		}
	}

	public SPChunkedStringBuffer GetListItemChangesWithKnowledge(string listName, string viewName, string query, string viewFields, string rowLimit, string queryOptions, string syncScope, string knowledge, string contains)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		SyncKnowledge val = null;
		if (knowledge != null && knowledge.Length > 0)
		{
			try
			{
				val = DeserializeXmlKnowledge(knowledge);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1634153011u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Knowledge XML passed in GetListItemChangesWithKnowledge is not serializable. Exception Message : {0}", new object[1] { ex.Message });
				string message = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SoapParameterError", new object[0]), new object[1] { "knowledge" });
				throw new ArgumentException(message, ex);
			}
		}
		bool bGetMetaData = !string.IsNullOrEmpty(viewName);
		SPList sPList = GetSPList(listName, bGetMetaData, bGetSecurityData: true);
		SPListItemChangesHelper val2 = new SPListItemChangesHelper(base.Context, sPList, viewName);
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null)
		{
			string userAgent = current.Request.UserAgent;
			if (userAgent != null && userAgent.StartsWith("Microsoft Office SkyDrive Pro", StringComparison.OrdinalIgnoreCase))
			{
				string value = current.Request.Headers["X-MachineId"];
				string value2 = current.Request.Headers["X-MachineDomainInfo"];
				string value3 = current.Request.Headers["X-NexusClientId"];
				_ = current.Request.Headers["X-MachineDomainInfo"];
				string value4 = Guid.Empty.ToString("B");
				string value5 = ((object)(SPListTemplateType)(-1)).ToString();
				string text = "Undefined";
				string value6 = ((object)(WebTemplate)(-1)).ToString();
				if (sPList != null)
				{
					_ = sPList.ID;
					value4 = sPList.ID.ToString("B");
					value5 = ((object)sPList.BaseTemplate).ToString();
					if (sPList.ParentWeb != null)
					{
						value6 = sPList.ParentWeb.WebTemplateId.ToString();
						text = ((sPList.ParentWeb.CurrentUser != null) ? sPList.ParentWeb.CurrentUser.IsSiteAdmin.ToString() : text);
					}
				}
				SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(34383966u), "Groove GetListItemChangesWithKnowledge request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
				{
					{ "MachineId", value },
					{ "MachineDomainInfo", value2 },
					{ "NexusClientId", value3 },
					{ "ListId", value4 },
					{ "SPListTemplateType", value5 },
					{ "IsSiteAdmin", text },
					{ "WebTemplateId", value6 }
				}, (string)null);
				if (SPUtility.ShouldRestrictUnmanagedSyncClient(current.Request, sPList.ParentWeb, (bool?)null))
				{
					throw new InvalidOperationException("Unmanaged Sync Client");
				}
			}
		}
		return val2.GetListItemChangesSinceTokenCore(listName, viewName, query, viewFields, rowLimit, queryOptions, (string)null, contains, val, syncScope, true);
	}

	public SPChunkedStringBuffer GetListItemChangesSinceToken(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strChangeToken, string strContains)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(strChangeToken))
		{
			strChangeToken = null;
		}
		bool bGetMetaData = !string.IsNullOrEmpty(strViewName);
		SPList sPList = GetSPList(strListName, bGetMetaData, bGetSecurityData: true);
		SPListItemChangesHelper val = new SPListItemChangesHelper(base.Context, sPList, strViewName);
		return val.GetListItemChangesSinceTokenCore(strListName, strViewName, strQuery, strViewFields, strRowLimit, strQueryOptions, strChangeToken, strContains, (SyncKnowledge)null, (string)null, false);
	}

	private static SyncKnowledge DeserializeXmlKnowledge(string strXmlKnowledge)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SyncKnowledge val = new SyncKnowledge();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		using StringReader input = new StringReader(strXmlKnowledge);
		using XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		val.ReadXml(xmlReader);
		return val;
	}

	public SPChunkedStringBuffer UpdateListItems(string strListName, string strXmlData)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		ULS.SendTraceTag(1664315446u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateListItems: ListName - {0}", new object[1] { (strListName == null) ? string.Empty : strListName });
		ULS.SendTraceTag(1664315447u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateListItems: XmlData - {0}", new object[1] { (strXmlData == null) ? string.Empty : strXmlData });
		string text = ConstructCaml(strListName, strXmlData, useHarmonicaKnowledge: false, useVersionHistory: true);
		SPChunkedStringBuffer val = null;
		SPChunkedStringBuffer val2 = new SPChunkedStringBuffer();
		try
		{
			SPXmlTextWriter val3 = new SPXmlTextWriter(val2);
			try
			{
				base.Web.ProcessBatchData((XmlTextWriter)(object)val3, text);
				((XmlWriter)(object)val3).Flush();
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			bool atleastOneSuccess;
			return GenerateResult(val2, strXmlData, strListName, out atleastOneSuccess, null);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer UpdateListItemsWithKnowledge(string strListName, string strXmlData, string strSyncScope, string knowledge)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		bool atleastOneSuccess = true;
		SPChunkedStringBuffer result = null;
		if (knowledge != null && knowledge.Length > 0)
		{
			string message = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SoapParameterError", new object[0]), new object[1] { "knowledge" });
			throw new ArgumentException(message);
		}
		ULS.SendTraceTag(1664315448u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateListItemsWithKnowledge: ListName - {0}", new object[1] { (strListName == null) ? string.Empty : strListName });
		ULS.SendTraceTag(1664315449u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateListItemsWithKnowledge: XmlData - {0}", new object[1] { (strXmlData == null) ? string.Empty : strXmlData });
		if (XmlUtil.AssertNotEmpty(strXmlData))
		{
			string text = ConstructCaml(strListName, strXmlData, useHarmonicaKnowledge: true, useVersionHistory: false);
			SPChunkedStringBuffer val = new SPChunkedStringBuffer();
			try
			{
				SPXmlTextWriter val2 = new SPXmlTextWriter(val);
				try
				{
					base.Web.ProcessBatchData((XmlTextWriter)(object)val2, text);
					((XmlWriter)(object)val2).Flush();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				result = GenerateResult(val, strXmlData, strListName, out atleastOneSuccess, null);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			SPList sPList = GetSPList(strListName);
			string value = Guid.Empty.ToString("B");
			string value2 = ((object)(SPListTemplateType)(-1)).ToString();
			string text2 = "Undefined";
			string value3 = ((object)(WebTemplate)(-1)).ToString();
			if (sPList != null)
			{
				_ = sPList.ID;
				value = sPList.ID.ToString("B");
				value2 = ((object)sPList.BaseTemplate).ToString();
				if (sPList.ParentWeb != null)
				{
					value3 = sPList.ParentWeb.WebTemplateId.ToString();
					text2 = ((sPList.ParentWeb.CurrentUser != null) ? sPList.ParentWeb.CurrentUser.IsSiteAdmin.ToString() : text2);
				}
			}
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(34383967u), "Groove UpdateListItemsWithKnowledge request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "ListId", value },
				{ "SPListTemplateType", value2 },
				{ "IsSiteAdmin", text2 },
				{ "WebTemplateId", value3 }
			}, (string)null);
		}
		return result;
	}

	public SPChunkedStringBuffer AddDiscussionBoardItem(string strListName, byte[] message)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		SPList sPList = GetSPList(strListName);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2);
		SPDiscussionEmailHandler val = new SPDiscussionEmailHandler(sPList);
		using MemoryStream memoryStream = new MemoryStream(message, writable: false);
		SPEmailMessage val2 = new SPEmailMessage((Stream)memoryStream, (string)null);
		SPListItem val3 = val.ProcessMessageFromUser(base.Web.CurrentUser, val2);
		string strInnerQuery = null;
		BatchInnerQuery(((SPItem)val3).ID.ToString(), ref strInnerQuery);
		if (!string.IsNullOrEmpty(strInnerQuery))
		{
			strInnerQuery += "</Values></In>";
		}
		return GetItemsFromQuery(strListName, strInnerQuery, "<ViewFields Properties=\"True\" />", "1", bRemoveInvalidXmlCharacters: false);
	}

	public SPChunkedStringBuffer AddWikiPage(string strListName, string listRelPageUrl, string wikiContent)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between I4 and Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(strListName);
		((SPSecurableObject)sPList).CheckPermissions((SPBasePermissions)2);
		if (119 != (int)sPList.BaseTemplate)
		{
			throw new SPException(SPResource.GetString("OnlyInWikiLibraries", new object[0]));
		}
		string text = sPList.RootFolder.ServerRelativeUrl + '/' + listRelPageUrl;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(listRelPageUrl);
		string text2 = default(string);
		if (!SPUtility.ValidateWikiPageName(text, fileNameWithoutExtension, sPList.ParentWeb, ref text2))
		{
			throw new SPException(text2);
		}
		SPFile val = SPUtility.CreateNewWikiPage(sPList, text);
		SPListItem item = val.Item;
		((SPItem)item)["WikiField"] = wikiContent;
		item.UpdateOverwriteVersion();
		string strInnerQuery = null;
		BatchInnerQuery(((SPItem)item).ID.ToString(), ref strInnerQuery);
		return GetItemsFromQuery(strListName, strInnerQuery, "<ViewFields Properties=\"True\" />", "1", bRemoveInvalidXmlCharacters: false);
	}

	public SPChunkedStringBuffer GetVersionCollection(string strListID, string strListItemID, string strFieldName)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		SPList sPList = GetSPList(strListID, bGetMetaData: false);
		SPListItem itemById = sPList.GetItemById(Convert.ToInt32(strListItemID));
		_ = itemById.Versions;
		_ = ((SPBaseCollection)itemById.Versions).Count;
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Versions");
			foreach (SPListItemVersion item in (SPBaseCollection)itemById.Versions)
			{
				SPListItemVersion val3 = item;
				if (val3[strFieldName] != null)
				{
					((XmlWriter)(object)val2).WriteStartElement("Version");
					((XmlWriter)(object)val2).WriteAttributeString(strFieldName, val3[strFieldName].ToString());
					((XmlWriter)(object)val2).WriteAttributeString("Modified", SPUtility.CreateISO8601DateTimeFromSystemDateTime(val3.Created));
					if (string.Compare("Editor", strFieldName, StringComparison.OrdinalIgnoreCase) != 0)
					{
						((XmlWriter)(object)val2).WriteAttributeString("Editor", val3["Editor"].ToString());
					}
					((XmlWriter)(object)val2).WriteEndElement();
				}
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public string AddAttachment(string ListName, string ListItemID, string FileName, byte[] Attachment)
	{
		SPList sPList = GetSPList(ListName, bGetMetaData: false);
		SPListItem itemById = sPList.GetItemById(Convert.ToInt32(ListItemID));
		return itemById.Attachments.AddNow(FileName, Attachment);
	}

	public SPChunkedStringBuffer GetAttachmentCollection(string ListName, string ListItemID)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			SPList sPList = GetSPList(ListName, bGetMetaData: false);
			SPListItem itemById = sPList.GetItemById(Convert.ToInt32(ListItemID));
			int count = itemById.Attachments.Count;
			((XmlWriter)(object)val2).WriteStartElement("Attachments");
			SPAttachmentCollection attachments = itemById.Attachments;
			for (int i = 0; i < count; i++)
			{
				((XmlWriter)(object)val2).WriteElementString("Attachment", attachments.UrlPrefix + attachments[i]);
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public void DeleteAttachment(string ListName, string ListItemID, string Url)
	{
		SPList sPList = GetSPList(ListName, bGetMetaData: false);
		SPListItem itemById = sPList.GetItemById(Convert.ToInt32(ListItemID));
		SPAttachmentCollection attachments = itemById.Attachments;
		if (!SPUtilityInternal.StsStartsWith(Url, attachments.UrlPrefix))
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)1, new object[1] { "Url" });
		}
		if (base.Site.WebApplication.RecycleBinEnabled)
		{
			attachments.RecycleNow(Url.Substring(attachments.UrlPrefix.Length));
		}
		else
		{
			attachments.DeleteNow(Url.Substring(attachments.UrlPrefix.Length));
		}
	}

	public bool CheckOutFile(string pageUrl, string checkoutToLocal, string lastmodified, UrlMetadata urlMetadata)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		SPFile val = null;
		bool result = false;
		bool flag = false;
		if (checkoutToLocal != null)
		{
			flag = Convert.ToBoolean(checkoutToLocal);
		}
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, pageUrl))
		{
			return false;
		}
		SPResourcePath val2 = ((urlMetadata != null && urlMetadata.IsResourcePath) ? SPResourcePath.FromDecodedUrl(pageUrl) : SPResourcePath.FromLegacyUrl(pageUrl));
		SPSite val3 = new SPSite(val2.ToUri().ToString());
		try
		{
			SPWeb val4 = val3.OpenWeb();
			try
			{
				val = val4.GetFile(val2);
				if (val != null)
				{
					if ((int)val.CheckOutType == 2)
					{
						val.CheckOut((SPCheckOutType)(flag ? 1 : 0), lastmodified);
						result = true;
					}
					else if (((int)val.CheckOutType == 0 && flag) || ((int)val.CheckOutType == 1 && !flag))
					{
						val.ConvertCheckOut(val.CheckOutType, (SPCheckOutType)(flag ? 1 : 0), lastmodified);
						result = true;
					}
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		return result;
	}

	public bool UndoCheckOut(string pageUrl, UrlMetadata urlMetadata)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		SPFile val = null;
		bool result = false;
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, pageUrl))
		{
			return false;
		}
		SPResourcePath val2 = ((urlMetadata != null && urlMetadata.IsResourcePath) ? SPResourcePath.FromDecodedUrl(pageUrl) : SPResourcePath.FromLegacyUrl(pageUrl));
		SPSite val3 = new SPSite(val2.ToUri().ToString());
		try
		{
			SPWeb val4 = val3.OpenWeb();
			try
			{
				SPUtility.EnsureAuthentication(val4);
				SPSecurity.CatchAccessDeniedException = false;
				val = val4.GetFile(val2);
				if (val != null && (int)val.CheckOutType != 2)
				{
					val.UndoCheckOut();
					if ((int)val.LockType != 2)
					{
						val.ReleaseLock(val.LockId);
					}
					result = true;
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		return result;
	}

	public bool CheckInFile(string pageUrl, string comment, string CheckinType, UrlMetadata urlMetadata)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		SPFile val = null;
		SPListItem val2 = null;
		bool result = false;
		int num = 0;
		if (CheckinType != null)
		{
			num = CheckinType switch
			{
				"MajorCheckin" => 1, 
				"MinorCheckin" => 0, 
				"OverwriteCheckIn" => 2, 
				_ => Convert.ToInt32(CheckinType), 
			};
		}
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, pageUrl))
		{
			return false;
		}
		SPResourcePath val3 = ((urlMetadata != null && urlMetadata.IsResourcePath) ? SPResourcePath.FromDecodedUrl(pageUrl) : SPResourcePath.FromLegacyUrl(pageUrl));
		SPSite val4 = new SPSite(val3.ToUri().ToString());
		try
		{
			SPWeb val5 = val4.OpenWeb();
			try
			{
				val2 = val5.GetListItem(val3);
				if (val2 != null)
				{
					if (val2.MissingRequiredFields)
					{
						throw SoapErrors.MakeCOMException((SoapErrorsEnum)9, new object[0]);
					}
					val = val2.File;
				}
				else
				{
					val = val5.GetFile(val3);
				}
				if (val != null && (int)val.CheckOutType != 2)
				{
					val.CheckIn(comment, (SPCheckinType)num);
					result = true;
				}
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		return result;
	}

	private void WriteMatchingProperties(string propertyPrefix, XmlTextWriter writer, Hashtable properties)
	{
		foreach (DictionaryEntry property in properties)
		{
			if (!string.IsNullOrEmpty(propertyPrefix) && !((string)property.Key).StartsWith(propertyPrefix))
			{
				continue;
			}
			if (((string)property.Key).EndsWith("_file"))
			{
				string text = property.Value.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					SPFile file = base.Web.GetFile(text);
					UTF8Encoding uTF8Encoding = new UTF8Encoding();
					string value = uTF8Encoding.GetString(file.OpenBinary());
					writer.WriteStartElement("Property");
					writer.WriteAttributeString("Key", file.Url);
					writer.WriteAttributeString("Value", value);
					writer.WriteEndElement();
				}
			}
			else
			{
				writer.WriteStartElement("Property");
				writer.WriteAttributeString("Key", (string)property.Key);
				writer.WriteAttributeString("Value", property.Value.ToString());
				writer.WriteEndElement();
			}
		}
	}

	private void WriteMatchingFiles(string propertyPrefix, XmlTextWriter writer, SPFolder folder)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPFileCollection files = folder.Files;
		foreach (SPFile item in (SPBaseCollection)files)
		{
			SPFile val = item;
			if (string.IsNullOrEmpty(propertyPrefix) || val.Name.StartsWith(propertyPrefix))
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				string value = uTF8Encoding.GetString(val.OpenBinary());
				writer.WriteStartElement("Property");
				writer.WriteAttributeString("Key", val.Name);
				writer.WriteAttributeString("Value", value);
				writer.WriteEndElement();
			}
		}
	}

	public SPChunkedStringBuffer GetListWebPropertiesWithPrefix(string listName, string propertyPrefix, bool includeWebProperties)
	{
		SPList sPList = GetSPList(listName, bGetMetaData: false);
		return GetListWebPropertiesWithPrefix(sPList, propertyPrefix, includeWebProperties);
	}

	public SPChunkedStringBuffer GetListWebPropertiesWithPrefix(SPList list, string propertyPrefix, bool includeWebProperties)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Properties");
			WriteMatchingProperties(propertyPrefix, (XmlTextWriter)(object)val2, list.Properties);
			WriteMatchingFiles(propertyPrefix, (XmlTextWriter)(object)val2, list.ParentWeb.GetFolder(SPUrlUtility.CombineUrl(list.RootFolder.Url, "Forms/")));
			if (includeWebProperties)
			{
				WriteMatchingProperties(propertyPrefix, (XmlTextWriter)(object)val2, list.ParentWeb.AllProperties);
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
