using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPScenarioContext
{
	private string m_ScenarioId;

	private string m_CurrentStateKey;

	private Dictionary<string, SPScenarioState> m_ScenarioStates;

	private Dictionary<string, object> m_PropertyBag;

	private string m_ScenarioTitle;

	private string m_ScenarioDescription;

	private List<string> m_SectionTitles;

	private bool m_Stateless;

	public string ScenarioTitle => m_ScenarioTitle;

	public string ScenarioDescription => m_ScenarioDescription;

	public bool IsEndState => CurrentState.IsEndState;

	internal Dictionary<string, SPScenarioState> ScenarioStates => m_ScenarioStates;

	internal List<string> SectionTitles => m_SectionTitles;

	internal string SectionTitle => CurrentState.SectionTitle;

	internal string ScenarioId => m_ScenarioId;

	private SPScenarioState CurrentState => m_ScenarioStates[m_CurrentStateKey];

	private Dictionary<string, object> PropertyBag => m_PropertyBag;

	private string CurrentStateKey
	{
		set
		{
			m_CurrentStateKey = value;
			if (!string.IsNullOrEmpty(m_CurrentStateKey))
			{
				m_CurrentStateKey = m_CurrentStateKey.ToLowerInvariant();
			}
		}
	}

	private bool Stateless => m_Stateless;

	internal SPScenarioContext(string scenarioId, string scenarioTitle, string scenarioDescription, bool stateless)
	{
		m_ScenarioId = scenarioId;
		m_ScenarioTitle = scenarioTitle;
		m_ScenarioDescription = scenarioDescription;
		m_ScenarioStates = new Dictionary<string, SPScenarioState>();
		m_SectionTitles = new List<string>();
		m_PropertyBag = new Dictionary<string, object>();
		m_Stateless = stateless;
	}

	public static SPScenarioContext GetContext(Page page, CultureInfo culture)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		if (culture == null)
		{
			throw new ArgumentNullException("culture");
		}
		if (culture.Equals(CultureInfo.InvariantCulture))
		{
			throw new ArgumentException();
		}
		string value = SPRequestParameterUtility.GetValue<string>(page.Request, "scenarioId");
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		value = SPHttpUtility.UrlKeyValueDecode(value);
		SPScenarioContext sPScenarioContext = page.Session[value] as SPScenarioContext;
		if (sPScenarioContext == null)
		{
			sPScenarioContext = SPScenarioXmlConfigurationManager.InitializeScenarioContext(value, culture);
			if (sPScenarioContext != null)
			{
				if (sPScenarioContext.CurrentState.IsValid(page))
				{
					if (page.Session[value] == null)
					{
						page.Session[value] = sPScenarioContext;
					}
					else
					{
						sPScenarioContext = page.Session[value] as SPScenarioContext;
					}
				}
				else
				{
					bool flag = false;
					if (sPScenarioContext.Stateless)
					{
						if (!sPScenarioContext.AutoCorrectInternalState(page))
						{
							sPScenarioContext.TearDownSessionContext(page);
						}
						else
						{
							flag = true;
						}
					}
					if (!flag)
					{
						throw new SPException(SPResource.GetString("ScenarioSessionStateExpired"));
					}
				}
			}
		}
		else if (!sPScenarioContext.CurrentState.IsValid(page) && !sPScenarioContext.AutoCorrectInternalState(page))
		{
			sPScenarioContext.TearDownSessionContext(page);
			throw new SPException(SPResource.GetString("ScenarioSessionStateExpired"));
		}
		return sPScenarioContext;
	}

	public string TransitionToNextPage(bool redirect)
	{
		return CurrentState.ChangeState(redirect, cancel: false);
	}

	public string TransitionToCancelPage(bool redirect)
	{
		return CurrentState.ChangeState(redirect, cancel: true);
	}

	public void PersistDataToSessionState(string key, object value)
	{
		if (Stateless)
		{
			throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario"));
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		PropertyBag[key] = value;
	}

	public object RetrieveDataFromSessionState(string key)
	{
		if (Stateless)
		{
			throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario"));
		}
		return PropertyBag[key];
	}

	public bool SessionStateContainsData(string key)
	{
		if (Stateless)
		{
			throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario"));
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		return PropertyBag.ContainsKey(key);
	}

	public void ClearDataFromSessionState()
	{
		if (Stateless)
		{
			throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario"));
		}
		PropertyBag.Clear();
	}

	internal void ChangeState(string stateKey)
	{
		if (!StateExistsInScenario(stateKey))
		{
			throw new InvalidOperationException();
		}
		CurrentStateKey = stateKey;
		ULS.SendTraceTag(1920625529u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Scenario {0}: Successfully changed state to url '{1}'", ScenarioId, stateKey);
	}

	internal void TearDownSessionContext(Page page)
	{
		PropertyBag.Clear();
		page.Session[ScenarioId] = null;
	}

	internal bool AutoCorrectInternalState(Page page)
	{
		string normalizedUrlValue = SPScenarioState.GetNormalizedUrlValue(page.Request.Url.LocalPath);
		if (StateExistsInScenario(normalizedUrlValue))
		{
			SPScenarioState sPScenarioState = ScenarioStates[normalizedUrlValue];
			if (Stateless || sPScenarioState.Visited)
			{
				ULS.SendTraceTag(1920625530u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Correcting state of scenario to '{0}'", normalizedUrlValue);
				sPScenarioState.CurrentPage = page;
				ChangeState(normalizedUrlValue);
				return true;
			}
			ULS.SendTraceTag(1920625761u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot set current state of scenario to '{0}' since the page hasn't been visited before", normalizedUrlValue);
		}
		else
		{
			ULS.SendTraceTag(1920625762u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot set current state of scenario to '{0}' since the page doesn't exist in the scenario xml", normalizedUrlValue);
		}
		return false;
	}

	internal bool StateExistsInScenario(string pageUrl)
	{
		pageUrl = pageUrl.ToLowerInvariant();
		if (ScenarioStates.ContainsKey(pageUrl))
		{
			return true;
		}
		return false;
	}
}
