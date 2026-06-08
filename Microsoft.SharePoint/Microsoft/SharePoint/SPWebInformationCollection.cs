using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200171A RID: 5914
	[ClientCallableType(Name = "WebInformationCollection", CollectionChildItemType = typeof(SPWebInformation), CollectionIndexerMethodClientName = "GetById", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{fddc4ee9-dc2e-444e-9d02-664c255da6f1}", SampleUrl = "{apiroot}/web/WebInfos")]
	[SubsetCallableType]
	internal class SPWebInformationCollection : SPBaseCollection
	{
		// Token: 0x0600F49C RID: 62620 RVA: 0x005FB26D File Offset: 0x005F946D
		internal SPWebInformationCollection(SPWebCollection webs)
		{
			if (webs == null)
			{
				throw new ArgumentNullException("webs");
			}
			this.m_webs = webs;
			this.m_restWebInfos = new ArrayList();
			this.m_webInfoIdToIndex = new Dictionary<Guid, int>();
		}

		// Token: 0x0600F49D RID: 62621 RVA: 0x005FB2A0 File Offset: 0x005F94A0
		internal override object ItemAtIndex(int i)
		{
			if (this.m_isDirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885215U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
			}
			return this[i];
		}

		// Token: 0x0600F49E RID: 62622 RVA: 0x005FB2CC File Offset: 0x005F94CC
		internal void Add(SPWebInformation wi)
		{
			if (wi == null)
			{
				throw new ArgumentNullException("wi");
			}
			if (!this.m_webInfoIdToIndex.ContainsKey(wi.Id))
			{
				this.m_webInfoIdToIndex.Add(wi.Id, this.m_restWebInfos.Count);
				this.m_restWebInfos.Add(wi);
				return;
			}
			throw new ArgumentException(SPResource.GetString("InvalidArgsToRestWebInfo", new object[0]));
		}

		// Token: 0x0600F49F RID: 62623 RVA: 0x005FB339 File Offset: 0x005F9539
		internal override void Undirty()
		{
		}

		// Token: 0x0600F4A0 RID: 62624 RVA: 0x005FB33B File Offset: 0x005F953B
		internal void Dirty()
		{
			this.m_isDirty = true;
		}

		// Token: 0x17004B68 RID: 19304
		// (get) Token: 0x0600F4A1 RID: 62625 RVA: 0x005FB344 File Offset: 0x005F9544
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_isDirty)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(885216U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
				}
				return this.m_restWebInfos.Count;
			}
		}

		// Token: 0x17004B69 RID: 19305
		// (get) Token: 0x0600F4A2 RID: 62626 RVA: 0x005FB373 File Offset: 0x005F9573
		internal override bool IsDirty
		{
			get
			{
				return this.m_isDirty;
			}
		}

		// Token: 0x17004B6A RID: 19306
		internal SPWebInformation this[int index]
		{
			get
			{
				if (this.m_isDirty)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(885217U, ULSCat.msoulscat_WSS_General, "DirtyCollection", new object[0]);
				}
				return (SPWebInformation)this.m_restWebInfos[index];
			}
		}

		// Token: 0x17004B6B RID: 19307
		internal SPWebInformation this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableParameter(Name = "id")] Guid id]
		{
			[ClientCallableMethod(Name = "GetById", ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read)]
			[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorCode = 0, Condition = "The user does not have permissions to retrive an SPWebInformation.", ErrorType = typeof(UnauthorizedAccessException))]
			[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$0", ErrorType = typeof(ArgumentException), Condition = "The web info specified by id does not exist.")]
			get
			{
				if (this.m_webInfoIdToIndex.ContainsKey(id))
				{
					int num;
					this.m_webInfoIdToIndex.TryGetValue(id, out num);
					return this[num];
				}
				return null;
			}
		}

		// Token: 0x0600F4A5 RID: 62629 RVA: 0x005FB3E4 File Offset: 0x005F95E4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, ResourceUsageHints = ResourceUsageHints.LongOperation)]
		internal SPWebInformation Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWebInfoCreationInformation parameters)
		{
			SPWeb spweb = this.m_webs.Add(parameters.Url, parameters.Title, parameters.Description, parameters.Language, parameters.WebTemplate, parameters.UseUniquePermissions, false);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(spweb);
				spweb.Update();
			}
			SPWebInformation spwebInformation = new SPWebInformation(spweb.Created, spweb.Description, spweb.ID, spweb.Language, spweb.LastItemModifiedDate, spweb.Title, spweb.WebTemplateId, spweb.ServerRelativeUrl, spweb.WebTemplate, spweb.Configuration, null);
			this.Add(spwebInformation);
			return spwebInformation;
		}

		// Token: 0x040097E9 RID: 38889
		private ArrayList m_restWebInfos;

		// Token: 0x040097EA RID: 38890
		private bool m_isDirty;

		// Token: 0x040097EB RID: 38891
		private Dictionary<Guid, int> m_webInfoIdToIndex;

		// Token: 0x040097EC RID: 38892
		private SPWebCollection m_webs;
	}
}
