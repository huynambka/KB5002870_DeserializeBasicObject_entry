using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.UI.Resources;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ChartAdminPageBase : LayoutsPageBase
{
	[Flags]
	private enum workingSetState
	{
		Noop = 0,
		Dirty = 1,
		Committed = 2
	}

	private const string stateKeyQueryStringName = "csk";

	private const string customSessionStateParam = "csk=";

	private const string UserIdentityKeyName = "UserIdentity";

	private Hashtable workingSet;

	private int sessionStateExpirationDuration = 5;

	private workingSetState CurrentWorkingSetState;

	private string customSessionStateKey;

	private static readonly Type[] expectedTypes = new Type[14]
	{
		typeof(ChartDataBinding),
		typeof(ChartDataBindingCollection),
		typeof(ChartImageType),
		typeof(ChartWebPart),
		typeof(DataSourceBdc),
		typeof(DataSourceExcelService),
		typeof(DataSourceWebList),
		typeof(DataSourceWebPartTable),
		typeof(Dictionary<string, string>),
		typeof(string),
		typeof(SeriesDataBinding),
		typeof(SeriesDataBindingCollection),
		typeof(MemoryStream),
		typeof(Microsoft.Office.Server.WebControls.Chart)
	};

	protected override bool AllowAnonymousAccess => true;

	public string CustomSessionStateKey
	{
		get
		{
			return customSessionStateKey;
		}
		set
		{
			customSessionStateKey = value;
		}
	}

	private Hashtable currentWorkingSet
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected O, but got Unknown
			if (workingSet == null)
			{
				if (!string.IsNullOrEmpty(CustomSessionStateKey))
				{
					byte[] buffer = CustomSessionState.FetchBinaryData(CustomSessionStateKey);
					using (MemoryStream serializationStream = new MemoryStream(buffer))
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<Hashtable>("DeserializeHashtableForChartAdminPageBase", expectedTypes);
						binaryFormatter.SurrogateSelector = (ISurrogateSelector)new DataSetSurrogateSelector(XmlValidator.Default);
						workingSet = (Hashtable)binaryFormatter.Deserialize(serializationStream);
					}
					buffer = null;
					if (workingSet == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Global.ChartAdminBasePageErr_WorkingSetNullForTheKey, new object[1] { CustomSessionStateKey }));
					}
					ensureWorkingSetBelongToUser();
				}
				else
				{
					workingSet = new Hashtable();
					workingSet.Add("UserIdentity", ChartDataBindingHelper.GetCurrentUserCredentials());
				}
			}
			return workingSet;
		}
	}

	public ChartAdminPageBase()
	{
		((Page)this).PreRenderComplete += preRenderCompleteHandler;
	}

	protected virtual void preRenderCompleteHandler(object sender, EventArgs e)
	{
		if (CurrentWorkingSetState == workingSetState.Dirty)
		{
			CommitCurrentWorkingSet();
		}
		if (((Control)(object)this).EnableViewState)
		{
			((Control)(object)this).ViewState["csk"] = CustomSessionStateKey;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		if (((Page)this).IsCallback && CurrentWorkingSetState == workingSetState.Dirty)
		{
			CommitCurrentWorkingSet();
		}
		((Control)this).OnUnload(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		CustomSessionStateKey = HttpContext.Current.Request["csk"];
		if (string.IsNullOrEmpty(CustomSessionStateKey) && ((Control)(object)this).ViewState["csk"] != null)
		{
			CustomSessionStateKey = ((Control)(object)this).ViewState["csk"].ToString();
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	public void SaveInCurrentWorkingSet(string key, object dataToStore)
	{
		if (CurrentWorkingSetState == workingSetState.Committed)
		{
			throw new InvalidOperationException(Global.ChartAdminBasePageErr_WorkingSetCannotBeSavedIfCommitted);
		}
		if (currentWorkingSet.ContainsKey(key))
		{
			currentWorkingSet[key] = dataToStore;
		}
		else
		{
			currentWorkingSet.Add(key, dataToStore);
		}
		CurrentWorkingSetState = workingSetState.Dirty;
	}

	public object FetchFromCurrentWorkingSet(string key)
	{
		if (currentWorkingSet.ContainsKey(key))
		{
			return currentWorkingSet[key];
		}
		return null;
	}

	public string CommitCurrentWorkingSet()
	{
		if (CurrentWorkingSetState == workingSetState.Committed)
		{
			throw new InvalidOperationException(Global.ChartAdminBasePageErr_WorkingSetCannotBeReCommitted);
		}
		if (CurrentWorkingSetState == workingSetState.Noop)
		{
			throw new InvalidOperationException(Global.ChartAdminBasePageErr_WorkingSetCannotBeCommittedIfNoop);
		}
		IFormatter formatter = new BinaryFormatter();
		byte[] serializedData = null;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			formatter.Serialize(memoryStream, currentWorkingSet);
			serializedData = memoryStream.ToArray();
		}
		if (string.IsNullOrEmpty(CustomSessionStateKey))
		{
			CustomSessionStateKey = CustomSessionState.StoreData(serializedData, sessionStateExpirationDuration);
		}
		else
		{
			CustomSessionState.UpdateData(CustomSessionStateKey, serializedData, sessionStateExpirationDuration);
		}
		CurrentWorkingSetState = workingSetState.Committed;
		return CustomSessionStateKey;
	}

	public void CommitCurrentworkingSetAndRedirect(string urlToRedirect)
	{
		string text = CommitCurrentWorkingSet();
		CurrentWorkingSetState = workingSetState.Committed;
		SPUtility.Redirect(urlToRedirect, (SPRedirectFlags)5, HttpContext.Current, "csk=" + text);
	}

	private void ensureWorkingSetBelongToUser()
	{
		if (workingSet == null)
		{
			throw new InvalidOperationException(Global.ChartAdminBasePageErr_WorkingSetIsNull);
		}
		if (!workingSet.Contains("UserIdentity"))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Global.ChartAdminBasePageErr_KeyNotFoundInWorkingSet, new object[1] { "UserIdentity" }));
		}
		if (string.Compare(workingSet["UserIdentity"].ToString(), ChartDataBindingHelper.GetCurrentUserCredentials(), StringComparison.OrdinalIgnoreCase) != 0)
		{
			throw new InvalidOperationException(Global.ChartAdminBasePageErr_WorkingSetDoesNotBelongToUser);
		}
	}
}
