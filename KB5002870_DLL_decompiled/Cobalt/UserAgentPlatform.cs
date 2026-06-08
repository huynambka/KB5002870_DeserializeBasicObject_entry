using System;
using System.Collections.Generic;
using System.Reflection;
using Cobalt.Base.Collections;

namespace Cobalt;

public class UserAgentPlatform
{
	public static class Known
	{
		public enum Id : uint
		{
			Unknown,
			NotSpecified,
			WinMobile,
			WinDesktop,
			WinRT,
			WinPhone,
			MacOSX,
			Wac,
			Android,
			Symbian,
			iOS,
			iPad,
			iPhone,
			OneNoteService,
			Service,
			OfficeCollaborationService
		}

		public static readonly UserAgentPlatform NotSpecified;

		public static readonly UserAgentPlatform WinMobile;

		public static readonly UserAgentPlatform WinDesktop;

		public static readonly UserAgentPlatform WinRT;

		public static readonly UserAgentPlatform WinPhone;

		public static readonly UserAgentPlatform MacOSX;

		public static readonly UserAgentPlatform Wac;

		public static readonly UserAgentPlatform Android;

		public static readonly UserAgentPlatform Symbian;

		public static readonly UserAgentPlatform iOS;

		public static readonly UserAgentPlatform iPad;

		public static readonly UserAgentPlatform iPhone;

		public static readonly UserAgentPlatform OneNoteService;

		public static readonly UserAgentPlatform Service;

		public static readonly UserAgentPlatform OfficeCollaborationService;

		private static readonly Dictionary<string, UserAgentPlatform> StringIdToPlatform;

		public static IEnumerable<UserAgentPlatform> All => StringIdToPlatform.Values.AsReadOnlyCollection();

		public static UserAgentPlatform Lookup(string id)
		{
			if (StringIdToPlatform.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}

		static Known()
		{
			NotSpecified = new UserAgentPlatform("notspecified", "Not Specified", Id.NotSpecified);
			WinMobile = new UserAgentPlatform("winm", "Windows Mobile", Id.WinMobile);
			WinDesktop = new UserAgentPlatform("win", "Windows Desktop", Id.WinDesktop);
			WinRT = new UserAgentPlatform("winrt", "Windows RT", Id.WinRT);
			WinPhone = new UserAgentPlatform("winphone", "Windows Phone", Id.WinPhone);
			MacOSX = new UserAgentPlatform("osx", "Mac OSX", Id.MacOSX);
			Wac = new UserAgentPlatform("wac", "WAC", Id.Wac);
			Android = new UserAgentPlatform("andrd", "Android", Id.Android);
			Symbian = new UserAgentPlatform("symb", "Symbian", Id.Symbian);
			iOS = new UserAgentPlatform("ios", "iOS", Id.iOS);
			iPad = new UserAgentPlatform("ipad", "iPad", Id.iPad);
			iPhone = new UserAgentPlatform("iphone", "iPhone", Id.iPhone);
			OneNoteService = new UserAgentPlatform("oneservice", "OneNoteService", Id.OneNoteService);
			Service = new UserAgentPlatform("service", "Service", Id.Service);
			OfficeCollaborationService = new UserAgentPlatform("ocs", "OfficeCollaborationService", Id.OfficeCollaborationService);
			StringIdToPlatform = new Dictionary<string, UserAgentPlatform>();
			FieldInfo[] fields = typeof(Known).GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.IsStatic && fieldInfo.IsPublic && fieldInfo.FieldType == typeof(UserAgentPlatform))
				{
					UserAgentPlatform userAgentPlatform = (UserAgentPlatform)fieldInfo.GetValue(null);
					StringIdToPlatform.Add(userAgentPlatform.Id, userAgentPlatform);
				}
			}
		}
	}

	private readonly string _id;

	private readonly string _description;

	public string Id => _id;

	public Known.Id KnownId { get; private set; }

	public string Description => _description;

	public static UserAgentPlatform Get(string id)
	{
		return Known.Lookup(id) ?? new UserAgentPlatform(id, null, Known.Id.Unknown);
	}

	public static UserAgentPlatform FromHttpUserAgent(string httpUserAgent)
	{
		httpUserAgent = httpUserAgent ?? string.Empty;
		if (httpUserAgent.IndexOf("Windows", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Known.WinDesktop;
		}
		if (httpUserAgent.IndexOf("Macintosh", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Known.MacOSX;
		}
		if (httpUserAgent.IndexOf("iPhone", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Known.iPhone;
		}
		if (httpUserAgent.IndexOf("iPad", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Known.iPad;
		}
		if (httpUserAgent.IndexOf("Android", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Known.Android;
		}
		if (httpUserAgent.IndexOf("MSWAC", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Known.Wac;
		}
		if (httpUserAgent.IndexOf("MSOCS", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Known.OfficeCollaborationService;
		}
		return Known.NotSpecified;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((UserAgentPlatform)right);
	}

	public bool Equals(UserAgentPlatform other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return Id == other.Id;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}

	public static bool operator ==(UserAgentPlatform compare1, UserAgentPlatform compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(UserAgentPlatform compare1, UserAgentPlatform compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return _description ?? _id;
	}

	private UserAgentPlatform(string id, string description, Known.Id knownId)
	{
		_id = id ?? "notspecified";
		_description = description;
		KnownId = knownId;
	}
}
