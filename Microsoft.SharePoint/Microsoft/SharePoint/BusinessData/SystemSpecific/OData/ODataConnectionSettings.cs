using System;
using System.Net;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003779 RID: 14201
	public class ODataConnectionSettings : IDisposable
	{
		// Token: 0x06020E48 RID: 134728 RVA: 0x00B64C48 File Offset: 0x00B62E48
		public ODataConnectionSettings()
		{
			this.connectionSettings = new ConnectionSettings();
		}

		// Token: 0x06020E49 RID: 134729 RVA: 0x00B64C5B File Offset: 0x00B62E5B
		public ODataConnectionSettings(ConnectionSettings settings)
		{
			this.connectionSettings = settings;
		}

		// Token: 0x1700A751 RID: 42833
		// (get) Token: 0x06020E4A RID: 134730 RVA: 0x00B64C6A File Offset: 0x00B62E6A
		// (set) Token: 0x06020E4B RID: 134731 RVA: 0x00B64C77 File Offset: 0x00B62E77
		public string Name
		{
			get
			{
				return this.connectionSettings.Name;
			}
			set
			{
				this.connectionSettings.Name = value;
			}
		}

		// Token: 0x1700A752 RID: 42834
		// (get) Token: 0x06020E4C RID: 134732 RVA: 0x00B64C85 File Offset: 0x00B62E85
		// (set) Token: 0x06020E4D RID: 134733 RVA: 0x00B64C92 File Offset: 0x00B62E92
		public string Description
		{
			get
			{
				return this.connectionSettings.Description;
			}
			set
			{
				this.connectionSettings.Description = value;
			}
		}

		// Token: 0x1700A753 RID: 42835
		// (get) Token: 0x06020E4E RID: 134734 RVA: 0x00B64CA0 File Offset: 0x00B62EA0
		// (set) Token: 0x06020E4F RID: 134735 RVA: 0x00B64CAD File Offset: 0x00B62EAD
		public ConnectionSettingsType ConnectionType
		{
			get
			{
				return this.connectionSettings.ConnectionSettingsType;
			}
			set
			{
				this.connectionSettings.ConnectionSettingsType = value;
			}
		}

		// Token: 0x1700A754 RID: 42836
		// (get) Token: 0x06020E50 RID: 134736 RVA: 0x00B64CBB File Offset: 0x00B62EBB
		// (set) Token: 0x06020E51 RID: 134737 RVA: 0x00B64CC8 File Offset: 0x00B62EC8
		public string ParentName
		{
			get
			{
				return this.connectionSettings.ParentName;
			}
			set
			{
				this.connectionSettings.ParentName = value;
			}
		}

		// Token: 0x1700A755 RID: 42837
		// (get) Token: 0x06020E52 RID: 134738 RVA: 0x00B64CD8 File Offset: 0x00B62ED8
		// (set) Token: 0x06020E53 RID: 134739 RVA: 0x00B64D0C File Offset: 0x00B62F0C
		public Uri TargetUri
		{
			get
			{
				return string.IsNullOrEmpty(this.connectionSettings.Target) ? null : new Uri(this.connectionSettings.Target);
			}
			set
			{
				this.connectionSettings.Target = ((value != null) ? value.OriginalString : string.Empty);
			}
		}

		// Token: 0x1700A756 RID: 42838
		// (get) Token: 0x06020E54 RID: 134740 RVA: 0x00B64D2F File Offset: 0x00B62F2F
		// (set) Token: 0x06020E55 RID: 134741 RVA: 0x00B64D50 File Offset: 0x00B62F50
		public ODataAuthenticationMode AuthenticationMode
		{
			get
			{
				return (ODataAuthenticationMode)Enum.Parse(typeof(ODataAuthenticationMode), this.connectionSettings.AuthenticationMode);
			}
			set
			{
				this.connectionSettings.AuthenticationMode = value.ToString();
			}
		}

		// Token: 0x1700A757 RID: 42839
		// (get) Token: 0x06020E56 RID: 134742 RVA: 0x00B64D68 File Offset: 0x00B62F68
		// (set) Token: 0x06020E57 RID: 134743 RVA: 0x00B64D75 File Offset: 0x00B62F75
		public string SsoApplicationId
		{
			get
			{
				return this.connectionSettings.SSOApplicationId;
			}
			set
			{
				this.connectionSettings.SSOApplicationId = value;
			}
		}

		// Token: 0x1700A758 RID: 42840
		// (get) Token: 0x06020E58 RID: 134744 RVA: 0x00B64D83 File Offset: 0x00B62F83
		// (set) Token: 0x06020E59 RID: 134745 RVA: 0x00B64D90 File Offset: 0x00B62F90
		public string SsoProviderImplementationId
		{
			get
			{
				return this.connectionSettings.SSOProviderImplId;
			}
			set
			{
				this.connectionSettings.SSOProviderImplId = value;
			}
		}

		// Token: 0x1700A759 RID: 42841
		// (get) Token: 0x06020E5A RID: 134746 RVA: 0x00B64D9E File Offset: 0x00B62F9E
		// (set) Token: 0x06020E5B RID: 134747 RVA: 0x00B64DAB File Offset: 0x00B62FAB
		public SecureStoreCredentialCollection ServiceCredentials
		{
			get
			{
				return this.connectionSettings.Credentials;
			}
			set
			{
				this.connectionSettings.SetTargetCredentials(value);
			}
		}

		// Token: 0x1700A75A RID: 42842
		// (get) Token: 0x06020E5C RID: 134748 RVA: 0x00B64DBC File Offset: 0x00B62FBC
		// (set) Token: 0x06020E5D RID: 134749 RVA: 0x00B64DF0 File Offset: 0x00B62FF0
		public Uri ProxyUri
		{
			get
			{
				return string.IsNullOrEmpty(this.connectionSettings.ProxyTarget) ? null : new Uri(this.connectionSettings.ProxyTarget);
			}
			set
			{
				this.connectionSettings.ProxyTarget = ((value != null) ? value.OriginalString : string.Empty);
			}
		}

		// Token: 0x1700A75B RID: 42843
		// (get) Token: 0x06020E5E RID: 134750 RVA: 0x00B64E13 File Offset: 0x00B63013
		// (set) Token: 0x06020E5F RID: 134751 RVA: 0x00B64E20 File Offset: 0x00B63020
		public string ProxySsoApplicationId
		{
			get
			{
				return this.connectionSettings.ProxySSOApplicationId;
			}
			set
			{
				this.connectionSettings.ProxySSOApplicationId = value;
			}
		}

		// Token: 0x1700A75C RID: 42844
		// (get) Token: 0x06020E60 RID: 134752 RVA: 0x00B64E2E File Offset: 0x00B6302E
		// (set) Token: 0x06020E61 RID: 134753 RVA: 0x00B64E3B File Offset: 0x00B6303B
		public SecureStoreCredentialCollection ProxyCredentials
		{
			get
			{
				return this.connectionSettings.ProxyCredentials;
			}
			set
			{
				this.connectionSettings.SetProxyCredentials(value);
			}
		}

		// Token: 0x1700A75D RID: 42845
		// (get) Token: 0x06020E62 RID: 134754 RVA: 0x00B64E4C File Offset: 0x00B6304C
		// (set) Token: 0x06020E63 RID: 134755 RVA: 0x00B64E95 File Offset: 0x00B63095
		public bool ConnectThroughHybridProxy
		{
			get
			{
				bool flag = false;
				if (this.connectionSettings.CustomSettings.ContainsKey("ConnectThroughHybridProxy") && !bool.TryParse(this.connectionSettings.CustomSettings["ConnectThroughHybridProxy"], out flag))
				{
					flag = false;
				}
				return flag;
			}
			set
			{
				this.connectionSettings.CustomSettings["ConnectThroughHybridProxy"] = value.ToString();
			}
		}

		// Token: 0x1700A75E RID: 42846
		// (get) Token: 0x06020E64 RID: 134756 RVA: 0x00B64EB4 File Offset: 0x00B630B4
		// (set) Token: 0x06020E65 RID: 134757 RVA: 0x00B64EFD File Offset: 0x00B630FD
		public bool UseServiceAuth
		{
			get
			{
				bool flag = false;
				if (this.connectionSettings.CustomSettings.ContainsKey("UseServiceAuth") && !bool.TryParse(this.connectionSettings.CustomSettings["UseServiceAuth"], out flag))
				{
					flag = false;
				}
				return flag;
			}
			set
			{
				this.connectionSettings.CustomSettings["UseServiceAuth"] = value.ToString();
			}
		}

		// Token: 0x1700A75F RID: 42847
		// (get) Token: 0x06020E66 RID: 134758 RVA: 0x00B64F1C File Offset: 0x00B6311C
		// (set) Token: 0x06020E67 RID: 134759 RVA: 0x00B64F59 File Offset: 0x00B63159
		public string ExtensionProvider
		{
			get
			{
				string text = null;
				if (this.connectionSettings.CustomSettings.ContainsKey("ExtensionProvider"))
				{
					text = this.connectionSettings.CustomSettings["ExtensionProvider"];
				}
				return text;
			}
			set
			{
				this.connectionSettings.CustomSettings["ExtensionProvider"] = value;
			}
		}

		// Token: 0x1700A760 RID: 42848
		// (get) Token: 0x06020E68 RID: 134760 RVA: 0x00B64F71 File Offset: 0x00B63171
		// (set) Token: 0x06020E69 RID: 134761 RVA: 0x00B64F79 File Offset: 0x00B63179
		public WebProxy WebProxy { get; set; }

		// Token: 0x06020E6A RID: 134762 RVA: 0x00B64F82 File Offset: 0x00B63182
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020E6B RID: 134763 RVA: 0x00B64F91 File Offset: 0x00B63191
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing && this.connectionSettings != null)
				{
					this.connectionSettings.Dispose();
				}
				this.connectionSettings = null;
				this.disposed = true;
			}
		}

		// Token: 0x06020E6C RID: 134764 RVA: 0x00B64FBF File Offset: 0x00B631BF
		internal static ConnectionSettings ToConnectionSettings(ODataConnectionSettings input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return input.connectionSettings;
		}

		// Token: 0x06020E6D RID: 134765 RVA: 0x00B64FD8 File Offset: 0x00B631D8
		internal static ODataConnectionSettings FromConnectionSettings(ConnectionSettings input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new ODataConnectionSettings(input);
		}

		// Token: 0x0401AB56 RID: 109398
		private const string ConnectThroughProxy = "ConnectThroughHybridProxy";

		// Token: 0x0401AB57 RID: 109399
		private const string UseServiceAuthConst = "UseServiceAuth";

		// Token: 0x0401AB58 RID: 109400
		private const string ExtensionProviderConst = "ExtensionProvider";

		// Token: 0x0401AB59 RID: 109401
		private ConnectionSettings connectionSettings;

		// Token: 0x0401AB5A RID: 109402
		private bool disposed;
	}
}
