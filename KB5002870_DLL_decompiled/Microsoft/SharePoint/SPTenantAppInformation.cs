using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "52E6BC7D-825F-45B5-9F39-7A11723319DF", Name = "TenantAppInformation", ValueObject = true)]
public sealed class SPTenantAppInformation
{
	[ClientCallableProperty(SetProperty = false)]
	public Guid Id { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime CreationTime { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string LaunchUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string RemoteAppUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AppPrincipalId { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public SPAppInstanceStatus Status { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Title { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public Guid ProductId { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string IconAbsoluteUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string IconFallbackAbsoluteUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AppWebFullUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public byte[] PackageFingerprint { get; private set; }

	internal SPTenantAppInformation(TenantAppRecord app)
	{
		Id = app.Id;
		CreationTime = ((!app.CreationTime.HasValue) ? DateTime.MinValue : app.CreationTime.Value);
		LaunchUrl = app.LaunchUrl;
		RemoteAppUrl = app.RemoteAppUrl;
		AppPrincipalId = app.OAuthId;
		Status = app.Status;
		Title = app.Title;
		ProductId = app.ProductId;
		IconAbsoluteUrl = app.AbsoluteIconUrl;
		AppWebFullUrl = app.AppWebFullUrl;
		IconFallbackAbsoluteUrl = app.IconFallbackUrlAbsolute;
		PackageFingerprint = app.PackageFingerprint;
	}
}
