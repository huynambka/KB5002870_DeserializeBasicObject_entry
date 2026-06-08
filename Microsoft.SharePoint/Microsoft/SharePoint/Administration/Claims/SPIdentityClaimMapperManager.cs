using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B49 RID: 6985
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPIdentityClaimMapperManager : SPPersistedObject
	{
		// Token: 0x0601162E RID: 71214 RVA: 0x006C5000 File Offset: 0x006C3200
		public SPIdentityClaimMapperManager()
		{
		}

		// Token: 0x0601162F RID: 71215 RVA: 0x006C5008 File Offset: 0x006C3208
		internal SPIdentityClaimMapperManager(SPPersistedObject parent)
			: base(SPIdentityClaimMapperManager.ObjectName, parent)
		{
		}

		// Token: 0x06011630 RID: 71216 RVA: 0x006C5018 File Offset: 0x006C3218
		private void InitializeMapper()
		{
			if (null != this.m_MapperType)
			{
				try
				{
					ConstructorInfo constructor = this.m_MapperType.GetConstructor(new Type[0]);
					this.m_MapperInstance = (SPIdentityClaimMapper)constructor.Invoke(new object[0]);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1156303U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Failed to create a Mapper Instance from the registered MapperType: {0}. Exception: {1}", new object[]
					{
						this.m_MapperType.Name,
						ex
					});
					throw;
				}
			}
			this.m_MapperInstance = null;
		}

		// Token: 0x170054EB RID: 21739
		// (get) Token: 0x06011631 RID: 71217 RVA: 0x006C50A8 File Offset: 0x006C32A8
		// (set) Token: 0x06011632 RID: 71218 RVA: 0x006C50BE File Offset: 0x006C32BE
		public SPIdentityClaimMapper Mapper
		{
			get
			{
				if (this.m_MapperInstance == null)
				{
					this.InitializeMapper();
				}
				return this.m_MapperInstance;
			}
			set
			{
				this.m_MapperType = ((value == null) ? null : value.GetType());
				this.InitializeMapper();
			}
		}

		// Token: 0x170054EC RID: 21740
		// (get) Token: 0x06011633 RID: 71219 RVA: 0x006C50D8 File Offset: 0x006C32D8
		public static SPIdentityClaimMapperManager Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				SPSecurityTokenService local2 = SPSecurityTokenService.Local;
				if (null == local2)
				{
					throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject", new object[0]));
				}
				SPIdentityClaimMapperManager spidentityClaimMapperManager = local.GetObject(SPIdentityClaimMapperManager.ObjectName, local2.Id, typeof(SPIdentityClaimMapperManager)) as SPIdentityClaimMapperManager;
				if (null == spidentityClaimMapperManager)
				{
					throw new InvalidOperationException(SPResource.GetString("NoIdentityClaimMapperManagerObject", new object[0]));
				}
				return spidentityClaimMapperManager;
			}
		}

		// Token: 0x0400B75F RID: 46943
		[Persisted]
		private Type m_MapperType;

		// Token: 0x0400B760 RID: 46944
		private SPIdentityClaimMapper m_MapperInstance;

		// Token: 0x0400B761 RID: 46945
		internal static string ObjectName = SPConstants.DefaultLocalObjectName;
	}
}
