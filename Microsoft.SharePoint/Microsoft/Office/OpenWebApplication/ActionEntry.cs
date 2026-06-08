using System;
using System.Collections.Generic;

namespace Microsoft.Office.OpenWebApplication
{
	// Token: 0x02002176 RID: 8566
	internal class ActionEntry : IEquatable<ActionEntry>
	{
		// Token: 0x17006461 RID: 25697
		// (get) Token: 0x06014F5B RID: 85851 RVA: 0x00815CDA File Offset: 0x00813EDA
		// (set) Token: 0x06014F5C RID: 85852 RVA: 0x00815CE2 File Offset: 0x00813EE2
		public WopiZone Zone { get; private set; }

		// Token: 0x17006462 RID: 25698
		// (get) Token: 0x06014F5D RID: 85853 RVA: 0x00815CEB File Offset: 0x00813EEB
		// (set) Token: 0x06014F5E RID: 85854 RVA: 0x00815CF3 File Offset: 0x00813EF3
		public string App { get; private set; }

		// Token: 0x17006463 RID: 25699
		// (get) Token: 0x06014F5F RID: 85855 RVA: 0x00815CFC File Offset: 0x00813EFC
		// (set) Token: 0x06014F60 RID: 85856 RVA: 0x00815D04 File Offset: 0x00813F04
		public WopiAction Action { get; private set; }

		// Token: 0x17006464 RID: 25700
		// (get) Token: 0x06014F61 RID: 85857 RVA: 0x00815D0D File Offset: 0x00813F0D
		// (set) Token: 0x06014F62 RID: 85858 RVA: 0x00815D15 File Offset: 0x00813F15
		public string Extension { get; private set; }

		// Token: 0x17006465 RID: 25701
		// (get) Token: 0x06014F63 RID: 85859 RVA: 0x00815D1E File Offset: 0x00813F1E
		// (set) Token: 0x06014F64 RID: 85860 RVA: 0x00815D26 File Offset: 0x00813F26
		public string FixedExtension { get; private set; }

		// Token: 0x17006466 RID: 25702
		// (get) Token: 0x06014F65 RID: 85861 RVA: 0x00815D2F File Offset: 0x00813F2F
		// (set) Token: 0x06014F66 RID: 85862 RVA: 0x00815D37 File Offset: 0x00813F37
		public string ProgId { get; private set; }

		// Token: 0x17006467 RID: 25703
		// (get) Token: 0x06014F67 RID: 85863 RVA: 0x00815D40 File Offset: 0x00813F40
		// (set) Token: 0x06014F68 RID: 85864 RVA: 0x00815D48 File Offset: 0x00813F48
		public string TargetExtension { get; private set; }

		// Token: 0x17006468 RID: 25704
		// (get) Token: 0x06014F69 RID: 85865 RVA: 0x00815D51 File Offset: 0x00813F51
		// (set) Token: 0x06014F6A RID: 85866 RVA: 0x00815D59 File Offset: 0x00813F59
		public string FixedTargetExtension { get; private set; }

		// Token: 0x17006469 RID: 25705
		// (get) Token: 0x06014F6B RID: 85867 RVA: 0x00815D62 File Offset: 0x00813F62
		// (set) Token: 0x06014F6C RID: 85868 RVA: 0x00815D6A File Offset: 0x00813F6A
		public List<WopiCapability> RequiredCapabilities { get; private set; }

		// Token: 0x1700646A RID: 25706
		// (get) Token: 0x06014F6D RID: 85869 RVA: 0x00815D73 File Offset: 0x00813F73
		// (set) Token: 0x06014F6E RID: 85870 RVA: 0x00815D7B File Offset: 0x00813F7B
		public string Requires { get; private set; }

		// Token: 0x1700646B RID: 25707
		// (get) Token: 0x06014F6F RID: 85871 RVA: 0x00815D84 File Offset: 0x00813F84
		// (set) Token: 0x06014F70 RID: 85872 RVA: 0x00815D8C File Offset: 0x00813F8C
		public bool ClaimsDefault { get; set; }

		// Token: 0x1700646C RID: 25708
		// (get) Token: 0x06014F71 RID: 85873 RVA: 0x00815D95 File Offset: 0x00813F95
		// (set) Token: 0x06014F72 RID: 85874 RVA: 0x00815D9D File Offset: 0x00813F9D
		public string UrlSrc { get; private set; }

		// Token: 0x1700646D RID: 25709
		// (get) Token: 0x06014F73 RID: 85875 RVA: 0x00815DA6 File Offset: 0x00813FA6
		// (set) Token: 0x06014F74 RID: 85876 RVA: 0x00815DAE File Offset: 0x00813FAE
		public string NewExtension { get; private set; }

