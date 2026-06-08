using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C5 RID: 8389
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHttpHeaderThrottleClassifier : SPRequestThrottleClassifier
	{
		// Token: 0x17006291 RID: 25233
		// (get) Token: 0x06014970 RID: 84336 RVA: 0x007F6AB0 File Offset: 0x007F4CB0
		public override SPRequestThrottleLevel ThrottleLevel
		{
			get
			{
				return this.m_ThrottleLevel;
			}
		}

		// Token: 0x06014971 RID: 84337 RVA: 0x007F6AB8 File Offset: 0x007F4CB8
		public override bool Match(HttpRequest request)
		{
			bool flag = false;
			if (request != null)
			{
				return this.Match(new SPHttpRequest(request));
			}
			return flag;
		}

		// Token: 0x06014972 RID: 84338 RVA: 0x007F6AE8 File Offset: 0x007F4CE8
		internal bool Match(ISPHttpRequest request)
		{
			bool flag = false;
			string text = request.Headers[this.m_Header];
			if (text != null)
			{
				flag = string.IsNullOrEmpty(this.m_Value) || this.m_Value.Equals(text, StringComparison.OrdinalIgnoreCase);
			}
			else if (string.IsNullOrEmpty(this.m_Value))
			{
				flag = Array.Exists<string>(request.Headers.AllKeys, (string header) => this.m_Header.Equals(header, StringComparison.OrdinalIgnoreCase));
			}
			return flag;
		}

		// Token: 0x17006292 RID: 25234
		// (get) Token: 0x06014973 RID: 84339 RVA: 0x007F6B5F File Offset: 0x007F4D5F
		public string Header
		{
			get
			{
				return this.m_Header;
			}
		}

		// Token: 0x17006293 RID: 25235
		// (get) Token: 0x06014974 RID: 84340 RVA: 0x007F6B67 File Offset: 0x007F4D67
		public string Value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x06014975 RID: 84341 RVA: 0x007F6B6F File Offset: 0x007F4D6F
		public SPHttpHeaderThrottleClassifier()
		{
		}

		// Token: 0x06014976 RID: 84342 RVA: 0x007F6B95 File Offset: 0x007F4D95
		public SPHttpHeaderThrottleClassifier(string header, SPRequestThrottleLevel level)
			: this(header, string.Empty, level)
		{
		}

		// Token: 0x06014977 RID: 84343 RVA: 0x007F6BA4 File Offset: 0x007F4DA4
		public SPHttpHeaderThrottleClassifier(string header, string value, SPRequestThrottleLevel level)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_Header = header;
			this.m_Value = value;
			this.m_ThrottleLevel = level;
		}

		// Token: 0x06014978 RID: 84344 RVA: 0x007F6C08 File Offset: 0x007F4E08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			SPHttpHeaderThrottleClassifier sphttpHeaderThrottleClassifier = obj as SPHttpHeaderThrottleClassifier;
			return sphttpHeaderThrottleClassifier != null && (this.Header == sphttpHeaderThrottleClassifier.Header && this.Value == sphttpHeaderThrottleClassifier.Value) && this.ThrottleLevel == sphttpHeaderThrottleClassifier.ThrottleLevel;
		}

		// Token: 0x06014979 RID: 84345 RVA: 0x007F6C57 File Offset: 0x007F4E57
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x0601497A RID: 84346 RVA: 0x007F6C64 File Offset: 0x007F4E64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SPHttpFileExtensionThrottleClassifier\t");
			stringBuilder.Append("Header:");
			stringBuilder.Append(this.Header);
			stringBuilder.Append("\t");
			stringBuilder.Append("Value:");
			stringBuilder.Append((this.Value == null) ? string.Empty : this.Value);
			stringBuilder.Append("\t");
			stringBuilder.Append(this.m_ThrottleLevel.ToString());
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0400D703 RID: 55043
		[Persisted]
		private string m_Header = string.Empty;

		// Token: 0x0400D704 RID: 55044
		[Persisted]
		private string m_Value = string.Empty;

		// Token: 0x0400D705 RID: 55045
		[Persisted]
		private SPRequestThrottleLevel m_ThrottleLevel = SPRequestThrottleLevel.FirstStage;
	}
}
