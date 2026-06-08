using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013CD RID: 5069
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFeatureDependencyCollection : SPBaseCollection
	{
		// Token: 0x17003D45 RID: 15685
		// (get) Token: 0x0600CABA RID: 51898 RVA: 0x005134A6 File Offset: 0x005116A6
		internal SPFeatureDefinition Parent
		{
			get
			{
				return this.m_featdefParent;
			}
		}

		// Token: 0x17003D46 RID: 15686
		// (get) Token: 0x0600CABB RID: 51899 RVA: 0x005134AE File Offset: 0x005116AE
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003D47 RID: 15687
		// (get) Token: 0x0600CABC RID: 51900 RVA: 0x005134B1 File Offset: 0x005116B1
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_lstfeatdep.Count;
			}
		}

		// Token: 0x0600CABD RID: 51901 RVA: 0x005134BE File Offset: 0x005116BE
		internal override object ItemAtIndex(int iIndex)
		{
			return this.m_lstfeatdep[iIndex];
		}

		// Token: 0x0600CABE RID: 51902 RVA: 0x005134CC File Offset: 0x005116CC
		internal override void Undirty()
		{
		}

		// Token: 0x0600CABF RID: 51903 RVA: 0x005134CE File Offset: 0x005116CE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPFeatureDependency[] dependencyList, int index)
		{
			this.m_lstfeatdep.CopyTo(dependencyList, index);
		}

		// Token: 0x0600CAC0 RID: 51904 RVA: 0x005134E0 File Offset: 0x005116E0
		internal SPFeatureDependencyCollection(SPFeatureDefinition featdefParent, XmlNodeList xnlDependencies)
		{
			this.m_featdefParent = featdefParent;
			List<SPFeatureDependency> list = new List<SPFeatureDependency>();
			foreach (object obj in xnlDependencies)
			{
				XmlNode xmlNode = (XmlNode)obj;
				SPFeatureDependency spfeatureDependency = new SPFeatureDependency(this, xmlNode);
				list.Add(spfeatureDependency);
			}
			this.m_lstfeatdep = list;
		}

		// Token: 0x0600CAC1 RID: 51905 RVA: 0x0051355C File Offset: 0x0051175C
		internal bool Contains(Guid featid)
		{
			foreach (SPFeatureDependency spfeatureDependency in this.m_lstfeatdep)
			{
				if (spfeatureDependency.FeatureId == featid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040082AA RID: 33450
		private SPFeatureDefinition m_featdefParent;

		// Token: 0x040082AB RID: 33451
		private List<SPFeatureDependency> m_lstfeatdep;
	}
}
