using System;
using System.Globalization;
using Cobalt;

namespace Microsoft.SharePoint
{
	// Token: 0x02001467 RID: 5223
	internal static class SPFileStreamSchemaExtensions
	{
		// Token: 0x0600D28F RID: 53903 RVA: 0x005391A7 File Offset: 0x005373A7
		public static bool IsPreBeta1TaggingScheme(this SPFileStreamSchema schema)
		{
			return schema.GetHostBlobStoreSchema() == HostBlobStoreSchema.PreBeta1Tagging;
		}

		// Token: 0x0600D290 RID: 53904 RVA: 0x005391B4 File Offset: 0x005373B4
		public static HostBlobStoreSchema GetHostBlobStoreSchema(this SPFileStreamSchema schema)
		{
			SPFileStreamSchema spfileStreamSchema = schema & SPFileStreamSchema.HostBlobStoreSchemaMask;
			if (spfileStreamSchema == SPFileStreamSchema.FileSchemaNoStream)
			{
				return HostBlobStoreSchema.PreBeta1Tagging;
			}
			if (spfileStreamSchema != SPFileStreamSchema.HostBlobStoreSchemaRtmTagging)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Unknown host blob store schema in {0}", new object[] { schema });
				throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, text);
			}
			return HostBlobStoreSchema.RtmTagging;
		}

		// Token: 0x0600D291 RID: 53905 RVA: 0x00539204 File Offset: 0x00537404
		public static CobaltFilePartition.Schema GetCobaltFileSchema(this SPFileStreamSchema schema)
		{
			switch ((byte)(schema & SPFileStreamSchema.FileSchemaMask))
			{
			case 0:
				return CobaltFilePartition.Schema.StreamBlobVirtual;
			case 1:
				return CobaltFilePartition.Schema.StreamBlob;
			case 2:
				return CobaltFilePartition.Schema.ShreddedCobalt;
			default:
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Unknown file schema in {0}", new object[] { schema });
				throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, text);
			}
			}
		}

		// Token: 0x0600D292 RID: 53906 RVA: 0x00539259 File Offset: 0x00537459
		public static bool IsCellSchema(this SPFileStreamSchema schema)
		{
			return (byte)(schema & ~SPFileStreamSchema.CellSchemaMask) == 0;
		}

		// Token: 0x0600D293 RID: 53907 RVA: 0x00539266 File Offset: 0x00537466
		public static bool GetCellSchemaIsGenericFda(this SPFileStreamSchema schema)
		{
			return (byte)(schema & SPFileStreamSchema.CellSchemaMask) == 0;
		}

		// Token: 0x0600D294 RID: 53908 RVA: 0x00539270 File Offset: 0x00537470
		public static SPFileStreamSchema GetCellSchema(this SPFileStreamSchema schema)
		{
			return schema & SPFileStreamSchema.CellSchemaMask;
		}

		// Token: 0x0600D295 RID: 53909 RVA: 0x00539277 File Offset: 0x00537477
		public static SPFileStreamSchema GetSPFileSchema(this SPFileStreamSchema schema)
		{
			return schema & SPFileStreamSchema.FileSchemaMask;
		}
	}
}
