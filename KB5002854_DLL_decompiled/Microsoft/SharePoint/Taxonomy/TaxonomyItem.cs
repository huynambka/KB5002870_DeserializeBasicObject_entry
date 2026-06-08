using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "5F6011B8-FAE0-4784-8882-85765261D951", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class TaxonomyItem
{
	private bool isInvalid;

	private SharedItem sharedItem;

	private TermStore termStore;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DateTime CreatedDate => SharedItem.CreatedTime;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string Name { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid Id => SharedItem.UniqueId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DateTime LastModifiedDate => SharedItem.LastModifiedTime;

	internal abstract SPAcl<TaxonomyRights> Acl { get; }

	internal abstract Group ParentGroup { get; }

	internal abstract ItemType ItemType { get; }

	internal bool IsInvalid
	{
		get
		{
			return isInvalid;
		}
		set
		{
			isInvalid = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermStore TermStore => termStore;

	internal SharedItem SharedItem => sharedItem;

	internal bool LoadedFromPersistedData => sharedItem.LoadedFromPersistedData;

	internal int InternalId => SharedItem.Id;

	internal TaxonomyItem(SharedItem sharedItem, TermStore termStore)
	{
		this.sharedItem = sharedItem;
		this.termStore = termStore;
	}

	internal TaxonomyItem()
	{
		throw new InvalidOperationException();
	}

	[ClientCallable(Name = "DeleteObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract void Delete();

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static string NormalizeName(string name)
	{
		if (name == null)
		{
			return null;
		}
		return CommonValidator.trimSpacesRegex.Replace(name, " ").Replace('&', '＆').Replace('"', '＂');
	}

	internal static string ConvertNormalizedNameForDisplay(string normalizedName)
	{
		return normalizedName?.Replace('＆', '&').Replace('＂', '"');
	}

	internal void BeginCreateWithoutAclCheck()
	{
		TermStore.ItemMap.AddItem(this);
		SandboxItem sandboxItem = EnsureItemInSandbox(isNew: true);
		BeginOperation(sandboxItem, SandboxOperationType.Add);
	}

	internal void BeginCopyWithoutAclCheck(SharedItem copyFromItem)
	{
		TermStore.ItemMap.AddItem(this);
		SandboxItem sandboxItem = EnsureItemInSandbox(isNew: true);
		sandboxItem.CopyFromItem = copyFromItem;
		BeginOperation(sandboxItem, SandboxOperationType.Copy);
	}

	internal void BeginDelete(TaxonomyRights permissions)
	{
		Security.CheckPermissions(permissions, Acl, TermStore, ParentGroup, GetAssociatedTermSet());
		BeginDeleteWithoutAclCheck();
	}

	internal void BeginDeleteWithoutAclCheck()
	{
		SandboxItem sandboxItem = EnsureItemInSandbox(isNew: false);
		BeginOperation(sandboxItem, SandboxOperationType.Delete);
		if (this is TermSet)
		{
			TermStore.Sandbox.AddDeletedTermSetId(SharedItem.Id);
		}
	}

	internal void BeginMembershipUpdate()
	{
		SandboxItem sandboxItem = EnsureItemInSandbox(isNew: false);
		BeginOperation(sandboxItem, SandboxOperationType.MembershipChange);
	}

	internal virtual void BeginOperation(SandboxItem sandboxItem, SandboxOperationType operation)
	{
		sandboxItem.BeginOperation(operation);
	}

	internal void BeginUpdate(TaxonomyRights permissions)
	{
		Security.CheckPermissions(permissions, Acl, TermStore, ParentGroup, GetAssociatedTermSet());
		BeginUpdateWithoutAclCheck();
	}

	internal void BeginUpdateWithoutAclCheck()
	{
		SandboxItem sandboxItem = EnsureItemInSandbox(isNew: false);
		BeginOperation(sandboxItem, SandboxOperationType.Edit);
	}

	internal void BeginMergeWithoutAclCheck(TaxonomyItem mergeTargetItem)
	{
		SandboxItem sandboxItem = EnsureItemInSandbox(isNew: false);
		BeginOperation(sandboxItem, SandboxOperationType.Merge);
		mergeTargetItem.BeginMembershipUpdate();
		sandboxItem.MergeToItem = mergeTargetItem;
	}

	internal void BeginMoveWithoutAclCheck()
	{
		SandboxItem sandboxItem = EnsureItemInSandbox(isNew: false);
		BeginOperation(sandboxItem, SandboxOperationType.Move);
	}

	internal SandboxItem GetSandboxItem()
	{
		Sandbox sandbox = TermStore.Sandbox;
		SandboxItem sandBoxItem = null;
		if (!sandbox.TryGetItem(this, out sandBoxItem))
		{
			return null;
		}
		return sandBoxItem;
	}

	internal virtual TermSet GetAssociatedTermSet()
	{
		return null;
	}

	internal void ReplaceSharedItem(SandboxItem sandboxItem)
	{
		ReplaceSharedItem(sandboxItem.SharedItem);
	}

	internal virtual void ReplaceSharedItem(SharedItem item)
	{
		if (sharedItem != item)
		{
			sharedItem = item;
		}
	}

	internal void UpdateCachedItem()
	{
		if (GetSandboxItem() == null)
		{
			TermStore.Cache.Add(SharedItem, forceAdd: true);
		}
	}

	internal virtual void EnsureValidItem()
	{
		if (IsInvalid)
		{
			throw new InvalidOperationException(Resources.GetFormattedString("ErrorInvalidTaxonomyItem", Id));
		}
	}

	private SandboxItem EnsureItemInSandbox(bool isNew)
	{
		Sandbox sandbox = TermStore.Sandbox;
		SandboxItem sandBoxItem = null;
		if (sandbox.TryGetItem(this, out sandBoxItem))
		{
			if (sandBoxItem != null && SharedItem != sandBoxItem.SharedItem)
			{
				ReplaceSharedItem(sandBoxItem.SharedItem);
			}
		}
		else
		{
			sandBoxItem = sandbox.AddItem(this, isNew);
		}
		return sandBoxItem;
	}
}
