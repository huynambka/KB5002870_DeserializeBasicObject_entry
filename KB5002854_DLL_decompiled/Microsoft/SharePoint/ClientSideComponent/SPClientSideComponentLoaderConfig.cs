using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public class SPClientSideComponentLoaderConfig
{
	[DataMember(Name = "internalModuleBaseUrls")]
	public string[] InternalModuleBaseUrls { get; set; }

	[DataMember(Name = "entryModuleId")]
	public string EntryModuleId { get; set; }

	[DataMember(Name = "exportName")]
	public string ExportName { get; set; }

	[DataMember(Name = "scriptResources")]
	public Dictionary<string, SPClientSideModuleConfig> ScriptResources { get; set; }

	internal SPClientSideComponentLoaderConfig DeepCopy()
	{
		SPClientSideComponentLoaderConfig sPClientSideComponentLoaderConfig = new SPClientSideComponentLoaderConfig();
		if (InternalModuleBaseUrls != null)
		{
			sPClientSideComponentLoaderConfig.InternalModuleBaseUrls = new string[InternalModuleBaseUrls.Length];
			InternalModuleBaseUrls.CopyTo(sPClientSideComponentLoaderConfig.InternalModuleBaseUrls, 0);
		}
		sPClientSideComponentLoaderConfig.EntryModuleId = EntryModuleId;
		sPClientSideComponentLoaderConfig.ExportName = ExportName;
		if (ScriptResources != null)
		{
			sPClientSideComponentLoaderConfig.ScriptResources = new Dictionary<string, SPClientSideModuleConfig>(ScriptResources.Count);
			foreach (KeyValuePair<string, SPClientSideModuleConfig> scriptResource in ScriptResources)
			{
				sPClientSideComponentLoaderConfig.ScriptResources[scriptResource.Key] = scriptResource.Value.DeepCopy();
			}
		}
		return sPClientSideComponentLoaderConfig;
	}
}
