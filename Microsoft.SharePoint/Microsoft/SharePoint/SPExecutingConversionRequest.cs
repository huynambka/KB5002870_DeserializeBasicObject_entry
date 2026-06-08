using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016DB RID: 5851
	[Obsolete("This class is obsolete.", false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPExecutingConversionRequest
	{
		// Token: 0x170048B5 RID: 18613
		// (get) Token: 0x0600EDE2 RID: 60898 RVA: 0x005D353C File Offset: 0x005D173C
		[Obsolete("This member is obsolete.", false)]
		public Guid ConverterId
		{
			get
			{
				return this.m_TransformerId;
			}
		}

		// Token: 0x170048B6 RID: 18614
		// (get) Token: 0x0600EDE3 RID: 60899 RVA: 0x005D3544 File Offset: 0x005D1744
		[Obsolete("This member is obsolete.", false)]
		public string NewFileName
		{
			get
			{
				return this.m_NewFileName;
			}
		}

		// Token: 0x170048B7 RID: 18615
		// (get) Token: 0x0600EDE4 RID: 60900 RVA: 0x005D354C File Offset: 0x005D174C
		[Obsolete("This member is obsolete.", false)]
		public string ConfigInfo
		{
			get
			{
				return this.m_ConfigInfo;
			}
		}

		// Token: 0x170048B8 RID: 18616
		// (get) Token: 0x0600EDE5 RID: 60901 RVA: 0x005D3554 File Offset: 0x005D1754
		[Obsolete("This member is obsolete.", false)]
		public string PeopleToAlert
		{
			get
			{
				return this.m_PeopleToAlert;
			}
		}

		// Token: 0x170048B9 RID: 18617
		// (get) Token: 0x0600EDE6 RID: 60902 RVA: 0x005D355C File Offset: 0x005D175C
		[Obsolete("This member is obsolete.", false)]
		public string AccountName
		{
			get
			{
				return this.m_AccountName;
			}
		}

		// Token: 0x170048BA RID: 18618
		// (get) Token: 0x0600EDE7 RID: 60903 RVA: 0x005D3564 File Offset: 0x005D1764
		[Obsolete("This member is obsolete.", false)]
		public string SiteUrl
		{
			get
			{
				return this.m_SiteUrl;
			}
		}

		// Token: 0x170048BB RID: 18619
		// (get) Token: 0x0600EDE8 RID: 60904 RVA: 0x005D356C File Offset: 0x005D176C
		[Obsolete("This member is obsolete.", false)]
		public string HandlerAssembly
		{
			get
			{
				return this.m_HandlerAssembly;
			}
		}

		// Token: 0x170048BC RID: 18620
		// (get) Token: 0x0600EDE9 RID: 60905 RVA: 0x005D3574 File Offset: 0x005D1774
		[Obsolete("This member is obsolete.", false)]
		public string HandlerClass
		{
			get
			{
				return this.m_HandlerClass;
			}
		}

		// Token: 0x170048BD RID: 18621
		// (get) Token: 0x0600EDEA RID: 60906 RVA: 0x005D357C File Offset: 0x005D177C
		[Obsolete("This member is obsolete.", false)]
		public bool SendACopy
		{
			get
			{
				return this.m_SendACopy;
			}
		}

		// Token: 0x170048BE RID: 18622
		// (get) Token: 0x0600EDEB RID: 60907 RVA: 0x005D3584 File Offset: 0x005D1784
		[Obsolete("This member is obsolete.", false)]
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
		}

		// Token: 0x170048BF RID: 18623
		// (get) Token: 0x0600EDEC RID: 60908 RVA: 0x005D358C File Offset: 0x005D178C
		[Obsolete("This member is obsolete.", false)]
		public Guid WebId
		{
			get
			{
				return this.m_WebId;
			}
		}

		// Token: 0x170048C0 RID: 18624
		// (get) Token: 0x0600EDED RID: 60909 RVA: 0x005D3594 File Offset: 0x005D1794
		[Obsolete("This member is obsolete.", false)]
		public Guid FileId
		{
			get
			{
				return this.m_FileId;
			}
		}

		// Token: 0x170048C1 RID: 18625
		// (get) Token: 0x0600EDEE RID: 60910 RVA: 0x005D359C File Offset: 0x005D179C
		[Obsolete("This member is obsolete.", false)]
		public bool Valid
		{
			get
			{
				return this.ConverterId != Guid.Empty && this.SiteId != Guid.Empty && this.WebId != Guid.Empty && this.FileId != Guid.Empty;
			}
		}

		// Token: 0x0600EDEF RID: 60911 RVA: 0x005D35F4 File Offset: 0x005D17F4
		[Obsolete("This member is obsolete.", false)]
		public SPExecutingConversionRequest()
		{
		}

		// Token: 0x0600EDF0 RID: 60912 RVA: 0x005D364C File Offset: 0x005D184C
		internal bool FInit(Guid TransformerId, string NewFileName, string ConfigInfo, string PeopleToAlert, string AccountName, string SiteUrl, string HandlerAssembly, string HandlerClass, bool SendACopy, Guid SiteId, Guid WebId, Guid FileId)
		{
			this.m_TransformerId = TransformerId;
			this.m_NewFileName = NewFileName;
			this.m_ConfigInfo = ConfigInfo;
			this.m_PeopleToAlert = PeopleToAlert;
			this.m_AccountName = AccountName;
			this.m_SiteUrl = SiteUrl;
			this.m_HandlerAssembly = HandlerAssembly;
			this.m_HandlerClass = HandlerClass;
			this.m_SendACopy = SendACopy;
			this.m_SiteId = SiteId;
			this.m_WebId = WebId;
			this.m_FileId = FileId;
			return true;
		}

		// Token: 0x0600EDF1 RID: 60913 RVA: 0x005D36B8 File Offset: 0x005D18B8
		internal bool FInit(Hashtable htProps)
		{
			if (htProps.ContainsKey(SPDTUtils.AccountName))
			{
				this.m_AccountName = htProps[SPDTUtils.AccountName] as string;
			}
			if (htProps.ContainsKey(SPDTUtils.ConfigInfo))
			{
				this.m_ConfigInfo = htProps[SPDTUtils.ConfigInfo] as string;
			}
			if (htProps.ContainsKey(SPDTUtils.FileId))
			{
				this.m_FileId = new Guid(htProps[SPDTUtils.FileId] as string);
			}
			if (htProps.ContainsKey(SPDTUtils.NewFileName))
			{
				this.m_NewFileName = htProps[SPDTUtils.NewFileName] as string;
			}
			if (htProps.ContainsKey(SPDTUtils.PeopleToAlert))
			{
				this.m_PeopleToAlert = htProps[SPDTUtils.PeopleToAlert] as string;
			}
			if (htProps.ContainsKey(SPDTUtils.HandlerAssembly) && htProps.ContainsKey(SPDTUtils.HandlerClass))
			{
				this.m_HandlerAssembly = htProps[SPDTUtils.HandlerAssembly] as string;
				this.m_HandlerClass = htProps[SPDTUtils.HandlerClass] as string;
			}
			if (htProps.ContainsKey(SPDTUtils.TransformerId))
			{
				this.m_TransformerId = new Guid(htProps[SPDTUtils.TransformerId] as string);
			}
			if (htProps.ContainsKey(SPDTUtils.SendACopy))
			{
				this.m_SendACopy = bool.Parse(htProps[SPDTUtils.SendACopy] as string);
			}
			if (htProps.ContainsKey(SPDTUtils.SiteId))
			{
				this.m_SiteId = new Guid(htProps[SPDTUtils.SiteId] as string);
			}
			if (htProps.ContainsKey(SPDTUtils.SiteUrl))
			{
				this.m_SiteUrl = htProps[SPDTUtils.SiteUrl] as string;
			}
			if (htProps.ContainsKey(SPDTUtils.WebId))
			{
				this.m_WebId = new Guid(htProps[SPDTUtils.WebId] as string);
			}
			return this.Valid;
		}

		// Token: 0x0600EDF2 RID: 60914 RVA: 0x005D3888 File Offset: 0x005D1A88
		[Obsolete("This member is obsolete.", false)]
		public byte[] ToByteArray()
		{
			Hashtable hashtable = new Hashtable(12);
			hashtable.Add(SPDTUtils.AccountName, this.AccountName);
			if (!string.IsNullOrEmpty(this.ConfigInfo))
			{
				hashtable.Add(SPDTUtils.ConfigInfo, this.ConfigInfo);
			}
			hashtable.Add(SPDTUtils.FileId, this.FileId);
			if (!string.IsNullOrEmpty(this.HandlerAssembly) && !string.IsNullOrEmpty(this.HandlerClass))
			{
				hashtable.Add(SPDTUtils.HandlerAssembly, this.HandlerAssembly);
				hashtable.Add(SPDTUtils.HandlerClass, this.HandlerClass);
			}
			hashtable.Add(SPDTUtils.NewFileName, this.NewFileName);
			if (!string.IsNullOrEmpty(this.PeopleToAlert))
			{
				hashtable.Add(SPDTUtils.PeopleToAlert, this.PeopleToAlert);
			}
			hashtable.Add(SPDTUtils.SendACopy, this.SendACopy);
			hashtable.Add(SPDTUtils.SiteId, this.SiteId);
			hashtable.Add(SPDTUtils.SiteUrl, this.SiteUrl);
			hashtable.Add(SPDTUtils.TransformerId, this.ConverterId);
			hashtable.Add(SPDTUtils.WebId, this.WebId);
			return SPDTUtils.EncodeProperties(hashtable);
		}

		// Token: 0x04009557 RID: 38231
		private Guid m_TransformerId;

		// Token: 0x04009558 RID: 38232
		private string m_NewFileName;

		// Token: 0x04009559 RID: 38233
		private string m_ConfigInfo = string.Empty;

		// Token: 0x0400955A RID: 38234
		private string m_PeopleToAlert = string.Empty;

		// Token: 0x0400955B RID: 38235
		private string m_AccountName = string.Empty;

		// Token: 0x0400955C RID: 38236
		private string m_SiteUrl = string.Empty;

		// Token: 0x0400955D RID: 38237
		private string m_HandlerAssembly = string.Empty;

		// Token: 0x0400955E RID: 38238
		private string m_HandlerClass = string.Empty;

		// Token: 0x0400955F RID: 38239
		private bool m_SendACopy;

		// Token: 0x04009560 RID: 38240
		private Guid m_SiteId;

		// Token: 0x04009561 RID: 38241
		private Guid m_WebId;

		// Token: 0x04009562 RID: 38242
		private Guid m_FileId;
	}
}
