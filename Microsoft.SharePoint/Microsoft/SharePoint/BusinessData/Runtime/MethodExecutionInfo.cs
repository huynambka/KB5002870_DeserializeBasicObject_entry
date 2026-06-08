using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003704 RID: 14084
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class MethodExecutionInfo : MarshalByRefObject, IMethodExecutionInfo, IExecutionInfo, IDisposable
	{
		// Token: 0x0602092B RID: 133419 RVA: 0x00B4E030 File Offset: 0x00B4C230
		internal MethodExecutionInfo(ILobSystemInstance lsi, IMethodInstance methodInstance, object[] parameters, IFilterCollection filters, Type systemUtility)
		{
			this.lobSystemInstance = lsi;
			this.parameters = parameters;
			this.systemUtilityType = systemUtility;
			this.mehtodInstance = methodInstance;
			this.filters = filters;
		}

		// Token: 0x0602092C RID: 133420 RVA: 0x00B4E060 File Offset: 0x00B4C260
		~MethodExecutionInfo()
		{
			this.Dispose(false);
		}

		// Token: 0x1700A60D RID: 42509
		// (get) Token: 0x0602092D RID: 133421 RVA: 0x00B4E090 File Offset: 0x00B4C290
		// (set) Token: 0x0602092E RID: 133422 RVA: 0x00B4E098 File Offset: 0x00B4C298
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
			internal set
			{
				this.exception = value;
			}
		}

		// Token: 0x1700A60E RID: 42510
		// (get) Token: 0x0602092F RID: 133423 RVA: 0x00B4E0A1 File Offset: 0x00B4C2A1
		public ILobSystemInstance LobSystemInstance
		{
			get
			{
				return this.lobSystemInstance;
			}
		}

		// Token: 0x1700A60F RID: 42511
		// (get) Token: 0x06020930 RID: 133424 RVA: 0x00B4E0A9 File Offset: 0x00B4C2A9
		public IMethodInstance MethodInstance
		{
			get
			{
				return this.mehtodInstance;
			}
		}

		// Token: 0x1700A610 RID: 42512
		// (get) Token: 0x06020931 RID: 133425 RVA: 0x00B4E0B1 File Offset: 0x00B4C2B1
		// (set) Token: 0x06020932 RID: 133426 RVA: 0x00B4E0B9 File Offset: 0x00B4C2B9
		public object[] Parameters
		{
			get
			{
				return this.parameters;
			}
			internal set
			{
				this.parameters = value;
			}
		}

		// Token: 0x1700A611 RID: 42513
		// (get) Token: 0x06020933 RID: 133427 RVA: 0x00B4E0C2 File Offset: 0x00B4C2C2
		public Type SystemUtilityType
		{
			get
			{
				return this.systemUtilityType;
			}
		}

		// Token: 0x1700A612 RID: 42514
		// (get) Token: 0x06020934 RID: 133428 RVA: 0x00B4E0CA File Offset: 0x00B4C2CA
		// (set) Token: 0x06020935 RID: 133429 RVA: 0x00B4E0D2 File Offset: 0x00B4C2D2
		public IFilterCollection Filters
		{
			get
			{
				return this.filters;
			}
			internal set
			{
				this.filters = value;
			}
		}

		// Token: 0x06020936 RID: 133430 RVA: 0x00B4E0DB File Offset: 0x00B4C2DB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020937 RID: 133431 RVA: 0x00B4E0EA File Offset: 0x00B4C2EA
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x0401A9BD RID: 108989
		private Exception exception;

		// Token: 0x0401A9BE RID: 108990
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401A9BF RID: 108991
		private IMethodInstance mehtodInstance;

		// Token: 0x0401A9C0 RID: 108992
		private object[] parameters;

		// Token: 0x0401A9C1 RID: 108993
		private Type systemUtilityType;

		// Token: 0x0401A9C2 RID: 108994
		private IFilterCollection filters;
	}
}
