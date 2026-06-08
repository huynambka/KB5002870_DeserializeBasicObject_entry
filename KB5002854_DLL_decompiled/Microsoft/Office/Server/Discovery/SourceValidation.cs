using System;

namespace Microsoft.Office.Server.Discovery;

public class SourceValidation
{
	public Guid WebId { get; set; }

	public Guid SiteId { get; set; }

	public Guid FederationId { get; set; }

	public Guid ExternalFederationId { get; set; }

	public string SmtpAddress { get; set; }

	public string ExternalEndPoint { get; set; }

	public SourceType SourceType { get; set; }

	public string ContainerId { get; set; }

	public bool IsValid { get; set; }

	public string Query { get; set; }

	public bool IsLocation { get; set; }

	public bool IsTopLevelSiteCollection { get; set; }

	public bool IsMembershipGroup { get; set; }

	public string ValidationText { get; set; }

	public string Title { get; set; }

	public string DisplayId { get; set; }

	public string InputText { get; set; }
}
