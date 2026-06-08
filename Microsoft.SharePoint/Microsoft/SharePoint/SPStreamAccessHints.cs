using System;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200143A RID: 5178
	internal class SPStreamAccessHints
	{
		// Token: 0x0600CFC8 RID: 53192 RVA: 0x0052B2BB File Offset: 0x005294BB
		public SPStreamAccessHints(SPStreamUpdateMode updateModeHint = SPStreamUpdateMode.Unknown, SPStreamReadMode readModeHint = SPStreamReadMode.Unknown, uint readLatencyPriority = 4294967295U, SPInterval readRange = null)
		{
			this.UpdateModeHint = updateModeHint;
			this.ReadModeHint = readModeHint;
			this.ReadLatencyPriority = readLatencyPriority;
			this.ReadRange = readRange;
		}

		// Token: 0x17003F1D RID: 16157
		// (get) Token: 0x0600CFC9 RID: 53193 RVA: 0x0052B2E0 File Offset: 0x005294E0
		// (set) Token: 0x0600CFCA RID: 53194 RVA: 0x0052B2E8 File Offset: 0x005294E8
		public SPStreamUpdateMode UpdateModeHint { get; private set; }

		// Token: 0x17003F1E RID: 16158
		// (get) Token: 0x0600CFCB RID: 53195 RVA: 0x0052B2F1 File Offset: 0x005294F1
		// (set) Token: 0x0600CFCC RID: 53196 RVA: 0x0052B2F9 File Offset: 0x005294F9
		public SPStreamReadMode ReadModeHint { get; private set; }

		// Token: 0x17003F1F RID: 16159
		// (get) Token: 0x0600CFCD RID: 53197 RVA: 0x0052B302 File Offset: 0x00529502
		// (set) Token: 0x0600CFCE RID: 53198 RVA: 0x0052B30A File Offset: 0x0052950A
		public SPInterval ReadRange { get; private set; }

		// Token: 0x17003F20 RID: 16160
		// (get) Token: 0x0600CFCF RID: 53199 RVA: 0x0052B313 File Offset: 0x00529513
		// (set) Token: 0x0600CFD0 RID: 53200 RVA: 0x0052B31B File Offset: 0x0052951B
		public uint ReadLatencyPriority { get; private set; }

		// Token: 0x0600CFD1 RID: 53201 RVA: 0x0052B324 File Offset: 0x00529524
		public StreamAccessHints ToCobaltStreamAccessHints()
		{
			StreamUpdateMode streamUpdateMode;
			switch (this.UpdateModeHint)
			{
			default:
				streamUpdateMode = StreamUpdateMode.Unknown;
				break;
			case SPStreamUpdateMode.Random:
				streamUpdateMode = StreamUpdateMode.Random;
				break;
			case SPStreamUpdateMode.Never:
				streamUpdateMode = StreamUpdateMode.Never;
				break;
			case SPStreamUpdateMode.Replaced:
				streamUpdateMode = StreamUpdateMode.Replaced;
				break;
			case SPStreamUpdateMode.Append:
				streamUpdateMode = StreamUpdateMode.Append;
				break;
			}
			StreamReadMode streamReadMode;
			switch (this.ReadModeHint)
			{
			default:
				streamReadMode = StreamReadMode.Unknown;
				break;
			case SPStreamReadMode.Random:
				streamReadMode = StreamReadMode.Random;
				break;
			case SPStreamReadMode.Sequential:
				streamReadMode = StreamReadMode.Sequential;
				break;
			}
			StreamUpdateMode streamUpdateMode2 = streamUpdateMode;
			StreamReadMode streamReadMode2 = streamReadMode;
			Range range = ((this.ReadRange != null) ? Range.CreateFromFirstAndSize(this.ReadRange.OffsetLeft, this.ReadRange.Count) : Range.Nil);
			return new StreamAccessHints(streamUpdateMode2, streamReadMode2, this.ReadLatencyPriority, range);
		}

		// Token: 0x040084F0 RID: 34032
		public static readonly SPStreamAccessHints Default = new SPStreamAccessHints(SPStreamUpdateMode.Unknown, SPStreamReadMode.Unknown, uint.MaxValue, null);
	}
}
