using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D31 RID: 7473
	[SubsetCallableType]
	[ClientCallableType(Name = "Navigation", ServerTypeId = "{d6aa87a7-71b3-4bbe-bca7-00ab1bd7d37f}", SampleUrl = "{apiroot}/web/navigation")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPNavigation
	{
		// Token: 0x060127CC RID: 75724 RVA: 0x0071834A File Offset: 0x0071654A
		internal SPNavigation(SPWeb web)
		{
			this.m_Web = web;
		}

		// Token: 0x170059C3 RID: 22979
		// (get) Token: 0x060127CD RID: 75725 RVA: 0x00718359 File Offset: 0x00716559
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x170059C4 RID: 22980
		// (get) Token: 0x060127CE RID: 75726 RVA: 0x00718361 File Offset: 0x00716561
		public SPNavigationNode Home
		{
			get
			{
				return this.GetNodeById(1000);
			}
		}

		// Token: 0x170059C5 RID: 22981
		// (get) Token: 0x060127CF RID: 75727 RVA: 0x00718370 File Offset: 0x00716570
		public SPNavigationNodeCollection GlobalNodes
		{
			get
			{
				SPNavigationNode spnavigationNode = new SPNavigationNode(0, this);
				return spnavigationNode.Children;
			}
		}

		// Token: 0x170059C6 RID: 22982
		// (get) Token: 0x060127D0 RID: 75728 RVA: 0x0071838B File Offset: 0x0071658B
		[ClientCallable]
		public SPNavigationNodeCollection TopNavigationBar
		{
			get
			{
				if (this.m_TopNavigationNode == null && !this.m_bTopNavInit)
				{
					this.m_TopNavigationNode = this.GetNodeById(1002);
					this.m_bTopNavInit = true;
				}
				if (this.m_TopNavigationNode != null)
				{
					return this.m_TopNavigationNode.Children;
				}
				return null;
			}
		}

		// Token: 0x170059C7 RID: 22983
		// (get) Token: 0x060127D1 RID: 75729 RVA: 0x007183CA File Offset: 0x007165CA
		[ClientCallable]
		public SPNavigationNodeCollection QuickLaunch
		{
			get
			{
				if (this.m_QuickLaunchNode == null)
				{
					this.m_QuickLaunchNode = this.GetNodeById(1025);
				}
				if (this.m_QuickLaunchNode != null)
				{
					return this.m_QuickLaunchNode.Children;
				}
				return null;
			}
		}

		// Token: 0x170059C8 RID: 22984
		// (get) Token: 0x060127D2 RID: 75730 RVA: 0x007183FA File Offset: 0x007165FA
		public SPNavigationNodeCollection SearchNav
		{
			get
			{
				if (this.m_SearchNode == null)
				{
					this.m_SearchNode = this.GetNodeById(1040);
				}
				if (this.m_SearchNode != null)
				{
					return this.m_SearchNode.Children;
				}
				return null;
			}
		}

		// Token: 0x170059C9 RID: 22985
		// (get) Token: 0x060127D3 RID: 75731 RVA: 0x0071842A File Offset: 0x0071662A
		// (set) Token: 0x060127D4 RID: 75732 RVA: 0x00718444 File Offset: 0x00716644
		[ClientCallable]
		public bool UseShared
		{
			get
			{
				return this.m_Web.NavParentWebId != Guid.Empty;
			}
			set
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.SetWebNavigationUseShared, this.m_Web))
				{
					if (value && this.m_Web.IsRootWeb)
					{
						throw new SPException(SPResource.GetString("RootWebCannotInheritNav", new object[0]));
					}
					if (this.TopNavigationBar != null && value && value)
					{
						for (int i = this.TopNavigationBar.Count - 1; i >= 0; i--)
						{
							this.TopNavigationBar[i].Delete();
						}
						this.m_TopNavigationNode = null;
					}
					SqlSession sqlSession = this.m_Web.Site.ContentDatabase.SqlSession;
					SqlParameter sqlParameter;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetWebNavStructInheritance(new Guid?(this.m_Web.Site.ID), new Guid?(this.m_Web.ID), new bool?(value), out sqlParameter))
					{
						sqlSession.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue == 0)
						{
							if (sqlParameter.Value != DBNull.Value)
							{
								this.m_Web.NavParentWebId = (Guid)sqlParameter.Value;
							}
							else
							{
								this.m_Web.NavParentWebId = Guid.Empty;
							}
							if (!value && this.TopNavigationBar != null && this.TopNavigationBar.Count == 0)
							{
								string @string = SPResource.GetString("NavLinkHome", new object[0]);
								SPNavigationNode spnavigationNode = this.CreateHomeNode(@string);
								try
								{
									this.TopNavigationBar.AddAsLast(spnavigationNode);
								}
								catch (SPException)
								{
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060127D5 RID: 75733 RVA: 0x00718604 File Offset: 0x00716804
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		public SPNavigationNode GetNodeById(int id)
		{
			if (id == 0)
			{
				return null;
			}
			SPNavigationNode spnavigationNode;
			try
			{
				spnavigationNode = new SPNavigationNode(id, this);
			}
			catch (SPException)
			{
				spnavigationNode = null;
			}
			return spnavigationNode;
		}

		// Token: 0x060127D6 RID: 75734 RVA: 0x00718638 File Offset: 0x00716838
		public SPNavigationNode GetNodeByUrl(string url)
		{
			SPNavigationNode spnavigationNode;
			try
			{
				spnavigationNode = new SPNavigationNode(url, this);
			}
			catch (SPException)
			{
				spnavigationNode = null;
			}
			return spnavigationNode;
		}

		// Token: 0x060127D7 RID: 75735 RVA: 0x00718668 File Offset: 0x00716868
		internal SPNavigationNode CreateHomeNode(string strNodeTitle)
		{
			if (this.Web == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(strNodeTitle))
			{
				strNodeTitle = this.Web.Title;
			}
			string serverRelativeUrl = this.Web.ServerRelativeUrl;
			return new SPNavigationNode(strNodeTitle, serverRelativeUrl);
		}

		// Token: 0x060127D8 RID: 75736 RVA: 0x007186B0 File Offset: 0x007168B0
		internal SPNavigationNode AddToQuickLaunchInternal(SPNavigationNode node, int iParentId)
		{
			int num = ((iParentId == 1033) ? (-1) : (-2));
			node.Navigation = this;
			node.AddInternal(num, iParentId, true, false);
			return node;
		}

		// Token: 0x060127D9 RID: 75737 RVA: 0x007186DD File Offset: 0x007168DD
		public SPNavigationNode AddToQuickLaunch(SPNavigationNode node, SPQuickLaunchHeading heading)
		{
			return this.AddToQuickLaunchInternal(node, (int)heading);
		}

		// Token: 0x060127DA RID: 75738 RVA: 0x007186E7 File Offset: 0x007168E7
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPNavigationNode AddToSearchNav(SPNavigationNode node)
		{
			node.Navigation = this;
			node.AddInternal(-2, 1040, false, true);
			return node;
		}

		// Token: 0x0400C31D RID: 49949
		internal const int ROOTNODE_ID = 0;

		// Token: 0x0400C31E RID: 49950
		internal const int HOMENODE_ID = 1000;

		// Token: 0x0400C31F RID: 49951
		internal const int TOPNAVNODE_ID = 1002;

		// Token: 0x0400C320 RID: 49952
		internal const int QUICKLAUNCHNODE_ID = 1025;

		// Token: 0x0400C321 RID: 49953
		internal const int SITESCATEGORYNODE_ID = 1026;

		// Token: 0x0400C322 RID: 49954
		internal const int RECENTNODE_ID = 1033;

		// Token: 0x0400C323 RID: 49955
		internal const int SITEHOMENODE_ID = 1031;

		// Token: 0x0400C324 RID: 49956
		internal const int SEARCHNODE_ID = 1040;

		// Token: 0x0400C325 RID: 49957
		internal const int STATICNODE_ID = -1;

		// Token: 0x0400C326 RID: 49958
		private SPWeb m_Web;

		// Token: 0x0400C327 RID: 49959
		private SPNavigationNode m_TopNavigationNode;

		// Token: 0x0400C328 RID: 49960
		private SPNavigationNode m_QuickLaunchNode;

		// Token: 0x0400C329 RID: 49961
		private SPNavigationNode m_SearchNode;

		// Token: 0x0400C32A RID: 49962
		private bool m_bTopNavInit;
	}
}
