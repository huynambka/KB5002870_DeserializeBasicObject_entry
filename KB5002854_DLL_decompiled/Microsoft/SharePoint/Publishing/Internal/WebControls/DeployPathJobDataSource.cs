using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DeployPathJobDataSource : DataSourceControl
{
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal enum Column
	{
		IsJob,
		TypeText,
		PathName,
		Name,
		IsPathEnabled,
		NextStartTime,
		MostRecentStartTime,
		MostRecentRunStatusText,
		MostRecentRunStatus,
		CreatedBy,
		EditUrl,
		Id,
		PostBack,
		HistoryUrl,
		Hidden,
		ReportId,
		CreateJobUrl,
		JobImageUrl
	}

	internal static class JobTypeImagePaths
	{
		public const string PathDisabled = "/_layouts/images/deploypathdisabled.gif";

		public const string Path = "/_layouts/images/deploypath.gif";

		public const string OneTimeDisabled = "/_layouts/images/onetimejobdisabled.gif";

		public const string OneTime = "/_layouts/images/onetimejob.gif";

		public const string RecurringDisabled = "/_layouts/images/recurjobdisabled.gif";

		public const string Recurring = "/_layouts/images/recurjob.gif";

		public const string QuickDeployDisabled = "/_layouts/images/qdjobdisabled.gif";

		public const string QuickDeploy = "/_layouts/images/qdjob.gif";
	}

	internal static class RowType
	{
		public const string Path = "0";

		public const string Job = "1";
	}

	internal static class PathEnabledState
	{
		public const string Enabled = "1";

		public const string Disabled = "0";
	}

	private const string DefaultViewName = "DefaultView";

	private const string DefaultTableName = "DefaultTable";

	internal const string JobLastStatusFormatString = "<a style=\"Color: {0};font-weight: bold;\" href=\"{1}\" alt=\"{2}\" title=\"{3}\">{4}</a>";

	private DeployPathJobDataSourceView associatedView;

	private ICollection viewNames = new string[1] { "DefaultView" };

	private DataSet dataSet;

	private ParameterCollection filterParameters;

	private bool filterHasChanged;

	public ParameterCollection FilterParameters
	{
		get
		{
			if (filterParameters == null)
			{
				filterParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)filterParameters).TrackViewState();
				}
			}
			return filterParameters;
		}
	}

	public string FilterExpression
	{
		get
		{
			object obj = ViewState["FilterExpression"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
	}

	[DefaultValue(null)]
	public ParameterCollection SelectParameters => GetView().SelectParameters;

	public DataTable this[string tableName]
	{
		get
		{
			if (dataSet.Tables[tableName] == null || tableName != "DefaultTable")
			{
				throw new ArgumentOutOfRangeException("tableName");
			}
			return dataSet.Tables[tableName];
		}
	}

	public string PopulateDataSet()
	{
		dataSet = null;
		ULS.SendWatsonOnExceptionTag(946304889u, ULSCat.msoulscat_CMS_ContentPropagation, null, fRethrowException: false, delegate
		{
			DeployContainerData deployContainerData = new DeployContainerData("DefaultTable", Page, FindControl("DeployPostBackHandler"));
			dataSet = new DataSet();
			dataSet.Locale = Thread.CurrentThread.CurrentCulture;
			deployContainerData.Fill(dataSet);
		}, null, null);
		return "DefaultTable";
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.LoadComplete += LoadCompleteEventHandler;
	}

	protected override DataSourceView GetView(string viewName)
	{
		if (viewName == null || (viewName.Length != 0 && viewName != "DefaultView"))
		{
			throw new ArgumentException(Resources.GetString("CDManageUIInvalidViewName"), "viewName");
		}
		return GetView();
	}

	protected override ICollection GetViewNames()
	{
		return viewNames;
	}

	protected override void LoadViewState(object savedState)
	{
		object[] array = (object[])savedState;
		if (savedState == null)
		{
			base.LoadViewState(null);
			return;
		}
		base.LoadViewState(array[0]);
		if (array[1] != null)
		{
			((IStateManager)GetView()).LoadViewState(array[1]);
		}
		if (array[2] != null)
		{
			((IStateManager)FilterParameters).LoadViewState(array[2]);
		}
		if (array[3] != null)
		{
			((IStateManager)SelectParameters).LoadViewState(array[3]);
		}
	}

	protected override void TrackViewState()
	{
		base.TrackViewState();
		if (associatedView != null)
		{
			((IStateManager)associatedView).TrackViewState();
		}
		if (FilterParameters != null)
		{
			((IStateManager)FilterParameters).TrackViewState();
		}
		if (SelectParameters != null)
		{
			((IStateManager)SelectParameters).TrackViewState();
		}
	}

	protected override object SaveViewState()
	{
		object[] array = new object[4]
		{
			base.SaveViewState(),
			null,
			null,
			null
		};
		if (associatedView != null)
		{
			array[1] = ((IStateManager)associatedView).SaveViewState();
		}
		if (FilterParameters != null)
		{
			array[2] = ((IStateManager)FilterParameters).SaveViewState();
		}
		if (SelectParameters != null)
		{
			array[3] = ((IStateManager)SelectParameters).SaveViewState();
		}
		if (array[0] == null && array[1] == null && array[2] == null && array[3] == null)
		{
			return null;
		}
		return array;
	}

	private DeployPathJobDataSourceView GetView()
	{
		if (associatedView == null)
		{
			associatedView = new DeployPathJobDataSourceView(this, "DefaultView", Context);
		}
		return associatedView;
	}

	private void LoadCompleteEventHandler(object sender, EventArgs e)
	{
		if (filterHasChanged)
		{
			ULS.SendTraceTag(828859762u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeployDataSource.LoadCompleteEvent - FilterExpression changed '{0}'", FilterExpression);
			RaiseDataSourceChangedEvent(EventArgs.Empty);
		}
		else
		{
			SelectParameters.UpdateValues(Context, this);
		}
	}
}
