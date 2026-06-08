using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPContentDatabaseTestResult
{
	private SPContentDatabaseOrphanRemedyData m_remedyData;

	private List<SPTestResultLocation> m_locations = new List<SPTestResultLocation>();

	public string Category { get; set; }

	public bool Error { get; set; }

	public bool UpgradeBlocking { get; set; }

	public string Message { get; set; }

	public string Remedy { get; set; }

	internal bool Fixed { get; set; }

	internal SPContentDatabaseOrphanRemedyData RemedyData
	{
		get
		{
			return m_remedyData;
		}
		set
		{
			m_remedyData = value;
		}
	}

	public ReadOnlyCollection<SPTestResultLocation> Locations
	{
		get
		{
			if (m_locations != null)
			{
				return new ReadOnlyCollection<SPTestResultLocation>(m_locations);
			}
			return null;
		}
	}

	internal void AddLocation(SPTestResultLocation location)
	{
		if (m_locations == null)
		{
			m_locations = new List<SPTestResultLocation>();
		}
		m_locations.Add(location);
	}

	public SPContentDatabaseTestResult(string category, bool error, bool upgradeBlocking, string message, string remedy)
		: this(category, error, upgradeBlocking, message, remedy, null)
	{
	}

	public SPContentDatabaseTestResult(string category, bool error, bool upgradeBlocking, string message, string remedy, List<SPTestResultLocation> locations)
	{
		Category = category;
		Error = error;
		UpgradeBlocking = upgradeBlocking;
		Message = message;
		Remedy = remedy;
		m_locations = locations;
	}
}
