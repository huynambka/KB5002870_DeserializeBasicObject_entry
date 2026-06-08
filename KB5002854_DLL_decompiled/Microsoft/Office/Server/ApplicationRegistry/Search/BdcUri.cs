using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BdcUri : Uri
{
	public const string BdcUriScheme = "bdc2";

	public const string UnnormalizedBdcUriScheme = "bdc";

	public BdcUri(string uri)
		: base(uri, UriKind.Absolute)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (!base.Scheme.Equals("bdc2"))
		{
			throw new UriFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8614), new object[1] { uri }));
		}
	}

	public static BdcUri Normalize(string uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		return Normalize(new Uri(uri));
	}

	public static BdcUri Normalize(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (string.IsNullOrEmpty(uri.Authority))
		{
			throw new UriFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8614), new object[1] { uri.ToString() }));
		}
		string[] segments = uri.Segments;
		if (segments.Length < 2)
		{
			return new BdcUri("bdc2://" + uri.Authority);
		}
		checked
		{
			string encodedId = (segments[1].EndsWith("/", StringComparison.Ordinal) ? segments[1].Substring(0, segments[1].Length - 1) : segments[1]);
			LobSystemInstance lobSystemInstanceByName = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.ApplicationRegistry.GetLobSystemInstanceByName((string)EntityInstanceIdEncoder.DecodeEntityInstanceId(encodedId)[0]);
			if (segments.Length < 3)
			{
				return new BdcUri("bdc2://" + uri.Authority + "/" + lobSystemInstanceByName.Id.ToString(CultureInfo.CurrentCulture));
			}
			string encodedId2 = (segments[2].EndsWith("/", StringComparison.Ordinal) ? segments[2].Substring(0, segments[2].Length - 1) : segments[2]);
			Entity entity = lobSystemInstanceByName.GetLobSystem().GetEntities()[(string)EntityInstanceIdEncoder.DecodeEntityInstanceId(encodedId2)[0]];
			return new BdcUri("bdc2://" + uri.Authority + "/" + lobSystemInstanceByName.Id.ToString(CultureInfo.CurrentCulture) + "/" + entity.Id.ToString(CultureInfo.CurrentCulture));
		}
	}

	public int GetLevel()
	{
		string[] segments = base.Segments;
		int num = checked(segments.Length - 1);
		if (!string.IsNullOrEmpty(base.Query) && num < 2)
		{
			throw new UriFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8614), new object[1] { ToString() }));
		}
		if (!string.IsNullOrEmpty(base.Query))
		{
			return -1;
		}
		return num;
	}

	public bool IsContainer()
	{
		return GetLevel() != -1;
	}

	public uint ExtractSystemInstanceId()
	{
		string[] segments = base.Segments;
		if (segments.Length < 2)
		{
			throw new UriFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8614), new object[1] { ToString() }));
		}
		string s = (segments[1].EndsWith("/") ? segments[1].Substring(0, checked(segments[1].Length - 1)) : segments[1]);
		return uint.Parse(s, NumberFormatInfo.InvariantInfo);
	}

	public uint ExtractEntityId()
	{
		string[] segments = base.Segments;
		if (segments.Length < 3)
		{
			throw new UriFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8614), new object[1] { ToString() }));
		}
		string s = (segments[2].EndsWith("/") ? segments[2].Substring(0, checked(segments[2].Length - 1)) : segments[2]);
		return uint.Parse(s, NumberFormatInfo.InvariantInfo);
	}

	public string ExtractEntityInstanceId()
	{
		string query = base.Query;
		checked
		{
			if (!string.IsNullOrEmpty(query))
			{
				int num = query.LastIndexOf('=');
				if (num > 2 && query.Substring(num - 2, "Id".Length).Equals("id", StringComparison.OrdinalIgnoreCase))
				{
					return query.Substring(num + 1);
				}
			}
			throw new UriFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8614), new object[1] { ToString() }));
		}
	}
}
