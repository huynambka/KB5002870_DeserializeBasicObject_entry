using System;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200362F RID: 13871
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WindowsAccessControlEntry : IndividualAccessControlEntry
	{
		// Token: 0x0602038F RID: 131983 RVA: 0x00B2ACD6 File Offset: 0x00B28ED6
		public WindowsAccessControlEntry(string identityName)
			: base(WindowsAccessControlEntry.InterceptWellKnownNames(identityName))
		{
		}

		// Token: 0x06020390 RID: 131984 RVA: 0x00B2ACE4 File Offset: 0x00B28EE4
		public WindowsAccessControlEntry(string identityName, BdcRights rights)
			: base(WindowsAccessControlEntry.InterceptWellKnownNames(identityName), rights)
		{
		}

		// Token: 0x06020391 RID: 131985 RVA: 0x00B2ACF3 File Offset: 0x00B28EF3
		public WindowsAccessControlEntry(string identityName, string displayName, BdcRights rights)
			: base(WindowsAccessControlEntry.InterceptWellKnownNames(identityName), displayName, rights)
		{
		}

		// Token: 0x06020392 RID: 131986 RVA: 0x00B2AD03 File Offset: 0x00B28F03
		private static string InterceptWellKnownNames(string name)
		{
			if (name.Equals(BdcAccessControlList.DecodedNtAuthUsers, StringComparison.OrdinalIgnoreCase))
			{
				return BdcAccessControlList.LocalizedNtAuthUsers;
			}
			if (name.Equals("NT Authority\\Anonymous Logon", StringComparison.OrdinalIgnoreCase))
			{
				return BdcAccessControlList.LocalizedAnonymousUsers;
			}
			return name;
		}

		// Token: 0x1700A4F9 RID: 42233
		// (get) Token: 0x06020393 RID: 131987 RVA: 0x00B2AD2E File Offset: 0x00B28F2E
		public SecurityIdentifier Sid
		{
			get
			{
				if (this.sid == null)
				{
					this.Initialize();
				}
				return this.sid;
			}
		}

		// Token: 0x1700A4FA RID: 42234
		// (get) Token: 0x06020394 RID: 131988 RVA: 0x00B2AD4A File Offset: 0x00B28F4A
		public string Sddl
		{
			get
			{
				if (this.cachedSddlForm == null)
				{
					this.Initialize();
				}
				return this.cachedSddlForm;
			}
		}

		// Token: 0x1700A4FB RID: 42235
		// (get) Token: 0x06020395 RID: 131989 RVA: 0x00B2AD60 File Offset: 0x00B28F60
		public byte[] RawSid
		{
			get
			{
				byte[] array = new byte[this.Sid.BinaryLength];
				this.Sid.GetBinaryForm(array, 0);
				return array;
			}
		}

		// Token: 0x06020396 RID: 131990 RVA: 0x00B2AD8C File Offset: 0x00B28F8C
		private void Initialize()
		{
			NTAccount ntaccount = new NTAccount(base.IdentityName);
			try
			{
				this.sid = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
			}
			catch (IdentityNotMappedException ex)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_IndividualAccessControlEntry_BadAce"), new object[] { base.IdentityName }), ex);
			}
			this.cachedSddlForm = this.sid.ToString();
		}

		// Token: 0x0401A54C RID: 107852
		private string cachedSddlForm;

		// Token: 0x0401A54D RID: 107853
		private SecurityIdentifier sid;
	}
}
