using System.Globalization;
using Cobalt;

namespace Microsoft.SharePoint;

internal static class SPFileStreamSchemaExtensions
{
	public static bool IsPreBeta1TaggingScheme(this SPFileStreamSchema schema)
	{
		return schema.GetHostBlobStoreSchema() == HostBlobStoreSchema.PreBeta1Tagging;
	}

	public static HostBlobStoreSchema GetHostBlobStoreSchema(this SPFileStreamSchema schema)
	{
		switch (schema & SPFileStreamSchema.HostBlobStoreSchemaMask)
		{
		case SPFileStreamSchema.FileSchemaNoStream:
			return HostBlobStoreSchema.PreBeta1Tagging;
		case SPFileStreamSchema.HostBlobStoreSchemaRtmTagging:
			return HostBlobStoreSchema.RtmTagging;
		default:
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Unknown host blob store schema in {0}", new object[1] { schema });
			throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, message);
		}
		}
	}

	public static CobaltFilePartition.Schema GetCobaltFileSchema(this SPFileStreamSchema schema)
	{
		switch (schema & SPFileStreamSchema.FileSchemaMask)
		{
		case SPFileStreamSchema.FileSchemaNoStream:
			return CobaltFilePartition.Schema.StreamBlobVirtual;
		case SPFileStreamSchema.FileSchemaNative:
			return CobaltFilePartition.Schema.StreamBlob;
		case SPFileStreamSchema.FileSchemaShredded:
			return CobaltFilePartition.Schema.ShreddedCobalt;
		default:
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Unknown file schema in {0}", new object[1] { schema });
			throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, message);
		}
		}
	}

	public static bool IsCellSchema(this SPFileStreamSchema schema)
	{
		return (schema & ~SPFileStreamSchema.CellSchemaMask) == 0;
	}

	public static bool GetCellSchemaIsGenericFda(this SPFileStreamSchema schema)
	{
		return (schema & SPFileStreamSchema.CellSchemaMask) == 0;
	}

	public static SPFileStreamSchema GetCellSchema(this SPFileStreamSchema schema)
	{
		return schema & SPFileStreamSchema.CellSchemaMask;
	}

	public static SPFileStreamSchema GetSPFileSchema(this SPFileStreamSchema schema)
	{
		return schema & SPFileStreamSchema.FileSchemaMask;
	}
}
