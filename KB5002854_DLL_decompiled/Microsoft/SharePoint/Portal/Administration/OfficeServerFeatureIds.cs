using System;

namespace Microsoft.SharePoint.Portal.Administration;

internal class OfficeServerFeatureIds
{
	internal static Guid[] StandardWebApplicationFeatureIds = new Guid[5]
	{
		new Guid("4F56F9FA-51A0-420c-B707-63ECBB494DB1"),
		new Guid("3A4CE811-6FE0-4e97-A6AE-675470282CF2"),
		new Guid("BC29E863-AE07-4674-BD83-2C6D0AA5623F"),
		new Guid("4750C984-7721-4feb-BE61-C660C6190D43"),
		new Guid("65B53AAF-4754-46D7-BB5B-7ED4CF5564E1")
	};

	internal static Guid[] StandardSiteFeatureIds = new Guid[16]
	{
		new Guid("B21B090C-C796-4b0f-AC0F-7EF1659C20AE"),
		new Guid("B50E3104-6812-424F-A011-CC90E6327318"),
		new Guid("3BAE86A2-776D-499d-9DB8-FA4CDC7884F8"),
		new Guid("A942A218-FA43-4d11-9D85-C01E3E3A37CB"),
		new Guid("C85E5759-F323-4EFB-B548-443D2216EFB5"),
		new Guid("DA2E115B-07E4-49d9-BB2C-35E93BB9FCA9"),
		new Guid("063C26FA-3CCC-4180-8A84-B6F98E991DF3"),
		new Guid("F6924D36-2FA8-4f0b-B16D-06B7250180FA"),
		new Guid("367B94A9-4A15-42BA-B4A2-32420363E018"),
		new Guid("02464C6A-9D07-4F30-BA04-E9035CF54392"),
		new Guid("B5934F65-A844-4e67-82E5-92F66AAFE912"),
		new Guid("EAF6A128-0482-4F71-9A2F-B1C650680E77"),
		new Guid("6C09612B-46AF-4B2F-8DFC-59185C962A29"),
		new Guid("C4773DE6-BA70-4583-B751-2A7B1DC67E3A"),
		new Guid("C6561405-EA03-40A9-A57F-F25472942A22"),
		new Guid("C04234F4-13B8-4462-9108-B4F5159BEAE6")
	};

	internal static Guid[] StandardWebFeatureIds = new Guid[11]
	{
		new Guid("99FE402E-89A0-45aa-9163-85342E865DC8"),
		new Guid("7AD5272A-2694-4349-953E-EA5EF290E97C"),
		new Guid("D44A1358-E800-47e8-8180-ADF2D0F77543"),
		new Guid("9E56487C-795A-4077-9425-54A1ECB84282"),
		new Guid("7201D6A4-A5D3-49A1-8C19-19C4BAC6E668"),
		new Guid("38F08E1E-8224-4485-82C5-106AF2521502"),
		new Guid("6FF606DE-CC17-456e-A84C-1CCFB1C06439"),
		new Guid("DDDC0D9B-AAFF-44ee-943B-8FB501411B86"),
		new Guid("D250636F-0A26-4019-8425-A5232D592C01"),
		new Guid("94C94CA6-B32F-4da9-A9E3-1F3D343D7ECB"),
		new Guid("29D85C25-170C-4df9-A641-12DB0B9D4130")
	};

	internal static Guid[] EnterpriseWebApplicationFeatureIds = new Guid[1]
	{
		new Guid("0EA1C3B6-6AC0-44aa-9F3F-05E8DBE6D70B")
	};

	internal static Guid[] EnterpriseSiteFeatureIds = new Guid[1]
	{
		new Guid("8581A8A7-CF16-4770-AC54-260265DDB0B2")
	};

	internal static Guid[] EnterpriseWebFeatureIds = new Guid[1]
	{
		new Guid("0806D127-06E6-447a-980E-2E90B03101B8")
	};
}
