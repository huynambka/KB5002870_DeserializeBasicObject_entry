using System;

namespace Microsoft.SharePoint.Translation;

internal static class TranslationStateFieldIds
{
	internal static Guid JobId => new Guid("d5e67c73-de1d-484e-8463-61a1f35d56f2");

	internal static Guid StartTime => new Guid("9945a424-9a0f-46df-a39e-58d10f8135c1");

	internal static Guid EndTime => new Guid("06c9d16f-9b21-4b11-bc5e-710078bd8c37");

	internal static Guid UploadTime => new Guid("fc75d934-8851-4ab2-8513-562b7f4d223e");

	internal static Guid ExportTime => new Guid("ba67333c-6b3d-4221-a8d7-c9cf6ef85010");

	internal static Guid TranslationType => new Guid("8ee7c246-ccc6-4dd1-899b-76d954fb760c");

	internal static Guid TranslatorName => new Guid("c0c07065-b67a-4be6-b748-a488fa47aa2d");

	internal static Guid ExportingUser => new Guid("9227689d-eb22-4289-8b41-95989fc01114");

	internal static Guid ImportingUser => new Guid("1f8b0dc9-386a-4000-8f7a-26ef0bd40b16");

	internal static Guid ListName => new Guid("c208e2fb-4118-4071-8578-7e4c3f54ef62");

	internal static Guid WebName => new Guid("646812d3-77e7-4f5d-81cc-639724ee605f");

	internal static Guid ItemInformation => new Guid("65c899fb-85d9-4b80-922e-eae197f942fa");

	internal static Guid ExportJobSize => new Guid("29245799-3020-4559-b74d-847b7bc8508f");

	internal static Guid ImportJobSize => new Guid("87dd98b3-9580-4f52-bba5-a4c6ac94bf02");

	internal static Guid DownloadLink => new Guid("fe49a826-cdda-496a-91af-a820814383ec");

	internal static Guid Status => new Guid("c3c9851e-6139-479b-b3d2-2c7fb6f3bd29");

	internal static Guid TranslatedListUrl => new Guid("a4e65742-4a94-4190-99f9-676eec30f436");

	internal static Guid NumberOfItems => new Guid("6b9b4f94-88e9-4f5d-b05b-0afb8f6a0b2c");

	internal static Guid Errors => new Guid("633c23a4-1c00-4934-8850-04394ec25420");

	internal static Guid TermInformation => new Guid("cca3f38b-47d8-484f-8467-5d810006bff5");
}
