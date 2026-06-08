using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D34 RID: 7476
	[ClientCallableType(Name = "NavigationNodeCollection", ServerTypeId = "{2d818ed7-8fef-4a1c-bceb-a9404dfa482f}", CollectionChildItemType = typeof(SPNavigationNode), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", SampleUrl = "{apiroot}/web/navigation/quicklaunch")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPNavigationNodeCollection : SPBaseCollection
	{
		// Token: 0x060127ED RID: 75757 RVA: 0x00718798 File Offset: 0x00716998
		internal SPNavigationNodeCollection(int parentId, int count, SPNavigation navigation)
		{
			this.m_iParentId = parentId;
			this.m_iCount = count;
			this.m_Navigation = navigation;
		}

		// Token: 0x170059D2 RID: 22994
		// (get) Token: 0x060127EE RID: 75758 RVA: 0x007187B5 File Offset: 0x007169B5
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170059D3 RID: 22995
		// (get) Token: 0x060127EF RID: 75759 RVA: 0x007187B8 File Offset: 0x007169B8
		public SPNavigation Navigation
		{
			get
			{
				return this.m_Navigation;
			}
		}

		// Token: 0x170059D4 RID: 22996
		// (get) Token: 0x060127F0 RID: 75760 RVA: 0x007187C0 File Offset: 0x007169C0
		public SPNavigationNode Parent
		{
			get
			{
				return this.Navigation.GetNodeById(this.m_iParentId);
			}
		}

		// Token: 0x170059D5 RID: 22997
		// (get) Token: 0x060127F1 RID: 75761 RVA: 0x007187D3 File Offset: 0x007169D3
		internal int ParentId
		{
			get
			{
				return this.m_iParentId;
			}
		}

		// Token: 0x170059D6 RID: 22998
		// (get) Token: 0x060127F2 RID: 75762 RVA: 0x007187DB File Offset: 0x007169DB
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_iCount;
			}
		}

		// Token: 0x060127F3 RID: 75763 RVA: 0x007187E3 File Offset: 0x007169E3
		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		// Token: 0x060127F4 RID: 75764 RVA: 0x007187EC File Offset: 0x007169EC
		internal override void Undirty()
		{
		}

		// Token: 0x170059D7 RID: 22999
		public SPNavigationNode this[[ClientCallableParameter] int index]
		{
			[ClientCallableMethod(CacheReturnValue = true, Name = "GetByIndex", ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPNavigationNode(this.m_iParentId, index, this.Navigation);
			}
		}

		// Token: 0x060127F6 RID: 75766 RVA: 0x00718815 File Offset: 0x00716A15
		[ClientCallableMethod(CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		internal SPNavigationNode GetById(int id)
		{
			if (this.Navigation == null)
			{
				return null;
			}
			return this.Navigation.GetNodeById(id);
		}

		// Token: 0x060127F7 RID: 75767 RVA: 0x0071882D File Offset: 0x00716A2D
		public SPNavigationNode AddAsFirst(SPNavigationNode node)
		{
			return this.AddInternal(node, -1);
		}

		// Token: 0x060127F8 RID: 75768 RVA: 0x00718837 File Offset: 0x00716A37
		public SPNavigationNode AddAsLast(SPNavigationNode node)
		{
			return this.AddInternal(node, -2);
		}

		// Token: 0x060127F9 RID: 75769 RVA: 0x00718842 File Offset: 0x00716A42
		public SPNavigationNode Add(SPNavigationNode node, SPNavigationNode previousNode)
		{
			return this.AddInternal(node, previousNode.Id);
		}

		// Token: 0x060127FA RID: 75770 RVA: 0x00718854 File Offset: 0x00716A54
		[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		internal SPNavigationNode Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPNavigationNodeCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (!SPKillSwitch.IsActivated(SPNavigationNodeCollection.spNavigationNodecollectionValidateUrlKillSwitch, "3/22/2017", "Validate the Url parameter to prevent against XSS attacks"))
			{
				SPNavigationProvider.ValidateUrl(parameters.Url);
			}
			SPNavigationNode spnavigationNode = new SPNavigationNode(parameters.Title, parameters.Url, parameters.IsExternal);
			int num = -1;
			if (parameters.PreviousNode != null)
			{
				num = parameters.PreviousNode.Id;
			}
			else if (parameters.AsLastNode)
			{
				num = -2;
			}
			return this.AddInternal(spnavigationNode, num);
		}

		// Token: 0x060127FB RID: 75771 RVA: 0x007188D8 File Offset: 0x00716AD8
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPNavigationNode Create_Client(SPNavigationNodeEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (!SPKillSwitch.IsActivated(SPNavigationNodeCollection.spNavigationNodecollectionValidateUrlKillSwitch, "3/22/2017", "Validate the Url parameter to prevent against XSS attacks"))
			{
				SPNavigationProvider.ValidateUrl(parameters.Url);
			}
			SPNavigationNode spnavigationNode = new SPNavigationNode(parameters.Title, parameters.Url);
			spnavigationNode = this.AddAsLast(spnavigationNode);
			if (spnavigationNode != null && RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(spnavigationNode);
				spnavigationNode.Update();
			}
			return spnavigationNode;
		}

		// Token: 0x060127FC RID: 75772 RVA: 0x0071894C File Offset: 0x00716B4C
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void MoveAfter(int nodeId, int previousNodeId)
		{
			SPNavigationNode byId = this.GetById(nodeId);
			SPNavigationNode byId2 = this.GetById(previousNodeId);
			byId.Move(this, byId2);
		}

		// Token: 0x060127FD RID: 75773 RVA: 0x00718974 File Offset: 0x00716B74
		private SPNavigationNode AddInternal(SPNavigationNode node, int iPreviousNodeId)
		{
			if (this.Navigation.UseShared && this.ParentId == 1002)
			{
				throw new SPException(SPResource.GetString("CannotUpdateTopNav", new object[0]));
			}
			node.Navigation = this.Navigation;
			node.AddInternal(iPreviousNodeId, this.m_iParentId, false, false);
			this.m_iCount++;
			return node;
		}

		// Token: 0x060127FE RID: 75774 RVA: 0x007189DB File Offset: 0x00716BDB
		public void Delete(SPNavigationNode node)
		{
			if (node.Parent.Id == this.m_iParentId)
			{
				node.Delete();
				this.m_iCount--;
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x060127FF RID: 75775 RVA: 0x00718A0C File Offset: 0x00716C0C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPNavigationNode[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException();
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (array.Rank != 1 || index >= array.Length || this.Count + index > array.Length)
			{
				throw new ArgumentException();
			}
			for (int i = 0; i < this.Count; i++)
			{
				array[index + i] = this[i];
			}
		}

		// Token: 0x06012800 RID: 75776 RVA: 0x00718A6C File Offset: 0x00716C6C
		internal int GetNodeIndex(SPNavigationNode node)
		{
			if (node == null)
			{
				return -1;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Id == node.Id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0400C333 RID: 49971
		private SPNavigation m_Navigation;

		// Token: 0x0400C334 RID: 49972
		private int m_iCount;

		// Token: 0x0400C335 RID: 49973
		private int m_iParentId;

		// Token: 0x0400C336 RID: 49974
		private static readonly Guid spNavigationNodecollectionValidateUrlKillSwitch = new Guid("CEEBD97A-9ACD-496F-96C3-345EAB06933E");
	}
}
