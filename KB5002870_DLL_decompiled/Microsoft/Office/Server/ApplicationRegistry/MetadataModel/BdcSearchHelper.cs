using System;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.Search;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class BdcSearchHelper : IBdcSearchOmHelper
{
	private const string scheme = "bdc";

	public Uri BuildStartAddress(string searchAppName, string bdcAppName)
	{
		string text = "bdc://" + searchAppName;
		if (!string.IsNullOrEmpty(bdcAppName))
		{
			if (!ApplicationRegistry.GetLobSystemInstances().ContainsKey(bdcAppName))
			{
				return null;
			}
			LobSystemInstance lobSystemInstance = ApplicationRegistry.GetLobSystemInstances()[bdcAppName];
			text = text + "/" + EntityInstanceIdEncoder.EncodeEntityInstanceId(new object[1] { lobSystemInstance.Name });
		}
		return new Uri(text);
	}

	public void SetBdcThreadContext(string searchAppName)
	{
		SearchStaticHelper.SetThreadStaticBdcSspContext(searchAppName);
	}

	public void ParseStartAddress(Uri startAddress, out string searchAppName, out string bdcAppName)
	{
		searchAppName = string.Empty;
		bdcAppName = string.Empty;
		if (string.Compare(startAddress.Scheme, "bdc", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
		{
			return;
		}
		string text = startAddress.ToString();
		int length = "bdc://".Length;
		int num = text.IndexOf('/', length);
		if (num == -1)
		{
			searchAppName = text.Substring(length);
			return;
		}
		checked
		{
			searchAppName = text.Substring(length, num - length);
			length = num + 1;
			if (length < text.Length)
			{
				num = text.IndexOf('/', length);
				string empty = string.Empty;
				empty = ((num != -1) ? text.Substring(length, num - length) : text.Substring(length));
				if (!string.IsNullOrEmpty(empty))
				{
					bdcAppName = (string)EntityInstanceIdEncoder.DecodeEntityInstanceId(empty)[0];
				}
			}
		}
	}
}
