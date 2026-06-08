using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003092 RID: 12434
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSiteHealthRule
	{
		// Token: 0x17009AC1 RID: 39617
		// (get) Token: 0x0601E197 RID: 123287 RVA: 0x00A68377 File Offset: 0x00A66577
		// (set) Token: 0x0601E198 RID: 123288 RVA: 0x00A6837F File Offset: 0x00A6657F
		public SPSite Site { get; internal set; }

		// Token: 0x17009AC2 RID: 39618
		// (get) Token: 0x0601E199 RID: 123289 RVA: 0x00A68388 File Offset: 0x00A66588
		// (set) Token: 0x0601E19A RID: 123290 RVA: 0x00A68390 File Offset: 0x00A66590
		public string Name { get; private set; }

		// Token: 0x17009AC3 RID: 39619
		// (get) Token: 0x0601E19B RID: 123291 RVA: 0x00A68399 File Offset: 0x00A66599
		// (set) Token: 0x0601E19C RID: 123292 RVA: 0x00A683A1 File Offset: 0x00A665A1
		public Guid Id { get; private set; }

		// Token: 0x17009AC4 RID: 39620
		// (get) Token: 0x0601E19D RID: 123293 RVA: 0x00A683AA File Offset: 0x00A665AA
		// (set) Token: 0x0601E19E RID: 123294 RVA: 0x00A683B2 File Offset: 0x00A665B2
		public Uri HelpLink { get; private set; }

		// Token: 0x17009AC5 RID: 39621
		// (get) Token: 0x0601E19F RID: 123295 RVA: 0x00A683BB File Offset: 0x00A665BB
		public bool IsRepairable
		{
			get
			{
				return this is SPSiteHealthRepairableRule;
			}
		}

		// Token: 0x0601E1A0 RID: 123296
		public abstract SPSiteHealthResult Test();

		// Token: 0x0601E1A1 RID: 123297 RVA: 0x00A683C8 File Offset: 0x00A665C8
		protected SPSiteHealthRule(SPSite spSite, IXPathNavigable metadata, Guid id, string name, string helpKey)
		{
			this.Site = spSite;
			this.Metadata = metadata;
			this.Name = this.Resource(name);
			this.Id = id;
			this.HelpLink = new Uri("javascript:HelpWindowKey('" + helpKey + "')");
			this.RegexExclusionFilters = new List<Regex>();
			XmlNode xmlNode = this.Metadata as XmlNode;
			foreach (object obj in xmlNode)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				if (xmlNode2.Name.Equals(SiteHealthStrings.Tag_RegexExclusionFilters))
				{
					foreach (object obj2 in xmlNode2)
					{
						XmlNode xmlNode3 = (XmlNode)obj2;
						if (xmlNode3.Name.Equals(SiteHealthStrings.Tag_RegexExclusionFilter))
						{
							this.RegexExclusionFilters.Add(new Regex(xmlNode3.Attributes[SiteHealthStrings.Attribute_filter].Value));
						}
					}
				}
			}
		}

		// Token: 0x17009AC6 RID: 39622
		// (get) Token: 0x0601E1A2 RID: 123298 RVA: 0x00A6851C File Offset: 0x00A6671C
		// (set) Token: 0x0601E1A3 RID: 123299 RVA: 0x00A68524 File Offset: 0x00A66724
		protected IXPathNavigable Metadata { get; set; }

		// Token: 0x17009AC7 RID: 39623
		// (get) Token: 0x0601E1A4 RID: 123300 RVA: 0x00A6852D File Offset: 0x00A6672D
		// (set) Token: 0x0601E1A5 RID: 123301 RVA: 0x00A68535 File Offset: 0x00A66735
		private protected List<Regex> RegexExclusionFilters { protected get; private set; }

		// Token: 0x17009AC8 RID: 39624
		// (get) Token: 0x0601E1A6 RID: 123302 RVA: 0x00A6853E File Offset: 0x00A6673E
		// (set) Token: 0x0601E1A7 RID: 123303 RVA: 0x00A68546 File Offset: 0x00A66746
		protected SPSiteHealthStatusType Status { get; set; }

		// Token: 0x17009AC9 RID: 39625
		// (get) Token: 0x0601E1A8 RID: 123304 RVA: 0x00A6854F File Offset: 0x00A6674F
		// (set) Token: 0x0601E1A9 RID: 123305 RVA: 0x00A68557 File Offset: 0x00A66757
		protected StringBuilder Message { get; set; }

		// Token: 0x0601E1AA RID: 123306 RVA: 0x00A68560 File Offset: 0x00A66760
		protected void ProcessWebs()
		{
			this.ProcessWebs(false);
		}

		// Token: 0x0601E1AB RID: 123307 RVA: 0x00A6856C File Offset: 0x00A6676C
		protected void ProcessWebs(bool repair)
		{
			this.Clear();
			this.ProcessWebs(this.Site.RootWeb);
			if (repair)
			{
				ArrayList arrayList = null;
				try
				{
					arrayList = SPSiteLockAndQuota.Disable(this.Site.ContentDatabase.SqlSession, this.Site.ID, this.Log);
					this.Repair();
				}
				finally
				{
					if (arrayList != null)
					{
						SPSiteLockAndQuota.Restore(this.Site.ContentDatabase.SqlSession, arrayList, this.Log);
					}
				}
			}
		}

		// Token: 0x0601E1AC RID: 123308 RVA: 0x00A685F4 File Offset: 0x00A667F4
		protected virtual void Clear()
		{
		}

		// Token: 0x0601E1AD RID: 123309 RVA: 0x00A685F6 File Offset: 0x00A667F6
		protected virtual void ProcessWeb(SPWeb spWeb)
		{
		}

		// Token: 0x0601E1AE RID: 123310 RVA: 0x00A685F8 File Offset: 0x00A667F8
		protected bool RegexExclude(string item)
		{
			foreach (Regex regex in this.RegexExclusionFilters)
			{
				if (regex.IsMatch(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601E1AF RID: 123311 RVA: 0x00A68654 File Offset: 0x00A66854
		protected virtual void Repair()
		{
		}

		// Token: 0x0601E1B0 RID: 123312 RVA: 0x00A68656 File Offset: 0x00A66856
		protected SPSiteHealthResult GenerateResult(SPSiteHealthStatusType status)
		{
			return this.GenerateResult(status, false);
		}

		// Token: 0x0601E1B1 RID: 123313 RVA: 0x00A68660 File Offset: 0x00A66860
		protected SPSiteHealthResult GenerateResult(SPSiteHealthStatusType status, bool repair)
		{
			this.Status = status;
			this.Message = new StringBuilder();
			this.MessageStart();
			if (this is SPSiteHealthNonrepairableRule)
			{
				this.GenerateMessage();
			}
			else
			{
				this.GenerateMessage(repair);
			}
			this.MessageEnd();
			return new SPSiteHealthResult(this.Status, this.Message.ToString());
		}

		// Token: 0x0601E1B2 RID: 123314 RVA: 0x00A686B8 File Offset: 0x00A668B8
		protected virtual void GenerateMessage()
		{
		}

		// Token: 0x0601E1B3 RID: 123315 RVA: 0x00A686BA File Offset: 0x00A668BA
		protected virtual void GenerateMessage(bool repair)
		{
		}

		// Token: 0x0601E1B4 RID: 123316 RVA: 0x00A686BC File Offset: 0x00A668BC
		protected void MessageStart()
		{
			this.Message.Append("<?xml version=\"1.0\"?>\n");
			this.Message.Append("<" + SiteHealthStrings.Tag_Message + ">\n");
		}

		// Token: 0x0601E1B5 RID: 123317 RVA: 0x00A686EF File Offset: 0x00A668EF
		protected void MessageEnd()
		{
			this.Message.Append("</" + SiteHealthStrings.Tag_Message + ">\n");
		}

		// Token: 0x0601E1B6 RID: 123318 RVA: 0x00A68714 File Offset: 0x00A66914
		protected void MessageAppend(params string[] parameters)
		{
			foreach (string text in parameters)
			{
				this.Message.Append(text);
			}
		}

		// Token: 0x0601E1B7 RID: 123319 RVA: 0x00A68742 File Offset: 0x00A66942
		protected void MessageChildrenStart()
		{
			this.Message.Append("<" + SiteHealthStrings.Tag_Children + ">\n");
		}

		// Token: 0x0601E1B8 RID: 123320 RVA: 0x00A68764 File Offset: 0x00A66964
		protected void MessageChildrenEnd()
		{
			this.Message.Append("</" + SiteHealthStrings.Tag_Children + ">\n");
		}

		// Token: 0x0601E1B9 RID: 123321 RVA: 0x00A68786 File Offset: 0x00A66986
		protected void MessageChildStart()
		{
			this.Message.Append("<" + SiteHealthStrings.Tag_Child + ">\n");
		}

		// Token: 0x0601E1BA RID: 123322 RVA: 0x00A687A8 File Offset: 0x00A669A8
		protected void MessageChildEnd()
		{
			this.Message.Append("</" + SiteHealthStrings.Tag_Child + ">\n");
		}

		// Token: 0x0601E1BB RID: 123323 RVA: 0x00A687CA File Offset: 0x00A669CA
		protected string StringTag(object value)
		{
			return new XElement(SiteHealthStrings.Tag_String, new XAttribute(SiteHealthStrings.Attribute_Value, value.ToString())).ToString(SaveOptions.DisableFormatting);
		}

		// Token: 0x0601E1BC RID: 123324 RVA: 0x00A687F8 File Offset: 0x00A669F8
		protected string ResourceTag(string name)
		{
			return string.Concat(new string[]
			{
				"<",
				SiteHealthStrings.Tag_Resource,
				" ",
				SiteHealthStrings.Attribute_Name,
				"=\"",
				name,
				"\"/>"
			});
		}

		// Token: 0x0601E1BD RID: 123325 RVA: 0x00A68848 File Offset: 0x00A66A48
		protected string FormatTag(string _format, params object[] parameters)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<" + SiteHealthStrings.Tag_Format + ">");
			stringBuilder.Append(_format);
			foreach (string text in parameters)
			{
				stringBuilder.Append(text.ToString());
			}
			stringBuilder.Append("</" + SiteHealthStrings.Tag_Format + ">");
			return stringBuilder.ToString();
		}

		// Token: 0x0601E1BE RID: 123326 RVA: 0x00A688C8 File Offset: 0x00A66AC8
		protected string HyperlinkTag(string text, string link)
		{
			return string.Concat(new string[]
			{
				"<",
				SiteHealthStrings.Tag_Hyperlink,
				" ",
				new XAttribute(SiteHealthStrings.Attribute_Url, link).ToString(),
				">",
				text,
				"</",
				SiteHealthStrings.Tag_Hyperlink,
				">"
			});
		}

		// Token: 0x0601E1BF RID: 123327 RVA: 0x00A68939 File Offset: 0x00A66B39
		protected Dictionary<string, string> GetContentTypesByName(uint lcid)
		{
			if (!this.contentTypesByNameByLCID.ContainsKey(lcid))
			{
				this.GetContentTypes(lcid);
			}
			return this.contentTypesByNameByLCID[lcid];
		}

		// Token: 0x0601E1C0 RID: 123328 RVA: 0x00A6895C File Offset: 0x00A66B5C
		protected Dictionary<string, string> GetContentTypesById(uint lcid)
		{
			if (!this.contentTypesByIdByLCID.ContainsKey(lcid))
			{
				this.GetContentTypes(lcid);
			}
			return this.contentTypesByIdByLCID[lcid];
		}

		// Token: 0x0601E1C1 RID: 123329 RVA: 0x00A68980 File Offset: 0x00A66B80
		private void GetContentTypes(uint lcid)
		{
			if (this.spFeatureManager == null)
			{
				this.spFeatureManager = new SPFeatureManager();
			}
			string text = null;
			bool flag = false;
			this.spFeatureManager.GetAllContentTypeElementsForCaching(lcid, 15, out text, out flag);
			XmlDocument xmlDocument = new XmlDocument();
			using (StringReader stringReader = new StringReader(text))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			foreach (object obj in xmlDocument.DocumentElement)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name.Equals(SiteHealthStrings.Tag_ContentType))
				{
					string value = xmlNode.Attributes[SiteHealthStrings.Attribute_Name].Value;
					string text2 = xmlNode.Attributes[SiteHealthStrings.Attribute_ID].Value.ToUpperInvariant();
					dictionary[value] = text2;
					dictionary2[text2] = value;
				}
			}
			this.contentTypesByNameByLCID[lcid] = dictionary;
			this.contentTypesByIdByLCID[lcid] = dictionary2;
		}

		// Token: 0x0601E1C2 RID: 123330 RVA: 0x00A68AEC File Offset: 0x00A66CEC
		private void ProcessWebs(SPWeb spWeb)
		{
			this.ProcessWeb(spWeb);
			foreach (object obj in spWeb.Webs)
			{
				SPWeb spweb = (SPWeb)obj;
				using (spweb)
				{
					this.ProcessWebs(spweb);
				}
			}
		}

		// Token: 0x0601E1C3 RID: 123331 RVA: 0x00A68B68 File Offset: 0x00A66D68
		private string Resource(string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("$Resources:core,");
			stringBuilder.Append(name);
			stringBuilder.Append(";");
			return Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(stringBuilder.ToString(), "core", (uint)CultureInfo.CurrentUICulture.LCID);
		}

		// Token: 0x17009ACA RID: 39626
		// (get) Token: 0x0601E1C4 RID: 123332 RVA: 0x00A68BB7 File Offset: 0x00A66DB7
		private SPLog Log
		{
			get
			{
				if (this.spLog == null)
				{
					this.spLog = SPLog.GetInstance(base.GetType().Name);
				}
				return this.spLog;
			}
		}

		// Token: 0x040191FE RID: 102910
		private SPFeatureManager spFeatureManager;

		// Token: 0x040191FF RID: 102911
		private Dictionary<uint, Dictionary<string, string>> contentTypesByNameByLCID = new Dictionary<uint, Dictionary<string, string>>();

		// Token: 0x04019200 RID: 102912
		private Dictionary<uint, Dictionary<string, string>> contentTypesByIdByLCID = new Dictionary<uint, Dictionary<string, string>>();

		// Token: 0x04019201 RID: 102913
		private SPLog spLog;
	}
}
