using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Actions;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class ActionRegistry
{
	protected IDictionary<string, IScriptActionHandler> _registryDictionary;

	private static readonly Guid AllowAddPrincipalToSPGroupActionKillSwitch = new Guid("1ab348b2-5164-4cf4-b7be-3d032f116147");

	private static readonly Guid AllowAssociateExtensionActionKillSwitch = new Guid("9f0f7b39-0d79-4fc4-ba34-869cbdfa5e72");

	private static readonly Guid AllowCreateSiteColumnXmlActionKillSwitch = new Guid("ab342d37-f449-4a5b-8034-7196f7cb5dcb");

	public IEnumerable<string> VerbsWithRegisteredActions => _registryDictionary.Keys;

	public ActionRegistry()
	{
		_registryDictionary = new Dictionary<string, IScriptActionHandler>();
	}

	public static ActionRegistry GetDefaultActionRegistry(ActionHandlerParameters actionHandlerParameters)
	{
		ActionRegistry actionRegistry = new ActionRegistry();
		List<IScriptActionHandler> list = new List<IScriptActionHandler>();
		list.Add((!SPKillSwitch.IsActivated(AllowAddPrincipalToSPGroupActionKillSwitch, "4/24/2018", "AllowAddPrincipalToSPGroupAction")) ? new AddPrincipalToSPGroupActionHandler(actionHandlerParameters) : null);
		list.Add((!SPKillSwitch.IsActivated(AllowAssociateExtensionActionKillSwitch, "4/16/2018", "AllowAssociateExtensionAction")) ? new AssociateExtensionActionHandler(actionHandlerParameters) : null);
		list.Add(new CreateContentTypeActionHandler(actionHandlerParameters));
		list.Add(new CreateSiteColumnActionHandler(actionHandlerParameters));
		list.Add((!SPKillSwitch.IsActivated(AllowCreateSiteColumnXmlActionKillSwitch, "4/19/2018", "AllowCreateSiteColumnXmlAction")) ? new CreateSiteColumnXmlActionHandler(actionHandlerParameters) : null);
		list.Add(new FeatureActivateActionHandler(actionHandlerParameters));
		list.Add(new FlowTriggerActionHandler(actionHandlerParameters));
		list.Add(new HubSiteSetActionHandler(actionHandlerParameters));
		list.Add(new InstallSolutionActionHandler(actionHandlerParameters));
		list.Add(new LeftNavAddActionHandler(actionHandlerParameters));
		list.Add(new ListCreateActionHandler(actionHandlerParameters));
		list.Add(new PageCreateActionHandler(actionHandlerParameters));
		list.Add(new SetRegionalSettingsActionHandler(actionHandlerParameters));
		list.Add(new SetSiteExternalSharingCapabilityActionHandler(actionHandlerParameters));
		list.Add(new SiteLogoSetActionHandler(actionHandlerParameters));
		list.Add(new ThemeApplyActionHandler(actionHandlerParameters));
		List<IScriptActionHandler> list2 = list;
		foreach (IScriptActionHandler item in list2)
		{
			if (item != null)
			{
				actionRegistry.RegisterAction(item.Verb, item);
			}
		}
		return actionRegistry;
	}

	public IScriptActionHandler GetActionHandler(string primaryVerb)
	{
		if (primaryVerb != null && _registryDictionary.ContainsKey(primaryVerb))
		{
			return _registryDictionary[primaryVerb];
		}
		throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:core,WebTemplateExtensions_ActionRegistryKeyNotFoundError", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), new object[1] { primaryVerb }));
	}

	public void RegisterAction(string primaryVerb, IScriptActionHandler actionHandler)
	{
		if (string.IsNullOrEmpty(primaryVerb))
		{
			throw new ArgumentNullException("primaryVerb");
		}
		if (_registryDictionary.ContainsKey(primaryVerb))
		{
			_registryDictionary[primaryVerb] = actionHandler;
		}
		else
		{
			_registryDictionary.Add(primaryVerb, actionHandler);
		}
	}
}
