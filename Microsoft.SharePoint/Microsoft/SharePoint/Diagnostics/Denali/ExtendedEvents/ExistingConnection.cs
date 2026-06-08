using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002906 RID: 10502
	internal sealed class ExistingConnection : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A93 RID: 31379
		// (get) Token: 0x06018FFF RID: 102399 RVA: 0x0092F479 File Offset: 0x0092D679
		// (set) Token: 0x06019000 RID: 102400 RVA: 0x0092F481 File Offset: 0x0092D681
		public short SessionId { get; set; }

		// Token: 0x17007A94 RID: 31380
		// (get) Token: 0x06019001 RID: 102401 RVA: 0x0092F48A File Offset: 0x0092D68A
		// (set) Token: 0x06019002 RID: 102402 RVA: 0x0092F492 File Offset: 0x0092D692
		public bool IsDac { get; set; }

		// Token: 0x17007A95 RID: 31381
		// (get) Token: 0x06019003 RID: 102403 RVA: 0x0092F49B File Offset: 0x0092D69B
		// (set) Token: 0x06019004 RID: 102404 RVA: 0x0092F4A3 File Offset: 0x0092D6A3
		public uint DatabaseId { get; set; }

		// Token: 0x17007A96 RID: 31382
		// (get) Token: 0x06019005 RID: 102405 RVA: 0x0092F4AC File Offset: 0x0092D6AC
		// (set) Token: 0x06019006 RID: 102406 RVA: 0x0092F4B4 File Offset: 0x0092D6B4
		public uint PacketSize { get; set; }

		// Token: 0x17007A97 RID: 31383
		// (get) Token: 0x06019007 RID: 102407 RVA: 0x0092F4BD File Offset: 0x0092D6BD
		// (set) Token: 0x06019008 RID: 102408 RVA: 0x0092F4C5 File Offset: 0x0092D6C5
		public uint TransactionCount { get; set; }

		// Token: 0x17007A98 RID: 31384
		// (get) Token: 0x06019009 RID: 102409 RVA: 0x0092F4CE File Offset: 0x0092D6CE
		// (set) Token: 0x0601900A RID: 102410 RVA: 0x0092F4D6 File Offset: 0x0092D6D6
		public uint GroupId { get; set; }

		// Token: 0x17007A99 RID: 31385
		// (get) Token: 0x0601900B RID: 102411 RVA: 0x0092F4DF File Offset: 0x0092D6DF
		// (set) Token: 0x0601900C RID: 102412 RVA: 0x0092F4E7 File Offset: 0x0092D6E7
		public ulong Duration { get; set; }

		// Token: 0x17007A9A RID: 31386
		// (get) Token: 0x0601900D RID: 102413 RVA: 0x0092F4F0 File Offset: 0x0092D6F0
		// (set) Token: 0x0601900E RID: 102414 RVA: 0x0092F4F8 File Offset: 0x0092D6F8
		public uint ClientPid { get; set; }

		// Token: 0x17007A9B RID: 31387
		// (get) Token: 0x0601900F RID: 102415 RVA: 0x0092F501 File Offset: 0x0092D701
		// (set) Token: 0x06019010 RID: 102416 RVA: 0x0092F509 File Offset: 0x0092D709
		public byte[] Options { get; set; }

		// Token: 0x17007A9C RID: 31388
		// (get) Token: 0x06019011 RID: 102417 RVA: 0x0092F512 File Offset: 0x0092D712
		// (set) Token: 0x06019012 RID: 102418 RVA: 0x0092F51A File Offset: 0x0092D71A
		public string OptionsText { get; set; }

		// Token: 0x17007A9D RID: 31389
		// (get) Token: 0x06019013 RID: 102419 RVA: 0x0092F523 File Offset: 0x0092D723
		// (set) Token: 0x06019014 RID: 102420 RVA: 0x0092F52B File Offset: 0x0092D72B
		public string StartedEventSessionName { get; set; }

		// Token: 0x17007A9E RID: 31390
		// (get) Token: 0x06019015 RID: 102421 RVA: 0x0092F534 File Offset: 0x0092D734
		// (set) Token: 0x06019016 RID: 102422 RVA: 0x0092F53C File Offset: 0x0092D73C
		public string DatabaseName { get; set; }

		// Token: 0x17007A9F RID: 31391
		// (get) Token: 0x06019017 RID: 102423 RVA: 0x0092F545 File Offset: 0x0092D745
		// (set) Token: 0x06019018 RID: 102424 RVA: 0x0092F54D File Offset: 0x0092D74D
		public string ClientAppName { get; set; }

		// Token: 0x17007AA0 RID: 31392
		// (get) Token: 0x06019019 RID: 102425 RVA: 0x0092F556 File Offset: 0x0092D756
		// (set) Token: 0x0601901A RID: 102426 RVA: 0x0092F55E File Offset: 0x0092D75E
		public string ClientHostname { get; set; }

		// Token: 0x17007AA1 RID: 31393
		// (get) Token: 0x0601901B RID: 102427 RVA: 0x0092F567 File Offset: 0x0092D767
		// (set) Token: 0x0601901C RID: 102428 RVA: 0x0092F56F File Offset: 0x0092D76F
		public string NtDomain { get; set; }

		// Token: 0x17007AA2 RID: 31394
		// (get) Token: 0x0601901D RID: 102429 RVA: 0x0092F578 File Offset: 0x0092D778
		// (set) Token: 0x0601901E RID: 102430 RVA: 0x0092F580 File Offset: 0x0092D780
		public string NtUser { get; set; }

		// Token: 0x17007AA3 RID: 31395
		// (get) Token: 0x0601901F RID: 102431 RVA: 0x0092F589 File Offset: 0x0092D789
		// (set) Token: 0x06019020 RID: 102432 RVA: 0x0092F591 File Offset: 0x0092D791
		public string SessionNtDomain { get; set; }

		// Token: 0x17007AA4 RID: 31396
		// (get) Token: 0x06019021 RID: 102433 RVA: 0x0092F59A File Offset: 0x0092D79A
		// (set) Token: 0x06019022 RID: 102434 RVA: 0x0092F5A2 File Offset: 0x0092D7A2
		public string SessionNtUser { get; set; }

		// Token: 0x17007AA5 RID: 31397
		// (get) Token: 0x06019023 RID: 102435 RVA: 0x0092F5AB File Offset: 0x0092D7AB
		// (set) Token: 0x06019024 RID: 102436 RVA: 0x0092F5B3 File Offset: 0x0092D7B3
		public string ServerPrincipalName { get; set; }

		// Token: 0x17007AA6 RID: 31398
		// (get) Token: 0x06019025 RID: 102437 RVA: 0x0092F5BC File Offset: 0x0092D7BC
		// (set) Token: 0x06019026 RID: 102438 RVA: 0x0092F5C4 File Offset: 0x0092D7C4
		public byte[] ServerPrincipalSid { get; set; }

		// Token: 0x17007AA7 RID: 31399
		// (get) Token: 0x06019027 RID: 102439 RVA: 0x0092F5CD File Offset: 0x0092D7CD
		// (set) Token: 0x06019028 RID: 102440 RVA: 0x0092F5D5 File Offset: 0x0092D7D5
		public string SessionServerPrincipalName { get; set; }

		// Token: 0x17007AA8 RID: 31400
		// (get) Token: 0x06019029 RID: 102441 RVA: 0x0092F5DE File Offset: 0x0092D7DE
		// (set) Token: 0x0601902A RID: 102442 RVA: 0x0092F5E6 File Offset: 0x0092D7E6
		public byte[] SessionServerPrincipalSid { get; set; }

		// Token: 0x17007AA9 RID: 31401
		// (get) Token: 0x0601902B RID: 102443 RVA: 0x0092F5EF File Offset: 0x0092D7EF
		public override string EventName
		{
			get
			{
				return "sqlserver.existing_connection";
			}
		}

		// Token: 0x0601902C RID: 102444 RVA: 0x0092F5F8 File Offset: 0x0092D7F8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsDac = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PacketSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TransactionCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.GroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ClientPid = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Options = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 9:
				this.OptionsText = value;
				return;
			case 10:
				this.StartedEventSessionName = value;
				return;
			case 11:
				this.DatabaseName = value;
				return;
			case 12:
				this.ClientAppName = value;
				return;
			case 13:
				this.ClientHostname = value;
				return;
			case 14:
				this.NtDomain = value;
				return;
			case 15:
				this.NtUser = value;
				return;
			case 16:
				this.SessionNtDomain = value;
				return;
			case 17:
				this.SessionNtUser = value;
				return;
			case 18:
				this.ServerPrincipalName = value;
				return;
			case 19:
				this.ServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 20:
				this.SessionServerPrincipalName = value;
				return;
			case 21:
				this.SessionServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
