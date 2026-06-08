using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D9B RID: 3483
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class QueryViewFieldsHandler
	{
		// Token: 0x17002D07 RID: 11527
		// (get) Token: 0x06009611 RID: 38417 RVA: 0x00405674 File Offset: 0x00403874
		private XElement ViewFieldsElement
		{
			get
			{
				if (this.m_viewFieldsElement == null)
				{
					string text = "<ViewFields>" + this.m_viewFields + "</ViewFields>";
					this.m_viewFieldsElement = XElement.Load(new StringReader(text));
				}
				return this.m_viewFieldsElement;
			}
		}

		// Token: 0x17002D08 RID: 11528
		// (get) Token: 0x06009612 RID: 38418 RVA: 0x004056B6 File Offset: 0x004038B6
		public List<string> ViewFieldNames
		{
			get
			{
				return this.m_viewFieldNames;
			}
		}

		// Token: 0x06009613 RID: 38419 RVA: 0x004056BE File Offset: 0x004038BE
		public QueryViewFieldsHandler(string viewFields)
		{
			if (!string.IsNullOrEmpty(viewFields))
			{
				this.m_viewFields = viewFields;
				return;
			}
			this.m_viewFields = string.Empty;
		}

		// Token: 0x06009614 RID: 38420 RVA: 0x00405724 File Offset: 0x00403924
		public string ComplementViewFields()
		{
			using (List<string>.Enumerator enumerator = this.ViewFieldNames.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string fieldName = enumerator.Current;
					IEnumerable<XElement> enumerable = from viewField in this.ViewFieldsElement.Elements()
						where viewField.Attribute("Name").Value == fieldName
						select viewField;
					if (enumerable.Count<XElement>() <= 0)
					{
						this.ViewFieldsElement.Add(new XElement("FieldRef", new XAttribute("Name", fieldName)));
					}
				}
			}
			XmlReader xmlReader = this.ViewFieldsElement.CreateReader();
			xmlReader.Read();
			return xmlReader.ReadInnerXml();
		}

		// Token: 0x0400538B RID: 21387
		private string m_viewFields = string.Empty;

		// Token: 0x0400538C RID: 21388
		private XElement m_viewFieldsElement;

		// Token: 0x0400538D RID: 21389
		private List<string> m_viewFieldNames = new List<string>();
	}
}
