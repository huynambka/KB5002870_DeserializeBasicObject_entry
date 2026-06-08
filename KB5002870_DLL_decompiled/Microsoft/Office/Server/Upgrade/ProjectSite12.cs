using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Upgrade;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProjectSite12 : SPAutoSerializingObject
{
	[Clone(CloneBehavior.SPDatabase, "_publishedDatabase")]
	[Persisted]
	private string _publishedDatabaseConnString = string.Empty;

	[Clone(CloneBehavior.SPDatabase, "_versionsDatabase")]
	[Persisted]
	private string _versionsDatabaseConnString = string.Empty;

	[Clone(CloneBehavior.SPDatabase, "_workingDatabase")]
	[Persisted]
	private string _workingDatabaseConnString = string.Empty;

	[Clone(CloneBehavior.SPDatabase, "_reportingDatabase")]
	[Persisted]
	private string _reportingDatabaseConnString = string.Empty;

	[Persisted]
	private Guid _projectSiteId = Guid.Empty;

	[Clone(CloneBehavior.Direct, "_provisioned")]
	[Persisted]
	private bool _provisioned = true;

	[Clone(CloneBehavior.Direct, "_eventHandlers")]
	[Persisted]
	private string _eventHandlers = string.Empty;

	[Clone(CloneBehavior.Direct, "_eventHandlersVersion")]
	[Persisted]
	private string _eventHandlersVersion = string.Empty;

	[Clone(CloneBehavior.Direct, "_webAppId")]
	[Persisted]
	private Guid _webAppId = Guid.Empty;

	[Clone(CloneBehavior.Direct, "_siteId")]
	[Persisted]
	private Guid _siteId = Guid.Empty;

	[Clone(CloneBehavior.Direct, "_adminName")]
	[Persisted]
	private string _adminName = string.Empty;

	[Clone(CloneBehavior.Direct, "_lcid")]
	[Persisted]
	private int _lcid = -1;

	[Clone(CloneBehavior.Direct, "_name")]
	[Persisted]
	private string _name = string.Empty;

	public string PublishedDatabaseConnString => _publishedDatabaseConnString;

	public string VersionsDatabaseConnString => _versionsDatabaseConnString;

	public string WorkingDatabaseConnString => _workingDatabaseConnString;

	public string ReportingDatabaseConnString => _reportingDatabaseConnString;

	public Guid ProjectSiteId
	{
		get
		{
			return _projectSiteId;
		}
		internal set
		{
			_projectSiteId = value;
		}
	}

	public bool Provisioned => _provisioned;

	public string EventHandlers => _eventHandlers;

	public string EventHandlersVersion => _eventHandlersVersion;

	public Guid WebAppId => _webAppId;

	public Guid SiteId => _siteId;

	public string AdminName => _adminName;

	public int Lcid => _lcid;

	public string Name => _name;
}
