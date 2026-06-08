using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DF7 RID: 11767
	internal sealed class MatchedInterface
	{
		// Token: 0x1700943C RID: 37948
		// (get) Token: 0x0601C87D RID: 116861 RVA: 0x009BEF2A File Offset: 0x009BD12A
		internal InterfaceProperties TargetInterface
		{
			get
			{
				return this._targetInterfaceObj;
			}
		}

		// Token: 0x1700943D RID: 37949
		// (get) Token: 0x0601C87E RID: 116862 RVA: 0x009BEF32 File Offset: 0x009BD132
		internal InterfaceProperties SourceInterface
		{
			get
			{
				return this._sourceInterfaceObj;
			}
		}

		// Token: 0x1700943E RID: 37950
		// (get) Token: 0x0601C87F RID: 116863 RVA: 0x009BEF3A File Offset: 0x009BD13A
		internal bool IsV2Type
		{
			get
			{
				return this._isV2Type;
			}
		}

		// Token: 0x0601C880 RID: 116864 RVA: 0x009BEF42 File Offset: 0x009BD142
		public MatchedInterface(InterfaceProperties tInterface, InterfaceProperties sInterface)
			: this(tInterface, sInterface, string.Empty, string.Empty, false)
		{
		}

		// Token: 0x0601C881 RID: 116865 RVA: 0x009BEF57 File Offset: 0x009BD157
		public MatchedInterface(InterfaceProperties tInterface, InterfaceProperties sInterface, string txtype, bool isXFormUINeeded)
			: this(tInterface, sInterface, txtype, string.Empty, isXFormUINeeded)
		{
		}

		// Token: 0x0601C882 RID: 116866 RVA: 0x009BEF6C File Offset: 0x009BD16C
		public MatchedInterface(InterfaceProperties tInterface, InterfaceProperties sInterface, string txtype, string xFormInfo, bool isXFormUINeeded)
		{
			this._targetInterfaceObj = tInterface;
			this._sourceInterfaceObj = sInterface;
			if (tInterface.IsV2Type && sInterface.IsV2Type)
			{
				this._isV2Type = true;
			}
			this.XFormInfo = xFormInfo;
			this.TxType = txtype;
			this.IsXFormUINeeded = isXFormUINeeded;
		}

		// Token: 0x04017C6E RID: 97390
		private InterfaceProperties _targetInterfaceObj;

		// Token: 0x04017C6F RID: 97391
		private InterfaceProperties _sourceInterfaceObj;

		// Token: 0x04017C70 RID: 97392
		private bool _isV2Type;

		// Token: 0x04017C71 RID: 97393
		internal string XFormInfo = string.Empty;

		// Token: 0x04017C72 RID: 97394
		internal string TxType = string.Empty;

		// Token: 0x04017C73 RID: 97395
		internal bool IsXFormUINeeded;
	}
}
