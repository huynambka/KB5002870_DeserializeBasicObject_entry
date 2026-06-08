using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

public class ProjectCenterPropertyGroup : JSGridViewPropertyGroup
{
	public class EPTInfo : IJsonSerializable
	{
		public string Name { get; set; }

		public string Description { get; set; }

		public string CreatePDPUrl { get; set; }

		public string ImageUrl { get; set; }

		public Guid Uid { get; set; }

		public bool IsManaged { get; set; }

		public EPTInfo(Guid uid, string name, string description, string url, string imageUrl, bool isManaged)
		{
			Uid = uid;
			CreatePDPUrl = url;
			ImageUrl = imageUrl;
			Name = name;
			Description = description;
			IsManaged = isManaged;
		}

		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, (object)this);
		}
	}

	[PWAProperty(PersistenceType.IfChanged)]
	public bool ShowTimeWithDate { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public IList<EPTInfo> EnterpriseProjectTypes { get; private set; }

	[PWAProperty(PersistenceType.Never)]
	public Guid DefaultEPTUid { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool InSharePointPermissionMode { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasTimelineConnected { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasViewTeamBuilderPermission { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasViewResourcePlanPermission { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasNewProjectPermission { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasChangeWorkflowPermission { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasManageCheckinsPermission { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasManageViewsPermission { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public bool ShowInsertedProjects { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool HasInvalidPDPURL { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string CorrelationUid { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool PDP_DefaultEPT_Has_WF { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public Guid CurrentUserUid { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool SupportsLegacyResourcePlans { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public bool ShowRollups { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public bool ShowGanttChart { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool SqlSecurityInstrumentationFlightEnabled { get; set; }

	public ProjectCenterPropertyGroup()
	{
		EnterpriseProjectTypes = new List<EPTInfo>();
		ShowRollups = true;
		ShowGanttChart = true;
	}
}
