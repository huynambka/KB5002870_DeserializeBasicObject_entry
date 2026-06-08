using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public class SPClientSideModuleConfig
{
	public const string TypeFramework = "framework";

	public const string TypeLocalized = "localized";

	public const string TypeInternal = "internal";

	public const string TypeComponent = "component";

	public const string TypePath = "path";

	public const string TypeLocalizedPath = "localizedPath";

	[DataMember(Name = "type")]
	public string TypeString { get; set; }

	public ModuleConfigType Type
	{
		get
		{
			switch (TypeString)
			{
			case "framework":
			case "component":
				return ModuleConfigType.Component;
			case "internal":
			case "path":
				return ModuleConfigType.Path;
			case "localized":
			case "localizedPath":
				return ModuleConfigType.LocalizedPath;
			default:
				return ModuleConfigType.Unknown;
			}
		}
	}

	[DataMember(Name = "shouldNotPreload")]
	public bool ShouldNotPreload { get; set; }

	[DataMember(Name = "id")]
	public string Id { get; set; }

	[DataMember(Name = "version")]
	public string Version { get; set; }

	[DataMember(Name = "failoverPath")]
	public object FailoverPath { get; set; }

	[DataMember(Name = "path")]
	public object Path { get; set; }

	[DataMember(Name = "defaultPath")]
	public object DefaultPath { get; set; }

	[DataMember(Name = "paths")]
	[JsonConverter(typeof(LocalizedPathDictionaryConverter))]
	public Dictionary<string, object> Paths { get; set; }

	[DataMember(Name = "globalName")]
	public string GlobalName { get; set; }

	[DataMember(Name = "globalDependencies")]
	public string[] GlobalDependencies { get; set; }

	internal SPClientSideModuleConfig DeepCopy()
	{
		SPClientSideModuleConfig sPClientSideModuleConfig = new SPClientSideModuleConfig();
		sPClientSideModuleConfig.TypeString = TypeString;
		sPClientSideModuleConfig.Id = Id;
		sPClientSideModuleConfig.Version = Version;
		sPClientSideModuleConfig.GlobalName = GlobalName;
		if (GlobalDependencies != null)
		{
			sPClientSideModuleConfig.GlobalDependencies = new string[GlobalDependencies.Length];
			GlobalDependencies.CopyTo(sPClientSideModuleConfig.GlobalDependencies, 0);
		}
		sPClientSideModuleConfig.FailoverPath = FailoverPath;
		sPClientSideModuleConfig.Path = Path;
		sPClientSideModuleConfig.DefaultPath = DefaultPath;
		if (Paths != null)
		{
			sPClientSideModuleConfig.Paths = new Dictionary<string, object>(Paths);
		}
		return sPClientSideModuleConfig;
	}
}
