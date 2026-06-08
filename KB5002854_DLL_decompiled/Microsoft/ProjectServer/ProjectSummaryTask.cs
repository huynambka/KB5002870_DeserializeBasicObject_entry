using System;
using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "468C000B-BE49-4D3B-90ED-82E73748A590", ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", SampleUrl = "{apiroot}/ProjectServer/Projects/ProjectSummaryTask")]
public class ProjectSummaryTask : Task
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects/ProjectSummaryTask";

	private Project _projectEntity;

	private Lazy<Uri> _urlPath;

	public new Uri UrlPath => _urlPath.Value;

	[ClientCallableProperty]
	public string Name => base.NameImpl;

	[ClientCallableProperty]
	public DateTime Start => base.StartImpl;

	[ClientCallableProperty]
	public DateTime Finish => base.FinishImpl;

	[ClientCallableProperty]
	public double Cost => base.CostImpl;

	[ClientCallableProperty]
	public string Duration => base.DurationImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DurationTimeSpan => base.DurationTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DurationMilliseconds => base.DurationMillisecondsImpl;

	[ClientCallableProperty]
	public int Priority => base.PriorityImpl;

	[ClientCallableProperty]
	public int PercentComplete => base.PercentCompleteImpl;

	[ClientCallableProperty]
	public string StartText => base.StartDateFreeForm;

	[ClientCallableProperty]
	public string FinishText => base.FinishDateFreeForm;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualWorkTimeSpan => base.ActualWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualWorkMilliseconds => base.ActualWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string ActualWork => base.ActualWorkImpl;

	[ClientCallableProperty]
	public double ActualCost => base.ActualCostImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BudgetWorkTimeSpan => base.BudgetWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BudgetWorkMilliseconds => base.BudgetWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string BudgetWork => base.BudgetWorkImpl;

	[ClientCallableProperty]
	public string Work => base.WorkImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan => base.WorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkMilliseconds => base.WorkMillisecondsImpl;

	internal ProjectSummaryTask(Project projectEntity)
	{
		ProjectSummaryTask projectSummaryTask = this;
		_projectEntity = projectEntity;
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/ProjectSummaryTask", new object[1] { _projectEntity.UrlPath }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_customFieldsProvider = new Lazy<TaskCustomFieldProvider>(() => new TaskCustomFieldProvider(projectSummaryTask.ClientId, projectSummaryTask.Collection.ProjectEntity.Id, projectSummaryTask.ProjectData, projectEntity is DraftProject));
	}
}
