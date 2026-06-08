using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Actions;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038DE RID: 14558
	internal class ActionRegistry
	{
		// Token: 0x1700A962 RID: 43362
		// (get) Token: 0x06021B80 RID: 138112 RVA: 0x00BBF3B4 File Offset: 0x00BBD5B4
		public IEnumerable<string> VerbsWithRegisteredActions
		{
			get
			{
				return this._registryDictionary.Keys;
			}
		}

		// Token: 0x06021B81 RID: 138113 RVA: 0x00BBF3C1 File Offset: 0x00BBD5C1
		public ActionRegistry()
		{
			this._registryDictionary = new Dictionary<string, IScriptActionHandler>();
		}

		// Token: 0x06021B82 RID: 138114 RVA: 0x00BBF3D4 File Offset: 0x00BBD5D4
		public static ActionRegistry GetDefaultActionRegistry(ActionHandlerParameters actionHandlerParameters)
		{
			ActionRegistry actionRegistry = new ActionRegistry();
			List<IScriptActionHandler> list = new List<IScriptActionHandler>
			{
				(!SPKillSwitch.IsActivated(ActionRegistry.AllowAddPrincipalToSPGroupActionKillSwitch, "4/24/2018", "AllowAddPrincipalToSPGroupAction")) ? new AddPrincipalToSPGroupActionHandler(actionHandlerParameters) : null,
				(!SPKillSwitch.IsActivated(ActionRegistry.AllowAssociateExtensionActionKillSwitch, "4/16/2018", "AllowAssociateExtensionAction")) ? new AssociateExtensionActionHandler(actionHandlerParameters) : null,
				new CreateContentTypeActionHandler(actionHandlerParameters),
				new CreateSiteColumnActionHandler(actionHandlerParameters),
				(!SPKillSwitch.IsActivated(ActionRegistry.AllowCreateSiteColumnXmlActionKillSwitch, "4/19/2018", "AllowCreateSiteColumnXmlAction")) ? new CreateSiteColumnXmlActionHandler(actionHandlerParameters) : null,
				new FeatureActivateActionHandler(actionHandlerParameters),
				new FlowTriggerActionHandler(actionHandlerParameters),
				new HubSiteSetActionHandler(actionHandlerParameters),
				new InstallSolutionActionHandler(actionHandlerParameters),
				new LeftNavAddActionHandler(actionHandlerParameters),
				new ListCreateActionHandler(actionHandlerParameters),
				new PageCreateActionHandler(actionHandlerParameters),
				new SetRegionalSettingsActionHandler(actionHandlerParameters),
				new SetSiteExternalSharingCapabilityActionHandler(actionHandlerParameters),
				new SiteLogoSetActionHandler(actionHandlerParameters),
				new ThemeApplyActionHandler(actionHandlerParameters)
			};
			foreach (IScriptActionHandler scriptActionHandler in list)
			{
				if (scriptActionHandler != null)
				{
					actionRegistry.RegisterAction(scriptActionHandler.Verb, scriptActionHandler);
				}
			}
			return actionRegistry;
		}

		// Token: 0x06021B83 RID: 138115 RVA: 0x00BBF548 File Offset: 0x00BBD748
		public IScriptActionHandler GetActionHandler(string primaryVerb)
		{
			if (primaryVerb != null && this._registryDictionary.ContainsKey(primaryVerb))
			{
				return this._registryDictionary[primaryVerb];
			}
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensions_ActionRegistryKeyNotFoundError", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), new object[] { primaryVerb }));
		}

		// Token: 0x06021B84 RID: 138116 RVA: 0x00BBF5AC File Offset: 0x00BBD7AC
		public void RegisterAction(string primaryVerb, IScriptActionHandler actionHandler)
		{
			if (string.IsNullOrEmpty(primaryVerb))
			{
				throw new ArgumentNullException("primaryVerb");
			}
			if (this._registryDictionary.ContainsKey(primaryVerb))
			{
				this._registryDictionary[primaryVerb] = actionHandler;
				return;
			}
			this._registryDictionary.Add(primaryVerb, actionHandler);
		}

		// Token: 0x0401B1B5 RID: 111029
		protected IDictionary<string, IScriptActionHandler> _registryDictionary;

		// Token: 0x0401B1B6 RID: 111030
		private static readonly Guid AllowAddPrincipalToSPGroupActionKillSwitch = new Guid("1ab348b2-5164-4cf4-b7be-3d032f116147");

		// Token: 0x0401B1B7 RID: 111031
		private static readonly Guid AllowAssociateExtensionActionKillSwitch = new Guid("9f0f7b39-0d79-4fc4-ba34-869cbdfa5e72");

		// Token: 0x0401B1B8 RID: 111032
		private static readonly Guid AllowCreateSiteColumnXmlActionKillSwitch = new Guid("ab342d37-f449-4a5b-8034-7196f7cb5dcb");
	}
}
