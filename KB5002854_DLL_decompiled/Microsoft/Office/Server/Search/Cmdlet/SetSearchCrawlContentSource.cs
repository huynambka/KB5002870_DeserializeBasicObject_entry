using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchCrawlContentSource", SupportsShouldProcess = true, DefaultParameterSetName = "NoSchedule")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetSearchCrawlContentSource : SPSetCmdletBase<ContentSource>
{
	private SearchServiceApplication searchApp;

	private SPServiceApplicationProxyGroup bdcServiceApplicationProxyGroup;

	private string scheduleFrequency;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ContentSourcePipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false)]
	public string Name { get; set; }

	[Alias(new string[] { "t" })]
	[Parameter(Mandatory = false)]
	public string Tag { get; set; }

	[Alias(new string[] { "s" })]
	[Parameter(Mandatory = false)]
	public string StartAddresses { get; set; }

	[Alias(new string[] { "p" })]
	[Parameter(Mandatory = false)]
	public CrawlPriority? CrawlPriority { get; set; }

	[Parameter(Mandatory = false)]
	public HttpVersion? HttpProtocol { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "Daily")]
	[Parameter(ParameterSetName = "MonthlyDate")]
	[Parameter(ParameterSetName = "RemoveSchedule")]
	[Parameter(ParameterSetName = "Weekly")]
	public ContentSourceCrawlScheduleType? ScheduleType { get; set; }

	[Alias(new string[] { "daily" })]
	[Parameter(Mandatory = false, ParameterSetName = "Daily")]
	public SwitchParameter DailyCrawlSchedule { get; set; }

	[Alias(new string[] { "weekly" })]
	[Parameter(Mandatory = false, ParameterSetName = "Weekly")]
	public SwitchParameter WeeklyCrawlSchedule { get; set; }

	[Alias(new string[] { "monthly" })]
	[Parameter(Mandatory = false, ParameterSetName = "MonthlyDate")]
	public SwitchParameter MonthlyCrawlSchedule { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "RemoveSchedule")]
	public SwitchParameter RemoveCrawlSchedule { get; set; }

	[Alias(new string[] { "start" })]
	[Parameter(Mandatory = false, ParameterSetName = "Daily")]
	[Parameter(ParameterSetName = "MonthlyDate")]
	[Parameter(ParameterSetName = "Weekly")]
	public DateTime? CrawlScheduleStartDateTime { get; set; }

	[Alias(new string[] { "duration" })]
	[Parameter(Mandatory = false, ParameterSetName = "Daily")]
	[Parameter(ParameterSetName = "MonthlyDate")]
	[Parameter(ParameterSetName = "Weekly")]
	public int? CrawlScheduleRepeatDuration { get; set; }

	[Alias(new string[] { "interval" })]
	[Parameter(Mandatory = false, ParameterSetName = "Daily")]
	[Parameter(ParameterSetName = "MonthlyDate")]
	[Parameter(ParameterSetName = "Weekly")]
	public int? CrawlScheduleRepeatInterval { get; set; }

	[Alias(new string[] { "every" })]
	[Parameter(Mandatory = false, ParameterSetName = "Daily")]
	[Parameter(ParameterSetName = "Weekly")]
	public int? CrawlScheduleRunEveryInterval { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "Weekly")]
	public DaysOfWeek? CrawlScheduleDaysOfWeek { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "MonthlyDate")]
	public int? CrawlScheduleDaysOfMonth { get; set; }

	[Alias(new string[] { "month" })]
	[Parameter(Mandatory = false, ParameterSetName = "MonthlyDate")]
	public MonthsOfYear? CrawlScheduleMonthsOfYear { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaxPageEnumerationDepth { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaxSiteEnumerationDepth { get; set; }

	[Parameter(Mandatory = false)]
	public SPServiceApplicationProxyGroupPipeBind BDCApplicationProxyGroup { get; set; }

	[Parameter(Mandatory = false)]
	public string[] LOBSystemSet { get; set; }

	[Parameter(Mandatory = false)]
	public string CustomProtocol { get; set; }

	[Parameter(Mandatory = false)]
	public bool? EnableContinuousCrawls { get; set; }

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		searchApp = base.DataObject.Parent.Parent.SearchApplication;
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
		if (BDCApplicationProxyGroup != null)
		{
			bdcServiceApplicationProxyGroup = BDCApplicationProxyGroup.Read();
			if ((SPPersistedObject)(object)bdcServiceApplicationProxyGroup == (SPPersistedObject)null)
			{
				string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3253), new object[1] { ((SPPersistedObject)BDCApplicationProxyGroup.Read()).Name });
				throw new ArgumentException(message);
			}
		}
		switch (((PSCmdlet)this).ParameterSetName)
		{
		case "Daily":
			scheduleFrequency = "daily";
			break;
		case "Weekly":
			scheduleFrequency = "weekly";
			break;
		case "MonthlyDate":
			scheduleFrequency = "monthly";
			break;
		case "RemoveSchedule":
			scheduleFrequency = "none";
			break;
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		ContentSource dataObject = base.DataObject;
		SharePointContentSource val = (SharePointContentSource)(object)((dataObject is SharePointContentSource) ? dataObject : null);
		if (val != null && EnableContinuousCrawls.HasValue)
		{
			val.EnableContinuousCrawls = EnableContinuousCrawls.Value;
		}
		if (!string.IsNullOrEmpty(Tag))
		{
			base.DataObject.Tag = Tag;
		}
		if (!string.IsNullOrEmpty(Name))
		{
			base.DataObject.Name = Name;
		}
		if (!string.IsNullOrEmpty(StartAddresses) && ((object)base.DataObject).GetType() == typeof(CustomConnectorContentSource))
		{
			if (string.IsNullOrEmpty(CustomProtocol))
			{
				throw new ArgumentNullException("CustomProtocol");
			}
			string text = SearchAdminUtils.GetStringProperty(searchApp, "ConnectorFramework_RegisteredProtocols");
			if (string.IsNullOrEmpty(text))
			{
				text = "";
			}
			if (!text.Contains(CustomProtocol))
			{
				throw new ArgumentOutOfRangeException("CustomProtocol");
			}
			string[] array = StartAddresses.Split(',');
			new List<Uri>();
			string[] array2 = array;
			foreach (string uriString in array2)
			{
				Uri uri = new Uri(uriString);
				if (string.Compare(uri.Scheme, CustomProtocol, StringComparison.OrdinalIgnoreCase) != 0)
				{
					string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3093), new object[1] { uri });
					throw new ArgumentException(message);
				}
			}
		}
		Type type = ((object)base.DataObject).GetType();
		if (!string.IsNullOrEmpty(StartAddresses) && type != typeof(ExchangePublicFolderContentSource))
		{
			string[] array3 = StartAddresses.Split(',');
			List<Uri> list = new List<Uri>();
			string[] array4 = array3;
			foreach (string uriString2 in array4)
			{
				list.Add(new Uri(uriString2));
			}
			if (base.DataObject.StartAddresses != null)
			{
				base.DataObject.StartAddresses.Set(list.ToArray());
			}
		}
		if (CrawlPriority.HasValue)
		{
			base.DataObject.CrawlPriority = CrawlPriority.Value;
		}
		if (HttpProtocol.HasValue)
		{
			base.DataObject.HttpProtocol = HttpProtocol.Value;
		}
		if (ScheduleType.HasValue)
		{
			Schedule val2 = DataUtility.CreateSchedule(searchApp, scheduleFrequency, CrawlScheduleStartDateTime, CrawlScheduleRepeatDuration, CrawlScheduleRepeatInterval, CrawlScheduleRunEveryInterval, CrawlScheduleDaysOfMonth, CrawlScheduleDaysOfWeek, null, CrawlScheduleMonthsOfYear);
			if (ScheduleType.Value == ContentSourceCrawlScheduleType.Full)
			{
				base.DataObject.FullCrawlSchedule = val2;
			}
			else
			{
				base.DataObject.IncrementalCrawlSchedule = val2;
			}
		}
		ContentSource dataObject2 = base.DataObject;
		WebContentSource val3 = (WebContentSource)(object)((dataObject2 is WebContentSource) ? dataObject2 : null);
		if (val3 != null)
		{
			if (MaxPageEnumerationDepth.HasValue)
			{
				val3.MaxPageEnumerationDepth = MaxPageEnumerationDepth.Value;
			}
			if (MaxSiteEnumerationDepth.HasValue)
			{
				val3.MaxSiteEnumerationDepth = MaxSiteEnumerationDepth.Value;
			}
		}
		ContentSource dataObject3 = base.DataObject;
		CustomContentSource val4 = (CustomContentSource)(object)((dataObject3 is CustomContentSource) ? dataObject3 : null);
		if (val4 != null)
		{
			if (MaxPageEnumerationDepth.HasValue)
			{
				val4.MaxPageEnumerationDepth = MaxPageEnumerationDepth.Value;
			}
			if (MaxSiteEnumerationDepth.HasValue)
			{
				val4.MaxSiteEnumerationDepth = MaxSiteEnumerationDepth.Value;
			}
		}
		ContentSource dataObject4 = base.DataObject;
		BusinessDataContentSource val5 = (BusinessDataContentSource)(object)((dataObject4 is BusinessDataContentSource) ? dataObject4 : null);
		if (val5 != null && (SPPersistedObject)(object)bdcServiceApplicationProxyGroup != (SPPersistedObject)null)
		{
			string text2 = ((SPPersistedObject)bdcServiceApplicationProxyGroup).Name;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "Default";
			}
			if (base.DataObject.StartAddresses != null)
			{
				base.DataObject.StartAddresses.Set(new Uri[0]);
			}
			if (LOBSystemSet != null)
			{
				for (int k = 0; k < LOBSystemSet.Length; k += 2)
				{
					if (k == LOBSystemSet.Length - 1)
					{
						string message2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3252), new object[1] { LOBSystemSet[k] });
						throw new ArgumentException(message2);
					}
					string text3 = LOBSystemSet[k];
					string text4 = LOBSystemSet[k + 1];
					Uri uri2 = BusinessDataContentSource.ConstructStartAddress(text2, Guid.Empty, text3, text4);
					if (((ContentSource)val5).StartAddresses != null)
					{
						((ContentSource)val5).StartAddresses.Add(uri2);
					}
				}
			}
			else
			{
				Uri uri3 = BusinessDataContentSource.ConstructStartAddress(text2, Guid.Empty);
				if (((ContentSource)val5).StartAddresses != null)
				{
					((ContentSource)val5).StartAddresses.Add(uri3);
				}
			}
		}
		ContentSource dataObject5 = base.DataObject;
		ExchangePublicFolderContentSource val6 = (ExchangePublicFolderContentSource)(object)((dataObject5 is ExchangePublicFolderContentSource) ? dataObject5 : null);
		if (val6 != null && !string.IsNullOrEmpty(StartAddresses))
		{
			string[] array5 = StartAddresses.Split(',');
			List<Uri> list2 = new List<Uri>();
			string[] array6 = array5;
			foreach (string text5 in array6)
			{
				string uriString3 = ExchangePublicFolderContentSource.ConstructExchangeStartAddress(text5);
				list2.Add(new Uri(uriString3));
			}
			if (base.DataObject.StartAddresses != null)
			{
				base.DataObject.StartAddresses.Set(list2.ToArray());
			}
		}
		ContentSource dataObject6 = base.DataObject;
		TopicPagesContentSource val7 = (TopicPagesContentSource)(object)((dataObject6 is TopicPagesContentSource) ? dataObject6 : null);
		if (val7 != null && !string.IsNullOrEmpty(StartAddresses))
		{
			string[] array7 = StartAddresses.Split(',');
			List<Uri> list3 = new List<Uri>();
			string[] array2 = array7;
			foreach (string text6 in array2)
			{
				string empty = string.Empty;
				try
				{
					empty = TopicPagesContentSource.ConstructTopicPagesStartAddress(text6);
					list3.Add(new Uri(empty));
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
			if (base.DataObject.StartAddresses != null && list3.Count != 0)
			{
				((ContentSource)val7).StartAddresses.Set(list3.ToArray());
			}
		}
		base.DataObject.Update();
	}
}
