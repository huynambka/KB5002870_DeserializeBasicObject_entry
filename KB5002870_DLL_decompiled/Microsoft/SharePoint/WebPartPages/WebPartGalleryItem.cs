using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class WebPartGalleryItem
{
	public abstract WebPartGallerySource Source { get; }

	public abstract string Category { get; }

	public abstract string Description { get; }

	public abstract string IconUrl { get; }

	public abstract string Id { get; }

	public abstract bool IsRecommended { get; }

	public abstract bool IsSafeAgainstScript { get; }

	public abstract string V3PickerKey { get; }

	public abstract string Title { get; }

	internal abstract string ListTemplate { get; }

	public abstract string RibbonCommand { get; }

	public abstract string WebPartContent { get; set; }

	public abstract string OnClientAdd { get; }

	internal abstract bool SafeControlCheckEnabled { get; }

	public abstract SPWeb CurrentWeb { get; }

	public abstract string GetPreviewHtml();

	internal abstract bool IsSafeToAdd();
}
