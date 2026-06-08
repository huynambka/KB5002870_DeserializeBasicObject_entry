using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPLocalizationCollection : StringDictionary
{
	internal const string Prefix = "$Resources:";

	internal const int CchPrefix = 11;

	private SPFile m_file;

	private static readonly char[] s_rgchInvalid = new char[12]
	{
		';', '"', '\'', '<', '>', ' ', '$', '/', '&', '\t',
		'\r', '\n'
	};

	private SPFileCollection FilesEnsure
	{
		get
		{
			SPFolder sPFolder = m_file.ParentFolder;
			if (!sPFolder.Exists)
			{
				SPWeb rootWeb = m_file.Web.Site.RootWeb;
				Stack stack = new Stack();
				sPFolder = rootWeb.GetFolder(sPFolder.ServerRelativeUrl);
				while (!sPFolder.Exists)
				{
					stack.Push(sPFolder);
					sPFolder = sPFolder.ParentFolder;
				}
				while (stack.Count > 0)
				{
					SPFolder sPFolder2 = stack.Pop() as SPFolder;
					sPFolder.SubFolders.Add(sPFolder2.Name);
					sPFolder = sPFolder.SubFolders[sPFolder2.Name];
				}
			}
			return sPFolder.Files;
		}
	}

	internal event EventHandler<EventArgs> Created;

	internal SPLocalizationCollection(SPFile file)
	{
		m_file = file;
	}

	internal void Load(SPFile file)
	{
		Stream stream = file.OpenBinaryStream();
		XmlTextReader xmlTextReader = new XmlTextReader(stream);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.LocalName == "Data")
			{
				string attribute = xmlTextReader.GetAttribute("Name");
				xmlTextReader.Read();
				if (xmlTextReader.LocalName == "Value")
				{
					string value = xmlTextReader.ReadInnerXml();
					this[attribute] = value;
				}
			}
		}
		stream.Close();
	}

	internal void Save(XmlWriter xwtr)
	{
		xwtr.WriteStartElement("root");
		foreach (string key in Keys)
		{
			xwtr.WriteStartElement("Data");
			xwtr.WriteAttributeString("Name", key);
			xwtr.WriteStartElement("Value");
			xwtr.WriteString(this[key]);
			xwtr.WriteEndElement();
			xwtr.WriteEndElement();
		}
		xwtr.WriteEndElement();
		xwtr.Flush();
	}

	internal void Localize(string strXml, out string strOut)
	{
		StringBuilder stringBuilder = new StringBuilder(strXml.Length);
		int num = 0;
		int num2 = strXml.IndexOf("$Resources:", num);
		if (num2 < 0)
		{
			strOut = strXml;
			return;
		}
		while (num2 >= 0)
		{
			stringBuilder.Append(strXml, num, num2 - num);
			num2 += 11;
			int num3 = strXml.IndexOfAny(s_rgchInvalid, num2);
			if (num3 < 0)
			{
				num3 = strXml.Length;
			}
			string text = strXml.Substring(num2, num3 - num2);
			if (ContainsKey(text))
			{
				stringBuilder.Append(this[text]);
			}
			else
			{
				stringBuilder.Append("$Resources:");
				stringBuilder.Append(text);
			}
			if (num3 < strXml.Length && strXml[num3] == ';')
			{
				num3++;
			}
			num = num3;
			num2 = strXml.IndexOf("$Resources:", num);
		}
		stringBuilder.Append(strXml, num, strXml.Length - num);
		strOut = stringBuilder.ToString();
	}

	public void Update()
	{
		Stream stream = new MemoryStream();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, Encoding.UTF8);
		Save(xmlTextWriter);
		stream.Position = 0L;
		if (m_file.Exists)
		{
			m_file.SaveBinary(stream);
		}
		else
		{
			SPFileCollection filesEnsure = FilesEnsure;
			filesEnsure.Add(m_file.Name, stream, overwrite: false);
			if (this.Created != null)
			{
				this.Created(this, null);
			}
		}
		xmlTextWriter.Close();
	}

	internal static bool HasLocalizations(string str)
	{
		if (str != null)
		{
			return str.IndexOf("$Resources:") >= 0;
		}
		return false;
	}

	internal static bool HasLocalizations(SPChunkedStringBuffer buf)
	{
		if (buf != null)
		{
			return buf.IndexOf("$Resources:") >= 0;
		}
		return false;
	}
}
