using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class MoveSearchLinksDatabases : SPCmdlet
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Parameter(Mandatory = false, Position = 1)]
	public Guid? RepartitioningId { get; set; }

	[Parameter(Mandatory = false, Position = 2)]
	public LinksStore[] SourceStores { get; set; }

	[Parameter(Mandatory = false, Position = 3)]
	public LinksStore[] TargetStores { get; set; }

	protected override void InternalValidate()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (SearchApplication == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		else
		{
			searchApp = (SearchServiceApplication)((SPPersistedObject)((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read()).Clone();
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		LinksStoresRefactoring val = new LinksStoresRefactoring();
		Guid guid = Guid.NewGuid();
		if (RepartitioningId.HasValue)
		{
			guid = RepartitioningId.Value;
		}
		LinksStore[] array = ((UpdatableCollection<Guid, LinksStore>)(object)searchApp.LinksStores).ToArray();
		if (SourceStores != null)
		{
			array = SourceStores;
		}
		LinksStore[] array2 = ((UpdatableCollection<Guid, LinksStore>)(object)searchApp.LinksStores).ToArray();
		if (TargetStores != null)
		{
			array2 = TargetStores;
		}
		if (array2.Length == 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2133));
		}
		((Cmdlet)this).WriteObject((object)guid);
		val.RefactorLinksStores(searchApp, guid, array, array2);
	}
}