		// Token: 0x1700646E RID: 25710
		// (get) Token: 0x06014F75 RID: 85877 RVA: 0x00815DB7 File Offset: 0x00813FB7
		// (set) Token: 0x06014F76 RID: 85878 RVA: 0x00815DBF File Offset: 0x00813FBF
		public string NewProgId { get; private set; }

		// Token: 0x1700646F RID: 25711
		// (get) Token: 0x06014F77 RID: 85879 RVA: 0x00815DC8 File Offset: 0x00813FC8
		// (set) Token: 0x06014F78 RID: 85880 RVA: 0x00815DD0 File Offset: 0x00813FD0
		public string FavIconUrl { get; private set; }

		// Token: 0x17006470 RID: 25712
		// (get) Token: 0x06014F79 RID: 85881 RVA: 0x00815DD9 File Offset: 0x00813FD9
		// (set) Token: 0x06014F7A RID: 85882 RVA: 0x00815DE1 File Offset: 0x00813FE1
		public string BootstrapperUrl { get; private set; }

		// Token: 0x17006471 RID: 25713
		// (get) Token: 0x06014F7B RID: 85883 RVA: 0x00815DEA File Offset: 0x00813FEA
		// (set) Token: 0x06014F7C RID: 85884 RVA: 0x00815DF2 File Offset: 0x00813FF2
		public List<string> StaticResourceOrigin { get; private set; }

		// Token: 0x17006472 RID: 25714
		// (get) Token: 0x06014F7D RID: 85885 RVA: 0x00815DFB File Offset: 0x00813FFB
		// (set) Token: 0x06014F7E RID: 85886 RVA: 0x00815E03 File Offset: 0x00814003
		public bool UseParent { get; private set; }

		// Token: 0x17006473 RID: 25715
		// (get) Token: 0x06014F7F RID: 85887 RVA: 0x00815E0C File Offset: 0x0081400C
		// (set) Token: 0x06014F80 RID: 85888 RVA: 0x00815E14 File Offset: 0x00814014
		public bool ShouldCheckLicense { get; set; }

		// Token: 0x06014F81 RID: 85889 RVA: 0x00815E20 File Offset: 0x00814020
		public ActionEntry(WopiZone zone, string app, WopiAction action, string extension, string progId, string targetExtension, string requirements, bool claimsDefault, string urlSrc, string newExtension, string newProgId, string favIconUrl, bool useParent, bool shouldCheckLicense)
			: this(zone, app, action, extension, progId, targetExtension, requirements, claimsDefault, urlSrc, newExtension, newProgId, favIconUrl, string.Empty, null, useParent, shouldCheckLicense)
		{
		}

		// Token: 0x06014F82 RID: 85890 RVA: 0x00815E54 File Offset: 0x00814054
		public ActionEntry(WopiZone zone, string app, WopiAction action, string extension, string progId, string targetExtension, string requirements, bool claimsDefault, string urlSrc, string newExtension, string newProgId, string favIconUrl, string bootstrapperUrl, List<string> staticResourceOrigin, bool useParent, bool shouldCheckLicense)
		{
			this.Zone = zone;
			this.App = app;
			this.Action = action;
			this.Extension = extension;
			this.FixedExtension = WopiOM.FixupExtension(extension);
			this.ProgId = progId;
			this.TargetExtension = targetExtension;
			this.FixedTargetExtension = WopiOM.FixupExtension(targetExtension);
			this.ClaimsDefault = claimsDefault;
			this.UrlSrc = urlSrc;
			this.NewExtension = newExtension;
			this.NewProgId = newProgId;
			this.FavIconUrl = favIconUrl;
			this.BootstrapperUrl = bootstrapperUrl;
			this.StaticResourceOrigin = staticResourceOrigin;
			this.UseParent = useParent;
			this.ShouldCheckLicense = shouldCheckLicense;
			this.RequiredCapabilities = WopiOM.GetCapabilitiesList(requirements);
			this.Requires = WopiOM.GetRequiresValue(this.RequiredCapabilities);
		}

