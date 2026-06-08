namespace Microsoft.SharePoint.Applications.GroupBoard;

internal static class ContentTypeId
{
	private const string c_Schedule = "0x0102007dbdc1392eaf4ebbbf99e41d8922b264";

	private const string c_Reservations = "0x0102004f51efdea49c49668ef9c6744c8cf87d";

	private const string c_ScheduleAndReservations = "0x01020072bb2a38f0db49c3a96cf4fa85529956";

	private const string c_Resource = "0x01004c9f4486fbf54864a7b0a33d02ad19b1";

	private const string c_ResourceGroup = "0x0100ca13f2f8d61541b180952dfb25e3e8e4";

	private const string c_CallTracking = "0x0100807fbac5eb8a4653b8d24775195b5463";

	private const string c_Circulation = "0x01000f389e14c9ce4ce486270b9d4713a5d6";

	private const string c_OfficialNotice = "0x01007ce30dd1206047728bafd1c39a850120";

	private const string c_Holiday = "0x01009be2ab5291bf4c1a986910bd278e4f18";

	private const string c_TimeCard = "0x0100c30dda8edb2e434ea22d793d9ee42058";

	private const string c_Whereabouts = "0x0100fbeee6f0c500489b99cda6bb16c398f7";

	private const string c_IMEDictionaryItem = "0x010018f21907ed4e401cb4f14422abc65304";

	public static SPContentTypeId Schedule => new SPContentTypeId("0x0102007dbdc1392eaf4ebbbf99e41d8922b264");

	public static SPContentTypeId Reservations => new SPContentTypeId("0x0102004f51efdea49c49668ef9c6744c8cf87d");

	public static SPContentTypeId ScheduleAndReservations => new SPContentTypeId("0x01020072bb2a38f0db49c3a96cf4fa85529956");

	public static SPContentTypeId Resource => new SPContentTypeId("0x01004c9f4486fbf54864a7b0a33d02ad19b1");

	public static SPContentTypeId ResourceGroup => new SPContentTypeId("0x0100ca13f2f8d61541b180952dfb25e3e8e4");

	public static SPContentTypeId CallTracking => new SPContentTypeId("0x0100807fbac5eb8a4653b8d24775195b5463");

	public static SPContentTypeId Circulation => new SPContentTypeId("0x01000f389e14c9ce4ce486270b9d4713a5d6");

	public static SPContentTypeId OfficialNotice => new SPContentTypeId("0x01007ce30dd1206047728bafd1c39a850120");

	public static SPContentTypeId Holiday => new SPContentTypeId("0x01009be2ab5291bf4c1a986910bd278e4f18");

	public static SPContentTypeId TimeCard => new SPContentTypeId("0x0100c30dda8edb2e434ea22d793d9ee42058");

	public static SPContentTypeId Whereabouts => new SPContentTypeId("0x0100fbeee6f0c500489b99cda6bb16c398f7");

	public static SPContentTypeId IMEDictionaryItem => new SPContentTypeId("0x010018f21907ed4e401cb4f14422abc65304");
}
