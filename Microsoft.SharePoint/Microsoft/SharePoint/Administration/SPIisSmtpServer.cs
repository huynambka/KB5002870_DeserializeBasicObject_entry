using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200090B RID: 2315
	internal class SPIisSmtpServer : SPMetabaseObject
	{
		// Token: 0x06006023 RID: 24611 RVA: 0x002DA100 File Offset: 0x002D8300
		public SPIisSmtpServer(int instanceId)
			: base(new SPIisSmtpService(), instanceId.ToString(NumberFormatInfo.InvariantInfo))
		{
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x002DA11C File Offset: 0x002D831C
		public static SPIisSmtpServer GetDefaultInstance()
		{
			SPIisSmtpServer spiisSmtpServer2;
			try
			{
				SPIisSmtpServer spiisSmtpServer = new SPIisSmtpServer(1);
				if (!spiisSmtpServer.EventSinkIsOkay())
				{
					spiisSmtpServer2 = null;
				}
				else
				{
					spiisSmtpServer2 = spiisSmtpServer;
				}
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode != -2147024893)
				{
					throw;
				}
				spiisSmtpServer2 = null;
			}
			return spiisSmtpServer2;
		}

		// Token: 0x06006025 RID: 24613 RVA: 0x002DA168 File Offset: 0x002D8368
		private bool EventSinkIsOkay()
		{
			return false;
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x002DA16C File Offset: 0x002D836C
		internal bool ConfigureSecurity(string[] allowedIPs)
		{
			if (this.GrantByDefault)
			{
				if (this.IPDeny.Count > 0 || this.DomainDeny.Count > 0)
				{
					return false;
				}
			}
			else if (this.DomainGrant.Count > 0)
			{
				return false;
			}
			if (allowedIPs == null || allowedIPs.Length == 0)
			{
				this.GrantByDefault = true;
			}
			else
			{
				this.GrantByDefault = false;
				StringCollection stringCollection = new StringCollection();
				foreach (string text in allowedIPs)
				{
					stringCollection.Add(text);
				}
				this.IPGrant = stringCollection;
			}
			this.Update();
			return true;
		}

		// Token: 0x17001AF6 RID: 6902
		// (get) Token: 0x06006027 RID: 24615 RVA: 0x002DA1F7 File Offset: 0x002D83F7
		protected override string SchemaClassName
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17001AF7 RID: 6903
		// (get) Token: 0x06006028 RID: 24616 RVA: 0x002DA1FE File Offset: 0x002D83FE
		private object IPSecurity
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001AF8 RID: 6904
		// (get) Token: 0x06006029 RID: 24617 RVA: 0x002DA205 File Offset: 0x002D8405
		public int InstanceId
		{
			get
			{
				return int.Parse(base.RelativePath, NumberFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x17001AF9 RID: 6905
		// (get) Token: 0x0600602A RID: 24618 RVA: 0x002DA217 File Offset: 0x002D8417
		public string FullyQualifiedDomainName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001AFA RID: 6906
		// (get) Token: 0x0600602B RID: 24619 RVA: 0x002DA21E File Offset: 0x002D841E
		public string DropDirectory
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001AFB RID: 6907
		// (get) Token: 0x0600602C RID: 24620 RVA: 0x002DA225 File Offset: 0x002D8425
		public string ServerComment
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001AFC RID: 6908
		// (get) Token: 0x0600602D RID: 24621 RVA: 0x002DA22C File Offset: 0x002D842C
		// (set) Token: 0x0600602E RID: 24622 RVA: 0x002DA243 File Offset: 0x002D8443
		public bool GrantByDefault
		{
			get
			{
				return (bool)SPIisSmtpServer.GetProperty(this.IPSecurity, "GrantByDefault");
			}
			set
			{
				SPIisSmtpServer.SetProperty(this.IPSecurity, "GrantByDefault", value);
			}
		}

		// Token: 0x17001AFD RID: 6909
		// (get) Token: 0x0600602F RID: 24623 RVA: 0x002DA25B File Offset: 0x002D845B
		// (set) Token: 0x06006030 RID: 24624 RVA: 0x002DA26D File Offset: 0x002D846D
		public StringCollection IPGrant
		{
			get
			{
				return SPIisSmtpServer.GetStringCollection(this.IPSecurity, "IPGrant");
			}
			set
			{
				SPIisSmtpServer.SetStringCollection(this.IPSecurity, "IPGrant", value);
			}
		}

		// Token: 0x17001AFE RID: 6910
		// (get) Token: 0x06006031 RID: 24625 RVA: 0x002DA280 File Offset: 0x002D8480
		// (set) Token: 0x06006032 RID: 24626 RVA: 0x002DA292 File Offset: 0x002D8492
		public StringCollection IPDeny
		{
			get
			{
				return SPIisSmtpServer.GetStringCollection(this.IPSecurity, "IPDeny");
			}
			set
			{
				SPIisSmtpServer.SetStringCollection(this.IPSecurity, "IPDeny", value);
			}
		}

		// Token: 0x17001AFF RID: 6911
		// (get) Token: 0x06006033 RID: 24627 RVA: 0x002DA2A5 File Offset: 0x002D84A5
		// (set) Token: 0x06006034 RID: 24628 RVA: 0x002DA2B7 File Offset: 0x002D84B7
		public StringCollection DomainGrant
		{
			get
			{
				return SPIisSmtpServer.GetStringCollection(this.IPSecurity, "DomainGrant");
			}
			set
			{
				SPIisSmtpServer.SetStringCollection(this.IPSecurity, "DomainGrant", value);
			}
		}

		// Token: 0x17001B00 RID: 6912
		// (get) Token: 0x06006035 RID: 24629 RVA: 0x002DA2CA File Offset: 0x002D84CA
		// (set) Token: 0x06006036 RID: 24630 RVA: 0x002DA2DC File Offset: 0x002D84DC
		public StringCollection DomainDeny
		{
			get
			{
				return SPIisSmtpServer.GetStringCollection(this.IPSecurity, "DomainDeny");
			}
			set
			{
				SPIisSmtpServer.SetStringCollection(this.IPSecurity, "DomainDeny", value);
			}
		}

		// Token: 0x06006037 RID: 24631 RVA: 0x002DA2EF File Offset: 0x002D84EF
		private static object GetProperty(object obj, string propName)
		{
			return obj.GetType().InvokeMember(propName, BindingFlags.GetProperty, null, obj, new object[0], CultureInfo.InvariantCulture);
		}

		// Token: 0x06006038 RID: 24632 RVA: 0x002DA310 File Offset: 0x002D8510
		private static void SetProperty(object obj, string propName, object val)
		{
			obj.GetType().InvokeMember(propName, BindingFlags.SetProperty, null, obj, new object[] { val }, CultureInfo.InvariantCulture);
		}

		// Token: 0x06006039 RID: 24633 RVA: 0x002DA344 File Offset: 0x002D8544
		private static StringCollection GetStringCollection(object obj, string propName)
		{
			object[] array = (object[])SPIisSmtpServer.GetProperty(obj, propName);
			StringCollection stringCollection = new StringCollection();
			foreach (object obj2 in array)
			{
				stringCollection.Add((string)obj2);
			}
			return stringCollection;
		}

		// Token: 0x0600603A RID: 24634 RVA: 0x002DA38C File Offset: 0x002D858C
		private static void SetStringCollection(object obj, string propName, StringCollection valStrings)
		{
			object[] array = new object[valStrings.Count];
			int num = 0;
			foreach (string text in valStrings)
			{
				array[num++] = text;
			}
			try
			{
				SPIisSmtpServer.SetProperty(obj, propName, array);
			}
			catch (TargetInvocationException ex)
			{
				if (!(ex.InnerException is ArgumentException))
				{
					throw;
				}
				if (propName != null && (propName == "IPGrant" || propName == "IPDeny"))
				{
					throw new ArgumentException(SPResource.GetString("IPGrantArgumentException", new object[0]));
				}
				throw;
			}
		}

		// Token: 0x0600603B RID: 24635 RVA: 0x002DA454 File Offset: 0x002D8654
		public new void Update()
		{
		}
	}
}
