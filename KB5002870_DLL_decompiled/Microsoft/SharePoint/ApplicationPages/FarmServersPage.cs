using System;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class FarmServersPage : OperationsPage
{
	protected Label LabelMoreUpgradeInformation;

	private static string s_strConfigurationDatabaseName;

	private static string s_strConfigurationDatabaseServer;

	protected string ConfigurationDatabaseVersionString
	{
		get
		{
			try
			{
				Version version = SPDatabaseSequence.GetVersion((SPDatabase)null, SPConstant.BuildVersionId, (Version)null, ((SPDatabase)((SPPersistedObject)SPFarm.Local).ConfigurationDatabase).SqlSession, (SPDatabaseSequence)null);
				if (version == null)
				{
					return string.Empty;
				}
				return version.ToString();
			}
			catch
			{
				return string.Empty;
			}
		}
	}

	protected static string ConfigurationDatabaseName
	{
		get
		{
			if (s_strConfigurationDatabaseName == null)
			{
				string name = ((SPPersistedObject)SPConfigurationDatabase.Local).Name;
				Interlocked.CompareExchange(ref s_strConfigurationDatabaseName, name, null);
			}
			return s_strConfigurationDatabaseName;
		}
	}

	protected static string ConfigurationDatabaseServer
	{
		get
		{
			if (s_strConfigurationDatabaseServer == null)
			{
				string normalizedDataSource = ((SPDatabase)SPConfigurationDatabase.Local).NormalizedDataSource;
				Interlocked.CompareExchange(ref s_strConfigurationDatabaseServer, normalizedDataSource, null);
			}
			return s_strConfigurationDatabaseServer;
		}
	}

	internal static Control FindControl(Control parent, string controlID)
	{
		if (parent.ID == controlID)
		{
			return parent;
		}
		foreach (Control control3 in parent.Controls)
		{
			if (control3.ID == controlID)
			{
				return control3;
			}
			Control control2 = FindControl(control3, controlID);
			if (control2 != null)
			{
				return control2;
			}
		}
		return null;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		Control control = FindControl(Page, "TopologyDS");
		AdministrationDataSourceControl administrationDataSourceControl = control as AdministrationDataSourceControl;
		TopologyDataSourceView topologyDataSourceView = administrationDataSourceControl.View as TopologyDataSourceView;
		LabelMoreUpgradeInformation.Visible = topologyDataSourceView.UpdateAvailableOrRequired;
		base.Render(writer);
	}
}
