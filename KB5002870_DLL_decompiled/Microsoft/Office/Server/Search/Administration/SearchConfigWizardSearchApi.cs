using System;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Search.Administration.MSSITLB;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class SearchConfigWizardSearchApi : SearchApi
{
	internal const string IsInSearchConfigWizardHttpContext = "IsInSearchConfigWizardHttpContext";

	private static bool isInUnitTest;

	private static bool inUnitTestSearchConfigWizardMode;

	private SearchConfigWizard searchConfigWizard;

	private static bool IsUnitTestInSearchConfigWizardHttpContext
	{
		get
		{
			return inUnitTestSearchConfigWizardMode;
		}
		set
		{
			inUnitTestSearchConfigWizardMode = value;
		}
	}

	private static bool IsInUnitTest
	{
		get
		{
			return isInUnitTest;
		}
		set
		{
			isInUnitTest = value;
		}
	}

	internal static bool InSearchConfigWizardHttpContext
	{
		get
		{
			bool result = false;
			if (HttpContext.Current != null)
			{
				result = HttpContext.Current.Items.Contains("IsInSearchConfigWizardHttpContext");
			}
			return result;
		}
		set
		{
			if (value)
			{
				if (!HttpContext.Current.Items.Contains("IsInSearchConfigWizardHttpContext"))
				{
					HttpContext.Current.Items.Add("IsInSearchConfigWizardHttpContext", string.Empty);
				}
			}
			else if (HttpContext.Current.Items.Contains("IsInSearchConfigWizardHttpContext"))
			{
				HttpContext.Current.Items.Remove("IsInSearchConfigWizardHttpContext");
			}
		}
	}

	internal Guid SearchAppGuid
	{
		get
		{
			if ((SPPersistedObject)(object)base.Application == (SPPersistedObject)null)
			{
				return Guid.Empty;
			}
			return ((SPPersistedObject)base.Application).Id;
		}
	}

	internal SearchConfigWizard SearchConfigWizardOM
	{
		get
		{
			if (searchConfigWizard == null)
			{
				Interlocked.CompareExchange(ref searchConfigWizard, new SearchConfigWizard(SearchAppGuid), null);
			}
			return searchConfigWizard;
		}
	}

	internal override int Version
	{
		get
		{
			if (base.IsReady)
			{
				return base.Version;
			}
			return -1;
		}
	}

	private SearchConfigWizardSearchApi(SPServer server)
		: base(server)
	{
	}

	private SearchConfigWizardSearchApi(SPServer server, SearchServiceApplication application)
		: base(server, application)
	{
	}

	private SearchConfigWizardSearchApi(SearchServiceApplication application)
		: base(application)
	{
	}

	private SearchConfigWizardSearchApi(string applicationName)
		: base(applicationName)
	{
	}

	private SearchConfigWizardSearchApi(string applicationName, string databaseConnectionString)
		: base(applicationName, databaseConnectionString)
	{
	}

	private SearchConfigWizardSearchApi(string applicationName, string databaseConnectionString, bool native)
		: base(applicationName, databaseConnectionString, native)
	{
	}

	internal static SearchConfigWizardSearchApi CreateSearchConfigWizardSearchApi(SPServer server)
	{
		return new SearchConfigWizardSearchApi(server);
	}

	internal static SearchConfigWizardSearchApi CreateSearchConfigWizardSearchApi(SPServer server, SearchServiceApplication application)
	{
		return new SearchConfigWizardSearchApi(server, application);
	}

	internal static SearchConfigWizardSearchApi CreateSearchConfigWizardSearchApi(SearchServiceApplication application)
	{
		return new SearchConfigWizardSearchApi(application);
	}

	internal static SearchConfigWizardSearchApi CreateSearchConfigWizardSearchApi(string applicationName)
	{
		return new SearchConfigWizardSearchApi(applicationName);
	}

	internal static SearchConfigWizardSearchApi CreateSearchConfigWizardSearchApi(string applicationName, string databaseConnectionString)
	{
		return new SearchConfigWizardSearchApi(applicationName, databaseConnectionString);
	}

	internal static SearchConfigWizardSearchApi CreateSearchConfigWizardSearchApi(string applicationName, string databaseConnectionString, bool native)
	{
		return new SearchConfigWizardSearchApi(applicationName, databaseConnectionString, native);
	}

	internal override void CleanSiteAndPathRule(Uri uriToRemove)
	{
	}

	internal override void AddSiteAndPathRule(Uri uriToAdd)
	{
	}

	internal override int IncrementVersion(int versionIn)
	{
		return versionIn;
	}

	internal override ISiteRestriction GetISiteRestriction(string hostAddr)
	{
		if (base.IsReady)
		{
			return base.GetISiteRestriction(hostAddr);
		}
		return null;
	}

	internal override TriggerUpdate ValidateScheduleTrigger(int versionIn, byte[] trigger)
	{
		if (base.IsReady)
		{
			return base.ValidateScheduleTrigger(versionIn, trigger);
		}
		return TaskScheduler.GetTriggerUpdate(trigger, SearchAppGuid.ToString());
	}
}
