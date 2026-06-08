using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AbsBlobStore.AzureStorage;

public sealed class SharedAccessAccountPolicy : IEquatable<SharedAccessAccountPolicy>
{
	private static readonly Dictionary<string, Enum> s_StringToPermissionMap;

	private static readonly Dictionary<Enum, string> s_PermissionToStringMap;

	private static readonly Dictionary<string, Enum> s_StringToServicesMap;

	private static readonly Dictionary<Enum, string> s_ServicesToStringMap;

	private static readonly Dictionary<string, Enum> s_StringToResourcesMap;

	private static readonly Dictionary<Enum, string> s_ResourcesToStringMap;

	public static readonly SharedAccessAccountPolicy AccountSASBlobReadPolicy;

	public DateTimeOffset? SharedAccessStartTime { get; set; }

	public DateTimeOffset? SharedAccessExpiryTime { get; set; }

	public SharedAccessAccountPermissions Permissions { get; set; }

	public SharedAccessAccountServices Services { get; set; }

	public SharedAccessAccountResourceTypes ResourceTypes { get; set; }

	public SharedAccessProtocol? Protocols { get; set; }

	public string PermissionsString => FlagEnumToMappedString(Permissions, s_PermissionToStringMap);

	public string ServicesString => FlagEnumToMappedString(Services, s_ServicesToStringMap);

	public string ResourceTypesString => FlagEnumToMappedString(ResourceTypes, s_ResourcesToStringMap);

	public string ProtocolString
	{
		get
		{
			if (!Protocols.HasValue)
			{
				return null;
			}
			if (Protocols.Value != SharedAccessProtocol.HttpsOnly)
			{
				return "https,http";
			}
			return "https";
		}
	}

	public SharedAccessAccountPolicy()
	{
	}

	public SharedAccessAccountPolicy(SharedAccessAccountPolicy policy)
	{
		SharedAccessStartTime = policy.SharedAccessStartTime;
		SharedAccessExpiryTime = policy.SharedAccessExpiryTime;
		Permissions = policy.Permissions;
		Services = policy.Services;
		ResourceTypes = policy.ResourceTypes;
		Protocols = policy.Protocols;
	}

	static SharedAccessAccountPolicy()
	{
		s_StringToPermissionMap = null;
		s_PermissionToStringMap = null;
		s_StringToServicesMap = null;
		s_ServicesToStringMap = null;
		s_StringToResourcesMap = null;
		s_ResourcesToStringMap = null;
		AccountSASBlobReadPolicy = new SharedAccessAccountPolicy
		{
			Services = SharedAccessAccountServices.Blob,
			ResourceTypes = SharedAccessAccountResourceTypes.Object,
			Permissions = SharedAccessAccountPermissions.Read,
			Protocols = SharedAccessProtocol.HttpsOrHttp
		};
		s_StringToPermissionMap = new Dictionary<string, Enum>
		{
			{
				"r",
				SharedAccessAccountPermissions.Read
			},
			{
				"a",
				SharedAccessAccountPermissions.Add
			},
			{
				"c",
				SharedAccessAccountPermissions.Create
			},
			{
				"u",
				SharedAccessAccountPermissions.Update
			},
			{
				"p",
				SharedAccessAccountPermissions.ProcessMessages
			},
			{
				"w",
				SharedAccessAccountPermissions.Write
			},
			{
				"d",
				SharedAccessAccountPermissions.Delete
			},
			{
				"l",
				SharedAccessAccountPermissions.List
			}
		};
		s_PermissionToStringMap = s_StringToPermissionMap.ToDictionary((KeyValuePair<string, Enum> kp) => kp.Value, (KeyValuePair<string, Enum> kp) => kp.Key);
		s_StringToServicesMap = new Dictionary<string, Enum>
		{
			{
				"b",
				SharedAccessAccountServices.Blob
			},
			{
				"q",
				SharedAccessAccountServices.Queue
			},
			{
				"t",
				SharedAccessAccountServices.Table
			}
		};
		s_ServicesToStringMap = s_StringToServicesMap.ToDictionary((KeyValuePair<string, Enum> kp) => kp.Value, (KeyValuePair<string, Enum> kp) => kp.Key);
		s_StringToResourcesMap = new Dictionary<string, Enum>
		{
			{
				"s",
				SharedAccessAccountResourceTypes.Service
			},
			{
				"c",
				SharedAccessAccountResourceTypes.Container
			},
			{
				"o",
				SharedAccessAccountResourceTypes.Object
			}
		};
		s_ResourcesToStringMap = s_StringToResourcesMap.ToDictionary((KeyValuePair<string, Enum> kp) => kp.Value, (KeyValuePair<string, Enum> kp) => kp.Key);
	}

	public static SharedAccessAccountPermissions StringToPermissions(string permissionString)
	{
		return StringToFlagEnum<SharedAccessAccountPermissions>(permissionString, s_StringToPermissionMap);
	}

	public static SharedAccessAccountServices StringToServices(string serviceString)
	{
		return StringToFlagEnum<SharedAccessAccountServices>(serviceString, s_StringToServicesMap);
	}

	public static SharedAccessAccountResourceTypes StringToResourceTypes(string resourceTypeString)
	{
		return StringToFlagEnum<SharedAccessAccountResourceTypes>(resourceTypeString, s_StringToResourcesMap);
	}

	public static SharedAccessProtocol? GetProtocol(string protocol)
	{
		if (string.IsNullOrWhiteSpace(protocol))
		{
			return null;
		}
		return (protocol == "https") ? SharedAccessProtocol.HttpsOnly : SharedAccessProtocol.HttpsOrHttp;
	}

	private static string FlagEnumToMappedString(Enum enumValue, Dictionary<Enum, string> mapping)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<Enum, string> item in mapping)
		{
			if (enumValue.HasFlag(item.Key))
			{
				stringBuilder.Append(item.Value);
			}
		}
		return stringBuilder.ToString();
	}

	private static T StringToFlagEnum<T>(string enumString, Dictionary<string, Enum> mapping)
	{
		uint num = 0u;
		for (int i = 0; i < enumString.Length; i++)
		{
			uint num2 = Convert.ToUInt32(mapping[enumString[i].ToString()]);
			num |= num2;
		}
		return (T)Enum.ToObject(typeof(T), num);
	}

	public bool Equals(SharedAccessAccountPolicy other)
	{
		if (other != null && Services == other.Services && ResourceTypes == other.ResourceTypes && Permissions == other.Permissions)
		{
			return Protocols == other.Protocols;
		}
		return false;
	}
}
