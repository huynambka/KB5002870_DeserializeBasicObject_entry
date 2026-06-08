using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002301 RID: 8961
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPRibbonCommand : IRibbonCommand
	{
		// Token: 0x0601601C RID: 90140 RVA: 0x0086AC8F File Offset: 0x00868E8F
		public SPRibbonCommand(string commandId)
			: this(commandId, null, null)
		{
		}

		// Token: 0x0601601D RID: 90141 RVA: 0x0086AC9A File Offset: 0x00868E9A
		public SPRibbonCommand(string commandId, string handlerStatement)
			: this(commandId, handlerStatement, null)
		{
		}

		// Token: 0x0601601E RID: 90142 RVA: 0x0086ACA5 File Offset: 0x00868EA5
		public SPRibbonCommand(string commandId, string handlerStatement, string enabledStatement)
		{
			if (commandId == null)
			{
				throw new ArgumentNullException("commandId");
			}
			this.m_Id = commandId;
			this.m_HandlerStatement = handlerStatement;
			this.m_EnabledStatement = enabledStatement;
		}

		// Token: 0x17006904 RID: 26884
		// (get) Token: 0x0601601F RID: 90143 RVA: 0x0086ACD0 File Offset: 0x00868ED0
		public virtual string Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17006905 RID: 26885
		// (get) Token: 0x06016020 RID: 90144 RVA: 0x0086ACD8 File Offset: 0x00868ED8
		// (set) Token: 0x06016021 RID: 90145 RVA: 0x0086ACE0 File Offset: 0x00868EE0
		public virtual string HandlerStatement
		{
			get
			{
				return this.m_HandlerStatement;
			}
			set
			{
				this.m_HandlerStatement = value;
			}
		}

		// Token: 0x17006906 RID: 26886
		// (get) Token: 0x06016022 RID: 90146 RVA: 0x0086ACE9 File Offset: 0x00868EE9
		// (set) Token: 0x06016023 RID: 90147 RVA: 0x0086ACF1 File Offset: 0x00868EF1
		public virtual string EnabledStatement
		{
			get
			{
				return this.m_EnabledStatement;
			}
			set
			{
				this.m_EnabledStatement = value;
			}
		}

		// Token: 0x0400E1D5 RID: 57813
		private string m_Id;

		// Token: 0x0400E1D6 RID: 57814
		private string m_HandlerStatement;

		// Token: 0x0400E1D7 RID: 57815
		private string m_EnabledStatement;
	}
}
