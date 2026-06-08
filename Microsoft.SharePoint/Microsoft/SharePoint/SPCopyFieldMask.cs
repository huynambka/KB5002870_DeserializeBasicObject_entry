using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001327 RID: 4903
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCopyFieldMask
	{
		// Token: 0x0600C41C RID: 50204 RVA: 0x004F237C File Offset: 0x004F057C
		internal SPCopyFieldMask(SPListItem item)
		{
			SPFile file = item.File;
			if (file == null || !file.Exists)
			{
				throw new ArgumentException();
			}
			this.m_item = item;
			this.m_mskdFlds = new Hashtable();
			SPWeb parentWeb = this.m_item.ListItems.List.ParentWeb;
			SPRequest request = parentWeb.Request;
			string versionIndependentProp = request.GetVersionIndependentProp(parentWeb.Url, this.m_item.ListItems.List.InternalName, file.ServerRelativeUrl, "vti_copymaskedoutfieldnames", out this.m_version);
			this.UnpackNames(versionIndependentProp);
		}

		// Token: 0x17003AE8 RID: 15080
		// (get) Token: 0x0600C41D RID: 50205 RVA: 0x004F2410 File Offset: 0x004F0610
		public static string StreamFieldName
		{
			get
			{
				return "_vti_copyfieldstreamname";
			}
		}

		// Token: 0x17003AE9 RID: 15081
		// (get) Token: 0x0600C41E RID: 50206 RVA: 0x004F2417 File Offset: 0x004F0617
		public SPListItem Parent
		{
			get
			{
				return this.m_item;
			}
		}

		// Token: 0x0600C41F RID: 50207 RVA: 0x004F2420 File Offset: 0x004F0620
		internal void Update(uint version)
		{
			SPWeb parentWeb = this.m_item.ListItems.List.ParentWeb;
			SPRequest request = parentWeb.Request;
			this.m_version = version;
			if (this.IsDirty)
			{
				string[] array = new string[1];
				string[] array2 = new string[1];
				array[0] = "vti_copymaskedoutfieldnames";
				array2[0] = this.PackNames();
				object obj = array;
				object obj2 = array2;
				request.SetVersionIndependentPropsAdditive(parentWeb.Url, this.m_item.ListItems.List.InternalName, this.m_item.File.ServerRelativeUrl, this.m_item.ID, ref obj, ref obj2, ref this.m_version);
			}
			this.m_dirty = false;
		}

		// Token: 0x17003AEA RID: 15082
		// (get) Token: 0x0600C420 RID: 50208 RVA: 0x004F24CB File Offset: 0x004F06CB
		internal bool IsDirty
		{
			get
			{
				return this.m_dirty;
			}
		}

		// Token: 0x0600C421 RID: 50209 RVA: 0x004F24D3 File Offset: 0x004F06D3
		internal void Update()
		{
			this.Update(this.m_version);
		}

		// Token: 0x0600C422 RID: 50210 RVA: 0x004F24E4 File Offset: 0x004F06E4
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
				foreach (object obj in xmlNode.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					string value = xmlNode2.Attributes["Name"].Value;
					if (Convert.ToBoolean(xmlNode2.Attributes["MaskedOut"].Value, CultureInfo.InvariantCulture))
					{
						this.m_mskdFlds.Add(value, value);
					}
				}
			}
			catch (Exception)
			{
				throw new SPException(SPResource.GetString("CopyMaskPropertyCorrupted", new object[0]));
			}
		}

		// Token: 0x0600C423 RID: 50211 RVA: 0x004F25F8 File Offset: 0x004F07F8
		private string PackNames()
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, string.Empty, "FieldInfo", string.Empty);
			foreach (object obj in this.m_mskdFlds.Keys)
			{
				string text = (string)obj;
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, string.Empty, "Field", string.Empty);
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(string.Empty, "Name", string.Empty);
				XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute(string.Empty, "MaskedOut", string.Empty);
				xmlAttribute.Value = text;
				xmlAttribute2.Value = true.ToString(CultureInfo.InvariantCulture);
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlNode2.Attributes.Append(xmlAttribute2);
				xmlNode.AppendChild(xmlNode2);
			}
			xmlDocument.AppendChild(xmlNode);
			return xmlDocument.OuterXml;
		}

		// Token: 0x0600C424 RID: 50212 RVA: 0x004F2710 File Offset: 0x004F0910
		public bool IsMasked(string fieldName)
		{
			fieldName = this.SanitizeFieldName(fieldName);
			return this.m_mskdFlds.Contains(fieldName);
		}

		// Token: 0x0600C425 RID: 50213 RVA: 0x004F2728 File Offset: 0x004F0928
		public void SetMask(string fieldName, bool maskOn)
		{
			fieldName = this.SanitizeFieldName(fieldName);
			if (maskOn && !this.m_mskdFlds.Contains(fieldName))
			{
				this.m_mskdFlds.Add(fieldName, fieldName);
				this.m_dirty = true;
				return;
			}
			if (!maskOn)
			{
				this.m_mskdFlds.Remove(fieldName);
				this.m_dirty = true;
			}
		}

		// Token: 0x0600C426 RID: 50214 RVA: 0x004F277A File Offset: 0x004F097A
		private string SanitizeFieldName(string fieldName)
		{
			if (!fieldName.StartsWith("{"))
			{
				return fieldName;
			}
			return fieldName.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x04007301 RID: 29441
		private const string FIELD_INFO = "FieldInfo";

		// Token: 0x04007302 RID: 29442
		private const string FIELD = "Field";

		// Token: 0x04007303 RID: 29443
		private const string NAME = "Name";

		// Token: 0x04007304 RID: 29444
		private const string MASKED_OUT = "MaskedOut";

		// Token: 0x04007305 RID: 29445
		private Hashtable m_mskdFlds;

		// Token: 0x04007306 RID: 29446
		private SPListItem m_item;

		// Token: 0x04007307 RID: 29447
		private uint m_version;

		// Token: 0x04007308 RID: 29448
		private bool m_dirty;
	}
}
