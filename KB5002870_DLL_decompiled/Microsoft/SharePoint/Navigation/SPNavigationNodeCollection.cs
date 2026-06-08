using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation;

[ClientCallableType(Name = "NavigationNodeCollection", ServerTypeId = "{2d818ed7-8fef-4a1c-bceb-a9404dfa482f}", CollectionChildItemType = typeof(SPNavigationNode), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", SampleUrl = "{apiroot}/web/navigation/quicklaunch")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPNavigationNodeCollection : SPBaseCollection
{
	private SPNavigation m_Navigation;

	private int m_iCount;

	private int m_iParentId;

	private static readonly Guid spNavigationNodecollectionValidateUrlKillSwitch = new Guid("CEEBD97A-9ACD-496F-96C3-345EAB06933E");

	internal override bool IsDirty => false;

	public SPNavigation Navigation => m_Navigation;

	public SPNavigationNode Parent => Navigation.GetNodeById(m_iParentId);

	internal int ParentId => m_iParentId;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_iCount;
		}
	}

	public SPNavigationNode this[[ClientCallableParameter] int index]
	{
		[ClientCallableMethod(CacheReturnValue = true, Name = "GetByIndex", ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPNavigationNode(m_iParentId, index, Navigation);
		}
	}

	internal SPNavigationNodeCollection(int parentId, int count, SPNavigation navigation)
	{
		m_iParentId = parentId;
		m_iCount = count;
		m_Navigation = navigation;
	}

	internal override object ItemAtIndex(int index)
	{
		return this[index];
	}

	internal override void Undirty()
	{
	}

	[ClientCallableMethod(CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	internal SPNavigationNode GetById(int id)
	{
		if (Navigation == null)
		{
			return null;
		}
		return Navigation.GetNodeById(id);
	}

	public SPNavigationNode AddAsFirst(SPNavigationNode node)
	{
		return AddInternal(node, -1);
	}

	public SPNavigationNode AddAsLast(SPNavigationNode node)
	{
		return AddInternal(node, -2);
	}

	public SPNavigationNode Add(SPNavigationNode node, SPNavigationNode previousNode)
	{
		return AddInternal(node, previousNode.Id);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPNavigationNode Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPNavigationNodeCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (!SPKillSwitch.IsActivated(spNavigationNodecollectionValidateUrlKillSwitch, "3/22/2017", "Validate the Url parameter to prevent against XSS attacks"))
		{
			SPNavigationProvider.ValidateUrl(parameters.Url);
		}
		SPNavigationNode node = new SPNavigationNode(parameters.Title, parameters.Url, parameters.IsExternal);
		int iPreviousNodeId = -1;
		if (parameters.PreviousNode != null)
		{
			iPreviousNodeId = parameters.PreviousNode.Id;
		}
		else if (parameters.AsLastNode)
		{
			iPreviousNodeId = -2;
		}
		return AddInternal(node, iPreviousNodeId);
	}

	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPNavigationNode Create_Client(SPNavigationNodeEntityData parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (!SPKillSwitch.IsActivated(spNavigationNodecollectionValidateUrlKillSwitch, "3/22/2017", "Validate the Url parameter to prevent against XSS attacks"))
		{
			SPNavigationProvider.ValidateUrl(parameters.Url);
		}
		SPNavigationNode node = new SPNavigationNode(parameters.Title, parameters.Url);
		node = AddAsLast(node);
		if (node != null && RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(node);
			node.Update();
		}
		return node;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void MoveAfter(int nodeId, int previousNodeId)
	{
		SPNavigationNode byId = GetById(nodeId);
		SPNavigationNode byId2 = GetById(previousNodeId);
		byId.Move(this, byId2);
	}

	private SPNavigationNode AddInternal(SPNavigationNode node, int iPreviousNodeId)
	{
		if (Navigation.UseShared && ParentId == 1002)
		{
			throw new SPException(SPResource.GetString("CannotUpdateTopNav"));
		}
		node.Navigation = Navigation;
		node.AddInternal(iPreviousNodeId, m_iParentId, bAddToQuickLaunch: false, bAddToSearchNav: false);
		m_iCount++;
		return node;
	}

	public void Delete(SPNavigationNode node)
	{
		if (node.Parent.Id == m_iParentId)
		{
			node.Delete();
			m_iCount--;
			return;
		}
		throw new ArgumentException();
	}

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
		if (array.Rank != 1 || index >= array.Length || Count + index > array.Length)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < Count; i++)
		{
			array[index + i] = this[i];
		}
	}

	internal int GetNodeIndex(SPNavigationNode node)
	{
		if (node == null)
		{
			return -1;
		}
		for (int i = 0; i < Count; i++)
		{
			if (this[i].Id == node.Id)
			{
				return i;
			}
		}
		return -1;
	}
}
