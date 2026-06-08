using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB9 RID: 6841
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExpFeatureOnPrem : IExpFeatureClient, IExpFeatureToggle, IExpFeature
	{
		// Token: 0x06011162 RID: 69986 RVA: 0x0069DD78 File Offset: 0x0069BF78
		internal SPExpFeatureOnPrem(string name, bool enabled)
		{
			this._name = name;
			this._enabled = enabled;
		}

		// Token: 0x170053DC RID: 21468
		// (get) Token: 0x06011163 RID: 69987 RVA: 0x0069DD99 File Offset: 0x0069BF99
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170053DD RID: 21469
		// (get) Token: 0x06011164 RID: 69988 RVA: 0x0069DDA1 File Offset: 0x0069BFA1
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
		}

		// Token: 0x170053DE RID: 21470
		// (get) Token: 0x06011165 RID: 69989 RVA: 0x0069DDA9 File Offset: 0x0069BFA9
		public string ActiveFlight
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0400AF13 RID: 44819
		private string _name = string.Empty;

		// Token: 0x0400AF14 RID: 44820
		private bool _enabled;
	}
}
