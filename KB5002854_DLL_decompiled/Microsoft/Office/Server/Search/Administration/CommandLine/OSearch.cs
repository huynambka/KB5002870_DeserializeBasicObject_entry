using System;
using Microsoft.Office.Server.Utilities;
using Microsoft.Search.Administration.CommandLine;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.CommandLine;

internal class OSearch : CommandBase
{
	internal override string HelpMessage => "\r\n    [-action <list|start|stop>] required parameters for 'start' (if not\r\n              already set): farmcontactemail, service credentials\r\n    [-f (suppress prompts)]\r\n    [-farmcontactemail <email>]\r\n    [-farmperformancelevel <Reduced|PartlyReduced|Maximum>]\r\n    [-farmserviceaccount <DOMAIN\\name> (service credentials)]\r\n    [-farmservicepassword <password>]\r\n    [-defaultindexlocation <directory>]\r\n    [-propagationlocation <directory>]";

	internal override void MakeDefaultParameters()
	{
		ActionParameter actionParameter = new ActionParameter();
		base.Parameters.Add("f", new Parameter("f", new Field(null, required: false), null));
		base.Parameters.Add("action", actionParameter);
		base.Parameters.Add("role", new RoleParameter(actionParameter));
		base.Parameters.Add("farmcontactemail", new ContactEMailParameter(actionParameter));
		base.Parameters.Add("defaultindexlocation", new Parameter("defaultindexlocation", new Field(null, required: false), new LocationValidator()));
		AccountParameter accountParameter = new AccountParameter(actionParameter, "farmserviceaccount", requiredByDefault: true);
		base.Parameters.Add("farmserviceaccount", accountParameter);
		base.Parameters.Add("farmservicepassword", new PasswordParameter(accountParameter, "farmservicepassword"));
		base.Parameters.Add("farmperformancelevel", new PerformanceLevelParameter());
	}

	internal override void Execute()
	{
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Invalid comparison between Unknown and I4
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Invalid comparison between Unknown and I4
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Invalid comparison between Unknown and I4
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Invalid comparison between Unknown and I4
		m_Outcome = Result.Success;
		try
		{
			if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoFarm));
			}
			ActionParameter actionParameter = base.Parameters["action"] as ActionParameter;
			if (actionParameter.IsSpecified && actionParameter.Action == Microsoft.Search.Administration.CommandLine.Action.List)
			{
				if (!actionParameter.Run(ref m_OutputBuilder))
				{
					m_Outcome = Result.Error;
				}
				return;
			}
			SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchService));
			}
			value = ((SPPersistedObject)value).Clone() as SearchServiceInstance;
			SearchService searchService = ((SPServiceInstance)value).Service as SearchService;
			Parameter parameter = null;
			if (actionParameter.IsSpecified && actionParameter.Action == Microsoft.Search.Administration.CommandLine.Action.Stop)
			{
				parameter = base.Parameters["f"];
				if (!parameter.IsSpecified && !Continue(StringResourceManager.GetString(LocStringId.stsadm_Search_StopPrompt), StringResourceManager.GetString(LocStringId.stsadm_OperationCanceled)))
				{
					return;
				}
			}
			bool flag = false;
			AccountParameter accountParameter = base.Parameters["farmserviceaccount"] as AccountParameter;
			if (!actionParameter.IsSpecified || actionParameter.Action != Microsoft.Search.Administration.CommandLine.Action.Stop)
			{
				parameter = base.Parameters["farmperformancelevel"];
				if (parameter.IsSpecified)
				{
					searchService.PerformanceLevel = (parameter as PerformanceLevelParameter).PerformanceLevel;
					((SPPersistedObject)searchService).Update();
				}
				parameter = base.Parameters["farmcontactemail"];
				if (parameter.IsSpecified)
				{
					string value2 = parameter.GetValue();
					searchService.ContactEmail = value2;
					((SPPersistedObject)searchService).Update();
				}
				parameter = base.Parameters["defaultindexlocation"];
				if (parameter.IsSpecified)
				{
					string value3 = parameter.GetValue();
					if (!string.IsNullOrEmpty(value3))
					{
						Console.WriteLine(string.Format(StringResourceManager.GetString(LocStringId.stsadm_Search_DefaultIndexLocation)));
						value.DefaultIndexLocation = value3;
						((SPPersistedObject)value).Update();
					}
				}
				parameter = base.Parameters["role"];
				if (parameter.IsSpecified)
				{
					Console.WriteLine("The -Role option is obsolete.");
				}
				if (accountParameter.IsSpecified)
				{
					string value4 = accountParameter.GetValue();
					string text = null;
					IdentityType identityType = accountParameter.IdentityType;
					if ((int)identityType == 3)
					{
						parameter = base.Parameters["farmservicepassword"];
						if (parameter.IsSpecified)
						{
							text = parameter.GetValue();
							string value5 = SspUtility.ValidateSspCredentials(value4, text);
							if (!string.IsNullOrEmpty(value5))
							{
								m_OutputBuilder.Append(value5);
								m_Outcome = Result.Error;
								return;
							}
						}
					}
					bool flag2 = false;
					SPProcessIdentity processIdentity = ((SPWindowsService)searchService).ProcessIdentity;
					if (processIdentity.CurrentIdentityType != identityType || ((int)processIdentity.CurrentIdentityType == 3 && !string.Equals(processIdentity.Username, value4, StringComparison.OrdinalIgnoreCase)))
					{
						flag2 = true;
					}
					processIdentity.CurrentIdentityType = identityType;
					processIdentity.Username = (((int)identityType == 3) ? value4 : null);
					if (text != null && (int)identityType == 3)
					{
						flag2 |= processIdentity.SetPassword(SearchAdminUtils.SecureStringFromString(text));
					}
					((SPPersistedObject)processIdentity).Update();
					((SPPersistedObject)searchService).Update();
					if (flag2)
					{
						SearchAdminUtils.DeployServiceInstances<SearchService>(searchService, reProvisionLocal: false);
					}
				}
			}
			if (!actionParameter.IsSpecified && ((int)((SPPersistedObject)value).Status != 0 || !accountParameter.IsSpecified))
			{
				return;
			}
			if (!actionParameter.Run(ref m_OutputBuilder))
			{
				m_Outcome = Result.Error;
				return;
			}
			Microsoft.Search.Administration.CommandLine.Action action = actionParameter.Action;
			if (action == Microsoft.Search.Administration.CommandLine.Action.Stop)
			{
				m_OutputBuilder.Append(StringResourceManager.GetString(LocStringId.StoppedOSearch));
			}
			else
			{
				m_OutputBuilder.Append(StringResourceManager.GetString(LocStringId.StartedOSearch));
			}
		}
		catch (Exception ex)
		{
			m_OutputBuilder.Append(ex.Message);
			m_Outcome = Result.Error;
		}
	}
}
