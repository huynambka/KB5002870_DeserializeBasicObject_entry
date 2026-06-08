using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal static class DelveSkuConstants
{
	public const string CapabilityStatus = "enabled";

	public static readonly Dictionary<Guid, string> SharePointEntServicePlan = new Dictionary<Guid, string> { 
	{
		new Guid("5dbe027f-2339-4123-9542-606e4d348a72"),
		"SHAREPOINTENTERPRISE"
	} };

	public static readonly Dictionary<Guid, string> DelveEnabledSkus = new Dictionary<Guid, string>
	{
		{
			new Guid("5efa2fc4-e7b9-4b01-aff8-bb6c03357173"),
			"ACADEMYPACK_B_PILOT"
		},
		{
			new Guid("99d3b53b-4314-49da-aabc-4f4a7c047cac"),
			"ACADEMYPACK_PILOT"
		},
		{
			new Guid("189a915c-fe4f-4ffa-bde4-85b9628d07a0"),
			"DEVELOPERPACK"
		},
		{
			new Guid("38d4f532-d151-4dba-a2f8-a896ecf9043f"),
			"DEVELOPERPACK_B_PILOT"
		},
		{
			new Guid("ee810e98-ad50-46e9-b4f2-9ac838989150"),
			"DEVELOPERPACK_GOV"
		},
		{
			new Guid("b5863444-7b6e-4125-82d3-c9940be38219"),
			"DEVELOPERPACK_PILOT"
		},
		{
			new Guid("3d709265-4b24-43af-87f7-305782970055"),
			"DEVPACK_B_PILOT"
		},
		{
			new Guid("3b6ee2ce-a36d-4aed-a752-43335ecd33b5"),
			"EDUPACK_FACULTY"
		},
		{
			new Guid("ef65e90c-3a3a-4494-809c-58f3668fa4f9"),
			"EDUPACK_STUDENT"
		},
		{
			new Guid("6fd2c87f-b296-42f0-b197-1e91e994b900"),
			"ENTERPRISEPACK"
		},
		{
			new Guid("2eb4ba84-035b-42d6-8ebb-827c0f09bb72"),
			"ENTERPRISEPACK_B_PILOT"
		},
		{
			new Guid("f5a9147f-b4f8-4924-a9f0-8fadaac4982f"),
			"ENTERPRISEPACK_EDULRG"
		},
		{
			new Guid("e4fa3838-3d01-42df-aa28-5e0a4c68604b"),
			"ENTERPRISEPACK_FACULTY"
		},
		{
			new Guid("eed7a755-c6cf-49b1-ace3-32eb3627c498"),
			"ENTERPRISEPACK_FACULTY_DE"
		},
		{
			new Guid("535a3a29-c5f0-42fe-8215-d3b9e1f38c4a"),
			"ENTERPRISEPACK_GOV"
		},
		{
			new Guid("b33ff485-9025-4323-92d7-d5f6cee2168c"),
			"ENTERPRISEPACK_DE"
		},
		{
			new Guid("ba213450-6e5b-4569-83d3-5b6bd4aa9cd7"),
			"ENTERPRISEPACK_PILOT"
		},
		{
			new Guid("8fc2205d-4e51-4401-97f0-5c89ef1aafbb"),
			"ENTERPRISEPACK_STUDENT"
		},
		{
			new Guid("678e0149-1118-47cd-a65f-88f8ad1bb87e"),
			"ENTERPRISEPACK_STUDENT_DE"
		},
		{
			new Guid("e578b273-6db4-4691-bba0-8d691f4da603"),
			"ENTERPRISEPACKPLUS_FACULTY"
		},
		{
			new Guid("98b6e773-24d4-4c0d-a968-6e787a1f8204"),
			"ENTERPRISEPACKPLUS_STUDENT"
		},
		{
			new Guid("476aad1e-7a7f-473c-9d20-35665a5cbd4f"),
			"ENTERPRISEPACKPLUS_STUUSEBNFT"
		},
		{
			new Guid("074d176f-8bae-4128-9225-6a4d0bb7430f"),
			"ENTERPRISEPACKLRG"
		},
		{
			new Guid("1908916a-464c-44c1-8f86-55f260ed9643"),
			"ENTERPRISEPACKWITHOUTPROPLUS"
		},
		{
			new Guid("24aebea8-7fac-48d0-8750-de4ee1fde205"),
			"ENTERPRISEPACKWITHOUTPROPLUS_GOV"
		},
		{
			new Guid("b3c2a9eb-4eba-40bb-a180-f7e645c4c9a3"),
			"ENTERPRISEPACKWITHOUTPROPLUS_DE"
		},
		{
			new Guid("c7df2760-2c81-4ef7-b578-5b5392b571df"),
			"ENTERPRISEPREMIUM"
		},
		{
			new Guid("3f5eafd4-7a09-49e4-aba2-1e780aeb3561"),
			"ENTERPRISEPREMIUM_BACKFILLTEST"
		},
		{
			new Guid("8900a2c0-edba-4079-bdf3-b276e293b6a8"),
			"ENTERPRISEPREMIUM_GOV"
		},
		{
			new Guid("a4585165-0533-458a-97e3-c400570268c4"),
			"ENTERPRISEPREMIUM_FACULTY"
		},
		{
			new Guid("6d885561-5146-4711-9595-d33d07a18900"),
			"ENTERPRISEPREMIUM_NOPBIPBX"
		},
		{
			new Guid("2f105cc2-c2c1-435b-a955-c5e82156c05d"),
			"ENTERPRISEPREMIUM_NOPBIPBX_GOV"
		},
		{
			new Guid("26d45bd9-adf1-46cd-a9e1-51e9a5524128"),
			"ENTERPRISEPREMIUM_NOPSTNCONF"
		},
		{
			new Guid("8ffa5c02-3de3-4bf7-8a0f-8271c4e2b63b"),
			"ENTERPRISEPREMIUM_NOPSTNCONF_GOV"
		},
		{
			new Guid("9a320620-ca3d-4705-a79d-27c135c96e05"),
			"ENTERPRISEPREMIUM_NOPSTNCONF_FACULTY"
		},
		{
			new Guid("1341559b-49df-443c-8e79-fa604fed2d82"),
			"ENTERPRISEPREMIUM_NOPSTNCONF_NOPBI_GOV"
		},
		{
			new Guid("1164451b-e2e5-4c9e-8fa6-e5122d90dbdc"),
			"ENTERPRISEPREMIUM_NOPSTNCONF_STUDENT"
		},
		{
			new Guid("bc86c9cd-3058-43ba-9972-141678675ac1"),
			"ENTERPRISEPREMIUM_NOPSTNCONF_STUUSEBNFT"
		},
		{
			new Guid("ee656612-49fa-43e5-b67e-cb1fdf7699df"),
			"ENTERPRISEPREMIUM_STUDENT"
		},
		{
			new Guid("f6e603f1-1a6d-4d32-a730-34b809cb9731"),
			"ENTERPRISEPREMIUM_STUUSEBNFT"
		},
		{
			new Guid("1392051d-0cb9-4b7a-88d5-621fee5e8711"),
			"ENTERPRISEWITHSCAL"
		},
		{
			new Guid("16732e85-c0e3-438e-a82f-71f39cbe2acb"),
			"ENTERPRISEWITHSCAL_FACULTY"
		},
		{
			new Guid("06c4934b-b369-4009-b113-aa3aaa1995e6"),
			"ENTERPRISEWITHSCAL_GOV"
		},
		{
			new Guid("5419c1fe-05a8-41c5-aa18-63b954411d59"),
			"ENTERPRISEWITH_SCAL_GOV"
		},
		{
			new Guid("784ffd5c-ed90-4fc5-a8d3-00db0f74ae40"),
			"ENTERPRISEWITHSCAL_DE"
		},
		{
			new Guid("05e8cabf-68b5-480f-a930-2143d472d959"),
			"ENTERPRISEWITHSCAL_STUDENT"
		},
		{
			new Guid("24fd7e37-3c0c-409b-a5c6-8dce944c6ced"),
			"ENTERPRISEWITHSCAL_VOICECONF"
		},
		{
			new Guid("b865e169-24fb-4d7c-926e-c557a48080b6"),
			"ENTERPRISEWITHSCALWITHOUTPROPLUS"
		},
		{
			new Guid("cc2caa35-67d8-4f58-ad98-5c032df0f4ba"),
			"ENTERPRISEWITHSCALWITHOUTPROPLUS_GOV"
		},
		{
			new Guid("bd09678e-b83c-4d3f-aaba-3dad4abd128b"),
			"LITEPACK"
		},
		{
			new Guid("fc14ec4a-4169-49a4-a51e-2c852931814b"),
			"LITEPACK_P2"
		},
		{
			new Guid("f29c0879-6886-4e6c-b713-519e9f62051e"),
			"LITEPACK_P2_B_PILOT"
		},
		{
			new Guid("4b590615-0888-425a-a965-b3bf7789848d"),
			"M365EDU_A3_FACULTY"
		},
		{
			new Guid("7cfd9a2b-e110-4c39-bf20-c6a3f36a3121"),
			"M365EDU_A3_STUDENT"
		},
		{
			new Guid("18250162-5d87-4436-a834-d795c15c80f3"),
			"M365EDU_A3_STUUSEBNFT"
		},
		{
			new Guid("e97c048c-37a4-45fb-ab50-922fbf07a370"),
			"M365EDU_A5_FACULTY"
		},
		{
			new Guid("46c119d4-0379-4a9d-85e4-97c66d3f909e"),
			"M365EDU_A5_STUDENT"
		},
		{
			new Guid("31d57bc7-3a05-4867-ab53-97a17835a411"),
			"M365EDU_A5_STUUSEBNFT"
		},
		{
			new Guid("65200ac3-f927-4407-a3d5-c63562dff461"),
			"M365EDU_A5_NOPSTNCONF_FACULTY"
		},
		{
			new Guid("a25c01ce-bab1-47e9-a6d0-ebe939b99ff9"),
			"M365EDU_A5_NOPSTNCONF_STUDENT"
		},
		{
			new Guid("81441ae1-0b31-4185-a6c0-32b6b84d419f"),
			"M365EDU_A5_NOPSTNCONF_STUUSEBNFT"
		},
		{
			new Guid("04a7fb0d-32e0-4241-b4f5-3f7618cd1162"),
			"MIDSIZEPACK"
		},
		{
			new Guid("9f712121-70a1-4439-953b-4cb08f275f5f"),
			"MIDSIZEPACK_LEGACY"
		},
		{
			new Guid("67194f98-bc21-4890-b4c7-04a594c6b87b"),
			"MIDSIZEPACKWITHEXCHANGEARCHIVE_ADDON"
		},
		{
			new Guid("094e7854-93fc-4d55-b2c0-3ab5369ebdc1"),
			"O365_BUSINESS"
		},
		{
			new Guid("3b555118-da6a-4418-894f-7df1e2096870"),
			"O365_BUSINESS_ESSENTIALS"
		},
		{
			new Guid("fd5c3bf4-824f-4639-a05b-40f9bbc05a09"),
			"O365_BUSINESS_IW"
		},
		{
			new Guid("f245ecc8-75af-4f8e-b61f-27d8114de5f3"),
			"O365_BUSINESS_PREMIUM"
		},
		{
			new Guid("b214fe43-f5a3-4703-beeb-fa97188220fc"),
			"SMB_BUSINESS"
		},
		{
			new Guid("ac5cef5d-921b-4f97-9ef3-c99076e5470f"),
			"SMB_BUSINESS_PREMIUM"
		},
		{
			new Guid("dab7782a-93b1-4074-8bb1-0e61318bea0b"),
			"SMB_BUSINESS_ESSENTIALS"
		},
		{
			new Guid("cbdc14ab-d96c-4c30-b9f4-6ada7cdc1d46"),
			"SPB"
		},
		{
			new Guid("05e9a617-0261-4cee-bb44-138d3ef5d965"),
			"SPE_E3"
		},
		{
			new Guid("06ebc4ee-1bb5-47dd-8120-11324bc54e06"),
			"SPE_E5"
		},
		{
			new Guid("cd2925a3-5076-4233-8931-638a8c94f773"),
			"SPE_E5_NOPSTNCONF"
		},
		{
			new Guid("18181a46-0d4e-45cd-891e-60aabd171b4e"),
			"STANDARDPACK"
		},
		{
			new Guid("a19037fc-48b4-4d57-b079-ce44b7832473"),
			"STANDARDPACK_FACULTY"
		},
		{
			new Guid("3f4babde-90ec-47c6-995d-d223749065d1"),
			"STANDARDPACK_GOV"
		},
		{
			new Guid("bc19b96b-acbd-4cc0-8cb4-ebec7313f446"),
			"STANDARDPACK_DE"
		},
		{
			new Guid("d37ba356-38c5-4c82-90da-3d714f72a382"),
			"STANDARDPACK_STUDENT"
		},
		{
			new Guid("6e8353b7-3362-4039-a52f-d57677ca187f"),
			"STANDARDPACKWITHEXCHANGEARCHIVE_ADDON"
		},
		{
			new Guid("6634e0ce-1a9f-428c-a498-f84ec7b8aa2e"),
			"STANDARDWOFFPACK"
		},
		{
			new Guid("94763226-9b3c-4e75-a931-5c89701abe66"),
			"STANDARDWOFFPACK_FACULTY"
		},
		{
			new Guid("884e415c-1efb-4eba-9295-36bbd3148e99"),
			"STANDARDWOFFPACK_FACULTY_DE"
		},
		{
			new Guid("4c56dad4-97cb-4174-ab07-78e0275df6da"),
			"STANDARDWOFFPACK_GOV"
		},
		{
			new Guid("78e66a63-337a-4a9a-8959-41c6654dfb56"),
			"STANDARDWOFFPACK_IW_FACULTY"
		},
		{
			new Guid("e82ae690-a2d5-4d76-8d30-7c6e01e6022e"),
			"STANDARDWOFFPACK_IW_STUDENT"
		},
		{
			new Guid("314c4481-f395-4525-be8b-2ec4bb1e9d91"),
			"STANDARDWOFFPACK_STUDENT"
		},
		{
			new Guid("bf5fb1bd-84f4-48f8-97e8-c5db6ea1cd49"),
			"STANDARDWOFFPACK_STUDENT_DE"
		}
	};

	public static readonly Dictionary<Guid, string> SharePointServicePlans = new Dictionary<Guid, string>
	{
		{
			new Guid("50b0dd1a-f15f-467f-b621-59a02912fcf9"),
			"OFFICE_PRO_PLUS_SUBSCRIPTION_SMBIZ_B_PILOT"
		},
		{
			new Guid("a361d6e2-509e-4e25-a8ad-950060064ef4"),
			"SHAREPOINT_S_DEVELOPER"
		},
		{
			new Guid("828c2b6a-bf85-4103-bbc7-d22d36d7dec5"),
			"SHAREPOINT_S_DEVELOPER_B_PILOT"
		},
		{
			new Guid("6c1e1afb-e231-4bff-abf2-5c93e271f694"),
			"SHAREPOINT_S_DEVELOPER_GOV"
		},
		{
			new Guid("6bfc447a-7497-43af-9561-3ee81260e2b1"),
			"SHAREPOINT_S_DEVELOPER_PILOT"
		},
		{
			new Guid("32c173cd-bbde-4b64-a45c-6234f756e1b2"),
			"SHAREPOINT_S_ENTERPRISE_B_PILOT"
		},
		{
			new Guid("ae978e94-23ef-4c3b-8cd0-ba576f9c455c"),
			"SHAREPOINT_S_ENTERPRISE_PILOT"
		},
		{
			new Guid("aeaf2f0f-7d48-4dd4-a498-dde2f12cc9f4"),
			"SHAREPOINT_L_PROFESSIONAL_B_PILOT"
		},
		{
			new Guid("b1aeb897-3a19-46e2-8c27-a609413cf193"),
			"SHAREPOINTDESKLESS_GOV"
		},
		{
			new Guid("5dbe027f-2339-4123-9542-606e4d348a72"),
			"SHAREPOINTENTERPRISE"
		},
		{
			new Guid("63038b2c-28d0-45f6-bc36-33062963b498"),
			"SHAREPOINTENTERPRISE_EDU"
		},
		{
			new Guid("3f804828-b016-40cd-be71-fb1368e8dcbb"),
			"SHAREPOINTENTERPRISE_EDULRG"
		},
		{
			new Guid("153f85dd-d912-4762-af6c-d6e0fb4f6692"),
			"SHAREPOINTENTERPRISE_GOV"
		},
		{
			new Guid("6b5b6a67-fc72-4a1f-a2b5-beecf05de761"),
			"SHAREPOINTENTERPRISE_MIDMARKET"
		},
		{
			new Guid("6fc31d91-cb7f-45ad-885a-bb357a2c98b5"),
			"SHAREPOINTENTERPRISELRG"
		},
		{
			new Guid("a1f3d0a8-84c0-4ae0-bae4-685917b8ab48"),
			"SHAREPOINTLITE"
		},
		{
			new Guid("c7699d2e-19aa-44de-8edf-1736da088ca1"),
			"SHAREPOINTSTANDARD"
		},
		{
			new Guid("0a4983bb-d3e5-4a09-95d8-b2d0127b3df5"),
			"SHAREPOINTSTANDARD_EDU"
		},
		{
			new Guid("5dba4eee-6994-480c-88d5-44c9c1de647e"),
			"SHAREPOINTSTANDARD_EDU_B_PILOT"
		},
		{
			new Guid("639e4bc2-37bc-4ec9-8e4a-280d9dbf8649"),
			"SHAREPOINTSTANDARD_EDU_PILOT"
		},
		{
			new Guid("f9c43823-deb4-46a8-aa65-8b551f0c4f8a"),
			"SHAREPOINTSTANDARD_GOV"
		}
	};

	public static readonly Dictionary<Guid, string> WeveServicePlans = new Dictionary<Guid, string>
	{
		{
			new Guid("34c0d7a0-a70f-4668-9238-47f9fc208882"),
			"Exchange Analytics"
		},
		{
			new Guid("208120d1-9adb-4daf-8c22-816bd5d237e7"),
			"Exchange Analytics Gov"
		}
	};

	public static readonly Dictionary<Guid, string> SkypeForBusinessServicePlan = new Dictionary<Guid, string>
	{
		{
			new Guid("448898aa-3ae7-478c-b49a-1fac7a8a35cf"),
			"MCOBASIC"
		},
		{
			new Guid("afc06cb0-b4f4-4473-8286-d644f70d8faf"),
			"MCOIMP"
		},
		{
			new Guid("8a9f17f1-5872-44e8-9b11-3caade9dc90f"),
			"MCOIMP_GOV"
		},
		{
			new Guid("70710b6b-3ab4-4a38-9f6d-9f169461650a"),
			"MCOLITE"
		},
		{
			new Guid("0feaeb32-d00e-4d66-bd5a-43b5b83db82c"),
			"MCOSTANDARD"
		},
		{
			new Guid("a31ef4a2-f787-435e-8335-e47eb0cafc94"),
			"MCOSTANDARD_GOV"
		},
		{
			new Guid("b2669e95-76ef-4e7e-a367-002f60a39f3e"),
			"MCOSTANDARD_MIDMARKET"
		}
	};

	public static Guid GetKnownDelveEnabledSku()
	{
		return new Guid("c7df2760-2c81-4ef7-b578-5b5392b571df");
	}

	public static Guid GetKnownSharePointServicePlan()
	{
		return new Guid("5dbe027f-2339-4123-9542-606e4d348a72");
	}
}
