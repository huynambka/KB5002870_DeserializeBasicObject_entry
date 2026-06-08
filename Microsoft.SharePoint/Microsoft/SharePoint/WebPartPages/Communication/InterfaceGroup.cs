using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E49 RID: 11849
	internal class InterfaceGroup
	{
		// Token: 0x170094C3 RID: 38083
		// (get) Token: 0x0601CA82 RID: 117378 RVA: 0x009C8658 File Offset: 0x009C6858
		public string InterfaceGroupName
		{
			get
			{
				return this._interfaceProperties.InterfaceName;
			}
		}

		// Token: 0x170094C4 RID: 38084
		// (get) Token: 0x0601CA83 RID: 117379 RVA: 0x009C8665 File Offset: 0x009C6865
		internal ConnectionType ConnectionType
		{
			get
			{
				return this.connectionType;
			}
		}

		// Token: 0x170094C5 RID: 38085
		// (get) Token: 0x0601CA84 RID: 117380 RVA: 0x009C866D File Offset: 0x009C686D
		public bool AllowCrossPageConnection
		{
			get
			{
				return this._interfaceProperties.AllowCrossPageConnection;
			}
		}

		// Token: 0x170094C6 RID: 38086
		// (get) Token: 0x0601CA85 RID: 117381 RVA: 0x009C867A File Offset: 0x009C687A
		public string IGMenuLabel
		{
			get
			{
				return this._interfaceProperties.MenuLabel;
			}
		}

		// Token: 0x170094C7 RID: 38087
		// (get) Token: 0x0601CA86 RID: 117382 RVA: 0x009C8687 File Offset: 0x009C6887
		public string Description
		{
			get
			{
				return this._interfaceProperties.Description;
			}
		}

		// Token: 0x170094C8 RID: 38088
		// (get) Token: 0x0601CA87 RID: 117383 RVA: 0x009C8694 File Offset: 0x009C6894
		public InterfaceProperties InterfaceProperties
		{
			get
			{
				return this._interfaceProperties;
			}
		}

		// Token: 0x170094C9 RID: 38089
		// (get) Token: 0x0601CA88 RID: 117384 RVA: 0x009C869C File Offset: 0x009C689C
		public bool IsASP
		{
			get
			{
				return this.InterfaceProperties != null && !this.InterfaceProperties.IsV2Type;
			}
		}

		// Token: 0x170094CA RID: 38090
		// (get) Token: 0x0601CA89 RID: 117385 RVA: 0x009C86B6 File Offset: 0x009C68B6
		public int GroupMaxConnections
		{
			get
			{
				return this._interfaceProperties.MaxConnections;
			}
		}

		// Token: 0x170094CB RID: 38091
		// (get) Token: 0x0601CA8A RID: 117386 RVA: 0x009C86C3 File Offset: 0x009C68C3
		public ConnectionRunAt GroupRunAt
		{
			get
			{
				return this._interfaceProperties.RunAtOptions;
			}
		}

		// Token: 0x0601CA8B RID: 117387 RVA: 0x009C86D0 File Offset: 0x009C68D0
		public InterfaceGroup(InterfaceProperties iprops)
		{
			this._interfaceProperties = iprops;
			if (iprops.IsProvider)
			{
				this.connectionType = ConnectionType.Provider;
				return;
			}
			this.connectionType = ConnectionType.Consumer;
		}

		// Token: 0x04017ED0 RID: 98000
		private InterfaceProperties _interfaceProperties;

		// Token: 0x04017ED1 RID: 98001
		private ConnectionType connectionType;
	}
}
