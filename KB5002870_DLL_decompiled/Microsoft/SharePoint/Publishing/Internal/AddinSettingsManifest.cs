using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AddinSettingsManifest
{
	public string ConfigFileName { get; set; }

	public Guid Id { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public string HeadScript { get; set; }

	public string Namespace { get; set; }

	public string HtmlStartBody { get; set; }

	public string HtmlEndBody { get; set; }

	public bool Enabled { get; set; }

	public List<string> MetaTags { get; set; }

	public List<string> PageProperties { get; set; }

	public AddinSettingsManifest()
	{
		Id = SiteServicesAddinsDefines.SettingsIdDefault;
		Title = SiteServicesAddinsDefines.SettingsTitleDefault;
		Namespace = "";
		HeadScript = "";
		HtmlStartBody = "";
		HtmlEndBody = "";
		Enabled = false;
		MetaTags = new List<string>();
		PageProperties = new List<string>();
	}

	internal AddinSettingsManifest(AddinSettings settings)
	{
		ConfigFileName = settings.ConfigFileName;
		Id = settings.Id;
		Title = settings.Title;
		Description = settings.Description;
		Namespace = settings.Namespace;
		HeadScript = settings.HeadScript;
		HtmlStartBody = settings.HtmlStartBody;
		HtmlEndBody = settings.HtmlEndBody;
		Enabled = settings.Enabled;
		MetaTags = new List<string>();
		PageProperties = new List<string>();
		foreach (KeyValuePair<string, string> metaTagPagePropertyMapping in settings.MetaTagPagePropertyMappings)
		{
			MetaTags.Add(metaTagPagePropertyMapping.Key);
			PageProperties.Add(metaTagPagePropertyMapping.Value);
		}
	}
}
