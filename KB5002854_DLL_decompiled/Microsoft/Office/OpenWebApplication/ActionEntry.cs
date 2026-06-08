using System;
using System.Collections.Generic;

namespace Microsoft.Office.OpenWebApplication;

internal class ActionEntry : IEquatable<ActionEntry>
{
	public WopiZone Zone { get; private set; }

	public string App { get; private set; }

	public WopiAction Action { get; private set; }

	public string Extension { get; private set; }

	public string FixedExtension { get; private set; }

	public string ProgId { get; private set; }

	public string TargetExtension { get; private set; }

	public string FixedTargetExtension { get; private set; }

	public List<WopiCapability> RequiredCapabilities { get; private set; }

	public string Requires { get; private set; }

	public bool ClaimsDefault { get; set; }

	public string UrlSrc { get; private set; }

	public string NewExtension { get; private set; }

	public string NewProgId { get; private set; }

	public string FavIconUrl { get; private set; }

	public string BootstrapperUrl { get; private set; }

	public List<string> StaticResourceOrigin { get; private set; }

	public bool UseParent { get; private set; }

	public bool ShouldCheckLicense { get; set; }

	public ActionEntry(WopiZone zone, string app, WopiAction action, string extension, string progId, string targetExtension, string requirements, bool claimsDefault, string urlSrc, string newExtension, string newProgId, string favIconUrl, bool useParent, bool shouldCheckLicense)
		: this(zone, app, action, extension, progId, targetExtension, requirements, claimsDefault, urlSrc, newExtension, newProgId, favIconUrl, string.Empty, null, useParent, shouldCheckLicense)
	{
	}

	public ActionEntry(WopiZone zone, string app, WopiAction action, string extension, string progId, string targetExtension, string requirements, bool claimsDefault, string urlSrc, string newExtension, string newProgId, string favIconUrl, string bootstrapperUrl, List<string> staticResourceOrigin, bool useParent, bool shouldCheckLicense)
	{
		Zone = zone;
		App = app;
		Action = action;
		Extension = extension;
		FixedExtension = WopiOM.FixupExtension(extension);
		ProgId = progId;
		TargetExtension = targetExtension;
		FixedTargetExtension = WopiOM.FixupExtension(targetExtension);
		ClaimsDefault = claimsDefault;
		UrlSrc = urlSrc;
		NewExtension = newExtension;
		NewProgId = newProgId;
		FavIconUrl = favIconUrl;
		BootstrapperUrl = bootstrapperUrl;
		StaticResourceOrigin = staticResourceOrigin;
		UseParent = useParent;
		ShouldCheckLicense = shouldCheckLicense;
		RequiredCapabilities = WopiOM.GetCapabilitiesList(requirements);
		Requires = WopiOM.GetRequiresValue(RequiredCapabilities);
	}

	public bool Equals(ActionEntry other)
	{
		bool flag = other != null && Zone == other.Zone && App.Equals(other.App, StringComparison.InvariantCultureIgnoreCase) && Action == other.Action && FixedExtension.Equals(other.FixedExtension, StringComparison.InvariantCultureIgnoreCase) && ProgId.Equals(other.ProgId, StringComparison.InvariantCultureIgnoreCase) && ClaimsDefault == other.ClaimsDefault && UrlSrc.Equals(other.UrlSrc, StringComparison.InvariantCultureIgnoreCase) && RequiredCapabilities.Count == other.RequiredCapabilities.Count && NewExtension.Equals(other.NewExtension, StringComparison.InvariantCultureIgnoreCase) && NewProgId.Equals(other.NewProgId, StringComparison.InvariantCultureIgnoreCase) && FavIconUrl.Equals(other.FavIconUrl, StringComparison.InvariantCultureIgnoreCase) && BootstrapperUrl.Equals(other.BootstrapperUrl, StringComparison.InvariantCultureIgnoreCase) && UseParent == other.UseParent && ShouldCheckLicense == other.ShouldCheckLicense;
		if (flag)
		{
			foreach (WopiCapability requiredCapability in RequiredCapabilities)
			{
				if (!other.RequiredCapabilities.Contains(requiredCapability))
				{
					flag = false;
					break;
				}
			}
			if (StaticResourceOrigin != null || other.StaticResourceOrigin != null)
			{
				if ((StaticResourceOrigin == null && other.StaticResourceOrigin != null) || (StaticResourceOrigin != null && other.StaticResourceOrigin == null) || StaticResourceOrigin.Count != other.StaticResourceOrigin.Count)
				{
					flag = false;
				}
				else
				{
					foreach (string item in StaticResourceOrigin)
					{
						if (!other.StaticResourceOrigin.Contains(item))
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

	public static Predicate<ActionEntry> FindUniqueActionEntry(WopiZone zone, WopiAction action, string extension, string progId)
	{
		return (ActionEntry actionEntry) => actionEntry.Zone == zone && actionEntry.Action == action && actionEntry.ExtensionAndProgIdEquals(extension, progId, emptyIsMatch: false);
	}

	public static Predicate<ActionEntry> FindActionEntry(string appName, WopiZone zone, WopiAction action, string extension, string progId, WopiCapability capability)
	{
		return (ActionEntry actionEntry) => (string.IsNullOrEmpty(appName) || actionEntry.App.Equals(appName, StringComparison.OrdinalIgnoreCase)) && (zone == WopiZone.Invalid || actionEntry.Zone == zone) && (action == WopiAction.Invalid || actionEntry.Action == action) && actionEntry.ExtensionAndProgIdEquals(extension, progId, emptyIsMatch: true) && (capability == WopiCapability.Invalid || (actionEntry.RequiredCapabilities != null && actionEntry.RequiredCapabilities.Contains(capability)));
	}

	internal bool ExtensionAndProgIdEquals(string inExtension, string inProgId, bool emptyIsMatch)
	{
		if (string.IsNullOrEmpty(inExtension) && string.IsNullOrEmpty(inProgId))
		{
			return emptyIsMatch;
		}
		if (string.IsNullOrEmpty(Extension))
		{
			return ProgId.Equals(inProgId, StringComparison.OrdinalIgnoreCase);
		}
		inExtension = WopiOM.FixupExtension(inExtension);
		if (!FixedExtension.Equals(inExtension, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (string.IsNullOrEmpty(ProgId))
		{
			return true;
		}
		return ProgId.Equals(inProgId, StringComparison.OrdinalIgnoreCase);
	}

	public static Predicate<ActionEntry> FindActionEntry(ActionEntry otherEntry)
	{
		return (ActionEntry actionEntry) => actionEntry.Zone == otherEntry.Zone && actionEntry.Action == otherEntry.Action && actionEntry.FixedExtension.Equals(otherEntry.FixedExtension, StringComparison.InvariantCultureIgnoreCase) && actionEntry.ProgId.Equals(otherEntry.ProgId, StringComparison.InvariantCultureIgnoreCase);
	}

	public static ActionEntry Clone(ActionEntry that)
	{
		return new ActionEntry(that.Zone, that.App, that.Action, that.Extension, that.ProgId, that.TargetExtension, that.Requires, that.ClaimsDefault, that.UrlSrc, that.NewExtension, that.NewProgId, that.FavIconUrl, that.BootstrapperUrl, that.StaticResourceOrigin, that.UseParent, that.ShouldCheckLicense);
	}

	public override string ToString()
	{
		return $"WOPI ActionEntry [Zone = {Zone}, Action = {Action}, Extension = {FixedExtension}, ProgId = {ProgId}]";
	}
}
