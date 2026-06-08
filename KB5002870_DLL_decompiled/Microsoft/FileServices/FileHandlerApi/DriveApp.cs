using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.FileServices.FileHandlerApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "driveApp", RequiredRight = ResourceRight.None, ServerTypeId = "593AC8E5-CC23-4CF2-880D-779D7E859D32", EntityKeyPropertyNames = "Id", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class DriveApp
{
	[ClientCallable(Name = "id", RequiredRight = ResourceRight.None)]
	public string Id { get; internal set; }

	[ClientCallable(Name = "fileHandler", RequiredRight = ResourceRight.None)]
	public FileHandlerFacet FileHandlerFacet { get; internal set; }

	[ClientCallable(Name = "application", RequiredRight = ResourceRight.None)]
	public Identity Application { get; internal set; }

	[ClientCallable(Name = "actions", RequiredRight = ResourceRight.None)]
	public DriveAppActionEntitySet Actions { get; internal set; }

	internal DriveApp()
	{
	}

	internal DriveApp(string addInId, string displayName, string appId, int version, JObject properties)
	{
		string defaultString = null;
		DisplayIconFacet appIcon = null;
		DisplayIconFacet displayIconFacet = null;
		string text = null;
		string defaultString2 = null;
		string[] extensions = null;
		Dictionary<string, StringTranslations> dictionary = new Dictionary<string, StringTranslations>(StringComparer.OrdinalIgnoreCase);
		Id = addInId;
		Application = new Identity
		{
			Id = appId,
			Name = displayName
		};
		List<DriveAppAction> list = null;
		switch (version)
		{
		case 1:
			if (properties["extension"] != null)
			{
				extensions = ((object)properties["extension"]).ToString().Split(',');
			}
			foreach (KeyValuePair<string, JToken> property in properties)
			{
				string key3 = property.Key;
				string text3 = null;
				if (property.Value != null)
				{
					text3 = ((object)property.Value).ToString();
				}
				switch (key3)
				{
				case "fileIcon":
					text = text3;
					break;
				case "openUrl":
				case "previewUrl":
				case "newFileUrl":
				{
					DriveAppAction item = new DriveAppAction(text3, key3.Substring(0, key3.IndexOf("url", StringComparison.OrdinalIgnoreCase)), extensions);
					if (list == null)
					{
						list = new List<DriveAppAction>();
					}
					list.Add(item);
					break;
				}
				}
			}
			break;
		case 2:
			foreach (KeyValuePair<string, JToken> property2 in properties)
			{
				string key = property2.Key;
				string text2 = null;
				if (property2.Value != null)
				{
					text2 = ((object)property2.Value).ToString();
				}
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				if (key.Equals("actionMenuDisplayName", StringComparison.OrdinalIgnoreCase))
				{
					defaultString = text2;
				}
				else if (key.Equals("appIcon", StringComparison.OrdinalIgnoreCase))
				{
					appIcon = DisplayIconFacet.FromRawContractIcon(text2);
				}
				else if (key.Equals("fileTypeIcon", StringComparison.OrdinalIgnoreCase))
				{
					displayIconFacet = DisplayIconFacet.FromRawContractIcon(text2);
				}
				else if (key.Equals("fileTypeIconUrl", StringComparison.OrdinalIgnoreCase))
				{
					text = text2;
				}
				else if (key.Equals("fileTypeDisplayName", StringComparison.OrdinalIgnoreCase))
				{
					defaultString2 = text2;
				}
				else if (key.Equals("actions", StringComparison.OrdinalIgnoreCase))
				{
					Office365AddInAction[] array = JsonConvert.DeserializeObject<Office365AddInAction[]>(text2);
					Office365AddInAction[] array2 = array;
					foreach (Office365AddInAction office365AddInAction in array2)
					{
						DriveAppAction driveAppAction = new DriveAppAction(office365AddInAction.DisplayName, office365AddInAction.Url, office365AddInAction.Type, office365AddInAction.AvailableOn)
						{
							Icon = DisplayIconFacet.FromContractIcon(office365AddInAction.Icon),
							ShortDisplayName = office365AddInAction.ShortDisplayName
						};
						if (list == null)
						{
							list = new List<DriveAppAction>();
						}
						if (driveAppAction != null)
						{
							list.Add(driveAppAction);
						}
					}
				}
				else if (key.StartsWith("strings ", StringComparison.OrdinalIgnoreCase))
				{
					string key2 = key.Substring(8);
					dictionary[key2] = JsonConvert.DeserializeObject<StringTranslations>(text2);
				}
			}
			break;
		}
		if (displayIconFacet != null)
		{
			text = displayIconFacet.Png1x;
		}
		else if (displayIconFacet == null && text != null)
		{
			displayIconFacet = new DisplayIconFacet
			{
				Png1x = text
			};
		}
		StringTranslations value = null;
		if (dictionary.Count > 0)
		{
			string value2 = null;
			IRestRequestProcessor currentRestRequestProcessor = SPObjectFactory.Instance.CurrentRestRequestProcessor;
			if (currentRestRequestProcessor != null && currentRestRequestProcessor.Headers != null && currentRestRequestProcessor.Headers.TryGetValue("Accept-Language", out value2))
			{
				foreach (string item2 in from l in new HttpRequestMessage
					{
						Headers = { { "Accept-Language", value2 } }
					}.Headers.AcceptLanguage
					orderby l.Quality ?? 1.0 descending
					select l.Value)
				{
					if (dictionary.TryGetValue(item2, out value))
					{
						break;
					}
				}
			}
		}
		if (value == null)
		{
			value = new StringTranslations();
		}
		FileHandlerFacet = new FileHandlerFacet
		{
			ActionMenuDisplayName = value.GetTranslation(defaultString),
			AppIcon = appIcon,
			FileTypeIcon = displayIconFacet,
			FileTypeIconUrl = text,
			FileTypeDisplayName = value.GetTranslation(defaultString2),
			Version = version
		};
		if (list == null)
		{
			return;
		}
		foreach (DriveAppAction item3 in list)
		{
			item3.DisplayName = value.GetTranslation(item3.DisplayName);
			item3.ShortDisplayName = value.GetTranslation(item3.ShortDisplayName);
		}
		Actions = new DriveAppActionEntitySet(list);
	}
}
