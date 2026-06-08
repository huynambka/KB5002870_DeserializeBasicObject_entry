using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200130F RID: 4879
	[SubsetCallableType]
	[Parent(typeof(SPContentType))]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPXmlDocumentCollection : SPBaseCollection
	{
		// Token: 0x14000029 RID: 41
		// (add) Token: 0x0600C27A RID: 49786 RVA: 0x004EB064 File Offset: 0x004E9264
		// (remove) Token: 0x0600C27B RID: 49787 RVA: 0x004EB09C File Offset: 0x004E929C
		internal event EventHandler<SPChangeEntry> Changed;

		// Token: 0x0600C27C RID: 49788 RVA: 0x004EB0D1 File Offset: 0x004E92D1
		private void OnChanged(SPChangeEntry ce)
		{
			if (this.Changed == null || this.m_bLoading)
			{
				return;
			}
			this.Changed(this, ce);
		}

		// Token: 0x0600C27D RID: 49789 RVA: 0x004EB0F1 File Offset: 0x004E92F1
		internal void AttachMonitor(SPChangeMonitor cm)
		{
			if (this.m_cm != null)
			{
				this.DetachMonitor();
			}
			cm.Attach(ref this.Changed);
		}

		// Token: 0x0600C27E RID: 49790 RVA: 0x004EB10D File Offset: 0x004E930D
		internal void DetachMonitor()
		{
			if (this.m_cm != null)
			{
				this.m_cm.Detach(ref this.Changed);
			}
			this.m_cm = null;
		}

		// Token: 0x17003A33 RID: 14899
		// (get) Token: 0x0600C27F RID: 49791 RVA: 0x004EB12F File Offset: 0x004E932F
		// (set) Token: 0x0600C280 RID: 49792 RVA: 0x004EB137 File Offset: 0x004E9337
		[Container]
		internal SPContentType Parent
		{
			get
			{
				return this.m_ct;
			}
			set
			{
				this.m_ct = value;
			}
		}

		// Token: 0x0600C281 RID: 49793 RVA: 0x004EB140 File Offset: 0x004E9340
		[Blank]
		internal SPXmlDocumentCollection()
		{
			this.m_rg = new ArrayList();
			this.m_dict = new HybridDictionary();
		}

		// Token: 0x0600C282 RID: 49794 RVA: 0x004EB160 File Offset: 0x004E9360
		[LoadXml]
		internal void Load(XmlReader xrdr)
		{
			this.m_bLoading = true;
			this.m_rg = new ArrayList();
			this.m_dict = new HybridDictionary();
			xrdr.Read();
			while (xrdr.LocalName == "XmlDocument")
			{
				if (xrdr.MoveToAttribute("NamespaceURI"))
				{
					string value = xrdr.Value;
					xrdr.MoveToElement();
					string text = xrdr.ReadInnerXml();
					if (text.Length > 0 && text[0] != '<')
					{
						byte[] array = Convert.FromBase64String(text);
						text = SPUtility.StringFromByteArray(array);
						if (this.Parent.Localized && SPLocalizationCollection.HasLocalizations(text) && this.Parent != null && this.Parent.List == null && this.Parent.Web != null)
						{
							this.Parent.Localize(text, out text);
						}
					}
					this.AddString(text, value);
				}
				else
				{
					xrdr.MoveToElement();
					xrdr.ReadInnerXml();
				}
			}
			this.m_bDirty = false;
			this.m_bLoading = false;
		}

		// Token: 0x0600C283 RID: 49795 RVA: 0x004EB260 File Offset: 0x004E9460
		internal void AddString(string strXml, string strNamespace)
		{
			if (!this.m_dict.Contains(strNamespace))
			{
				this.m_rg.Add(strXml);
				this.m_dict[strNamespace] = strXml;
				return;
			}
			throw new SPException(SPResource.GetString("DuplicateName", new object[] { strNamespace }));
		}

		// Token: 0x0600C284 RID: 49796 RVA: 0x004EB2B4 File Offset: 0x004E94B4
		[SaveXml]
		internal void Save(XmlWriter xwtr, bool isForDb)
		{
			xwtr.WriteStartElement("XmlDocuments");
			foreach (object obj in this.m_dict.Keys)
			{
				string text = (string)obj;
				xwtr.WriteStartElement("XmlDocument");
				xwtr.WriteAttributeString("NamespaceURI", text);
				string text2 = this.m_dict[text] as string;
				if (isForDb)
				{
					byte[] array = SPUtility.ByteArrayFromString(text2);
					xwtr.WriteBase64(array, 0, array.Length);
				}
				else
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					xmlDocument.DocumentElement.WriteTo(xwtr);
				}
				xwtr.WriteEndElement();
			}
			xwtr.WriteEndElement();
			this.m_bDirty = false;
		}

		// Token: 0x0600C285 RID: 49797 RVA: 0x004EB3C0 File Offset: 0x004E95C0
		internal void Save(XmlTextWriter xwtr)
		{
			this.Save(xwtr, true);
		}

		// Token: 0x0600C286 RID: 49798 RVA: 0x004EB3CC File Offset: 0x004E95CC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public void Add(XmlDocument document)
		{
			if (!this.m_dict.Contains(document.DocumentElement.NamespaceURI))
			{
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
				document.WriteTo(xmlTextWriter);
				xmlTextWriter.Flush();
				xmlTextWriter.Close();
				string text = stringBuilder.ToString();
				this.m_rg.Add(text);
				this.m_dict[document.DocumentElement.NamespaceURI] = text;
				this.m_bDirty = true;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Add, null, document, MethodBase.GetCurrentMethod());
				}
				this.OnChanged(spchangeEntry);
				if (SPEventReceiverDefinitionCollection.NameSpace == document.DocumentElement.NamespaceURI)
				{
					this.Parent.EventReceiversChanged = true;
					return;
				}
			}
			else if (this.m_ct == null || !this.m_ct.PushingDown)
			{
				throw new SPException(SPResource.GetString("DuplicateName", new object[] { document.DocumentElement.NamespaceURI }));
			}
		}

		// Token: 0x0600C287 RID: 49799 RVA: 0x004EB4CC File Offset: 0x004E96CC
		public void Delete(string namespaceUri)
		{
			if (this.m_dict.Contains(namespaceUri))
			{
				string text = this.m_dict[namespaceUri] as string;
				this.m_dict.Remove(namespaceUri);
				this.m_rg.Remove(text);
				this.m_bDirty = true;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Delete, namespaceUri, null, MethodBase.GetCurrentMethod());
				}
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A34 RID: 14900
		public string this[int index]
		{
			get
			{
				return this.m_rg[index] as string;
			}
		}

		// Token: 0x17003A35 RID: 14901
		[Child(typeof(XmlDocument))]
		public string this[string namespaceUri]
		{
			get
			{
				return this.m_dict[namespaceUri] as string;
			}
		}

		// Token: 0x17003A36 RID: 14902
		// (get) Token: 0x0600C28A RID: 49802 RVA: 0x004EB55D File Offset: 0x004E975D
		internal override bool IsDirty
		{
			get
			{
				return this.m_bDirty;
			}
		}

		// Token: 0x17003A37 RID: 14903
		// (get) Token: 0x0600C28B RID: 49803 RVA: 0x004EB565 File Offset: 0x004E9765
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rg.Count;
			}
		}

		// Token: 0x0600C28C RID: 49804 RVA: 0x004EB572 File Offset: 0x004E9772
		internal override object ItemAtIndex(int iIndex)
		{
			return this.m_rg[iIndex];
		}

		// Token: 0x0600C28D RID: 49805 RVA: 0x004EB580 File Offset: 0x004E9780
		internal override void Undirty()
		{
			this.m_bDirty = false;
		}

		// Token: 0x0600C28E RID: 49806 RVA: 0x004EB589 File Offset: 0x004E9789
		internal bool Contains(string namespaceUri)
		{
			return this.m_dict.Contains(namespaceUri);
		}

		// Token: 0x17003A38 RID: 14904
		// (get) Token: 0x0600C28F RID: 49807 RVA: 0x004EB597 File Offset: 0x004E9797
		internal ICollection Namespaces
		{
			get
			{
				return this.m_dict.Keys;
			}
		}

		// Token: 0x0600C290 RID: 49808 RVA: 0x004EB5A4 File Offset: 0x004E97A4
		internal bool SetLoading(bool bLoading)
		{
			bool bLoading2 = this.m_bLoading;
			this.m_bLoading = bLoading;
			return bLoading2;
		}

		// Token: 0x04007250 RID: 29264
		private ArrayList m_rg;

		// Token: 0x04007251 RID: 29265
		private HybridDictionary m_dict;

		// Token: 0x04007252 RID: 29266
		private bool m_bDirty;

		// Token: 0x04007253 RID: 29267
		private bool m_bLoading;

		// Token: 0x04007254 RID: 29268
		private SPChangeMonitor m_cm;

		// Token: 0x04007255 RID: 29269
		private SPContentType m_ct;
	}
}
