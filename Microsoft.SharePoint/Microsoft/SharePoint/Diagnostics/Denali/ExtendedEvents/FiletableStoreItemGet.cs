using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002825 RID: 10277
	internal sealed class FiletableStoreItemGet : SqlDenaliExtendedEvent
	{
		// Token: 0x17007507 RID: 29959
		// (get) Token: 0x06018406 RID: 99334 RVA: 0x0092279A File Offset: 0x0092099A
		// (set) Token: 0x06018407 RID: 99335 RVA: 0x009227A2 File Offset: 0x009209A2
		public uint CorrelationProcessId { get; set; }

		// Token: 0x17007508 RID: 29960
		// (get) Token: 0x06018408 RID: 99336 RVA: 0x009227AB File Offset: 0x009209AB
		// (set) Token: 0x06018409 RID: 99337 RVA: 0x009227B3 File Offset: 0x009209B3
		public uint CorrelationThreadId { get; set; }

		// Token: 0x17007509 RID: 29961
		// (get) Token: 0x0601840A RID: 99338 RVA: 0x009227BC File Offset: 0x009209BC
		// (set) Token: 0x0601840B RID: 99339 RVA: 0x009227C4 File Offset: 0x009209C4
		public uint CorrelationHandleId { get; set; }

		// Token: 0x1700750A RID: 29962
		// (get) Token: 0x0601840C RID: 99340 RVA: 0x009227CD File Offset: 0x009209CD
		// (set) Token: 0x0601840D RID: 99341 RVA: 0x009227D5 File Offset: 0x009209D5
		public uint CorrelationIrpId { get; set; }

		// Token: 0x1700750B RID: 29963
		// (get) Token: 0x0601840E RID: 99342 RVA: 0x009227DE File Offset: 0x009209DE
		// (set) Token: 0x0601840F RID: 99343 RVA: 0x009227E6 File Offset: 0x009209E6
		public uint CorrelationRequestId { get; set; }

		// Token: 0x1700750C RID: 29964
		// (get) Token: 0x06018410 RID: 99344 RVA: 0x009227EF File Offset: 0x009209EF
		// (set) Token: 0x06018411 RID: 99345 RVA: 0x009227F7 File Offset: 0x009209F7
		public uint FileContext { get; set; }

		// Token: 0x1700750D RID: 29965
		// (get) Token: 0x06018412 RID: 99346 RVA: 0x00922800 File Offset: 0x00920A00
		// (set) Token: 0x06018413 RID: 99347 RVA: 0x00922808 File Offset: 0x00920A08
		public ulong Duration { get; set; }

		// Token: 0x1700750E RID: 29966
		// (get) Token: 0x06018414 RID: 99348 RVA: 0x00922811 File Offset: 0x00920A11
		// (set) Token: 0x06018415 RID: 99349 RVA: 0x00922819 File Offset: 0x00920A19
		public DateTime StartTimestamp { get; set; }

		// Token: 0x1700750F RID: 29967
		// (get) Token: 0x06018416 RID: 99350 RVA: 0x00922822 File Offset: 0x00920A22
		// (set) Token: 0x06018417 RID: 99351 RVA: 0x0092282A File Offset: 0x00920A2A
		public DateTime EndTimestamp { get; set; }

		// Token: 0x17007510 RID: 29968
		// (get) Token: 0x06018418 RID: 99352 RVA: 0x00922833 File Offset: 0x00920A33
		// (set) Token: 0x06018419 RID: 99353 RVA: 0x0092283B File Offset: 0x00920A3B
		public FilestreamFiletableItemUsageMode UsageMode { get; set; }

		// Token: 0x17007511 RID: 29969
		// (get) Token: 0x0601841A RID: 99354 RVA: 0x00922844 File Offset: 0x00920A44
		// (set) Token: 0x0601841B RID: 99355 RVA: 0x0092284C File Offset: 0x00920A4C
		public bool CreateIfNotExists { get; set; }

		// Token: 0x17007512 RID: 29970
		// (get) Token: 0x0601841C RID: 99356 RVA: 0x00922855 File Offset: 0x00920A55
		// (set) Token: 0x0601841D RID: 99357 RVA: 0x0092285D File Offset: 0x00920A5D
		public bool IsCreatedNew { get; set; }

		// Token: 0x17007513 RID: 29971
		// (get) Token: 0x0601841E RID: 99358 RVA: 0x00922866 File Offset: 0x00920A66
		// (set) Token: 0x0601841F RID: 99359 RVA: 0x0092286E File Offset: 0x00920A6E
		public uint ItemAttributes { get; set; }

		// Token: 0x17007514 RID: 29972
		// (get) Token: 0x06018420 RID: 99360 RVA: 0x00922877 File Offset: 0x00920A77
		// (set) Token: 0x06018421 RID: 99361 RVA: 0x0092287F File Offset: 0x00920A7F
		public long FcbId { get; set; }

		// Token: 0x17007515 RID: 29973
		// (get) Token: 0x06018422 RID: 99362 RVA: 0x00922888 File Offset: 0x00920A88
		// (set) Token: 0x06018423 RID: 99363 RVA: 0x00922890 File Offset: 0x00920A90
		public uint PathComponentCount { get; set; }

		// Token: 0x17007516 RID: 29974
		// (get) Token: 0x06018424 RID: 99364 RVA: 0x00922899 File Offset: 0x00920A99
		// (set) Token: 0x06018425 RID: 99365 RVA: 0x009228A1 File Offset: 0x00920AA1
		public DateTime CreationTime { get; set; }

		// Token: 0x17007517 RID: 29975
		// (get) Token: 0x06018426 RID: 99366 RVA: 0x009228AA File Offset: 0x00920AAA
		// (set) Token: 0x06018427 RID: 99367 RVA: 0x009228B2 File Offset: 0x00920AB2
		public DateTime LastWriteTime { get; set; }

		// Token: 0x17007518 RID: 29976
		// (get) Token: 0x06018428 RID: 99368 RVA: 0x009228BB File Offset: 0x00920ABB
		// (set) Token: 0x06018429 RID: 99369 RVA: 0x009228C3 File Offset: 0x00920AC3
		public DateTime LastAccessTime { get; set; }

		// Token: 0x17007519 RID: 29977
		// (get) Token: 0x0601842A RID: 99370 RVA: 0x009228CC File Offset: 0x00920ACC
		// (set) Token: 0x0601842B RID: 99371 RVA: 0x009228D4 File Offset: 0x00920AD4
		public DateTime ChangeTime { get; set; }

		// Token: 0x1700751A RID: 29978
		// (get) Token: 0x0601842C RID: 99372 RVA: 0x009228DD File Offset: 0x00920ADD
		// (set) Token: 0x0601842D RID: 99373 RVA: 0x009228E5 File Offset: 0x00920AE5
		public uint Attributes { get; set; }

		// Token: 0x1700751B RID: 29979
		// (get) Token: 0x0601842E RID: 99374 RVA: 0x009228EE File Offset: 0x00920AEE
		// (set) Token: 0x0601842F RID: 99375 RVA: 0x009228F6 File Offset: 0x00920AF6
		public long EndOfFile { get; set; }

		// Token: 0x1700751C RID: 29980
		// (get) Token: 0x06018430 RID: 99376 RVA: 0x009228FF File Offset: 0x00920AFF
		// (set) Token: 0x06018431 RID: 99377 RVA: 0x00922907 File Offset: 0x00920B07
		public long AllocationSize { get; set; }

		// Token: 0x1700751D RID: 29981
		// (get) Token: 0x06018432 RID: 99378 RVA: 0x00922910 File Offset: 0x00920B10
		// (set) Token: 0x06018433 RID: 99379 RVA: 0x00922918 File Offset: 0x00920B18
		public string VolumeDeviceName { get; set; }

		// Token: 0x1700751E RID: 29982
		// (get) Token: 0x06018434 RID: 99380 RVA: 0x00922921 File Offset: 0x00920B21
		// (set) Token: 0x06018435 RID: 99381 RVA: 0x00922929 File Offset: 0x00920B29
		public string RelativePath { get; set; }

		// Token: 0x1700751F RID: 29983
		// (get) Token: 0x06018436 RID: 99382 RVA: 0x00922932 File Offset: 0x00920B32
		// (set) Token: 0x06018437 RID: 99383 RVA: 0x0092293A File Offset: 0x00920B3A
		public string Path { get; set; }

		// Token: 0x17007520 RID: 29984
		// (get) Token: 0x06018438 RID: 99384 RVA: 0x00922943 File Offset: 0x00920B43
		// (set) Token: 0x06018439 RID: 99385 RVA: 0x0092294B File Offset: 0x00920B4B
		public byte[] AncestorItemId { get; set; }

		// Token: 0x17007521 RID: 29985
		// (get) Token: 0x0601843A RID: 99386 RVA: 0x00922954 File Offset: 0x00920B54
		// (set) Token: 0x0601843B RID: 99387 RVA: 0x0092295C File Offset: 0x00920B5C
		public byte[] RetrievedItemId { get; set; }

		// Token: 0x17007522 RID: 29986
		// (get) Token: 0x0601843C RID: 99388 RVA: 0x00922965 File Offset: 0x00920B65
		public override string EventName
		{
			get
			{
				return "filestream.filetable_store_item_get";
			}
		}

		// Token: 0x0601843D RID: 99389 RVA: 0x0092296C File Offset: 0x00920B6C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CorrelationProcessId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CorrelationThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CorrelationHandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CorrelationIrpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.CorrelationRequestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileContext = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.UsageMode = (FilestreamFiletableItemUsageMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.CreateIfNotExists = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.IsCreatedNew = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ItemAttributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.FcbId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.PathComponentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.LastAccessTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.ChangeTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.Attributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.EndOfFile = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.AllocationSize = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 22:
				this.VolumeDeviceName = value;
				return;
			case 23:
				this.RelativePath = value;
				return;
			case 24:
				this.Path = value;
				return;
			case 25:
				this.AncestorItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 26:
				this.RetrievedItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
