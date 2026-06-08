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

namespace Microsoft.SharePoint;

[Parent(typeof(SPContentType))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPXmlDocumentCollection : SPBaseCollection
{
	private ArrayList m_rg;

	private HybridDictionary m_dict;

	private bool m_bDirty;

	private bool m_bLoading;

	private SPChangeMonitor m_cm;

	private SPContentType m_ct;

	[Container]
	internal SPContentType Parent
	{
		get
		{
			return m_ct;
		}
		set
		{
			m_ct = value;
		}
	}

	public string this[int index] => m_rg[index] as string;

	[Child(typeof(XmlDocument))]
	public string this[string namespaceUri] => m_dict[namespaceUri] as string;

	internal override bool IsDirty => m_bDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rg.Count;
		}
	}

	internal ICollection Namespaces => m_dict.Keys;

	internal event EventHandler<SPChangeEntry> Changed;

	private void OnChanged(SPChangeEntry ce)
	{
		if (this.Changed != null && !m_bLoading)
		{
			this.Changed(this, ce);
		}
	}

	internal void AttachMonitor(SPChangeMonitor cm)
	{
		if (m_cm != null)
		{
			DetachMonitor();
		}
		cm.Attach(ref this.Changed);
	}

	internal void DetachMonitor()
	{
		if (m_cm != null)
		{
			m_cm.Detach(ref this.Changed);
		}
		m_cm = null;
	}

	[Blank]
	internal SPXmlDocumentCollection()
	{
		m_rg = new ArrayList();
		m_dict = new HybridDictionary();
	}

	[LoadXml]
	internal void Load(XmlReader xrdr)
	{
		m_bLoading = true;
		m_rg = new ArrayList();
		m_dict = new HybridDictionary();
		xrdr.Read();
		while (xrdr.LocalName == "XmlDocument")
		{
			if (xrdr.MoveToAttribute("NamespaceURI"))
			{
				string value = xrdr.Value;
				xrdr.MoveToElement();
				string strOut = xrdr.ReadInnerXml();
				if (strOut.Length > 0 && strOut[0] != '<')
				{
					byte[] rgb = Convert.FromBase64String(strOut);
					strOut = SPUtility.StringFromByteArray(rgb);
					if (Parent.Localized && SPLocalizationCollection.HasLocalizations(strOut) && Parent != null && Parent.List == null && Parent.Web != null)
					{
						Parent.Localize(strOut, out strOut);
					}
				}
				AddString(strOut, value);
			}
			else
			{
				xrdr.MoveToElement();
				xrdr.ReadInnerXml();
			}
		}
		m_bDirty = false;
		m_bLoading = false;
	}

	internal void AddString(string strXml, string strNamespace)
	{
		if (!m_dict.Contains(strNamespace))
		{
			m_rg.Add(strXml);
			m_dict[strNamespace] = strXml;
			return;
		}
		throw new SPException(SPResource.GetString("DuplicateName", strNamespace));
	}

	[SaveXml]
	internal void Save(XmlWriter xwtr, bool isForDb)
	{
		xwtr.WriteStartElement("XmlDocuments");
		foreach (string key in m_dict.Keys)
		{
			xwtr.WriteStartElement("XmlDocument");
			xwtr.WriteAttributeString("NamespaceURI", key);
			string text2 = m_dict[key] as string;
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
		m_bDirty = false;
	}

	internal void Save(XmlTextWriter xwtr)
	{
		Save(xwtr, isForDb: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public void Add(XmlDocument document)
	{
		if (!m_dict.Contains(document.DocumentElement.NamespaceURI))
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			document.WriteTo(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			string value = stringBuilder.ToString();
			m_rg.Add(value);
			m_dict[document.DocumentElement.NamespaceURI] = value;
			m_bDirty = true;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Add, null, document, MethodBase.GetCurrentMethod());
			}
			OnChanged(ce);
			if (SPEventReceiverDefinitionCollection.NameSpace == document.DocumentElement.NamespaceURI)
			{
				Parent.EventReceiversChanged = true;
			}
		}
		else if (m_ct == null || !m_ct.PushingDown)
		{
			throw new SPException(SPResource.GetString("DuplicateName", document.DocumentElement.NamespaceURI));
		}
	}

	public void Delete(string namespaceUri)
	{
		if (m_dict.Contains(namespaceUri))
		{
			string obj = m_dict[namespaceUri] as string;
			m_dict.Remove(namespaceUri);
			m_rg.Remove(obj);
			m_bDirty = true;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Delete, namespaceUri, null, MethodBase.GetCurrentMethod());
			}
			OnChanged(ce);
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return m_rg[iIndex];
	}

	internal override void Undirty()
	{
		m_bDirty = false;
	}

	internal bool Contains(string namespaceUri)
	{
		return m_dict.Contains(namespaceUri);
	}

	internal bool SetLoading(bool bLoading)
	{
		bool bLoading2 = m_bLoading;
		m_bLoading = bLoading;
		return bLoading2;
	}
}
