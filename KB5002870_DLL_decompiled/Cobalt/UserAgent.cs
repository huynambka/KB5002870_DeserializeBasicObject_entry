using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.UserAgent;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class UserAgent : ICobaltSerializable, ICloneable
{
	public static readonly UserAgent NotSpecified = new UserAgent(null, null, default(BuildNumber));

	private static readonly ArrayGuid WacUserAgentGuid = new ArrayGuid(new Guid("90b59014-91df-4202-ae57-7a209c1e395c"), cacheToString: true);

	private static readonly ArrayGuid WindowsOffice14RtmUserAgentGuid = new ArrayGuid(new Guid("e731b87e-dd45-44aa-ab80-0c75fbd1530e"), cacheToString: true);

	private static readonly ArrayGuid WindowsOffice14SpUserAgentGuid = new ArrayGuid(new Guid("69bfc90c-2a8f-42b6-9f50-6ed4dcc30fc2"), cacheToString: true);

	private static readonly ArrayGuid WindowsWordUserAgentGuid = new ArrayGuid(new Guid("1984108c-4b93-4eeb-b320-919432d6e593"), cacheToString: true);

	private static readonly ArrayGuid WindowsExcelUserAgentGuid = new ArrayGuid(new Guid("91b3f506-dfc9-4dba-8e45-85c40fe21136"), cacheToString: true);

	private static readonly ArrayGuid WindowsPowerPointUserAgentGuid = new ArrayGuid(new Guid("5467a8de-edfe-4fe6-9596-45d3f58e067a"), cacheToString: true);

	private static readonly ArrayGuid WindowsOneNoteUserAgentGuid = new ArrayGuid(new Guid("c0cb16f5-25ec-43c4-8aa5-c3a51132542a"), cacheToString: true);

	private static readonly ArrayGuid WindowsUniversalWordUserAgentGuid = new ArrayGuid(new Guid("542aebc5-ff35-4aea-90bf-a3b00b9a5147"), cacheToString: true);

	private static readonly ArrayGuid WindowsUniversalExcelUserAgentGuid = new ArrayGuid(new Guid("48c91a6f-fd56-486f-9416-86d1a029db17"), cacheToString: true);

	private static readonly ArrayGuid WindowsUniversalPowerPointUserAgentGuid = new ArrayGuid(new Guid("94bd1878-34d6-473a-bc5b-07f7422e469e"), cacheToString: true);

	private static readonly ArrayGuid WindowsUniversalOneNoteUserAgentGuid = new ArrayGuid(new Guid("bda433b7-9154-49c6-ba97-8ae4120dcd10"), cacheToString: true);

	private static readonly ArrayGuid WindowsOneNoteImmUserAgentGuid = new ArrayGuid(new Guid("DE8C8FAA-EAE5-4410-9D8D-8D920A5F255D"), cacheToString: true);

	private static readonly ArrayGuid WindowsMsoSyncUserAgentGuid = new ArrayGuid(new Guid("6ebf7b93-3563-46d4-900b-266edabfe6b9"), cacheToString: true);

	private static readonly ArrayGuid WindowsPhoneOneNoteUserAgentGuid = new ArrayGuid(new Guid("aefd3007-e224-4d3c-8148-0746280adc4e"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeCsiUnitTestsUserAgent = new ArrayGuid(new Guid("20f4c004-17a8-4b0d-b2a5-33729b27d0e8"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeVisioUserAgent = new ArrayGuid(new Guid("a3d09d58-7a06-4ec8-b714-b3861881847e"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficePublisherUserAgent = new ArrayGuid(new Guid("6844bbd6-ed78-43f0-a5dc-8d3d4a720126"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeGrooveUserAgent = new ArrayGuid(new Guid("2fed8fc5-951f-415b-b0db-dde568fe5bb4"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeOutlookUserAgent = new ArrayGuid(new Guid("9a79b868-0c30-4f1d-87c3-5c969e84eed8"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeAccessUserAgent = new ArrayGuid(new Guid("6b719a41-cc0b-44bb-9e09-a153e923360f"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeProjectUserAgent = new ArrayGuid(new Guid("06d0677a-2662-4423-8e79-764bdafb22c4"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeXDocsUserAgent = new ArrayGuid(new Guid("4e756ec1-b471-4326-ac11-1faeab7a5147"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeMooreaUserAgent = new ArrayGuid(new Guid("782adc23-04f0-495c-a835-e42a9fe1195a"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeSharePointDesignerUserAgent = new ArrayGuid(new Guid("000f0746-b7ce-41d3-a04f-443b3be653ad"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeClViewUserAgent = new ArrayGuid(new Guid("b523c98f-5724-4916-bca3-20298c8082aa"), cacheToString: true);

	private static readonly ArrayGuid WindowsOfficeLyncUserAgent = new ArrayGuid(new Guid("b296ab00-6030-401a-bdb8-6b6235fbeb86"), cacheToString: true);

	private static readonly ArrayGuid AndroidOneNoteUserAgentGuid = new ArrayGuid(new Guid("3596dc15-d65a-4a90-8943-92457899aced"), cacheToString: true);

	private static readonly ArrayGuid SymbianOneNoteUserAgentGuid = new ArrayGuid(new Guid("BAF8F592-1A1B-447E-84BA-1A89DD42ABB0"), cacheToString: true);

	private static readonly ArrayGuid CobaltDebuggerUserAgentGuid = new ArrayGuid(new Guid("C2E5924B-EDF8-47ff-B8B8-E41F8823396E"), cacheToString: true);

	private static readonly ArrayGuid OneNoteServiceUserAgentGuid = new ArrayGuid(new Guid("6E9FC08F-2E55-4C11-AEA5-7BBC643074D7"), cacheToString: true);

	private static readonly Dictionary<ArrayGuid, Tuple<UserAgentClient, UserAgentPlatform>> LegacyMappings = new Dictionary<ArrayGuid, Tuple<UserAgentClient, UserAgentPlatform>>
	{
		{
			WindowsOneNoteUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.OneNote, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOneNoteImmUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.OneNote, UserAgentPlatform.Known.WinRT)
		},
		{
			WindowsOffice14RtmUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Office14Rtm, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOffice14SpUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Office14Sp, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsWordUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Word, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsExcelUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Excel, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsPowerPointUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.PowerPoint, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsUniversalWordUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.UniversalWord, UserAgentPlatform.Known.WinMobile)
		},
		{
			WindowsUniversalExcelUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.UniversalExcel, UserAgentPlatform.Known.WinMobile)
		},
		{
			WindowsUniversalPowerPointUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.UniversalPowerPoint, UserAgentPlatform.Known.WinMobile)
		},
		{
			WindowsUniversalOneNoteUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.UniversalOneNote, UserAgentPlatform.Known.WinMobile)
		},
		{
			WindowsMsoSyncUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.MsoSync, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WacUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Wac14, UserAgentPlatform.Known.Wac)
		},
		{
			WindowsPhoneOneNoteUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.OneNote, UserAgentPlatform.Known.WinPhone)
		},
		{
			AndroidOneNoteUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.OneNote, UserAgentPlatform.Known.Android)
		},
		{
			SymbianOneNoteUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.OneNote, UserAgentPlatform.Known.Symbian)
		},
		{
			CobaltDebuggerUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.CobaltDebugger, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeCsiUnitTestsUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.UnitTest, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeVisioUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Visio, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficePublisherUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Publisher, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeGrooveUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.SharePointWorkspace, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeOutlookUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Outlook, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeAccessUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Access, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeProjectUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Project, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeXDocsUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.InfoPath, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeSharePointDesignerUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.SharePointDesigner, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeClViewUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.ClView, UserAgentPlatform.Known.WinDesktop)
		},
		{
			WindowsOfficeLyncUserAgent,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.Lync, UserAgentPlatform.Known.WinDesktop)
		},
		{
			OneNoteServiceUserAgentGuid,
			new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Known.OneNoteService, UserAgentPlatform.Known.OneNoteService)
		}
	};

	public UserAgentClient Client { get; private set; }

	public UserAgentPlatform Platform { get; private set; }

	public BuildNumber ClientBuildNumber { get; private set; }

	public ArrayGuid LegacyGuid
	{
		get
		{
			if (Client == UserAgentClient.Known.PowerPoint && Platform == UserAgentPlatform.Known.Wac)
			{
				return WacUserAgentGuid;
			}
			return LegacyMappings.FirstOrDefault((KeyValuePair<ArrayGuid, Tuple<UserAgentClient, UserAgentPlatform>> kv) => kv.Value.Item1 == Client && kv.Value.Item2 == Platform).Key;
		}
	}

	public string Description => string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { Client, Platform });

	public bool Is14Wac
	{
		get
		{
			if (Platform == UserAgentPlatform.Known.Wac)
			{
				return ClientBuildNumber.Major == 14;
			}
			return false;
		}
	}

	[AutoRandomConstructor]
	public UserAgent(UserAgentClient clientId, UserAgentPlatform platformId, BuildNumber clientBuildNumber)
	{
		Client = clientId ?? UserAgentClient.Known.NotSpecified;
		ClientBuildNumber = clientBuildNumber;
		Platform = platformId ?? UserAgentPlatform.Known.NotSpecified;
	}

	public UserAgent(ArrayGuid legacyGuid, BuildNumber clientBuildNumber)
	{
		if (!LegacyMappings.TryGetValue(legacyGuid, out var value))
		{
			value = new Tuple<UserAgentClient, UserAgentPlatform>(UserAgentClient.Get(legacyGuid.ToString()), UserAgentPlatform.Known.NotSpecified);
		}
		Client = value.Item1;
		Platform = value.Item2;
		ClientBuildNumber = clientBuildNumber;
	}

	public static UserAgent CreateFromHttpUserAgent(string httpUserAgent, string appTitle = null)
	{
		return new UserAgent(UserAgentClient.FromHttpUserAgent(httpUserAgent, appTitle), UserAgentPlatform.FromHttpUserAgent(httpUserAgent), default(BuildNumber));
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((UserAgent)right);
	}

	public bool Equals(UserAgent other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (Client == other.Client && ClientBuildNumber == other.ClientBuildNumber)
		{
			return Platform == other.Platform;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(Client.GetHashCode(), Hashing.CombineHashes(ClientBuildNumber.GetHashCode(), Platform.GetHashCode()));
	}

	public static bool operator ==(UserAgent compare1, UserAgent compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(UserAgent compare1, UserAgent compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		if (Client.Id.Equals(Platform.Id, StringComparison.OrdinalIgnoreCase))
		{
			return $"{Client} {ClientBuildNumber}";
		}
		return $"{Client} ({Platform}) {ClientBuildNumber}";
	}

	public static UserAgent Deserialize(SerializationReader reader)
	{
		RootElement rootElement = RootElement.Deserialize(reader);
		return new UserAgent(UserAgentClient.Get(rootElement.ClientId), UserAgentPlatform.Get(rootElement.PlatformId), checked(new BuildNumber((int)rootElement.MajorBuildNumber, (int)rootElement.MinorBuildNumber, (int)rootElement.BuildBuildNumber, (int)rootElement.PrBuildNumber)));
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(checked(new RootElement
		{
			ClientId = Client.Id,
			PlatformId = Platform.Id,
			MajorBuildNumber = (ulong)ClientBuildNumber.Major,
			MinorBuildNumber = (ulong)ClientBuildNumber.Minor,
			BuildBuildNumber = (ulong)ClientBuildNumber.Build,
			PrBuildNumber = (ulong)ClientBuildNumber.Pr
		}), idOfRootElement);
	}

	public object Clone()
	{
		return this;
	}
}
