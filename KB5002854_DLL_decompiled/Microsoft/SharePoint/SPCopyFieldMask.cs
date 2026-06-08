using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPCopyFieldMask
{
	private const string FIELD_INFO = "FieldInfo";

	private const string FIELD = "Field";

	private const string NAME = "Name";

	private const string MASKED_OUT = "MaskedOut";

	private Hashtable m_mskdFlds;

	private SPListItem m_item;

	private uint m_version;

	private bool m_dirty;

	public static string StreamFieldName => "_vti_copyfieldstreamname";

	public SPListItem Parent => m_item;

	internal bool IsDirty => m_dirty;

	internal SPCopyFieldMask(SPListItem item)
	{
		SPFile file = item.File;
		if (file == null || !file.Exists)
		{
			throw new ArgumentException();
		}
		m_item = item;
		m_mskdFlds = new Hashtable();
		SPWeb parentWeb = m_item.ListItems.List.ParentWeb;
		SPRequest request = parentWeb.Request;
		string versionIndependentProp = request.GetVersionIndependentProp(parentWeb.Url, m_item.ListItems.List.InternalName, file.ServerRelativeUrl, "vti_copymaskedoutfieldnames", out m_version);
		UnpackNames(versionIndependentProp);
	}

	internal void Update(uint version)
	{
		SPWeb parentWeb = m_item.ListItems.List.ParentWeb;
		SPRequest request = parentWeb.Request;
		m_version = version;
		if (IsDirty)
		{
			string[] array = new string[1];
			string[] array2 = new string[1];
			array[0] = "vti_copymaskedoutfieldnames";
			array2[0] = PackNames();
			object pvarPropNames = array;
			object pvarPropValues = array2;
			request.SetVersionIndependentPropsAdditive(parentWeb.Url, m_item.ListItems.List.InternalName, m_item.File.ServerRelativeUrl, m_item.ID, ref pvarPropNames, ref pvarPropValues, ref m_version);
		}
		m_dirty = false;
	}

	internal void Update()
	{
		Update(m_version);
	}

	private void UnpackNames(string xml)
	{
		if (xml.Length == 0)
		{
			return;
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode xmlNode = xmlDocument["FieldInfo"];
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				string value = childNode.Attributes["Name"].Value;
				if (Convert.ToBoolean(childNode.Attributes["MaskedOut"].Value, CultureInfo.InvariantCulture))
				{
					m_mskdFlds.Add(value, value);
				}
			}
		}
		catch (Exception)
		{
			throw new SPException(SPResource.GetString("CopyMaskPropertyCorrupted"));
		}
	}

	private string PackNames()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, string.Empty, "FieldInfo", string.Empty);
		foreach (string key in m_mskdFlds.Keys)
		{
			XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, string.Empty, "Field", string.Empty);
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(string.Empty, "Name", string.Empty);
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute(string.Empty, "MaskedOut", string.Empty);
			xmlAttribute.Value = key;
			xmlAttribute2.Value = true.ToString(CultureInfo.InvariantCulture);
			xmlNode2.Attributes.Append(xmlAttribute);
			xmlNode2.Attributes.Append(xmlAttribute2);
			xmlNode.AppendChild(xmlNode2);
		}
		xmlDocument.AppendChild(xmlNode);
		return xmlDocument.OuterXml;
	}

	public bool IsMasked(string fieldName)
	{
		fieldName = SanitizeFieldName(fieldName);
		return m_mskdFlds.Contains(fieldName);
	}

	public void SetMask(string fieldName, bool maskOn)
	{
		fieldName = SanitizeFieldName(fieldName);
		if (maskOn && !m_mskdFlds.Contains(fieldName))
		{
			m_mskdFlds.Add(fieldName, fieldName);
			m_dirty = true;
		}
		else if (!maskOn)
		{
			m_mskdFlds.Remove(fieldName);
			m_dirty = true;
		}
	}

	private string SanitizeFieldName(string fieldName)
	{
		if (!fieldName.StartsWith("{"))
		{
			return fieldName;
		}
		return fieldName.ToLower(CultureInfo.InvariantCulture);
	}
}
