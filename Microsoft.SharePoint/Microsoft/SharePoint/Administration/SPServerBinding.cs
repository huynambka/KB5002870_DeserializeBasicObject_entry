using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000777 RID: 1911
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServerBinding : SPAutoSerializingObject
	{
		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06004AAF RID: 19119 RVA: 0x00246EBA File Offset: 0x002450BA
		// (set) Token: 0x06004AB0 RID: 19120 RVA: 0x00246EC2 File Offset: 0x002450C2
		public string HostHeader
		{
			get
			{
				return this.m_hostHeader;
			}
			set
			{
				this.m_hostHeader = value;
			}
		}

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06004AB1 RID: 19121 RVA: 0x00246ECB File Offset: 0x002450CB
		// (set) Token: 0x06004AB2 RID: 19122 RVA: 0x00246ED3 File Offset: 0x002450D3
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

		// Token: 0x06004AB3 RID: 19123 RVA: 0x00246EDC File Offset: 0x002450DC
		public SPServerBinding()
		{
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x00246EF8 File Offset: 0x002450F8
		public SPServerBinding(string binding)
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
				ULS.SendTraceTag(24499107U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", new object[] { binding });
				throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed", new object[0]));
			}
			this.Port = num;
			this.HostHeader = text2;
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x00246F80 File Offset: 0x00245180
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

		// Token: 0x06004AB6 RID: 19126 RVA: 0x00246FC8 File Offset: 0x002451C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			SPServerBinding spserverBinding = o as SPServerBinding;
			if (spserverBinding == null)
			{
				return false;
			}
			string text = this.m_hostHeader;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			string text2 = spserverBinding.m_hostHeader;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = string.Empty;
			}
			return this.Port == spserverBinding.Port && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x00247028 File Offset: 0x00245228
		internal static bool TryParseBinding(string binding, out string ipAddress, out int port, out string hostHeader)
		{
			ipAddress = null;
			port = 0;
			hostHeader = null;
			Regex regex = new Regex("^(?<IPAddress>.*):(?<Port>\\d+):(?<HostHeader>[^:]*)$", RegexOptions.CultureInvariant);
			Match match;
			try
			{
				match = regex.Match(binding);
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(24499101U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to parse IIS binding, argument null");
				return false;
			}
			catch (RegexMatchTimeoutException)
			{
				ULS.SendTraceTag(24499102U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to parse IIS binding, regex match timeout, binding: {0}", new object[] { binding });
				return false;
			}
			if (match.Success)
			{
				if (match.Groups["IPAddress"].Value == "*")
				{
					ipAddress = string.Empty;
				}
				else
				{
					ipAddress = match.Groups["IPAddress"].Value;
				}
				int.TryParse(match.Groups["Port"].Value, NumberStyles.None, NumberFormatInfo.InvariantInfo, out port);
				hostHeader = match.Groups["HostHeader"].Value;
			}
			else
			{
				ULS.SendTraceTag(24499103U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to parse IIS binding, binding: {0}", new object[] { binding });
			}
			return match.Success;
		}

		// Token: 0x04002E5B RID: 11867
		[Persisted]
		private string m_hostHeader = string.Empty;

		// Token: 0x04002E5C RID: 11868
		[Persisted]
		private int m_port = 80;

		// Token: 0x04002E5D RID: 11869
		private int m_hashValue;

		// Token: 0x04002E5E RID: 11870
		internal static readonly Guid ServerBindingRegularExpressionKillSwitch = new Guid("b3f0fed9-9224-41d3-a1b7-b030f62e1d68");
	}
}
