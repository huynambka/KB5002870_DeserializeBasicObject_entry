using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Most of the functionality in this class is available in SPFarm or SPWebService.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPGlobalConfig
{
	internal const string TAG_Exclusion = "exclusion";

	internal const string TAG_Exclusions = "exclusions";

	internal const string TAG_Filter = "filter";

	internal const string TAG_Inclusion = "inclusion";

	internal const string TAG_Inclusions = "inclusions";

	private static Guid s_ClusterGuid = new Guid(347081780, 16137, 17439, 175, 93, 107, 190, 58, 181, 230, 48);

	private SPPropertyBag m_Properties;

	private SPWebServerCollection m_WebServers;

	private SPGlobalAdmin m_GlobalAdmin;

	public static Guid ClusterGuid => s_ClusterGuid;

	public SPGlobalAdmin GlobalAdmin => m_GlobalAdmin;

	public string AdminGroup
	{
		get
		{
			return string.Empty;
		}
		set
		{
			SPFarm.Local.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.UpdateUsers, new string[1] { value }, null, out var _);
		}
	}

	[Obsolete("FullTextSearchEnabled is no longer supported; Use the Status property of the WSS Search Service (SPSearchService) object instead.", false)]
	public bool FullTextSearchEnabled
	{
		get
		{
			SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)SPFarm.Local.Services).GetValue<SPSearchService>("SPSearch4");
			if (value == null)
			{
				return false;
			}
			return value.Status == SPObjectStatus.Online;
		}
		set
		{
		}
	}

	[Obsolete("FullTextSearchSupported is no longer supported; It always returns true.", false)]
	public bool FullTextSearchSupported => true;

	public SPPropertyBag Properties
	{
		get
		{
			if (m_Properties == null)
			{
				m_Properties = new SPClusterPropertyBagger(SPAdministrationWebApplication.Local).PropertyBag;
			}
			return m_Properties;
		}
	}

	public StringCollection BlockedFileTypes
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			foreach (string blockedFileExtension in SPAdministrationWebApplication.Local.BlockedFileExtensions)
			{
				stringCollection.Add(blockedFileExtension);
			}
			return stringCollection;
		}
		set
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			Collection<string> blockedFileExtensions = local.BlockedFileExtensions;
			blockedFileExtensions.Clear();
			StringEnumerator enumerator = value.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					blockedFileExtensions.Add(current);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			local.Update();
		}
	}

	public SPWebServerCollection WebServers
	{
		get
		{
			if (m_WebServers == null)
			{
				return m_WebServers = new SPWebServerCollection();
			}
			return m_WebServers;
		}
	}

	public SPQuotaTemplateCollection QuotaTemplates => SPFarm.Local.Services.GetValue<SPWebService>().QuotaTemplates;

	internal SPGlobalConfig()
	{
	}

	internal SPGlobalConfig(SPGlobalAdmin globalAdmin)
	{
		m_GlobalAdmin = globalAdmin;
	}
}
