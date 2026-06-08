using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200377A RID: 14202
	internal static class ODataConnectionSettingsUtil
	{
		// Token: 0x06020E6E RID: 134766 RVA: 0x00B64FFB File Offset: 0x00B631FB
		public static void CreateODataConnection(ODataConnectionSettings serviceConn)
		{
			if (serviceConn == null)
			{
				throw new ArgumentNullException("serviceConn");
			}
			ODataConnectionSettingsUtil.ConnectionSettingsProvider.CreateConnectionSettings(ODataConnectionSettings.ToConnectionSettings(serviceConn));
		}

		// Token: 0x06020E6F RID: 134767 RVA: 0x00B6501B File Offset: 0x00B6321B
		public static void UpdateODataConnection(ODataConnectionSettings connectionSettings)
		{
			if (connectionSettings == null)
			{
				throw new ArgumentNullException("connectionSettings");
			}
			ODataConnectionSettingsUtil.ConnectionSettingsProvider.UpdateConnectionSettings(ODataConnectionSettings.ToConnectionSettings(connectionSettings));
		}

		// Token: 0x06020E70 RID: 134768 RVA: 0x00B6503B File Offset: 0x00B6323B
		public static void DeleteODataConnection(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ODataConnectionSettingsUtil.ConnectionSettingsProvider.DeleteConnectionSettings(name);
		}

		// Token: 0x06020E71 RID: 134769 RVA: 0x00B6505C File Offset: 0x00B6325C
		public static IEnumerable<ODataConnectionSettings> GetAllODataConnectionSettings()
		{
			IEnumerable<ConnectionSettings> allConnectionSettings = ODataConnectionSettingsUtil.ConnectionSettingsProvider.GetAllConnectionSettings(ConnectionSettingsType.OData);
			List<ODataConnectionSettings> list = new List<ODataConnectionSettings>();
			foreach (ConnectionSettings connectionSettings in allConnectionSettings)
			{
				list.Add(ODataConnectionSettings.FromConnectionSettings(connectionSettings));
			}
			return list;
		}

		// Token: 0x06020E72 RID: 134770 RVA: 0x00B650BC File Offset: 0x00B632BC
		public static ODataConnectionSettings GetODataConnectionSettings(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ConnectionSettings connectionSettings = ODataConnectionSettingsUtil.ConnectionSettingsProvider.GetConnectionSettings(name, false);
			return ODataConnectionSettings.FromConnectionSettings(connectionSettings);
		}

		// Token: 0x06020E73 RID: 134771 RVA: 0x00B650F0 File Offset: 0x00B632F0
		public static ODataConnectionSettings GetODataConnectionSettingsWithCredential(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ConnectionSettings connectionSettings = ODataConnectionSettingsUtil.ConnectionSettingsProvider.GetConnectionSettings(name, true);
			return ODataConnectionSettings.FromConnectionSettings(connectionSettings);
		}

		// Token: 0x06020E74 RID: 134772 RVA: 0x00B65124 File Offset: 0x00B63324
		public static ODataConnectionSettings GetMetadataConnectionSettings(string serviceName)
		{
			if (string.IsNullOrEmpty(serviceName))
			{
				throw new ArgumentNullException("serviceName");
			}
			ConnectionSettings childConnectionSettings = ODataConnectionSettingsUtil.ConnectionSettingsProvider.GetChildConnectionSettings(serviceName);
			return ODataConnectionSettings.FromConnectionSettings(childConnectionSettings);
		}

		// Token: 0x1700A761 RID: 42849
		// (get) Token: 0x06020E75 RID: 134773 RVA: 0x00B65156 File Offset: 0x00B63356
		private static IConnectionSettingsProvider ConnectionSettingsProvider
		{
			get
			{
				if (ODataConnectionSettingsUtil.connectionSettingsProvider == null)
				{
					ODataConnectionSettingsUtil.connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
				}
				return ODataConnectionSettingsUtil.connectionSettingsProvider;
			}
		}

		// Token: 0x0401AB5C RID: 109404
		private static IConnectionSettingsProvider connectionSettingsProvider;
	}
}
