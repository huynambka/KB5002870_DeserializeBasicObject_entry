using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IdentityModel.Claims;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B8E RID: 7054
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedClaimTypeInformation : SPAutoSerializingObject
	{
		// Token: 0x060118F0 RID: 71920 RVA: 0x006D0304 File Offset: 0x006CE504
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedClaimTypeInformation()
		{
		}

		// Token: 0x060118F1 RID: 71921 RVA: 0x006D030C File Offset: 0x006CE50C
		public SPTrustedClaimTypeInformation(string name, string claimType)
			: this(name, claimType, claimType)
		{
		}

		// Token: 0x060118F2 RID: 71922 RVA: 0x006D0318 File Offset: 0x006CE518
		public SPTrustedClaimTypeInformation(string name, string claimType, string mappedClaimType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "name");
			}
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (string.IsNullOrEmpty(claimType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "claimType");
			}
			if (mappedClaimType == null)
			{
				throw new ArgumentNullException("mappedClaimType");
			}
			if (string.IsNullOrEmpty(mappedClaimType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "mappedClaimType");
			}
			if (SPTrustedClaimTypeInformation.IsClaimTypeReserved(mappedClaimType))
			{
				throw new ArgumentException(SPResource.GetString("ClaimTypeIsReserved", new object[0]), "mappedClaimType");
			}
			if (!SPClaimTypes.IsValid(mappedClaimType))
			{
				throw new ArgumentException(SPResource.GetString("ClaimTypeIsInvalid", new object[0]), "mappedClaimType");
			}
			this.m_DisplayName = name;
			this.m_InputClaimType = claimType;
			this.m_MappedClaimType = mappedClaimType;
			this.m_AcceptOnlyKnownClaimValues = false;
			this.m_KnownClaimValues = new List<string>();
			this.m_ClaimValueModificationArgument = string.Empty;
		}

		// Token: 0x060118F3 RID: 71923 RVA: 0x006D0436 File Offset: 0x006CE636
		internal void SetIdentityClaimStatus(bool value)
		{
			if (this.AcceptOnlyKnownClaimValues)
			{
				throw new InvalidOperationException();
			}
			this.m_IsIdentityClaim = value;
		}

		// Token: 0x060118F4 RID: 71924 RVA: 0x006D0450 File Offset: 0x006CE650
		internal string ApplyClaimValueModificationAction(string claimValue)
		{
			string text = null;
			switch (this.ClaimValueModificationAction)
			{
			case SPMappingAction.None:
				text = claimValue;
				break;
			case SPMappingAction.Prefix:
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[] { this.ClaimValueModificationArgument, claimValue });
				break;
			case SPMappingAction.Suffix:
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[] { claimValue, this.ClaimValueModificationArgument });
				break;
			case SPMappingAction.Replace:
				text = this.ClaimValueModificationArgument;
				break;
			}
			return text;
		}

		// Token: 0x170055EB RID: 21995
		// (get) Token: 0x060118F5 RID: 71925 RVA: 0x006D04D8 File Offset: 0x006CE6D8
		// (set) Token: 0x060118F6 RID: 71926 RVA: 0x006D04E0 File Offset: 0x006CE6E0
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
				}
				this.m_DisplayName = value;
			}
		}

		// Token: 0x170055EC RID: 21996
		// (get) Token: 0x060118F7 RID: 71927 RVA: 0x006D051A File Offset: 0x006CE71A
		public string InputClaimType
		{
			get
			{
				return this.m_InputClaimType;
			}
		}

		// Token: 0x170055ED RID: 21997
		// (get) Token: 0x060118F8 RID: 71928 RVA: 0x006D0524 File Offset: 0x006CE724
		// (set) Token: 0x060118F9 RID: 71929 RVA: 0x006D0544 File Offset: 0x006CE744
		public string MappedClaimType
		{
			get
			{
				string text = this.m_MappedClaimType;
				if (text == null)
				{
					text = this.InputClaimType;
				}
				return text;
			}
			set
			{
				if (this.IsIdentityClaim)
				{
					throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly", new object[0]), "value");
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
				}
				if (SPTrustedClaimTypeInformation.IsClaimTypeReserved(value))
				{
					throw new ArgumentException(null, "value");
				}
				this.m_MappedClaimType = value;
			}
		}

		// Token: 0x170055EE RID: 21998
		// (get) Token: 0x060118FA RID: 71930 RVA: 0x006D05C0 File Offset: 0x006CE7C0
		public bool IsIdentityClaim
		{
			get
			{
				return this.m_IsIdentityClaim;
			}
		}

		// Token: 0x170055EF RID: 21999
		// (get) Token: 0x060118FB RID: 71931 RVA: 0x006D05C8 File Offset: 0x006CE7C8
		// (set) Token: 0x060118FC RID: 71932 RVA: 0x006D05D0 File Offset: 0x006CE7D0
		public bool AcceptOnlyKnownClaimValues
		{
			get
			{
				return this.m_AcceptOnlyKnownClaimValues;
			}
			set
			{
				if (this.IsIdentityClaim)
				{
					throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly", new object[0]), "value");
				}
				this.m_AcceptOnlyKnownClaimValues = value;
			}
		}

		// Token: 0x170055F0 RID: 22000
		// (get) Token: 0x060118FD RID: 71933 RVA: 0x006D05FC File Offset: 0x006CE7FC
		public SPMappingAction ClaimValueModificationAction
		{
			get
			{
				return this.m_ClaimValueModificationAction;
			}
		}

		// Token: 0x170055F1 RID: 22001
		// (get) Token: 0x060118FE RID: 71934 RVA: 0x006D0604 File Offset: 0x006CE804
		public string ClaimValueModificationArgument
		{
			get
			{
				return this.m_ClaimValueModificationArgument;
			}
		}

		// Token: 0x170055F2 RID: 22002
		// (get) Token: 0x060118FF RID: 71935 RVA: 0x006D060C File Offset: 0x006CE80C
		public IEnumerable<string> KnownClaimValues
		{
			get
			{
				return this.m_KnownClaimValues;
			}
		}

		// Token: 0x06011900 RID: 71936 RVA: 0x006D0614 File Offset: 0x006CE814
		public void DisableClaimValueModification()
		{
			this.m_ClaimValueModificationAction = SPMappingAction.None;
			this.m_ClaimValueModificationArgument = string.Empty;
		}

		// Token: 0x06011901 RID: 71937 RVA: 0x006D0628 File Offset: 0x006CE828
		public void SetClaimValueModification(SPMappingAction action, string argument)
		{
			if (this.IsIdentityClaim)
			{
				throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly", new object[0]), "value");
			}
			if (action == SPMappingAction.None)
			{
				this.DisableClaimValueModification();
			}
			else
			{
				if (argument == null)
				{
					throw new ArgumentNullException("argument");
				}
				if (string.IsNullOrEmpty(argument))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "argument");
				}
			}
			this.m_ClaimValueModificationAction = action;
			this.m_ClaimValueModificationArgument = argument;
		}

		// Token: 0x06011902 RID: 71938 RVA: 0x006D06A4 File Offset: 0x006CE8A4
		public void AddKnownClaimValue(string value)
		{
			if (this.IsIdentityClaim)
			{
				throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly", new object[0]), "value");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			if (this.m_KnownClaimValues.Contains(value))
			{
				throw new ArgumentException(null, "value");
			}
			this.m_KnownClaimValues.Add(value);
		}

		// Token: 0x06011903 RID: 71939 RVA: 0x006D072C File Offset: 0x006CE92C
		public void RemoveKnownClaimValue(string value)
		{
			if (this.IsIdentityClaim)
			{
				throw new ArgumentException(SPResource.GetString("IdentityClaimTypeInformationReadOnly", new object[0]), "value");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			if (!this.m_KnownClaimValues.Contains(value))
			{
				throw new ArgumentException(null, "value");
			}
			this.m_KnownClaimValues.Remove(value);
		}

		// Token: 0x06011904 RID: 71940 RVA: 0x006D07B4 File Offset: 0x006CE9B4
		public bool IsKnownClaimValue(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return this.m_KnownClaimValues.Contains(value);
		}

		// Token: 0x06011905 RID: 71941 RVA: 0x006D07D0 File Offset: 0x006CE9D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			bool flag = false;
			SPTrustedClaimTypeInformation sptrustedClaimTypeInformation = other as SPTrustedClaimTypeInformation;
			if (sptrustedClaimTypeInformation != null && string.Equals(this.DisplayName, sptrustedClaimTypeInformation.DisplayName) && string.Equals(this.InputClaimType, sptrustedClaimTypeInformation.InputClaimType) && string.Equals(this.MappedClaimType, sptrustedClaimTypeInformation.MappedClaimType) && this.IsIdentityClaim == sptrustedClaimTypeInformation.m_IsIdentityClaim && this.AcceptOnlyKnownClaimValues == sptrustedClaimTypeInformation.AcceptOnlyKnownClaimValues && this.ClaimValueModificationAction == sptrustedClaimTypeInformation.ClaimValueModificationAction && string.Equals(this.ClaimValueModificationArgument, sptrustedClaimTypeInformation.ClaimValueModificationArgument))
			{
				if (this.AcceptOnlyKnownClaimValues)
				{
					HashSet<string> hashSet = new HashSet<string>(this.m_KnownClaimValues);
					if (hashSet.SetEquals(sptrustedClaimTypeInformation.KnownClaimValues))
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06011906 RID: 71942 RVA: 0x006D089C File Offset: 0x006CEA9C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06011907 RID: 71943 RVA: 0x006D08A4 File Offset: 0x006CEAA4
		public static bool IsClaimTypeReserved(string claimType)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(ClaimTypes.NameIdentifier, claimType) || SPClaimTypes.Equals(SPClaimTypes.DefaultNameClaimType, claimType) || SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claimType) || SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType) || SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400B8C8 RID: 47304
		[Persisted]
		private string m_DisplayName;

		// Token: 0x0400B8C9 RID: 47305
		[Persisted]
		private string m_InputClaimType;

		// Token: 0x0400B8CA RID: 47306
		[Persisted]
		private string m_MappedClaimType;

		// Token: 0x0400B8CB RID: 47307
		private bool m_IsIdentityClaim;

		// Token: 0x0400B8CC RID: 47308
		[Persisted]
		private bool m_AcceptOnlyKnownClaimValues;

		// Token: 0x0400B8CD RID: 47309
		[Persisted]
		private List<string> m_KnownClaimValues;

		// Token: 0x0400B8CE RID: 47310
		[Persisted]
		private SPMappingAction m_ClaimValueModificationAction;

		// Token: 0x0400B8CF RID: 47311
		[Persisted]
		private string m_ClaimValueModificationArgument;
	}
}
