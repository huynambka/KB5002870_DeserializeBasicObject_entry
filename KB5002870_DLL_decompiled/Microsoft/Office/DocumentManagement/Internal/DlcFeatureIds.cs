using System;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.Office.DocumentManagement.Internal;

internal class DlcFeatureIds : DlcFeatureIds
{
	public static readonly Guid EDiscoveryDataLossPrevention = new Guid("BB7281BD-CE15-4D6D-8B62-733F98133414");

	public static readonly Guid DocSet = new Guid("3BAE86A2-776D-499d-9DB8-FA4CDC7884F8");

	public static readonly Guid DocumentRouting = new Guid("7AD5272A-2694-4349-953E-EA5EF290E97C");

	public static readonly Guid DocumentRoutingResources = new Guid("0C8A9A47-22A9-4798-82F1-00E62A96006E");

	public static readonly Guid EDiscoveryCaseResources = new Guid("E8C02A2A-9010-4F98-AF88-6668D59F91A7");

	public static readonly Guid EDiscoveryConsole = new Guid("250042B9-1AAD-4B56-A8A6-69D9FE1C8C2C");

	public static readonly Guid TimeBasedHoldConsole = new Guid("0D9DDB94-85CC-48C3-92AD-AC22353EC5F9");

	public static readonly Guid EmailRouting = new Guid("D44A1358-E800-47e8-8180-ADF2D0F77543");

	public static readonly Guid FileDialogPostProcessor = new Guid("F68E6D4E-383A-4c8d-BA4D-D2139F164281");

	public static readonly Guid InPlaceRecords = new Guid("DA2E115B-07E4-49d9-BB2C-35E93BB9FCA9");

	public static readonly Guid Holds = new Guid("9E56487C-795A-4077-9425-54A1ECB84282");

	public static readonly Guid ListPolicy = new Guid("063C26FA-3CCC-4180-8A84-B6F98E991DF3");

	public static readonly Guid MetadataNav = new Guid("7201D6A4-A5D3-49A1-8C19-19C4BAC6E668");

	public static readonly Guid Preservation = new Guid("BFC789AA-87BA-4d79-AFC7-0C7E45DAE01A");

	public static readonly Guid ProjectPolicy = new Guid("2FCD5F8A-26B7-4a6a-9755-918566DBA90A");

	public static readonly Guid RecordResources = new Guid("5BCCB9A4-B903-4fd1-8620-B795FA33C9BA");

	public static readonly Guid RecordsCenterConfig = new Guid("E0A45587-1069-46bd-BF05-8C8DB8620B08");

	public static readonly Guid RMTenantAdmin = new Guid("B5EF96CB-D714-41da-B66C-CE3517034C21");

	public static readonly Guid QueryBasedPreservation = new Guid("D9742165-B024-4713-8653-851573B9DFBD");

	public static readonly Guid SPOMarker = new Guid("69FEDCE4-714A-4ed7-A79D-F1437E2111F7");

	public static readonly Guid TranslationManagement = new Guid("29D85C25-170C-4df9-A641-12DB0B9D4130");

	public static readonly Guid VideoAndRichMedia = new Guid("6E1E5426-2EBD-4871-8027-C5CA86371EAD");

	public static readonly Guid VideoProcessing = new Guid("EEA80D3E-0A2C-43D6-BFBF-2F822142B8D0");

	protected DlcFeatureIds()
	{
	}
}