		// Token: 0x06014F83 RID: 85891 RVA: 0x00815F14 File Offset: 0x00814114
		public bool Equals(ActionEntry other)
		{
			bool flag = other != null && this.Zone == other.Zone && this.App.Equals(other.App, StringComparison.InvariantCultureIgnoreCase) && this.Action == other.Action && this.FixedExtension.Equals(other.FixedExtension, StringComparison.InvariantCultureIgnoreCase) && this.ProgId.Equals(other.ProgId, StringComparison.InvariantCultureIgnoreCase) && this.ClaimsDefault == other.ClaimsDefault && this.UrlSrc.Equals(other.UrlSrc, StringComparison.InvariantCultureIgnoreCase) && this.RequiredCapabilities.Count == other.RequiredCapabilities.Count && this.NewExtension.Equals(other.NewExtension, StringComparison.InvariantCultureIgnoreCase) && this.NewProgId.Equals(other.NewProgId, StringComparison.InvariantCultureIgnoreCase) && this.FavIconUrl.Equals(other.FavIconUrl, StringComparison.InvariantCultureIgnoreCase) && this.BootstrapperUrl.Equals(other.BootstrapperUrl, StringComparison.InvariantCultureIgnoreCase) && this.UseParent == other.UseParent && this.ShouldCheckLicense == other.ShouldCheckLicense;
			if (flag)
			{
				foreach (WopiCapability wopiCapability in this.RequiredCapabilities)
				{
					if (!other.RequiredCapabilities.Contains(wopiCapability))
					{
						flag = false;
						break;
					}
				}
				if (this.StaticResourceOrigin != null || other.StaticResourceOrigin != null)
				{
					if ((this.StaticResourceOrigin == null && other.StaticResourceOrigin != null) || (this.StaticResourceOrigin != null && other.StaticResourceOrigin == null) || this.StaticResourceOrigin.Count != other.StaticResourceOrigin.Count)
					{
						flag = false;
					}
					else
					{
						foreach (string text in this.StaticResourceOrigin)
						{
							if (!other.StaticResourceOrigin.Contains(text))
							{
								flag = false;
								break;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06014F84 RID: 85892 RVA: 0x0081616C File Offset: 0x0081436C
		public static Predicate<ActionEntry> FindUniqueActionEntry(WopiZone zone, WopiAction action, string extension, string progId)
		{
			return (ActionEntry actionEntry) => actionEntry.Zone == zone && actionEntry.Action == action && actionEntry.ExtensionAndProgIdEquals(extension, progId, false);
		}

		// Token: 0x06014F85 RID: 85893 RVA: 0x00816248 File Offset: 0x00814448
		public static Predicate<ActionEntry> FindActionEntry(string appName, WopiZone zone, WopiAction action, string extension, string progId, WopiCapability capability)
		{
			return (ActionEntry actionEntry) => (string.IsNullOrEmpty(appName) || actionEntry.App.Equals(appName, StringComparison.OrdinalIgnoreCase)) && (zone == WopiZone.Invalid || actionEntry.Zone == zone) && (action == WopiAction.Invalid || actionEntry.Action == action) && actionEntry.ExtensionAndProgIdEquals(extension, progId, true) && (capability == WopiCapability.Invalid || (actionEntry.RequiredCapabilities != null && actionEntry.RequiredCapabilities.Contains(capability)));
		}

		// Token: 0x06014F86 RID: 85894 RVA: 0x00816294 File Offset: 0x00814494
		internal bool ExtensionAndProgIdEquals(string inExtension, string inProgId, bool emptyIsMatch)
		{
			if (string.IsNullOrEmpty(inExtension) && string.IsNullOrEmpty(inProgId))
			{
				return emptyIsMatch;
			}
			if (string.IsNullOrEmpty(this.Extension))
			{
				return this.ProgId.Equals(inProgId, StringComparison.OrdinalIgnoreCase);
			}
			inExtension = WopiOM.FixupExtension(inExtension);
			return this.FixedExtension.Equals(inExtension, StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(this.ProgId) || this.ProgId.Equals(inProgId, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x06014F87 RID: 85895 RVA: 0x00816374 File Offset: 0x00814574
		public static Predicate<ActionEntry> FindActionEntry(ActionEntry otherEntry)
		{
			return (ActionEntry actionEntry) => actionEntry.Zone == otherEntry.Zone && actionEntry.Action == otherEntry.Action && actionEntry.FixedExtension.Equals(otherEntry.FixedExtension, StringComparison.InvariantCultureIgnoreCase) && actionEntry.ProgId.Equals(otherEntry.ProgId, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06014F88 RID: 85896 RVA: 0x0081639C File Offset: 0x0081459C
		public static ActionEntry Clone(ActionEntry that)
		{
			return new ActionEntry(that.Zone, that.App, that.Action, that.Extension, that.ProgId, that.TargetExtension, that.Requires, that.ClaimsDefault, that.UrlSrc, that.NewExtension, that.NewProgId, that.FavIconUrl, that.BootstrapperUrl, that.StaticResourceOrigin, that.UseParent, that.ShouldCheckLicense);
		}

		// Token: 0x06014F89 RID: 85897 RVA: 0x00816410 File Offset: 0x00814610
		public override string ToString()
		{
			return string.Format("WOPI ActionEntry [Zone = {0}, Action = {1}, Extension = {2}, ProgId = {3}]", new object[] { this.Zone, this.Action, this.FixedExtension, this.ProgId });
		}
	}
}
