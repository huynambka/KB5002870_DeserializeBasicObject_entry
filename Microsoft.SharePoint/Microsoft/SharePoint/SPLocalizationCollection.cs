using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200152F RID: 5423
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPLocalizationCollection : StringDictionary
	{
		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600DE14 RID: 56852 RVA: 0x005759B8 File Offset: 0x00573BB8
		// (remove) Token: 0x0600DE15 RID: 56853 RVA: 0x005759F0 File Offset: 0x00573BF0
		internal event EventHandler<EventArgs> Created;

		// Token: 0x0600DE16 RID: 56854 RVA: 0x00575A25 File Offset: 0x00573C25
		internal SPLocalizationCollection(SPFile file)
		{
			this.m_file = file;
		}

		// Token: 0x0600DE17 RID: 56855 RVA: 0x00575A34 File Offset: 0x00573C34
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
						string text = xmlTextReader.ReadInnerXml();
						this[attribute] = text;
					}
				}
			}
			stream.Close();
		}

		// Token: 0x0600DE18 RID: 56856 RVA: 0x00575AB4 File Offset: 0x00573CB4
		internal void Save(XmlWriter xwtr)
		{
			xwtr.WriteStartElement("root");
			foreach (object obj in this.Keys)
			{
				string text = (string)obj;
				xwtr.WriteStartElement("Data");
				xwtr.WriteAttributeString("Name", text);
				xwtr.WriteStartElement("Value");
				xwtr.WriteString(this[text]);
				xwtr.WriteEndElement();
				xwtr.WriteEndElement();
			}
			xwtr.WriteEndElement();
			xwtr.Flush();
		}

		// Token: 0x0600DE19 RID: 56857 RVA: 0x00575B58 File Offset: 0x00573D58
		internal void Localize(string strXml, out string strOut)
		{
			StringBuilder stringBuilder = new StringBuilder(strXml.Length);
			int num = 0;
			int i = strXml.IndexOf("$Resources:", num);
			if (i < 0)
			{
				strOut = strXml;
				return;
			}
			while (i >= 0)
			{
				stringBuilder.Append(strXml, num, i - num);
				i += 11;
				int num2 = strXml.IndexOfAny(SPLocalizationCollection.s_rgchInvalid, i);
				if (num2 < 0)
				{
					num2 = strXml.Length;
				}
				string text = strXml.Substring(i, num2 - i);
				if (this.ContainsKey(text))
				{
					stringBuilder.Append(this[text]);
				}
				else
				{
					stringBuilder.Append("$Resources:");
					stringBuilder.Append(text);
				}
				if (num2 < strXml.Length && strXml[num2] == ';')
				{
					num2++;
				}
				num = num2;
				i = strXml.IndexOf("$Resources:", num);
			}
			stringBuilder.Append(strXml, num, strXml.Length - num);
			strOut = stringBuilder.ToString();
		}

		// Token: 0x0600DE1A RID: 56858 RVA: 0x00575C38 File Offset: 0x00573E38
		public void Update()
		{
			Stream stream = new MemoryStream();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, Encoding.UTF8);
			this.Save(xmlTextWriter);
			stream.Position = 0L;
			if (this.m_file.Exists)
			{
				this.m_file.SaveBinary(stream);
			}
			else
			{
				SPFileCollection filesEnsure = this.FilesEnsure;
				filesEnsure.Add(this.m_file.Name, stream, false);
				if (this.Created != null)
				{
					this.Created(this, null);
				}
			}
			xmlTextWriter.Close();
		}

		// Token: 0x17004450 RID: 17488
		// (get) Token: 0x0600DE1B RID: 56859 RVA: 0x00575CB8 File Offset: 0x00573EB8
		private SPFileCollection FilesEnsure
		{
			get
			{
				SPFolder spfolder = this.m_file.ParentFolder;
				if (!spfolder.Exists)
				{
					SPWeb rootWeb = this.m_file.Web.Site.RootWeb;
					Stack stack = new Stack();
					spfolder = rootWeb.GetFolder(spfolder.ServerRelativeUrl);
					while (!spfolder.Exists)
					{
						stack.Push(spfolder);
						spfolder = spfolder.ParentFolder;
					}
					while (stack.Count > 0)
					{
						SPFolder spfolder2 = stack.Pop() as SPFolder;
						spfolder.SubFolders.Add(spfolder2.Name);
						spfolder = spfolder.SubFolders[spfolder2.Name];
					}
				}
				return spfolder.Files;
			}
		}

		// Token: 0x0600DE1C RID: 56860 RVA: 0x00575D5B File Offset: 0x00573F5B
		internal static bool HasLocalizations(string str)
		{
			return str != null && str.IndexOf("$Resources:") >= 0;
		}

		// Token: 0x0600DE1D RID: 56861 RVA: 0x00575D73 File Offset: 0x00573F73
		internal static bool HasLocalizations(SPChunkedStringBuffer buf)
		{
			return buf != null && buf.IndexOf("$Resources:") >= 0;
		}

		// Token: 0x04008BDF RID: 35807
		internal const string Prefix = "$Resources:";

		// Token: 0x04008BE0 RID: 35808
		internal const int CchPrefix = 11;

		// Token: 0x04008BE1 RID: 35809
		private SPFile m_file;

		// Token: 0x04008BE2 RID: 35810
		private static readonly char[] s_rgchInvalid = new char[]
		{
			';', '"', '\'', '<', '>', ' ', '$', '/', '&', '\t',
			'\r', '\n'
		};
	}
}
