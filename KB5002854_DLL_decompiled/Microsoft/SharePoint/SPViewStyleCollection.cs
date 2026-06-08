using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPViewStyleCollection : SPBaseCollection
{
	private SPWeb m_web;

	private static int s_iCount;

	private static Dictionary<int, XmlDocument> s_xdStyles = new Dictionary<int, XmlDocument>();

	private static object g_Lock = new object();

	public SPWeb Web => m_web;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return s_iCount;
		}
	}

	internal override bool IsDirty => false;

	internal XmlDocument XmlDoc
	{
		get
		{
			if (s_xdStyles.ContainsKey(Thread.CurrentThread.CurrentUICulture.LCID))
			{
				return s_xdStyles[Thread.CurrentThread.CurrentUICulture.LCID];
			}
			return null;
		}
	}

	public SPViewStyle this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPViewStyle(this, iIndex);
		}
	}

	public SPViewStyle this[string strDisplayName]
	{
		get
		{
			for (int i = 0; i < Count; i++)
			{
				SPViewStyle sPViewStyle = new SPViewStyle(this, i);
				if (sPViewStyle.Title == strDisplayName)
				{
					return sPViewStyle;
				}
			}
			throw new ArgumentException();
		}
	}

	public SPViewStyleCollection(SPWeb web)
	{
		m_web = web;
		InitViewStylesXML();
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	private void InitViewStylesXML()
	{
		if (s_xdStyles.ContainsKey(Thread.CurrentThread.CurrentUICulture.LCID))
		{
			return;
		}
		lock (g_Lock)
		{
			if (!s_xdStyles.ContainsKey(Thread.CurrentThread.CurrentUICulture.LCID))
			{
				SPStringCallback sPStringCallback = new SPStringCallback();
				m_web.Request.GetViewStylesXML((ISPDataCallback)(object)sPStringCallback);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sPStringCallback.StringResult)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlElement documentElement = xmlDocument.DocumentElement;
				XmlNodeList childNodes = documentElement.ChildNodes;
				if (s_iCount == 0)
				{
					s_iCount = childNodes.Count;
				}
				ULS.SendTraceTag(3413020u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fetch vwstyles.xml for Web LCID {0}", Thread.CurrentThread.CurrentUICulture.LCID);
				s_xdStyles[Thread.CurrentThread.CurrentUICulture.LCID] = xmlDocument;
			}
		}
	}

	public SPViewStyle StyleByID(int ID)
	{
		for (int i = 0; i < Count; i++)
		{
			SPViewStyle sPViewStyle = new SPViewStyle(this, i);
			if (sPViewStyle.ID == ID)
			{
				return sPViewStyle;
			}
		}
		throw new ArgumentException();
	}
}
