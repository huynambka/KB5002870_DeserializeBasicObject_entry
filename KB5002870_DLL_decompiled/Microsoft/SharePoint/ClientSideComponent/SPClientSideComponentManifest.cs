using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public abstract class SPClientSideComponentManifest : SPClientSideManifestBase
{
	[DataMember(Name = "version")]
	public string Version { get; set; }

	[DataMember(Name = "alias")]
	public string Alias { get; set; }

	[DataMember(Name = "preloadComponents")]
	public Guid[] PreloadComponents { get; set; }

	[DataMember(Name = "isInternal")]
	public bool IsInternal { get; set; }

	[DataMember(Name = "loaderConfig")]
	public SPClientSideComponentLoaderConfig LoaderConfig { get; set; }

	internal virtual IEnumerable<string> ExternalUrlDomains
	{
		get
		{
			List<string> list = new List<string>();
			if (LoaderConfig != null)
			{
				if (LoaderConfig.InternalModuleBaseUrls != null)
				{
					list.AddRange(LoaderConfig.InternalModuleBaseUrls);
				}
				if (LoaderConfig.ScriptResources != null)
				{
					foreach (SPClientSideModuleConfig value in LoaderConfig.ScriptResources.Values)
					{
						if (value != null && value.Path is string)
						{
							string domainFromUrl = GetDomainFromUrl((string)value.Path);
							if (!string.IsNullOrEmpty(domainFromUrl))
							{
								list.Add(domainFromUrl);
							}
						}
					}
				}
			}
			return list;
		}
	}

	internal static string GetDomainFromUrl(string fullUrl)
	{
		string result = string.Empty;
		if (Uri.TryCreate(fullUrl, UriKind.Absolute, out var result2))
		{
			result = result2.GetLeftPart(UriPartial.Authority);
		}
		return result;
	}

	internal abstract SPClientSideComponentManifest DeepCopy();

	protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
	{
		deepCopy.Version = Version;
		deepCopy.Alias = Alias;
		deepCopy.IsInternal = IsInternal;
		if (PreloadComponents != null)
		{
			deepCopy.PreloadComponents = new Guid[PreloadComponents.Length];
			PreloadComponents.CopyTo(deepCopy.PreloadComponents, 0);
		}
		if (LoaderConfig != null)
		{
			deepCopy.LoaderConfig = LoaderConfig.DeepCopy();
		}
		base.DeepCopyInternal(deepCopy);
	}
}
