using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000870 RID: 2160
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDocumentParser : SPAutoSerializingObject
	{
		// Token: 0x170018C6 RID: 6342
		// (get) Token: 0x060058B4 RID: 22708 RVA: 0x002AC05C File Offset: 0x002AA25C
		public string FileExtension
		{
			get
			{
				return this.m_FileExtension;
			}
		}

		// Token: 0x170018C7 RID: 6343
		// (get) Token: 0x060058B5 RID: 22709 RVA: 0x002AC064 File Offset: 0x002AA264
		public Guid ClassId
		{
			get
			{
				return this.m_ClassId;
			}
		}

		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x060058B6 RID: 22710 RVA: 0x002AC06C File Offset: 0x002AA26C
		public string ProgId
		{
			get
			{
				return this.m_ProgId;
			}
		}

		// Token: 0x060058B7 RID: 22711 RVA: 0x002AC074 File Offset: 0x002AA274
		public SPDocumentParser()
		{
		}

		// Token: 0x060058B8 RID: 22712 RVA: 0x002AC07C File Offset: 0x002AA27C
		public SPDocumentParser(string progId, string fileExtension)
		{
			this.m_ProgId = progId;
			int num = SPDocumentParser.NativeMethods.CLSIDFromProgID(progId, out this.m_ClassId);
			Marshal.ThrowExceptionForHR(num);
			this.m_FileExtension = fileExtension.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x060058B9 RID: 22713 RVA: 0x002AC0BC File Offset: 0x002AA2BC
		internal static Dictionary<string, SPDocumentParser> InitializePluggableParsers()
		{
			Dictionary<string, SPDocumentParser> dictionary = new Dictionary<string, SPDocumentParser>(StringComparer.InvariantCultureIgnoreCase);
			XmlDocument xmlDocument = SPDocumentParser.LoadDocparserXml();
			foreach (object obj in xmlDocument.DocumentElement)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "docParser")
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					string value = xmlElement.Attributes["ProgId"].Value;
					string value2 = xmlElement.Attributes["name"].Value;
					SPDocumentParser spdocumentParser = new SPDocumentParser(value, value2);
					dictionary.Add(value2, spdocumentParser);
				}
			}
			return dictionary;
		}

		// Token: 0x060058BA RID: 22714 RVA: 0x002AC184 File Offset: 0x002AA384
		internal void UpdateProgIdClassId(string progId)
		{
			this.m_ProgId = progId;
			int num = SPDocumentParser.NativeMethods.CLSIDFromProgID(progId, out this.m_ClassId);
			Marshal.ThrowExceptionForHR(num);
		}

		// Token: 0x060058BB RID: 22715 RVA: 0x002AC1AC File Offset: 0x002AA3AC
		private static XmlDocument LoadDocparserXml()
		{
			string text = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH) + "\\docparse.xml";
			FileStream fileStream = File.OpenRead(text);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(fileStream);
			fileStream.Close();
			return xmlDocument;
		}

		// Token: 0x040035FE RID: 13822
		private const string TAG_DocParser = "docParser";

		// Token: 0x040035FF RID: 13823
		private const string ATTR_ProgId = "ProgId";

		// Token: 0x04003600 RID: 13824
		private const string ATTR_Name = "name";

		// Token: 0x04003601 RID: 13825
		[Persisted]
		private Guid m_ClassId;

		// Token: 0x04003602 RID: 13826
		[Persisted]
		private string m_ProgId;

		// Token: 0x04003603 RID: 13827
		[Persisted]
		private string m_FileExtension;

		// Token: 0x02000871 RID: 2161
		private class NativeMethods
		{
			// Token: 0x060058BC RID: 22716
			[DllImport("ole32.dll", CharSet = CharSet.Unicode)]
			internal static extern int CLSIDFromProgID(string progId, out Guid guid);
		}
	}
}
