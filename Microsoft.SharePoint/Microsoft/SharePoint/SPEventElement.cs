using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200137B RID: 4987
	internal sealed class SPEventElement : SPElementDefinition
	{
		// Token: 0x17003C50 RID: 15440
		// (get) Token: 0x0600C774 RID: 51060 RVA: 0x00502CC8 File Offset: 0x00500EC8
		public static string RootTag
		{
			get
			{
				return "Receivers";
			}
		}

		// Token: 0x17003C51 RID: 15441
		// (get) Token: 0x0600C775 RID: 51061 RVA: 0x00502CCF File Offset: 0x00500ECF
		public string ListUrl
		{
			get
			{
				return base.GetRootAttrVal("ListUrl");
			}
		}

		// Token: 0x17003C52 RID: 15442
		// (get) Token: 0x0600C776 RID: 51062 RVA: 0x00502CDC File Offset: 0x00500EDC
		public bool RootWebOnly
		{
			get
			{
				return base.GetRootAttrIsTrue("RootWebOnly");
			}
		}

		// Token: 0x0600C777 RID: 51063 RVA: 0x00502CEC File Offset: 0x00500EEC
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			switch (base.FeatureDefinition.Scope)
			{
			case SPFeatureScope.Site:
				if (this.SiteScopedReceivers())
				{
					this.UpdateEventReceiversForSite(site, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForSite(this.GetEventReceivers(site.RootWeb).GetSqlToAddEventReceiversToSite));
					return;
				}
				this.UpdateEventReceiversForWeb(site.RootWeb, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForWeb(this.GetEventReceivers(site.RootWeb).GetSqlToAddEventReceiversToWeb));
				return;
			case SPFeatureScope.Web:
			{
				if (this.RootWebOnly && !web.IsRootWeb)
				{
					ULS.SendTraceTag(1718513714U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Event Receivers in Feature '{0}' were not activated because current web is not the root web.", new object[] { base.FeatureDefinition.Id.ToString("B") });
					return;
				}
				bool flag;
				int num;
				this.CheckTemplateId(out flag, out num);
				if (!flag)
				{
					if (this.ListUrl != null)
					{
						this.UpdateEventReceiversForList(web, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForList(this.GetEventReceivers(web).GetSqlToAddEventReceiversToList), true);
						return;
					}
					this.UpdateEventReceiversForWeb(web, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForWeb(this.GetEventReceivers(web).GetSqlToAddEventReceiversToWeb));
					return;
				}
				else
				{
					if (this.ListUrl != null)
					{
						throw new SPException(SPResource.GetString("ElementHasBothTemplateIdAndUrl", new object[0]));
					}
					this.UpdateEventReceiversForListTemplate(num, web, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForList(this.GetEventReceivers(web).GetSqlToAddEventReceiversToList));
					return;
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x0600C778 RID: 51064 RVA: 0x00502E40 File Offset: 0x00501040
		internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			switch (base.FeatureDefinition.Scope)
			{
			case SPFeatureScope.Site:
				if (this.SiteScopedReceivers())
				{
					this.UpdateEventReceiversForSite(site, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForSite(this.GetEventReceivers(site.RootWeb).GetSqlToDeleteEventReceiversFromSite));
					return;
				}
				this.UpdateEventReceiversForWeb(site.RootWeb, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForWeb(this.GetEventReceivers(site.RootWeb).GetSqlToDeleteEventReceiversFromWeb));
				return;
			case SPFeatureScope.Web:
			{
				if (this.RootWebOnly && !web.IsRootWeb)
				{
					ULS.SendTraceTag(1718513715U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping deactivation calls for Event Receivers in Feature '{0}' because current web is not the root web.", new object[] { base.FeatureDefinition.Id.ToString("B") });
					return;
				}
				bool flag;
				int num;
				this.CheckTemplateId(out flag, out num);
				if (flag)
				{
					this.UpdateEventReceiversForListTemplate(num, web, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForList(this.GetEventReceivers(web).GetSqlToDeleteEventReceiversFromList));
					return;
				}
				if (this.ListUrl != null)
				{
					this.UpdateEventReceiversForList(web, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForList(this.GetEventReceivers(web).GetSqlToDeleteEventReceiversFromList), false);
					return;
				}
				this.UpdateEventReceiversForWeb(web, sqlcmdAppendOnly, new SPEventElement.GetSqlToUpdateEventReceiversForWeb(this.GetEventReceivers(web).GetSqlToDeleteEventReceiversFromWeb));
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600C779 RID: 51065 RVA: 0x00502F70 File Offset: 0x00501170
		private void UpdateEventReceiversForSite(SPSite site, SPSqlCommand sqlcmdAppendOnly, SPEventElement.GetSqlToUpdateEventReceiversForSite getSqlToUpdateEventReceiversForSite)
		{
			Guid guid = Guid.Empty;
			if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
			{
				guid = base.FeatureDefinition.SolutionId;
			}
			string text = getSqlToUpdateEventReceiversForSite(site, base.FeatureDefinition.Id.ToByteArray(), guid, SPEventReceiverSource.Feature);
			sqlcmdAppendOnly.AppendQuery(text);
		}

		// Token: 0x0600C77A RID: 51066 RVA: 0x00502FC8 File Offset: 0x005011C8
		private void UpdateEventReceiversForWeb(SPWeb web, SPSqlCommand sqlcmdAppendOnly, SPEventElement.GetSqlToUpdateEventReceiversForWeb getSqlToUpdateEventReceiversForWeb)
		{
			Guid guid = Guid.Empty;
			if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
			{
				guid = base.FeatureDefinition.SolutionId;
			}
			string text = getSqlToUpdateEventReceiversForWeb(web, base.FeatureDefinition.Id.ToByteArray(), guid, SPEventReceiverSource.Feature);
			sqlcmdAppendOnly.AppendQuery(text);
		}

		// Token: 0x0600C77B RID: 51067 RVA: 0x00503020 File Offset: 0x00501220
		private void UpdateEventReceiversForListTemplate(int templateId, SPWeb web, SPSqlCommand sqlcmdAppendOnly, SPEventElement.GetSqlToUpdateEventReceiversForList getSqlToUpdateEventReceiversForList)
		{
			if (templateId != -1)
			{
				Guid guid = Guid.Empty;
				if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
				{
					guid = base.FeatureDefinition.SolutionId;
				}
				SPListCollection lists = web.Lists;
				foreach (object obj in lists)
				{
					SPList splist = (SPList)obj;
					if (splist.BaseTemplate == (SPListTemplateType)templateId)
					{
						string text = getSqlToUpdateEventReceiversForList(splist, base.FeatureDefinition.Id.ToByteArray(), guid, SPEventReceiverSource.Feature);
						sqlcmdAppendOnly.AppendQuery(text);
					}
				}
			}
		}

		// Token: 0x0600C77C RID: 51068 RVA: 0x005030D8 File Offset: 0x005012D8
		private void UpdateEventReceiversForList(SPWeb web, SPSqlCommand sqlcmdAppendOnly, SPEventElement.GetSqlToUpdateEventReceiversForList getSqlToUpdateEventReceiversForList, bool bThrowIfListNotFound)
		{
			SPList splist = null;
			string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(this.ListUrl);
			try
			{
				splist = web.GetList(serverRelativeUrlFromUrl);
			}
			catch (FileNotFoundException)
			{
				if (bThrowIfListNotFound)
				{
					ULS.SendTraceTag(1668902707U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPEventElement.UpdateEventReceiversForList(). List '{0}' not found.", new object[] { serverRelativeUrlFromUrl });
					string @string = SPResource.GetString("EventReceiverListDoesNotExist", new object[] { this.ListUrl });
					throw new SPException(@string);
				}
				ULS.SendTraceTag(1668902708U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPEventElement.UpdateEventReceiversForList(). List '{0}' not found.", new object[] { serverRelativeUrlFromUrl });
				return;
			}
			Guid guid = Guid.Empty;
			if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
			{
				guid = base.FeatureDefinition.SolutionId;
			}
			string text = getSqlToUpdateEventReceiversForList(splist, base.FeatureDefinition.Id.ToByteArray(), guid, SPEventReceiverSource.Feature);
			sqlcmdAppendOnly.AppendQuery(text);
		}

		// Token: 0x0600C77D RID: 51069 RVA: 0x005031D0 File Offset: 0x005013D0
		private bool SiteScopedReceivers()
		{
			bool flag = true;
			string text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "Scope");
			if (!string.IsNullOrEmpty(text))
			{
				string text2;
				if ((text2 = text) != null)
				{
					if (text2 == "Site")
					{
						return true;
					}
					if (text2 == "Web")
					{
						return false;
					}
				}
				throw new SPException(SPResource.GetString("InvalidReceiversScope", new object[] { text }));
			}
			return flag;
		}

		// Token: 0x0600C77E RID: 51070 RVA: 0x00503240 File Offset: 0x00501440
		private void CheckTemplateId(out bool templateIdExists, out int templateId)
		{
			templateId = -1;
			string text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ListTemplateId");
			if (text == null)
			{
				templateIdExists = false;
				return;
			}
			templateIdExists = true;
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("ReceiversElementMissingListTemplateId", new object[0]));
			}
			templateId = int.Parse(text, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600C77F RID: 51071 RVA: 0x00503296 File Offset: 0x00501496
		private SPEventReceiverDefinitionCollection GetEventReceivers(SPWeb web)
		{
			if (this.m_eventReceivers == null)
			{
				this.m_eventReceivers = new SPEventReceiverDefinitionCollection(web, this);
			}
			return this.m_eventReceivers;
		}

		// Token: 0x0600C780 RID: 51072 RVA: 0x005032B4 File Offset: 0x005014B4
		internal void AddEventReceiversForOneList(SPWeb web, SPList list)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				Guid guid = Guid.Empty;
				if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
				{
					guid = base.FeatureDefinition.SolutionId;
				}
				string sqlToAddEventReceiversToList = this.GetEventReceivers(web).GetSqlToAddEventReceiversToList(list, base.FeatureDefinition.Id.ToByteArray(), guid, SPEventReceiverSource.Feature);
				if (!string.IsNullOrEmpty(sqlToAddEventReceiversToList))
				{
					spsqlCommand.SetQuery(sqlToAddEventReceiversToList);
					web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					list.DirtyProps();
				}
			}
		}

		// Token: 0x040080E2 RID: 32994
		private SPEventReceiverDefinitionCollection m_eventReceivers;

		// Token: 0x0200137C RID: 4988
		// (Invoke) Token: 0x0600C783 RID: 51075
		private delegate string GetSqlToUpdateEventReceiversForSite(SPSite site, byte[] sourceId, Guid SolutionId, SPEventReceiverSource sourceType);

		// Token: 0x0200137D RID: 4989
		// (Invoke) Token: 0x0600C787 RID: 51079
		private delegate string GetSqlToUpdateEventReceiversForWeb(SPWeb web, byte[] sourceId, Guid SolutionId, SPEventReceiverSource sourceType);

		// Token: 0x0200137E RID: 4990
		// (Invoke) Token: 0x0600C78B RID: 51083
		private delegate string GetSqlToUpdateEventReceiversForList(SPList list, byte[] sourceId, Guid SolutionId, SPEventReceiverSource sourceType);
	}
}
