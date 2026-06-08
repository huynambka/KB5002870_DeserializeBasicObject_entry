using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001701 RID: 5889
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPViewStyleCollection : SPBaseCollection
	{
		// Token: 0x0600F0BC RID: 61628 RVA: 0x005E3996 File Offset: 0x005E1B96
		public SPViewStyleCollection(SPWeb web)
		{
			this.m_web = web;
			this.InitViewStylesXML();
		}

		// Token: 0x170049D1 RID: 18897
		// (get) Token: 0x0600F0BD RID: 61629 RVA: 0x005E39AB File Offset: 0x005E1BAB
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x170049D2 RID: 18898
		// (get) Token: 0x0600F0BE RID: 61630 RVA: 0x005E39B3 File Offset: 0x005E1BB3
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return SPViewStyleCollection.s_iCount;
			}
		}

		// Token: 0x170049D3 RID: 18899
		// (get) Token: 0x0600F0BF RID: 61631 RVA: 0x005E39BA File Offset: 0x005E1BBA
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600F0C0 RID: 61632 RVA: 0x005E39BD File Offset: 0x005E1BBD
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600F0C1 RID: 61633 RVA: 0x005E39C6 File Offset: 0x005E1BC6
		internal override void Undirty()
		{
		}

		// Token: 0x170049D4 RID: 18900
		// (get) Token: 0x0600F0C2 RID: 61634 RVA: 0x005E39C8 File Offset: 0x005E1BC8
		internal XmlDocument XmlDoc
		{
			get
			{
				if (SPViewStyleCollection.s_xdStyles.ContainsKey(Thread.CurrentThread.CurrentUICulture.LCID))
				{
					return SPViewStyleCollection.s_xdStyles[Thread.CurrentThread.CurrentUICulture.LCID];
				}
				return null;
			}
		}

		// Token: 0x0600F0C3 RID: 61635 RVA: 0x005E3A00 File Offset: 0x005E1C00
		private void InitViewStylesXML()
		{
			if (!SPViewStyleCollection.s_xdStyles.ContainsKey(Thread.CurrentThread.CurrentUICulture.LCID))
			{
				lock (SPViewStyleCollection.g_Lock)
				{
					if (!SPViewStyleCollection.s_xdStyles.ContainsKey(Thread.CurrentThread.CurrentUICulture.LCID))
					{
						SPStringCallback spstringCallback = new SPStringCallback();
						this.m_web.Request.GetViewStylesXML(spstringCallback);
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(spstringCallback.StringResult)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
						XmlElement documentElement = xmlDocument.DocumentElement;
						XmlNodeList childNodes = documentElement.ChildNodes;
						if (SPViewStyleCollection.s_iCount == 0)
						{
							SPViewStyleCollection.s_iCount = childNodes.Count;
						}
						ULS.SendTraceTag(3413020U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fetch vwstyles.xml for Web LCID {0}", new object[] { Thread.CurrentThread.CurrentUICulture.LCID });
						SPViewStyleCollection.s_xdStyles[Thread.CurrentThread.CurrentUICulture.LCID] = xmlDocument;
					}
				}
			}
		}

		// Token: 0x170049D5 RID: 18901
		public SPViewStyle this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPViewStyle(this, iIndex);
			}
		}

		// Token: 0x170049D6 RID: 18902
		public SPViewStyle this[string strDisplayName]
		{
			get
			{
				for (int i = 0; i < this.Count; i++)
				{
					SPViewStyle spviewStyle = new SPViewStyle(this, i);
					if (spviewStyle.Title == strDisplayName)
					{
						return spviewStyle;
					}
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x0600F0C6 RID: 61638 RVA: 0x005E3B9C File Offset: 0x005E1D9C
		public SPViewStyle StyleByID(int ID)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPViewStyle spviewStyle = new SPViewStyle(this, i);
				if (spviewStyle.ID == ID)
				{
					return spviewStyle;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x0400963F RID: 38463
		private SPWeb m_web;

		// Token: 0x04009640 RID: 38464
		private static int s_iCount;

		// Token: 0x04009641 RID: 38465
		private static Dictionary<int, XmlDocument> s_xdStyles = new Dictionary<int, XmlDocument>();

		// Token: 0x04009642 RID: 38466
		private static object g_Lock = new object();
	}
}
