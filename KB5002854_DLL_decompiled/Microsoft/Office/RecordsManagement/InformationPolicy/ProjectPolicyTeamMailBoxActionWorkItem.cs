using System;
using System.Xml;
using Microsoft.Office.DocumentManagement;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class ProjectPolicyTeamMailBoxActionWorkItem
{
	private const string TeamMailBoxActionOptionXmlName = "TeamMailBoxActionOption";

	private const string RetriedNumberXmlName = "RetriedNumber";

	private const string WebGuidXmlName = "WebGuid";

	private const string SiteGuidXmlName = "SiteGuid";

	private const string SiteSubscriptionGuidXmlName = "SiteSubscriptionGuid";

	private const string PayLoadXmlName = "PayLoad";

	internal const string DefaultXML = "<ProjectPolicyTeamMailBoxActionWorkItem />";

	internal const string DefaultXPath = "ProjectPolicyTeamMailBoxActionWorkItem/";

	internal const int MaxRetryNumberAllowed = 20;

	private ProjectPolicyTeamMailBoxActionOption teamMailBoxActionOption;

	private int retriedNumber;

	private Guid webGuid;

	private Guid siteGuid;

	private Guid siteSubscriptionGuid;

	private string payLoad;

	public ProjectPolicyTeamMailBoxActionOption TeamMailBoxActionOption
	{
		get
		{
			return teamMailBoxActionOption;
		}
		set
		{
			teamMailBoxActionOption = value;
		}
	}

	public int RetriedNumber
	{
		get
		{
			return retriedNumber;
		}
		set
		{
			retriedNumber = value;
		}
	}

	public Guid WebGuid
	{
		get
		{
			return webGuid;
		}
		set
		{
			webGuid = value;
		}
	}

	public Guid SiteGuid
	{
		get
		{
			return siteGuid;
		}
		set
		{
			siteGuid = value;
		}
	}

	public Guid SiteSubscriptionGuid
	{
		get
		{
			return siteSubscriptionGuid;
		}
		set
		{
			siteSubscriptionGuid = value;
		}
	}

	public string PayLoad
	{
		get
		{
			return payLoad;
		}
		set
		{
			payLoad = value;
		}
	}

	public ProjectPolicyTeamMailBoxActionWorkItem()
	{
	}

	public ProjectPolicyTeamMailBoxActionWorkItem(ProjectPolicyTeamMailBoxActionOption currentTeamMailBoxActionOption, int currentRetriedNumber, Guid currentWebGuid, Guid currentSiteGuid, Guid currentSiteSubscriptionGuid, string currentPayLoad)
	{
		TeamMailBoxActionOption = currentTeamMailBoxActionOption;
		RetriedNumber = currentRetriedNumber;
		WebGuid = currentWebGuid;
		SiteGuid = currentSiteGuid;
		SiteSubscriptionGuid = currentSiteSubscriptionGuid;
		PayLoad = currentPayLoad;
	}

	public string Serialize()
	{
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, "<ProjectPolicyTeamMailBoxActionWorkItem />");
		XmlElement documentElement = xmlDocument.DocumentElement;
		ProjectPolicyTeamMailBoxActionTimerJobUtility.AddTeamMailBoxActionOptionXmlElement(xmlDocument, documentElement, "TeamMailBoxActionOption", TeamMailBoxActionOption);
		ProjectPolicyTeamMailBoxActionTimerJobUtility.AddIntegerXmlElement(xmlDocument, documentElement, "RetriedNumber", RetriedNumber);
		ProjectPolicyTeamMailBoxActionTimerJobUtility.AddGuidXmlElement(xmlDocument, documentElement, "WebGuid", WebGuid);
		ProjectPolicyTeamMailBoxActionTimerJobUtility.AddGuidXmlElement(xmlDocument, documentElement, "SiteGuid", SiteGuid);
		ProjectPolicyTeamMailBoxActionTimerJobUtility.AddGuidXmlElement(xmlDocument, documentElement, "SiteSubscriptionGuid", SiteSubscriptionGuid);
		ProjectPolicyTeamMailBoxActionTimerJobUtility.AddStringXmlElement(xmlDocument, documentElement, "PayLoad", PayLoad);
		return xmlDocument.InnerXml;
	}

	public static ProjectPolicyTeamMailBoxActionWorkItem Deserialize(string str)
	{
		ProjectPolicyTeamMailBoxActionWorkItem projectPolicyTeamMailBoxActionWorkItem = null;
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			CommonUtility.LoadXmlString(xmlDocument, str);
			projectPolicyTeamMailBoxActionWorkItem = new ProjectPolicyTeamMailBoxActionWorkItem();
			projectPolicyTeamMailBoxActionWorkItem.TeamMailBoxActionOption = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetTeamMailBoxActionOptionXmlElement(xmlDocument, "ProjectPolicyTeamMailBoxActionWorkItem/", "TeamMailBoxActionOption", ProjectPolicyTeamMailBoxActionOption.InvalidAction);
			projectPolicyTeamMailBoxActionWorkItem.RetriedNumber = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetIntegerXmlElement(xmlDocument, "ProjectPolicyTeamMailBoxActionWorkItem/", "RetriedNumber", 0);
			projectPolicyTeamMailBoxActionWorkItem.WebGuid = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetGuidXmlElement(xmlDocument, "ProjectPolicyTeamMailBoxActionWorkItem/", "WebGuid", Guid.Empty);
			projectPolicyTeamMailBoxActionWorkItem.SiteGuid = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetGuidXmlElement(xmlDocument, "ProjectPolicyTeamMailBoxActionWorkItem/", "SiteGuid", Guid.Empty);
			projectPolicyTeamMailBoxActionWorkItem.SiteSubscriptionGuid = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetGuidXmlElement(xmlDocument, "ProjectPolicyTeamMailBoxActionWorkItem/", "SiteSubscriptionGuid", Guid.Empty);
			projectPolicyTeamMailBoxActionWorkItem.PayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.GetStringXmlElement(xmlDocument, "ProjectPolicyTeamMailBoxActionWorkItem/", "PayLoad", string.Empty);
		}
		catch (XmlException)
		{
			projectPolicyTeamMailBoxActionWorkItem = null;
		}
		return projectPolicyTeamMailBoxActionWorkItem;
	}
}
