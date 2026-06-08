using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001355 RID: 4949
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDocTemplateCollection : SPBaseCollection
	{
		// Token: 0x0600C5DF RID: 50655 RVA: 0x004FC327 File Offset: 0x004FA527
		internal SPDocTemplateCollection(SPWeb web)
		{
			this.m_Web = web;
			this.InitTemplates();
		}

		// Token: 0x17003BA9 RID: 15273
		// (get) Token: 0x0600C5E0 RID: 50656 RVA: 0x004FC33C File Offset: 0x004FA53C
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003BAA RID: 15274
		// (get) Token: 0x0600C5E1 RID: 50657 RVA: 0x004FC33F File Offset: 0x004FA53F
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x17003BAB RID: 15275
		// (get) Token: 0x0600C5E2 RID: 50658 RVA: 0x004FC347 File Offset: 0x004FA547
		internal XmlDocument XmlDoc
		{
			get
			{
				return this.m_xdTemplates;
			}
		}

		// Token: 0x17003BAC RID: 15276
		// (get) Token: 0x0600C5E3 RID: 50659 RVA: 0x004FC34F File Offset: 0x004FA54F
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_iCount;
			}
		}

		// Token: 0x17003BAD RID: 15277
		// (get) Token: 0x0600C5E4 RID: 50660 RVA: 0x004FC357 File Offset: 0x004FA557
		public string SchemaXml
		{
			get
			{
				return this.m_xdTemplates.DocumentElement.OuterXml;
			}
		}

		// Token: 0x0600C5E5 RID: 50661 RVA: 0x004FC36C File Offset: 0x004FA56C
		private void InitTemplates()
		{
			SPStringCallback spstringCallback = new SPStringCallback();
			this.m_Web.Request.GetSchemaXML(this.m_Web.Url, null, 5U, false, false, true, spstringCallback);
			string stringResult = spstringCallback.StringResult;
			this.m_xdTemplates = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringResult)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				this.m_xdTemplates.Load(xmlTextReader);
			}
			XmlElement documentElement = this.m_xdTemplates.DocumentElement;
			XmlNodeList childNodes = documentElement.ChildNodes;
			this.m_iCount = childNodes.Count;
		}

		// Token: 0x0600C5E6 RID: 50662 RVA: 0x004FC410 File Offset: 0x004FA610
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600C5E7 RID: 50663 RVA: 0x004FC419 File Offset: 0x004FA619
		internal override void Undirty()
		{
			this.InitTemplates();
		}

		// Token: 0x17003BAE RID: 15278
		public SPDocTemplate this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPDocTemplate(this, iIndex);
			}
		}

		// Token: 0x04007485 RID: 29829
		private SPWeb m_Web;

		// Token: 0x04007486 RID: 29830
		private int m_iCount;

		// Token: 0x04007487 RID: 29831
		private XmlDocument m_xdTemplates;
	}
}
