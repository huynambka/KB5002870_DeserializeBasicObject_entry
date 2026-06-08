using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "7BC23BC0-CB63-4523-B967-A910C8B43668", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class AddinSettings
{
	private Guid addinId = Guid.Empty;

	private Dictionary<string, string> metaTagPagePropertyMappings = new Dictionary<string, string>();

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid Id => addinId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Title { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Description { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string HeadScript { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Namespace { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string HtmlStartBody { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string HtmlEndBody { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Dictionary<string, string> MetaTagPagePropertyMappings
	{
		get
		{
			return metaTagPagePropertyMappings ?? (metaTagPagePropertyMappings = new Dictionary<string, string>());
		}
		set
		{
			metaTagPagePropertyMappings = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool Enabled { get; set; }

	internal string ConfigFileName { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public AddinSettings(Guid id)
	{
		addinId = id;
		ConfigFileName = id.ToString("D") + ".xml";
		Title = SiteServicesAddinsDefines.SettingsTitleDefault;
		Namespace = "";
		HeadScript = "";
		HtmlStartBody = "";
		HtmlEndBody = "";
		Enabled = false;
	}

	internal AddinSettings(AddinSettingsManifest settings)
	{
		ConfigFileName = settings.ConfigFileName;
		addinId = settings.Id;
		Title = settings.Title;
		Description = settings.Description;
		Namespace = settings.Namespace;
		HeadScript = settings.HeadScript;
		HtmlStartBody = settings.HtmlStartBody;
		HtmlEndBody = settings.HtmlEndBody;
		Enabled = settings.Enabled;
		int num = Math.Min(settings.MetaTags.Count, settings.PageProperties.Count);
		for (int i = 0; i < num; i = checked(i + 1))
		{
			if (!MetaTagPagePropertyMappings.ContainsKey(settings.MetaTags[i]))
			{
				MetaTagPagePropertyMappings.Add(settings.MetaTags[i], settings.PageProperties[i]);
			}
		}
	}

	internal bool IsSettingsChanged(AddinSettings newProvider)
	{
		if (Title == newProvider.Title && Id == newProvider.Id && Description == newProvider.Description && Namespace == newProvider.Namespace && HeadScript == newProvider.HeadScript && HtmlStartBody == newProvider.HtmlStartBody && HtmlEndBody == newProvider.HtmlEndBody && Enabled == newProvider.Enabled)
		{
			return IsMetaTagPagePropertyMappingsChanged(newProvider.MetaTagPagePropertyMappings);
		}
		return true;
	}

	private bool IsMetaTagPagePropertyMappingsChanged(Dictionary<string, string> newMappings)
	{
		foreach (KeyValuePair<string, string> metaTagPagePropertyMapping in MetaTagPagePropertyMappings)
		{
			if (!newMappings.ContainsKey(metaTagPagePropertyMapping.Key))
			{
				return true;
			}
			if (metaTagPagePropertyMapping.Value != newMappings[metaTagPagePropertyMapping.Key])
			{
				return true;
			}
		}
		foreach (KeyValuePair<string, string> newMapping in newMappings)
		{
			if (!MetaTagPagePropertyMappings.ContainsKey(newMapping.Key))
			{
				return true;
			}
		}
		return false;
	}
}
