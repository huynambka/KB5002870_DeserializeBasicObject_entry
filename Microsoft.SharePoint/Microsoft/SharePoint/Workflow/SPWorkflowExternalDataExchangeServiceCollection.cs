using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024CC RID: 9420
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWorkflowExternalDataExchangeServiceCollection : SPBaseCollection
	{
		// Token: 0x06017093 RID: 94355 RVA: 0x008C9360 File Offset: 0x008C7560
		internal SPWorkflowExternalDataExchangeServiceCollection()
		{
			this.m_classes = new Dictionary<Guid, SPWorkflowExternalDataExchangeService>();
			this.m_typeIds = new Dictionary<Guid, Guid>();
		}

		// Token: 0x06017094 RID: 94356 RVA: 0x008C9380 File Offset: 0x008C7580
		internal void Add(ServiceConfigurationElement serviceCfg)
		{
			if (this.m_classes.ContainsKey(serviceCfg.ClassType.GUID))
			{
				return;
			}
			serviceCfg.ClassObject.SetParent(this);
			this.m_classes[serviceCfg.ClassType.GUID] = serviceCfg.ClassObject;
			foreach (Type type in serviceCfg.ClassType.GetInterfaces())
			{
				this.m_typeIds[type.GUID] = serviceCfg.ClassType.GUID;
			}
		}

		// Token: 0x17006E61 RID: 28257
		public SPWorkflowExternalDataExchangeService this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				IEnumerator enumerator = this.m_classes.Values.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (index == 0)
					{
						return (SPWorkflowExternalDataExchangeService)enumerator.Current;
					}
					index--;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17006E62 RID: 28258
		public SPWorkflowExternalDataExchangeService this[Guid id]
		{
			get
			{
				if (this.m_classes.ContainsKey(id))
				{
					return this.m_classes[id];
				}
				if (this.m_typeIds.ContainsKey(id))
				{
					return this.m_classes[this.m_typeIds[id]];
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x17006E63 RID: 28259
		public SPWorkflowExternalDataExchangeService this[Type type]
		{
			get
			{
				return this[type.GUID];
			}
		}

		// Token: 0x17006E64 RID: 28260
		// (get) Token: 0x06017098 RID: 94360 RVA: 0x008C94BD File Offset: 0x008C76BD
		internal override bool IsDirty
		{
			get
			{
				return this.m_fDirty;
			}
		}

		// Token: 0x17006E65 RID: 28261
		// (get) Token: 0x06017099 RID: 94361 RVA: 0x008C94C5 File Offset: 0x008C76C5
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_classes.Values.Count;
			}
		}

		// Token: 0x0601709A RID: 94362 RVA: 0x008C94D7 File Offset: 0x008C76D7
		internal override void Undirty()
		{
			this.m_fDirty = false;
		}

		// Token: 0x0601709B RID: 94363 RVA: 0x008C94E0 File Offset: 0x008C76E0
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0400EF58 RID: 61272
		private bool m_fDirty;

		// Token: 0x0400EF59 RID: 61273
		private IDictionary<Guid, SPWorkflowExternalDataExchangeService> m_classes;

		// Token: 0x0400EF5A RID: 61274
		private IDictionary<Guid, Guid> m_typeIds;
	}
}
