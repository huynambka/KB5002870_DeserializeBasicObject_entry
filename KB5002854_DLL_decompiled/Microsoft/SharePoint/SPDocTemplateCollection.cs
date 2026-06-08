using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPDocTemplateCollection : SPBaseCollection
{
	private SPWeb m_Web;

	private int m_iCount;

	private XmlDocument m_xdTemplates;

	internal override bool IsDirty => false;

	public SPWeb Web => m_Web;

	internal XmlDocument XmlDoc => m_xdTemplates;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_iCount;
		}
	}

	public string SchemaXml => m_xdTemplates.DocumentElement.OuterXml;

	public SPDocTemplate this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPDocTemplate(this, iIndex);
		}
	}

	internal SPDocTemplateCollection(SPWeb web)
	{
		m_Web = web;
		InitTemplates();
	}

	private void InitTemplates()
	{
		SPStringCallback sPStringCallback = new SPStringCallback();
		m_Web.Request.GetSchemaXML(m_Web.Url, null, 5u, bOnlyViewAttributes: false, bExtendedFieldsProperties: false, bNeedInitAll: true, (ISPDataCallback)(object)sPStringCallback);
		string stringResult = sPStringCallback.StringResult;
		m_xdTemplates = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringResult)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			m_xdTemplates.Load(xmlTextReader);
		}
		XmlElement documentElement = m_xdTemplates.DocumentElement;
		XmlNodeList childNodes = documentElement.ChildNodes;
		m_iCount = childNodes.Count;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		InitTemplates();
	}
}
