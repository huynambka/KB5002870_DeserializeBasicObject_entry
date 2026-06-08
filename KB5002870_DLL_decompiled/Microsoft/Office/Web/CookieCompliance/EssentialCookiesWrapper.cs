using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.CookieCompliance;

public class EssentialCookiesWrapper
{
	private const int RegexTimeoutInMs = 10;

	private readonly IEnumerable<Regex> _essentialCookiesToCheck;

	private readonly string _essentialCookiesSerializedString;

	public EssentialCookiesWrapper(IReadOnlyList<string> cookies)
	{
		cookies = cookies ?? new List<string>();
		_essentialCookiesToCheck = (from entry in cookies.Select(delegate(string entry)
			{
				try
				{
					return new Regex(entry, RegexOptions.Compiled, TimeSpan.FromMilliseconds(10.0));
				}
				catch (Exception ex)
				{
					Log.ShipAssertTag(24749409u, (LogCategory)901, false, "Failed to parse '{0}' as a RegEx.  Skipping this essential cookie.  The app might stop working properly.  Got exception {1}", entry, ex);
					return (Regex)null;
				}
			})
			where entry != null
			select entry).ToList();
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		_essentialCookiesSerializedString = javaScriptSerializer.Serialize(cookies);
	}

	public override string ToString()
	{
		return _essentialCookiesSerializedString;
	}

	public bool Contains(string cookie)
	{
		return _essentialCookiesToCheck.Any((Regex entry) => entry.IsMatch(cookie));
	}
}
