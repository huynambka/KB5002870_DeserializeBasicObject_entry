using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002893 RID: 10387
	internal sealed class BrokerMirroredRouteStateChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x1700784C RID: 30796
		// (get) Token: 0x06018AFE RID: 101118 RVA: 0x00929F14 File Offset: 0x00928114
		// (set) Token: 0x06018AFF RID: 101119 RVA: 0x00929F1C File Offset: 0x0092811C
		public SqlserverBrokerMirrorRouteState MirroredRouteState { get; set; }

		// Token: 0x1700784D RID: 30797
		// (get) Token: 0x06018B00 RID: 101120 RVA: 0x00929F25 File Offset: 0x00928125
		// (set) Token: 0x06018B01 RID: 101121 RVA: 0x00929F2D File Offset: 0x0092812D
		public string AddressMirror { get; set; }

		// Token: 0x1700784E RID: 30798
		// (get) Token: 0x06018B02 RID: 101122 RVA: 0x00929F36 File Offset: 0x00928136
		// (set) Token: 0x06018B03 RID: 101123 RVA: 0x00929F3E File Offset: 0x0092813E
		public string AddressPrincipal { get; set; }

		// Token: 0x1700784F RID: 30799
		// (get) Token: 0x06018B04 RID: 101124 RVA: 0x00929F47 File Offset: 0x00928147
		// (set) Token: 0x06018B05 RID: 101125 RVA: 0x00929F4F File Offset: 0x0092814F
		public string ErrorMessageMirror { get; set; }

		// Token: 0x17007850 RID: 30800
		// (get) Token: 0x06018B06 RID: 101126 RVA: 0x00929F58 File Offset: 0x00928158
		// (set) Token: 0x06018B07 RID: 101127 RVA: 0x00929F60 File Offset: 0x00928160
		public string ErrorMessagePrinicipal { get; set; }

		// Token: 0x17007851 RID: 30801
		// (get) Token: 0x06018B08 RID: 101128 RVA: 0x00929F69 File Offset: 0x00928169
		// (set) Token: 0x06018B09 RID: 101129 RVA: 0x00929F71 File Offset: 0x00928171
		public string MirroringRoleMirror { get; set; }

		// Token: 0x17007852 RID: 30802
		// (get) Token: 0x06018B0A RID: 101130 RVA: 0x00929F7A File Offset: 0x0092817A
		// (set) Token: 0x06018B0B RID: 101131 RVA: 0x00929F82 File Offset: 0x00928182
		public string MirroringRolePrincipal { get; set; }

		// Token: 0x17007853 RID: 30803
		// (get) Token: 0x06018B0C RID: 101132 RVA: 0x00929F8B File Offset: 0x0092818B
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_mirrored_route_state_changed";
			}
		}

		// Token: 0x06018B0D RID: 101133 RVA: 0x00929F94 File Offset: 0x00928194
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MirroredRouteState = (SqlserverBrokerMirrorRouteState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AddressMirror = value;
				return;
			case 2:
				this.AddressPrincipal = value;
				return;
			case 3:
				this.ErrorMessageMirror = value;
				return;
			case 4:
				this.ErrorMessagePrinicipal = value;
				return;
			case 5:
				this.MirroringRoleMirror = value;
				return;
			case 6:
				this.MirroringRolePrincipal = value;
				return;
			default:
				return;
			}
		}
	}
}
