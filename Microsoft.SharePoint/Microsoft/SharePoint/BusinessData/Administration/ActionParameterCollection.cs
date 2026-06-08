using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A6 RID: 13734
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class ActionParameterCollection : IEnumerable<ActionParameter>, IEnumerable
	{
		// Token: 0x0601FF29 RID: 130857 RVA: 0x00B13283 File Offset: 0x00B11483
		internal ActionParameterCollection(Action a, AdministrationMetadataCatalog metadataCatalog)
		{
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.action = a;
			this.metadataCatalog = metadataCatalog;
		}

		// Token: 0x0601FF2A RID: 130858 RVA: 0x00B132C1 File Offset: 0x00B114C1
		public IEnumerator<ActionParameter> GetEnumerator()
		{
			this.EnsureActionParameters();
			return this.actionParameters.GetEnumerator();
		}

		// Token: 0x0601FF2B RID: 130859 RVA: 0x00B132D4 File Offset: 0x00B114D4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ActionParameter>)this).GetEnumerator();
		}

		// Token: 0x0601FF2C RID: 130860 RVA: 0x00B132DC File Offset: 0x00B114DC
		public ActionParameter Create(string name, bool isCached, byte index)
		{
			return this.Create(name, isCached, index, true);
		}

		// Token: 0x0601FF2D RID: 130861 RVA: 0x00B132E8 File Offset: 0x00B114E8
		public ActionParameter Create(byte idOrdinal, bool isCached, byte index)
		{
			return ActionParameter.Create(idOrdinal, isCached, index, this.action, this.metadataCatalog);
		}

		// Token: 0x0601FF2E RID: 130862 RVA: 0x00B132FE File Offset: 0x00B114FE
		internal ActionParameter Create(string name, bool isCached, byte index, bool resolveName)
		{
			return ActionParameter.Create(name, isCached, index, this.action, resolveName, this.metadataCatalog);
		}

		// Token: 0x0601FF2F RID: 130863 RVA: 0x00B13318 File Offset: 0x00B11518
		internal void EnsureActionParameters()
		{
			this.actionParameters.Clear();
			ActionParameterStruct[] actionParametersForAction = this.action.MetadataCatalog.ServiceApplicationProxy.GetActionParametersForAction(this.action.Id, this.action.MetadataCatalog.PartitionId);
			foreach (ActionParameterStruct actionParameterStruct in actionParametersForAction)
			{
				this.actionParameters.Add(new ActionParameter(actionParameterStruct.Name, actionParameterStruct.IsCached, actionParameterStruct.ObjectVersion, actionParameterStruct.Index, actionParameterStruct.ActionId, actionParameterStruct.Id, this.metadataCatalog));
			}
		}

		// Token: 0x0401A396 RID: 107414
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A397 RID: 107415
		private Action action;

		// Token: 0x0401A398 RID: 107416
		private IList<ActionParameter> actionParameters = new List<ActionParameter>(5);
	}
}
