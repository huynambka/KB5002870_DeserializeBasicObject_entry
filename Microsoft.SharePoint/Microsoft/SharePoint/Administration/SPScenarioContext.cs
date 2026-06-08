using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B1 RID: 2481
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPScenarioContext
	{
		// Token: 0x17001D1C RID: 7452
		// (get) Token: 0x06006676 RID: 26230 RVA: 0x003045C9 File Offset: 0x003027C9
		public string ScenarioTitle
		{
			get
			{
				return this.m_ScenarioTitle;
			}
		}

		// Token: 0x17001D1D RID: 7453
		// (get) Token: 0x06006677 RID: 26231 RVA: 0x003045D1 File Offset: 0x003027D1
		public string ScenarioDescription
		{
			get
			{
				return this.m_ScenarioDescription;
			}
		}

		// Token: 0x17001D1E RID: 7454
		// (get) Token: 0x06006678 RID: 26232 RVA: 0x003045D9 File Offset: 0x003027D9
		public bool IsEndState
		{
			get
			{
				return this.CurrentState.IsEndState;
			}
		}

		// Token: 0x17001D1F RID: 7455
		// (get) Token: 0x06006679 RID: 26233 RVA: 0x003045E6 File Offset: 0x003027E6
		internal Dictionary<string, SPScenarioState> ScenarioStates
		{
			get
			{
				return this.m_ScenarioStates;
			}
		}

		// Token: 0x17001D20 RID: 7456
		// (get) Token: 0x0600667A RID: 26234 RVA: 0x003045EE File Offset: 0x003027EE
		internal List<string> SectionTitles
		{
			get
			{
				return this.m_SectionTitles;
			}
		}

		// Token: 0x17001D21 RID: 7457
		// (get) Token: 0x0600667B RID: 26235 RVA: 0x003045F6 File Offset: 0x003027F6
		internal string SectionTitle
		{
			get
			{
				return this.CurrentState.SectionTitle;
			}
		}

		// Token: 0x17001D22 RID: 7458
		// (get) Token: 0x0600667C RID: 26236 RVA: 0x00304603 File Offset: 0x00302803
		internal string ScenarioId
		{
			get
			{
				return this.m_ScenarioId;
			}
		}

		// Token: 0x17001D23 RID: 7459
		// (get) Token: 0x0600667D RID: 26237 RVA: 0x0030460B File Offset: 0x0030280B
		private SPScenarioState CurrentState
		{
			get
			{
				return this.m_ScenarioStates[this.m_CurrentStateKey];
			}
		}

		// Token: 0x17001D24 RID: 7460
		// (get) Token: 0x0600667E RID: 26238 RVA: 0x0030461E File Offset: 0x0030281E
		private Dictionary<string, object> PropertyBag
		{
			get
			{
				return this.m_PropertyBag;
			}
		}

		// Token: 0x17001D25 RID: 7461
		// (set) Token: 0x0600667F RID: 26239 RVA: 0x00304626 File Offset: 0x00302826
		private string CurrentStateKey
		{
			set
			{
				this.m_CurrentStateKey = value;
				if (!string.IsNullOrEmpty(this.m_CurrentStateKey))
				{
					this.m_CurrentStateKey = this.m_CurrentStateKey.ToLowerInvariant();
				}
			}
		}

		// Token: 0x17001D26 RID: 7462
		// (get) Token: 0x06006680 RID: 26240 RVA: 0x0030464D File Offset: 0x0030284D
		private bool Stateless
		{
			get
			{
				return this.m_Stateless;
			}
		}

		// Token: 0x06006681 RID: 26241 RVA: 0x00304658 File Offset: 0x00302858
		internal SPScenarioContext(string scenarioId, string scenarioTitle, string scenarioDescription, bool stateless)
		{
			this.m_ScenarioId = scenarioId;
			this.m_ScenarioTitle = scenarioTitle;
			this.m_ScenarioDescription = scenarioDescription;
			this.m_ScenarioStates = new Dictionary<string, SPScenarioState>();
			this.m_SectionTitles = new List<string>();
			this.m_PropertyBag = new Dictionary<string, object>();
			this.m_Stateless = stateless;
		}

		// Token: 0x06006682 RID: 26242 RVA: 0x003046AC File Offset: 0x003028AC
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
			string text = SPRequestParameterUtility.GetValue<string>(page.Request, "scenarioId");
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			text = SPHttpUtility.UrlKeyValueDecode(text);
			SPScenarioContext spscenarioContext = page.Session[text] as SPScenarioContext;
			if (spscenarioContext == null)
			{
				spscenarioContext = SPScenarioXmlConfigurationManager.InitializeScenarioContext(text, culture);
				if (spscenarioContext != null)
				{
					if (spscenarioContext.CurrentState.IsValid(page))
					{
						if (page.Session[text] == null)
						{
							page.Session[text] = spscenarioContext;
						}
						else
						{
							spscenarioContext = page.Session[text] as SPScenarioContext;
						}
					}
					else
					{
						bool flag = false;
						if (spscenarioContext.Stateless)
						{
							if (!spscenarioContext.AutoCorrectInternalState(page))
							{
								spscenarioContext.TearDownSessionContext(page);
							}
							else
							{
								flag = true;
							}
						}
						if (!flag)
						{
							throw new SPException(SPResource.GetString("ScenarioSessionStateExpired", new object[0]));
						}
					}
				}
			}
			else if (!spscenarioContext.CurrentState.IsValid(page) && !spscenarioContext.AutoCorrectInternalState(page))
			{
				spscenarioContext.TearDownSessionContext(page);
				throw new SPException(SPResource.GetString("ScenarioSessionStateExpired", new object[0]));
			}
			return spscenarioContext;
		}

		// Token: 0x06006683 RID: 26243 RVA: 0x003047E4 File Offset: 0x003029E4
		public string TransitionToNextPage(bool redirect)
		{
			return this.CurrentState.ChangeState(redirect, false);
		}

		// Token: 0x06006684 RID: 26244 RVA: 0x003047F3 File Offset: 0x003029F3
		public string TransitionToCancelPage(bool redirect)
		{
			return this.CurrentState.ChangeState(redirect, true);
		}

		// Token: 0x06006685 RID: 26245 RVA: 0x00304802 File Offset: 0x00302A02
		public void PersistDataToSessionState(string key, object value)
		{
			if (this.Stateless)
			{
				throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario", new object[0]));
			}
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			this.PropertyBag[key] = value;
		}

		// Token: 0x06006686 RID: 26246 RVA: 0x00304842 File Offset: 0x00302A42
		public object RetrieveDataFromSessionState(string key)
		{
			if (this.Stateless)
			{
				throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario", new object[0]));
			}
			return this.PropertyBag[key];
		}

		// Token: 0x06006687 RID: 26247 RVA: 0x0030486E File Offset: 0x00302A6E
		public bool SessionStateContainsData(string key)
		{
			if (this.Stateless)
			{
				throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario", new object[0]));
			}
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			return this.PropertyBag.ContainsKey(key);
		}

		// Token: 0x06006688 RID: 26248 RVA: 0x003048AD File Offset: 0x00302AAD
		public void ClearDataFromSessionState()
		{
			if (this.Stateless)
			{
				throw new InvalidOperationException(SPResource.GetString("SessionStateUsedInStatelessScenario", new object[0]));
			}
			this.PropertyBag.Clear();
		}

		// Token: 0x06006689 RID: 26249 RVA: 0x003048D8 File Offset: 0x00302AD8
		internal void ChangeState(string stateKey)
		{
			if (!this.StateExistsInScenario(stateKey))
			{
				throw new InvalidOperationException();
			}
			this.CurrentStateKey = stateKey;
			ULS.SendTraceTag(1920625529U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Scenario {0}: Successfully changed state to url '{1}'", new object[] { this.ScenarioId, stateKey });
		}

		// Token: 0x0600668A RID: 26250 RVA: 0x00304926 File Offset: 0x00302B26
		internal void TearDownSessionContext(Page page)
		{
			this.PropertyBag.Clear();
			page.Session[this.ScenarioId] = null;
		}

		// Token: 0x0600668B RID: 26251 RVA: 0x00304948 File Offset: 0x00302B48
		internal bool AutoCorrectInternalState(Page page)
		{
			string normalizedUrlValue = SPScenarioState.GetNormalizedUrlValue(page.Request.Url.LocalPath);
			if (this.StateExistsInScenario(normalizedUrlValue))
			{
				SPScenarioState spscenarioState = this.ScenarioStates[normalizedUrlValue];
				if (this.Stateless || spscenarioState.Visited)
				{
					ULS.SendTraceTag(1920625530U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Correcting state of scenario to '{0}'", new object[] { normalizedUrlValue });
					spscenarioState.CurrentPage = page;
					this.ChangeState(normalizedUrlValue);
					return true;
				}
				ULS.SendTraceTag(1920625761U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot set current state of scenario to '{0}' since the page hasn't been visited before", new object[] { normalizedUrlValue });
			}
			else
			{
				ULS.SendTraceTag(1920625762U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot set current state of scenario to '{0}' since the page doesn't exist in the scenario xml", new object[] { normalizedUrlValue });
			}
			return false;
		}

		// Token: 0x0600668C RID: 26252 RVA: 0x00304A0D File Offset: 0x00302C0D
		internal bool StateExistsInScenario(string pageUrl)
		{
			pageUrl = pageUrl.ToLowerInvariant();
			return this.ScenarioStates.ContainsKey(pageUrl);
		}

		// Token: 0x04003D2E RID: 15662
		private string m_ScenarioId;

		// Token: 0x04003D2F RID: 15663
		private string m_CurrentStateKey;

		// Token: 0x04003D30 RID: 15664
		private Dictionary<string, SPScenarioState> m_ScenarioStates;

		// Token: 0x04003D31 RID: 15665
		private Dictionary<string, object> m_PropertyBag;

		// Token: 0x04003D32 RID: 15666
		private string m_ScenarioTitle;

		// Token: 0x04003D33 RID: 15667
		private string m_ScenarioDescription;

		// Token: 0x04003D34 RID: 15668
		private List<string> m_SectionTitles;

		// Token: 0x04003D35 RID: 15669
		private bool m_Stateless;
	}
}
