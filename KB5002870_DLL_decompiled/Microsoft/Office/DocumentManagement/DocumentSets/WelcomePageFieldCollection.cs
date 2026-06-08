using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[ClientCallableType(ServerTypeId = "D9662ECF-16A1-4530-84EA-029E69FF60AA", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, CollectionChildItemType = typeof(SPField))]
public class WelcomePageFieldCollection : IEnumerable<SPField>, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private IEnumerator m_htEnumerator;

		object IEnumerator.Current => ((KeyValuePair<int, SPField>)m_htEnumerator.Current).Value;

		internal Enumerator(SortedList<int, SPField> sl)
		{
			m_htEnumerator = sl.GetEnumerator();
		}

		bool IEnumerator.MoveNext()
		{
			return m_htEnumerator.MoveNext();
		}

		void IEnumerator.Reset()
		{
			m_htEnumerator.Reset();
		}
	}

	private string m_strXml = string.Empty;

	private bool m_bDirty;

	private DateTime m_LastModified = DateTime.UtcNow;

	private SPContentType m_ct;

	private SortedList<int, SPField> m_slFlds;

	private int iNextKey;

	public DateTime LastModified => m_LastModified;

	internal bool IsDirty => m_bDirty;

	public int Count => m_slFlds.Count;

	internal WelcomePageFieldCollection(SPContentType ctDocSet)
	{
		m_slFlds = new SortedList<int, SPField>();
		m_ct = ctDocSet;
		m_strXml = ctDocSet.XmlDocuments["http://schemas.microsoft.com/office/documentsets/welcomepagefields"];
		FetchCollection();
	}

	private void FetchCollection()
	{
		if (string.IsNullOrEmpty(m_strXml))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_strXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		DateTime.TryParse(documentElement.Attributes["LastModified"].Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out m_LastModified);
		foreach (XmlNode childNode in documentElement.ChildNodes)
		{
			string value = childNode.Attributes["id"].Value;
			Guid guid = new Guid(value);
			SPField val = null;
			try
			{
				val = m_ct.Fields[guid];
			}
			catch (ArgumentException)
			{
				continue;
			}
			if (val != null)
			{
				Add(val);
			}
		}
	}

	internal void Save()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		string strXml = "<wpf:WelcomePageFields xmlns:wpf='http://schemas.microsoft.com/office/documentsets/welcomepagefields' />";
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, strXml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("LastModified");
		documentElement.Attributes.Append(xmlAttribute);
		m_LastModified = DateTime.UtcNow;
		xmlAttribute.Value = m_LastModified.ToString(CultureInfo.InvariantCulture);
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPField val = (SPField)enumerator.Current;
				XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "WelcomePageField", null);
				documentElement.AppendChild(xmlNode);
				XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("id");
				xmlNode.Attributes.Append(xmlAttribute2);
				xmlAttribute2.Value = val.Id.ToString();
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		m_ct.XmlDocuments.Delete("http://schemas.microsoft.com/office/documentsets/welcomepagefields");
		m_ct.XmlDocuments.Add(xmlDocument);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Add(SPField fld)
	{
		if (fld == null)
		{
			throw new ArgumentNullException("fld");
		}
		if (!m_slFlds.ContainsValue(fld))
		{
			m_slFlds.Add(iNextKey++, fld);
			m_bDirty = true;
		}
	}

	public void Remove(SPField fld)
	{
		if (fld == null)
		{
			throw new ArgumentNullException("fld");
		}
		int num = m_slFlds.IndexOfValue(fld);
		if (num >= 0)
		{
			m_slFlds.RemoveAt(num);
			m_bDirty = true;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Remove(Guid fieldId)
	{
		SPField val = null;
		val = m_slFlds.Values.FirstOrDefault((SPField field) => field.Id == fieldId);
		if (val != null)
		{
			Remove(val);
		}
	}

	public void Clear()
	{
		m_slFlds.Clear();
		m_bDirty = true;
	}

	public IEnumerator GetEnumerator()
	{
		return new Enumerator(m_slFlds);
	}

	IEnumerator<SPField> IEnumerable<SPField>.GetEnumerator()
	{
		return GetEnumerator() as IEnumerator<SPField>;
	}
}
