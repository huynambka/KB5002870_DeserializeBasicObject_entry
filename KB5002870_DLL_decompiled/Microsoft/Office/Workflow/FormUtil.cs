using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Workflow.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Workflow;

internal class FormUtil
{
	internal const string WSSDataFieldsNamespace = "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields";

	internal const string InfoPathFormNamespace = "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution";

	internal const string XMLSchemaNamespace = "http://www.w3.org/2001/XMLSchema-instance";

	private FormUtil()
	{
	}

	internal static string[] ToUsers(object input)
	{
		string[] displayNames = null;
		return ToUsers(input, out displayNames);
	}

	internal static string[] ToUsers(object input, out string[] displayNames)
	{
		string[] array = null;
		displayNames = null;
		string text = input as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.IndexOf(' ');
				int num2 = text.IndexOf('>');
				int num3 = ((num > 1 && num < num2) ? num : num2);
				string text2 = ((num3 > 1) ? text.Substring(1, num3 - 1) : string.Empty);
				if (text.StartsWith("<", StringComparison.Ordinal) && !string.IsNullOrEmpty(text2) && text.EndsWith("</" + text2 + ">", StringComparison.Ordinal))
				{
					ArrayList arrayList = new ArrayList();
					ArrayList arrayList2 = new ArrayList();
					StringReader stringReader = null;
					try
					{
						stringReader = new StringReader("<DummyRoot>" + text + "</DummyRoot>");
						using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
						stringReader = null;
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
						xmlTextReader.Read();
						while (!xmlTextReader.EOF)
						{
							xmlTextReader.Read();
							if (!xmlTextReader.IsStartElement())
							{
								continue;
							}
							string text3 = null;
							string text4 = null;
							XmlReader xmlReader = xmlTextReader.ReadSubtree();
							xmlReader.Read();
							while (!xmlReader.EOF)
							{
								if (xmlReader.IsStartElement() && xmlReader.LocalName == "DisplayName")
								{
									text4 = xmlReader.ReadString();
								}
								else if (xmlReader.IsStartElement() && xmlReader.LocalName == "AccountId")
								{
									text3 = xmlReader.ReadString();
								}
								xmlReader.Read();
							}
							if (!string.IsNullOrEmpty(text3))
							{
								arrayList.Add(text3);
								arrayList2.Add(string.IsNullOrEmpty(text4) ? text3 : text4);
							}
						}
					}
					finally
					{
						if (stringReader != null)
						{
							stringReader.Close();
							stringReader = null;
						}
					}
					displayNames = (string[])arrayList2.ToArray(typeof(string));
					array = (string[])arrayList.ToArray(typeof(string));
				}
				else
				{
					array = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					displayNames = (string[])array.Clone();
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ((array[i] == null) ? null : array[i].Trim());
					displayNames[i] = ((displayNames[i] == null) ? null : displayNames[i].Trim());
				}
			}
		}
		return array;
	}

	internal static DateTime ToDate(object input)
	{
		try
		{
			if (!(input is DateTime result))
			{
				string text = input as string;
				if (!string.IsNullOrEmpty(text))
				{
					return DateTime.Parse(text, CultureInfo.InvariantCulture);
				}
				return DateTime.MinValue;
			}
			return result;
		}
		catch (ArgumentNullException)
		{
			return DateTime.MinValue;
		}
		catch (FormatException)
		{
			return DateTime.MinValue;
		}
	}

	internal static void ConvertToWSSTypes(SPListItem task, Hashtable htFormData)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Invalid comparison between Unknown and I4
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Invalid comparison between Unknown and I4
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Invalid comparison between Unknown and I4
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Invalid comparison between Unknown and I4
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		string[] array = new string[htFormData.Keys.Count];
		htFormData.Keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string text in array2)
		{
			bool flag = false;
			bool flag2 = false;
			flag = ((SPItem)task).Fields.ContainsField(text);
			if (!flag)
			{
				flag = ((SPItem)task).Fields.ContainsFieldWithStaticName(text);
				flag2 = true;
			}
			if (!flag)
			{
				continue;
			}
			SPField val = null;
			try
			{
				val = (flag2 ? ((SPItem)task).Fields.TryGetFieldByStaticName(text) : ((SPItem)task).Fields.GetField(text));
			}
			catch
			{
			}
			if (val == null)
			{
				continue;
			}
			if ((int)val.Type == 20)
			{
				string[] array3 = ToUsers((string)htFormData[text]);
				if (array3 == null || array3.Length == 0)
				{
					htFormData.Remove(text);
					continue;
				}
				SPPrincipal val2 = null;
				try
				{
					val2 = (SPPrincipal)(object)task.Web.AllUsers.GetByEmail(array3[0]);
				}
				catch (SPException)
				{
				}
				if (val2 == null)
				{
					try
					{
						val2 = (SPPrincipal)(object)task.Web.AllUsers[array3[0]];
					}
					catch (SPException)
					{
					}
				}
				if (val2 == null)
				{
					try
					{
						SPPrincipalInfo val3 = SPUtility.ResolvePrincipal(task.Web, array3[0], (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
						if (val3 != null)
						{
							if (val3.PrincipalId == -1 && ((int)val3.PrincipalType == 1 || (int)val3.PrincipalType == 4))
							{
								task.Web.SiteUsers.Add(val3.LoginName, val3.Email, val3.DisplayName, (string)null);
							}
							val2 = (SPPrincipal)(object)task.Web.AllUsers[val3.LoginName];
						}
					}
					catch (SPException)
					{
					}
				}
				if (val2 == null && (int)((SPFieldUser)((val is SPFieldUser) ? val : null)).SelectionMode == 1)
				{
					try
					{
						val2 = (SPPrincipal)(object)task.Web.SiteGroups[array3[0]];
					}
					catch (SPException)
					{
					}
				}
				htFormData[text] = val2;
			}
			else if ((int)val.Type == 4)
			{
				if (string.IsNullOrEmpty((string)htFormData[text]))
				{
					htFormData[text] = null;
				}
				else
				{
					htFormData[text] = ToDate((string)htFormData[text]);
				}
			}
			else if ((int)val.Type == 15 && !string.IsNullOrEmpty((string)htFormData[text]))
			{
				htFormData[text] = ConvertMultiChoiceFieldValue((string)htFormData[text], toSharePoint: true);
			}
		}
	}

	internal static string ConvertMultiChoiceFieldValue(string fieldValue, bool toSharePoint)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (string.IsNullOrEmpty(fieldValue))
		{
			return string.Empty;
		}
		string result = string.Empty;
		if (toSharePoint)
		{
			StringReader stringReader = null;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				stringReader = new StringReader("<Values>" + fieldValue + "</Values>");
				using (XmlReader reader = XmlReader.Create(stringReader))
				{
					stringReader = null;
					xmlDocument.Load(reader);
				}
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//*[local-name()='Value']");
				SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue();
				foreach (XmlNode item in xmlNodeList)
				{
					if (!string.IsNullOrEmpty(item.InnerText))
					{
						val.Add(item.InnerText);
					}
				}
				result = ((object)val).ToString();
			}
			catch (XmlException)
			{
			}
			finally
			{
				if (stringReader != null)
				{
					stringReader.Close();
					stringReader = null;
				}
			}
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = null;
			try
			{
				stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
				using XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
				stringWriter = null;
				SPFieldMultiChoiceValue val2 = new SPFieldMultiChoiceValue(fieldValue);
				for (int i = 0; i < val2.Count; i++)
				{
					if (!string.IsNullOrEmpty(val2[i]))
					{
						xmlTextWriter.WriteStartElement("Value");
						xmlTextWriter.WriteString(val2[i]);
						xmlTextWriter.WriteEndElement();
					}
				}
			}
			finally
			{
				stringWriter?.Close();
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	internal static bool IsNoteTypePresetField(string field)
	{
		if (string.IsNullOrEmpty(field))
		{
			return false;
		}
		if (!(field == "FieldName_ConsolidatedComments") && !(field == "FieldName_Comments"))
		{
			return field == "FieldName_NewDescription";
		}
		return true;
	}

	internal static void PopulateExtendedProperties(XPathNavigator fieldNavigator, XmlNamespaceManager nsManager, string value)
	{
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader("<root " + value + " />");
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			if (xmlTextReader.MoveToContent() != XmlNodeType.Element || !xmlTextReader.HasAttributes)
			{
				return;
			}
			while (xmlTextReader.MoveToNextAttribute())
			{
				string text = xmlTextReader.Name;
				if (text.StartsWith("ows_", StringComparison.Ordinal))
				{
					text = text.Substring(4);
				}
				if (IsNoteTypePresetField(text))
				{
					string xpath = "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW/d:" + text;
					XPathNavigator xPathNavigator = fieldNavigator.SelectSingleNode(xpath, nsManager);
					if (xPathNavigator != null)
					{
						string value2 = xmlTextReader.Value;
						string value3 = value2.Replace("<br />", "\n");
						xPathNavigator.SetValue(value3);
					}
				}
			}
		}
		finally
		{
			if (stringReader != null)
			{
				stringReader.Close();
				stringReader = null;
			}
		}
	}

	internal static void PopulateFieldValue(SPListItem task, SPField field, XPathNavigator fieldNavigator, XmlNamespaceManager nsManager, string value)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Invalid comparison between Unknown and I4
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Invalid comparison between Unknown and I4
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Invalid comparison between Unknown and I4
		if (fieldNavigator == null || field == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(value) && fieldNavigator.MoveToAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance"))
		{
			fieldNavigator.DeleteSelf();
		}
		if (field.Id == SPBuiltInFieldId.ExtendedProperties)
		{
			PopulateExtendedProperties(fieldNavigator, nsManager, value);
			fieldNavigator.SetValue(value);
		}
		else if ((int)field.Type == 20)
		{
			string[] array = ToUsers(value);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i += 2)
			{
				int id = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
				Contact contact = Contact.FromPrincipalID(id, task.Web);
				if (contact != null)
				{
					stringBuilder.Append(Contact.ToPersonXml(contact, usePartnerControlsNamespace: true));
				}
			}
			if (stringBuilder.Length > 0)
			{
				fieldNavigator.InnerXml = stringBuilder.ToString();
			}
		}
		else if ((int)field.Type == 11)
		{
			SPFieldUrlValue val = new SPFieldUrlValue(value);
			fieldNavigator.SetValue(val.Url);
			if (!string.IsNullOrEmpty(val.Description) && fieldNavigator.MoveToAttribute("Description", string.Empty))
			{
				fieldNavigator.SetValue(val.Description);
			}
		}
		else if ((int)field.Type == 19)
		{
			SPFieldLookupValue val2 = new SPFieldLookupValue(value);
			fieldNavigator.SetValue(val2.LookupValue);
		}
		else if ((int)field.Type == 8)
		{
			int value2 = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (Convert.ToBoolean(value2))
			{
				fieldNavigator.SetValue("true");
			}
			else
			{
				fieldNavigator.SetValue("false");
			}
		}
		else if ((int)field.Type == 4)
		{
			if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result) && result.Kind == DateTimeKind.Unspecified)
			{
				result = DateTime.SpecifyKind(result, DateTimeKind.Local);
				SPRegionalSettings val3 = ((task.Web.CurrentUser == null || task.Web.CurrentUser.RegionalSettings == null) ? task.Web.RegionalSettings : task.Web.CurrentUser.RegionalSettings);
				DateTime value3 = val3.TimeZone.LocalTimeToUTC(result);
				fieldNavigator.SetValue(DateTime.SpecifyKind(value3, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture));
			}
		}
		else if ((int)field.Type == 3)
		{
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(field.GetProperty("RichText"), CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
			}
			if (flag)
			{
				string text = value.Replace("&nbsp;", "&#160;");
				XmlDocument xmlDocument = new XmlDocument();
				StringReader stringReader = null;
				try
				{
					stringReader = new StringReader("<root xmlns=\"http://www.w3.org/1999/xhtml\">" + text + "</root>");
					using XmlReader reader = XmlReader.Create(stringReader);
					stringReader = null;
					xmlDocument.Load(reader);
				}
				finally
				{
					if (stringReader != null)
					{
						stringReader.Close();
						stringReader = null;
					}
				}
				fieldNavigator.InnerXml = xmlDocument.FirstChild.InnerXml;
			}
			else
			{
				fieldNavigator.SetValue(value);
			}
		}
		else if ((int)field.Type == 15)
		{
			fieldNavigator.InnerXml = ConvertMultiChoiceFieldValue(value, toSharePoint: false);
		}
		else
		{
			fieldNavigator.SetValue(value);
		}
		if (string.IsNullOrEmpty(fieldNavigator.ToString()))
		{
			if (fieldNavigator.MoveToAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance"))
			{
				fieldNavigator.SetValue("true");
			}
			else
			{
				fieldNavigator.CreateAttribute("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			}
		}
	}

	internal static void PopulateInfoPathXml(SPListItem task, XPathNavigator dataFields)
	{
		XmlDocument xmlDocument = new XmlDocument();
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(task.Xml);
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		finally
		{
			stringReader?.Close();
		}
		XmlNode firstChild = xmlDocument.FirstChild;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(dataFields.NameTable);
		xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
		xmlNamespaceManager.AddNamespace("d", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
		foreach (XmlAttribute attribute in firstChild.Attributes)
		{
			string text = XmlConvert.DecodeName(attribute.LocalName);
			if (!text.StartsWith("ows_", StringComparison.Ordinal))
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			flag = ((SPItem)task).Fields.ContainsField(text);
			if (!flag)
			{
				flag = ((SPItem)task).Fields.ContainsFieldWithStaticName(text);
				flag2 = true;
			}
			if (!flag)
			{
				continue;
			}
			SPField val = null;
			try
			{
				val = (flag2 ? ((SPItem)task).Fields.TryGetFieldByStaticName(text) : ((SPItem)task).Fields.GetField(text));
			}
			catch
			{
			}
			if (val == null)
			{
				continue;
			}
			string value = attribute.Value;
			string xpath = "d:SharePointListItem_RW/d:" + val.StaticName;
			XPathNavigator xPathNavigator = dataFields.SelectSingleNode(xpath, xmlNamespaceManager);
			if (xPathNavigator == null && !val.StaticName.Equals(val.InternalName, StringComparison.Ordinal))
			{
				xpath = "d:SharePointListItem_RW/d:" + val.InternalName;
				xPathNavigator = dataFields.SelectSingleNode(xpath, xmlNamespaceManager);
				if (xPathNavigator == null)
				{
					continue;
				}
			}
			try
			{
				PopulateFieldValue(task, val, xPathNavigator, xmlNamespaceManager, value);
			}
			catch
			{
			}
		}
	}

	private static void SetDateTimeToUtcInXmlNode(SPContext context, ref XmlDocument xd, XmlNode xn)
	{
		foreach (XmlNode childNode in xn.ChildNodes)
		{
			if (!childNode.HasChildNodes)
			{
				continue;
			}
			if (childNode.ChildNodes.Count == 1 && !childNode.FirstChild.HasChildNodes)
			{
				if (DateTime.TryParseExact(childNode.InnerText, "s", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
				{
					result = DateTime.SpecifyKind(result, DateTimeKind.Local);
					DateTime value = context.RegionalSettings.TimeZone.LocalTimeToUTC(result);
					childNode.InnerText = DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
				}
			}
			else
			{
				SetDateTimeToUtcInXmlNode(context, ref xd, childNode);
			}
		}
	}

	internal static string NormalizeDateTime(SPContext context, string formData)
	{
		if (string.IsNullOrEmpty(formData))
		{
			return formData;
		}
		XmlDocument xd = new XmlDocument();
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(formData);
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xd.Load(xmlTextReader);
		}
		catch (XmlException)
		{
			return formData;
		}
		finally
		{
			stringReader?.Close();
		}
		XmlNode firstChild = xd.FirstChild;
		if (firstChild.LocalName == "myFields")
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xd.NameTable);
			xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
			xmlNamespaceManager.AddNamespace("d", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
			string xpath = "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW";
			XmlNode xmlNode = xd.SelectSingleNode(xpath, xmlNamespaceManager);
			if (xmlNode == null)
			{
				return formData;
			}
			SetDateTimeToUtcInXmlNode(context, ref xd, xmlNode);
		}
		return xd.InnerXml;
	}
}
