using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE9 RID: 3049
	[Obsolete("Site inventory collection is no longer necessary for the new analytics platform.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPSiteInventoryUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008345 RID: 33605 RVA: 0x003ACB84 File Offset: 0x003AAD84
		internal SPSiteInventoryUsageEntry()
		{
			this.m_Properties = new Dictionary<string, object>();
		}

		// Token: 0x06008346 RID: 33606 RVA: 0x003ACB98 File Offset: 0x003AAD98
		internal SPSiteInventoryUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<Guid>("WebApplicationId", out this.m_WebApplicationId);
			info.TryGetValue<string>("ServerUrl", out this.m_ServerUrl);
			info.TryGetValue<Guid>("SiteId", out this.m_SiteId);
			info.TryGetValue<string>("SiteUrl", out this.m_SiteUrl);
			info.TryGetValue<string>("SiteTemplate", out this.m_SiteTemplate);
			info.TryGetValue<long>("SiteSize", out this.m_SiteSize);
			info.TryGetValue<Guid>("WebId", out this.m_WebId);
			info.TryGetValue<string>("WebUrl", out this.m_WebUrl);
			info.TryGetValue<Guid>("ParentWebId", out this.m_ParentWebId);
			info.TryGetValue<long>("MaxStorage", out this.m_MaxStorage);
			string text = null;
			info.TryGetValue<string>("Metrics", out text);
			this.m_Properties = new Dictionary<string, object>();
			if (!string.IsNullOrEmpty(text))
			{
				using (StringReader stringReader = new StringReader(text))
				{
					using (XmlReader xmlReader = XmlReader.Create(stringReader))
					{
						IEnumerable<KeyValuePair<string, object>> enumerable = SPKeyValuePairSerializer.Deserialize(xmlReader);
						foreach (KeyValuePair<string, object> keyValuePair in enumerable)
						{
							this.m_Properties.Add(keyValuePair.Key, keyValuePair.Value);
						}
					}
				}
			}
		}

		// Token: 0x06008347 RID: 33607 RVA: 0x003ACD1C File Offset: 0x003AAF1C
		public SPSiteInventoryUsageEntry(object[] value)
			: base(value)
		{
			this.m_WebApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount];
			this.m_ServerUrl = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_SiteTemplate = (string)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_SiteSize = (long)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_WebUrl = (string)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_ParentWebId = (Guid)value[SPUsageEntry.CommonColumnCount + 8];
			string text = (string)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_MaxStorage = (long)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_Properties = new Dictionary<string, object>();
			if (!string.IsNullOrEmpty(text))
			{
				using (StringReader stringReader = new StringReader(text))
				{
					using (XmlReader xmlReader = XmlReader.Create(stringReader))
					{
						IEnumerable<KeyValuePair<string, object>> enumerable = SPKeyValuePairSerializer.Deserialize(xmlReader);
						foreach (KeyValuePair<string, object> keyValuePair in enumerable)
						{
							this.m_Properties.Add(keyValuePair.Key, keyValuePair.Value);
						}
					}
				}
			}
		}

		// Token: 0x170026EC RID: 9964
		// (get) Token: 0x06008348 RID: 33608 RVA: 0x003ACEB4 File Offset: 0x003AB0B4
		public override Type ParentType
		{
			get
			{
				return typeof(SPSiteInventoryUsageProvider);
			}
		}

		// Token: 0x170026ED RID: 9965
		// (get) Token: 0x06008349 RID: 33609 RVA: 0x003ACEC0 File Offset: 0x003AB0C0
		// (set) Token: 0x0600834A RID: 33610 RVA: 0x003ACEC8 File Offset: 0x003AB0C8
		public Guid WebApplicationId
		{
			get
			{
				return this.m_WebApplicationId;
			}
			set
			{
				this.m_WebApplicationId = value;
			}
		}

		// Token: 0x170026EE RID: 9966
		// (get) Token: 0x0600834B RID: 33611 RVA: 0x003ACED1 File Offset: 0x003AB0D1
		// (set) Token: 0x0600834C RID: 33612 RVA: 0x003ACED9 File Offset: 0x003AB0D9
		public string ServerUrl
		{
			get
			{
				return this.m_ServerUrl;
			}
			set
			{
				this.m_ServerUrl = value;
			}
		}

		// Token: 0x170026EF RID: 9967
		// (get) Token: 0x0600834D RID: 33613 RVA: 0x003ACEE2 File Offset: 0x003AB0E2
		// (set) Token: 0x0600834E RID: 33614 RVA: 0x003ACEEA File Offset: 0x003AB0EA
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x170026F0 RID: 9968
		// (get) Token: 0x0600834F RID: 33615 RVA: 0x003ACEF3 File Offset: 0x003AB0F3
		// (set) Token: 0x06008350 RID: 33616 RVA: 0x003ACEFB File Offset: 0x003AB0FB
		public long MaxStorage
		{
			get
			{
				return this.m_MaxStorage;
			}
			set
			{
				this.m_MaxStorage = value;
			}
		}

		// Token: 0x170026F1 RID: 9969
		// (get) Token: 0x06008351 RID: 33617 RVA: 0x003ACF04 File Offset: 0x003AB104
		// (set) Token: 0x06008352 RID: 33618 RVA: 0x003ACF0C File Offset: 0x003AB10C
		public string SiteUrl
		{
			get
			{
				return this.m_SiteUrl;
			}
			set
			{
				this.m_SiteUrl = value;
			}
		}

		// Token: 0x170026F2 RID: 9970
		// (get) Token: 0x06008353 RID: 33619 RVA: 0x003ACF15 File Offset: 0x003AB115
		// (set) Token: 0x06008354 RID: 33620 RVA: 0x003ACF1D File Offset: 0x003AB11D
		public string SiteTemplate
		{
			get
			{
				return this.m_SiteTemplate;
			}
			set
			{
				this.m_SiteTemplate = value;
			}
		}

		// Token: 0x170026F3 RID: 9971
		// (get) Token: 0x06008355 RID: 33621 RVA: 0x003ACF26 File Offset: 0x003AB126
		// (set) Token: 0x06008356 RID: 33622 RVA: 0x003ACF2E File Offset: 0x003AB12E
		public long SiteSize
		{
			get
			{
				return this.m_SiteSize;
			}
			set
			{
				this.m_SiteSize = value;
			}
		}

		// Token: 0x170026F4 RID: 9972
		// (get) Token: 0x06008357 RID: 33623 RVA: 0x003ACF37 File Offset: 0x003AB137
		// (set) Token: 0x06008358 RID: 33624 RVA: 0x003ACF3F File Offset: 0x003AB13F
		public Guid WebId
		{
			get
			{
				return this.m_WebId;
			}
			set
			{
				this.m_WebId = value;
			}
		}

		// Token: 0x170026F5 RID: 9973
		// (get) Token: 0x06008359 RID: 33625 RVA: 0x003ACF48 File Offset: 0x003AB148
		// (set) Token: 0x0600835A RID: 33626 RVA: 0x003ACF50 File Offset: 0x003AB150
		public string WebUrl
		{
			get
			{
				return this.m_WebUrl;
			}
			set
			{
				this.m_WebUrl = value;
			}
		}

		// Token: 0x170026F6 RID: 9974
		// (get) Token: 0x0600835B RID: 33627 RVA: 0x003ACF59 File Offset: 0x003AB159
		// (set) Token: 0x0600835C RID: 33628 RVA: 0x003ACF61 File Offset: 0x003AB161
		public Guid ParentWebId
		{
			get
			{
				return this.m_ParentWebId;
			}
			set
			{
				this.m_ParentWebId = value;
			}
		}

		// Token: 0x0600835D RID: 33629 RVA: 0x003ACF6C File Offset: 0x003AB16C
		public object GetMetric(SPSiteInventoryUsageEntry.SiteMetric metric)
		{
			object obj = null;
			this.m_Properties.TryGetValue(metric.ToString(), out obj);
			return obj;
		}

		// Token: 0x0600835E RID: 33630 RVA: 0x003ACF95 File Offset: 0x003AB195
		public void SetMetric(SPSiteInventoryUsageEntry.SiteMetric metric, object value)
		{
			this.m_Properties[metric.ToString()] = value;
		}

		// Token: 0x0600835F RID: 33631 RVA: 0x003ACFB0 File Offset: 0x003AB1B0
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("WebApplicationId", this.m_WebApplicationId);
			info.AddValue("ServerUrl", this.m_ServerUrl);
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("SiteUrl", this.m_SiteUrl);
			info.AddValue("SiteTemplate", this.m_SiteTemplate);
			info.AddValue("SiteSize", this.m_SiteSize);
			info.AddValue("WebId", this.m_WebId);
			info.AddValue("WebUrl", this.m_WebUrl);
			info.AddValue("ParentWebId", this.m_ParentWebId);
			info.AddValue("MaxStorage", this.m_MaxStorage);
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
			{
				SPKeyValuePairSerializer.Serialize(xmlWriter, this.m_Properties);
			}
			info.AddValue("Metrics", stringBuilder.ToString());
		}

		// Token: 0x040049C8 RID: 18888
		private Guid m_WebApplicationId;

		// Token: 0x040049C9 RID: 18889
		private string m_ServerUrl;

		// Token: 0x040049CA RID: 18890
		private Guid m_SiteId;

		// Token: 0x040049CB RID: 18891
		private string m_SiteUrl;

		// Token: 0x040049CC RID: 18892
		private string m_SiteTemplate;

		// Token: 0x040049CD RID: 18893
		private long m_SiteSize;

		// Token: 0x040049CE RID: 18894
		private long m_MaxStorage;

		// Token: 0x040049CF RID: 18895
		private Guid m_WebId;

		// Token: 0x040049D0 RID: 18896
		private string m_WebUrl;

		// Token: 0x040049D1 RID: 18897
		private Guid m_ParentWebId;

		// Token: 0x040049D2 RID: 18898
		private Dictionary<string, object> m_Properties;

		// Token: 0x02000BEA RID: 3050
		public enum SiteMetric
		{
			// Token: 0x040049D4 RID: 18900
			Template,
			// Token: 0x040049D5 RID: 18901
			Version,
			// Token: 0x040049D6 RID: 18902
			Language,
			// Token: 0x040049D7 RID: 18903
			ListTemplates
		}
	}
}
