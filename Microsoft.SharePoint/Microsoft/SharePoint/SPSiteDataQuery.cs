using System;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001672 RID: 5746
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSiteDataQuery
	{
		// Token: 0x1700474E RID: 18254
		// (get) Token: 0x0600E95A RID: 59738 RVA: 0x005B409A File Offset: 0x005B229A
		// (set) Token: 0x0600E95B RID: 59739 RVA: 0x005B40A2 File Offset: 0x005B22A2
		public string Query
		{
			get
			{
				return this.m_strQuery;
			}
			set
			{
				this.m_strQuery = value;
				this.m_strViewXml = null;
			}
		}

		// Token: 0x1700474F RID: 18255
		// (get) Token: 0x0600E95C RID: 59740 RVA: 0x005B40B2 File Offset: 0x005B22B2
		// (set) Token: 0x0600E95D RID: 59741 RVA: 0x005B40BA File Offset: 0x005B22BA
		public string ViewFields
		{
			get
			{
				return this.m_strViewFields;
			}
			set
			{
				this.m_strViewFields = value;
				this.m_strViewXml = null;
			}
		}

		// Token: 0x17004750 RID: 18256
		// (get) Token: 0x0600E95E RID: 59742 RVA: 0x005B40CA File Offset: 0x005B22CA
		// (set) Token: 0x0600E95F RID: 59743 RVA: 0x005B40D2 File Offset: 0x005B22D2
		public string Webs
		{
			get
			{
				return this.m_strWebs;
			}
			set
			{
				this.m_strWebs = value;
				this.m_strViewXml = null;
			}
		}

		// Token: 0x17004751 RID: 18257
		// (get) Token: 0x0600E960 RID: 59744 RVA: 0x005B40E2 File Offset: 0x005B22E2
		// (set) Token: 0x0600E961 RID: 59745 RVA: 0x005B40EA File Offset: 0x005B22EA
		public string Lists
		{
			get
			{
				return this.m_strLists;
			}
			set
			{
				this.m_strLists = value;
				this.m_strViewXml = null;
			}
		}

		// Token: 0x17004752 RID: 18258
		// (get) Token: 0x0600E962 RID: 59746 RVA: 0x005B40FA File Offset: 0x005B22FA
		// (set) Token: 0x0600E963 RID: 59747 RVA: 0x005B4102 File Offset: 0x005B2302
		public uint RowLimit
		{
			get
			{
				return this.m_uiRowLimit;
			}
			set
			{
				this.m_uiRowLimit = value;
				this.m_strViewXml = null;
			}
		}

		// Token: 0x17004753 RID: 18259
		// (get) Token: 0x0600E964 RID: 59748 RVA: 0x005B4112 File Offset: 0x005B2312
		// (set) Token: 0x0600E965 RID: 59749 RVA: 0x005B411A File Offset: 0x005B231A
		public SPQueryThrottleOption QueryThrottleMode
		{
			get
			{
				return this.m_queryThrottleMode;
			}
			set
			{
				this.m_queryThrottleMode = value;
			}
		}

		// Token: 0x17004754 RID: 18260
		// (get) Token: 0x0600E966 RID: 59750 RVA: 0x005B4124 File Offset: 0x005B2324
		internal string ViewXml
		{
			get
			{
				if (this.m_strViewXml == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<View>");
					stringBuilder.Append("<Query>");
					if (this.Query != null)
					{
						SPSiteDataQuery.ValidateXmlProperty(this.Query, "Query", "Where", "OrderBy", null);
						stringBuilder.Append(this.Query);
					}
					stringBuilder.Append("</Query>");
					stringBuilder.Append("<ViewFields>");
					if (this.ViewFields != null)
					{
						SPSiteDataQuery.ValidateXmlProperty(this.ViewFields, "ViewFields", "FieldRef", "ProjectProperty", "ListProperty");
						stringBuilder.Append(this.ViewFields);
					}
					stringBuilder.Append("</ViewFields>");
					if (this.m_uiRowLimit < 2147483647U)
					{
						stringBuilder.Append("<RowLimit>");
						stringBuilder.Append(this.m_uiRowLimit);
						stringBuilder.Append("</RowLimit>");
					}
					stringBuilder.Append("</View>");
					this.m_strViewXml = stringBuilder.ToString();
				}
				return this.m_strViewXml;
			}
		}

		// Token: 0x0600E967 RID: 59751 RVA: 0x005B4234 File Offset: 0x005B2434
		private static void ValidateXmlProperty(string strXml, string strPropertyName, string strTag, string strTag2, string strTag3)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlReader xmlReader = XmlReader.Create(new XmlTextReader(strXml, XmlNodeType.Element, null)
			{
				DtdProcessing = DtdProcessing.Prohibit
			}, xmlReaderSettings);
			try
			{
				while (SPSiteDataQuery.ReadRootXmlElement(xmlReader))
				{
					if (xmlReader.NodeType != XmlNodeType.Element || (strTag != null && xmlReader.Name != strTag && (strTag2 == null || xmlReader.Name != strTag2) && (strTag3 == null || xmlReader.Name != strTag3)))
					{
						SPSiteDataQuery.ReportInvalidProperty(null, strPropertyName);
					}
				}
			}
			catch (XmlException ex)
			{
				SPSiteDataQuery.ReportInvalidProperty(ex, strPropertyName);
			}
			finally
			{
				xmlReader.Close();
			}
		}

		// Token: 0x0600E968 RID: 59752 RVA: 0x005B42F0 File Offset: 0x005B24F0
		private static bool ReadRootXmlElement(XmlReader xmlReader)
		{
			bool flag;
			if (xmlReader.ReadState == ReadState.Interactive && !xmlReader.IsEmptyElement)
			{
				xmlReader.Skip();
				flag = xmlReader.ReadState == ReadState.Interactive;
			}
			else
			{
				flag = xmlReader.Read();
			}
			return flag;
		}

		// Token: 0x0600E969 RID: 59753 RVA: 0x005B4328 File Offset: 0x005B2528
		private static void ReportInvalidProperty(Exception ex, string strProperty)
		{
			string @string = SPResource.GetString("GenericInvalidPropertyValue", new object[] { strProperty });
			throw new SPException(@string, ex);
		}

		// Token: 0x040092A8 RID: 37544
		private uint m_uiRowLimit = 2147483647U;

		// Token: 0x040092A9 RID: 37545
		private string m_strQuery = string.Empty;

		// Token: 0x040092AA RID: 37546
		private string m_strWebs = string.Empty;

		// Token: 0x040092AB RID: 37547
		private string m_strLists = string.Empty;

		// Token: 0x040092AC RID: 37548
		private string m_strViewFields = string.Empty;

		// Token: 0x040092AD RID: 37549
		private string m_strViewXml;

		// Token: 0x040092AE RID: 37550
		private SPQueryThrottleOption m_queryThrottleMode;
	}
}
