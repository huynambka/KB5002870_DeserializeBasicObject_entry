using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000778 RID: 1912
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSecureBinding : SPAutoSerializingObject
	{
		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06004AB9 RID: 19129 RVA: 0x00247181 File Offset: 0x00245381
		// (set) Token: 0x06004ABA RID: 19130 RVA: 0x00247197 File Offset: 0x00245397
		public string HostHeader
		{
			get
			{
				if (this.m_hostHeader == null)
				{
					return string.Empty;
				}
				return this.m_hostHeader;
			}
			set
			{
				this.m_hostHeader = value;
			}
		}

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x06004ABB RID: 19131 RVA: 0x002471A0 File Offset: 0x002453A0
		// (set) Token: 0x06004ABC RID: 19132 RVA: 0x002471A8 File Offset: 0x002453A8
		public int Port
		{
			get
			{
				return this.m_port;
			}
			set
			{
				this.m_port = value;
			}
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x002471B1 File Offset: 0x002453B1
		public SPSecureBinding()
		{
		}

		// Token: 0x06004ABE RID: 19134 RVA: 0x002471D0 File Offset: 0x002453D0
		public SPSecureBinding(string binding)
		{
			if (binding == null)
			{
				throw new ArgumentNullException("binding");
			}
			string text;
			int num;
			string text2;
			if (!SPServerBinding.TryParseBinding(binding, out text, out num, out text2))
			{
				ULS.SendTraceTag(24499136U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", new object[] { binding });
				throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed", new object[0]));
			}
			this.Port = num;
			this.HostHeader = text2;
		}

		// Token: 0x06004ABF RID: 19135 RVA: 0x0024725C File Offset: 0x0024545C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			if (this.m_hashValue == 0)
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this.HostHeader))
				{
					text = this.HostHeader;
				}
				this.m_hashValue = this.Port ^ text.GetHashCode();
			}
			return this.m_hashValue;
		}

		// Token: 0x06004AC0 RID: 19136 RVA: 0x002472A4 File Offset: 0x002454A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			SPSecureBinding spsecureBinding = o as SPSecureBinding;
			if (spsecureBinding == null)
			{
				return false;
			}
			string text = this.m_hostHeader;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			string text2 = spsecureBinding.m_hostHeader;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = string.Empty;
			}
			return this.Port == spsecureBinding.Port && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x04002E5F RID: 11871
		[Persisted]
		private string m_hostHeader = string.Empty;

		// Token: 0x04002E60 RID: 11872
		[Persisted]
		private int m_port = 443;

		// Token: 0x04002E61 RID: 11873
		private int m_hashValue;
	}
}
