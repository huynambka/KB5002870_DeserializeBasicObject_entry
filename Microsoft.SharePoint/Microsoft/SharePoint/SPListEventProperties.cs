using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200136D RID: 4973
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPListEventProperties : SPEventPropertiesBase, IDisposable
	{
		// Token: 0x0600C6A1 RID: 50849 RVA: 0x004FE3EC File Offset: 0x004FC5EC
		internal SPListEventProperties(byte[] userToken, ListEventReceiverParams listEventParams, bool marshalOnDemand)
			: base(marshalOnDemand)
		{
			this.m_listEventParams = listEventParams;
			base.EventType = (SPEventReceiverType)listEventParams.eventType;
			this.m_userDisplayName = null;
			this.m_userLoginName = null;
			base.SiteId = listEventParams.guidSiteId;
			this.m_webPath = null;
			this.m_webId = listEventParams.guidWebId;
			this.m_listTitle = null;
			this.m_listId = listEventParams.guidListId;
			this.m_fieldXml = null;
			this.m_fieldName = null;
			this.m_templateId = listEventParams.iTemplateId;
			this.m_featureId = listEventParams.guidFeatureId;
			base.Status = SPEventReceiverStatus.Continue;
			base.ErrorMessage = null;
			this.m_web = null;
			this.m_list = null;
			base.CachedSubSettingFlags = listEventParams.ulCacheFlags;
			base.SetUserTokens(userToken);
			if (!base.MarshalOnDemand)
			{
				this.MarshalListEventProperties();
			}
		}

		// Token: 0x0600C6A2 RID: 50850 RVA: 0x004FE4C8 File Offset: 0x004FC6C8
		private void MarshalListEventProperties()
		{
			this.m_userDisplayName = this.m_listEventParams.bstrUserDisplayName;
			this.m_userLoginName = this.m_listEventParams.bstrUserLoginName;
			this.m_webPath = SPResourcePath.FromDecodedUrl(this.m_listEventParams.bstrWebUrl);
			this.m_listTitle = this.m_listEventParams.bstrListTitle;
			this.m_fieldXml = this.m_listEventParams.bstrFieldXml;
			this.m_fieldName = this.m_listEventParams.bstrFieldName;
			this.m_strUserAgent = this.m_listEventParams.bstrUserAgent;
		}

		// Token: 0x0600C6A3 RID: 50851 RVA: 0x004FE551 File Offset: 0x004FC751
		internal override void MarshalData()
		{
			this.MarshalListEventProperties();
		}

		// Token: 0x17003C11 RID: 15377
		// (get) Token: 0x0600C6A4 RID: 50852 RVA: 0x004FE55C File Offset: 0x004FC75C
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null && null != this.WebPath)
				{
					if (this.m_site == null)
					{
						this.m_site = new SPSite(this.WebPath);
					}
					this.m_web = this.m_site.OpenWeb();
				}
				return this.m_web;
			}
		}

		// Token: 0x17003C12 RID: 15378
		// (get) Token: 0x0600C6A5 RID: 50853 RVA: 0x004FE5B0 File Offset: 0x004FC7B0
		public SPList List
		{
			get
			{
				if (this.m_list == null && this.Web != null && base.EventType != SPEventReceiverType.ListAdding && base.EventType != SPEventReceiverType.ListDeleted)
				{
					if (this.ListId != Guid.Empty)
					{
						this.m_list = this.Web.Lists[this.ListId];
					}
					else
					{
						this.m_list = this.Web.Lists[this.ListTitle];
					}
				}
				return this.m_list;
			}
		}

		// Token: 0x17003C13 RID: 15379
		// (get) Token: 0x0600C6A6 RID: 50854 RVA: 0x004FE636 File Offset: 0x004FC836
		public SPField Field
		{
			get
			{
				if (this.m_field == null && this.List != null && this.FieldName != null)
				{
					this.m_field = this.List.Fields.GetFieldByInternalName(this.FieldName);
				}
				return this.m_field;
			}
		}

		// Token: 0x17003C14 RID: 15380
		// (get) Token: 0x0600C6A7 RID: 50855 RVA: 0x004FE672 File Offset: 0x004FC872
		public string UserDisplayName
		{
			get
			{
				if (this.m_userDisplayName == null && base.MarshalOnDemand)
				{
					this.m_userDisplayName = this.m_listEventParams.bstrUserDisplayName;
				}
				return this.m_userDisplayName;
			}
		}

		// Token: 0x17003C15 RID: 15381
		// (get) Token: 0x0600C6A8 RID: 50856 RVA: 0x004FE69B File Offset: 0x004FC89B
		public string UserLoginName
		{
			get
			{
				if (this.m_userLoginName == null && base.MarshalOnDemand)
				{
					this.m_userLoginName = this.m_listEventParams.bstrUserLoginName;
				}
				return this.m_userLoginName;
			}
		}

		// Token: 0x17003C16 RID: 15382
		// (get) Token: 0x0600C6A9 RID: 50857 RVA: 0x004FE6C4 File Offset: 0x004FC8C4
		[PoundPercentUnsafe(Message = "Use WebPath instead", ID = "846643ce-c2d7-478c-a4c1-03217369320a")]
		public string WebUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.WebPath);
			}
		}

		// Token: 0x17003C17 RID: 15383
		// (get) Token: 0x0600C6AA RID: 50858 RVA: 0x004FE6D1 File Offset: 0x004FC8D1
		public SPResourcePath WebPath
		{
			get
			{
				if (null == this.m_webPath && base.MarshalOnDemand)
				{
					this.m_webPath = SPResourcePath.FromDecodedUrl(this.m_listEventParams.bstrWebUrl);
				}
				return this.m_webPath;
			}
		}

		// Token: 0x17003C18 RID: 15384
		// (get) Token: 0x0600C6AB RID: 50859 RVA: 0x004FE705 File Offset: 0x004FC905
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x17003C19 RID: 15385
		// (get) Token: 0x0600C6AC RID: 50860 RVA: 0x004FE70D File Offset: 0x004FC90D
		public string ListTitle
		{
			get
			{
				if (this.m_listTitle == null && base.MarshalOnDemand)
				{
					this.m_listTitle = this.m_listEventParams.bstrListTitle;
				}
				return this.m_listTitle;
			}
		}

		// Token: 0x17003C1A RID: 15386
		// (get) Token: 0x0600C6AD RID: 50861 RVA: 0x004FE736 File Offset: 0x004FC936
		public Guid ListId
		{
			get
			{
				return this.m_listId;
			}
		}

		// Token: 0x17003C1B RID: 15387
		// (get) Token: 0x0600C6AE RID: 50862 RVA: 0x004FE73E File Offset: 0x004FC93E
		public string FieldXml
		{
			get
			{
				if (this.m_fieldXml == null && base.MarshalOnDemand)
				{
					this.m_fieldXml = this.m_listEventParams.bstrFieldXml;
				}
				return this.m_fieldXml;
			}
		}

		// Token: 0x17003C1C RID: 15388
		// (get) Token: 0x0600C6AF RID: 50863 RVA: 0x004FE767 File Offset: 0x004FC967
		internal string UserAgent
		{
			get
			{
				if (this.m_strUserAgent == null && base.MarshalOnDemand)
				{
					this.m_strUserAgent = this.m_listEventParams.bstrUserAgent;
				}
				return this.m_strUserAgent;
			}
		}

		// Token: 0x17003C1D RID: 15389
		// (get) Token: 0x0600C6B0 RID: 50864 RVA: 0x004FE790 File Offset: 0x004FC990
		public string FieldName
		{
			get
			{
				if (this.m_fieldName == null && base.MarshalOnDemand)
				{
					this.m_fieldName = this.m_listEventParams.bstrFieldName;
				}
				return this.m_fieldName;
			}
		}

		// Token: 0x17003C1E RID: 15390
		// (get) Token: 0x0600C6B1 RID: 50865 RVA: 0x004FE7B9 File Offset: 0x004FC9B9
		public int TemplateId
		{
			get
			{
				return this.m_templateId;
			}
		}

		// Token: 0x17003C1F RID: 15391
		// (get) Token: 0x0600C6B2 RID: 50866 RVA: 0x004FE7C1 File Offset: 0x004FC9C1
		public Guid FeatureId
		{
			get
			{
				return this.m_featureId;
			}
		}

		// Token: 0x0600C6B3 RID: 50867 RVA: 0x004FE7CC File Offset: 0x004FC9CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			try
			{
				this.InvalidateWeb();
				if (this.m_site != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPListEventReceiverProperies disposes m_site (Allocation Id = {0}).", new object[] { this.m_site.Request.m_AllocationId });
					ULS.SendTraceTag(1593500U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, text);
					this.m_site.Dispose();
					this.m_site = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684484720U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
			}
		}

		// Token: 0x0600C6B4 RID: 50868 RVA: 0x004FE868 File Offset: 0x004FCA68
		public void InvalidateWeb()
		{
			this.InvalidateList();
			if (this.m_web != null)
			{
				this.m_web.Dispose();
				this.m_web = null;
			}
		}

		// Token: 0x0600C6B5 RID: 50869 RVA: 0x004FE88A File Offset: 0x004FCA8A
		public void InvalidateList()
		{
			this.m_field = null;
			this.m_list = null;
		}

		// Token: 0x04008088 RID: 32904
		[NonSerialized]
		private ListEventReceiverParams m_listEventParams;

		// Token: 0x04008089 RID: 32905
		private string m_userDisplayName;

		// Token: 0x0400808A RID: 32906
		private string m_userLoginName;

		// Token: 0x0400808B RID: 32907
		private SPResourcePath m_webPath;

		// Token: 0x0400808C RID: 32908
		private Guid m_webId;

		// Token: 0x0400808D RID: 32909
		private string m_listTitle;

		// Token: 0x0400808E RID: 32910
		private Guid m_listId;

		// Token: 0x0400808F RID: 32911
		private string m_fieldXml;

		// Token: 0x04008090 RID: 32912
		private string m_fieldName;

		// Token: 0x04008091 RID: 32913
		private string m_strUserAgent;

		// Token: 0x04008092 RID: 32914
		[NonSerialized]
		private SPSite m_site;

		// Token: 0x04008093 RID: 32915
		[NonSerialized]
		private SPWeb m_web;

		// Token: 0x04008094 RID: 32916
		[NonSerialized]
		private SPList m_list;

		// Token: 0x04008095 RID: 32917
		[NonSerialized]
		private SPField m_field;

		// Token: 0x04008096 RID: 32918
		private int m_templateId;

		// Token: 0x04008097 RID: 32919
		private Guid m_featureId = Guid.Empty;
	}
}
